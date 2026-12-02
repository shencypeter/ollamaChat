# Dialog Close Icons Implementation Plan

> **For agentic workers:** Use superpowers:executing-plans for this single UI task; run a final independent review.

**Goal:** 將四個 AI 設定 dialog 的關閉入口統一為右上角 ×，移除底部關閉按鈕。

**Architecture:** 原生 dialog 與既有 close handler、ref、data-action 保持，按鈕搬至標題列並使用已安裝的 Lucide X。與既有作答比較／分析細節的 44px 關閉控制項一致，標題可換行，按鈕不折到下一列。

**Tech Stack:** Vue 3、Lucide、Vitest、Playwright。

**Spec:** 本次使用者明確要求「右上角一個 x」及「下方的關閉按鈕就不要了」；取代 .ai/elearning.md 12/01 設定視窗關閉鈕在 footer 的安排。

## Constraints and review focus

- 僅改 CaseClassificationRules、CaseModelPrompts、CaseTeachingRules、CaseWritingGuideEditor 的顯示及相關現有測試；其餘 dialog 已有右上角 ×。
- 保持未保存處理、Escape、Tab 焦點循環、焦點返回與 saving 停用；不改儲存 API、規則或模型設定。
- 手機長標題不擠掉 ×，深淺主題皆可辨識，按鈕具有「關閉」可存取名稱。
- 在現有工作區及既有 7173 驗證，不另開環境、不 commit/push，保留本次帳號維護文件紀錄。

## Task 1: Move the existing close controls

- [x] 將四個既有關閉按鈕移至 header，採 X 圖示、44px 點擊區與不可換行的標題列；移除 footer 關閉控制項。
- [x] 調整四份既有單元測試的關閉位置與第一／最後焦點，保留原離開／儲存保護測試。
- [x] 執行四份設定單元測試及選單／整合回歸，執行 Vite build。
- [x] 使用既有合成 API Chrome 情境檢查四種 dialog 桌面／手機位置、無底部關閉、關閉／Escape、焦點返回、未保存處理及原儲存流程；視檢截圖。
- [x] 確認 7173 提供新 bundle、獨立 review、diff check，更新三份 .ai 及目前交付說明。

## Execution record

盤點完成：四種設定 dialog 的底部關閉由 12/01 調整而來。保留既有關閉語意：模型提示詞／階段說明有未保存確認，分類／教學規則沿原處理，不藉版面調整改寫流程。此變更可逆且範圍明確，按使用者指示直接執行。

完成：四檔 Vue 修改，既有四份元件測試更新且 33/33 通過，選單／整合 120/120 通過，Chrome 8/8 通過。初輪分類 header padding 斷言修正後全過；四種 dialog 截圖已視檢，獨立 review 無剩餘問題。Vite 成功，7173 login200 及 JS 路徑／SHA256 對應新成品。同步三份 .ai 與原交付補記，保留先前帳號維護文件，未重啟／commit／push。
