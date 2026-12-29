# 中山醫學大學個案分析 AI 助教系統：架構與資料流程

本文件依 2026-12-09 分支原始碼整理部署單元、主要資料流與授權邊界；不以此推定服務或資料庫的即時狀態。

## 系統組成

```mermaid
flowchart LR
  U[瀏覽器使用者] --> V[Vue 3 / Vue Router]
  subgraph WEB[單一 ASP.NET Core 8 應用]
    S[靜態 SPA 檔案]
    C[JSON API Controllers]
    A[Cookie / CSRF / 課程授權]
    W[教學與案例工作流程]
    M[Session / Raw 記憶體暫存]
    X[Excel Writer]
    O[Ollama Client]
    S --> V
    C --> A --> W
    W --> M
    W --> X
    W --> O
  end
  V -->|同源 /api| C
  W -->|Npgsql SQL| DB[(PostgreSQL)]
  O -->|HTTP 請求| L[外部 Ollama 相容服務]
  X -->|下載回應| V
```

前端使用 Vue 3、Vue Router、Vite；後端是 ASP.NET Core 8，透過 Npgsql 直接執行 SQL，沒有 EF Core 資料層。
套件與組裝依據：[csproj](../../AiTeachingAssistant.csproj)、[package.json](../../ClientApp/package.json)、[Program.cs](../../Program.cs)。
Vite 輸出至 `wwwroot/portal`；ASP.NET 以 SPA fallback 提供頁面，未知 `/api` 路徑回 JSON 404。
開發時 Vite 可代理 `/api`，代理目標由 `API_PROXY_TARGET` 覆寫，見 [vite.config.js](../../ClientApp/vite.config.js)。

## 程式責任分層

| 位置 | 責任 | 代表入口 |
| --- | --- | --- |
| `ClientApp/src` | 路由、頁面、表單、版本比較、圖表與下載互動 | [main.js](../../ClientApp/src/main.js)、[api.js](../../ClientApp/src/api.js) |
| `Controllers` | HTTP 契約、認證標記、輸入／狀態碼與下載回應 | [案例 Controller](../../Controllers/CaseAnalysisChatController.cs) |
| `Services` | 領域授權、交易、流程、AI 封包與輸出驗證 | [CaseAnalysisChat](../../Services/CaseAnalysisChat.cs) |
| `Models`／`Options` | DTO、階段鍵、設定與容量邊界 | [CaseChatOptions](../../Options/CaseChatOptions.cs) |
| `Database` | 依序套用的 SQL schema 與資料遷移 | [遷移 runner](../../Services/DatabaseMigrator.cs) |
| `Configuration` | 各模型 profile、預設教學／分類定義 | [Ollama 說明](../ollama/README.md) |

大型案例流程拆為多個 `CaseAnalysisChat.*.cs` partial 檔；檔案分拆不代表不同服務或跨程序工作佇列。
Session 與 Raw 暫存位於程序記憶體，持久作答、正式交件及附件位於 PostgreSQL。

## 案例 AI 回合

```mermaid
sequenceDiagram
  participant UI as Vue
  participant API as CaseAnalysisChat
  participant DB as PostgreSQL
  participant LLM as Ollama
  UI->>API: 作業範圍、階段、requestId、內容
  API->>DB: 驗權、鎖定活動 session、檢查重複／pending
  API->>DB: 保存 pending、attempt lease、模型與規則／提示快照
  API->>DB: 提交交易
  API->>LLM: 本輪 system 與作答、profile 封包
  LLM-->>API: 模型輸出與 metrics
  API->>API: 完整性、引用／分類、長度驗證
  alt 成功且權限、session、lease 仍有效
    API->>DB: 新交易重驗並保存 completed 回饋
    API-->>UI: 保存後歷程
  else 模型或狀態失敗
    API->>DB: 依 attempt guard 標記 failed，保留提問
    API-->>UI: 錯誤與可重試狀態
  end
```

[Turns](../../Services/CaseAnalysisChat.Turns.cs) 在外部推論前提交資料交易；完成時重新驗證，避免過期或失權回覆覆蓋紀錄。
正式階段每輪獨立分析，重試沿當輪快照；一般 Raw 對話另有記憶體生命週期，不混入正式作答上下文。
[OllamaClient](../../Services/OllamaClient.cs) 提供有限的分類重試／回饋修復；[CaseAnnotationContract](../../Services/CaseAnnotationContract.cs) 驗證結構與原文引用，不能以格式通過推定內容正確。
[CaseChatModels](../../Services/CaseChatModels.cs) 只接受四個既有 profile，分別載入設定；學生使用預設模型，教學試用選模仍受後端授權。
課程提示詞可版本化保存；平台仍掌握 schema、傳輸、容量與安全邊界，見[模型提示處理](../../Services/CaseModelPrompts.cs)。

