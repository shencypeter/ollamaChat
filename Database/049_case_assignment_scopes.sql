-- Explicit assignment scopes coexist with legacy NULL history; never backfill an assignment.
ALTER TABLE case_analysis_sessions ADD COLUMN assignment_id uuid,
 ADD CONSTRAINT case_chat_assignment_course FOREIGN KEY(assignment_id,course_id) REFERENCES assignments(id,course_id);
ALTER TABLE case_formal_packages ADD COLUMN assignment_id uuid,
 ADD CONSTRAINT case_package_assignment_course FOREIGN KEY(assignment_id,course_id) REFERENCES assignments(id,course_id);

-- Two partial indexes retain the original NULL uniqueness on supported PostgreSQL versions.
DROP INDEX ix_case_chat_active;
CREATE UNIQUE INDEX ix_case_chat_active ON case_analysis_sessions(course_id,student_id,stage,is_practice)
 WHERE status='active' AND assignment_id IS NULL;
CREATE UNIQUE INDEX ix_case_chat_active_assignment ON case_analysis_sessions(course_id,assignment_id,student_id,stage,is_practice)
 WHERE status='active' AND assignment_id IS NOT NULL;
CREATE INDEX ix_case_chat_assignment_roster ON case_analysis_sessions(course_id,assignment_id,student_id,stage) WHERE NOT is_practice;

ALTER TABLE case_formal_packages DROP CONSTRAINT case_formal_packages_course_id_student_id_version_key;
CREATE UNIQUE INDEX ux_case_package_legacy_version ON case_formal_packages(course_id,student_id,version) WHERE assignment_id IS NULL;
CREATE UNIQUE INDEX ux_case_package_assignment_version ON case_formal_packages(course_id,assignment_id,student_id,version) WHERE assignment_id IS NOT NULL;
CREATE INDEX ix_case_package_assignment_review ON case_formal_packages(course_id,assignment_id,submitted_at DESC);

-- Reuse existing trash/restore audit events for the latest learning activity.
CREATE INDEX ix_case_attempt_activity ON audit_events(entity_id,(metadata->>'messageId'),occurred_at)
 WHERE entity_type='courses' AND action IN ('case_chat.attempt_trashed','case_chat.attempt_restored');

-- A message's enclosing identity cannot be reassigned after validating its sources.
-- Status, counters and activity timestamps keep their existing mutable lifecycle.
CREATE FUNCTION protect_case_chat_session_scope() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF (NEW.id,NEW.course_id,NEW.student_id,NEW.stage,NEW.is_practice,NEW.assignment_id)
    IS DISTINCT FROM (OLD.id,OLD.course_id,OLD.student_id,OLD.stage,OLD.is_practice,OLD.assignment_id) THEN
   RAISE EXCEPTION 'Case chat session scope is immutable';
 END IF;
 RETURN NEW;
END $$;
CREATE TRIGGER case_chat_session_scope_immutable BEFORE UPDATE ON case_analysis_sessions
 FOR EACH ROW EXECUTE FUNCTION protect_case_chat_session_scope();

CREATE OR REPLACE FUNCTION validate_case_chat_revision_parent() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF NEW.revises_message_id IS NOT NULL AND NOT EXISTS(
   SELECT 1 FROM case_analysis_messages parent
   JOIN case_analysis_sessions original ON original.id=parent.session_id
   JOIN case_analysis_sessions current_session ON current_session.id=NEW.session_id
   WHERE parent.id=NEW.revises_message_id AND parent.role='user' AND parent.response_status='completed'
     AND original.course_id=current_session.course_id AND original.student_id=current_session.student_id
     AND original.stage=current_session.stage AND original.is_practice=current_session.is_practice
     AND original.assignment_id IS NOT DISTINCT FROM current_session.assignment_id
 ) THEN
   RAISE EXCEPTION 'Invalid case chat revision parent' USING ERRCODE='23514';
 END IF;
 RETURN NEW;
