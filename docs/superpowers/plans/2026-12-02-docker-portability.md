# Docker 可移植部署準備 Implementation Plan

> 執行採 subagent-driven-development：沿現有架構補齊，獨立 review 與驗證後交付；不部署正式環境、不重啟目前7173、不commit/push。

**Goal:** 為校方未定 Linux 主機準備可重建的 image、Compose、設定、持久化、health、migration 與維運文件。

**Architecture:** 現有repo無Docker設定；保留.NET8/Vue/Npgsql/PostgreSQL/Ollama。Node22建前端→SDK8 publish→ASP.NET8非root runtime。Compose PostgreSQL18、單實例web及明確執行的migration；Ollama外部服務。秘密只在runtime注入。

**Spec:** 使用者2026-12-02 Docker準備九項要求，不執行正式部署。校方主機架構、DNS/TLS/proxy、DB位置、LLM/GPU與憑證政策未定，文件列驗收項目，不臆測已核准環境。

## 選擇及已知限制

- 沿既有SQL migration runner，不引進EF/Core、Kubernetes、內建GPU Ollama或重建資料庫架構。
- PostgreSQL18範例對齊README既有18系列；18的volume掛/var/lib/postgresql，明確禁止主版本降版還原／直接跨版重掛。
- 前端lockfile需要Node22.12以上，沿README採Node22.22+。既有.NET8已EOL，正式部署前需另行升級受支援版本與回歸，此次不暗中升級framework。
- 所有附件存bytea；持久volume為DB與DataProtection keys，Raw/session仍記憶體、不支援多副本。
- 可信proxy必須明確IP/CIDR，不信任所有forwarded headers。健康檢查獨立於HTTPS redirect及LLM，readiness檢查DB/已套migration。
- appsettings.Local.json因先前使用者要求已tracked，此次不擅改追蹤政策；build context與COPY allowlist雙層排除，不讀出秘密。
- `Ollama__BaseUrl`切換所有模型端點；不全域覆蓋Model/transport/採樣。現有API只支援Ollama-compatible，無任意雲LLM key整合。
- Migration canonical LF，保留已核對CRLF/mixed歷史雜湊相容；實質SQL改動仍拒絕，既有ledger不重寫。

## Tasks

- [x] 盤點現有建置、儲存、設定與CI；確認沒有Docker及可用本機engine。
- [x] Root：Dockerfile/.dockerignore/compose.yaml/.env.example、Linux backup/restore及check腳本、部署文件；機密排除規則與無密碼範例完成，實際image/context驗證留待Linux。
- [x] Runtime：runtime secret files→env precedence、DP persistent path/app name、explicit trusted forwarded headers、anonymous minimal live/ready probes（不呼叫LLM）；defaults不改目前dev模式。測試precedence/role-freehealth/failclosed proxy與readiness。
- [x] Migration：換行相容checksum helper及真實mixed hash manifest，runner沿交易/lock/ledger；測試LF/CRLF/mixed相容與內容改變仍拒絕。.gitattributes加SQL/sh LF。
- [x] 固定CI Node版本並加不push的Docker建置/合成DB smoke與backup/restore drill（獨立合成環境，這次不觸發遠端workflow）。
- [x] 靜態Compose/secret-context/腳本檢查、隔離輸出dotnet build與相關tests；實際Docker unavailable如實記錄，提供Linux驗收命令。
- [x] 獨立review與文件/.ai三份更新，原7173 PID20724與login200保持，production DB未操作。
- [ ] 校方環境確認後：受支援.NET升級與回歸、實際Linux Docker build／權限／TLS／網路／備份還原驗收；本輪未執行。

## 本輪驗證證據

- 隔離 Debug測試build與Release publish成功；586一般後端通過、154 DB opt-in略過，另1項group_test_隔離Migration交易回歸通過並清除schema。
- 五份shell逐檔語法、Compose／外部DB overlay／CI YAML靜態解析與約束檢查通過；這些不等於Docker Compose engine或容器實跑。
- 按Dockerfile COPY準備的隔離前端來源建置通過，既有bundle提示保持；Release成品含49份SQL、4份profile及SPA引用檔，排除Local。
- 獨立review修正跨目錄JSON COPY、PG暫存socket readiness競態、較新DB ledger、smoke CSRF200／真實DP key與SPA檢查。
- 無Docker／WSL，尚無實際容器證據。已備妥 `sh deploy/docker/smoke.sh` 與CI job，不觸發遠端執行、不正式部署、不重啟目前網站。

## Review focus

- secret被COPY到builder層或context、空環境變數覆蓋secret file、profile endpoint意外覆蓋不同模型compat設定。
- Linux SQL換行與已套ledger、未知混合hash不能被當安全既有變體。
- Production HTTPS reverse proxy、健康探針redirect、偽造forwarded headers、DP keys不可寫。
- PostgreSQL18 volume path、backup包含bytea但不含角色／secrets、restore只到明確空目標。
- 無Docker實跑不可宣稱已通過容器／正式部署驗收。
