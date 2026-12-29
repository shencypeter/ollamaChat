# 中山醫學大學個案分析 AI 助教系統：系統概觀

本系統把課程活動、案例分析、AI 文字回饋、正式繳交、教師評閱與學習歷程整合於同一網站。
目前實作以課程成員身分決定可操作內容，並將 AI 分析紀錄、正式交件與人工成績分開保存。
本文件記錄 2026-12-09 分支現況；詳細技術依據見[架構文件](02-architecture.md)。

## 使用者與責任

| 身分或權限 | 現行責任 | 邊界 |
| --- | --- | --- |
| 平台 `Administrator` | 帳號與平台管理；符合課程條件時使用工程診斷 | 平台管理角色不取代每個課程的成員授權 |
| 平台 `Member` | 使用本人有權限的課程與活動 | 建課資格以獨立的 `CanCreateCourses` 權限控制 |
| 課程 `teacher` | 教學設定、課程內容、學生歷程、評閱及成績操作 | 部分課程管理操作另限課程負責人 |
| 課程 `ta` | 協助教材、評量與教學工作 | 受各 API 的角色與 `ta_restrictions` 能力限制 |
| 課程 `student` | 使用已開放活動、本人作答、正式繳交及已公布結果 | 不能因知道識別碼而取得他人或跨課資料 |

平台與課程是兩層權限；同一帳號可在不同課程具有不同角色。
依據：[平台模型](../../Models/PortalModels.cs)、[課程管理](../../Controllers/CoursesController.cs)、[案例存取判定](../../Services/CaseAnalysisChat.cs)。
舊 `X-Portal-View` 學生視角 header 已由 [Program.cs](../../Program.cs) 拒絕，不能把歷史學生體驗文件當成現行入口。

## 功能地圖

| 功能領域 | 已存在的能力 | 程式或規格入口 |
| --- | --- | --- |
| 帳號與課程 | 登入、首次初始化、帳號權限、課程生命週期與成員 | [AuthController](../../Controllers/AuthController.cs)、[CoursesController](../../Controllers/CoursesController.cs) |
| 教材與互動 | 單元、檔案、影片、閱讀／觀看時間、討論與通知 | [單元 Controller](../../Controllers/CourseUnitsController.cs)、[教材說明](../course-materials.md) |
| 一般評量 | 線上測驗／作業、個人或小組 PDF、獨立考試 | [評量 Controller](../../Controllers/LearningAssessmentsController.cs)、[評量說明](../learning-assessments.md) |
| 案例分析 | 四階段獨立作答、AI 分析、修訂比較、分類標註 | [案例分析規格](../case-analysis-chat.md) |
| 正式交件與評閱 | 預覽 ABCD 各階段最新有效作答、整份提交、退回與確認完成 | [整份繳交規格](../case-analysis-packages.md) |
| 成績 | 人工登分、發布、課程彙總、Excel 匯出 | [GradebookController](../../Controllers/GradebookController.cs)、[成績規格](../gradebook.md) |
| 學習歷程 | 個人／全班統計、版本與正式事件時間軸、Excel | [匯出規格](../case-learning-excel-export.md) |

現行前端路由集中於 [main.js](../../ClientApp/src/main.js)，涵蓋個人首頁、課程、學生案例、教學歷程與管理後台。
`Views/` 與舊 JS／CSS 保留相容參考；現行頁面由 Vue SPA 提供，不應以 Razor 標題推定有獨立運作的第二套站台。

## 案例分析的主要流程

1. 教師開啟課程功能並設定可用作業、分類規則及各階段教學提示。
2. 學生在課程／作業範圍內，分別保存 A、B、C、D 作答並取得 AI 文字回饋。
3. 系統保存該輪內容、模型、規則與提示詞快照；重新作答形成可追溯的版本。
4. 學生確認各階段最新、未刪除且分析完成的作答，組成整份正式繳交；系統不接受任選舊版，草稿分析不等於交件。
5. 教師針對整份正式版本評閱，退回修改或確認完成；新交件保留前版關係。
6. 學習歷程顯示保存版本與正式事件，教師依授權範圍查閱或匯出。