END $$;

CREATE OR REPLACE FUNCTION validate_case_package_version() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE previous case_formal_packages%ROWTYPE;
BEGIN
 PERFORM pg_advisory_xact_lock(hashtextextended('case-package:'||NEW.course_id::text||':'||NEW.student_id::text||CASE WHEN NEW.assignment_id IS NULL THEN '' ELSE ':'||NEW.assignment_id::text END,741027045));
 SELECT * INTO previous FROM case_formal_packages WHERE course_id=NEW.course_id AND student_id=NEW.student_id AND assignment_id IS NOT DISTINCT FROM NEW.assignment_id ORDER BY version DESC LIMIT 1 FOR UPDATE;
 IF NEW.status<>'submitted' OR (previous.id IS NULL AND (NEW.version<>1 OR NEW.previous_id IS NOT NULL))
    OR (previous.id IS NOT NULL AND (previous.status<>'returned' OR NEW.previous_id IS DISTINCT FROM previous.id OR NEW.version<>previous.version+1)) THEN
   RAISE EXCEPTION 'New package must follow the latest returned version and begin submitted';
 END IF;
 RETURN NEW;
END $$;

CREATE OR REPLACE FUNCTION protect_case_package_snapshot() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF TG_OP='DELETE' THEN RAISE EXCEPTION 'Formal package history is immutable'; END IF;
 IF (NEW.id,NEW.course_id,NEW.student_id,NEW.version,NEW.previous_id,NEW.submitted_at,NEW.assignment_id)
    IS DISTINCT FROM (OLD.id,OLD.course_id,OLD.student_id,OLD.version,OLD.previous_id,OLD.submitted_at,OLD.assignment_id)
    OR OLD.status='returned'
    OR (OLD.status='submitted' AND NEW.status NOT IN ('accepted','returned'))
    OR (OLD.status='accepted' AND NEW.status<>'returned') THEN
   RAISE EXCEPTION 'Formal package snapshots and completed transitions are immutable';
 END IF;
 RETURN NEW;
END $$;

CREATE OR REPLACE FUNCTION validate_case_package_stage() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF NOT EXISTS(
   SELECT 1 FROM case_formal_packages p
   JOIN case_analysis_sessions s ON s.course_id=p.course_id AND s.student_id=p.student_id AND s.stage=NEW.stage AND NOT s.is_practice
     AND s.assignment_id IS NOT DISTINCT FROM p.assignment_id
   JOIN case_analysis_messages m ON m.session_id=s.id AND m.id=NEW.analysis_message_id
   JOIN case_analysis_messages a ON a.in_reply_to=m.id AND a.session_id=s.id AND a.role='assistant'
   WHERE p.id=NEW.package_id AND p.status='submitted' AND m.role='user' AND m.response_status='completed' AND m.trashed_at IS NULL
     AND NEW.answer_text=m.content AND NEW.feedback_text=a.content AND NEW.annotations=COALESCE(a.annotations,'[]'::jsonb)
     AND NEW.model_name=a.model_name AND NEW.prompt_version=a.prompt_version AND NEW.rule_version=COALESCE(a.rule_version,0)
     AND (a.rule_snapshot IS NULL OR NEW.rule_snapshot=a.rule_snapshot)
 ) THEN RAISE EXCEPTION 'Package stage requires its own completed same-course same-scope non-practice analysis snapshot'; END IF;
 RETURN NEW;
END $$;

