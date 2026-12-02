-- Whole ABCD packages coexist with historical phase submissions. Nothing is backfilled.
CREATE TABLE case_formal_packages (
 id uuid PRIMARY KEY,
 course_id uuid NOT NULL REFERENCES courses(id),
 student_id uuid NOT NULL REFERENCES app_users(id),
 version integer NOT NULL CHECK(version>0),
 previous_id uuid REFERENCES case_formal_packages(id),
 status text NOT NULL DEFAULT 'submitted' CHECK(status IN ('submitted','accepted','returned')),
 submitted_at timestamptz NOT NULL,
 returned_at timestamptz,
 returned_by uuid REFERENCES app_users(id),
 return_reason text CHECK(return_reason IS NULL OR length(btrim(return_reason)) BETWEEN 1 AND 2000),
 UNIQUE(course_id,student_id,version),
 CHECK((version=1 AND previous_id IS NULL) OR (version>1 AND previous_id IS NOT NULL)),
 CHECK((status IN ('submitted','accepted') AND returned_at IS NULL AND returned_by IS NULL AND return_reason IS NULL)
    OR (status='returned' AND returned_at IS NOT NULL AND returned_by IS NOT NULL AND return_reason IS NOT NULL))
);
CREATE INDEX ix_case_formal_packages_review ON case_formal_packages(course_id,submitted_at DESC);
CREATE TABLE case_formal_package_stages (
 package_id uuid NOT NULL REFERENCES case_formal_packages(id),
 stage text NOT NULL CHECK(stage IN ('premorbid','illnessCourse','functionalAssessment','psychosocial')),
 analysis_message_id uuid NOT NULL REFERENCES case_analysis_messages(id),
 answer_text text NOT NULL,
 feedback_text text NOT NULL,
 annotations jsonb NOT NULL CHECK(jsonb_typeof(annotations)='array'),
 model_name text NOT NULL,
 prompt_version text NOT NULL,
 rule_version integer NOT NULL,
 rule_snapshot jsonb NOT NULL,
 PRIMARY KEY(package_id,stage)
);
CREATE INDEX ix_case_formal_package_source ON case_formal_package_stages(analysis_message_id);
CREATE TABLE case_formal_package_reviews (
 id uuid PRIMARY KEY,
 sequence_no bigint GENERATED ALWAYS AS IDENTITY UNIQUE,
 package_id uuid NOT NULL REFERENCES case_formal_packages(id),
 reviewer_id uuid NOT NULL REFERENCES app_users(id),
 action text NOT NULL CHECK(action IN ('comment','accepted','returned')),
 comment text NOT NULL CHECK(length(comment)<=2000 AND (action='accepted' OR length(btrim(comment))>=1)),
 created_at timestamptz NOT NULL
);
CREATE INDEX ix_case_formal_package_reviews ON case_formal_package_reviews(package_id,sequence_no DESC);
CREATE UNIQUE INDEX ux_case_formal_package_decision ON case_formal_package_reviews(package_id,action) WHERE action IN ('accepted','returned');

CREATE FUNCTION validate_case_package_version() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE previous case_formal_packages%ROWTYPE;
BEGIN
 PERFORM pg_advisory_xact_lock(hashtextextended('case-package:'||NEW.course_id::text||':'||NEW.student_id::text,741027045));
 SELECT * INTO previous FROM case_formal_packages WHERE course_id=NEW.course_id AND student_id=NEW.student_id ORDER BY version DESC LIMIT 1 FOR UPDATE;
 IF NEW.status<>'submitted' OR (previous.id IS NULL AND (NEW.version<>1 OR NEW.previous_id IS NOT NULL))
    OR (previous.id IS NOT NULL AND (previous.status<>'returned' OR NEW.previous_id IS DISTINCT FROM previous.id OR NEW.version<>previous.version+1)) THEN
   RAISE EXCEPTION 'New package must follow the latest returned version and begin submitted';
 END IF;
 RETURN NEW;
END $$;
CREATE TRIGGER case_package_version_valid BEFORE INSERT ON case_formal_packages
 FOR EACH ROW EXECUTE FUNCTION validate_case_package_version();

CREATE FUNCTION protect_case_package_snapshot() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF TG_OP='DELETE' THEN RAISE EXCEPTION 'Formal package history is immutable'; END IF;
 IF (NEW.id,NEW.course_id,NEW.student_id,NEW.version,NEW.previous_id,NEW.submitted_at)
    IS DISTINCT FROM (OLD.id,OLD.course_id,OLD.student_id,OLD.version,OLD.previous_id,OLD.submitted_at)
    OR OLD.status='returned'
    OR (OLD.status='submitted' AND NEW.status NOT IN ('accepted','returned'))
    OR (OLD.status='accepted' AND NEW.status<>'returned') THEN
   RAISE EXCEPTION 'Formal package snapshots and completed transitions are immutable';
 END IF;
 RETURN NEW;