依據：[回合處理](../../Services/CaseAnalysisChat.Turns.cs)、[整份寫入](../../Services/CaseAnalysisChat.Packages.Write.cs)、[歷程查詢](../../Services/CaseAnalysisChat.LearningHistory.cs)。
舊單階段正式繳交仍有歷史相容資料；不應把舊資料自動拼成新的整份交件。

## AI 與成績的界線

案例分析提供文字回饋及分類標註；分類辨識數或涵蓋率不代表分數、正確率或學習成效。
教師評閱與人工成績有各自流程，不能把模型回饋直接當成正式成績。
一般評量包含客觀題自動批改等能力，應依該評量的確認／公布政策解讀結果。

已保存項目的平均，是將有保存得分的項目正規化為百分比後等權平均；缺值排除、零分納入。
暫算總分在此平均上加上班級與個人調分；公布總分則以已公布項目得分另算平均、加上調分後保存為快照，不能把目前草稿平均視為已公布總分。
這與舊文件的加權描述不同，以 [GradebookPolicy](../../Services/GradebookPolicy.cs)、[GradebookController](../../Controllers/GradebookController.cs) 及[現行成績規格](../gradebook.md)為準。
[成績匯出](../../Services/GradebookExcelWriter.cs)沿用上述保存值與公布快照；畫面未保存輸入不會自動成為匯出成績。

學習歷程 Excel 與課程成績 Excel 是兩個入口：前者含七張紀錄表，後者沿所選成績欄位產生報表。
學習歷程匯出不含學生答案、AI 回饋或教師評語全文；詳細欄位與容量見[匯出文件](../case-learning-excel-export.md)。

## 通用品牌與既有領域的界線

產品名稱恢復「中山醫學大學個案分析 AI 助教系統」／CSMU e-Learning；採購文件保留通用名稱，ABCD 與原有機構規則不變。

| 保留項目 | 現況與後續討論界線 |
| --- | --- |
| ABCD 階段 | 仍為病前功能、疾病病程、功能評估結果、心理社會條件；階段代碼與歷史契約保留 |
| 教學與分類定義 | 使用既有 embedded 設定與課程版本化覆寫，並非任意領域 schema 編輯器 |
| 模型設定 | 四個 profile 保留各自提示、封包與參數相容性；更名不等於換模型 |
| 機構地址政策 | `StudentEmailPolicy` 保留既有機構網域常數與地址正規化方法，未改成可設定機構目錄 |
| 技術識別 | namespace、Cookie、Data Protection 識別及資料表不隨畫面品牌批次改名 |

領域依據：[AnalysisStages](../../Models/AnalysisStages.cs)、[分類定義](../../Configuration/CaseAnalysis/category-definitions.json)、[系統提示](../../Configuration/CaseAnalysis/system-prompts.json)。
地址依據：[StudentEmailPolicy](../../Services/StudentEmailPolicy.cs)；目前呼叫者包含[示範帳號工具](../../tests/PortalSmoke/DemoClassmateAccounts.cs)與[地址修正工具](../../tests/PortalSmoke/CsmuStudentEmails.cs)。
一般帳號建立沿 [PortalAccountStore](../../Services/PortalAccountStore.cs) 保存經修整的輸入地址；不能據上述工具推論所有登入都強制轉換網域。

## 本文件未宣稱的驗收

程式與合成測試不能證明模型判讀已可靠，也不能代替教學人員對代表案例、回饋品質與評閱一致性的確認。
正式部署、Linux 容器實跑、多執行個體、備份還原演練及正式無障礙驗收，須分別留下執行證據。
後續文件工作與驗證邊界見[操作與驗證](03-operations-and-validation.md)；這些事項尚不構成新的功能核定。
