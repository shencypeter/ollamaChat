# UI terminology normalization

User-authorized scope: normalize visible Taiwanese Traditional Chinese and corresponding English wording throughout the existing platform. Implement directly in the existing dirty workspace; do not discard prior work, create another environment, commit, or push.

- [x] Establish `docs/terminology.md` with context-sensitive translations and exceptions.
- [x] Update Vue navigation, titles, forms, accessibility labels, dialogs, Dashboard locale resources and backend display errors. Preserve routes, enum values, API payloads, SQL, clinical classifications, prompts and grading/review behavior.
- [x] Update existing assertions and add focused terminology/permission checks only where meaningful. Review source against the captured pre-task baseline to verify protection boundaries.
- [x] Run frontend tests/build, backend tests/build and representative synthetic Chrome checks; inspect desktop/mobile UI. Use 7173 only; no real student submissions or LLM calls.
- [x] Update current specification/handoff entries, add the change manifest and verification results; preserve dated historical decisions.

Decisions: `accepted` displays as 已確認完成 without changing its value or transitions; student work uses 繳交 while chat uses 送出; all course roles use 成員, learner-only lists use 學生. Browser design IDs remain in code/specification but not rendered titles. No blanket replacement across prompts, historical records or clinical language.

Completed: terminology guide, context-sensitive UI/error changes, compatibility audit, build/tests/UI checks, current docs and handoff. No schema or prompt changes. See docs/terminology-2026-11-26.md.