CREATE OR REPLACE FUNCTION validate_case_package_complete() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE target uuid; p case_formal_packages%ROWTYPE;
BEGIN
 IF TG_TABLE_NAME='case_formal_packages' THEN target:=NEW.id; ELSE target:=NEW.package_id; END IF;
 SELECT * INTO p FROM case_formal_packages WHERE id=target;
 IF (SELECT count(*) FROM case_formal_package_stages WHERE package_id=target)<>4 THEN
   RAISE EXCEPTION 'Formal packages require all four ABCD stage snapshots';
 END IF;
 IF EXISTS(SELECT 1 FROM case_formal_package_stages stage
   JOIN case_analysis_messages m ON m.id=stage.analysis_message_id
   JOIN case_analysis_sessions s ON s.id=m.session_id
   WHERE stage.package_id=target AND ((s.course_id,s.student_id,s.stage,s.is_practice)
     IS DISTINCT FROM (p.course_id,p.student_id,stage.stage,false) OR s.assignment_id IS DISTINCT FROM p.assignment_id)) THEN
   RAISE EXCEPTION 'Package stage sources must remain in the same scope';
 END IF;
 IF p.previous_id IS NOT NULL AND NOT EXISTS(SELECT 1 FROM case_formal_packages previous WHERE previous.id=p.previous_id
   AND previous.course_id=p.course_id AND previous.student_id=p.student_id
   AND previous.assignment_id IS NOT DISTINCT FROM p.assignment_id AND previous.version=p.version-1 AND previous.status='returned') THEN
   RAISE EXCEPTION 'Package resubmission requires the previous returned version';
 END IF;
 IF p.status='accepted' AND NOT EXISTS(SELECT 1 FROM case_formal_package_reviews WHERE package_id=target AND action='accepted')
    OR p.status='returned' AND NOT EXISTS(SELECT 1 FROM case_formal_package_reviews WHERE package_id=target AND action='returned'
       AND reviewer_id=p.returned_by AND comment=p.return_reason AND created_at>=p.submitted_at) THEN
   RAISE EXCEPTION 'Package decisions require immutable review history';
 END IF;
 RETURN NULL;
END $$;

CREATE OR REPLACE FUNCTION validate_case_package_review() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE p case_formal_packages%ROWTYPE;
BEGIN
 SELECT * INTO p FROM case_formal_packages WHERE id=NEW.package_id;
 IF p.id IS NULL OR EXISTS(SELECT 1 FROM case_formal_packages newer WHERE newer.course_id=p.course_id AND newer.student_id=p.student_id AND newer.assignment_id IS NOT DISTINCT FROM p.assignment_id AND newer.version>p.version)
    OR (NEW.action='accepted' AND p.status<>'accepted') OR (NEW.action='returned' AND p.status<>'returned') THEN
   RAISE EXCEPTION 'Only the latest package permits matching review decisions';
 END IF;
 RETURN NEW;
END $$;

CREATE OR REPLACE FUNCTION validate_case_package_review_draft() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE p case_formal_packages%ROWTYPE;
BEGIN
 SELECT * INTO p FROM case_formal_packages WHERE id=NEW.package_id;
 IF p.id IS NULL THEN RAISE EXCEPTION 'Draft requires an existing package'; END IF;
 PERFORM pg_advisory_xact_lock(hashtextextended('case-package:'||p.course_id::text||':'||p.student_id::text||CASE WHEN p.assignment_id IS NULL THEN '' ELSE ':'||p.assignment_id::text END,741027045));
 SELECT * INTO p FROM case_formal_packages WHERE id=NEW.package_id;
 IF p.status<>'submitted' OR EXISTS(SELECT 1 FROM case_formal_packages newer WHERE newer.course_id=p.course_id AND newer.student_id=p.student_id AND newer.assignment_id IS NOT DISTINCT FROM p.assignment_id AND newer.version>p.version) THEN
   RAISE EXCEPTION 'Only the latest submitted package permits a private review draft';
 END IF;
 IF TG_OP='INSERT' THEN
   IF NEW.version<>1 THEN RAISE EXCEPTION 'First draft version must be one'; END IF;
 ELSIF NEW.package_id<>OLD.package_id OR NEW.version<>OLD.version+1 THEN
   RAISE EXCEPTION 'Draft update must preserve package and advance version';
 END IF;
 RETURN NEW;
END $$;
