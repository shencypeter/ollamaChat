# Stage Writing Guide Menu Implementation Plan

> **For agentic workers:** Apply this focused UI change inline; use independent review and verification-before-completion.

**Goal:** A／B／C／D 階段下拉選單加入「階段提示詞」，開啟現有階段說明編輯視窗。

**Architecture:** 既有 openPhaseSettings 接受 guide，先指定 settingsStage、nextTick 後開 writingGuideEditor；編輯器 stage 綁 settingsStage。原說明齒輪也走同一函式，以目前 mode 指定目標。

**Tech Stack:** Vue 3、Vitest、Playwright。

**Spec:** 使用者附圖及本輪「請幫我把階段提示詞也加入階段的 dropdown menu」；新增入口，原齒輪保留。

## Scope and checks

- [x] CaseAnalysisChat.vue 新增第三選單項目及正確階段分派；沿用教師權限、忙碌停用、既有 editor／API。
- [x] 擴充既有 CaseAnalysisChat.paladin.test.js：四階段開啟、保持 A 作答及選取、關閉焦點返回，從其他階段返回原齒輪仍開目前 A。
- [x] 擴充既有 studio-paladin-review.spec.js 選單情境；桌面／手機檢查三項選單、選定階段、草稿與焦點。保留原齒輪儲存／重新載入及學生唯讀情境。
- [x] 針對性 Vue／Chrome 回歸、Vite build、7173 bundle 核對，更新 .ai 三文件及交付補記。

## Constraints

保留上輪右上角 × 與 footer 無關閉的新介面；不切換作答階段、不自動寫入、不改模型／後端／權限。在目前工作區及既有 7173 執行，不另開環境、不 commit/push。

完成：先驗第三選單項缺席的預期失敗，再完成 guide 分派、settingsStage 綁定與原齒輪回到目前階段。144 項 Vue、10 項 Chrome、Vite build、diff check 通過，獨立 review 無問題；桌面／手機選單已視檢，7173 最新 JS 路徑及 SHA256 核對成功。未重啟、改 DB 或 commit/push。
