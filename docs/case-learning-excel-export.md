# 個案分析學習歷程 Excel 匯出

2026-12-03。延伸現有教師學習歷程，不新增學習紀錄資料表、不改作業流程、不呼叫 LLM。本檔記錄欄位、資料來源、操作及驗證限制。

## 實作前盤點

- HEAD 為 `761eef4`（12/02 ui enhancements），前幾筆為 `ea02326`、`b61eb37`、`992a2d6`、`386ebd0`。12/02 後多作業、學習歷程、時間軸與 Docker 準備均有尚未提交的成果，本次保留這些成果；未 commit／push。
- 已有教師全班統計、已交／未交分組、搜尋／狀態／分頁、個別 ABCD 版本、時間軸、原文與 AI 回饋連結及 Diff。版本數包含已保存的等待／失敗／已刪除紀錄；正式次數使用 ABCD package。
- 現行技術為 Vue、ASP.NET Core 8、Npgsql／SQL，非 EF Core。課程與 `assignment_id` 精確隔離；NULL 表示舊版／未指定作業，不是所有作業。
- 分類涵蓋由既有 `CaseClassificationCoverage` 驗證原文範圍與代碼，再計算 distinct 有效分類；優先使用保存的規則快照。
- 原 Studio 另有 CSV 匯出，涉及不同功能及文字內容，沒有共用 XLSX 元件。本功能新增 ClosedXML 0.105.1，不沿用該 CSV 的資料範圍。

## 入口與 API

教師「課程 → 個案分析 → 學習歷程統計」及「個別學習歷程」標題下方有 **匯出 Excel**。

- 全班匯出使用最後一次成功查詢的搜尋、狀態及已交／未交分組；輸入框尚未按「查詢」的修改不影響匯出。涵蓋所有符合條件學生，不只當頁。
- 目前預設頁面為「已繳交作業」；需匯出未交同學時切換「尚未繳交作業」。未作答學生也有總覽列，明細不捏造空白版本。
- 個別匯出包含指定學生全部 ABCD 及所有保存版本，不受目前階段、頁碼影響。已有歷史且符合現有個別歷程授權的原修課學生亦可匯出；全班名單沿目前有效修課學生。
- 處理中停用按鈕；錯誤可重試。切換課程／作業／帳號／權限、離開頁面時取消並丟棄晚到結果。匯出遇 401／403／404 清除已顯示的學生資料。

```http
GET /api/courses/{courseId}/case-analysis/learning-export
    ?assignmentId={assignmentId}&search={姓名或學號}&status={狀態}

GET /api/courses/{courseId}/case-analysis/learning-export
    ?assignmentId={assignmentId}&studentId={studentId}
```

省略 `assignmentId` 只查 NULL 範圍。`status` 為 `all`（API 預設）、`hasSubmission`、`missing`、`submitted`、`returned`、`accepted`；搜尋最長 100 字。個別匯出不得混用非預設全班篩選。`page`／`pageSize` 不參與匯出。

回應為 `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` 與 attachment 檔名，`Cache-Control: no-store`。錯誤以 JSON 回傳；400 無效條件、401 未登入、403 無權限、404 找不到授權範圍、413 超容量、422 無法表示或不完整的資料。

檔名為 `個案分析_學習歷程_{課程名稱}_{作業名稱}_{yyyyMMdd_HHmmss}.xlsx`；個別另含學號。名稱片段移除跨平台非法字元並限制長度，工作簿內完整名稱保持。字串中的 CR／CRLF 統一為 LF，除此不截斷內容。

## 七張工作表及欄位

所有工作表繁體中文表頭、凍結第一列、AutoFilter、固定欄寬，明細無合併儲存格。ID 與學號為文字；數量為整數；時間為 Excel 原生日期值，明示 **Asia/Taipei（UTC+8）**；涵蓋率為數值比例及 `0.0%` 格式。缺值留白，不拿 0 代替未知。

