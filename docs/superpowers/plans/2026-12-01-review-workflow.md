# 12/01 review workflow implementation

**Source:** User attachment 0fbcfdef-aba7-4685-9eef-e26cbc4ed83e/Pasted text.txt.

**Confirmed gaps:** Manual ABCD selection allowed by backend; package comments publish append-only events immediately; Dashboard mixes case and ordinary todo card; settings modal close actions remain in headers. Existing independent phase attempts, immutable package stages, history compare/revise, role scope and review activity events remain.

- [x] Backend: resolve newest nontrashed original attempt per phase with existing history rank, block pending/failed latest, optional preview freshness ids, immutable/idempotent package snapshot; reject manual historical selections.
- [x] Private review draft per package: upsert mutable draft with version guard and staff-only projection; transactional accept/return publishes textarea, clears draft; retain all previous published review records. SQL048 extends actual PostgreSQL architecture, not attachment's incorrect SQL Server assumption.
- [x] Student UI: 繳交預覽 automatically renders server latest in existing responsive four/two/one columns, no selectors/editors; refresh entering; expectedLatest sent for stale preview rejection; historical exact snapshots unchanged.
- [x] Teacher UI: 暫存評語 and backfill; preserve on ABCD switch; no draft timeline, decisions publish current textarea; terminology cleanup scoped to case analysis.
- [x] Dashboard: separate server-scoped ordinary and case metrics, direct actionable review routing, pending remains after draft save, events retain public history.
- [x] Settings close footer; distinguish valid no-classification success from empty/malformed/provider failures without prompt or compatibility rewrites.
- [x] Serialized builds, authorized isolated group_test upgrade and lifecycle/permission tests, Vue and mocked desktop/mobile E2E; apply necessary migration and only7173; update existing specs and final requirement table.

Assumptions: “latest” means latest nondeleted attempt itself must meet existing completed-feedback condition; never silently submit an earlier success if a later attempt is pending/failed. Draft shared per submission among authorized graders with optimistic version protection. Old public comments stay public historical data, never relabeled as private. No real model/student data in tests; no automatic clinical scoring, new reminders, unrelated modules or re-theme.
