# 中山醫學大學個案分析 AI 助教系統

以 Vue 3、ASP.NET Core、PostgreSQL 與 Ollama 建置的案例分析系統，整合 AI 文字回饋、作答版本、正式繳交、教師評閱、學習歷程及課程評量。

系統使用「中山醫學大學個案分析 AI 助教系統」及 `CSMU e-Learning` 識別。先前通用名稱「AI虛擬助理技術案例分析系統」僅供採購文件使用；採購交付文件及其驗證證據保留原名稱與日期，不能當作目前執行畫面的品牌。ABCD 教學規則、帳號政策及模型設定沿用原有架構。

請由[技術文件索引](docs/technical/README.md)開始閱讀，包含[系統概觀](docs/technical/01-system-overview.md)、[架構與資料流程](docs/technical/02-architecture.md)、[部署與驗證基線](docs/technical/03-operations-and-validation.md)。文件為初稿，區分原始碼現況、歷史測試與待驗收事項。

下方保留原平台開發沿革；其中舊品牌、服務程序、網址、角色及測試數須依日期與現行技術文件判讀，並於操作前重新核對。

> 2026-12-03 課程成績原「匯出篩選成績 CSV」改為直接下載真正 Excel，保留目前篩選欄位、全部學生及全課程總分，學號保留前導零。詳見[課程成績匯出](docs/gradebook.md)。

> 2026-12-03 教師學習歷程 Excel 匯出：全班依已套用篩選匯出全部分頁，個別匯出完整 ABCD 保存版本；同一份檔案另含同課、同批學生的測驗與一般作業紀錄，共七張繁體中文工作表。沿現有保存紀錄，不含作答／AI 回饋全文。入口、欄位、權限、限制及驗證見[Excel 匯出說明](docs/case-learning-excel-export.md)。

> 2026-12-02 Docker／Linux 部署準備：已補多階段Dockerfile、Compose、runtime secrets、健康檢查、跨平台Migration及備份還原說明。**未執行正式部署；本機沒有Docker，容器實跑尚待Linux驗收；.NET8升級為正式上線前事項。** 詳[部署與維運手冊](docs/docker-deployment.md)。

> 2026-11-30 最新：教師可按課程、模型及ABCD階段編輯完整教學／分類提示詞，儲存直接生效。需047模型提示詞／原模型識別遷移（本機7173已套用），原歷史及模型profile保持。[操作及API規格](docs/case-analysis-chat.md)。

> 2026-11-30 後續更正：教師AI試用保留ABCD／AI對話與選模；課內教學規則儲存後直接套用學生後續分析。Raw恢復本課教師／助教，詳細工程診斷仍限管理員工程模式；模型profile及歷史保持。詳[現行說明](docs/case-analysis-chat.md)。

## 2026-11-30 Paladin review 更新

已沿用11/27整份ABCD交件，補強教師先選學生的正式／草稿檢視、兩類教學補充modal及管理後台「AI工程測試」。需沿既有遷移流程套用046（規則表新增相容欄位）；本機7173已套用。模型profile、原system與歷史快照保持，普通教師仍可ABCD教學試用；Raw／請求診斷限管理員及本人課程。[逐項對照、API、驗證與Demo](docs/paladin-review-2026-11-30.md)。

> 2026-11-27 個案分析改為ABCD獨立作答、選版彙整繳交、教師整份審閱，首頁待辦與歷史同步。需套用045；原phase歷史保留唯讀，不自動拼成整份。操作、資料完整性與驗收見[整份繳交](docs/case-analysis-packages.md)。

> 2026-11-26 全系統 UI 用語正規化：依臺灣大專院校情境統一「正式繳交」、「已確認完成」、「學生／課程成員」、「課程負責人」、「分類標籤／分類說明」與「公布成績」，移除介面設計編號。標準名稱、語意與相容性例外見[用語規範](docs/terminology.md)，驗證與異動清單見[本次交付](docs/terminology-2026-11-26.md)。只調顯示，保留既有 API、資料與提示詞。以下日期紀錄保留歷史效力範圍。

> 2026-11-26 首頁近期活動與待辦已整合個案分析正式交件／重交／接受／退回，保留完整歷史、精確版本導向及學生／教師隔離；沿用041／044，無新Migration。操作、API、驗收與限制見[個案分析Dashboard](docs/case-analysis-dashboard.md)。教師預設學生作答歷程，第二主頁籤為「教師AI試用」。

