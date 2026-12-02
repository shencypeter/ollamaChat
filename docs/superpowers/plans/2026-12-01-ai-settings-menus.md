# AI settings menus

**Goal:** Replace page-level edit buttons with a right-aligned classification gear menu and per-phase prompt/teaching-rule dropdowns inside teacher AI settings.

**Design:** Reuse the existing dialogs through optional headless triggers. Keep phase selection and editor target separate so opening B settings cannot discard an A draft. Menus use sibling buttons rather than nested buttons, viewport-positioned popups, keyboard navigation, Escape/outside dismissal and focus restoration. Reuse existing Lucide icons, theme variables, course/role checks and save APIs.

- [x] Add a failing teacher workflow test for menu placement, old-button removal, inactive-stage editing and draft retention.
- [x] Add the reusable accessible menu and headless dialog open methods; connect classification and ABCD menus without changing backend behavior.
- [x] Run dialog/menu/frontend tests, desktop/mobile browser checks and Vite build; verify the current 7173 assets and update specifications/history.

Students, TAs and teachers without maintenance permission retain their current access. Do not change prompts, model profiles, API contracts or database data.
