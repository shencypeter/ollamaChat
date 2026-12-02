## 2026-12-01 個案分析流程用語（取代舊選版及公開暫存）

| English concept | 中文顯示 | 使用情境／避免舊用語 |
|---|---|---|
| Submission preview | 繳交預覽 | 自動預覽最新ABCD；不再稱彙整繳交或提供選版 |
| Confirm submission | 確認繳交 | 一次交給教師；避免整份繳交 |
| Submission history | 繳交紀錄 | 歷次正式快照；避免整份繳交紀錄 |
| Save private review draft | 暫存評語 | 只有審閱者可見；不是新增公開評語 |
| Mark complete / Return | 確認完成／退回 | 此時發布目前評語；避免整份確認／整份退回 |
| Response history | 歷史作答 | 教師查閱學生作答；不把真正AI回饋改稱歷史作答 |

Dashboard英文資源保留First submission／Resubmission／Marked complete／Returned及對應中文；所有內部route、enum及資料識別值維持。舊公開評語的歷史名稱可保留時間脈絡。

> 2026-11-27 新增：彙整繳交（選齊ABCD版次）、整份作答／整份繳交紀錄；確認完成與退回皆針對整份，舊階段紀錄唯讀。見[整份規格](case-analysis-packages.md)。

# CSMU Learn 用語規範

適用於目前 Vue 介面、無障礙名稱、後端顯示訊息及操作文件。以臺灣大專院校教學情境為準；程式識別碼與資料庫值不因本規範改名。2026-11-26 建立。

| English concept | 標準中文顯示名稱 | 適用情境 | 避免的舊用語／語意區分 |
| --- | --- | --- | --- |
| Course owner | 課程負責人 | 原 owner 身分專屬的管理權限 | 課程擁有者；不等於每一位授課教師 |
| Platform administrator | 平台管理員 | 平台帳號、系統管理權限 | 管理教授；教授身分不自動代表管理權限 |
| Student | 學生 | 修課者、作答者、學生名單 | 學員；教師、助教不包含在此稱呼 |
| Course member | 課程成員 | 同時包含學生、教師、助教的名單 | 不將整份混合名單稱為學生名單 |
| Former course student | 原修課學生 | 已非目前有效學生但保有原紀錄者 | 歷史學員；不推定一律為退選 |
| Student profile | 學生資料 | 學籍與個人基本資料 | 學員檔案 |
| Resource interaction history | 教材互動紀錄 | 教材點閱、觀看、按讚、留言紀錄 | 不與學生基本資料同稱學員檔案 |
| Workspace | 依功能使用：系統／課程內容／單元內容 | 登入、課程與單元頁面 | 登入工作區、課程工作區、單元工作區；保留內部 workspace 類別名稱 |
| Analysis attempt | AI 分析紀錄 | 學生一次作答及其 AI 分析回饋 | 不將每次獨立分析稱為聊天室；#N 保留既有編號 |
| Send chat message | 送出訊息 | 自由 AI 聊天 | 不稱繳交作業 |
| Request AI analysis | 送出分析／取得 AI 回饋 | 非正式交給老師的 AI 分析 | 不與正式繳交混同 |
| Submit to instructor | 正式繳交／繳交給老師 | 學生選定已分析作答交給教師 | 正式提交；同一區塊不必每句重複正式 |
| Resubmission | 重新繳交／修正後繳交 | 教師退回後再次交件 | 重新正式繳交 |
| Submission history | 歷次繳交紀錄 | 正式繳交的獨立版本及快照 | 正式版本歷程；AI 分析 #N 與繳交第 N 版不同 |
| Submission roster | 作答繳交情形 | 全班已交、未交與審閱狀態 | 交件名冊 |
| Awaiting review | 待審閱 | 最新 submitted，教師尚未處理 | 閱讀不等於完成審閱 |
| Accept / accepted | 確認完成／已確認完成 | 原 accepted 教師審閱決定 | 接受此版本／已接受；不是已收件、合格、通過、自動評分或公布成績。仍可退回，原狀態轉換不變 |
| Return for revision | 退回修改／已退回 | 教師填寫原因要求修正 | 與單獨儲存評語分開；原因／理由欄位統一退回原因 |
| Linked assignment | 對應作業（選填） | 作答對應同課既有作業 | 關聯作業；不改 AssignmentId 或關聯規則 |
| Classification badge | 分類標籤 | 原文中的 A1 等分類代碼及顯示模式 | 編碼徽章；不代表成就、分數或臨床正確 |
| Classification explanation | 分類說明 | 定義、原文片段與說明對話框 | 分類圖例；AI 說明與教授定義仍分開 |
| All categories in phase | A 全部分類（依階段代碼） | 選取該階段可用分類 | A 全類 |
| Underline selection | 全部加上底線／清除底線 | 原 selectAll／hideAnnotations 操作 | 顯示／隱藏全部標註容易誤以為連分類標籤也消失；實際只控制底線選取 |
| Feedback template | AI 回饋範本 | 管理介面可編輯範本文字 | 回饋模板；模型專有 chat template 與提示詞內容不改 |
| Audit trail | 操作紀錄 | 管理介面操作歷史 | 稽核軌跡；正式稽核文件可用稽核紀錄 |
| Course exam | 課程考試 | 期中、期末等課程層級考試 | 正式考試，避免暗示單元測驗不正式 |
| File-upload assignment | 檔案作業 | 上傳附件繳交的作業類型 | 檔案繳交作業；目前仍僅支援 PDF、20 MB，不擴充格式 |
| Publish grades | 公布成績 | 學生可查閱成績的既有公布操作 | 發布成績；課程／教材用公開、公告用發布、未公開成績仍可稱評分草稿 |
| Activity feed | 近期動態／活動紀錄（沿既有區塊情境） | 繳交與審閱等歷史事件 | 全部活動可用活動紀錄；與課程內教材、作業等學習活動區分 |
| Authorized courses | 有權查看的課程 | 提示查閱範圍 | 已授權課程容易被理解為授權軟體或付費內容 |
| AI response performance | AI 回覆效能 | 教師診斷中的 Token、速度、耗時 | 回饋效能／回覆效能混用；保留 Ollama、Token、tok/s 等技術資訊 |
| AI tutor settings | AI 助教設定 | 教師的階段回應測試、提示詞、教學規則及分類說明維護 | 教師AI試用（舊入口名稱）；是否可修改仍依既有權限 |
| Model sandbox chat | 模型測試 | 不套用階段教學指令的暫時聊天，供模型回應測試 | AI 對話測試（舊頁籤名稱）；保留語言偏好，不宣稱底層模型無任何預設指示 |
| Request case tutor feedback | 學生：取得 AI 助教回饋；教師／助教：驗證調整後的 AI 回饋內容 | 個案分析各階段一般送出；共用提示為「請輸入本階段的個案內容」 | 取得 AI 分析、輸入訊息（Raw對談及重試／等待狀態除外）；僅文案，不代表自動評分 |
| Revise selected response | 修改此版本 | 將所選原文帶回作答框，保留修改來源，不直接更動歷史 | 複製到輸入框（舊按鈕名稱）；不是剪貼簿複製或自動送出 |