> 2026-11-20 個案分析已區分AI私人分析與學生正式提交，教師預設只審閱正式快照並可退回；分類預設不畫底線、支援多選與徽章局部hover，教師可維護課內版本化分類。需套用041–042；完整行為、設計假設、API及Demo步驟見[11/19會議修正](docs/case-analysis-2026-11-19-corrections.md)。此節取代下方舊版教師可讀全部AI歷程／學生可選測試模型的現行行為。

> 2026-11-17 教師／TA本人新回覆的效能彈窗新增「Ollama請求」，可看實際訊息、phase包裝、schema及options並複製payload。僅頁面暫存、無DB／log，學生及他人歷程不提供，舊回覆不重建。見[操作與驗證](docs/ollama/request-dialog.md)。

> 2026-11-17 目前依使用者指定改用 Taipei `rockn/Qwen2.5-Omni-7B-Q4_K_M:latest`（Profile=qwen25-omni）；IAN02 Qwen3／Llama3及Taipei Breeze設定保留。Visual Studio可選`https-Taipei-Qwen25Omni`或原三個模型選項，停止後再F5，全部只用7173。詳見[模型切換](docs/ollama/README.md)；Omni Raw仍512，正式階段已改獨立4096預算與精簡JSON，輸出截斷會明確報錯並保留原作答可重試。分類／教學品質仍需核對。

> 2026-11-16 教授四階段方法已整合至課內聊天及既有案例學習，新增原文分類底線／圖例／tooltip；需套用039。六份[調教與驗證文件](docs/ai-tuning/01-professor-rubric.md)記錄來源、編碼差異、[實際模型未通過項目](docs/ai-tuning/03-evaluation-results.md)與[UI](docs/ai-tuning/06-annotation-ui.md)。Breeze尚未通過臨床教學品質驗收，程式測試通過不代表模型判讀可靠。

> 2026-11-16 當學期依使用者確認改由系統日期產生，僅預設收起過往學期，不刪除或自動封存。`AcademicCalendar:CurrentTerm=null`採台灣日期、民國學年度，預設8月起上學期、2月起下學期（`FirstSemesterStartMonth`／`SecondSemesterStartMonth`可調整），例如2026/11為115-1；暑修仍可手動查詢。明確CurrentTerm仍可覆寫，舊課從學年／學期篩選查看。

> 2026-11-13 現行校名為「中山醫學大學個案分析 AI 助教系統」（CSMU Learn）。學生課程、教材與分組 UI 修正、影片專屬計時及分享登入返回見 [交付與驗收](docs/ux-corrections-2026-11-13.md)。新示範學生使用 `@csmu.edu.tw`；既有學生更名工具保留原密碼與資料。以下較早紀錄的文件計時說明已由本次規格取代。

> 2026-11-11 課程已加入版本化編輯、安全封存／空白草稿刪除，以及「課程 → 單元 → 教材／作業／測驗」架構；Migration 030 保留並回填既有活動。操作、權限與 Demo 流程見 [課程編輯與教學單元](docs/course-units.md)。

> 2026-11-09 已加入新測驗／作業及學生提問的紅色數字徽章、個人持久已讀與手機提示，教材複製連結改為固定 Copy 重疊方框圖示按鈕。需套用 025；詳見 [站內通知徽章規格](docs/notification-badges-spec.md)。

> 2026-11-13 登入後使用個人儀表板，整合跨課待辦、教師批改入口與我的學習歷程；右上帳號選單可返回 Portal。成績總覽／明細與小組評分介面已整合，11/15 操作及限制見 [UX 驗收紀錄](docs/ux-sweep-2026-11-13.md)。

> 2026-11-13 會議後續已補課程公告、跨課訊息／考試行程、紙本期中期末全班登分與發布、小組 PDF 選組批改及課程首頁進度。需套用 036，操作與設計假設見 [會議後續及 Demo 驗收](docs/meeting-followup-2026-11-13.md)。

> 2026-11-16 個案分析課程已整合五模式：Raw使用LangChain完整暫存記憶、無應用System Prompt／DB／正式統計；四階段保存原文、模型／Prompt版本、失敗重試及可重算往返，教師可查本課紀錄。037已套用並啟用兩門既有個案課，不新增AI分數。操作、驗證與服務端隱私限制見 [個案分析交付](docs/case-analysis-chat.md)。

