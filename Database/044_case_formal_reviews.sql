-- Preserve formal answer snapshots; review decisions/comments have their own append-only history.
ALTER TABLE case_formal_submissions DROP CONSTRAINT case_formal_submissions_status_check;
ALTER TABLE case_formal_submissions DROP CONSTRAINT case_formal_submissions_check;
ALTER TABLE case_formal_submissions ADD CONSTRAINT case_formal_submissions_status_check
 CHECK(status IN ('submitted','accepted','returned'));
ALTER TABLE case_formal_submissions ADD CONSTRAINT case_formal_submissions_check
 CHECK((status IN ('submitted','accepted') AND returned_at IS NULL AND returned_by IS NULL AND return_reason IS NULL)
    OR (status='returned' AND returned_at IS NOT NULL AND returned_by IS NOT NULL AND return_reason IS NOT NULL));

CREATE TABLE case_formal_review_events (
 id uuid PRIMARY KEY,
 sequence_no bigint GENERATED ALWAYS AS IDENTITY UNIQUE,
 submission_id uuid NOT NULL REFERENCES case_formal_submissions(id),
 reviewer_id uuid NOT NULL REFERENCES app_users(id),
 action text NOT NULL CHECK(action IN ('comment','accepted','returned')),
 comment text NOT NULL CHECK(length(comment)<=2000 AND (action='accepted' OR length(btrim(comment))>=1)),
 created_at timestamptz NOT NULL
);
CREATE INDEX ix_case_formal_review_events ON case_formal_review_events(submission_id,sequence_no DESC);
CREATE OR REPLACE FUNCTION protect_case_formal_snapshot() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF (NEW.id,NEW.course_id,NEW.student_id,NEW.stage,NEW.version,NEW.assignment_id,NEW.analysis_message_id,
     NEW.answer_text,NEW.feedback_text,NEW.annotations,NEW.model_name,NEW.prompt_version,NEW.submitted_at,NEW.rule_version,NEW.rule_snapshot)
    IS DISTINCT FROM
    (OLD.id,OLD.course_id,OLD.student_id,OLD.stage,OLD.version,OLD.assignment_id,OLD.analysis_message_id,
     OLD.answer_text,OLD.feedback_text,OLD.annotations,OLD.model_name,OLD.prompt_version,OLD.submitted_at,OLD.rule_version,OLD.rule_snapshot)
    OR OLD.status='returned' OR (OLD.status='accepted' AND NEW.status NOT IN ('accepted','returned')) THEN
   RAISE EXCEPTION 'Formal submission snapshots are immutable';
 END IF;
 RETURN NEW;
END $$;
CREATE FUNCTION protect_case_formal_review_event() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 RAISE EXCEPTION 'Formal review history is immutable';
END $$;
CREATE TRIGGER case_formal_review_event_immutable BEFORE UPDATE OR DELETE ON case_formal_review_events
 FOR EACH ROW EXECUTE FUNCTION protect_case_formal_review_event();