| 工作表 | 一列的意義 | 欄位 |
|---|---|---|
| 班級學習歷程總覽 | 每位符合條件學生／本份作業 | 學生ID、學號、學生姓名、作業、修課狀態、目前作業狀態、正式繳交次數、教師退回次數、A／B／C／D 版本數、總版本數、已分析版本數、未正式繳交版本數、最後作答時間、最後正式繳交時間、最後更新時間；每階段最近分析版號、分類辨識數、有效分類數、分類涵蓋率 |
| 各階段分類涵蓋統計 | 每個保存作答版本 | 學生ID、學號、學生姓名、作業、階段、版本ID、版號、AI 分析狀態、作答時間、分析完成時間、模型、規則版本、分類資料來源、分類辨識數、有效分類數、分類涵蓋率、辨識分類代碼、辨識分類名稱、未辨識分類代碼、未辨識分類名稱 |
| 階段版本歷程 | 每個保存作答版本 | 學生ID、學號、學生姓名、作業、階段、版本ID、版號、作答時間、分析完成時間、AI 分析狀態、已刪除、刪除時間、模型、規則版本、內容關係、比較版本ID、比較版號、模型是否變更、曾納入正式繳交、分類辨識數、有效分類數、分類涵蓋率 |
| 作業繳交及審閱歷程 | 每次正式繳交／重交／退回／完成事件 | 學生ID、學號、學生姓名、作業、事件ID、事件種類、正式繳交ID、正式繳交版次、正式繳交時間、事件時間、審閱時間；A／B／C／D 作答版本ID及作答版號 |
| 測驗紀錄 | 同批學生在本課的線上測驗正式版本，或獨立考試目前紀錄；未開始者亦列狀態 | 學生、活動識別與名稱、來源、活動／學生狀態、資料依據、提交／快照識別、保存版號、可證實正式次數、提交／更新時間、評閱狀態、保存分數、已發布分數、滿分、評閱／發布時間、小組名稱 |
| 一般作業紀錄 | 同批學生在本課的一般線上作業正式版本，或個人／小組 PDF 目前紀錄 | 與測驗紀錄共用 metadata 欄位；不包含檔案、檔名、學生答案或評語全文 |
| 報表資訊及欄位說明 | 每項報表資訊或定義 | 項目、內容、說明；包含課程／作業識別與名稱、學生／搜尋／狀態範圍、產生時間、匯出筆數、全班摘要、資料來源、狀態／版本／分類／繳交定義與歷史缺漏 |

「目前作業狀態」即目前教師審閱狀態，不另產生不同的推測結果；逐次審閱結果由第四張的事件種類及審閱時間呈現。同一次正式繳交有多次審閱時保留多列，不能把第四張列數當正式繳交次數。

新增兩表的實際 22 欄依序為：學生ID、學號、學生姓名、評量ID、評量名稱、評量類型、評量狀態、紀錄範圍、目前繳交狀態、繳交ID、正式版本ID、正式版本／檔案版次、累計正式繳交次數、繳交時間、已知更新時間、評分狀態、已保存分數、已公布分數、滿分、評分時間、成績公布時間、繳交小組。分數為原生數值 `0.##`；不增加計分公式。

## 資料來源與統計定義

新增的「測驗紀錄」與「一般作業紀錄」範圍是**本課程、此次匯出的同批學生**，不受個案分析作業 ID 限制；搜尋與已交／未交分組仍以個案作業選定學生名單，不會改成一般測驗的繳交篩選。個別匯出只帶該學生。這些欄位是一般評量紀錄，與前四張的個案分析分類辨識分開，不改原 Dashboard 數字。

線上測驗及一般線上作業沿 `assignments`、`submissions`、不可變的 `submission_revisions`；有 `course_grade_items.source_assignment_id` 的線上評量沿現行系統視為測驗。個案與一般評量共用 assignments 目錄，不能只因活動曾用於個案分析就排除其一般提交；新表只讀一般提交，不把 case package／AI 分析當一般作業繳交。每個正式快照保留自己的版次、時間及最新保存評分／已發布評分；無正式快照則只列目前未開始／草稿等狀態。practice 排除。

PDF 作業沿 `report_assignments`、`report_submissions` 及繳交時 `report_snapshot` 成員。小組已交歸屬不使用目前小組名單推測；組員已發布個人分亦取本人快照。PDF 只輸出目前保存資料，檔案修訂版號不等於正式繳交次數；既有分數可能沿用先前檔案，不能聲稱與最新檔案綁定。獨立考試沿 `exams`／`exam_attempts`，只保存目前紀錄，其並行控制 version 不當作作答版次或繳交次數。未保存的歷史次數與評閱／發布時間留白。

一般評量「保存分數」與「已發布分數」分欄，0 保留數值、未知留白；它們是原評量分數，與個案分類涵蓋率不同。純線下人工登分沒有作答或繳交紀錄，本輪不納入兩張提交紀錄表。每張新增表上限 20,000 列，超限明確拒絕；查詢與原報表共用 repeatable-read 快照，audit 只加表筆數。