> 2026-11-16 AI助教新增回饋輪次側欄、保留原文的修改與任兩版比較，以及逐筆Token／耗時效能彈窗。038已套用；舊效能未提供時不補造，新修訂保留來源與次數。操作與測試見 [回饋輪次與效能](docs/feedback-rounds.md)。

## 師生入口、示範登入與啟動步驟

課程導覽、唯讀學生預覽、逐人批改、成績發布、角色矩陣與開發示範以[師生入口指南](docs/course-portals.md)為準。舊學生練習及直接顯示平均的說明保留作歷史紀錄。

> 2026-11-09 資源互動已實作：教材分享連結、按讚／留言統計、本人與本課學員資源互動檔案、課程問答（未回覆即同課可見，教師／助教均可答覆），以及評量名稱、設定圖示與桌機／手機導覽調整。需套用 024；詳見 [規格與 API](docs/resource-interactions-course-qa-spec.md)。

> 2026-11-09 第一批會議功能已實作：教材授課日期／教師摘要與日期分組，以及課內匿名優良作業觀摩（助教準備、教師審查發布、雙方可撤下）。021–023已套用本機；逐案作答授權仍由教師確認，AI第二階段及通過／完課規則未擴充。詳見 [會議差距入口](docs/meeting-2026-11-06-gap-spec.md)。

> 2026-11-09 規格草案：[11/6會議差距與驗收入口](docs/meeting-2026-11-06-gap-spec.md)，分為匿名觀摩、教材授課日期／摘要及第二階段AI。僅規格，新增功能尚未實作；既有倍速內容時間政策保留。

> YouTube 回放可編輯逐字稿；影片門檻依播放速度換算有效內容時間（2倍速實看10分鐘計20分鐘），並保留實際時間與逐速度統計。020已套用本機。

> 2026-11-06 教材支援週次／主題標籤搜尋，以及 YouTube 課程回放嵌入、有效觀看時間與課內逐人統計；回放亦可設為測驗時間門檻。018–019已套用本機。詳見 [教材操作與限制](docs/course-materials.md)。

> 2026-11-03 implementation: courses are independent teaching groups with direct membership, groups and resources; sections and cross-course resource sharing are removed. Platform Administrator/Member and independent course-creation permission replace global teaching titles; teaching/student access follows each course membership. Migrations 015–016 are applied locally; pre-existing section data must be mapped before 016 (it fails closed). See [course implementation](docs/course-only-spec.md) and [permission implementation](docs/role-permissions-spec.md). Existing sessions must sign in again.

Development API documentation is available at `/swagger` after restarting the rebuilt service. It uses the existing login Cookie and automatically fetches CSRF tokens for writes; Swagger is disabled in Production. See [Swagger usage and verification](docs/swagger.md).


> 2026-10-29 最新補充：[課程管理與課程工作區](docs/course-hub.md) 已加回主導覽。課程資源、學員、小組、線上測驗、PDF 作業、成績與案例均以所屬課程串接，維持目前 S／T／A 與人工成績／文字 AI 的區分。

> 2026-10-29 現行站台：S1–S3a 學生案例學習、T1–T4 教師歷程／統計／匯出、A1–A6 管理；教授兼任管理者。新案例提供純文字 AI 回饋、不給分，舊資料保留但舊導覽不再顯示。另有線上／課後命題測驗與 PDF 報告作業，人工成績連動到加權成績管理。請先讀 [案例站台](docs/case-studio.md) 與 [測驗／PDF／成績管理](docs/learning-assessments.md)，下方原課程平台說明保留其歷史範圍。資料庫需明確套用 001–009；目前本機預覽仍為 http://127.0.0.1:5097 。

## 原平台開發說明（歷史沿革）

2026-11-13 grading update: course grade items now contribute equally after normalization to a percentage. Missing scores are excluded and zero scores count. Quiz question points remain configurable in the question editor. Existing published course totals remain snapshots until a teacher explicitly republishes them; historical item weight columns are retained for compatibility but ignored by current calculations.

An e-learning POC with a Teams-inspired collaboration workspace, light/dark themes, PostgreSQL-backed accounts and courses, individual assignment publishing/submission, and an AI teaching portal.

## Run locally

Requirements: .NET 8 SDK, Node 22.22+ LTS (or a supported newer LTS), PostgreSQL 16+, and the configured on-prem Ollama service for AI requests. Vue assets are bundled locally; the UI does not require a CDN.

