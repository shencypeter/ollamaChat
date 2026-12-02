-- Extend the existing append-only course rule history without rewriting any snapshots.
ALTER TABLE case_classification_rule_versions
 ADD COLUMN model_prompts jsonb NOT NULL DEFAULT '{}'::jsonb,
 ADD CONSTRAINT case_model_prompts_object CHECK (
  jsonb_typeof(model_prompts)='object' AND octet_length(model_prompts::text)<=524288
 );

-- New turns keep their profile even when two profiles use the same model name.
-- Historical messages have NULL metadata and continue to use the prior retry lookup.
ALTER TABLE case_analysis_messages
 ADD COLUMN model_profile text CHECK (model_profile IN ('breeze','llama3','qwen','qwen25-omni'));

CREATE OR REPLACE FUNCTION protect_case_chat_content() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
 IF (NEW.id,NEW.session_id,NEW.role,NEW.content,NEW.sequence_number,NEW.in_reply_to,NEW.model_name,NEW.prompt_version,NEW.created_at,NEW.revises_message_id,NEW.performance_metrics,NEW.annotations,NEW.rule_version,NEW.rule_snapshot,NEW.prompt_snapshot,NEW.model_profile)
    IS DISTINCT FROM (OLD.id,OLD.session_id,OLD.role,OLD.content,OLD.sequence_number,OLD.in_reply_to,OLD.model_name,OLD.prompt_version,OLD.created_at,OLD.revises_message_id,OLD.performance_metrics,OLD.annotations,OLD.rule_version,OLD.rule_snapshot,OLD.prompt_snapshot,OLD.model_profile) THEN
   RAISE EXCEPTION 'Case chat message content and metadata are immutable';
 END IF;
 RETURN NEW;
END $$;
