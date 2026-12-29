# AI虛擬助理技術案例分析系統：操作與驗證

本文件整理既有建置、驗證與部署入口，不表示已在本輪啟動服務、套用遷移或完成正式部署。
執行任何會改資料的工具前，先確認目標與授權；本輪品牌／文件工作不需要操作真實課程資料。

## 建置依據與環境

| 元件 | 儲存庫目前依據 | 操作注意 |
| --- | --- | --- |
| .NET | 主程式與測試 target 為 `net8.0` | 正式發布前須重新核對支援版本並安排升級驗證 |
| Node／npm | CI 使用 Node 22.22.0；前端使用 lockfile | 依現有工具安裝狀態選擇路徑，不以重新安裝取代盤點 |
| PostgreSQL | Npgsql 8；Compose 範例為 PostgreSQL 18 系列 | 範例版本不代表目前連線目標或已套用 schema |
| Ollama | 四份 `Configuration/Ollama` profile | endpoint、模型可用性與品質須在目標環境另驗 |

來源：[專案檔](../../AiTeachingAssistant.csproj)、[前端套件](../../ClientApp/package.json)、[CI](../../.github/workflows/dotnet.yml)、[Compose](../../compose.yaml)。
一般 .NET Build/F5 會先處理前端依賴與 Vite 建置；正常流程不應用舊 `wwwroot/portal` 成品掩蓋失敗。
`SkipFrontendBuild=true` 僅適合已另行建置並驗證前端的流程，不是忽略前端錯誤的開關。

在已配置依賴的開發環境，可從儲存庫根目錄執行：

```powershell
dotnet build AI_TeachingAssistant.sln
dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj
```

需獨立處理前端時，在 `ClientApp` 執行 `npm ci`、`npm run build` 或選定測試命令。
開發代理與輸出目錄見 [vite.config.js](../../ClientApp/vite.config.js)；啟動前另查既有程序與連接埠，不能把文件中的歷史網址當成目前狀態。

## 設定、秘密與模型

設定順序沿 base／環境、指定 profile、Local、runtime secret files、環境變數；profile 選擇在載入 profile 檔前完成。
依據：[Program.cs](../../Program.cs)、[DeploymentConfiguration](../../Services/DeploymentConfiguration.cs)、[CaseChatModels](../../Services/CaseChatModels.cs)。

| 設定鍵 | 用途 | 文件與交接方式 |
| --- | --- | --- |
| `ConnectionStrings__Portal` | PostgreSQL 連線 | 只記名稱與來源，不記完整值 |
| `Portal__BootstrapToken` | 空帳號資料庫的首次初始化 | 由授權人員私下提供，不預填瀏覽器 |
| `Ollama__Profile`／`Ollama__BaseUrl` | 選定模型設定／覆寫服務端點 | 四 profile 相容性分別保留，不交叉覆蓋修正 |
| `Deployment__SecretsDirectory` | runtime 秘密檔目錄 | 依目標環境與檔案權限配置 |
| `DataProtection__KeyPath`／`DataProtection__ApplicationName` | 持久金鑰與應用隔離 | 同一部署更新／還原應保持既有識別與金鑰 |
| `ReverseProxy__KnownProxies__0`／`ReverseProxy__KnownNetworks__0` | 明確可信代理陣列 | 依實際代理鏈設定；額外項目用 `__1`、`__2` 遞增索引，不使用純量值或信任任意來源 |