As explicitly requested on 2026-11-09, `appsettings.Local.json` is tracked and includes the shared development database connection string and setup secret. Cloning either repository provides these local settings. Environment variables still override configuration (`ConnectionStrings__Portal`, `Portal__BootstrapToken`). Keep actual values out of Markdown, browser code, and command output. The redacted template remains in `docs/portal-config.example.json`. Default publishing excludes this source file; the opt-in FolderProfile exports only its Portal connection as described under Publish.

```powershell
# Visual Studio Build/F5 and normal dotnet build automatically restore
# changed Vue dependencies and rebuild the SPA before ASP.NET starts.
dotnet run --launch-profile http
```

Open http://localhost:5084 . On an empty account database, the login page offers one-time setup for the first professor. Use the initialization code from `Portal:BootstrapToken` in your local configuration, choose your email and a password of at least 12 characters. The token is never sent to the browser automatically. Setup is locked transactionally after the first account exists. No demo passwords or automatic role-switching are enabled.

Visual Studio Build/F5 uses the Node and npm bundled with its Node.js tooling when available, even when that directory is not on `PATH`; the project prepends that directory only for the frontend build commands. Command-line and CI builds fall back to `npm` on `PATH`, so those environments require a supported Node/npm installation. `npm ci` runs only when `ClientApp/node_modules/.package-lock.json` is missing or older than `package-lock.json`; Vite runs on every normal build so ignored `wwwroot/portal` assets cannot remain stale. A missing npm executable or failed Vue compilation fails the .NET build instead of launching old assets. `-p:SkipFrontendBuild=true` is reserved for workflows that have already built and verified the frontend explicitly.

Professors can create Professor / TeachingAssistant / Student accounts, create courses, and manage membership for courses they own. Course teachers and TAs can create/edit draft individual assignments, publish or close them, and review submitted answers. Students can save drafts, reload them, and submit once before the deadline. Both have access to their enrolled courses and the standalone AI portal. Course teacher/TA/student membership is distinct from platform account permissions. Students cannot create courses, enumerate platform accounts or view the staff roster API. Accounts are password-hashed; cookies are HttpOnly; API writes require an antiforgery header. Password changes sign out the current session.

For separate frontend development, run `dotnet run --launch-profile http` and `npm run dev` in `ClientApp`. Open http://127.0.0.1:5173 . Vite proxies `/api` to the backend; set `API_PROXY_TARGET` to override the backend address. Frontend routes use Vue Router history; ASP.NET serves the built SPA for page routes and keeps unknown `/api` routes as JSON 404 responses.

## Database

`Database/001_elearning.sql` contains the supplied domain DDL unchanged in meaning. Its outer transaction is handled by the migration runner. `002_portal_auth.sql` adds local credentials linked to `app_users`; course role definitions remain in `course_members`. The migration ledger tracks checksums and uses an advisory lock. Migrations do not run automatically when the website starts.

```powershell
dotnet run --no-launch-profile -- --inspect-database
dotnet run --no-launch-profile -- --migrate
```

The original two migrations were applied and committed to the supplied database on 2026-10-22; the server reported PostgreSQL 18.6. Re-running the migration command safely skipped both applied versions. No production user or course is seeded automatically. The connection string is read from configuration and is never echoed by the migration runner.

## Structure

- `ClientApp/`: Vue 3 single-file components, Vue Router, Vite, component/API unit tests and Playwright browser tests.
- `Controllers/`: authenticated JSON Web API for accounts, authentication, courses and AI.
- `Services/PortalAccountStore.cs`: PostgreSQL-backed accounts and password verification.
- `Services/ChatSessionStore.cs`: server-side AI conversation state, scoped to authenticated user and analysis stage.
- `Services/AnalysisStageInstructions.cs`, `AssessmentContract.cs`, `AssessmentResultParser.cs`: evidence-first rubric prompts, Ollama schema and validation.
- `Database/`: explicit transactional SQL migrations.
- `Views/` and the old `wwwroot/js/site.js` / `wwwroot/css/site.css`: retained legacy MVC reference; no controller routes render these views. The active frontend is Vue.

## API

