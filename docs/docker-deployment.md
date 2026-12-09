# CSMU e-Learning：Docker／Linux 部署準備

本文件是校方環境未定前的部署準備，不代表正式部署已執行。沿用現有 ASP.NET Core、Vue、Npgsql／SQL Migration、PostgreSQL 與 Ollama 架構；不引入 EF Core、Kubernetes 或新的學習資料庫。所有命令由日後部署人員在確認的 Linux 主機執行。

## 本次檢查結果

| 項目 | 原狀態 | 補強 |
|---|---|---|
| Image | 無 Dockerfile | Node 前端／.NET SDK publish／非 root ASP.NET runtime 分階段建置 |
| Compose | 無 | PostgreSQL 18、單一 Web、獨立 Migration；可選外部 DB overlay |
| 機密 | Local 設定已排除 publish，但仍受 Git 追蹤 | `.dockerignore` 預設拒絕＋明確 COPY；runtime secrets／環境變數 |
| Ollama | 四個既有模型設定含開發端點 | `Ollama__BaseUrl` 覆寫同機／遠端；保留各 profile 相容參數 |
| 持久化 | 附件及正式資料在 DB，session／Raw 在記憶體 | PostgreSQL volume＋Data Protection keys volume；不虛構 uploads volume |
| 健康檢查 | 僅需登入的模型連線檢查 | `/health/live`、`/health/ready`；不呼叫模型 |
| Migration | 已有交易／鎖／checksum runner | 沿 `--migrate`；補 LF／CRLF 及已核對 mixed 換行相容 |
| 維運 | 無完整 Docker 操作文件 | 新裝、更新、備份、空目標還原及合成 smoke 腳本 |

**正式上線前的阻礙：** 本專案仍為 .NET 8，截至 2026-12-02 已結束支援。此次為維持既有行為保留該框架；校方正式發布前需另行升級受支援 .NET 版本並完成回歸，不能把現在的 image 範例當作已核定的安全上線基線。[Microsoft 支援政策](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)

本機沒有 Docker CLI／Engine 或 WSL 發行版。本輪只能完成設定靜態檢查、C# 編譯／測試與腳本語法驗證；完整 image build、容器權限、網路、health、dump/restore 尚需在 Linux Docker 實跑。CI 已增加同一合成驗收腳本，本輪沒有觸發遠端 workflow。

## 版本與部署邊界

### 2026-12-03 學習歷程 Excel 匯出

沿現有 image restore／publish 加入 ClosedXML 0.105.1（MIT）。固定欄寬及列高，不量測字型，不需 Excel、Windows／System.Drawing 或新 volume；報表在記憶體產生、HTTP no-store，不在 image 放報表或憑證。詳[功能、欄位及容量](case-learning-excel-export.md)。

`deploy/docker/smoke.sh` 已接上 `check-learning-export.py`：在原一次性 Docker 堆疊確認尚未初始化後建立合成教師、學生及課程，實際下載全班與個別 XLSX，檢查七張工作表（含測驗紀錄、一般作業紀錄）、文字學號、數值、原生日期、AutoFilter／凍結及無公式。認證值只走 stdin，cookie 為容器內暫存並清除；不呼叫模型。僅允許該 smoke 的獨立 project／scratch，不可對正式站執行。

```sh
# 在可用的 Linux Docker 主機；包含既有建置／Migration／備份還原驗收
sh deploy/docker/smoke.sh
```

本機仍沒有 Docker／Podman 或已安裝 WSL 發行版，僅執行腳本語法檢查，**尚未實跑此 Linux runtime 匯出驗收**。原 Ubuntu CI 的 .NET Test 會涵蓋 writer／OpenXML；沒有測試連線時 DB 整合測試會跳過，不能視為已驗證 SQL 授權或 Docker 實跑。

### 原部署版本邊界