當未提供 KeyPath 時，程式保留原開發機金鑰儲存方式；有 KeyPath 時，ApplicationName 預設仍為 `CSMU.eLearning`。
此值不是畫面品牌，本輪保持相容；不可只因更名就替換現行部署的金鑰或驗證識別。
現有 Local 設定不屬公開文件，原檔仍被排除預設 publish／Docker context；不要將其值複製到 README、命令列或測試報告。
Windows 的 Visual Studio／CLI `FolderProfile` 明確啟用 `IncludePortalConnectionString=true`，在 `bin/Release/net8.0/publish/appsettings.Local.json` 產生僅含 `ConnectionStrings:Portal` 的部署設定（建置環境變數優先，其次來源 Local JSON）；缺值／格式錯誤使發佈失敗，不輸出內容。其餘本機設定與初始化密鑰不複製。未選 profile 的容器／CI 預設仍由部署端提供秘密；此模式不清除既有目的地設定，應使用不同輸出目錄。詳 [README 發佈操作](../../README.md#publish)。發佈不自動啟站或套用 Migration。
模型切換或封包修改另讀 [Ollama 手冊](../ollama/README.md)；本次文件起稿沒有呼叫真實模型。

## SQL 遷移與資料保存

儲存庫目前包含 001–049 SQL 檔；正常網站啟動不自動套用遷移。
[DatabaseMigrator](../../Services/DatabaseMigrator.cs) 使用 transaction、advisory lock 與 `portal_schema_migrations` ledger；[MigrationChecksum](../../Services/MigrationChecksum.cs) 處理內容與換行相容檢查。
`--inspect-database` 與 `--migrate` 是獨立命令模式；前者仍會連線查詢，後者會改 schema，必須先核對目標。
實際套用與備份步驟沿[部署手冊](../docker-deployment.md)，不以本次分支有 SQL 檔推定資料庫已更新。

資料庫保存學習資料與檔案 `bytea`；Session／Raw 對話在程序記憶體，重啟會失去暫存但不應刪除 DB 歷史。
備份範圍還包含 Data Protection keys 與安全管理的設定；不要虛構一個附件 uploads volume。

## Docker／Linux 準備

[Dockerfile](../../Dockerfile) 採前端、.NET publish 與 runtime 多階段建置，runtime 使用 UID 1654；[Compose](../../compose.yaml) 分開 Web、DB 與明確執行的 migrate。
[外部 DB overlay](../../compose.external-db.yaml) 支援已有 PostgreSQL 的部署形態；[.dockerignore](../../.dockerignore) 控制可進入 context 的檔案。
[health checks](../../Services/DeploymentHealthChecks.cs) 提供最少匿名訊息：live 表示程序存活，ready 核對 DB migration 集合及 checksum，不測 LLM 品質或可用性。

| 操作入口 | 目的 |
| --- | --- |
| [prepare-secrets.sh](../../deploy/docker/prepare-secrets.sh)／[init-db.sh](../../deploy/docker/init-db.sh) | 新秘密與空 DB 初始化準備 |
| [backup.sh](../../deploy/docker/backup.sh)／[restore.sh](../../deploy/docker/restore.sh) | 備份與空目標還原流程 |
| [smoke.sh](../../deploy/docker/smoke.sh) | 一次性堆疊的合成建置、遷移、匯出及還原驗收 |
| [nginx 範例](../../deploy/docker/nginx.conf.example) | TLS 反向代理配置參考，非已啟用服務 |

既有文件記錄本機未完成 Linux Docker 實跑；本輪沒有新增容器實跑證據，不能宣告容器權限、網路或 dump／restore 已驗收。
現有部署設計為單一 Web 實例；多副本與分散式 Session 不在本輪工作範圍。

## 測試分層與結果判讀

| 層級 | 執行入口／來源 | 可證明與限制 |
| --- | --- | --- |
| Vue 單元／元件 | `npm test` 或指定既有 test 檔；[package.json](../../ClientApp/package.json) | 互動與狀態回歸；mock API 不證明 SQL 正確 |
| 後端邏輯／writer | `dotnet test`；[測試專案](../../tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj) | 規則、解析、報表等；依實際執行／略過清單判讀 |
| DB 整合 | 明確提供 `FORMATIVE_TEST_CONNECTION` 的專用環境 | 涵蓋交易、範圍與授權；僅用合成資料與隔離 schema |
| 瀏覽器 | `npm run test:e2e`；[Playwright 設定](../../ClientApp/playwright.config.js) | 桌機／手機流程；需確認 fixture 與目標站，不能當成全真實後端驗收 |
| Docker smoke | 上述一次性 `smoke.sh` | Linux runtime 與備份還原；需實際執行才有結果 |
| AI 人工驗收 | [模型評估說明](../ai-tuning/03-evaluation-results.md) | 教學品質、代表案例與一致性；程式測試不能替代 |

日常先選受影響範圍，授權、持久化、成績與共用封包變動增加相關整合驗證，詳[測試原則](../testing.md)。
部分 DB 測試會標為 skipped，另有測試在未設連線時提早返回；因此僅看總通過數不能宣稱 DB 已驗。
Playwright 預設 `testMatch` 為 `studio*.spec.js`，`npm run test:e2e` 不等於自動涵蓋目錄內每個歷史 spec。
CI 定義 .NET build/test 與 Docker smoke，但 workflow 檔存在不代表本分支遠端已執行。

## 本輪驗證紀錄邊界

品牌修改前的基線為 **89 個檔案、710 項 Vitest 測試通過**，詳[本輪計畫](../superpowers/plans/2026-12-09-generic-ai-brand.md)。
這份技術起稿核對原始碼與文件來源；本文件不宣告改名後測試、服務健康、DB 遷移或真實推論成功。
最終品牌建置、Excel writer、瀏覽器與文件覆核結果由本輪[開發歷程](../../.ai/history.md)記錄。

## 後續文件可補主題

| 主題 | 建議下一份文件收斂的內容 | 尚需的證據或決定 |
| --- | --- | --- |
| 資料字典 | 欄位、索引、快照來源、保留與刪除規則 | 對照全部 migration 與現行查詢，不取真實作答作範例 |
| API 操作指南 | 合成請求／錯誤範例與精確權限矩陣 | 逐 API 核對現行 controller／workflow |
| 部署驗收紀錄 | 目標環境、版本、備份還原、容量與監控 | 實際 Linux 執行證據及維運政策 |
| 領域擴充說明 | ABCD、分類、機構地址與教材範本的可調／固定部分 | 使用者確認適用領域與變更範圍 |
| AI 品質報告 | 合成代表案例、失敗模式、人工評閱標準 | 教學人員核定評估方法及實際模型結果 |

以上是文件討論入口，不表示已核定新功能、排程、部署或模型品質承諾。
