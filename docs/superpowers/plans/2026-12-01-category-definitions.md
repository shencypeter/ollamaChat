# Editable category definitions implementation plan

**Goal:** Load the existing terminology explanations into the teacher editor and use a shared configuration for the initial definitions.

**Architecture:** Move the existing explanations verbatim from the JavaScript helper to `Configuration/CaseAnalysis/category-definitions.json`. Vue reading aids and editor prefill share that file; ASP.NET Core loads the same embedded resource for new course rule defaults. Teacher saves continue through the existing append-only course rule API. Do not rewrite saved course rules, historical snapshots, tuned default prompts, or model profiles.

**Scope:** Defaults are initial editable content, not an assertion of clinical validation. Existing nonempty course descriptions take precedence. Renamed or custom codes do not inherit a definition by code alone. Existing blank descriptions can be prefilled at editing time; saving publishes them with the existing course version mechanism. No migration or data backfill is needed.

- [x] Add and run failing editor-prefill and backend-default tests.
- [x] Extract the existing text to one JSON source; connect Vue resolution, editor normalization, and backend defaults.
- [x] Verify professor changes flow through saved rules into new requests, while previous snapshots, retries, course isolation, and prompt defaults remain unchanged.
- [x] Run frontend build/tests, C# build/tests and isolated database checks; update the single 7173 runtime if needed and synchronize project records.

Validation: editor and backend defaults failed before implementation and passed after extraction. Existing professor text and renamed/custom categories remain distinct. 552 full Vue tests and 28 Chrome tests passed; 465 general backend tests passed with 119 DB-only skips, and the authorized isolated schema ran 135 related tests successfully before teardown. Test fixtures now read the deployed context/byte budgets; production model limits were not changed. The normal Visual Studio build passed and the verified 7173 process was replaced with the updated binary. No migration or production data backfill.