## 保留的名稱與例外

- 校名及正式系統名稱保持「中山醫學大學個案分析 AI 助教系統」／CSMU Learn。
- A 病前功能、B 疾病病程、C 功能評估結果、D 心理社會條件及教授制定的代碼、定義、利手、Muscle Power 等臨床術語不修改。案例教材與個案分析依原功能區分，不盲目互換「案例／個案」。
- 保留「我的授課／我的修課」、「學生作答歷程／AI 助教設定」、「基準版本／比較版本」、「原文」、「已刪除」。
- 學習歷程表示跨作業與教材的學習紀錄；AI 分析紀錄、聊天紀錄、歷次繳交紀錄依資料類型顯示，不重寫歷史聊天內容。
- submitted、accepted、returned、session、message、attempt、PdfAssignment、report 等 API／C#／SQL 識別碼保持。後端診斷代碼、Ollama payload 與專家工具可保留技術用語。
- S1、T1、A6 等設計識別碼可保留程式欄位、測試和規格，但不渲染於標題、選單或瀏覽器標題。
- 英文介面用 Submitted response、Resubmitted、Marked complete、Returned for revision；避免將確認完成翻為 Passed。僅同步既有英語資源，不宣稱本輪新增全站英文翻譯。
- 既有資料中的課程名稱、學生答案、AI 回覆、評語與使用者輸入不批次改寫。日期化歷程保留原文，以最新規範說明目前效力。

## 待確認的語意

目前「確認完成」只表示教師完成該版本審閱、不要求當下修正；不是教學品質認證。「檔案作業」仍依實際提示限制格式。形成性 AI 分析與原有人工評分功能可能都使用 assessment 等內部名稱，本輪只調顯示，不合併或改變評分機制。
