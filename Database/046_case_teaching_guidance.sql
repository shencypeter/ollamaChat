-- Extend the existing append-only course rule version; old rows retain empty supplements.
-- No copied/generated clinical guidance, no message/snapshot rewrites.
ALTER TABLE case_classification_rule_versions
 ADD COLUMN teaching_guidance jsonb NOT NULL DEFAULT '{}'::jsonb,
 -- NULL retains the historical row's own catalog version without rewriting it.
 ADD COLUMN catalog_version integer,
 ADD CONSTRAINT case_catalog_version CHECK (catalog_version IS NULL OR catalog_version BETWEEN 0 AND version),
 ADD CONSTRAINT case_teaching_guidance_object CHECK (
  jsonb_typeof(teaching_guidance)='object' AND octet_length(teaching_guidance::text)<=66000
 );
