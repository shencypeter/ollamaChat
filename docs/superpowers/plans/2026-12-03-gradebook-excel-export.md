# Gradebook Excel Export Implementation Plan

> **For agentic workers:** Use superpowers:subagent-driven-development or superpowers:executing-plans task-by-task.

**Goal:** 使用者已澄清真正目標為課程成績頁「匯出篩選成績 CSV」直接改真正 XLSX。

**Architecture:** 保留目前學生列、篩選項目欄與全課程總分語意；POST gradebook/export 只收精確項目 ID，伺服器沿共用 GradebookSnapshot 與 GradebookPolicy 讀權限內資料。沿既有 ClosedXML，不新增套件或重算第二套平均。

**Tech Stack:** ASP.NET Core 8／Npgsql／ClosedXML 0.105.1／Vue。

**Spec:** 本段即本次簡短設計；使用者明確要求現有 CSV 換 XLSX，毋須另開模組。七表學習歷程成果不刪改。

## Global Constraints

不改計分／公布流程、Schema、LLM；保持未提交成果、不 commit/push。只用合成測試。教師／TA 原讀取權限（包含封存課程、有限寫入 TA）保持；學生及學生視角拒絕。

## Review Focus

空篩選不可變全部項目；全課程總分不隨篩選重算；完整名單不受明細頁碼影響；過期下載不得送達換帳號或課程後頁面；學號文字／分數0與未知及公式注入安全。

## Tasks

- [x] 1. 共用 GradebookSnapshot／GradeFinal、POST request/report DTO，抽取原 Read 查詢並保持 JSON；新增 export endpoint 驗證本課 item IDs、讀權限、生成後重驗與 counts-only audit。後端測試先紅再綠。
- [x] 2. GradebookExcelWriter 產生單張「課程成績」，欄位沿原 CSV；原生數值、文字學號、凍結／篩選／欄寬。共用既有全課程平均＋調分，不新增公式。writer 測試先紅再綠。
- [x] 3. GradebookPanel 原按鈕改「匯出篩選成績 Excel」，POST ordered itemIds、沿 api downloadMetadata、處理中／錯誤及scope cancellation；UI／合成Chrome驗證。
- [x] 4. 隔離 DB/API＋writer＋原 policy／read 回歸、前端相關測試、正常 build；核對7173後hidden更新，驗readiness／匿名拒絕／成品。同步gradebook、README與三份.ai。

## Contract

POST `/api/courses/{course}/gradebook/export` JSON `{itemIds:Guid[]}`；明示空陣列只輸出身份與總分欄，缺值／重複／跨課ID回400。回真正XLSX及attachment/no-store。最多1000學生、500個所選項目、250000儲存格（含表頭），超限413不截斷。

`GradebookExportReport(CourseId,CourseTitle,GeneratedAt,Snapshot,ItemIds)`；writer只用snapshot已有學生、保存分數、全課程平均及finals。欄位：學號、姓名、每項「項目（滿分N）」及公布狀態、個人調分、暫算總分、已公布總分。未知空白、0數值保留。未儲存前端修改不匯出。

## Verification ledger

- Writer 15項、DB/API 5項均先紅後綠；含原policy共32項通過、0略過。隔離schema已清除。
- Vue 28項通過；最終Chrome 5項通過（新匯出4＋原matrix1），含1440／390px；合成xlsx成功重開及原生型別、凍結／篩選、下載位元組驗證。截圖視檢與獨立review完成。
- 正常MSBuild／Vite更新後7173 PID9540；login／ready200、匿名exportPOST401/no-store、stderr0。實際index-C_c3wE1I.js與成品SHA256一致。
- README、gradebook與三份.ai已同步。保留既有未提交成果，無真實學生資料／Schema／LLM操作或commit/push；Linux容器未實跑。
