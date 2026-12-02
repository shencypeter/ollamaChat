-- Public append-only review events remain intact. A private mutable draft has its own lifecycle.
-- No existing comments are reclassified or copied; only future explicit draft saves create rows.
CREATE TABLE case_formal_package_review_drafts (
 package_id uuid PRIMARY KEY REFERENCES case_formal_packages(id),
 comment text NOT NULL CHECK(length(comment)<=2000),
 version integer NOT NULL CHECK(version>0),
 updated_at timestamptz NOT NULL,
 updated_by uuid NOT NULL REFERENCES app_users(id)
);

CREATE FUNCTION validate_case_package_review_draft() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE p case_formal_packages%ROWTYPE;
BEGIN
 SELECT * INTO p FROM case_formal_packages WHERE id=NEW.package_id;
 IF p.id IS NULL THEN RAISE EXCEPTION 'Draft requires an existing package'; END IF;
 PERFORM pg_advisory_xact_lock(hashtextextended('case-package:'||p.course_id::text||':'||p.student_id::text,741027045));
 SELECT * INTO p FROM case_formal_packages WHERE id=NEW.package_id;
 IF p.status<>'submitted' OR EXISTS(SELECT 1 FROM case_formal_packages newer WHERE newer.course_id=p.course_id AND newer.student_id=p.student_id AND newer.version>p.version) THEN
   RAISE EXCEPTION 'Only the latest submitted package permits a private review draft';
 END IF;
 IF TG_OP='INSERT' THEN
   IF NEW.version<>1 THEN RAISE EXCEPTION 'First draft version must be one'; END IF;
 ELSIF NEW.package_id<>OLD.package_id OR NEW.version<>OLD.version+1 THEN
   RAISE EXCEPTION 'Draft update must preserve package and advance version';
 END IF;
 RETURN NEW;
END $$;
CREATE TRIGGER case_package_review_draft_valid BEFORE INSERT OR UPDATE ON case_formal_package_review_drafts
 FOR EACH ROW EXECUTE FUNCTION validate_case_package_review_draft();

CREATE FUNCTION validate_case_package_review_draft_cleared() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF EXISTS(SELECT 1 FROM case_formal_packages p JOIN case_formal_package_review_drafts d ON d.package_id=p.id WHERE p.id=NEW.id AND p.status<>'submitted') THEN
   RAISE EXCEPTION 'Published package decisions must clear the private draft atomically';
 END IF;
 RETURN NULL;
END $$;
CREATE CONSTRAINT TRIGGER case_package_review_draft_cleared AFTER UPDATE ON case_formal_packages
 DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION validate_case_package_review_draft_cleared();
