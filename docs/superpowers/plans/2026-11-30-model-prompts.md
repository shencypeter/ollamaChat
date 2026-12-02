# Model- and phase-specific editable teaching prompts — 2026-11-30

User correction is binding: teachers must edit the existing full teaching/classification prompts by model and fixed ABCD phase, not merely append subordinate guidance. Saves immediately affect new student and teacher analyses within that course; existing history/retries keep original snapshots. No approval gate, no commit/push, preserve dirty work and sole7173.

## Contract and boundaries

- Course × configured profile (llama3/qwen/breeze/qwen25-omni) × fixed stage. No host/free model input.
- Move current clinical/teaching text defaults out of C# into bundled Configuration/CaseAnalysis/system-prompts.json; initial contents must be copied from current text, not generated clinical replacements. Preserve no-override exact system and provider wire for all profiles.
- Extend same append-only case_classification_rule_versions with model_prompts JSON via047, default {}. Existing saved catalog_version, teaching_guidance, old rules/prompt/message snapshots stay untouched. Classification and common teaching saves must preserve new model_prompts.
- GET /api/courses/{course}/case-analysis/rules/prompts/{stage}/{profile} => {version,stage,modelProfile,teachingPrompt,classificationPrompt,usingDefault}. Teacher/TA course-read policy; writes actual course teacher only, active/nonarchived.
- PUT same endpoint {expectedVersion,teachingPrompt,classificationPrompt,useDefault:false}. Nonblank bounded text (<=12000 UTF16 / 48000 UTF8 each), no invalid surrogates/control chars except CRLF/tab. Explicit useDefault=true removes that one override. Shared optimistic course rule version, audit metadata only, bounded total JSON. Effective full defaults can include the current feedback requirements; backend owns mapping into current model request. Do not serialize or present full JSON schema as teaching editor.
- Effective two fields: teaching/feedback rules and classification/annotation rules. Existing classification catalog stays server-generated and validated. Existing common supplement API remains compatible; new model editor is primary teacher entry.
- Custom saved prompts replace the editable clinical rules for that profile+stage. They are trusted teacher system instructions, not low-priority additions under old hardcoded teaching rules. Keep fixed transport/output/evidence/injection/no-autograde boundary and actual JSON schema/parser outside editable text.
- Provider wrapper outputRequirements must not re-inject old hardcoded clinical feedback rules over a customized prompt. B repair must use same turn's saved teacher prompt/snapshot without loading latest rules or reclassifying; fixed repair schema remains.
- Snapshot original effective prompt in existing prompt_snapshot, preserve rule_version/model_name. Default behavior untouched absent override. Retry uses old full snapshot. Raw remains isolated language-only dialogue (no phase prompt injected). No testing-only draft/publish workflow.
- Teacher modal: choose model, edit two fully populated fields, save/apply immediately, explicit reset-to-default control. Existing course stage/coding item modal separate. Long text bounded/responsive. Selection/auth/stage changes cancel stale requests and avoid unsaved loss. Common old supplemental editor may remain separately labelled if needed.

## Work ownership

- Backend agent: resource migration/default composition, model-scoped version API/service/DTO/047, snapshot/provider+B repair integration, targeted pure+DB mock tests. Own C#/SQL/csproj and new backend tests; no shared old test edits without notifying parent. No builds concurrent; parent builds and integration tests.
- Frontend agent: new CaseModelPrompts.vue + tests, wire CaseAnalysisChat.vue teacher prompt entry; no edits to existing CaseTeachingRules or global E2E until agreed. Own new component/test + one parent entry. Use contract above. Run targeted Vue; parent full build/E2E.
- Parent: shared regression fixtures/tests, protected/no-override wire baseline, isolated nonempty046→047 validation, live migration with fingerprints, normal VS build + sole7173 restart, synthetic browser flows, docs, final independent review.

## Rulings

- Course scope retained from established authorization; one model edit must not affect other models/courses/phases. If user later wants global templates, that is separate.
- Teach/UI gets full editable clinical text defaults, not blank supplements. Existing low-priority common supplements remain for data compatibility; do not silently discard them.
- Connection settings, model-specific transport/sampling/context and structured schema are not teacher-editable clinical prompts.
- No actual model call or student data manipulation for validation. Mock requests prove selected text/version isolation, not clinical correctness.

- Ruling: 047 also adds nullable immutable case_analysis_messages.model_profile for new turns/replies. Same actual model tag may back different configured profiles/transports; retries must retain the selected source even for default prompts without modifying wire text. Existing NULL rows stay legacy fallback, no invented historical profile. Both helper and production fingerprint checks exclude only added nullable metadata and verify old NULL.

## Completed

Backend/UI/parent validation and independent review complete. New primary teacher editor replaces clinical phase/model instructions, defaults exact.047 applied with unchanged prior data, histories/overrides isolated, profile retry exact. 562Vue,464general backend (118opt-in skipped),117isolated related tests,22Chrome passed; VS+Vite and live7173 PID28032 healthy. No realLLM/teacher-data edits/commit/push. See existing chat/Ollama/role specifications and .ai latest entries.
