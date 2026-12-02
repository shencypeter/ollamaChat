# Shared category definitions in Ollama requests

**Goal:** Include configured category explanations in the model's classification context for every new stage attempt, including courses that have not saved rules.

**Architecture:** Resolve missing default descriptions from the existing shared configuration only for current composition/new-turn snapshots. Extend the existing catalog renderer through an explicit current-default option, preserving legacy prompt reconstruction. Reuse the existing enabled-code enum, transport profiles, teacher overrides and snapshot persistence; never repeat the full definitions in every annotation slot.

- [x] Add failing HTTP-payload tests for default/custom instructions, all four profiles, and normal/slot annotation output; check teacher precedence and Raw isolation.
- [x] Connect current prompt composition and saved new-turn rule snapshots to the same effective definitions. Preserve saved prompt snapshots and legacy retry behavior.
- [x] Run backend and isolated database regression checks, verify unchanged model profiles, rebuild the single 7173 environment and update specifications/history.

No new API route, schema, migration, model-name tag or automatic clinical decision is introduced. Category explanations are model input; classification remains the model's task.

Validation: 12 new HTTP-payload cases failed for missing descriptions before implementation and passed afterward; 478 general backend tests passed with 120 DB-only skips, and 149 related checks passed in a disposable schema that was removed. Existing golden template hashes and four profile hashes remain unchanged. Capacity/permission/selection fixtures now use deployed budgets without changing explicit low-budget tests. The normal VS build succeeded and 7173 was updated with login 200, anonymous rules 401, matching assets and no stderr. No real model requests or production rule/data writes were made.