兩表的「目前繳交狀態」描述目前提交紀錄，可能已撤回；「紀錄範圍」與正式版本 ID／時間則識別當時的正式快照，兩者不可混為當時狀態。獨立考試沿現有單次交卷鎖定，已交可確認為 1 次，未交為 0 次；PDF 累計正式繳交次數保持空白。「已知更新時間」只取可用的保存／提交／評分／發布時間，不聲稱能還原未保存的完整變動歷程。

| 資料 | 既有來源／共用邏輯 |
|---|---|
| 修課名單、姓名、學號 | `course_members`、`app_users`；全班沿 active student 名單，個別沿 `LearningPerson` |
| 狀態、摘要、正式繳交／退回／版本數、最新有效分類 | `ReadLearningStatistics`、`LearningScopeCtes`；畫面與匯出共用，獨立彙總後 join，避免四階段及多次審閱放大計數 |
| 逐版順序、狀態、模型、內容關係 | `case_analysis_sessions`、`case_analysis_messages`；`LearningHistoryRanks`、`ReadLearningAnalyses` 與個別頁共用 |
| 分類分子、分母、代碼及名稱 | `CaseClassificationCoverage.Describe`；`Count` 亦走同一驗證路徑，排除停用、不適用及無效標註，重複代碼只計一次 |
| 正式事件 | `case_formal_packages`、`case_formal_package_reviews`；`ReadLearningEvents` 與個別頁共用，匯出不讀評語欄內容 |
| 當次 A–D 版本 | `case_formal_package_stages.analysis_message_id` 精確對應同學生／作業／階段版本編號；缺漏留白，絕不取最新版本替代 |
| 最後更新 | 原統計中的作答／分析／session 活動、繳交／審閱及刪除／還原 audit；因此不等於最後作答或最後繳交時間 |

- 一次匯出在單一 repeatable-read 快照批次查詢；不逐學生、逐階段或逐頁請求。相同內容比對使用分區 LAG，避免匯出大量版本時逐列掃描全文。
- 資料取自匯出當下；若學生在頁面載入後又有新活動，舊畫面與新報表可能不同，重新查詢即可核對。相同資料快照使用相同統計定義，不把瀏覽器快取當資料來源。
- `hasSubmission` 是曾有 ABCD package，包含目前已退回；`missing` 是沒有 package，包含只有草稿／AI 分析。摘要「目前已繳交」是待審閱＋已完成，與「曾經繳交」分組不同；摘要彼此有重疊，不得直接相加。
- 報表全班摘要沿 Dashboard，不受搜尋、分組或指定學生縮小；匯出學生數、版本數、事件數則是此次範圍。資訊表會說明兩者差別。
- 版本總數含等待、失敗、已刪除的保存作答。同一作答重試不新增版本；相同內容另送出可能新增版本，不能把版本數當修改次數或精確 LLM 呼叫次數。
- 最近有效分析是最近「完成、有回覆、未刪除」版本，可能不是最新作答。明細保留所有版本，失敗／尚未分析的分類值留白，完成但辨識不到分類保留數值 0。
- 分類分母使用該版本有效規則。已有快照用快照；無快照沿既有系統預設分類，明示「歷史快照缺漏」，不聲稱還原當時設定。全停用快照的分母為 0，涵蓋率留白，不能當缺快照。
- Excel writer 僅將 DTO 的 `Percentage`（0–100）轉成 Excel 比例格式；不重新驗證分類或另算統計。原一位小數精度保持。
- 正式次數限整份 ABCD package；舊單階段繳交不混入。未正式繳交版本數沿既有定義，已連結舊單階段提交的紀錄也不當草稿。

## 權限、資料保護與容量

僅本課合法教師角色可用；平台管理員身分本身不繞過課程授權。學生、助教與學生視角預覽不可用。後端沿現有 Access、assignment scope、LearningPerson 驗證，工作簿生成後再以新連線／交易確認教師與作業範圍後才提供檔案。

沿 `audit_events` 新增 `case_learning.exported` 動作，僅記範圍類型、作業ID、筆數、是否搜尋及狀態；不記搜尋原文、答案、姓名、檔案位元組或憑證。表示已完成產生並準備回傳，不保證瀏覽器最終保存成功。

