# Stage Guide Navigation Implementation Plan

> **For agentic workers:** Apply the focused change inline; verify with existing navigation tests and independent review.

**Goal:** 點選階段選單「階段提示詞」，先切到指定階段作答，再開啟該階段學生提示詞編輯視窗。

**Architecture:** guide 分支等待既有 chooseMode(stage, 'write') 完成；用明確完成結果與目標階段／課程／帳號核對，防止取消或過期切換仍開 editor。原 prompt／teaching 選單行為保持。

**Tech Stack:** Vue 3、Vitest、Playwright。

**Spec:** 使用者後續要求「先跳到 D 再連到 D 的學生提示詞」，取代前輪 guide 不切換作答階段的安排。

- [x] 擴充 guide 導覽與 chooseMode 完成結果；沿用未送作答離開確認，取消不切換、不開視窗。
- [x] 更新既有階段選單整合測試，驗指定階段、延遲載入／取消保護；原模型／教學入口保持不切換。
- [x] 補驗同階段已刪除回饋需先退出 trash 回作答，以及階段 GET 失敗時不開 editor；以既有載入結果判定完成，保持原錯誤提示。
- [x] 更新既有桌面／手機 Chrome 流程，確認 D 作答與 D editor 一致、關閉後留 D，原齒輪也開 D。
- [x] 針對性測試、前端建置、7173 成品核對、獨立 review，更新持久化規格及交付補記。

維持右上角 ×、既有 API／角色權限與學生草稿政策；不呼叫真實模型、不寫真實課程資料、不另開環境或 commit/push。

完成：先重現未切換、取消未阻擋與延遲未等待，再修正；review 的讀取失敗／同階段 trash 兩情境亦先紅後綠。148 項 Vue、10 項 Chrome、Vite build、diff check 通過，獨立覆核無剩餘問題。桌面／手機 D 導覽截圖已視檢；7173 login200 與新 JS 路徑／SHA256 核對成功。無重啟、資料寫入或 commit/push。