## 資料領域與不可變紀錄

| 領域 | 主要資料 | 關係與限制 |
| --- | --- | --- |
| 帳號／課程 | `app_users`、`portal_credentials`、`courses`、`course_members` | 帳號狀態、平台權限與課程角色分開 |
| 線上評量 | `assignments`、`submissions`、`submission_answers`、`submission_revisions`、`grades` | 正式修訂快照與評分版本關聯；未公布成績不直接公開 |
| 案例 AI | `case_analysis_sessions`、`case_analysis_messages` | 按課程、作業、本人、階段及 practice scope 隔離；保存 model／prompt／rule metadata |
| 正式交件 | `case_formal_packages`、`case_formal_package_stages`、`case_formal_package_reviews` | 每份交件引用精確 A–D 分析版本；重交與評閱保留歷史 |
| PDF／教材 | `course_resources`、`report_submissions`、`report_snapshot`、`report_previous_files` | 檔案內容為 DB `bytea`；小組歸屬依歷史快照 |
| 稽核 | `audit_events` | 記錄操作；Excel 匯出僅記錄範圍／筆數等中繼資料，不寫全文 |

來源：[001 基礎](../../Database/001_elearning.sql)、[003 提交修訂](../../Database/003_teaching_workflows.sql)、[037 AI](../../Database/037_case_analysis_chat.sql)、[045 整份交件](../../Database/045_case_formal_packages.sql)、[029 小組報告](../../Database/029_group_reports.sql)。
[049](../../Database/049_case_assignment_scopes.sql) 增加案例作業 scope 與索引；`assignment_id IS NULL` 是既有範圍，不等於所有作業。
學習歷程與成績匯出使用 repeatable-read 批次讀取，生成後重新驗權；容量超限明確拒絕，不靜默截斷。
依據：[LearningExport](../../Services/CaseAnalysisChat.LearningExport.cs)、[Gradebook Export](../../Controllers/GradebookController.Export.cs)與[匯出規格](../case-learning-excel-export.md)。

## API 邊界

| 路由群組 | 用途 | 來源 |
| --- | --- | --- |
| `/api/auth`、`/api/accounts` | CSRF、登入、首次初始化、密碼與帳號管理 | [AuthController](../../Controllers/AuthController.cs) |
| `/api/courses`、`/api/assignments` | 課程、成員、作業、提交與檢閱 | [Courses](../../Controllers/CoursesController.cs)、[Assignments](../../Controllers/AssignmentsController.cs) |
| `/api/courses/{course}/case-analysis` | 作答、重試、packages、學習統計／歷程／Excel | [CaseAnalysisChatController](../../Controllers/CaseAnalysisChatController.cs) |
| `/api/courses/{course}/case-analysis/rules` | 分類、教學指引與分模型提示詞 | [RulesController](../../Controllers/CaseClassificationRulesController.cs) |
| `/api/courses/{course}/gradebook` | 成績保存、公布及 `POST export` | [Gradebook](../../Controllers/GradebookController.cs)、[Export](../../Controllers/GradebookController.Export.cs) |
| `/health/live`、`/health/ready` | 最少存活／DB 遷移就緒訊息，不呼叫 LLM | [HealthChecks](../../Services/DeploymentHealthChecks.cs) |

表格是入口索引，不取代完整請求 schema。Development `/swagger` 提供契約；Production 停用，詳 [SwaggerDocumentation](../../Services/SwaggerDocumentation.cs)。

## 認證、授權與資料保護

Cookie 認證使用 HttpOnly；非 Development 要求 Secure，登入憑證驗證會重新核對帳號狀態與權限。
寫入 API 由 [ApiAntiforgeryFilter](../../Services/ApiAntiforgeryFilter.cs) 驗證 `X-CSRF-TOKEN`；[api.js](../../ClientApp/src/api.js) 使用同源 credentials，401 觸發重新登入流程。
[Program.cs](../../Program.cs) 設定登入與案例請求限流、API `no-store`、課程條件與 TA 能力限制；實際領域權限仍在各 workflow 重驗。
案例詳細請求檢視需要管理員、`engineering=true` 與課程 staff 條件；一般學生不取得封包檢視，不能把 UI 隱藏當成唯一隔離。
Markdown 經停用原始 HTML 與 HtmlSanitizer 清理，見 [MarkdownRenderer](../../Services/MarkdownRenderer.cs)。
Data Protection 的既有 ApplicationName／Cookie 識別屬相容性設定，品牌修改保持原值；部署金鑰與秘密管理見[操作與驗證](03-operations-and-validation.md)。