不輸出學生原文、AI 回饋全文、案例內容、教師評語、模型 profile、提示詞版本／全文、API Key 或連線資訊。分類驗證需在查詢中瞬時讀原文，但匯出 read model 不保留原文。所有外部字串顯式寫為文字，無公式／超連結；學號保留前導零。

每次最多 **1,000 位學生、20,000 個案版本、20,000 筆個案正式事件，以及各 20,000 列測驗／一般作業紀錄**；在讀取報表內容前檢查，超過回 413，絕不靜默截斷。Excel 單格 32,767 字元／253 換行等容量或無效 XML 字元另檢查。報表在記憶體產生，不建立伺服器永久下載檔或報表管理模組。

## 套件與 Linux／Docker

固定使用 [ClosedXML 0.105.1](https://www.nuget.org/packages/ClosedXML/0.105.1)，[MIT 授權](https://github.com/ClosedXML/ClosedXML/blob/develop/LICENSE)。使用 .NET Standard 相容套件，不需安裝 Microsoft Excel。使用固定欄寬／列高，不使用圖片、`System.Drawing` 或 `AdjustToContents` 字型量測，避免依賴開發機字型。[ClosedXML 圖形引擎說明](https://docs.closedxml.io/en/latest/features/graphic-engine.html)

沿現有 multi-stage Dockerfile restore／publish 自動帶入套件，不改 image secrets 邊界。Ubuntu CI 原有 .NET 測試會執行 writer／OpenXML 測試；沒有 `FORMATIVE_TEST_CONNECTION` 的 CI 不代表資料庫整合測試已通過。

本機沒有 Docker／Podman 或已安裝 WSL Linux 發行版，因此本輪不能宣稱實際 Linux 容器執行通過。既有 `deploy/docker/smoke.sh` 延伸合成匯出驗收；在未來可用的 Linux Docker 主機執行，使用獨立一次性堆疊、合成師生及下載工作簿，不呼叫 LLM。見[部署手冊](docker-deployment.md)。

## 測試與已知限制

### 2026-12-03 一般評量合併驗收

新增 metadata reader 與五項隔離 DB 測試；writer 擴為 35 項，包含七表、原生分數、0／空白、名單限制、公式注入及新容量。最終合併 **96 項**後端／writer／分類通過、0skip，**34 項**相關 Vue 與 **3 項**最終桌機／手機 Excel 下載通過；獨立覆核及截圖視檢完成。測試僅合成資料，schema 已清除。

正常 MSBuild／Vite 通過（保留原 bundle 提示），7173 更新為 PID28700；登入與 readiness200、匿名匯出401/no-store、服務實際前端成品 hash 一致、stderr空。Docker 七表 checker 語法通過，仍無 Docker/Podman，因此未新增 Linux runtime 實跑聲明。

本次新增 `Services/CaseAnalysisChat.LearningExport.Assessments.cs`、`tests/AiTeachingAssistant.Tests/CaseLearningAssessmentExportTests.cs`，延伸原 metadata model／export query／writer、兩頁匯出說明、writer tests 與 Docker checker。API 及檔名沿用。PDF 未存逐版成績與可靠累計正式次數、獨立考試未存逐版歷史及評分／公布時間時保持空白；不將並行控制版本解讀為正式提交。

### 原五表功能驗收紀錄

測試使用合成資料／一次性測試 schema，不匯出真實學生資料。涵蓋全班全部分頁、個別及原修課學生、跨課／多作業／NULL 隔離、未作答／草稿、不同階段版本數、多次繳交／退回、失敗／0 辨識／全停用分類、快照變更及缺漏、不同模型、撤權、稽核、容量拒絕及快照一致性。Writer 驗證真正 XLSX、OpenXML schema、重新開啟、排序／篩選、字串／日期／百分比、缺值、精確 package 映射及無公式／外部連結。

2026-12-03 最終驗證：

- **24 項隔離 DB／API 測試通過**（16 項既有 Learning＋8 項新增匯出）。包含 57 位學生跨頁、20,001 版本／1,001 人明確超限、同時插入時的 snapshot 一致性、原修課學生、精確正式來源、真實 controller FileResult／no-store／學生視角 403；測試 schema 已清除。
- **29 項分類涵蓋測試、22 項 Excel writer 測試通過**。工作簿以 ClosedXML 重新開啟，OpenXML schema 驗證通過，實際套用排序／篩選並儲存重開通過；公式樣式字串、前導單引號、前導零、CR 正規化、超限／取消等皆驗證。
- **前端全套 689 項通過**；獨立 review 補上匯出失權後清除頁面資料的四項回歸，先紅後綠，最後 **36 項受影響測試再次通過**（與全套有重疊，不相加）。
- **17 項 Chrome 流程通過**：14 項原有學習歷程桌機／手機回歸＋3 項新增 XLSX 下載／錯誤重試。下載使用本次 writer 產生的合成工作簿，核對檔名、完整位元組、已套用分組／查詢、指定學生、無頁碼截斷。匯出按鈕桌機／手機截圖已視檢。
- 獨立 .NET 建置 0 warning／error，正常 VS/MSBuild 含 Vite 成功；保留既有大型 bundle 提示。Linux 驗收腳本通過 Python AST、Shell 語法及 Windows 拒絕入口檢查，**未跑容器**。
- 既有 7173 程序核對後由 PID 22840 更新為 **18416**；登入頁及 readiness 200，匿名匯出 401／no-store，部署的 ClosedXML DLL 存在、stderr 空。實際 `index-DJ0u1g3E.js` 與建置成品 SHA256 一致（`E63CB9A852298D412ED870395BF65C405A0D5C0ECA6126CA39CBB2A90CBD173F`）。重啟只清除既有記憶體暫存，不改持久學習資料。

重跑入口：

```sh
# 已完成 restore/build；DB 測試只可指向獨立合成測試 schema
dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj -p:SkipFrontendBuild=true --filter "FullyQualifiedName~CaseLearningExcelWriterTests|FullyQualifiedName~CaseClassificationCoverageTests"
cd ClientApp
node node_modules/vitest/vitest.mjs run src/components/CaseLearning.test.js src/components/CaseLearningExportButton.test.js src/api.download.test.js
```

Chrome 新增下載測試需先以 `CASE_LEARNING_EXCEL_ARTIFACT=1` 執行 writer 測試產生 `.codex-build/learning-export-synthetic.xlsx`，再將 `CASE_EXPORT_FIXTURE` 指向該檔並執行 `studio-case-learning.spec.js`。`CASE_UI_ASSET_ROOT` 可指向已建置 staged 前端；所有 API 由合成 fixture 攔截，不登入真實帳號。未提供 artifact 時只有新增下載測試會明示 skip，不能算下載驗收通過。

既有資料無法提供：每次失敗重試的完整模型／時間序列、輸入框未保存草稿、缺少快照時真實歷史分類定義、缺漏來源的原版本編號。姓名／學號沿目前帳號資料，非當年身分快照。不把內容差異或分類數變化解讀為學習成效；不增加自動評分或排名。未設新日期篩選、跨多份個案作業合併或全文研究資料匯出；新增兩表可包含同課多份一般評量。

工作簿固定包含：

> 本報表呈現學生於系統內的作答、修改、繳交及 AI 分類辨識歷程，僅供教師觀察學習狀態與教學研究參考。作答版本數、AI 使用次數及分類涵蓋率不直接代表學習成效、作答正確性或正式成績。

## 本次檔案

- 新增：`Models/CaseLearningExportModels.cs`、`Services/CaseAnalysisChat.LearningExport.cs`、`Services/CaseLearningExcelWriter.cs`、`ClientApp/src/components/CaseLearningExportButton.vue`。
- 延伸：`Models/CaseLearningModels.cs`、`Services/CaseAnalysisChat.LearningStatistics.cs`、`Services/CaseAnalysisChat.LearningHistory.cs`、`Services/CaseClassificationCoverage.cs`、`Controllers/CaseAnalysisChatController.cs`、`AiTeachingAssistant.csproj`、`ClientApp/src/api.js`、`CaseLearningStatistics.vue`、`CaseLearningHistory.vue`。
- 驗證：`CaseLearningExportTests.cs`、`CaseLearningExcelWriterTests.cs`、`CaseLearningExportButton.test.js`、`api.download.test.js`、`CaseLearning.test.js`、`studio-case-learning.spec.js`、`deploy/docker/check-learning-export.py`、`deploy/docker/smoke.sh`。
- 文件：本檔、`docs/superpowers/plans/2026-12-03-learning-excel-export.md`、`docs/case-analysis-chat.md`、`docs/docker-deployment.md`、`README.md` 與三份 `.ai` 持久化文件。

以上部分檔案在工作樹已因先前需求新增或修改；此清單是本輪涉及範圍，不代表其全部內容都是本輪建立。
