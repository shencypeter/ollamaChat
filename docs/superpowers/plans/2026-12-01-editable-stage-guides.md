# Editable course stage writing guides

**Goal:** Teachers edit the displayed stage core question, description, topic list and writing focus with defaults prefilled; students read the saved course-stage text and subsequent AI feedback receives it as bounded supplemental guidance.

**Architecture:** Extend the existing append-only rule version's teaching_guidance JSON with an optional writingGuide per stage. Use the same course lock and expectedVersion, retain fields when old teaching/category/model saves occur, and preserve existing DB constraint with an exact jsonb size precheck. No schema change, no rewrites of existing drafts or prompt snapshots. Defaults remain stage-guidance.json; fixed ABCD names and provenance notice stay protected.

**UI:** Right-aligned gear in the existing stage-guide summary, opens a modal; direct modal access guarded by the same teacher maintenance permission. Saved core question also updates the active phase tab. Keep draft and selected phase. Dialog focuses safely, confirms discarding changes and handles version conflict/reload.

- [x] Add failing workflow and backend persistence/authorization/payload tests.
- [x] Implement validated optional guide data, course save endpoint, read projection and protected prompt supplement without changing default/legacy requests.
- [x] Add guide editor, shared effective-guide helper, summary gear, live student/teacher views and focused dialog tests.
- [x] Verify builds, Vue, isolated backend persistence/upgrade and mocked Chrome desktop/mobile; update specs/history and only the 7173 environment.

Limits: core question 300 chars, description/focus 2000 each, 1–20 topics of 200 chars, total 16KB UTF-8 guide. Refuse invalid controls, malformed UTF-16 and HTML injection (render text only); use existing 66KB combined JSON storage limit. No clinical classification or scoring change; no production setting writes or model requests during validation.