- Docker Engine／BuildKit、Compose v2.24.4 以上、Linux `sh`、`openssl`、`curl`、`python3`、`sha256sum`。
- 建置 Node 22（須 22.22+）、.NET SDK／ASP.NET 8；使用 lockfile。正式發布應記錄 image digest，避免只靠可變 tag。
- PostgreSQL 範例固定 **18 系列**，對齊專案既有 18.x 記錄。18 版資料 volume 掛 `/var/lib/postgresql`，實際 PGDATA 為 `/var/lib/postgresql/18/docker`。不要改成 17 以前的掛載方式，也不要只換 major tag 直接使用原 volume。[官方 Image 說明](https://hub.docker.com/_/postgres)
- 單一 Web 實例；現有 session／Raw 對話仍為程序記憶體，重啟會清空暫存。DB 歷史不受影響。多副本、黏性路由或分散式 session 不在本次範圍。
- 校方 DNS、TLS、可信代理、CPU 架構、容量／GPU、DB 位置、備份保留與權限政策尚待確認；不預設已獲正式網路開放。

## 檔案與設定

- 根目錄 `Dockerfile`、`.dockerignore`、`compose.yaml`、`.env.example`。
- `compose.external-db.yaml`：校方已有 PostgreSQL 時使用。
- `deploy/docker/prepare-secrets.sh`：只建立新的秘密目錄，存在即拒絕覆寫，不列印值。
- `deploy/docker/init-db.sh`：僅空 DB volume 初始化 `portal` 非超級使用者；正式 schema 仍由 Migration 建立。
- `deploy/docker/backup.sh`、`restore.sh`：內建 DB 的協同備份與空目標還原。
- `deploy/docker/smoke.sh`：獨立、可清除的 Linux 合成驗收。
- `deploy/docker/nginx.conf.example`：供校方現有 TLS 反向代理參考，非自動啟用設定。

| .NET 設定／環境變數 | 用途 |
|---|---|
| `ConnectionStrings__Portal` | 完整 Npgsql 連線字串；也可由 `/run/secrets/ConnectionStrings__Portal` 載入 |
| `Portal__BootstrapToken` | 首位管理員初始化碼；建議用 runtime secret file |
| `Deployment__SecretsDirectory` | 容器設定 `/run/secrets`；Linux 預設亦為此目錄 |
| `Ollama__Profile` | `breeze`／`llama3`／`qwen`／`qwen25-omni`，於環境變數指定 |
| `Ollama__BaseUrl` | Ollama-compatible HTTP(S) endpoint，不含 `/api/chat` 等路徑 |
| `DataProtection__KeyPath` | `/var/lib/csmu/keys`，對應持久金鑰 volume |
| `DataProtection__ApplicationName` | 固定 `CSMU.eLearning`；同一部署重建／還原需保持 |
| `ReverseProxy__KnownProxies__0` | 容器實際看到的可信代理 IP；更多 IP 用索引 1、2… |
| `ReverseProxy__KnownNetworks__0` | 需要時設定明確 CIDR；不接受全網 `/0` |
| `ReverseProxy__ForwardLimit` | 預設 1；只涵蓋已核對代理鏈 |
| `AllowedHosts` | 校方網域加 `localhost;127.0.0.1`，供容器 health probe 使用 |

載入順序為既有 base／profile／Local → runtime secret files → 環境變數。Image 不含 Local。設定 profile 的選擇仍使用既有環境變數 `Ollama__Profile`，不要把它藏在稍後才讀取的 secret file。不要設空 `ConnectionStrings__Portal` 環境變數蓋過有效秘密檔案。

Compose `.env` 只存非機密參數與秘密檔案路徑。內建 DB 的完整連線字串由產生腳本寫入 `portal_connection`，內容不進 Compose environment／image history。若校方採環境變數管理，可在自己的 Compose override 的 `web.environment`／`migrate.environment` 傳入 `ConnectionStrings__Portal`，或由 `docker run --env-file /受保護的設定檔` 注入；不要將實值寫入命令列、Git 或支援紀錄。

## 秘密與 Image 邊界

```sh
cp .env.example .env
sh deploy/docker/prepare-secrets.sh
```

腳本需要 `openssl`，產生獨立隨機 DB 管理密碼、應用密碼、連線字串與初始化碼。`deploy/secrets/` 為 0700；檔案 0444 是為了 Compose bind secret 能讓容器 UID 1654 讀取，主機上仍由父目錄限制進入。Compose 本機檔案 secrets 不等於加密秘密庫；校方應保護磁碟與離線備份，或接既有秘密管理服務。[Compose secrets](https://docs.docker.com/compose/how-tos/use-secrets/)

既有 `appsettings.Local.json` 因先前明確要求仍在 Git，不在這次擅自移除；新 `.dockerignore` 預設拒絕所有檔案，再開放必需原始碼，另外明確排除 Local、`.env`、secrets、金鑰／憑證、DB dump、App_Data、.git、測試輸出及依賴目錄。Dockerfile 不使用 `COPY . .` 建置應用，也沒有接受密碼／API Key 的 build ARG。`context-audit` 是只用於合成驗收的中間 target，檢查 Docker 實際可見的 build context，不作發布 image。

首次管理員透過 HTTPS 登入頁的初始化流程建立。初始化碼只由授權管理者在主機私下讀取，不由應用自動傳給瀏覽器。資料庫有帳號後無法再次初始化；移除初始化碼的 Compose mount 前須同步調整 secret 宣告，不能只刪來源檔造成啟動失敗。

目前 Ollama client 沒有任意雲端服務的 API Key／Authorization 整合。不要把 API Key 塞進 URL、Dockerfile 或模型設定；若校方端點要求驗證，應先核定相容代理／憑證注入方式再實作。

## 同機與遠端 Ollama

在 `.env` 修改 `OLLAMA_BASE_URL` 後重建 Web 容器（不用重建 image）：

| LLM 位置 | 範例 |
|---|---|
| 同一 Linux 主機的 Ollama | `http://host.docker.internal:11434`；Compose 已加 `host-gateway` |
| 校方另一台 Ollama | `http://ollama.school.example:11434` |
| 已配置合法 TLS 的相容端點 | `https://ollama.school.example` |

`localhost` 在 Web 容器內是 Web 自己。主機 Ollama 若只聽 127.0.0.1，bridge 容器仍連不到，需由主機管理者配置可達介面與限制來源的防火牆。不要為了測試把 LLM 無限制公開到網際網路。

```sh
docker compose up -d --no-deps --force-recreate web
```

全域 `Ollama__BaseUrl` 會套用到四個 profile；端點需裝有選用的模型。不要設定共用 `Ollama__Model`，否則所有 profile 會變成同 tag，與各自 transport／token／sampling 不符。混合多台 LLM 主機時，可在部署自己的 Compose override **同時為 web/migrate** 唯讀掛載四份經核對的 profile JSON，並從 environment 移除全域 `Ollama__BaseUrl`；保留原相容參數，只調整所需連線。原四份專案 profile 沒有被本次改寫。

Health readiness 不依賴 LLM 在線，避免模型維護使登入與查閱歷程也判定故障。正式 LLM 可用性應在授權教師「模型測試」以合成文字另驗，不以本輪容器檢查聲稱臨床分類品質通過。

## 新裝與 Migration

以下預設使用 Compose 內建 DB；先調整 `.env` 網域／代理／LLM，完成 TLS 代理後才開放使用者。

```sh
docker compose config --quiet
docker compose build --pull web
docker compose up -d --wait --wait-timeout 120 db
docker compose run --rm --no-deps migrate
docker compose up -d --wait --wait-timeout 120 web
curl --fail http://127.0.0.1:8080/health/live
curl --fail http://127.0.0.1:8080/health/ready
```

`db` 首次空 volume 只建立 DB／帳號及 pgcrypto，應用角色 `portal` 是 DB owner，非 superuser；一般 Web 和 Migration 沿既有同一角色。校方若要分離 migration／runtime 權限，需核對完整 schema／function／sequence 權限後另配置，不能猜一組不足的 grants。

Migration 沿用交易、advisory lock 與 ledger；每次 `run migrate` 才執行，不由正常網站啟動自動升級，也不把 SQL 掛進 `/docker-entrypoint-initdb.d` 繞過 ledger。內建 init 腳本只會在空 volume 執行，既有 volume 不重建資料庫。Migration 完成前 ready 為 503。

Linux checkout 使用 LF；新 ledger 使用 canonical LF hash。舊 LF／CRLF 及五份已核對的 mixed 換行雜湊可相容，檔名與內容必須一致，舊 ledger 不回寫。實質 SQL 更動、未知混合雜湊仍拒絕，需保留來源 SQL 並人工核對，禁止直接清空 ledger 或改 checksum 跳過錯誤。

### 校方已有資料庫

將 `PORTAL_CONNECTION_FILE` 指向受保護的遠端連線檔，使用與伺服器憑證匹配的 Npgsql TLS 設定（如 `SSL Mode=VerifyFull;Root Certificate=...`，CA 檔須另唯讀掛載）。不使用 `Trust Server Certificate` 當作正式預設。

```sh
docker compose -f compose.yaml -f compose.external-db.yaml config --quiet
docker compose -f compose.yaml -f compose.external-db.yaml build web
docker compose -f compose.yaml -f compose.external-db.yaml run --rm --no-deps migrate
docker compose -f compose.yaml -f compose.external-db.yaml up -d --wait web
```

Overlay 取消 web/migrate 對內建 db 的依賴，內建 db 僅在明確 `local-db` profile 下啟用。不對未確認的校方 DB 執行此命令。本輪沒有接校方正式環境。

## TLS 與健康檢查

範例 Web 只 listen 8080，主機預設 `127.0.0.1:8080`。校方現有 Nginx／負載平衡器終止 HTTPS，參考 `deploy/docker/nginx.conf.example`；憑證與私鑰不進 image。Production 保持 Secure Cookie 與 HSTS，不能改為 Development 來繞過 TLS。

`TRUSTED_PROXY_IP=127.0.0.1` 僅安全預留值，**通常不是 Docker host bridge gateway**。管理者須核對容器看到的代理來源 IP，再設 `.env`。同機代理可先檢查：

```sh
docker inspect "$(docker compose ps -q web)" --format '{{range .NetworkSettings.Networks}}{{.Gateway}}{{end}}'
```

Gateway 值只是同機拓樸的候選，仍須驗證實際代理連線；多 hop 或外部代理不要照抄。Forwarded Headers 只信任明確 IP／CIDR，處理 X-Forwarded-For 與 Proto，要求兩者數量一致；範例代理會覆寫使用者自行帶入的 header。Host allowlist 包含真正網域及 health probe 的 loopback 名稱。模型較慢時，代理等待時間須涵蓋現有模型 timeout 與同請求可能的重試；範例1900秒不改模型本身額度。

| 端點 | 結果與用途 |
|---|---|
| `GET/HEAD /health/live` | 程序可處理請求為200；不讀DB／LLM |
| `GET/HEAD /health/ready` | DB可達、ledger與image的migration集合完全一致且checksum相符才200；缺少或較新版本皆503，最長約3秒 |

端點在 HTTPS redirect／登入前提供最少文字、不快取，不回傳連線字串、SQL錯誤或模型資料。Docker HEALTHCHECK 呼叫ready；Docker標為unhealthy不代表會自動重啟。DB outage或migration失敗應查原因，不能只無限重啟容器。

## 持久資料與備份

- `postgres_data`：所有帳號、課程、作答、AI版本、教師事件、分類／提示設定及 bytea 附件。
- `data_protection_keys`：Cookie／CSRF金鑰，固定application name；目錄由UID1654讀寫。重建不要刪除此volume。
- `App_Data` 只有開發機本機log；不把它誤當正式教材目錄。容器log走stdout，Compose有輪替限制。
- Raw/session記憶體不做持久化，備份也不包含這些暫存對話。

內建 DB 的停寫一致性備份（需排程維護窗口，並停止其他寫入者）：

```sh
docker compose stop web
sh deploy/docker/backup.sh /srv/csmu-backups/2026-12-02-release-before-update
docker compose up -d --wait web
```

腳本拒絕覆蓋既有目錄、拒絕Web仍執行，建立custom-format DB dump、keys.tar.gz、SHA256與版本資訊；失敗保留INCOMPLETE標記。DB dump 已包含bytea附件；秘密、`.env`、TLS憑證、image digest另行加密保存，不自動把密碼一起輸出。金鑰本身未在此專案另做靜態加密，需校方磁碟／秘密庫保護。只用這份單DB dump不包含叢集角色／tablespaces，也不是PITR方案；大量資料、RPO/RTO與WAL備份政策需校方另定。[PostgreSQL pg_dump](https://www.postgresql.org/docs/18/app-pgdump.html)

外部 DB 請用校方備份機制或版本匹配的pg_dump，搭配Web停寫與key volume備份。`backup.sh`／`restore.sh`明確只用內建`db`服務，不能誤用到外部DB overlay。

## 更新與還原

更新前先記錄原image digest、秘密與設定版本並完成可還原備份；預先建置或拉取新image，再進維護窗口：

```sh
docker compose build --pull web
docker compose stop web
sh deploy/docker/backup.sh /srv/csmu-backups/unique-pre-update-directory
docker compose run --rm --no-deps migrate
docker compose up -d --no-deps --force-recreate --wait web
```

任一步失敗先保留日誌與備份，不執行下一步。若Migration已提交，不能假設改回舊image就可相容新schema；採已驗證的forward fix，或以舊image＋對應完整備份恢復到**新的空目標**。不提供自動向下Migration。

還原在另一個新Compose project／空volume執行，使用可信備份、相同PostgreSQL主版本（或經驗證的升級目標），pg_dump工具不得比來源server舊。先恢復受保護的設定／秘密，建立空DB，**此時不要跑Migration或啟動web**：

```sh
# 在新部署目錄/.env設定新的COMPOSE_PROJECT_NAME，指向對應image與秘密。
docker compose up -d --wait db
sh deploy/docker/restore.sh /srv/csmu-backups/selected-complete-backup
docker compose run --rm --no-deps migrate
docker compose up -d --wait web
```

腳本驗SHA256，拒絕非空資料庫或非空keys volume，以transaction還原資料庫且不DROP原DB；保留portal ownership，恢復金鑰再執行matching image migration核對。若DB成功但key還原失敗，保留新目標供檢查，另建新的空目標重做，不把失敗一半的目標當可用。恢復登入、附件下載、各角色授權、正式版本及AI歷程後，才由校方切換服務入口。

**一般更新不要使用 `docker compose down -v`。** 這會刪除資料。唯一含此命令的是下節具獨立前綴的合成演練腳本，與正式維運程序分開。

## Linux 合成驗收與交付門檻

```sh
sh deploy/docker/smoke.sh
```

腳本強制Linux，建立 `csmu-docker-smoke-*` 獨立project、隨機秘密、18080本機埠及合成DB，不讀部署秘密或現有DB。驗實際build context排除機密、完整image建置、SPA及引用的JS、兩次Migration、UID1654、CSRF200、health與DB故障、合成bytea附件dump/restore、實際Data Protection key還原前後checksum及恢復後ready；不呼叫LLM。只清除此演練自己建立的volume與暫存目錄。CI `docker-portability` job執行相同腳本，無push／正式發布。

正式上線前仍須：受支援.NET升級、目標CPU實際建置／啟動、校方DNS/TLS/proxy/防火牆、外部DB TLS（如使用）、LLM模型與網路、磁碟容量／秘密保護、備份還原演練及RPO/RTO、監控與人工驗收。

本輪具體測試與未執行項目以 `.ai/history.md` 最新Docker紀錄為準。