| Route | Access / purpose |
| --- | --- |
| `GET /api/auth/csrf` | Establish request antiforgery token |
| `GET /api/auth/session` | Current authenticated user and setup availability |
| `POST /api/auth/bootstrap` | First professor only; requires configured setup token |
| `POST /api/auth/login`, `/logout`, `/password` | Sign in/out and change password |
| `GET/POST /api/accounts` | Professor-only account list/create |
| `GET /api/courses` | Current user's active course memberships |
| `POST /api/courses` | Professor creates a draft course and owner membership |
| `GET /api/courses/{id}/members` | Course teachers/TAs can read roster |
| `POST /api/courses/{id}/members` | Owning professor assigns or updates membership |
| `GET/POST /api/courses/{id}/assignments` | Course members list assignments; course staff creates drafts |
| `GET/PUT /api/assignments/{id}` | Member reads; course staff edits a draft |
| `POST /api/assignments/{id}/publish`, `/close` | Course staff changes publication status |
| `GET/POST /api/assignments/{id}/my-submission` | Student reads, saves or submits own answers |
| `GET /api/assignments/{id}/submissions` | Course staff lists submitted work only |
| `GET /api/assignments/{id}/submissions/{submissionId}` | Course staff reads submission/revision history |
| `GET /api/ai/configuration` | Model, stages, account-scoped chat state and memory setting |
| `POST /api/ai/send` | Review, compare or general chat |
| `POST /api/ai/memory`, `/clear`, `/stage` | Existing AI workspace controls |
| `GET /api/ai/health` | Check configured Ollama availability |

The AI portal preserves all four assessment stages, optional case reference, independent before/after scores, structured findings, general chat, the four memory modes, sanitized Markdown for chat and request telemetry. Drafts are held in the Vue component by stage and review/compare mode. Assessments do not import previous submissions; conversations are additionally isolated by authenticated account.

Professors and teaching assistants can expand the read-only Ollama inspection panel after a request to review the exact assembled request, HTTP status and corresponding raw Ollama JSON response. The backend removes every `thinking` field before returning this inspection, does not expose unparsed non-JSON response text, and never includes the inspection for students. Inspection data remains request/page scoped and is not written to chat history, logs or the database.

AI portal requests remain standalone practice and do not yet create submissions, answer revisions, evaluation runs or official grades in PostgreSQL. Those workflows need course assignments/questions and rubric records first; no fake foreign-key records are inserted. Individual assignment authoring, publication, draft saving, revision history, immutable submission and staff review are now implemented for P0. P1 now adds optional submission revisions and comparison, reusable course rubrics, manual grade drafts and explicit feedback release. Group work and AI integration into actual submissions remain later phases. See [P1 teaching workflows](docs/p1-teaching.md). See [P0 delivery notes](docs/p0-assignments.md).

## Tests

日常可先選受影響範圍，不必每次執行整套。AI作答介面使用`ClientApp`的`npm run test:case-chat`；教師學生預覽的桌面／手機流程使用`npm run test:e2e:case-preview`。完整回歸仍保留於合併／發布前執行；詳[測試分層與精簡原則](docs/testing.md)。

```powershell
dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj
cd ClientApp
npm test
```

Browser tests use a real local API and the PostgreSQL database. They create clearly identified temporary QA users and courses, and mock **only** AI generation responses to verify UI behavior without making inference calls. See `docs/vue-api-migration.md` for reproducible fixture preparation and cleanup. This UI verification does not establish LLM grading accuracy.

## Publish

```powershell
dotnet publish -c Release -o artifacts/portal
```

Publish restores Vue dependencies when needed, builds the frontend, and includes the generated assets. Publishing with `SkipFrontendBuild=true` requires an existing `wwwroot/portal/index.html`; missing assets fail the publish. Frontend source/dependencies and synthetic test data are excluded.

For this machine's configured folder deployment, select **FolderProfile** in Visual Studio's Publish page, or run:

```powershell
dotnet publish AiTeachingAssistant.csproj -c Release -p:PublishProfile=FolderProfile
```

Both use `bin/Release/net8.0/publish/`. The profile deliberately stores this literal relative path in both `PublishUrl` and `PublishDir`: Visual Studio also evaluates the profile outside the application project, where `TargetFramework` is unavailable and `MSBuildProjectDirectory` points at the profile directory. Update both paths together when changing the target framework. The shared profile opts into `IncludePortalConnectionString=true`: the pipeline writes a minimal published `appsettings.Local.json` containing **only `ConnectionStrings:Portal`**, taking `ConnectionStrings__Portal` from the build environment first, otherwise the local JSON file. Missing, blank or invalid configuration fails publishing without printing credentials. It does not copy `Portal:BootstrapToken` or other local settings, modify the source configuration, start a website, or apply database migrations. Runtime environment variables and managed secrets retain their existing precedence.

