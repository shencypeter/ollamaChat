# 分類辨識數量 Badge Implementation Plan

> **For agentic workers:** 使用 superpowers:executing-plans 或 subagent-driven-development 逐項實作及驗證。

**Goal:** 各版本階段標題與正式繳交 ABCD 頁籤顯示有效分類 distinct count／有效分類總數。

**Architecture:** 沿用現有 annotations、原文驗證、ruleSnapshot 及 config fallback，以共用純函式計算與共用 Vue Badge 呈現。PhaseAnnotatedAnswer 增加版本階段標題與明確 hasFeedback，由四個版本檢視入口傳入；正式繳交頁籤另使用同一 Badge。

**Tech Stack:** Vue 3、Vitest、既有 Playwright Chrome 流程。

**Spec:** 本次使用者要求及位置確認；更新 .ai/elearning.md 作為現行規格。

## 限制與決策

- 使用者確認位置為「所選版本階段標題」與「正式繳交版本的 A/B/C/D 頁籤」，不新增主導覽各階段資料請求。
- 無 AI 回饋顯示「尚未分析」；已有回饋、零分類顯示 0/N，零有效分類顯示 0/0，不計百分比。
- 使用版本 ruleSnapshot，缺少時沿用既有 config fallback；不以現行設定取代已有快照（含空陣列）。
- 有效分類遵循 CaseClassificationRules.Enabled：啟用、排除 A2c/B2c、子碼父碼存在且啟用。舊前端資料未標 enabled 視為啟用。
- 分子用既有 validateAnnotations 對該版本原文驗證後的實際 codes，僅計有效且屬該階段的 distinct codes，不補父碼，不使用 UI 選取狀態。
- Badge 使用通知膠囊形狀與既有主題色，文字及可存取說明明確標示 AI 分類辨識涵蓋率，不代表正確率或作業成績。
- 不呼叫 LLM、不改 API／作業流程、不寫真實資料，不另開環境或 commit/push。

## 執行

- [x] 共用 coverage helper 與 Badge；先驗證重複／未知／停用／父碼／跨階段／失效原文／零類等測試。
- [x] 在 PhaseAnnotatedAnswer 加階段標題 Badge，從 CaseAnalysisChat、CaseStudentDraftHistory、CaseFormalSubmissions、CaseFormalPackages 傳入 AI 回饋狀態；正式快照頁籤放同一 Badge。StudioFeedback 沿用完成且版本相符門檻。
- [x] 驗證師生版本切換、歷史快照、尚未分析與零類、分類選取不影響數字；Chrome 桌面／手機版面與唯讀資料流程。
- [x] 前端 build、live7173 靜態成品核對、獨立 review，更新三份 .ai 及本計畫。

驗證：631 項前端、8 項 Chrome 全過；Vite build、diff check、獨立 review 與截圖視檢通過。實際 7173 login200 與 JS 路徑／SHA256 匹配，未重啟或 commit/push。