END $$;
CREATE TRIGGER case_package_immutable BEFORE UPDATE OR DELETE ON case_formal_packages
 FOR EACH ROW EXECUTE FUNCTION protect_case_package_snapshot();
CREATE FUNCTION protect_case_package_child() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN RAISE EXCEPTION 'Formal package snapshots and review history are immutable'; END $$;
CREATE TRIGGER case_package_stage_immutable BEFORE UPDATE OR DELETE ON case_formal_package_stages
 FOR EACH ROW EXECUTE FUNCTION protect_case_package_child();
CREATE TRIGGER case_package_review_immutable BEFORE UPDATE OR DELETE ON case_formal_package_reviews
 FOR EACH ROW EXECUTE FUNCTION protect_case_package_child();

CREATE FUNCTION validate_case_package_stage() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF NOT EXISTS(
   SELECT 1 FROM case_formal_packages p
   JOIN case_analysis_sessions s ON s.course_id=p.course_id AND s.student_id=p.student_id AND s.stage=NEW.stage AND NOT s.is_practice
   JOIN case_analysis_messages m ON m.session_id=s.id AND m.id=NEW.analysis_message_id
   JOIN case_analysis_messages a ON a.in_reply_to=m.id AND a.session_id=s.id AND a.role='assistant'
   WHERE p.id=NEW.package_id AND p.status='submitted' AND m.role='user' AND m.response_status='completed' AND m.trashed_at IS NULL
     AND NEW.answer_text=m.content AND NEW.feedback_text=a.content AND NEW.annotations=COALESCE(a.annotations,'[]'::jsonb)
     AND NEW.model_name=a.model_name AND NEW.prompt_version=a.prompt_version AND NEW.rule_version=COALESCE(a.rule_version,0)
     AND (a.rule_snapshot IS NULL OR NEW.rule_snapshot=a.rule_snapshot)
 ) THEN RAISE EXCEPTION 'Package stage requires its own completed same-course non-practice analysis snapshot'; END IF;
 RETURN NEW;
END $$;
CREATE TRIGGER case_package_stage_source BEFORE INSERT ON case_formal_package_stages
 FOR EACH ROW EXECUTE FUNCTION validate_case_package_stage();

CREATE FUNCTION validate_case_package_complete() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE target uuid; p case_formal_packages%ROWTYPE;
BEGIN
 IF TG_TABLE_NAME='case_formal_packages' THEN target:=NEW.id; ELSE target:=NEW.package_id; END IF;
 SELECT * INTO p FROM case_formal_packages WHERE id=target;
 IF (SELECT count(*) FROM case_formal_package_stages WHERE package_id=target)<>4 THEN
   RAISE EXCEPTION 'Formal packages require all four ABCD stage snapshots';
 END IF;
 IF p.previous_id IS NOT NULL AND NOT EXISTS(SELECT 1 FROM case_formal_packages previous WHERE previous.id=p.previous_id
   AND previous.course_id=p.course_id AND previous.student_id=p.student_id AND previous.version=p.version-1 AND previous.status='returned') THEN
   RAISE EXCEPTION 'Package resubmission requires the previous returned version';
 END IF;
 IF p.status='accepted' AND NOT EXISTS(SELECT 1 FROM case_formal_package_reviews WHERE package_id=target AND action='accepted')
    OR p.status='returned' AND NOT EXISTS(SELECT 1 FROM case_formal_package_reviews WHERE package_id=target AND action='returned'
       AND reviewer_id=p.returned_by AND comment=p.return_reason AND created_at>=p.submitted_at) THEN
   RAISE EXCEPTION 'Package decisions require immutable review history';
 END IF;
 RETURN NULL;
END $$;
CREATE CONSTRAINT TRIGGER case_package_complete AFTER INSERT OR UPDATE ON case_formal_packages
 DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION validate_case_package_complete();
CREATE CONSTRAINT TRIGGER case_package_stages_complete AFTER INSERT ON case_formal_package_stages
 DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION validate_case_package_complete();

CREATE FUNCTION validate_case_package_review() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE p case_formal_packages%ROWTYPE;
BEGIN
 SELECT * INTO p FROM case_formal_packages WHERE id=NEW.package_id;
 IF p.id IS NULL OR EXISTS(SELECT 1 FROM case_formal_packages newer WHERE newer.course_id=p.course_id AND newer.student_id=p.student_id AND newer.version>p.version)
    OR (NEW.action='accepted' AND p.status<>'accepted') OR (NEW.action='returned' AND p.status<>'returned') THEN
   RAISE EXCEPTION 'Only the latest package permits matching review decisions';
 END IF;
 RETURN NEW;
END $$;
CREATE TRIGGER case_package_review_valid BEFORE INSERT ON case_formal_package_reviews
 FOR EACH ROW EXECUTE FUNCTION validate_case_package_review();