Plain `dotnet publish` without this profile keeps the default `IncludePortalConnectionString=false`; container/CI deployments should continue to provide their own runtime secrets. Use a separate output directory for that mode: it does not remove an existing settings file from a previously configured deployment. A bootstrap token, when required for an empty account database, must be provided separately. Authentication cookies require HTTPS outside Development. The current in-process session/cache setup targets a single-instance POC.

Pipeline regression checks: `tests/BuildPipeline.Tests.ps1` and `tests/PublishPipeline.Tests.ps1` (Windows/PowerShell; synthetic settings only).

## Independent LLM calibration evaluation

See [the evaluation workflow](tests/AssessmentEvaluation/README.md) for synthetic fixtures, schema/payload verification and human grading review. Production prompt `rubric-evidence-v2` contains no answer-specific key. The [calibration implementation report](tests/AssessmentEvaluation/IMPLEMENTATION.md) records the earlier live-model limitations; the Vue migration does not change that evidence.

## P1 assessment and teaching workflows

See [P1 policies, database changes, APIs and November 15 demo](docs/p1-teaching.md). Apply `Database/003_teaching_workflows.sql` with the existing migration command before running the updated API. Existing assignments retain their locked-after-submit behavior by default. New draft assignments can explicitly enable revisions and select a course rubric. Grades belong to a submitted snapshot and require explicit release before students can see feedback. This phase does not invoke AI grading.

## Student pre-submission formative AI feedback

The Vue assignment page now offers Save Draft, Ask AI, and Submit to Teacher/TA as distinct actions. AI evaluates a saved answer revision only, marks older feedback stale, and remains optional. Results are private to the owning student and never create or release official grades. Apply `Database/004_formative_feedback.sql` using the existing `--migrate` command before running the updated API. See [workflow, privacy, persistence and tests](docs/formative-feedback.md).

This currently covers private drafts before the first official submission. Existing post-submission P1 revisions remain direct immutable submissions. Questions need a configured analysis stage; no fallback to general chat is used. Standalone AI memory and staff-only request/response inspection remain separate.

## 2026-10-29：教師／助教學生體驗

教師與助教可切換學生視角，使用本人隔離的 practice 草稿、形成性回饋與提交，不變更帳號／課程角色，不計正式提交或成績。005 遷移新增 submissions.is_practice；原學生流程保留，staff 仍不能讀正式學生私人回饋。一般對話記憶另分 namespace，practice 不擷取或顯示原始 Ollama 診斷。完整政策、限制及驗證見學生體驗文件。

[學生體驗文件](docs/student-experience.md)

## 2026-10-30 學生體驗提交更新

本人學生視角現可提交目前線上／課後測驗、PDF 作業及案例練習；教學視角可從獨立本人練習紀錄人工評分測驗／PDF，再於學生視角查看練習成績。正式成績／統計隔離。此政策取代先前禁止練習提交敘述；操作、011 遷移與驗證見 docs/practice-assessments.md。

## 2026-10-30 客觀題自動批改更新

新提交的目前測驗由系統批改客觀題，多選採全對得分；教師只評申論，純客觀正式成績僅需發布，混合題待申論完成。練習沿用相同規則但與正式成績隔離。012 已套用，舊人工提交不追溯重算。詳見 docs/quiz-autograding.md。

測驗出題與閱讀頁提供題型配分組成表，申論題可保存教師限定的評分參考；013 遷移及操作見 docs/quiz-autograding.md（2026-10-30）。

## 2026-11-04 學習歷程與測驗教材門檻

學生可由「我的學習歷程」查看本人平台內跨課／學期修課、評量進度、待辦、正式提交及已公布成績。課程資源新增 PDF／圖片／MP4／WebM 閱讀器計時，測驗可逐教材設定最低有效秒數，全部達標並開始測驗後才取得題目／寫入作答。需套用新增017遷移，沿用001–016；不回填舊時間或改動歷史成績。正式／練習與跨課權限保留。計時政策、量測限制與後續範圍見 [學習歷程規格](docs/learning-history-spec.md)。


個案分析分類名詞的初始說明集中於 [category-definitions.json](Configuration/CaseAnalysis/category-definitions.json)，由前端與後端共用。教師可在「AI 助教設定 → 分類定義 → 編輯分類說明」帶入現有文字逐項修改，儲存後沿課程規則新版本生效，既有歷史快照不變。
