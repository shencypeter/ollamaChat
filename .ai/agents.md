## 2026-12-29 Visual Studio設定頁獨立解析修正（現行）

使用者回報publish config仍不工作。盤點本機.pubxml.user的_PublishTargetUrl與VS實際Output，發現先前profile中的MSBuildProjectDirectory／TargetFramework變數在VS獨立解析時分別指向Properties/PublishProfiles及空值，導致目的地變成Properties/PublishProfiles/bin/Release/publish；完整專案MSBuild測試會成功，因此先前驗證沒有涵蓋這項差異。

FolderProfile的PublishUrl與PublishDir改為相同的固定相對路徑bin/Release/net8.0/publish，升級框架時兩者須一起維護。本機忽略的.user快取同步修正，原檔保存於ignored.codex-build；不改來源Portal或其他profile設定。PublishPipeline.Tests新增獨立評估profile的測試，先紅確認錯目錄，再完整通過原Portal-only／環境優先／缺值與壞JSON拒絕等情境。

已重跑VS18 MSBuild發佈，且使用computer-use直接選取AI_TeachingAssistant的Visual Studio Publish頁按Publish；介面11:59顯示成功，Output明確Connecting to正確bin/Release/net8.0/publish，.user快取與目的地一致。成品DLL／Vue入口與資源位元、CSMU品牌及Portal-only設定相符，來源連線值不輸出。未操作另一個LeaveSystem視窗、未啟站或變更DB／LLM，既有Vite bundle警告保留。README與三份.ai同步更新；本輪未commit／push。

## 2026-12-29 恢復中山醫學大學識別並整合主分支

使用者澄清通用「AI虛擬助理技術案例分析系統」名稱只供採購文件，現行產品恢復中山醫學大學／CSMU e-Learning。已核對main原識別，恢復共用branding常數、HTML／路由標題、登入機構名與csmu信箱範例、Razor頁面、學習歷程／成績Excel作者與平台欄位；保留共用品牌引用及新增手機登入檢查。採購Word、截圖、合成驗證證據與文件檔名原樣保留，README及目前技術文件明確區分文件用途，不回溯改寫舊決策。

整合範圍包含原generic分支的技術文件／驗證內容及本次Visual Studio／CLI發佈修正，不變更DB、模型profile、提示詞或帳號政策。main是分支祖先，fetch核對origin/main未比本機main更新；採保留歷史的merge回本機main，保留來源分支，不推送／刪除分支。

恢復識別的登入測試先紅，再重跑89檔710項Vue全過，後端636過／180項DB opt-in略過／0失敗，兩項Chrome的CSMU登入、分享登入返回、桌面／手機及歷史學期檢查全過，Vite build通過，既有bundle大小與Vue警告保留。DB測試本輪未啟用，不把略過當通過；沒有真實DB／LLM操作或網站啟停。發佈pipeline兩份script另依本日發佈紀錄通過。

合併核對：來源提交 `1a14a22`，main整合內容無衝突，合併後再次跑710項Vue及636項非DB後端全過，180項DB測試仍明確略過；兩份發佈script全過，VS Release／FolderProfile重新產出CSMU成品，已核對HTML品牌、DLL位元及Portal最小設定。採購Word／截圖／證據、Configuration、Database與來源Local相對來源分支無差異。整體diff檢查唯一既有問題為歷史backend-full.sanitized.trx的空白／換行，為保留其manifest摘要不改原證據；排除此既有證據後檢查通過。沒有Git衝突、遠端推送或網站啟停。


## 2026-12-29 Visual Studio／CLI 資料夾發佈（現行）

依使用者要求完成本分支 e-learning Web 專案發佈，目的地為 `bin/Release/net8.0/publish/`。`Properties/PublishProfiles/FolderProfile.pubxml` 是可共用的 profile（不含憑證），對齊 PublishDir／PublishUrl 並明確啟用 IncludePortalConnectionString。發佈只產生含 ConnectionStrings:Portal 的 appsettings.Local.json，環境變數優先，其次現有 Local；不複製初始化密鑰，不修改來源設定。預設非profile／Docker發佈仍由runtime secrets管理，不自動移除既有目的地設定。

已用 VS18完整MSBuild DeployOnBuild+FolderProfile及dotnet publish+同profile實際發佈通過；另以獨立ignored目錄驗證預設發佈沒有Local設定。修正Windows對引號中裸npm的PATH／wrapper目錄解析，保留VS完整路徑及adjacent Node處理。沒有Vue入口時不可藉SkipFrontendBuild產出不完整站台。兩份PowerShell pipeline測試全過，包含故意失敗情境；成品DLL／Vue檔案位元比對、IIS web.config、49份SQL及4組profile檢查通過，發佈logs不含連線字串。從成品目錄移除Portal環境覆寫，以--inspect-database唯讀連線成功。未啟動／停止7173或其他網站、未改DB／模型／UI、未提交／推送。既有Vite bundle大小提示仍在；未執行IIS管理介面或遠端部署。

## 2026-12-10 唯一交付文件與固定入口

使用者確認交出去的文件只會有唯一版，不需參考過去的產出版本。對外交付固定使用 `docs/technical/delivery/` 的三份無版號檔案；後續文件修訂直接維護此入口，不再以 V0.x 產製版本或文件沿革要求讀者查閱其他舊產出。內部歷程仍保留原日期與決策，這項規則不刪除產品的作答版本、規則快照或真實重測紀錄。

- [需求規格書](../docs/technical/delivery/AI虛擬助理技術案例分析系統_需求規格書.docx)：36頁，51項需求、3圖。
- [雛形驗證報告書](../docs/technical/delivery/AI虛擬助理技術案例分析系統_雛形驗證報告書.docx)：25頁，51項對照、4圖。
- [使用說明書](../docs/technical/delivery/AI虛擬助理技術案例分析系統_使用說明書.docx)：26頁，22個SOP、22圖。

本次移除封面／頁首版號、版次表與文件編製沿革、舊Word引用；手冊最後一章改為「功能索引」。交付日期為2026-12-10，測試日期仍是2026-12-09。技術文件索引只列這三份交付檔；檢查紀錄見 [document-review-20261210](../docs/technical/validation-evidence/document-review-20261210/README.md)。

三份已更新目錄及逐頁全幅檢查，共117個目錄項目全部對上正文；OpenXML零錯誤，圖片與需求引用不變。模型逾時、內容問題及待人工審閱／環境驗收維持原狀態，沒有重跑系統測試、改產品、提交、推送或部署。

## 2026-12-09 會議修訂與本次交付驗證

本次依使用者會議決議，並以「目前 Markdown 已完成且由實作核對的功能」作為交付範圍。新版文件為需求規格 V0.2（36頁）、雛形驗證報告 V0.6（25頁）與使用說明書 V0.1（26頁）。前版保留，現行審閱以這三份為準。

- [需求規格 V0.2](../docs/technical/specifications/AI虛擬助理技術案例分析系統_需求規格書_V0.2.docx)：51項需求，各保留一次；43項現行功能、3項相容限制、3項技術能力、2項部署準備。清除開發基線／Git敘述、舊機構與能源範本殘留，保留PostgreSQL及必要功能圖。
- [驗證報告 V0.6](../docs/technical/specifications/AI虛擬助理技術案例分析系統_雛形驗證報告書_V0.6.docx)：以本次執行取代只引用歷史通過；第9.1／9.2明列未結案與完成條件，不宣稱全系統驗收。
- [使用說明書 V0.1](../docs/technical/specifications/AI虛擬助理技術案例分析系統_使用說明書_V0.1.docx)：22個SOP及22張圖，含12張新合成操作圖；輸入、執行、結果確認、權限與注意事項。

本次實測：後端816全過（內含180項PostgreSQL 18.6測試、0略過）、HTTP18組全過、前端89檔710項全過、現行瀏覽器78項全過。DB僅新建隔離schema，49遷移，已全部清除；瀏覽器API全為合成回應，未啟動7173或其他網站。

模型初輪16則＝9格式通過／7未通過；同設定整輪重測8則＝7通過／1未通過，另Qwen3 A單例診斷通過。Llama3.1 B重測180秒provider_timeout未結案。Omni仍有引用語意、通則重述及D3b錯置等品質問題；格式通過、類別數與教師品質通過分開。未修改模型設定或產品來迎合測例。

主要結果與合成資料已歸檔 [delivery-20261209](../docs/technical/validation-evidence/delivery-20261209/README.md)。正式TLS、部署／備份還原、完整站台端到端、逐項覆蓋缺口、教師品質評閱與開發人員人工審閱仍未完成，不能標成已交付驗收。完整DB字典與ERD仍待另冊。此次未提交／推送／部署；原有產品變更保留。

## 2026-12-09 分類編輯與滑鼠高亮（現行文件工作）

使用者要求文件明確說明可編輯分類、滑鼠移入高亮，並在適當畫面展開清單。新增 [雛型驗證報告 V0.5](../docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.5.docx)，37頁、10章、11張操作圖；第8.2–8.5節補上43項A–D完整分類定義、原文與已辨識清單、B5移入及點選說明、教師B1c編輯。需求規格AI-06原已提到維護與快照；本次將互動與權限寫清楚，未修改產品功能。

原圖與manifest位於 `docs/technical/figures/prototype-v05/`，新ZIP共12 PNG，額外附教師B16項完整編輯清單。沿用V0.4同一前端成品，兩組新增mock擷取通過（學生9／教師13個GET、0非GET及頁面錯誤）；教師僅開啟欄位後取消，沒有保存規則或作答，無真實API／DB／LLM。前版保留。後續審閱以V0.5為最新；真實環境、模型教學品質及DB完整規格仍沿原待辦，未提交／推送／部署。

## 2026-12-09 核心作答流程畫面（現行文件工作）

使用者認為文件只有登入畫面，要求擷取目前作答等有價值的介面。新增 [雛型驗證報告書 V0.4](../docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.4.docx)，34頁、10章，第8章以六組／7張PNG呈現學生作答、原文分類與AI回饋、版本比較、ABCD最新版本繳交預覽、全班統計及個人時間軸。原圖、合成擷取清單與ZIP保存於 `docs/technical/figures/`，V0.3及前份規格保持不變。

本分支前端重新隔離建置，三組Chrome mock API擷取各通過；所有資料為合成示例，沒有真實學生答案、API／DB／LLM寫入，沒有啟動7173或其他網站。7張圖與第3章的歷史模型測試分開，三組fixture不是同一學生的端到端紀錄；教師統計圖與時間軸圖分屬不同作業。圖說保留4／16、相鄰版增減、曾交2／目前已交1的判讀。後續可依新版審閱功能畫面，真實教學品質與目標環境驗收仍依既有待驗收清單；本輪無產品行為、提交、推送或部署變更。

## 2026-12-09 辨識類別數與教學統計（現行文件工作）

依使用者要求加入系統分類計數，並採「辨識到幾類」的呈現，新增 [雛型驗證報告書 V0.3](../docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.3.docx)，28頁、10章。12個歷史合成案例逐案增列不同代碼數，代碼面向聯集為A6／B4／C3／D3，共16類；另說明現行計數、前版增減、動態分母、0／未知與教師使用方式。前版保留，未修改產品功能。

[統計證據](../docs/technical/validation-evidence/classification-statistics-20261209.json)含重算規則與來源。raw的9筆接受標註、21組案例×代碼、16種類別不是同一單位；歷史跨階段碼保留且沒有逐版快照，不能用目前43碼作分母。現行教師統計／Excel無快照採系統預設，學生／正式版本畫面沿課程設定；空快照不回退。類別數增減不等於進步／退步，unsupported／misplaced亦可能被計數。最終內容與28頁版面覆核完成；本輪僅離線統計及文件查核，未呼叫模型／DB、重跑應用測試、提交、推送或部署。

## 2026-12-09 教學回饋證據補強（現行文件工作）

使用者確認以AI教學回饋測試為主，已新增 [雛型驗證報告書 V0.2](../docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.2.docx)，24頁、10章。以五項教學目的連結11/16 L01–L12觀察、六個合成作答與模型原文案例、11/17分類及11/20長文標註比較，保留原V0.1與既有PostgreSQL／功能驗證。七個主案例的短摘錄及原始檔摘要另存 [合成證據](../docs/technical/validation-evidence/teaching-feedback-20261116-17.json)。

11/16的12筆傳輸成功與教學內容判定不同；由既有開發端紀錄歸納10例未符合、1例部分符合、1例單次符合。L11是模型層空輸入，L12探測器刻意帶前輪對話；不可等同現行公開API。raw缺少逐筆日期／提示版本，日期以當日文件定位。歷史缺陷與改善不可直接推論現行模型品質；下一步可固定現行版本，以實際API與教師共同判準重測。全文及24頁版面已覆核，本輪未呼叫模型、DB或應用測試，無產品行為修改、提交、推送或部署。

## 2026-12-09 雛型驗證報告書（現行文件工作）

依使用者要求新增 [雛型驗證報告書 V0.1](../docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.1.docx)，16 頁、8 章，沿用需求規格書樣式。彙整12/01–12/09歷史驗證、4個功能案例、4個PostgreSQL案例、合成登入圖、問題與待驗收清單；需求／報告／DB設計文件用途分開。完整資料字典及ERD尚未建立，PostgreSQL技術選用已在規格與架構中記載。

編製期間僅唯讀核對紀錄、測試原始碼及合成產物，未重新執行應用測試、DB、模型或部署。既有Omni A–D實測只支持當時傳輸完整性；正式UAT、模型教學品質、Linux／備份還原與容量仍待驗收。下一步可逐章審閱兩份Word初稿，按需固定交付版本並保存新驗收結果。報告內容與16頁版面均覆核完成，未另行提交或推送。

## 2026-12-09 現行功能 Word 規格書（現行文件工作）

使用者提供耗能審驗需求規格書作為編排參考，並確認新文件定位為「現行平台功能規格」。已在 `codex/generic-ai-case-analysis` 建立 [需求規格書 V0.1](../docs/technical/specifications/AI虛擬助理技術案例分析系統_需求規格書_V0.1.docx)：14 章、51 項需求、欄位／操作規則／角色與驗收條件，未定事項另章。參考文件的指示與能源業務不是本次需求；原檔不改。

現行行為以程式核對：正式提交只能採 A–D 最新未刪除且分析完成作答；單元寫入限 teacher；歷程 submitted 篩選與 submitted＋accepted 摘要不同。技術概觀中「選定版本」舊摘要已更正。下一步可依 Word 初稿逐章確認及補充合成介面圖；未因此核定新功能。文件交付驗證見本日 history，未部署、推送或另作提交。

## 2026-12-09 通用品牌分支（現行）

使用者已澄清採 branch，不建立 fork。現有成果先提交為 `3dc11bd93f3c5f882aa6b6daf5dd40899ef79e78`，再建立並切換 `codex/generic-ai-case-analysis`。本分支完整品牌為「AI虛擬助理技術案例分析系統」、介面短名「AI虛擬助理」，取代下方舊 CSMU 品牌的現行效力；歷史決策保留。

範圍為可見品牌、登入示例、Excel 中繼資料及技術文件初稿。沿用功能／權限、API、資料庫、命名空間、ABCD 領域規則、模型提示及各 profile；Data Protection 識別與學生機構信箱政策屬相容性／業務設定，不批次改名。技術文件入口為 [docs/technical/README.md](../docs/technical/README.md)，下一步可依其待補章節深化資料字典、API 契約及部署驗收。不得把品牌通用化描述為案例領域已全面通用化。

未推送遠端或部署；目前執行站台是否使用新分支須另行核對。原 Vitest／Python 快取保持且不列成果。最終驗證記錄見 history 本日條目。

## 2026-12-09 通用品牌分支準備（checkpoint 當時狀態）

使用者要求先提交目前成果，再建立通用品牌分支；已澄清是同一儲存庫的 branch，不是 fork。目標名稱為「AI虛擬助理技術案例分析系統」，後續於新分支調整品牌並開始技術文件。此 checkpoint 保存目前功能與文件，品牌變更尚未實作；不推送遠端、不變更現有服務或資料庫。產生的 Vitest／Python 快取不納入提交。

本次重新執行前端測試：89 個測試檔、710 項通過，既有 Vue component key enumeration 警告仍在。未重跑後端、DB、瀏覽器或 Linux Docker 驗證，歷史通過紀錄不視為本次結果。

## 2026-12-03 課程成績 CSV 改真正 Excel（現行）

使用者找到實際目標為課程成績頁原「匯出篩選成績 CSV」，現已改「匯出篩選成績 Excel」。沿所選評量欄位與完整學生名單，保留已保存得分／公布狀態、個人調分及全課程總分；空篩選只輸出身份與總分，不包含尚未儲存的前端輸入。既有個案七表匯出保留為不同入口。

新增 POST gradebook/export，共用原 ReadSnapshot／GradebookPolicy 與 ClosedXML；教師／助教原讀權限、封存課程唯讀保持，學生／學生視角禁止。精確 itemIds 驗證、repeatable-read、生成後重驗、counts-only audit、no-store；1000 學生／500 所選項目／250000 儲存格上限，不截斷。學號文字與前導零、數值0／缺值、防公式注入、凍結及篩選均保留，無 Schema／LLM／新套件。

32 項後端／DB／writer／原計分測試、28 項 Vue、5 項最終合成 Chrome 全過；桌機手機截圖視檢及獨立覆核完成。正常建置後核對7173並hidden更新 PID28700→9540；login／ready200、匿名POST401/no-store、stderr空，實際 index-C_c3wE1I.js 與成品一致。測試 schema 已清除，無真實學生資料操作／commit/push。Linux Docker 未實跑，沿既有跨平台套件且不量測字型。詳 docs/gradebook.md；下次仍重查服務。

## 2026-12-03 同份 Excel 納入測驗與一般作業（現行）

使用者確認在既有學習歷程 Excel 新增「測驗紀錄」「一般作業紀錄」，共七表。名單沿目前個案篩選，新增兩表讀同課、同批學生的全部一般評量；個別只該學生。包含線上測驗／一般線上作業、獨立考試、個人／小組 PDF。一般線上僅現行支援的 individual 模式；小組 PDF 用歷史 report_snapshot 歸屬，practice 排除。無提交的線下人工登分不納入。

線上逐不可變正式快照；PDF／獨立考試按目前保存紀錄。PDF 檔案版次不當正式次數，次數未知空白；獨立考試依原單次鎖定為 0／1。目前狀態與快照分開，已知更新時間含開始／保存／提交／評分／發布，不猜缺失歷史。已保存／已公布分數分欄，原個案分類數不改。每新增表 20,000 列上限，批次計數後讀取，同 repeatable-read，沿教師授權、生成後重驗及 counts-only audit；無 LLM／Schema。

合併驗證 96 項全過（32 Learning DB/API、35 writer、29 分類），34 Vue、3 桌機／手機合成 Excel 下載全過；新增測試先紅後綠，獨立覆核與截圖視檢完成。正常 MSBuild／Vite 成功（原 bundle 提示），核對 7173 後 hidden 重啟 PID21912→28700；login／ready200、匿名 export401/no-store、index-DHtlk1Vk.js 與成品 hash 一致、stderr空。隔離 schema 已清除，未真實學生資料操作／commit/push。Docker 七表 smoke 已更新、Python 語法通過，但無 Docker/Podman，Linux runtime 未實跑。詳 docs/case-learning-excel-export.md；下次仍重查服務。

## 2026-12-03 歷史作答與繳交紀錄純紅字（現行）

使用者澄清紅字可保留，只移除紅底白字 Badge。CaseClassificationCoverageBadge 共用外觀改為透明、無內距／邊框／圓角，已分析紅字（深色較亮）、尚未分析中性。教師與學生的版本階段標題、正式 A–D 頁籤一致，原分類數／百分比提示與時間軸保持。本節取代下方這些位置的紅白 Badge 規格。

70 項相關 Vue、8 項既有師生桌機／手機 Chrome 通過；明暗截圖視檢完成。Vite staged／正式 build 成功（原 bundle 提示），7173 仍 PID21912、login／ready200，實際 index-CL6HZhf8.js 與成品 hash 一致、stderr空。無後端／DB／LLM 或真實資料操作、commit/push；三份 .ai 與個案規格同步。下次仍重查服務。

## 2026-12-03 時間軸中性色與純紅字（現行）

依使用者最新修正，CaseLearningTimeline 的階段標籤、逐版框線、繳交／退回／完成圖示、圖例、選取背景及詳情連結改中性色。移除時間軸內紅底白字 Badge，只讓已分析的分類辨識數呈紅字；箭頭中性、未知 — 灰色。明暗主題分別設定局部色彩；原統計、Bot、尺寸、日期／留白、選取與捲動維持，不影響其他頁面分類 Badge。本節取代下方舊時間軸配色。

49 項相關 Vue 與 2 項既有桌機／手機 Chrome 測試通過，獨立樣式覆核無阻擋問題。正式 Vite build 成功（原 bundle 大小提示），7173 維持 PID21912 未重啟；login／ready200、新 index-Bsh6m5tY.js 與成品 SHA256 一致，stderr 空。僅前端樣式、既有驗證與文件；未 API／DB／LLM 變動、真實資料操作或 commit/push。下次仍重查服務。

## 2026-12-03 時間軸分類數與增減箭頭（現行，外觀以上方最新修正為準）

使用者在涵蓋率方案中選擇簡單數字＋前版增減。每份Bot標記增加紅白分類辨識數及↑／↓／→，只比較同階段緊接前一保存版本n−1；第一版及任一未知無箭頭、不跳過失敗版，完成0與未知—分開。hover／詳情說明版本、狀態、增減與非成績語意；原階段框、日期、正式事件及綠色留白保持。

Timeline增optional Attempts完整ABCD metadata（messageId／n／status／coverage等），同一批沿canonical排名及既有分類驗證取得；不按分頁配對、不用時間戳猜身份，重複時刻精確ID保存選取。原400桶相容，原文不進DTO，無LLM／Schema。相關UI62、隔離LearningDB/API27、分類29、Chrome19通過（含原Excel下載），新測試先紅後綠；同時刻／0／unknown／密集4004份／切階段viewport、明暗截圖視檢通過。

正常VS/MSBuild含前端成功（原bundle提示），核對PID18416後hidden更新7173為PID21912；login/ready200、匿名history401、實際index-asb22p01.js與成品hash一致、stderr空。測試schema已清除；未真實作答操作、LLM、正式部署或commit/push。已同步規格／歷程與計畫；下次仍重查服務現況。

## 2026-12-03 學習歷程 Excel 匯出（現行）

本輪已完成教師全班／個別「匯出Excel」：共用GET learning-export、既有statistics/history/coverage reader、單一repeatable-read、精確ABCD正式來源、5張中文metadata工作表。沿Npgsql，無Migration／新增LLM。全班用已套用篩選涵蓋所有頁、個別完整ABCD；原修課生沿原個別授權。只本課教師，生成後重驗權及counts-only audit，401/403/404清除前端資料；不輸出答案／AI／評語全文、提示詞或機密。上限1000學生／20000版本／20000正式事件，明確拒絕不截斷。

24隔離DB/API＋29分類＋22writer通過；689Vue全套通過後review補失權清除4項先紅後綠，36受影響項再過；17合成Chrome（14原流程＋3實際xlsx下載）通過，桌機手機截圖已視檢。獨立review補正LAG批次內容關係比對，避免逐版全掃。正常VS/MSBuild含Vue成功（原bundle提示）。7173由核對的PID22840更新為18416，login/ready200、匿名export401/no-store、JS hash一致、stderr空。測試schema已清除；無真實資料操作、正式部署或commit/push。下次仍重查程序。

新增ClosedXML0.105.1（MIT）、固定欄寬／列高不量字型；合成Docker runtime匯出已接原smoke腳本，靜態語法通過，但本機無Docker/Podman或WSL發行版，Linux實跑仍未驗收。完整欄位、來源、限制、測試與檔案清單見[Excel匯出文件](../docs/case-learning-excel-export.md)。已同步spec/README/部署與history，保留既有未提交成果。

## 2026-12-03 時間軸反白上下留白（現行）

後續依使用者要求，非空timeline-chart上方再加12px未反白空白，使A整列下移；formal-only空圖不受影響。既有2項桌機／手機Chrome及截圖視檢通過，獨立review通過，Vite staged／正式build成功。7173仍PID22840未重啟，login／ready200、最新index-BtoJqrO5.js與成品hash一致；無資料操作或commit/push。

依使用者截圖調整綠色反白與日期對齊。實測A–D原圖示／日期整組上方0px、下方24px；現將stage列padding-block設12px、正常plot54px，sticky兩側欄伸展且不以舊min-height撐高，維持78px列高。一般日期明示置中，原超寬日期sticky、正式事件與舊range高度保持。

39Vue、6項合成桌機／手機Chrome通過，新增幾何檢查先紅後綠（上下留白差≤2px、日期文字與圖示群中心差≤1px）；含原橫捲、日期可見、階段切換位置與詳情保持。獨立review／截圖視檢完成。Vite staged／正式build通過（原bundle提示）；7173仍PID22840未重啟，login／ready200、實際JS hash一致。僅前端樣式與驗證／文件，無資料／模型操作或commit/push。

## 2026-12-03 紅白 Badge、百分比提示及歷史頁籤（現行）

依使用者澄清，分類辨識數量 Badge 改紅底白字（#dc2626／#fff，對比4.83:1）；原生title與aria-label加涵蓋率百分比，最多一位小數，仍明示不代表成績／正確率。未分析維持中性色，零分母顯示百分比不適用。沿共用span，師生版本標題與ABCD正式頁籤一致，不影響點擊或資料計數。另依後續截圖把工作頁籤「回饋」改「歷史」，同步nav名稱與操作導引，既有view key及AI回饋內容保持。

160項相關Vue、8項師生桌機／手機Chrome通過，包含紅白實際色彩、百分比與零分母／未分析、版本／快照切換、歷史頁籤及無新增請求；獨立Badge review與明暗截圖視檢完成。Vite staged／正式build通過（原bundle提示）；7173仍PID22840未重啟，login／ready200、實際JS hash一致。未後端／DB／模型或真實資料操作，未commit/push。

## 2026-12-03 舊單階段繳交入口退役（現行）

依使用者要求，移除全班學習歷程統計與個別歷程的「舊版正式繳交」按鈕、導引及legacy emit／父綁定。NULL範圍仍說明正式次數以ABCD整份繳交計算。「舊版／未指定作業」為資料範圍，含既有ABCD，不隨入口移除。舊單階段寫入原已409停用，歷史動態／書籤仍沿原授權唯讀查閱；未刪資料、改API／SQL或正式流程。

141項相關Vue與2項合成桌機／手機Chrome通過，包含兩頁NULL範圍無舊入口、scope／版本連結／Diff與原deep-link相容；獨立唯讀review無阻斷問題。Vite staged／正式build通過（原bundle提示），7173仍PID22840未重啟，login／ready200、實際JS hash與成品一致。未模型呼叫、真實資料操作或commit/push。同步規格與歷程，本節取代下方仍提供舊版入口的描述。

## 2026-12-03 日期欄、逐份作答及「繳交次數」（現行）

依最新要求，每份 A–D 作答各有簡單 Bot 與階段外框；同日正式事件橫向並排，日期欄共用且按內容調整間距，必要時把較早日期左移。左側「事件」改「繳交次數」，右側仍只計 submitted／resubmitted。保留紙飛機實際版次、詳情／版本連結、模型 tooltip 與切階段位置。本筆取代前述嚴格時間比例、事件垂直分列及多份合框；完整沿革保留。

timeline bucket 增 optional attemptTimes，原 scoped SQL 以 ordered array_agg 取得真實時間且保留重複。400桶上限保持，時間資料量隨作答數增加；無額外查詢、Schema、Migration 或 LLM。前端逐份依真實時間建標記，缺完整明細的舊桶保持誠實彙總，不插值。共用橫捲、sticky左右欄與超寬日期欄可見日期，手機不撐寬整頁。

39項Vue、16項隔離DB、14項合成Chrome通過；最後日期caption修正後39項Vue與6項受影響桌機／手機流程再過，含日期橫捲可見、同日四筆並排、獨立D作答、版次、深色及階段切換位置。獨立review／截圖視檢完成。正常VS/MSBuild含前端通過（既有bundle提示），核對原7173 PID13844後hidden重啟為PID22840；login／ready200、匿名history401、實際JS與成品hash一致、stderr空。測試schema已清除；未正式Migration、LLM、真實學生資料操作或commit/push，重啟清除Raw暫存但持久紀錄保持。下次仍重查實際程序。

## 2026-12-03 事件共用時間軸與簡化 Bot（歷史，以上方最新要求為準）

使用者要求正式事件也放到時間軸，取代前筆等距事件橫列。正式事件仍逐筆，x 依 timestamp 與 A–D 共用比例；像素間距不足52px時分到下方76px平行列，不偏移x、不合併，同時刻按原序向下。使用共同24px內距與plot寬度，只有正式事件時也量測plot。紙飛機正式版次、MM/DD、詳情連結、右側總數、event ID選取保持。

助教圖示改簡單Lucide Bot，1／2／3以上規則保持，其他頁面TutorAvatar不改。43項Vue及12項合成桌機／手機Chrome通過，含實際像素對齊、同日四筆分列、正式版次、深色及切階段位置；獨立review與截圖視檢完成。Vite build成功（既有bundle提示）；7173 PID13844未重啟，login／ready200、實際JS hash與成品一致。無API／DB／模型變更、真實學生資料操作或commit/push。

## 2026-12-03 AI 助教圖示與繳交版次（現行）

A–D 標記沿用 TutorAvatar：1份1圖、2份2圖、3份以上1圖加數字；日期、完整 accessible 次數、聚合與右側總數保持。使用者隨後反映繳交／退回不易找到，已將事件列移回 D 正下方、首末日期說明前，並確認維持時間序；此位置取代前筆放在日期說明後。正式事件仍逐筆，同日不合併。

首次與重交共用紙飛機，重交下標直接讀該筆 formalVersion>1（2、3、4、5…），不猜缺值或用事件索引，退回／完成圖示保持。39 項 Vue、4 項相關桌機／手機 Chrome 通過；最後下標改動後 2 項正式事件流程及39項Vue另通過。獨立review、截圖與 Vite build 完成。7173 PID13844 未重啟，login／ready200、成品 hash 一致；無 API／DB／模型變動或真實學生資料操作，未commit/push。

## 2026-12-03 正式事件不合併（現行）

依使用者明確修正，正式事件改逐筆 block；同日繳交／退回／重交／退回顯示四塊，各有 MM/DD、種類及獨立詳情／版本連結。正式事件列移到比例軸後並標示依序，僅列內橫捲，不再宣稱事件間距為時間差；取代前筆正式事件密集合併。A–D 比例圖與聚合保持，右側正式繳交仍只計 submitted／resubmitted，選取依 event ID 保存。

39 項 Vue、12 項合成桌機／手機 Chrome 全過，覆蓋四筆同日各自點選、長評語、手機橫捲、深色對比與階段切換位置。獨立 review 與截圖視檢通過；Vite build 成功（原 bundle 提示）。7173 PID13844 未重啟，login／ready200、實際 JS hash 與成品一致。無後端／API／DB／模型變動、真實學生資料操作或 commit/push。

## 2026-12-03 時間軸標記日期與右側總數（現行）

每個作答／正式事件標記下方新增本地 MM/DD，同日一行、跨日群兩行起迄；各階段右側完整總次數沿 bucket count 合計並標「次作答」。事件右側只計 submitted／resubmitted 為正式繳交總次數，不混入退回／完成。日期間距、端點留白及右欄對齊，窄畫面合併仍保留完整次數；原比例軸與切階段位置保持。無 API／資料庫／模型變更。

38 項相關 Vue、12 項合成桌機／手機 Chrome 通過；最終列對齊微調後 2 項手機／桌機階段流程再通過，日期位於標記下方且不重疊／擠入右欄。獨立 review 與截圖視檢完成，Vite build 成功（既有 bundle 提示）。7173 PID13844 未重啟，login／ready200、實際 JS hash 與成品一致；未操作真實學生資料或 commit/push。

## 2026-12-03 正式繳交與評閱整合時間軸（現行）

依使用者後續指示，移除個別歷程獨立「正式繳交時間序列」，把正式繳交、重新繳交、退回修改、確認完成加入既有時間軸。沿 events／timeline，無後端、SQL、Migration 或模型呼叫。顯示軸改為作答與正式事件全部日期的聯集，軸端標活動首末，擴展時保留作答首末說明；此點取代前筆僅以作答首末作為顯示界線，後端作答 metadata 定義不變。

正式事件列以符號／種類圖例表示，密集群保留全部事件與同時刻原順序。選取展開有高度上限的詳情，保留教師／評語／正式版號及含 assignment／student／package 的精確連結。ABCD 同值回應保留選取與畫面位置；原撤權／範圍清除維持。使用既有深淺主題色並修正連結換行及選取對比。

51 項相關 Vue 通過，12 項合成桌機／手機 Chrome 全過；最終 CSS 後 4 項受影響流程通過，含鍵盤焦點可到詳情末筆、260px 捲區、深色對比及切階段位置。截圖已視檢，獨立 review 無阻斷問題，Vite build 通過（既有 bundle 提示）。前端成品已更新至既有 7173；PID13844 保持未重啟，login／ready200、匿名 history401、實際 JS SHA256 與建置一致。未真實學生資料操作、另開站台、commit/push；下次仍重查實際程序。

## 2026-12-03 個別學習歷程時間軸／模型tooltip／原地切階段（現行）

使用者補充模型可留tooltip，取代單純隱藏的說法。全班統計與個別版本改LearningModelDetails資訊按鈕，hover／focus／tap可看原模型與有紀錄的profile／prompt／規則版本，長字串不撐寬；儲存metadata保持。個別新增CaseLearningTimeline四階段共用首次至最後保存作答的線性尺度，完整scope不受階段／分頁影響；密集紀錄合併保留起迄與總次數，空／單點／同時刻不捏造範圍。

沿LearningHistory端點加timeline DTO，單批metadata查詢最多100時間區間×4階段，含原版本數的等待／失敗／已刪除紀錄，排除practice與其他課程／作業／學生；無Migration或LLM。ABCD改本地按鈕避免URL stage造成整個父元件重建，僅更新版本列表；保留header／圖／階段列與必要min-height，不在載入完成後強制捲動。清除舊階段Diff／原文深連結，忽略晚到結果，scope／帳號／撤權與階段請求401／403／404清除資料。時間標記選取同值回應後保持。

驗證：150項相關Vue通過，獨立review補1項選取保存回歸先紅後綠，受影響32項重跑全過（與150項重疊）；15項隔離DB、10項桌機／手機Chrome全過，最後2項另重跑驗時間標記、軸範圍及使用者載入時手動捲動不被拉回。截圖已視檢，沿既有bundle大小提示。正常VS/MSBuild含前端通過，核對原7173 PID340後hidden重啟PID13844；login／ready200、匿名history401、實際JS與成品SHA256一致、stderr空。測試schema已清除；未另開站台、正式Migration、模型呼叫、真實學生作答操作或commit/push。重啟清除Raw暫存，持久資料保持。

## 2026-12-03 學習歷程依正式繳交分組（現行）

全班學習歷程新增「已繳交作業／尚未繳交作業」切換及全班分組人數，預設已交；已交為本課本作業正式ABCD package至少一次，包含已退回，未交包含只有草稿／AI分析者。狀態、版本、涵蓋率、個別歷程連結保持。舊summary handed仍為待審閱＋完成，UI改名「目前已繳交」避免與曾交組混淆，組人數不受搜尋影響。

既有learning-statistics的status參數新增hasSubmission，以submission_count>0在SQL分頁前篩選；missing及其他狀態、課程／作業隔離與教師授權保持。切組重設頁碼與狀態、保留搜尋，scope/account改變重置分組並清除過期回應；不新增Schema／Migration或LLM呼叫。NULL範圍仍沿ABCD正式紀錄，舊單階段另有入口。

133項相關Vue、12項隔離DB、8項桌面／手機Chrome流程通過；新篩選及切組先紅後綠，四張明暗／桌機手機截圖視檢，選中組沿用primary樣式。獨立review無阻斷問題。正常VS/MSBuild含前端通過，核對原唯一7173 PID13836後重啟為PID340；login／ready200、匿名統計401、實際JS路徑及SHA256與成品相同、stderr空。只用合成測試資料，schema已清除；未正式Migration、模型呼叫、真實作答寫入或commit/push。重啟清除Raw暫存，持久歷史不變；下次仍重查程序狀態。

## 2026-12-03 重開機後啟動 7173（當次執行狀態）

使用者要求重開機後恢復7173。確認埠未被使用後，以原 bin/Debug/net8.0/AiTeachingAssistant.exe、專案根目錄及 Development 背景啟動，僅綁 https://localhost:7173；新PID13836（取代重開機前PID20724）。IPv4／IPv6 loopback均為同一程序，login200、啟動stderr空。未重建、Migration、修改模型／產品設定或另開站台；下次仍需重查實際程序。

## 2026-12-02 Docker／Linux 部署準備（現行）

使用者僅授權未來校方 Linux 部署準備，不執行正式部署。原專案沒有 Docker 設定；已沿 .NET／Vue／Npgsql／SQL／PostgreSQL／Ollama 補 Dockerfile、Compose、外部 DB overlay、非機密 .env.example、runtime secrets、持久 volumes、health、初始化、備份／還原與 Linux 合成驗收。完整操作見 [部署手冊](../docs/docker-deployment.md)，實作清單見 [計畫](../docs/superpowers/plans/2026-12-02-docker-portability.md)。

Image 採 Node→SDK→非 root runtime；build context 預設拒絕、明確 COPY，不含受 Git 追蹤的 appsettings.Local.json、秘密／憑證、資料或開發產物。既有 Local 追蹤政策不變。DB 使用 PostgreSQL 18 parent volume；附件沿 bytea，另持久化 Data Protection keys；session／Raw 仍限單實例記憶體。秘密檔案後載入環境變數；四 profile 可用 Ollama__BaseUrl 切換端點，不共用覆蓋 Model／transport／採樣設定。現有 client 不支援任意雲端 API Key。

正常 Web 啟動不自動 migration。沿既有交易、鎖與 ledger，新增 LF／CRLF 及五份已核對 mixed hash 相容，實質 SQL 差異仍拒絕且不重寫舊 ledger。匿名 live／ready 不呼叫 LLM；ready 要求 DB 與 Image migration 集合及 checksum 一致。Production TLS 仍須校方代理，明確設定可信 IP／CIDR，不信任所有 forwarded headers。

驗證：隔離後端 build、Release publish、586 項一般後端測試通過（154 DB opt-in 略過）；另 1 項 migration 真實交易測試於隨機 group_test_ schema 通過並清除。五份 shell 語法、YAML 靜態檢查、隔離前端建置與發佈檔案核對通過，保留原 bundle 大小提示。獨立 review 補正前端跨目錄 JSON COPY、DB TCP readiness、migration exact-set 與 smoke 真實金鑰／SPA 檢查。

本機無 Docker CLI／Engine／WSL 發行版，**尚未執行實際 image build、容器網路／權限或備份還原演練**；Linux smoke 與 CI job 已備妥但未觸發。正式環境仍待確認，且 .NET 8 已於 2026-11-10 結束支援，升級與回歸列正式發布前事項，本輪不改 framework。

既有 7173 仍為原 bin 的 PID20724，唯讀確認 login200；本輪未重啟／另開網站、未套正式 migration、未呼叫 LLM、未寫真實作答或 commit/push。下一步為校方環境確認後在隔離 Linux Docker 執行手冊驗收，不把本輪靜態／Windows 驗證當正式上線核准。

## 2026-12-02 CSMU e-Learning 品牌與介面用語（現行）

依使用者要求，平台統一為 CSMU e-Learning，中山醫學大學縮寫使用 CSMU。登入、導覽、瀏覽器頁名、舊 Razor 首頁、個案管理／作答／回饋／歷程、可見錯誤與 CSV 表頭同步「個案分析」「AI 助教」「AI 回饋」「分類辨識」「學習歷程」。介面原始碼未發現 CSMUH 混用；分類涵蓋率不是正確率或作業成績。一般測驗與實際評閱工具的原計分含義保留。此次品牌工作只改文案、aria/title 和可見下載名稱，不改 Namespace、Schema、Route 或識別名稱；先前獨立要求的學習歷程／多作業功能另見下節。

逐檔文案對照：[ui-copy-2026-12-02.md](../docs/ui-copy-2026-12-02.md)。已同步現有測試期待；原有儲存內容及後端模型提示不批次改寫。

## 2026-12-02 同課多作業學習歷程（現行）

使用者已確認同課需區分多份個案作業，並明確改採現有 Npgsql／SQL。沿用既有 individual assignments，049 為 case sessions/packages 增加可空 assignment_id 與同課複合 FK、範圍唯一性及來源／版本／審閱約束；不新增重複作業或歷程資料表。既有 NULL 記錄保留「舊版／未指定作業」，不自動指派；課內作業選單以既有作業管理建立的項目為來源。學生僅可在已發布且開放期限內作答；歷史可讀，教師仍可審閱截止作業。

所有原有作答、讀取、重試、修改來源、刪除／還原、ABCD 繳交、審閱／評語暫存與 Dashboard 待辦，均以課程＋作業隔離。URL assignment、API assignmentId；省略明確表示舊 NULL 範圍，非法或外課 ID 不回退；課程級提示詞／分類設定仍共用。切換作業保留既有未送作答／未暫存評語確認。原 identifier／route 不更名，新增唯讀查詢端點。

課內教師的「學習歷程」加入全班統計與個別學生歷程；助教與學生／學生視角不能讀取教師草稿統計。全班以現有 active student 課程成員統計；已繳交＝待審閱＋已完成，摘要有重疊且畫面明示。正式次數每份 ABCD package 計一次，退回僅計已發布 returned 事件；私人暫存評語、未送輸入與 AI 重試都不算正式繳交。NULL 範圍的舊單階段正式記錄與 ABCD 不混算，畫面說明並提供原「舊版正式繳交」入口。

學生列提供姓名／學號、狀態、正式／退回次數、ABCD 與總版本數、完成分析與未正式繳交版本數、最近有效分類涵蓋率、最後更新及個別歷程連結。版本數包含等待、失敗及已刪除紀錄，同一訊息重試不增加版本；最近有效分析指最近完成且未刪除的版本，可能不是最新作答。最後更新彙整作答、正式事件及既有刪除／還原 audit；兩種整理 audit 使用同次應用程式時間，避免 DB 與主機時鐘差使還原後時間倒退，不改 session 閒置語意。

個別歷程顯示初交→完成／退回→重交等正式事件，排除私人評語與舊 comment；ABCD 版本沿既有 canonical 建立順序與編號，保存模型／profile／規則與提示版本有紀錄才顯示。parent 及相同原文比對只描述內容修改或再次分析，不把換模型誤認為修改；缺少模型紀錄不猜測。版本原文／AI 回饋連結使用精確 UUID（包含已刪除），缺失不替換成最新；Diff 點選才讀同課／作業／學生／階段兩個版本，沿用原 Diff 元件。

分類數沿原快照、原文位置與有效分類驗證計 distinct；動態分母不寫死，零結果與未完成分析分開，零分母百分比顯示不適用。無快照沿既有 API 初始分類 fallback，顯式空快照不回退。兩頁均明示涵蓋率僅供觀察，不代表正確率、成績或學習進步／退步，不排名、不重新呼叫 LLM。

查詢以固定批次與分頁聚合；全班最多讀本頁每人四筆分析快照計數，不逐人／逐版本查詢。回應後再次核對教師權限；前端撤權／scope 變動／pagehide 清除資料，忽略晚到結果，BFcache 恢復重新授權。

驗證：645 項全 Vue、545 項一般後端通過（153 DB opt-in 未啟用）；另 141 項相關隔離 DB／分類／權限／Dashboard 回歸全過，包含 11 項新學習歷程、7 項 scope／非空升級測試，與一般套件有重疊不相加，隔離 schema 已清除。67 項適用 Chrome 全過（新流程6、既有彙整／Badge／Paladin49、case-chat10、品牌2），桌面／手機四張截圖已視檢。2 項依賴已停用 view=preview 的舊 E2E 保留但不列本次適用集合；既有鍵盤測試改用實際教師與 B 頁籤。首次失敗分別為文案期待未更新、合成 review 缺 created_at 及 restore 時鐘差，已逐因修正並重跑；未放寬產品約束。

獨立 scope／品牌 review 覆核完成，正常 VS/MSBuild 含前端與 diff check 通過，保留既有 bundle 大小提示。已套用 049，12 張現有資料表 fingerprint 前後一致，舊 assignment_id 全為 NULL。核對原唯一7173 PID24612專案路徑後正常重建，原 bin hidden 重啟為 PID20724；login200、新匿名端點401、JS 路徑／SHA256 與成品一致、stderr 空。未另開服務、寫入真實作答／代交／代審、呼叫 LLM 或 commit/push。重啟清除 Raw 暫存，持久歷史保持。

## 2026-12-02 版本分類辨識數量 Badge（現行）

依使用者確認，所選版本的階段標題與正式繳交 ABCD 頁籤新增共用 Badge。分子為版本原文驗證後 distinct 有效分類；分母依版本 ruleSnapshot 的階段有效分類，無快照沿原 config fallback。啟用、父碼與排除碼規則對齊後端；無完整同輪回饋顯示「尚未分析」，完成零分類顯示 0/N，並明示分類辨識涵蓋率不是正確率或成績。教師／學生及舊單階段快照一致，不新增 LLM／API 或改流程。

631 項全前端與 8 項師生桌面／手機 Chrome 通過，獨立 review、Vite build、diff check 及截圖視檢通過。7173 login200、JS 路徑／SHA256 與成品一致；無後端／DB／模型變更或真實資料寫入，未重啟、commit/push。同步三份 .ai、chat 規格與本次計畫。

## 2026-12-02 移除底線快捷按鈕（現行）

依使用者附圖，移除分類標註工具上方「全部加上底線」及「清除底線」兩個快捷按鈕。原文／分類標籤、逐分類／階段選取及已選取區的取消操作沿用；只有前端元件與既有測試調整。48 項元件及 20 項相關桌面／手機 Chrome 流程通過，Vite build 與 diff check 通過；7173 login200、JS 路徑／SHA256 與成品一致，未重啟或 commit/push。

## 2026-12-02 模型測試提示移入輸入框（現行）

依使用者最新指示，模型測試 Raw 輸入框以完整用途／逾時排查說明取代「輸入訊息…」，移除上方重複說明。145 項相關 Vue、3 項既有 Chrome 角色流程與 Vite build 通過；前端成品已更新，未重啟服務或 commit/push。

## 2026-12-02 Omni 四階段輸出循環與教師效能（現行）

使用者回報 Omni 的 D 階段短作答約一分鐘後超出上限，並要求恢復教師端效能／模型資訊及檢查 ABCD。已重現為輸出標註循環：207 字輸入、3949 input tokens、同一證據重複 80 次，66.84 秒耗盡 8192 output tokens；不是輸入容量。僅 Omni 啟用短作答固定分句欄位，沿用嚴格完整性、原文位置與空 codes 語意；其他三 profile 與 Raw 維持。

普通課內 teacher／TA 恢復成功與失敗的效能／模型資訊，output_limit 安全診斷帶 provider 實際數據；缺值保持未提供，學生／學生視角不顯示，原始封包仍工程模式授權。新輪與原輪重試使用修正後 transport，不回填歷史。四階段實測完成，詳細數據及驗證見 history；本節取代先前一般教師不顯示效能的會議導出安排。最終 598 項 Vue、516 項一般後端、151 項相關隔離 DB／權限與既有回歸、4 項 Chrome 流程通過（後端套件有重疊，不相加）；135 項全套 DB opt-in 未啟用。正常 VS/MSBuild 含前端完成，唯一 7173 已重啟為 PID24612，login200、JS 路徑／SHA256 與四 profile 成品一致、stderr 空；未 commit/push。

## 2026-12-02 分類說明四欄清單（現行）

依使用者附圖要求，「編輯分類說明」清單將 A／B／C／D 各排一欄；依內容可用寬度縮為兩欄或單欄。清單視窗最大 1440px，單項編輯仍為原 1000px 上限。已建置並確認 7173 實際 JS 與本機路徑／SHA256 一致；3 項分類元件測試、2 項既有 Chrome 流程及四種寬度版面檢查通過，無後端或真實資料變更，未重啟、commit／push。

## 2026-12-02 階段選單文字調整（現行）

依使用者最新指示，ABCD 階段下拉選單第三項由「階段提示詞」改為「修改階段說明」。仍先切至所選階段，再開該階段學生提示詞／階段說明編輯視窗。25 項相關 Vue、2 項桌面／手機 Chrome 流程及 Vite build 通過，已更新既有 7173 靜態成品，未 commit/push。

## 2026-12-02 階段提示詞先切換至對應作答（現行）

依使用者後續要求，從 D（或其他 ABCD 階段）下拉選單點「階段提示詞」，先切至該階段作答區，完成階段載入後再開啟該階段學生提示詞／階段說明編輯視窗；關閉後留在所選階段，原說明齒輪也開目前階段。本節取代同日前筆「guide 不切換作答階段」的現行效力。模型提示詞／教學規則入口維持原設定行為。

沿用一般階段切換的未送作答處理：教師有草稿時先確認，取消保持原階段及文字、不載入目標／規則或開視窗；確認後依既有規則清除離開的教師草稿。學生原有跨階段草稿保存政策不變。guide 等待 chooseMode 的完成結果，並重驗 generation、帳號／課程、權限及目標；階段讀取失敗或過期不開 editor，原錯誤提示保持。同階段在已刪除回饋時，先退出 trash、重新載入正常階段，再開作答與提示詞。

148 項相關 Vue、10 項 Chrome 桌面／手機流程及 Vite build 通過，含 ABCD 選取、D 背景與 D 視窗一致、取消切換、延遲／失敗載入、同階段 trash 與既有齒輪保存回歸。獨立 review 提出的兩個載入完成邊界已先紅後綠修正並覆核無剩餘問題；截圖已視檢，diff check 通過。7173 login200、實際 JS 路徑／SHA256 對應新成品；不重啟、不另開環境、無 DB／API／模型變更或真實資料寫入，未 commit/push。同步三份 .ai、交付補記及導覽計畫，既有 bundle 大小提示保留。

## 2026-12-02 階段下拉選單加入階段提示詞（現行）

依使用者附圖要求，A／B／C／D 下拉選單在「模型提示詞／教學規則」後新增「階段提示詞」，開啟既有階段說明編輯視窗。以所點選的 settingsStage 作編輯目標，保持目前作答階段及未送草稿；原教師階段說明齒輪保留，並明確以目前作答階段開啟，避免先編 D 後從 A 齒輪誤開 D。沿用教師維護權限、忙碌停用、未保存處理、右上角 ×、焦點返回與既有儲存 API，沒有模型提示內容或後端變更。

擴充既有整合測試先確認缺少第三項時失敗，完成後 144 項相關 Vue、10 項 Chrome 桌面／手機測試全過；涵蓋 ABCD 正確目標、A 草稿與選取保留、原齒輪儲存／重載及學生唯讀。Vite build、diff check 與獨立 review 通過，既有 bundle 大小提示保持，桌面／手機選單截圖已視檢。7173 login200、實際 JS 路徑／SHA256 與最新成品一致；不重啟、不另開環境，未寫入真實課程資料、呼叫模型或 commit/push。保留先前密碼維護及 dialog 關閉調整；同步三份 .ai、交付補記及本次計畫。

## 2026-12-02 設定視窗統一右上角關閉（現行）

依使用者最新指示，分類說明、模型提示詞、教學規則與階段說明四種 dialog 的關閉按鈕統一移至標題列右上角，以 Lucide × 圖示呈現；底部不再有關閉按鈕，保留儲存、還原／重新載入及分類編輯返回清單。關閉控制項具「關閉」可存取名稱及 44px 點擊區；手機標題可換行，× 不換列或縮小。這節取代 12/01「關閉移至 footer」的現行安排，舊紀錄保留。

沿用原 close handler、saving 停用、Escape、Tab 焦點循環與關閉後返回入口；原有未保存確認／捨棄語意不變。其他作答比較、分析細節與活動歷史原本已在右上角，保持既有入口。只改前端版面，沒有 API、資料庫或模型設定變更。

四個設定元件 33 項、選單／個案整合 120 項 Vue 測試通過；8 項 Chrome 桌面／手機流程通過，含四種視窗位置、無底部關閉、深色模式及儲存／焦點返回。Vite build 與 diff check 通過，既有 bundle 大小提示保持。截圖已視檢，獨立 review 無剩餘問題。7173 login200，實際 JS 路徑／SHA256 與最新成品相同，不重啟或另開環境，未 commit/push。保留同日帳號維護文件；未呼叫真實模型或寫入課程資料。

## 2026-12-02 指定帳號密碼維護

依使用者確認的正確帳號及指定新密碼，已完成單一既有管理員帳號重設。交易只更新該帳號密碼雜湊並清除登入失敗／鎖定狀態，保留身分及權限，另留不含秘密的維護稽核。沿用目前 PasswordHasher 設定，提交後以 PortalAccountStore 驗證登入並再次核對持久化雜湊成功。一般建立／改密碼的長度規則不變；未重啟服務、變更產品程式或提交／推送。密碼及完整帳號識別不寫入交接文件。

## 2026-12-01 教師審閱操作左右分組（現行）

教師評語輸入區下方，「暫存評語」靠左；「確認完成／退回」成組靠右，保持成功綠勾與危險紅叉。窄畫面可換行，正式審閱操作維持右對齊。只改CaseFormalPackages結構與CSS，私人暫存、發布、停用條件及權限不變。

16項彙整Vue、3項Chrome桌面／手機深色模式完整流程與響應版面、Vite build及diff check通過；瀏覽器驗證暫存左緣、退回右緣及操作位於textarea下方。7173實際JS路徑及SHA256與新建置一致，不重啟、不另開環境，無DB／API／模型變更，未commit／push。同步更新三份.ai與既有彙整規格；既有bundle大小提示保留。

## 2026-12-01 教師審閱按鈕色彩與圖示（現行）

正式繳交的教師審閱操作「確認完成」採成功綠底白字與勾號，「退回」採危險紅底白字與叉號，沿用已安裝的 Lucide 圖示；桌面、手機及深色模式保持清楚辨識。既有暫存評語、確認／退回流程、停用條件與權限保持，只調整顯示。

16項彙整Vue、3項Chrome桌面／手機完整審閱流程及響應版面、Vite build與diff check通過；既有bundle大小提示保持。Chrome同時檢查圖示及按鈕實際色彩。7173實際JS路徑及SHA256等於最新建置，不重啟、不另開環境，無後端／DB／Migration／模型變更，未commit／push。同步更新三份.ai及既有彙整規格。

## 2026-12-01 補正：決定前的舊評語也只供教師回填（現行）

依使用者再次確認，接受／退回前的教師評語僅為可覆寫的暫存，不可出現在學生API或訊息歷史。唯讀盤點實際DB發現2筆submitted作業仍有舊機制的comment紀錄（只查數量，未輸出文字），因此補強舊資料讀取，而不只保護新私人草稿。

FormalPackages依原sequence_no判斷審閱時間順序：第一次正式accepted／returned之前的comment一律不放進師生Reviews；尚待審閱且沒有新reviewDraft時，只對有權教師／助教以最後一筆舊comment回填ReviewDraft(version0)。第一次暫存寫入原私人草稿表，之後仍以package_id主鍵更新同一行，不累加評語訊息。正式確認／退回發布當次textarea最終內容；先前暫存文字不因有了正式決定而重新冒到學生歷史。已經正式決定之後才寫下的舊公開附註仍保持原可見性。原始舊資料完全不刪／不改、不另建Migration或回填真實資料，教師可持續覆寫私人草稿；內部version只用於競態防護。

新增非空舊comment測試先紅，確認原API確有暴露；修正後168項相關隔離DB／授權／快照／Dashboard測試全過，含同時間不同sequence、教師回填、學生序列化不含文字、反覆暫存只有一行、決定只公開最後評語及正式決定後的舊附註保留。16項彙整Vue及3項Chrome桌面／手機完整流程通過；C#測試0警告錯誤、正常VS/MSBuild含Vite與diffcheck通過，既有bundle提示保持。隔離schema已清除。

核對並停止原專案7173 PID33332，原bin hidden重啟唯一7173 PID33892；登入200、bundle與新建置一致、stderr空。只有後端讀取投影與測試／規格補正，無生產資料寫入／Migration／模型變更，不另開環境、未代交／代審或commit／push。重啟清除Raw暫存，持久歷史保持。這節取代前節未區分正式決定前後之舊comment可見性的描述。

## 2026-12-01 Review：最新作答預覽、私人評語與首頁分流（現行）

依12/01會議附件，學生「彙整繳交」改「繳交預覽」：沿原四／二／一欄直接顯示伺服器解析的ABCD最新未刪除作答、編號及時間，移除手選下拉。最新作答本身須完成AI回饋（失敗／等待中不默默退回較舊成功版）。前端送expectedLatest freshness map，後端自行解析最新並拒絕舊非空Selections；過期預覽409。歷史瀏覽、Diff、修改此版本產生新作答及不可變package快照保持；退回後只修A即自動更新A、沿用BCD。未送出的本頁文字不算持久化最新作答。

每次繳交新增一份可更新的私人教師評語草稿，供原有權審閱的教師／助教共用，expectedVersion避免覆蓋。暫存不改submitted、不增加公開review事件、不改待辦／通知，學生DTO完全省略reviewDraft。確認完成／退回同交易發布目前textarea內容並清除草稿；退回原因仍必填。已有草稿時省略expectedDraftVersion也409，防舊客戶端刪掉別人新草稿；無草稿舊呼叫相容。舊公開comment/review歷史不刪、不回填為草稿，舊comments寫API409引導暫存。草稿回填、ABCD切換保留、父層同步同一學生不清空、409保留輸入及重新載入前捨棄確認均已驗證。

048_case_package_review_drafts.sql僅新增私人草稿表及完整性觸發器；原review表為append-only無法用作單筆可改草稿，沒有重建或清空既有DB。實際仍PostgreSQL／SQL Migration，非附件泛稱SQLServer／EF。已套用現有DB048；既有course/member/assignment/submission/grade/chat/formal/rule資料fingerprints前後相同，新表沒有虛構草稿。

教師首頁上方分開「個案分析待審閱／一般作業待批改／課程問答待回覆」，新teaching-summary由伺服器依成員、課程、TA評分權及學期計算；個案卡位於首屏並直接連待審學生指定版本。Tasks沿原最新submitted投影，draft仍待審，accepted／returned未重交排除，重交增加；活動歷史保留正式事件，draft不列入。中英文Dashboard資源同步，/tasks的firstTaskUrl不受目前分頁影響。

個案介面文案去除重複「整份」，教師查閱入口稱「歷史作答」，真正AI回饋名稱保留。四種助教設定modal關閉鈕移footer，原儲存／還原／驗證／焦點保持。Ollama空回覆、格式／請求／截斷／重複等既有驗證與重試沿用；有效已完成但annotations=[]新增中性說明，不判學生不合格、不按速度判錯。Prompt、四模型profile及原文標註解析不改。

驗證：587全Vue通過；484一般後端通過／134 DB opt-in略過，另167相關隔離DB／授權／來源／提示／Dashboard回歸全過（與一般有重疊不相加）。048非空升級及rerun保持歷史fingerprints與公開舊comment、不虛構draft；隔離schema已清除。42項Chrome師生桌面／手機／歷史／完整流程全過，另3項重跑含截圖（重疊），Dashboard及預覽已視檢。原過時單階段寫入E2E改為保留歷史唯讀的回歸，新ABCD E2E接手正式生命週期。C#測試／helper0警告錯誤、正常VS/MSBuild含Vite通過，既有bundle提示保持，diffcheck通過。

核對並停止原7173專案PID30556，套048及正常重建後原bin hidden重啟唯一7173 PID33332；login200、匿名summary/packages401、live JS路徑／SHA256等於最新bundle、stderr空。沒有另開環境；重啟清除Raw暫存，DB歷史保持。沒有真實模型呼叫、真實課程代交／代審或commit／push；教授臨床判斷及12/15真實帳號UAT待人工驗收。詳[需求對照與交付](../docs/review-2026-12-01.md)。同步更新規格／角色／用語及本次計畫，歷史舊決策保留。

## 2026-12-01 學生 ABCD 彙整選版響應欄位（現行）

依使用者要求，學生彙整繳交的四階段版本選擇與原文預覽改為獨立格狀群組，寬畫面四欄，中等寬度 A／B、C／D 兩列，窄畫面單欄。依彙整區實際可用寬度（具名 CSS container query）決定欄數，不單看螢幕，保留側邊欄時也不擠壓長文。可用寬度大於1100px四欄、620–1100px兩欄、620px以下單欄；卡片保留完整純文字換行、原版本選單與自動預覽。整份狀態及繳交按鈕留在格狀群組下方，不混入任何單階段欄。

只有 CaseFormalPackages 學生選版區的結構／CSS 改動，教師名冊及正式快照版面不變，選版、四階段就緒、整份提交／退回／重交規則、API、授權及DB均不變。15項既有彙整Vue與3項Chrome通過，含桌面／手機整份生命週期，以及1920四欄、1440兩欄、900／390窄容器單欄、縮放保留四份選版與預覽、不自動提交、不橫向溢出；兩種欄數截圖已視檢。先紅確認原一欄，再綠驗證新排版；測試將900px期望調為依側欄後實際窄容器的一欄，保持可讀性。Vite build與diff check通過，既有bundle提示保持。7173 login200、live JS路徑與SHA256等於本次建置，不重啟、不另開環境。無Migration／後端／模型修改，未寫真實資料、代交／代審或commit／push。同步更新三份.ai與既有彙整規格。

## 2026-12-01 個案分析課程預設進入 AI 助教（現行）

依使用者要求，直接開啟 /courses/{id} 且未指定 section 時，若課程 caseAnalysisEnabled=true，預設顯示「個案分析 AI 助教」。教師仍先進「學生作答歷程」，學生沿原「作答」入口；一般未啟用課程維持課程內容。不是按課程名稱猜測，不自動啟用任何課程或修改資料庫。

CourseDetailView 與 App 側邊欄／麵包屑共用 resolveCourseSection，確保內容及選取狀態一致。明確的 home／units（相容別名）、設定、討論、歷史正式版本等 section／深連結保留原目的地；無效或未授權 section 維持 home fallback，單元及其他活動頁不套用課程預設。單元頁與左側「返回課程內容」、設定的「課程內容與單元」、課程卡片的單元作業通知均改明確 section=home，以免被新預設帶至助教。一般課程入口／課程名稱麵包屑則採新預設。

571 項全 Vue、4 項 Chrome 師生桌面／手機入口與明確內容回歸、Vite build 及 diff check 通過；測試包含 teacher／TA／student 預設、未啟用課程、內容別名與權限 fallback。原單元返回連結測試已同步驗證 section=home，API mock 仍使用原無 query 資料端點。只有前端導覽改變，無後端／Migration／API／Prompt／授權變更，沒有真實模型呼叫、資料寫入或代交／代審。7173 login200，live JS 路徑與內容 SHA256 等於最新建置，不重啟、不另開環境；既有 bundle 提示保留。未 commit／push。同步更新三份 .ai 及既有課程規格。

## 2026-12-01 課內階段撰寫說明可編輯（現行）

教師「AI 助教設定」的「教師階段說明」標題右側新增齒輪選單「編輯階段說明」，沿原視窗風格逐階段修改核心問題、階段說明、參考面向（每行一項）及撰寫重點。首次帶入 stage-guidance.json 原文；已有課內文字則帶入已儲存版本。ABCD 名稱、英文名稱及平台安全／分類碼／模型設定不開放在此修改。學生唯讀顯示本課設定，頁籤內核心問題同步更新；未送草稿、其他階段／課程與既有紀錄不被覆寫。已儲存的課內指引使用教師調整來源提示，預設仍留原來源聲明。

資料沿用既有 append-only case_classification_rule_versions.teaching_guidance JSON，每階段加可選 writingGuide（coreQuestion／description／topics／writingFocus），無新欄位、Migration 或既有資料回填。PUT /api/courses/{course}/case-analysis/rules/guidance/{stage} 使用同一課程 advisory lock、expectedVersion 及更新版本；僅本課 teacher 可寫，TA／student／跨課／封存拒絕，學生視角仍由既有 controller guard 拒絕。讀取由既有 config API 新增 writingGuidance 投影，僅含可公開給本課學生的撰寫指引，不暴露教師補充／完整提示。其他分類、教學補充及模型提示的保存保留 writingGuide；audit 只記版本／階段／操作者，不存文字。

核心問題 300 字，說明及撰寫重點各 2,000 字，參考面向 1–20 項且每項 200 字，合計 16,000 UTF-8 bytes；驗證控制字元／無效 UTF-16，前端純文字輸出，不允許欄位注入模型設定。沿既有整份 teaching_guidance 的 66,000 bytes DB 限制，所有新版本插入前以 jsonb::text 同算法預檢，超出回 400 並回滾，不擴大儲存限制。

後續新輪 system 透過 CaseTeachingRules.Append 帶入 writingGuide，明確為本階段最新教學參考，取代預設指引、不是個案事實／必填項或新分類；平台輸出及安全邊界優先。B 修復只從當輪原 prompt_snapshot 取該指引及回饋補充，沒有讀最新規則；原失敗輪重試保持舊快照，新輪使用新設定。未設定 writingGuide 時提示字串及預設雜湊保持，Raw 不注入指引；四個 Ollama profile 的 SHA256 完全不變。沒有呼叫真實模型或驗證臨床品質。

編輯視窗支援未儲存捨棄確認、409 保留文字／重新載入、預設內容帶入、帳號／課程變更清除與忽略晚到回應、Escape／焦點返回。只開視窗不寫 DB，點儲存才新增設定版本。

驗證：564 項全 Vue、484 項一般後端通過／122 DB opt-in 略過；另 155 項隔離規則／授權／模型／歷史測試全通過（與一般測試重疊，不相加），含新增持久化、課程及階段隔離、版本衝突、超過 66KB 回滾、舊 snapshot 重試與四模型實際 HTTP mock 封包／Raw 隔離。非空舊資料升級、rerun 與歷史 fingerprints 通過，獨立 group_test schema 已清除。34 項 Chrome 師生桌面／手機與整份流程通過，教師儲存後重載仍正確、學生只有唯讀指引；桌面截圖已視檢。C# 測試/helper 0 警告錯誤，Vite 及正常 VS/MSBuild 通過，既有 bundle 提示保持，diff check 通過。第一次正常建置被原 exe 鎖住，核對 PID20680 確為本專案唯一7173後依既有授權停止，重建成功並原 bin hidden 啟動 PID30556。login200、匿名rules401、live JS 路徑／SHA256 對應最新建置、stderr 空；沒有另開環境。重啟清除 Raw 暫存，DB歷史不變。未代存生產規則、未代交／代審、未 commit／push。同步更新三份 .ai、chat／Ollama規格及本次計畫。

## 2026-12-01 AI 助教設定選單化（現行）

依使用者要求，教師 AI 助教設定的「分類定義」標題右側改為齒輪選單，選取「編輯分類定義」開啟原逐項編輯視窗；定義收合時也可操作齒輪，不會連帶展開定義。ABCD 每個階段標籤旁新增獨立下拉箭頭，提供「模型提示詞」及「教學規則」，移除原頁面下方的編輯按鈕及共用補充標籤。此節取代 11/30 編輯按鈕移至表單下方與分類定義內 actions slot 的目前入口安排。

編輯目標階段與目前作答階段分開；從 A 開 B 設定仍保留 A 草稿及選取狀態。原三個 modal、逐模型選擇、未儲存提示、版本衝突及儲存後套用流程保持，新增可選 headless 入口重用既有視窗。僅原 canMaintainRules 的本課教師顯示入口；學生、助教及無維護權教師不出現可寫選單，沒有改變後端授權。

CaseSettingsMenu 使用既有 Lucide 圖示／主題；浮層依視窗定位，避免窄畫面橫向頁籤裁切。支援方向鍵、Home／End、Escape、點外關閉與 modal 關閉返回原觸發鈕；手機自動捲動時重新定位，避免剛開選單即消失。頁籤與設定箭頭是同層按鈕，沒有巢狀 button。

558 項全 Vue 測試、30 項 Chrome 桌面／手機流程與 Vite build 通過，含未選階段編輯保留作答、齒輪不展開定義、鍵盤焦點返回、窄畫面選單不裁切、逐模型提示／教學規則／分類保存與整份繳交回歸。首次手機測試發現自動捲動造成選單消失，改重新定位並加入捲動回歸後全數通過。既有 bundle 大小提示保持。確認 7173 login 200、live JS 路徑與 SHA256 均等於本次建置，不重啟、不另開環境。無後端／DB／Migration／API／Prompt 內容異動，未呼叫真實模型、未改真實課程設定或代交／代審，未 commit／push。同步更新三份 .ai 文件、既有個案分析規格及本次計畫。

## 2026-12-01 分類設定直接帶入 Ollama tag 判讀資料（現行）

依使用者補充，所有新階段分析都將有效分類代碼、名稱、說明及關鍵詞帶入 Ollama 的既有 system 分類目錄；未保存課內規則（catalog 0）的課程也會使用 category-definitions.json 說明，初始目錄標示設定檔版本。此節取代前節「初始版0只有教授保存後才送說明」的現行效力。教授非空說明優先；舊空白原名分類以設定檔補足，改名／新碼不套錯預設，停用及父子啟用狀態保持。

CaseModelPrompts.Compose 與新turn的rule_snapshot共用ResolveDescriptions，實際送出與保存的有效分類內容一致。原API設定資料列不回填；新輪以原欄位保存有效快照。舊prompt_snapshot、rule_snapshot及舊metadata為NULL的重試保持當時分類／提示，不重新套現在預設。原teaching template Get與FeedbackRequirements雜湊保持，僅新呼叫的catalog組裝啟用帶說明；既有C#重建舊prompt的預設路徑保持。沒有新增模型名稱tag、API路由、DB欄位或Migration。

不在每個annotation slot重複整份說明，也不改format.codes的字串enum、原文驗證、B修復及模型分類權責。一般與自訂教學提示、普通與slot標註，均由現有Ollama傳輸帶單一分類目錄；Raw不注入分類。四個profile的hash完全不變，沒有修改ctx／output／sampling／timeout等生產設定。

12組四模型普通／slot／自訂提示實際HTTP mock請求回歸先紅後綠，確認設定說明真的存在messages或Omni ChatML prompt，輸出code enum不變，Raw無分類。478一般後端通過／120 DB條件略過，另149隔離分類／授權／重試及模型相關通過（數字有重疊不相加），含新輪初始目錄與舊空白快照重試隔離、新舊教授定義、非空升級／rerun及schema清除。部分舊授權／選模／時鐘／診斷fixture只用16K／12KB預設，新增全目錄後先被容量預檢擋住；這些fixture改共用CaseTestBudget讀部署profile的32K／48KB，專門低容量邊界測試維持原值，未改生產上限。

C#測試/helper及正常VS/MSBuild含Vite通過，既有bundle提示保留，diff check通過。核對原專案7173 exe後停止PID33472，原bin唯一7173更新PID20680；login200、匿名rules401、bundle一致、stderr空。重啟清除Raw暫存，DB歷史不變；未呼叫真實LLM或重送學生答案，未代存生產規則／代交／代審／commit／push。這是封包與資料流程驗證，不代表臨床分類品質已驗證。

## 2026-12-01 分類說明共用設定與教師編輯帶入（現行）

依使用者要求，將原 categoryDefinitions.js 的43項名詞說明逐字移至 Configuration/CaseAnalysis/category-definitions.json。檔內含來源／初始版識別；不新增臨床內容、不宣稱專業驗證。Vue各處定義查閱及編輯帶入共用該JSON，ASP.NET Core同檔embedded作為尚無課內版本時的初始Defaults，啟動檢查代碼／標題與既有目錄一致、說明長度合法。

教師開逐項編輯時，既有非空課程說明優先；舊空白且代碼／標題與初始設定相符者，帶入同一份預設文字讓教授修改。改名或自訂分類不按代碼猜說明，也不將「尚未提供詳細定義」提示填成真實資料。僅開啟不寫DB；教授按原儲存後，完整文字沿原課程append-only規則／expectedVersion保存，後續UI與模型目錄採已存版本。預設檔不是每次強制覆寫教授設定的來源。

既有課內版本、AI prompt／rule snapshots、正式作答及重試不回填或重寫。原版0調校後System Prompt與FeedbackRequirements雜湊保持，四個Ollama profile未改；分類說明在教授保存的新規則版本後進入既有catalog組裝。沒有新Migration、初始化資料改寫或生產課程代存設定。

編輯帶入及後端初始說明測試先紅後綠；201聚焦Vue與552全Vue（重疊不相加）、28Chrome師生桌面／手機全過；C#／PortalSmoke各0警告錯誤，465一般後端通過／119 DB opt-in略過，另135隔離規則／授權／模型payload／歷史相關全過（與一般有重疊）。DB測試確認教授新舊說明進入各輪request且原snapshot不變、別課不受影響；非空既有升級及rerun通過，獨立group_test schema已刪除。初輪測試使用舊16K／12KB預設而容量失敗，改測試fixture讀既有部署profile的32K／48KB；未提高生產模型額度或略過容量檢查。第一次sandbox內testhost無法完成已停止，授權socket環境執行後取得真實紅／綠結果。

正常VS/MSBuild含Vite與diff check通過，既有bundle大小提示保持。確認7173原PID28032的專案exe後停止、原bin唯一7173重啟PID33472，登入200、實際bundle與建置一致、stderr空。重啟清除非持久化Raw記憶，資料庫歷史保持；未呼叫真實LLM、未代交／代審／commit／push。設定檔預設需隨程式建置，教授之後透過UI保存則不需重建或重啟。

## 2026-12-01 移除教師 AI 分析使用統計區塊

依使用者截圖要求，教師「學生作答歷程」移除「AI 分析使用統計（不含私人作答內容）」收合表、全課程合計及逐人逐階段次數列表，並移除僅供該表使用的前端合計計算及樣式。教師仍沿既有共用學生選單查閱AI草稿、彙整繳交與審閱；無查閱權限的說明改為「目前沒有查看學生作答的權限」，不再指向已移除的統計表。

records資料仍服務既有名冊及權限流程，後端統計API、學生與AI互動紀錄、計數資料完全保留，沒有刪除DB資料或改寫授權。測試原由統計表點學生改沿現有共用選單。

131項相關Vue、2項Chrome教師桌面／手機跨彙整及ABCD草稿流程、Vite建置通過。Chrome驗證統計區塊消失、學生選取及歷史內容保持；diff check通過，既有bundle大小提示保持。無Migration／後端／Prompt變更、無代交／代審或模型呼叫，前端靜態檔更新，不重啟、不另開環境，未commit/push。

## 2026-11-30 模型測試頁籤名稱

依使用者指定，右側Raw頁籤「AI 模型對談」改為「模型測試」，只改顯示名稱及用語規範，原位置、圖示、對談、提示詞隔離與權限不變。14項相關Vue與Vite建置通過，既有bundle提示保持；7173新靜態檔已更新，無DB／API異動，未commit/push。

## 2026-11-30 下方退回評語去除重複顯示

依使用者指示，目前退回原因已在正式作答上方顯示時，下方「教師評語與處理紀錄」不再重複列出同筆最新退回事件；若去重後為空，同時隱藏該標題。依原API事件序列辨識最新returned，僅在目前狀態returned且評語與上方returnReason相同時省略一筆；其他獨立評語、較早退回（即使同文）與確認紀錄保持。資料庫及Dashboard完整活動歷史均未刪除或改變。

15項Vue及2項Chrome桌面／手機完整繳交退回重交確認與四筆歷史活動流程、Vite建置通過；去重測試包含保留同文舊退回及不同教師評語，空標題不顯示。diff check通過，既有bundle提示保持。只改前端投影，不改API／Migration／審閱狀態，7173新靜態檔已更新，未commit/push。

## 2026-11-30 提示詞與教學規則編輯移至測試框下方

依使用者指示，「編輯本階段模型提示詞」與「各模型共用補充／編輯教學規則」整組移到教師階段作答表單下方，教師可先填寫／測試再考慮調整。兩個原元件及ref／事件／權限原樣移動，不更改模型選擇、提示詞生效、未儲存提示或送出流程；分類說明編輯仍在分類定義內。

154項相關Vue、10項Chrome師生桌面／手機與提示詞／規則保存回歸及Vite建置通過；Chrome驗證兩入口在composer後方、各模型與階段編輯／還原正常。只改前端排列，無API／Migration／Prompt內容變更。7173提供新靜態檔、不重啟，既有bundle提示保持，未commit/push。

## 2026-11-30 個案分析作答框與師生送出文案

各階段作答框師生共用placeholder改為「請輸入本階段的個案內容」。一般送出按鈕沿既有canTrialStages角色判斷：教師／助教「驗證調整後的 AI 回饋內容」，學生「取得 AI 助教回饋」。Raw模型對談維持原「輸入訊息…／傳送」，既有重試、同請求重送與回覆中狀態文字保留。只改顯示字串，不改角色資格、send、payload、AI回饋、權限或持久化。

131項相關Vue、4項Chrome師生桌面／手機及Vite建置通過，驗證placeholder、兩角色確切按鈕文字、草稿及原互動保留，diff check通過。既有bundle大小提示保持，7173提供新靜態檔；無Migration／後端變更，未commit/push。

## 2026-11-30 AI 助教設定入口與修改版本操作（現行）

依使用者要求，教師右側「教師AI試用」改名「AI 助教設定」並使用既有Lucide Settings齒輪；預設仍先顯示學生作答歷程。設定區保留各階段作答測試、回饋、逐模型／階段完整提示詞、跨模型共用教學規則及既有選模。右側Raw頁籤改「AI 模型對談」，仍不注入階段教學指令／分類規則，保留原語言指示、暫存記憶／清除、限流與課程角色授權，未修改LLM payload。

分類說明編輯入口移入設定區可收合「分類定義」內，展開後可開原逐項編輯modal；教師試寫及定義仍在同一工作區，不把可寫入口放到學生或正式作業快照。共用定義元件新增actions slot，其他學生／教師唯讀定義無編輯控制。沿原expectedVersion、API與立即套用機制，不另建設定狀態。

回饋旁「複製到輸入框」改「修改此版本」，加入PencilLine與ArrowUpLeft，tooltip說明帶回作答框；保留原文完整複製、草稿覆蓋確認、修改來源關聯、切回作答與聚焦捲動，不自動送出或修改歷史。

566全Vue、26Chrome桌面／手機師生與模型／教學規則保存及整份流程通過，Vite建置與diff check通過（既有bundle大小提示）。含齒輪、Raw無工程功能外洩、分類編輯新位置、跨模型／階段隔離與現有權限、修改版本雙圖示及不送出測試。桌面截圖已視檢。無後端／Migration／Prompt／真實課程規則或真實模型請求變更，7173提供最新靜態檔，不重啟，未commit/push。

## 2026-11-30 移除回饋中的未提及清單（現行）

依使用者要求，PhaseAnnotatedAnswer 移除「本階段未提及／其他階段未提及」及其ABCD列舉，不再顯示未辨識分類的長清單。同時移除僅服務該清單的計算與樣式、操作說明的舊句。已辨識分類按鈕、原文／標籤切換、複選底線、徽章與說明不變；師生仍可由既有可收合四欄分類定義查全部啟用術語，沒有刪除分類、歷史標註或模型分析資料。

48項分類互動Vue、2項Chrome桌面／手機深色的標註與定義回歸、Vite建置通過；驗證清單不存在、只保留已辨識操作、原文不變、hover／鍵盤長定義可捲動及Escape關閉。舊清單測試改為現行僅已辨識分類，其他定義安全及焦點回歸保留。只改前端，無Migration／API／Prompt／權限異動；7173新靜態檔已更新，未commit/push。

## 2026-11-30 作答及教師處理標題一致，移除重複退回文字

彙整正式檢視新增「學生作答」標題（階段名稱以次要文字保留），與 AI 助教回饋、教師評語與處理紀錄、教師評語欄位統一相同1rem字級與字重。退回事件不再重複顯示「退回修改」粗體，保留教師、日期及有色評語徽章；確認完成及一般評語事件仍保留操作名稱以免空評語紀錄失去意義。事件可及名稱保留原操作，沒有改變審閱狀態或資料。

14項Vue及2項Chrome桌面／手機整份流程、Vite建置通過；Chrome驗證退回粗體不再顯示、原評語徽章保留及所有區塊標題計算字級相同。只改顯示，無DB／API／Prompt改動，7173沿新靜態檔，未commit/push。

## 2026-11-30 教師評語紀錄精簡與有色徽章

彙整繳交的標題改為「教師評語與處理紀錄」，編輯欄同改「教師評語」，移除這兩處「整份」。處理紀錄改同列顯示操作、教師姓名、日期及評語徽章；短評如「不接受」以徽章顯示，沿既有退回橘／確認綠／一般評語中性色，長文可換行不截斷，空評語不產生空徽章。文字安全輸出，沒有將評語內容轉換成新審閱狀態。

14項彙整Vue、2項Chrome桌面／手機完整繳交退回重交確認流程及Vite建置通過；既有bundle提示保持。只改顯示，無DB／API／權限／審閱流程異動，7173靜態檔已更新，未commit/push。

## 2026-11-30 移除階段核對，師生共用分類術語定義（現行）

依使用者指示，移除教師 AI 試用回饋、學生 AI 草稿、整份正式繳交及舊唯讀繳交中的「階段核對（依 AI 分類標註）」顯示。保留原 AI 回應、分類標註、歷史快照及解析資料，不改 Prompt、評分或審閱流程。

學生作答區原可收合 ABCD 四欄分類定義抽為共用 CaseClassificationDefinitions，沿用原 CaseCategoryReference 安全 tooltip；教師查閱 AI 草稿及正式作答也可展開查分類定義，教師自己的試用回饋同樣提供。預設收合、桌面四欄／窄畫面兩欄或一欄、滑入／聚焦／點選及收合清除說明保持。歷史版優先採當時 ruleSnapshot，不用目前課內規則覆蓋；切換正式階段會清除舊 tooltip。停用分類仍不顯示。

2項新草稿／正式歷史定義回歸先紅後綠，179項相關Vue、6項Chrome師生桌面／手機及Vite建置通過。驗證歷史定義不受新版覆蓋、四組可收合定義、切階段／收合清tooltip、無階段核對區、既有草稿及整份審閱不變；Chrome皆合成資料無真實代交／代審。既有bundle大小提示保持。無Migration／後端／API／授權或模型設定變更，7173沿新靜態檔，不重啟，未commit/push。

## 2026-11-30 核心問題直接置入選中頁籤（使用者更正）

使用者澄清「整合至頁籤」是指問題直接接在選中頁籤的階段名稱後、下一頁籤前。已移除下方獨立問題面板，只有選中的 ABCD 作答頁籤包含該階段核心問題；其他頁籤仍只顯示徽章與名稱，回饋不附問題。問題保留原文，以一般字重顯示，可換行，原手機橫向頁籤捲動保持。取代前述獨立單列方案的現行效力，保留舊紀錄。

130 項 Vue、4 項 Chrome 師生桌面／手機及 Vite 建置通過，確認問題是選中 tab 的子節點、切階段只剩對應問題、草稿與分類互動保持。原頁籤標題測試改驗穩定 aria-label，新問題內容另驗。桌面截圖已確認合併。無後端／資料／Prompt異動，7173新靜態資產已生效，未commit/push。

## 2026-11-30 AI 對話測試靠右與用途說明（現行）

依使用者指示，作答／回饋同列的 AI 對話測試靠最右側，未選時採一般字重與原 muted 色，選中仍沿既有頁籤樣式，保持鍵盤順序及原手機橫向捲動。Raw 說明改為模型測試，不套用各階段教學提示詞與分類規則；教學分析逾時時可切換模型、簡短提問確認回應。此文案不宣稱能避開逾時，既有 Raw 語言指示／非持久化／授權完全保持。

130 項相關 Vue、3 項 Chrome 一般教師／學生／管理員回歸及 Vite 建置通過；Chrome實測靠右幾何位置、新說明、教師對話與學生不顯示測試入口。首輪Chrome命令含管線字元遭cmd解析，改單一grep後全過，非產品失敗。只改 UI／文案，無 API、DB、Prompt 或模型設定異動；7173提供新靜態檔，不重啟，未commit/push。

## 2026-11-30 核心問題整合至目前階段（現行）

依使用者指示移除作答區上方「四階段核心差異」完整表格，改於 ABCD 頁籤內容最上方只顯示目前階段名稱與原核心問題，切換同步更換，未選階段不顯示；回饋、彙整與 Raw 不顯示這條作答提示。沿用 stage-guidance.json 原文，不改 AI Prompt。既有可收合單階段指引與四欄分類定義保持。

130 項相關 Vue、4 項 Chrome 師生桌面／手機及 Vite 建置通過，驗證單一問題、階段切換與草稿保留；桌面截圖已視檢。只改 UI，無資料庫／API／授權異動。7173沿既有程序提供新靜態檔，未commit/push，保留工作區其他變更。

## 2026-11-30 分類定義可收合（現行）

作答區分類定義改原生 details／summary，預設收起，點「分類定義」展開原 ABCD 四欄；保留窄畫面換行及 hover／focus／click 定義。收合立即清除浮動說明，避免殘留 tooltip。未改草稿、分類、Prompt、資料或權限。

130 項相關 Vue 及 Vite 建置通過；4 項 Chrome 師生桌面／手機回歸確認預設收合、展開、收合清除 tooltip 與草稿保留。既有 bundle 大小提示保持；7173沿現有靜態檔，不需重啟或 Migration。未commit/push。

## 2026-11-30 分類定義四直欄（現行）

依使用者指示，作答區既有「分類定義」內改為 A／B／C／D 四個直欄，每欄項目逐行排列，保留分類滑入／聚焦／點選說明。1100px 以下兩欄、600px 以下單欄，避免窄畫面橫向溢出；其他使用 CaseCategoryReference 的位置仍維持原中文列舉。只改顯示，不改分類、Prompt、API 或資料。

Vite 建置與既有4項Chrome師生桌面／手機順序、tooltip及草稿保留測試通過；桌面截圖確認四欄。7173沿既有程序提供最新靜態資產，不需Migration或重啟。未commit/push，保留原工作區修改。

## 2026-11-30 作答指引與輸入區順序（現行）

依使用者指定，師生作答工作區依序為：四階段核心差異表 → ABCD頁籤（學生另含彙整）與目前單一階段撰寫說明 → ABCD全部啟用分類定義 → 文字輸入框。學生既有共同題目放核心差異表前，維持原文。單階段說明可收合，不再在教師作答區同時列四階段詳細段落；四階段核心問題獨立成共用CasePhaseOverview。

分類定義從說明旁欄移出，以四個精簡中文條列分組，共用既有CaseCategoryReference的滑入／聚焦／點選tooltip；不顯示停用項目，不重複四份「分類定義」標題。切階段只更換單階段說明，ABCD分類參考維持可查。作答／回饋切換保留輸入內容，回饋及Raw不顯示這些作答輔助區；彙整及教師提示詞編輯保留。

只改Vue與相關回歸，不改題目／分類內容來源、AI prompt、資料庫、API或授權。564全Vue、26Chrome合成師生桌面淺色／手機深色及Vite建置通過，包含DOM順序、只一階段說明、4組分類、tooltip安全互動及未送文字保留；截圖已視檢，既有bundle大小提示保持。未commit/push，保留先前工作。

## 2026-11-30 回饋頁移除下一階段與繳交紀錄（現行）

依使用者指示，個案分析回饋下方移除「下一階段」按鈕與舊「作答繳交紀錄」元件；階段仍由上方ABCD頁籤選擇。一般作答／回饋不再查舊submissions API或依舊階段交件資料判定刪除保護。刪除來源保護改只依現行彙整package來源與載入完成狀態；彙整已引用的版本仍不能刪。

彙整繳交頁的交件、版本、教師評語／確認／退回及歷史保留，沒有刪除任何DB資料或變更授權／Prompt。舊明確深連結的相容拒絕／唯讀處理保持。128項聚焦Vue、桌面／手機2項Chrome及Vite建置通過；既有bundle大小提示保留，未commit/push。

## 2026-11-30 完整提示詞按模型及階段編輯（現行）

依最新澄清，已將原固定C#教學文字移至embedded預設resource，新增課程×模型×ABCD的完整教學／回饋與分類／標註編輯modal及GET／PUT /rules/prompts/{stage}/{profile}，不是僅附加補充。儲存／單組還原直接影響對應模型與階段的新學生分析及教師試用；其他課／模型／階段及舊快照不變。原分類目錄與共用補充保持，相同共享版本409防覆蓋。實際teacher寫、TA依原讀權、學生／跨課／非active寫入拒絕。

047在規則表加model_prompts，在訊息加nullable不可變model_profile；新user／assistant保存確切profile和原prompt_snapshot，舊NULL不回填。兩個同tag profile重試不再由前端猜第一個。自訂prompt分支移除舊硬編教學要求，B重整／annotation修復沿當輪教師指令，保留真正重複／schema／原文證據驗證；欄位及合計長度、傳輸控制標記、正確profile context預檢保持。原四profile設定及撰寫指引不改，Raw不加ABCD教學。詳[現行規格](../docs/case-analysis-chat.md)。

完成C#／helper各0警告錯誤；四階段原system／FeedbackRequirements雜湊完全一致；464一般後端通過／118 DB條件略過，另117隔離相關測試全過（有重疊不可相加），非空046→047／rerun保留舊規則／共用補充／訊息及整份1/4/1，schema已清除。562 Vue／22 Chrome合成桌面及手機通過，包含多模型獨立保存、跨階段隔離、單組還原與師生完整流程。獨立審查找到同tag重試／B格式過度限制已修並回歸，升級fixture空rule_snapshot已改合法現有單項，不改正式資料。

047已套用7173對應DB，13張既有表前後指紋保持（排除新增欄位），舊model override皆{}、歷史profile皆NULL。正常VS/MSBuild含Vite成功，既有bundle>500KB提示保持；原PID9228核對路徑後停止、原bin唯一7173重啟PID28032，login200、新prompt／packages匿名401、最新bundle一致、stderr空。未呼叫真實LLM、未替真實課程寫入自訂提示、未代交／代審／commit／push，沒有重建已刪獨立繳交。臨床品質及實際模型遵循需教授驗收。

## 2026-11-30 清除舊獨立繳交，正式作業只留彙整（現行）

使用者明確要求刪除先前各階段獨立繳交紀錄。已於目前7173對應DB一次性交易刪除2筆case_formal_submissions及4筆case_formal_review_events；兩表現為0筆。保留1份case_formal_packages、4個階段快照及1筆整份審閱，所有ABCD分析／AI回饋、課程、成員、其他作業、成績、規則及audit資料保持。

教師移除「舊階段繳交紀錄」入口，正式操作只顯示整份彙整及AI草稿。學生一般回饋不再顯示空白的舊單階段交件區塊。舊資料表／唯讀API及無效深連結處理保留相容性，舊寫入HTTP409不變，不重建舊資料、不把草稿當作繳交，也不將失效舊連結自動跳到其他版本。此節取代前文「舊phase資料持續保留」的現行效力，保留舊日期決策脈絡。

這是明確授權的目前環境資料清除，不寫成會自動刪其他環境資料的Migration；不新增一般刪除API或放寬既有歷史保護。

先查筆數及外鍵（只有old reviews引用old submissions），再交易試刪後rollback；正式交易於public、核對預期2／4筆與外鍵、鎖定兩舊表、只暫停舊review immutable trigger，依序清old reviews／submissions並恢復trigger，13張保留表前後指紋一致才commit。未停用FK或整份trigger，最終舊表0／0、彙整1／4／1。未輸出答案或連線憑證。

UI入口回歸先紅後綠，543全Vue、20Chrome合成師生桌面／手機及Vite建置通過，舊元件唯讀／分類回歸改由元件直接測試、沒有保留已移除的入口供測試點擊；有效彙整歷史及交件／退回／重交／確認保持。7173提供最新bundle、登入200，diff check通過，既有bundle大小提示保留。無後端／Prompt／Migration變更、真實代交／代審、commit/push，保留原dirty工作區。

## 2026-11-30 繳交狀態色彩與未交停用（現行）

依使用者要求，正式繳交名冊以文字＋色彩區分：首次已繳交藍、重新繳交紫、已退回橘、未交灰、既有已確認完成綠，淺／深色皆適用。重交為status=submitted且version>1的顯示投影，退回／確認完成以目前狀態優先，未新增API或DB狀態。整份版本選單文字與所選版本狀態同步，保留原交件／審閱流程。

未交學生留在名冊、計數及篩選，正式名冊按鈕及正式檢視的共用學生下拉選項停用；舊phase名冊也停用當階段未交列。教師仍可在「學生AI草稿」選這些學生查看已有AI歷程，不以正式未交隱藏其草稿。已有交件與歷史版仍可選，既有來源／權限不變。

## 2026-11-30 教師AI試用保留對話、教學規則直接生效（最新更正）

依使用者本輪明確更正，取代先前「測試專用、確認才套用」構想：右側教師AI試用保留ABCD階段、AI對話及每次選模。一般本課教師／助教可以建立及送出Raw，學生及跨課不得建立或送出；登入及實際課程／功能授權、回覆前重驗、限流、所有人隔離與暫存生命週期保持。刪除仍只清本人暫存，退選後也能清除。管理工程入口保留，詳細封包／錯誤診斷仍需Administrator＋engineering=true＋本課staff，不因恢復教學對話開放。

沿現有課內版本化教學回饋／分類標註補充modal及逐項分類編輯器；儲存後直接生效於本課同階段學生下一次分析及教師試用，不新增測試草稿／發布／套用流程。按鈕明示「儲存並套用至本課」，說明跨模型共用本課同階段規則、其他課程不受影響。歷史回饋／原prompt快照及重試保持當時版本，不重算舊作答。

各模型仍沿各自profile、transport、token與相容性設定；教師編輯的是受保護system之下的教學補充及分類規則，不直接改連線／schema／parser／原始system基底。Raw仍只套既有語言指示，不注入ABCD教學補充；若未來要調整Raw system或逐模型獨立教師規則，須另行定義。本輪沒有新增這類編輯器或資料庫欄位。

542全Vue、454一般後端（112 DB opt-in另略過）、101隔離DB／模型mock／授權相關及18Chrome合成桌面／手機通過；一般與DB相關有重疊，不相加。隔離非空升級／rerun及schema清除完成，無新Migration。教師課內儲存後下一學生分析取得新補充、舊重試仍用原快照已驗；一般teacher／TA可Raw、學生／跨課拒絕、診斷仍Admin＋顯式工程模式已驗。新權限測試先紅後綠；舊Vue fixture補明確canUseTesting能力，Chrome套用狀態文案同步。

正常VS/MSBuild含Vite及diff check通過，既有bundle大小提示保留；已確認原7173 PID8496路徑後停止並原bin重啟唯一7173 PID9228。login200、匿名rules／raw401、最新bundle一致、stderr空。啟動清除舊Raw記憶，持久化歷史保持；未呼叫真實LLM、未調整實際課內規則內容或代交／代審／commit／push。模型實際遵循及臨床品質仍由教授驗收。

## 2026-11-30 教師AI試用靠右試排（現行）

依使用者本輪指定，教師功能列「學生作答歷程」保留左側主入口，「教師AI試用」保留功能並靠同列最右側；只用既有flex及logical auto margin調整排列，窄螢幕沿原頁籤捲動。未移除教學試用或改權限／預設選取／鍵盤順序，後續排版仍可依教授／Paladin討論微調。

## 2026-11-30 彙整選版僅顯示作答（現行更正）

使用者澄清：彙整繳交選版區只要查看該版自己的作答。已移除選版區可展開的AI回饋入口，仍自動顯示所選不可變版本純文字；正式繳交快照／教師審閱原AI回饋及DB紀錄保留。彙整繳交頁籤加入既有Lucide Files圖示。此更正取代前段「選版回饋可展開」的現行效力，不改資料、API或Prompt。

## 2026-11-30 學生題目與彙整選版純文字（現行）

依本輪畫面指定，學生ABCD作答區上方顯示固定「問題一：請依照以下案例分析架構進行作答，並形成個案概念化」。只調整顯示，未捏造住院案例內容、不改AI system／模型設定。彙整繳交選版自動透過原/choices/{id}取不可變作答，直接安全純文字列於每階段下；保留換行、不渲染Markdown／HTML／徽章；AI回饋改可展開。切換或取消版本清除舊內容，保留選擇重返時重新載入，競態／身分／頁面生命週期原防護保持。

本輪只改兩個Vue元件及對應測試。新回歸先紅後綠，541全Vue、18Chrome合成師生桌面／手機整份流程及管理入口通過；Vite build成功（既有bundle大小提示）。不需Migration／後端重建／模型呼叫。7173既有程序沿新wwwroot靜態輸出，未commit/push。

## 2026-11-30 Paladin review 補強（現行）

已盤點main HEAD b61eb37及168筆原dirty項目，11/27成果在工作區，未重做045整份ABCD交件。補強學生主選擇／正式快照ABCD tabs、跨草稿及舊phase深連結；新增教學回饋／分類標註雙欄phase modal，沿原append-only規則版本；Raw／封包／詳細錯誤移管理後台AI工程測試，Admin＋實際本課teacher／TA，診斷需engineering=true。普通教師維持ABCD教學試用／選模，學生不顯額外系統階段核對；指引原先即預設收合。

046已套用7173對應DB，規則表teaching_guidance及nullable catalog_version；13張舊表資料指紋不變，舊規則空補充／NULL來源保留。四模型profile／CaseChatPrompts／分類目錄與撰寫指引6檔對本輪基準一致；重試沿原snapshot，教學更新不改舊catalog wire。沒有真實LLM呼叫／代交／代審／commit／push，保留前輪修改。

C#／PortalSmoke各0警告錯誤；454一般後端通過／112DB條件略過，另隔離schema101相關全過（不可相加總數）；非空045→046／rerun／指紋及schema清除通過。539Vue全過；20Chrome合成流程含桌面／手機、整份退回重交確認、舊版事件、師生導航、工程授權、雙欄modal與學生選擇。正常VS/MSBuild含Vite成功，既有bundle>500KB提示保留。交叉審查修catalog來源相容、舊phase目標卡切換；回歸已補。

啟動前實查7173無listener，現以原bin/Debug/net8.0隱藏啟動唯一7173 PID8496；login200、匿名rules/packages/raw401、stderr空。不把Friday舊PID當現況。原Chrome安全旗標必須保持。未驗實際模型遵循／臨床品質、教授視覺驗收；developer細權限、多case作業與未送草稿恢復待確認。交付及Demo見[本輪報告](../docs/paladin-review-2026-11-30.md)。

## 2026-11-27 ABCD 彙整繳交與整份審閱（現行）

依使用者更正會議要求，ABCD各自作答／AI分析保留，新增學生作答下「彙整繳交」選四階段版次，四個本人同課已完成且未刪除版本齊全才交。教師第一主頁整份名冊，一次儲存評語／確認完成／退回整份；退回後可改部分階段、重選四份建立下一整份版，其他快照不可變。教師AI試用、模型／Prompt與分類規則保持。舊phase繳交／審閱歷史唯讀保留，不虛構整份、不列新待辦，舊API寫入409。詳[整份交件規格與驗收](../docs/case-analysis-packages.md)。

045新增case_formal_packages／stages／reviews，交易／鎖／冪等、四階段完整與來源資格、版本接續、append-only審閱及刪除保護；已套用7173，原課程／修課／成績／聊天／舊正式作答／審閱指紋保持。首頁新活動／待辦以整份投影，舊活動精確URL保留。package深連結含student+package UUID，歷史唯讀／無效目標不fallback。ABCD未送文字只在同頁記憶體分階段保留，不是DB草稿保存；已分析版本仍持久化。

513全Vue、70隔離DB相關測試、非空044→045／rerun與schema清除、2Chrome1440淺／390深完整首次→退回→改B→重交→確認完成→舊版／四事件歷史通過；選版未齊禁止、預覽／手機寬度與合成截圖視檢。獨立審查發現選項未刷新與僅換package UUID不載入已修並有回歸。C#／Vite／正常VS建置與diff check通過，唯一7173 PID21416；Raw暫存清除，DB歷史不變，未代交／代審／呼叫真實模型／commit／push。既有bundle大小提示保持，不宣稱舊phase交件及舊預覽Chrome全套通過，前輪dirty work保留。

最終健康檢查：登入200、新packages及tasks匿名401、stderr空。

## 2026-11-27 取消教師學生視角（現行）

依使用者指示移除教師／TA學生視角入口與預覽切換，教師保留我的授課、學生作答歷程、教師AI試用。experience綁定及舊enable呼叫固定非預覽，清除preview-course暫存；/student/courses對教學帳號轉/courses，舊view=preview轉view=teaching並保留其餘參數與hash。CoursesView不再混入授課課程或建立預覽連結，學生真實修課保持。後端對已登入的舊X-Portal-View請求回403，課程／學期studentPortal查詢只列實際student資格；原practice歷史、下層隔離及canPractice/API欄位保留供相容與教師本人試用，不改資料。

494 Vue、29隔離DB課程／學期測試（含新teacher不混入studentPortal情境）、2Chrome師生導航／舊連結／偏好清除與手機寬度通過；沿專案Chrome安全旗標啟動。測試schema升級／重跑及清除完成。原VS含Vite、C#建置與diff check通過，既有bundle大小提示保持。唯一7173更新PID10664；Raw暫存清除、DB歷史不變，無新Migration／Prompt／真實資料變更，未commit/push。未宣稱全部舊版預覽E2E情境通過，這些描述舊規格；新情境驗教師不再進入預覽。保留先前所有未提交工作。

## 2026-11-26 Windows 帳號鎖定／Chrome 測試啟動防護（現行）

使用者回報工作期間 PIN／密碼均遭拒並顯示帳號鎖定。唯讀 Windows Security 確認當日四次 4740，均與不同 Chrome 程序的 4625／LogonType 2／SubStatus 0xc000006a 相鄰；本機政策為 10 分鐘內 5 次失敗、鎖定 10 分鐘。符合 [Chromium 541310282](https://issues.chromium.org/issues/541310282) 的全新 profile 啟動空密碼探測問題；不是設定永不鎖屏可解決。

使用者授權後，`ClientApp/playwright.config.js` 的 `use.launchOptions.args` 加入 `--disable-features=AutofillAiWalletPrivatePasses,AutofillAmbientAutofill`。後續本專案瀏覽器驗證須沿此設定；若另寫 `chromium.launch`，也須沿用這組參數。只涵蓋採用此設定的測試瀏覽器，不保證 Codex CUA／外部工具另開的 Chrome 會繼承。不得為此移除 Windows PIN／密碼或停用鎖定政策。

本機 Chrome 157.0.8103.79 以修改後設定逐次啟動三個隔離瀏覽器，確認實際 command line 含兩旗標及合成頁點擊正常；每次查 Security 均無新增 4625／4740，BadPasswordAttempts 維持 0、帳號未鎖定。只驗測試啟動／互動與系統事件，未宣稱完整產品回歸。產品／DB／模型／7173服務與 Windows 安全設定不變；無需更新產品規格，未 commit/push，保留既有未提交變更。

## 2026-11-26 UI 用語正規化（現行）

依使用者授權完成臺灣大專院校用語調整，標準見[用語規範](../docs/terminology.md)，完整異動／驗證見[本次交付](../docs/terminology-2026-11-26.md)。正式提交→正式繳交、accepted 顯示已確認完成、學員依情境改學生／課程成員、owner 顯示課程負責人、分類標籤／分類說明、課程考試／檔案作業、公布成績、AI 回饋範本／操作紀錄；移除畫面／瀏覽器 S／T／A 設計編號，保留內部欄位。師生、歷史、Dashboard中英資源與後端明確錯誤同步，不改狀態、角色／路由／SQL／Models／Migration／Prompt；FormativePrompt只改例外訊息。確認完成不代表評分合格或自動公布成績。

494 Vue、434一般後端（99 DB opt-in初輪略過）、隔離schema96相關測試（含部分一般測試，不與434相加）、22 Chrome及登入／管理／教師桌面手機檢查通過；非空升級／rerun與schema清除完成。46前端AST與19C#差異保護檢查通過。VS實際MSBuild含Vite通過，既有bundle>500KB提示保留；CLI曾遇鎖DLL與npm查找問題，不改建置設定。唯一7173 PID33480，登入200、未知API繁中404／匿名tasks401、stderr空；最新靜態檔依wwwroot/portal/index.html，不假設歷史hash。重啟已清Raw暫存，DB紀錄不變，未操作真實作答／評語／模型，未commit/push，原dirty work保留。

## 2026-11-26 教師頁籤改稱作答歷程／AI試用

依使用者先後指示，教師主頁籤名稱改為「學生作答歷程」／「教師AI試用」，取代「學生參與狀況」／「教師 AI 驗證」。只調顯示名稱及既有測試預期，原預設／切換／角色／Dashboard／API保持。4聚焦Vue、2Chrome桌面／手機、Vite與diff check通過；7173頁200，static index-_H6TW1vt.js／index-CbUnf7sR.css。不重啟、不清Raw，無Migration／Prompt／資料修改，未commit/push；README及規格／權限／交付命名註記同步，歷史決策保留。

## 2026-11-26 個案分析正式交件整合首頁（現行）

首頁近期活動加入本人／授權課程正式首次繳交、重交、接受與退回，保留學生／課程／A–D／正式版／時間及審閱者／原因。原待辦區加個案分析：學生只最新returned、教師／grading TA只最新submitted；讀取與comment不完成審閱。完成待辦不刪歷史；全部活動modal5筆分頁可查過往學期。沿041／044持久資料投影，legacy returned欄位無event才補讀一次，不增表或假事件。

新增case-dashboard activities/tasks API，混合原portal-feed；服務端依有效actor／course role／grading／preview／學期篩選。歷史允許有權限已啟用active／archived，待辦active；學生只本人。歷史deep link固定student/stage/formal UUID、舊版唯讀，錯誤目標不fallback最新；退回修正先驗最新returned才帶原文到composer，無自動AI／提交。pagehide清資料、pageshow／focus重查，遲到回應隔離，沿API no-store。新內容提供zh-TW/en集中資源與首頁語言切換，不宣稱全站翻譯。

詳[功能／API／驗收](../docs/case-analysis-dashboard.md)。63隔離後端、221Vue、24Chrome、非空036→044／rerun及schema清除、獨立審查與桌面／深手機／英文視檢、原VS含Vite／diff check通過。無新Migration、Prompt／模型／真實作答異動，未commit/push，原dirty work保留。

唯一7173已同bin重啟PID32284，首頁200、新activities/tasks與portal-feed匿名401，stderr空；static index-CJbWqB2D.js／index-lFyK43RS.css。已告知Raw暫存重啟清除，DB歷史保留。未開其他埠，未跑無關全站全套測試，既有chunk>500KB提示保持。

## 2026-11-26 教師第二主頁籤改名

依使用者要求，第二個主頁籤「AI 教學練習」改為「教師 AI 驗證」，只調顯示名稱與既有Vue／Chrome標籤預期。4聚焦Vue、2Chrome桌面／手機、Vite及diff check通過；7173頁200，static index-CjfP78Mb.js／index-B03llycs.css。不重啟／不清Raw，無API／Migration／Prompt／權限變更，未commit/push；規格／權限與交付命名註記同步，舊決策保留。

## 2026-11-26 教師主頁籤預設學生參與（現行）

使用者要求教師先看學生參與，第二個tab才由教師自己作答AI，移除右上學生按鈕。CaseAnalysisChat改教師／TA兩主頁籤「學生參與狀況」「AI教學練習」，有review權時初始化第一頁，查records及原正式交件名冊；不建立本人Raw或讀本人stage。第二頁chooseMode至本人階段write，原作答／回饋／AI對話測試保留為子導覽。本人模型名／練習提示／分類維護不在review頁。點目前主tab不重設內容；未送／Raw離開確認與取消保留保持。

學生／教師學生POV仍原導覽，無審閱權TA第一頁停用，grading與statistics仍獨立。4新增Vue情境（含2TA授權），最終191相關Vue通過；99Chrome情境分批通過（完整首輪96通過、3舊入口假設失敗，修正測試後4聚焦重跑全通過），原學生／老師預覽、分頁、模型、診斷、正式交件及分類回歸保持。新主流程與目前tab重點先紅後綠；獨立審查無待修項，1440淺／390深視檢完成。無後端／DB／Migration／Prompt／模型變更，未操作真實資料。

Vite建置／diff check通過，既有chunk>500KB提示保持；唯一7173沿PID25140提供static index-BiNfBVts.js／index-BnDqsKAt.css，指定課程頁200／匿名API401。不重啟／不清Raw；無需重跑後端測試或資料升級，未commit/push，先前未提交變更保留。規格／權限／交付／歷程同步。

## 2026-11-26 個案分析交件全班名冊（現行）

使用者希望教師像看作業一樣清楚誰交／誰未交。原正式提交API新增students：grading授權teacher／TA取得本課active學生全名冊（含零AI／零提交），及有同課正式版本的歷史學員；學生回傳空名冊，不依賴statistics權限。CaseFormalRoster嵌入原正式批閱：左側姓名／學號、A–D最新狀態、目前階段全班／已交／未交／已退回計數、搜尋與篩選，已交前／未交後；歷史另列且不計現班。右側只看選定學員／階段，未交明示空狀態，原評語／接受／退回／版本比較保留；選人同步草稿查閱，重點同人不清評語。手機上下／名冊內捲動。

2Vue先紅後綠、56隔離DB、187相關Vue、17Chrome＋最終27Vue／2Chrome通過；含TA grading獨立statistics、學生／跨課隔離、零使用未交、退選歷史／指紋及原正式版本流程。非空036→044／rerun相容與schema清除完成，獨立審查無待修項，1440淺／390深視檢通過。無新Migration、Prompt／模型／成績／真實交件修改。

原VS含Vite建置與diff check通過（既有chunk>500KB提示保持）；唯一7173同bin重啟PID25140，指定課程頁200／匿名API401，static index-BKhJHOK8.js／index-Bw5irYKB.css。Raw暫存清除、DB歷史保留，未commit/push，前輪變更保留；規格／權限／交付／歷程同步。

## 2026-11-26 正式版本評語與接受（現行）

依使用者補充，教師評語不再只用於退回。最新正式版本提供儲存評語（1–2000字、狀態不變）、接受此版本（評語可空白）、退回修改（原因必填）；接受後可再退回，學生需退回才重交。已退回最新版本可補評語但不可直接再接受。沿同課teacher／grading TA、學生本人讀權、預覽唯讀與封存寫入限制，不代學生編作答或影響成績簿。

Migration044已套用：status加入accepted，新增不可覆寫／刪除的case_formal_review_events；舊快照與退回理由保留、不回填虛構事件。accept/comments使用UUID冪等，既有return API相容；UI師生均可看教師評語與處理紀錄。55隔離DB、185Vue、15Chrome（師生1440淺／390深、既有提交／預覽／刪除保護）、非空036→044升級／rerun／指紋、VS含Vite及diff check通過；獨立審查無待修項，兩張評語UI截圖已視檢。隔離schema已清除，未操作真實學生評語／接受／退回，未呼叫模型。

唯一7173同bin重啟PID33836，courses200／匿名API401，static index-7dDVQWSc.js／index-DbojxaY2.css；Raw暫存清除、DB歷史保留。無Prompt／模型變更；既有Vite>500KB提示保持，未commit/push。規格／權限／本次交付與歷程同步，保留所有先前未提交變更。

## 2026-11-26 教師可讀本課學生全部AI草稿／學生直接選版交件（現行）

使用者明確授權教師直接查本課全部AI草稿，取代11/19私人草稿對教師一律403。ReviewHistory驗實際teacher、同課學生或歷史non-practice紀錄，五筆分頁與回傳前再授權；其他課／學生／TA及教師本人practice／Raw不因本次開放。介面「學生作答與提交」分正式提交／學生AI草稿，依學員與A–D唯讀查看、手動續載及已刪除篩選，不代學生修改。新CaseStudentDraftHistory隔離身分／學員／階段及BFCache，忽略晚回應。

學生回饋區明示所選#N，可直接「正式提交給老師」；作業關聯收進本課選填details。不同未送草稿改為警告＋確認而非阻擋交選定的已分析快照，未送內容不混入、不清除；原完成／非刪除／冪等／已交需退回與同課作業後端條件保持。實際唯讀查核為已有分析尚未正式提交、作業清單確為同課混合評量，未代交／修改／輸出真實答案。

53隔離後端、183相關Vue、22Chrome＋最終2交接／4生命週期Vue、非空036→043升級／rerun／指紋及schema清除、VS含Vite及diff check通過；合成桌面／手機截圖已視檢。唯一7173同bin重啟PID5344，static index-CrqzMu2J.js／index-D7hibM0Z.css；Raw暫存清除、DB歷史保留。無Migration／模型／Prompt修改，未commit/push，舊未提交變更保留。詳[本次交付](../docs/case-analysis-2026-11-26-review-and-submission.md)，規格／權限／舊報告最新註記及歷程同步。

## 2026-11-25 已刪除用語與入口下移（現行）

依使用者要求，個案分析介面「垃圾桶」改稱「已刪除」；刪除動作／確認、X tooltip／aria、空狀態及後端錯誤同步改用刪除／已刪除。入口與還原保留說明移至左側「比較作答版本」正下方，明確block排列。僅文案與排列，trash/restore API／DB欄位／軟刪與正式來源保護保持，無Migration。

既有2角色流程先驗新名稱／位置失敗，修正後117Vue、15聚焦後端與6Chrome師生1440淺／390深（確認取消／刪除／reload／還原／正式來源保護與上下bounds）、正常VS含Vite／diff check通過，兩張sidebar截圖已視檢。7173同bin重啟PID39812，courses200／匿名API401，static index-CiDYZ44v.js／index-DTSo1O4P.css；Raw暫存清除、DB歷史保留，未commit/push。規格／輪次文件及歷程同步，保留前一輪稽核及其他未提交變更。

## 2026-11-25 11/19會議32項完成度稽核（現行）

已核對使用者32項、原11/19開發任務、現行程式／DB結構及後續核定調整，報告見[32項UAT對照](../docs/uat-2026-11-25-case-analysis.md)。保守計31完成、1部分：已送AI的作答可持久化，但尚未送出文字無獨立草稿儲存／重整恢復，是否增補仍待確認；不擅自開發。教授正式UAT／教材與臨床品質未簽認，不能把31/32視為臨床驗收比例。規則儲存後本人練習可試跑，未存預覽／正式快照接原成績簿仍非現行能力。

本次產品程式不變，僅修正2個過時測試檔：Chrome分類按鈕dash標籤預期（前輪文字清單修改誤及舊回饋按鈕斷言）、Raw封包應含11/24語言system＋user。最終101後端契約＋50隔離DB組、198Vue、20Chrome及C#／Vite、diff check通過；036→043非空升級／rerun／指紋保持、schema清除，正式DB只讀metadata確認040–043／正式與規則表／3快照欄位存在。7173 courses200／匿名API401，無重啟／清Raw／真實模型或答案讀寫，未commit/push。報告、規格稽核備註與歷程同步。

## 2026-11-24 AI助教提升為課程首要導覽（現行）

依使用者要求，courseSections將已啟用的個案分析AI助教移至第一個課程功能，沿原course範圍與啟用條件。重用Lucide BrainCircuit圖示、primary metadata；App於課程標頭下突出該入口（加粗／背景／側邊色條），保留課程退出、課程內容／考試／其他功能及選取aria。未啟用仍home第一，不新增全域跨課存取或改預設落點。既有導航測試先紅後綠，3相關Vue、4Chrome師生1440淺／390深、Vite／diff check通過，兩張sidebar截圖已視檢。static index-AO2vXhI5.js／index-CXxD3b3e.css供唯一7173，不重啟／清Raw；無後端／DB／Prompt更動、未commit/push。規格與歷程同步。

## 2026-11-24 縮小階段問題下方留白（現行）

依截圖縮小教師展開summary底部及指引頂部間距，階段描述移入條列所在左欄，右欄分類定義上移至描述首行對齊；手機仍堆疊。106相關Vue、8Chrome師生／預覽1440淺／390深、Vite／diff check通過，淺桌面與深手機截圖已視檢。static index-Bzy3R7C5.js／index-Cdi19Rq5.css供唯一7173，不重啟／清Raw。無後端／資料／Prompt／模型變更，未commit/push；規格與歷程同步。

## 2026-11-24 指引分類改頓號文字清單（現行）

依使用者提供未提及列表作為視覺參考，指引旁分類定義改粗體階段名稱＋頓號分隔的「代碼 名稱」，移除按鈕框／底／padding與側邊分隔線，保留原生可聚焦button的hover／click／Esc定義。定義是撰寫參考，不套用未提及判定；原回饋本階段／其他階段未提及功能不改。2角色字串測試先紅後綠，106 Vue、8 Chrome、Vite／diff check通過，淺桌面／深手機截圖已視檢。static index-pK3lYULm.js／index-J8q91uzz.css供唯一7173，不重啟／清Raw，無後端／DB／Prompt變更、未commit/push。

## 2026-11-24 分類定義併入階段撰寫指引（現行）

依使用者要求，移除composer下方獨立分類定義參考卡，CaseStageGuidance每階段的條列重點旁直接嵌入同階段CaseCategoryReference；桌面並排、1000px以下上下排列，教師階段欄縮為24%以保留內容空間。教師仍可展開四階段，學生／教師學生預覽僅本階段；教師指引限作答工作區，回饋不重複顯示。分類標題沿課內啟用定義，保留hover／focus／click／Escape及安全文字輸出；收合指引／階段或離開作答關閉tooltip。無新API／Prompt／資料改動。

既有2角色參考測試先驗新位置缺失而失敗；修復後106 Vue、8 Chrome師生／預覽1440淺與390深、Vite及diff check通過，桌面／手機截圖已視檢。Chrome首次發現既有ul margin覆寫造成10px頂端落差，修正CSS specificity後通過。唯一7173沿原PID14664提供static index-Dci5lOes.js／index-CVFXvDAh.css，不重啟／清Raw，未commit/push。規格／個案流程／歷程同步。

## 2026-11-24 撰寫狀態紅框統一置於輸入框下方（現行）

使用者補充「模型暫時無法回應」紅框位置。除既有推論失敗教授卡外，共用error-box在可見composer時亦移到textarea／字數下方；涵蓋Raw建立失敗及模型失敗後歷程刷新失敗。回饋／唯讀／尚未取得設定時保留頁首fallback，避免錯誤消失；教師診斷權限保持。新增2Vue回歸先紅後綠，111相關Vue、6Chrome（1440淺／390深位置與原師生診斷重試）、Vite及diff check通過，手機深色截圖已視檢。static index-C_3y-H-w.js／index-D-YehcAR.css已供唯一7173，原PID14664不重啟、不清Raw。無後端／DB／Prompt／模型變更、未commit/push；規格與歷程同步。

## 2026-11-24 Omni輸出上限與作答下方失敗卡（現行）

使用者確認output_limit模型為Taipei Qwen2.5 Omni 7B。僅qwen25-omni正式CaseFeedbackMaxTokens由5120升8192，Raw512／32K context／48KB及其他profile相容設定保持；不改Prompt／歷史組裝，不將半份正式JSON當成功。教師output_limit診斷新增當次輸出額度及provider實際生成量，未提供則明說未知，不記為零。

送出／重試失敗改留在composer下方教授輪播卡，停止動畫，顯示原作答保留、原因與就地重試；教師依原權限看診斷／當次失敗封包，學生不取得診斷。一般載入／設定錯誤仍在頁首。重試沿同一失敗作答，不新增成功回饋或假輪次；卡片只暫存頁面，切模式／模型／清除後重設。

105聚焦後端＋3隔離DB、109Vue、8Chrome、VS含Vite及diff check通過，1440淺／390深失敗卡截圖已視檢。合成66片段案例在舊5120與新8192均stop完成，未重現原個案截斷，未重送使用者原文；提高額度提供餘裕，不保證所有長文完成或臨床正確。非空036→043升級／rerun與schema清除完成，無新Migration。唯一7173同bin重啟PID14664，courses200／匿名API401，bin確認8192／512／32768；static index-B7EwF-Ce.js／index-B6oflx8_.css。Raw暫存已清、DB歷史保留，未commit/push。

## 2026-11-24 分類頁籤全部採字母徽章（現行）

依使用者補充，作答分類標註下方所有可見A／B／C／D頁籤的字母均用對應分類色底白字徽章，中文仍不填色；移除原藍點及相關文案，目前作答階段徽章加細外圈／title，與目前瀏覽tab底線區分。保留aria目前階段標示及跨頁籤選取，無提及的階段仍不新增。49Vue、6Chrome淺深／1440／390及Vite、diff check通過，截圖已視檢。7173 static index-C_nglg3B.js／index-Cd4Y5nbL.css，不重啟／清Raw，無後端／DB／Prompt變更，未commit/push。

## 2026-11-24 徽章範例僅顯示階段字母（現行）

依使用者更正，編碼徽章tab範例移除數字1，僅A／B／C／D、保持目前階段色及無stage回退A；文章實際代碼不改。49Vue、2Chrome淺深及Vite／diff check通過。7173 static index-CG0cDsgW.js／index-Cgusnev-.css，不重啟／清Raw，未commit/push；無後端／DB／Prompt更動。

## 2026-11-24 徽章範例跟隨目前階段（現行）

編碼徽章tab的裝飾範例依props.stage顯示A1／B1／C1／D1及同階段分類色，無有效stage保持A1 fallback；不依下方分類瀏覽／選取而變動，aria-hidden保持。既有測試加四phase動態切換先紅後綠，49Vue／2Chrome桌面淺與手機深／Vite／diff check通過，範例截圖已視檢。7173 static index-CjyZ3Y0L.js／index-Dn85U33t.css，不重啟／清Raw、無後端／DB／Prompt更動，未commit/push。

## 2026-11-24 指引對齊核心問題（現行）

教師CaseStageGuidance的展開描述／條列／撰寫重點移到核心問題正下方，桌面左欄留階段、右欄問題與指引；手機與問題文字同縮排。欄名同步「階段／核心問題與撰寫指引」，學生內容及native details保持。原2Chrome對齊斷言先失敗，修復後4Chrome師生1440／390、103Vue、Vite／diff check通過，淺深截圖已視檢。7173 static index-D2vJDsVH.js／index-B1O_tgjl.css，不重啟／清Raw、無後端／DB／Prompt變更，未commit/push。

## 2026-11-24 作答分類標註與緊湊按鈕（現行）

PhaseAnnotatedAnswer將ABCD分類標題／region改「作答分類標註」，縮短目前階段與操作說明但保留臨床正確性／未標註非錯誤提醒。分類選取按鈕由固定1／2／3欄改content-width flex wrap，保留44px點擊高度、✓預留與長標籤自動換行；只移除主分類區grid，說明dialog多欄保持。174相關Vue、8Chrome（1440／1024／390、淺深、寬度／44px／無溢位、選取／hover／dialog欄數）與Vite、diff check通過，桌面／手機截圖已視檢。7173只更新static index-CEIYq4HM.js／index-QbdXrYNr.css，不重啟／清Raw，無後端／DB／分類／Prompt變更，未commit/push；規格／標註UI／歷程同步。

## 2026-11-24 教師本人練習不顯示正式提交提示（現行）

CaseFormalSubmissions在非review且courseRole教師／TA或isPractice時不渲染整個正式提交區，移除本人AI測試的「此階段尚無正式提交」誤導；CaseAnalysisChat作答中的正式提交引導也只給實際非practice學生。教師review仍顯示學生正式狀態／版本／退回；學生原送交不改。2教師／TA單元檢查先紅後綠，相關125Vue、6Chrome師生1440／390及提交→教師退回、Vite／diff check通過。7173只更新static index-ClxCPL1-.js／index-ncOD_3sK.css，不重啟／清Raw，無API／DB／授權／Prompt更動、未commit/push。

## 2026-11-24 Raw回覆語言指示（現行）

使用者明確要求Raw依本次提問語言回覆，中文採臺灣繁體。RawChatSessions每次組請求先加一則language-only system（含明確要求另一回覆語言時優先依其要求），再接LangChain完整user／assistant與當次user；先納入原預檢，禁止截歷史。此節取代Raw完全無應用system的舊規則，仍不帶階段／教學／角色／評分提示。指示不放LangChain buffer、不回傳成歷程、不寫DB／log，四profile transport／採樣／timeout保持；A–D提示不變。

新四profile wire及預檢測試5項先紅後綠；84聚焦後端＋4隔離DB（無Raw持久化／統計、跨模記憶／授權）與24效能dialog Vue通過，非空036→043升級／rerun／清schema及正常VS含Vite、diff check通過。未呼叫真實模型驗語言遵循、不宣稱模型必定遵守。更新Omni請求dialog文案及transport註解，其他功能保持。

唯一7173已同bin重啟PID36420，courses200／API401，新static index-DEoMdYjt.js／index-DL59iGy8.css；Raw暫存清空、DB歷史保留。無新Migration／profile變更、未commit/push，規格／Ollama／個案流程與歷程同步。

## 2026-11-24 合併教師階段概覽與核心問題（現行）

CaseStageGuidance教師／TA四階段summary同列顯示階段中英名稱及核心問題，點選展開原描述／面向／撰寫重點；移除教師重複比較表。桌面雙欄、手機階段與問題上下排列，目前階段預展與native details鍵盤保留。學生仍單階段指引及四階段對照，原資料來源與AI提示不動。既有角色測試先紅後綠，103 Vue／4Chrome師生1440／390／Vite／diff check通過，淺色桌面及深色手機視檢。static index-CDFFRM79.js／index-ZkweeFXR.css供7173，不重啟／清Raw，無DB／後端／Prompt變更、未commit/push。

## 2026-11-24 功能頁籤圖示（現行）

作答／回饋／AI對話測試分別新增既有Lucide PencilLine／ClipboardCheck／MessagesSquare，17px隨文字色且不壓縮，SVG aria-hidden，保留文字名稱／鍵盤／角色限制。103 Vue、4Chrome師生1440／390、Vite與diff check通過，桌面已視檢。7173 static index-BPZ_ANmJ.js／index-OjgOwlXe.css；不重啟／清Raw，無後端／DB／Prompt變更、無新套件、未commit/push。

## 2026-11-24 Raw Enter傳送開關（現行）

只有Raw composer提供「Enter 傳送」switch，預設off、僅目前元件記憶體，重整重新off；開啟時未修飾Enter走原send，Shift／Ctrl／Meta／Alt+Enter保留原輸入。防IME composition／isComposing／229、長按repeat及busy重複，沿既有readonly／loading／expired／長度／空白保護；A–D不提供開關且Enter不傳送。開啟顯示Shift+Enter換行。

新增2聚焦Vue情境先紅後綠，相關103/103、Chrome1440淺／390深2/2（真換行／IME／送一次／正式隔離／reload off）、Vite與diff check通過，手機開關截圖已視檢；首輪Chrome未接受原離開Raw確認故留原頁，測試明確accept後通過，不改產品guard。7173只更新static index-DIrj1uEv.js／index-IGV6GYEa.css，不重啟／清Raw，無後端／DB／Prompt變更、未commit/push。規格與歷程同步。

## 2026-11-24 階段頁籤字母徽章（現行）

CaseAnalysisChat分析階段tab僅A／B／C／D各自包為藍／琥珀／紫／玫紅白字徽章，中文標籤保持透明背景與原選取樣式。沿theme code tokens，原完整aria-label、字母與中文間空白、鍵盤導航及頁籤行為保留。101相關Vue、2Chrome桌面淺／手機深、Vite與diff check通過；桌面預覽已視檢。7173只更新static index-B5AaW4p6.js／index-Dewg2_Hr.css，不重啟、不清Raw，無後端／DB／Prompt改動，未commit/push。

## 2026-11-24 功能對比主題（現行）

依使用者要求捨棄Teams紫色，並明確允許重配ABCD色。新增ClientApp/src/theme.css統一語意tokens，main於原style.css後載入；原根palette移除、既有排版／技術架構保留。深海軍藍導覽、白／深藍內容卡、分離panel標頭、藍灰作答框、暖中性色學生原文、綠色AI回饋；實心青綠代表操作，替代操作維持有對比外框。移除等待完成連結／分類維護／分類操作中的硬碼紫色，刪除操作有獨立深紅底，避免深色錯誤文字色套白字按鈕。

ABCD改藍#1d4ed8／琥珀#9a5b05／紫#7c3aed／玫紅#be185d，徽章及已選保持白字；深色底線／外框用亮版、選中✓及實心保持。分類定義參考的標題／hover沿相同色，沒有更改代碼／模型分類／prompt／DB或歷史內容。theme tokens替代各元件舊色，本次只改呈現。

Vite、154相關Vue、最終23Chrome（師生Portal／成績、預覽四階段、ABCD徽章／選碼／tooltip／複製、1440／1024／390與淺深、4項實際text>=4.5及input border>=3檢查）、diff check通過，桌面首頁／作答及手機深色表單／回饋截圖已視檢。未重跑無關後端／完整Vue／完整Chrome，不宣稱全站WCAG稽核。初次腳本工作目錄錯誤及新測試參數語法均已更正後實跑，沒有把失敗當成功。

唯一7173原PID31388未重啟、不清Raw，courses200／新CSS200／匿名API401，static index-Bopz87Kt.js／index-BQzxVR6L.css。無Migration／API／授權／模型更動，未commit/push；既有未提交變更保留。規格、標註UI與歷程同步。

## 2026-11-23 Qwen3 慢回覆與逾時（現行）

使用者提醒早上擴大token容量並提供逾時封包。確認僅system＋本輪user、32K context／4096輸出，非送入歷史；745字仍有66個固定分類欄。IAN02 Qwen3預設會thinking，合成短答及結構probe可只產生thinking而無content。僅qwen profile新增Think=false、CompactCaseFeedback=true及TimeoutSeconds=600；32K／48KB／輸出4096、教學system與其他三profile相容設定保持。Raw亦沿該模型think參數但仍無應用system及DB歷程。

OllamaClient可選think（null不送），教師provider_timeout顯示實際HttpClient等候秒數，不洩漏transport內容。正式pending lease覆蓋分類及一次分類重試（2 calls），B長文另預留評語修復（3 calls），每次timeout乘次數加30秒；不增加實際retry。73聚焦後端及1隔離DB lease測試先紅後綠通過，非空036→043升級／rerun與schema清除通過，VS含Vite及diff check通過；未重跑無關全套。

真實Qwen3合成66欄、think=false／compact：340.68秒、input4067／output2793／stop、66欄全回、thinking0，非臨床品質驗證；32K載入footprint約9.62GiB、VRAM約4.01GiB，不能以此斷言確切硬體或原逾時唯一原因。未重送真實作答、未保存模型內容。唯一7173重啟PID31388，courses200／API401，static仍index-DSVpev3x.js／index-eR4FEaQw.css；Raw暫存清空、DB歷史保留。無Migration、未commit/push。新參數降低無效生成並容許較慢完成，不保證所有長文在600秒內完成。

## 2026-11-23 教師學生作答預覽與聚焦測試（現行）

教師／TA學生POV（experience.student且course.canPractice，或原教學role）預設開「作答」，可切A–D／回饋並讀學生本階段指引、核心問題及分類定義。canViewWriting與readonly分離；預覽textarea／送出disabled，send/retry仍readonly guard且後端原Preview授權不改，無模型選單／Raw／分類維護／正式提交入口。明確「返回教學模式做模型測試」同課AI section之view=teaching原生連結，經既有router guard清預覽，重新取得教學權限；一般學生／非preview停用課程不擴權。

本次先紅後綠單一Vue工作流程覆蓋四階段，相關101/101、Chrome1440淺色／390深色2/2及Vite、diff check通過；腳本test:case-chat約4.5秒、test:e2e:case-preview約2.5秒已驗。只跑影響範圍，未重跑無關515後端／全Vue／全Chrome，亦未為降數刪測試。新增docs/testing.md與README說明日常聚焦、合併前完整回歸，沒有500–600項目標。

7173仍PID35924、不重啟／清Raw，courses200，新static index-DSVpev3x.js／index-eR4FEaQw.css；手機預覽截圖已視檢。無後端／DB／Migration／Prompt／模型變更，未commit/push。規格／權限及歷程同步。

## 2026-11-23 重新啟動7173（當時執行狀態）

使用者要求啟動；先確認7173無listener，再以既有bin/Debug/net8.0/AiTeachingAssistant.exe、Development、--urls https://localhost:7173隱藏啟動。現PID35924、/courses HTTP200；無重新建置、程式或資料異動，沒有另開埠。下次仍須重查執行狀態。

## 2026-11-23 回饋歷程按鈕分頁（現行）

正式A–D本人回饋歷程改用api(fetch)初次5份作答／配對回饋；僅「載入更多（5筆）」續抓append，無scroll/IntersectionObserver。模型及垃圾桶採後端篩選，全部模型／未記錄與退役標籤metadata仍完整；清單顯示已載入／總筆數，下一頁失敗保留原內容及游標並可重試，重複點擊鎖住、模式／身分／篩選切換abort且拒收晚到結果。全域#N由server先排名後篩選，新增頁保留選取與草稿，修改來源另保存當時#N。

既有stage GET／Send／Retry／trash/restore可選paged=true，固定5pairs＋metadata，未指定仍舊full API。新HistoryPage partial只讀5份body與配對reply，游標是全域ordinal；metadata與頁面同repeatable-read，query均owner/course/stage/practice。Target直接定位本人舊完成／失敗／還原項，一樣最多5pairs，不自動掃頁；有新資料造成prefix不相交則有界重設，避免跳過缺口。比較僅列已載入且未trash作答，可手動載入更早版本；Raw仍暫存多輪，不新增DB歷史。

完整隔離DB515/515、非空036→043升級／rerun／指紋及清schema、Vue460/460、Chrome全81/81＋最後分頁2/2、VS含Vite及diff check通過。獨立review六項跨分頁問題與晚回應guard已補；含篩選失敗回復、跨模型失敗走retry、不漏併發新列、舊回覆target、#N不漂移。1440淺色／390深色清單截圖已視檢。唯一7173已同bin重啟PID28444，courses200／paged API匿名401，index-zB-ie8v_.js／index-C6LzIue2.css；Raw暫存清除、DB歷史保持。無新Migration／模型／Prompt改動，未commit/push；規格／權限／輪次與plan同步。

## 2026-11-23 四模型容量修正（現行）

使用者回報預檢UTF8 14056/48000、估token14056/12288；原三profile以CJK3及16K context造成應用端拒絕，Omni亦16K。唯讀show確認原生context：Llama131072、Qwen3 40960、Breeze／Omni32768。四profile統一num_ctx32768／CaseChat.MaxContextBytes48000／template overhead512，仍預留實際輸出；三model正式／Raw4096、Omni正式5120／Raw512不改，CJK估算、transport／採樣／prompt／歷史策略不改。不關預檢或裁切，超新預算仍拒收，8000字元上限不保證所有wrapper均可容納。

新增四profile容量與16種phase/full prompt長文wire驗證，含2125字85slots、完整原文、不含舊稿、Raw3則無system與輸出額度；47相關通過，最終可執行後端426通過／85DB條件略過（本次無DB變更），VS含Vite建置與diff check通過。真實兩主機四模型各一筆合成bounded1-token探測皆接受32K（length是刻意一token輸出上限，非輸入截斷）；不作分類品質結論。唯一7173已重啟PID11408，courses200／API401，四份bin設定正確，bundle仍index-Pfpdydt9.js／index-DV5yUXLi.css；Raw暫存已清，DB歷史保留。無Migration／額外環境，未commit/push；Ollama與規格同步。

## 2026-11-23 教師分類逐項編輯（現行）

使用者澄清不希望在modal一次編輯A1–D末項。CaseClassificationRules預設僅ABCD分區精簡清單，每列代碼／名稱／停用狀態與編輯；點一列才顯該分類唯一表單，其他欄位不在DOM。儲存此分類沿原expectedVersion完整版本API，只有本次編輯變更；成功回清單並聚焦原列。取消返回清單／Esc／關閉還原最後接受資料，不能夾帶上一項未儲存修改。新增亦逐項：新增基本資料→單項設定→儲存，未存可移除；已存分類仍只可停用，409保持目前表單。

Vue449/449、Vite、Chrome1440／390深色2/2及diff check通過；桌面清單／手機單項截圖已視檢。7173 static index-Pfpdydt9.js／index-DV5yUXLi.css；不重啟、不清Raw、無後端／DB／Migration／API／Prompt變更，未commit/push。下方同日完整清單modal為先前呈現，由本節取代。

## 2026-11-23 教師分類說明改用彈窗（當時設計）

CaseClassificationRules頁面僅留紫色「編輯分類說明」入口，原ABCD階段／增減／名稱／說明／關鍵詞／啟用與版本歸入native dialog。首次開啟才GET，header及footer固定、內容獨立捲動；Tab／Shift+Tab在可見可用控制間循環，Esc／X／關閉捨棄未儲存修改並還原最近成功載入／儲存版本、焦點回入口。取消載入會abort且忽略遲到結果，重開使用新signal；PUT期間暫禁關閉，409保留本地修改及重新載入入口。teacher＋flag＋非學生POV限制沿用，儲存仍發新版本、舊AI與正式快照不重寫。

Vue448/448、Vite、Chrome桌面1440／手機390深色2/2與diff check通過，兩尺寸彈窗截圖已視檢。只更新7173 static index-CPiil10V.js／index-CIkHRmNG.css，原PID26768未重啟、不清Raw，無DB／Migration／後端／API／Prompt改動。未commit/push；規格與UI文件同步。

## 2026-11-23 ABCD工具收進徽章頁籤（現行）

ABCD分類區（分類提示、全選／隱藏、階段頁籤、代碼及未提及）只在有有效標註且選「編碼徽章」時顯示，位於同一annotation tabpanel的原文下方；原文頁籤只保留文章與複製操作，無標註不顯空ABCD區。以v-show保持分類區DOM／頁籤狀態，兼容舊legendTarget的外部host亦按badgeMode隱藏；切原文沿既有watch清選取／hover／dialog，hide-all回原文並移焦該tab，避免焦點留隱藏區。

新元件可見性／tooltip清理／焦點紅綠測試與兩尺寸Chrome驗收，既有互動測試改先開徽章再操作，不改分類證據或選取邏輯。Vue444/444、Vite、Chrome相關14/14與完整78/78、diff check通過；1440淺色原文／徽章及390深色徽章截圖已視檢。僅static更新7173 index-BIQdpuRV.js／index-BEP4FGGE.css，不重啟／清Raw、無後端／DB／API／Prompt／模型改動，未commit/push；規格、輪次與標註UI文件同步。

## 2026-11-23 單層作答回饋歷程與模型篩選（現行）

依使用者要求移除正式階段的「對話內多份版本」導覽：全部已授權stage歷史的每份user與同session配對reply合成單一項目，依記錄日期由新至舊顯示，全域#N在模型篩選／垃圾桶間不重編。新caseFeedbackHistory純投影保留原message/session ID、內容／revision ancestry、正式快照；不重寫DB或新建平行儲存。舊缺日期沿既有session順序與訊息順序穩定退回。

舊對話select改「模型篩選／全部模型」，取歷史reply.modelName優先、request fallback，缺值標未記錄模型；退役模型也可查，與composer下一次送出模型分離。篩選不發請求、不清草稿／revision parent、不授予學生指定模型權限；只含trash的模型正常清空詳情，不回落至其他模型。完成新回覆若被篩選隱藏，會揭露新結果；完成連結可清篩選、選原全域#N、沿原捲動／focus。

移除重新開始階段與返回目前對話UI，Raw仍原多輪。看closed本人舊作答不再鎖住當前composer；completed可copy並沿既有後端跨session ancestry提交。closed或非active尾筆失敗不能retry，唯讀／學生POV／正式提交保護不改。效能／請求snapshot及trash清除以實際owner session取鍵，避免跨舊房間混用。

新增紅綠Vue回歸及純工具測試、調整7項舊房間導覽假設而保留資料／草稿／權限測試，Vue全443/443、Vite、Chrome完整76/76及diff check通過；獨立read-only review無可行動發現。桌面教師1440／手機學生390深色模型篩選截圖已視檢，無溢位。只更新7173 static index-0PXAQKoZ.js／index-DYWbBA_F.css，courses200／API401，現有PID26768不重啟、不清Raw，無後端／API／DB／Migration／Prompt／模型配置變更，未commit/push。

## 2026-11-20 四階段撰寫指引同步教師／學生／AI（現行）

使用者提供四階段通用說明及「尚待原始教材核對」限制，並明確要求一起改。新增Configuration/CaseAnalysis/stage-guidance.json：A–D中英標題、說明、所有面向、撰寫重點、核心問題及來源註記；Vue直接import，C#以EmbeddedResource同源載入，不新增API／DB。CaseStageGuidance讓教師／TA在正式階段查四階段（目前預展）與核心問題表，學生作答區查目前階段及對照，皆原生details預設收合；Raw不顯示、學生POV無教師區，展開不發請求或改草稿。

正式AI user.outputRequirements追加本階段問題、面向、撰寫重點與未核對限制；原system教學／代碼表／課內規則及四profile不改，不擅加碼或把指引當必填。B長文評語重整也帶同份指引。A/C/D新v8、Bv10，舊快照不改。實際完整wrapper皆做容量預檢；B精簡重複user指示、AI省略重複B一般描述，原system全文／例示保留，四階段實際Omni2125字仍通過，未調context或token額度。

503後端全DB、非空升級rerun、436Vue、Chrome9及VS含Vite通過；共享resource、payload原文／指引、Raw隔離、role、草稿、手機淺深與鍵盤驗證。獨立review的Brepair漏指引已先紅後綠修復；首版新Chrome測試預設view卻填write造成等待，改明確write後9/9，不為測試改產品。1440教師／390學生深色指引截圖已視檢。真實Omni合成66分句新指引回65非空標註／65唯一位置至744/745、input4116/output3677/stop（各slot皆回填，允許空碼），只驗結構而非品質。

唯一7173已重啟，PID26768，index-Bzzk7Ace.js／index-mHeLbH0X.css，courses200／API401；Raw暫存重啟清空，舊持久化資料／正式提交不動、無新Migration。新作答才採新指引，舊base版本重試沿409保護。未commit/push；規格、Ollama、輪次／維護與評估文件同步。

## 2026-11-20 複製靠右／移除重複垃圾桶按鈕（現行）

PhaseAnnotatedAnswer的actions slot包為annotation-actions，inline-start:auto靠右；窄螢幕換行仍靠右。CaseAnalysisChat移除round-heading一般「移至垃圾桶」，垃圾桶檢視的還原按鈕及版本卡右上X／確認／授權／正式提交保護保留。既有trash流程測試改走卡片X，不刪測試意圖。

相關Vue130/130、Vite、Chrome10/10（trash／closed／卡片保護7＋1440／1024／390複製幾何及分類3）通過；桌面淺色／手機深色截圖已視檢。7173 static為index-CndzKNyp.js／index-G2Ca_jsR.css，不重啟／清Raw、不改DB／API／模型／Prompt，未commit/push。規格／輪次同步。

## 2026-11-20 紫色回覆完成入口整合輪播（現行）

AiReplyWaiting沿同一張composer下方卡片由pending轉completed：avatar保留、完成圖示／全部輪播指示線亮起、紫底白字「查看最新回饋／回覆（#N）」；完成停止typewriter／spinner／timer並收起pause／next／示意說明，開新請求重設pause後重新播放。CaseAnalysisChat沿既有visitLatestResult選最新版本、切回饋、history捲頂與結果smooth scroll／focus，reduced-motion仍auto。完成卡不算聊天訊息、failure不產生完成入口。

完成／下一請求及paused跨輪測試先紅後綠，相關Vue86/86、Chrome桌面／手機4/4與Vite通過，1440淺色及390深色截圖已視檢；diff check通過。僅static更新7173，bundle index-EXuKRheX.js／index-uzDMnNJ2.css，不重啟／清Raw、不改DB／API／Prompt／模型。未commit/push。規格與輪次文件同步。

## 2026-11-20 長文分類完整性與文章下方分類工具（現行）

合成範例重現：745字／66分句，舊回覆48筆但僅24組位置／碼，單一位置同碼重複24次，末標註332；output3160/5120、stop，非context或解析漏失。單增128仍輸出length，因此正式長文32–128個有效候選採固定s000等欄位，每分句回codes/explanation/status、無據可空；完整answerText與本輪slots送模型，不帶舊稿。伺服器只還原既有精確UTF16 annotations陣列，不補語意分類。缺漏／重複／未知欄拒收。短文原契約，機械同位置同碼同狀態大量重複最多fresh retry一次，失敗明確報錯。Raw及四profile設定不變；Studio仍48，不套正式新容量。

新043只改assistant annotations陣列上限128，非空042→043／rerun／歷史trigger不變已驗；public已套，聊天／課程／成績等七表指紋不變。新A/C/D prompt20261120-v7、B20261120-b-v9，舊快照不改，舊結果要重新送出。真實Omni同範例回66筆／66唯一位置至末句744/745（末標點不編）、input3964/output3905/stop，未增加5120或更換模型；此驗結構完整性，不保證每碼或臨床正確。超128分句／單片過長沿舊自由quote路徑；超context／output仍拒收，不默默截斷。

使用者追加ABCD工具放文章下：CaseAnalysisChat移除前置categoryHost，PhaseAnnotatedAnswer在學生原文後顯示同一組ABCD頁籤／分類／未提及，版本歷程仍側欄。保持plain、選碼自動徽章、hover、定義與正式快照。495後端（DB全開）、非空升級、432Vue、Chrome68及VS含Vite建置通過；獨立review兩次無可行動問題。唯一7173已重啟新後端，PID27164，bundle index-H9-uCcCN.js／index-CmBP1hjR.css；courses200、受保護API401。Raw暫存因重啟清空，持久化歷史不變。未commit/push。

## 2026-11-20 原文純文字／選分類自動徽章（現行）

使用者要求原文固定純文字，分類啟用選取時自動切徽章，避免沒有代碼的底線。PhaseAnnotatedAnswer 沿原 underline key 保持caller相容；只有 badgeMode 渲染 annotated spans／references，且原文 spans 不再 role=button 或處理hover／focus／click。emphasize與showAll有選碼時切badges，sync mode watcher在顯式plain清篩選，hideAll真正回plain；取消最後一碼／取消全部選取保持badge但無持續底線。徽章局部hover／focus／說明dialog、ABCD色／引用快照／run合併／文字copy均保持。PhaseAlignmentNotice同步plain未顯示標註文案。

新增自動切換／嚴格plain／show-hide流程測試先紅後綠；更新既有14項對舊無代碼span的假設，說明操作改走badge，來源比對移除呈現的badge文字、選取只計有underlinePhases者，沒有刪證據測試。Vue全432/432、Vite與diff check通過；獨立read-only review無可行動發現。Chrome新增驗收整合於原測試（總數68不變），targeted26/26、compact2/2及最終full68/68皆exit0，1440淺色／390深色的選取與嚴格原文截圖已視檢，無溢位或可行動問題。7173 /courses200已供 index-BAo8G1w5.js／index-mXH6VVv2.css。僅前端、不重啟／清Raw、無DB／API／Prompt／模型改動、不跑無關後端，未提交推送。規格、標註UI、輪次與既有短plan同步。

## 2026-11-20 撰寫參考只顯示標題、滑入看定義（現行）

依使用者澄清，CaseCategoryReference 移除常駐完整定義卡片，改為可換行的「代碼 — 標題」小按鈕；ABCD 階段展開與目前階段預設保持。滑鼠移入／鍵盤聚焦才顯示定義 tooltip，滑出延遲關閉；點選或 Enter／Space 可將焦點移入說明以捲動長內容，Escape 關閉後返回原標題且不重開，外部指標／焦點與離開作答也會關閉。

Tooltip 以 Teleport 到 body 避免容器裁切，依視窗定位、必要時可內捲；僅提示框保留長文的必要捲動，標題列自然換行。Parent visible prop 防止作答切回饋時彈出內容殘留；stage／規則變更及 unmount 清除提示與監聽器。沿原 categoryDefinitions 與課內說明，仍只供閱讀，不改草稿／AI 提示／DB。

既有教師／學生參考整合測試先驗標題仍包含完整定義而失敗，改為hover／focus／Escape、HTML安全輸出及明確aria-describedby。獨立read-only review發現body tooltip對鍵盤長文不可直達，先補失敗測試，再以 click／native Enter 可移焦與Esc防重開修正；未留其他可行動問題。最終Vue431/431（chat82）、Vite、Chrome相關9/9與diff check通過。Chrome含1440／390淺深、鼠標離開收起、鍵盤／點選、260px短視窗長課內定義：Enter聚焦提示、PageDown確實捲動、Escape返回原標題；作答切回饋無殘留、草稿／API次數不變。桌面標題列與手機提示截圖已視檢。

7173供 index-B6pcSby0.js／index-Cnul1_59.css，僅static、不重啟／清Raw、無API／DB／模型／Prompt改動，不跑無關後端，未提交推送。規格／標註UI同步；此節取代前一版常駐說明的顯示方式。

## 2026-11-20 作答區下方的分類定義參考（現行）

A／B／C／D 作答的 composer 下方提供「分類定義參考」。各階段使用原生可展開區塊，預設展開目前作答階段（該階段沒有啟用分類時開第一個可用階段），可同時展開其他階段。每項顯示代碼、名稱與完整短定義；寬處三欄／中寬兩欄／手機單欄，以頁面正常捲動、不新增內層捲軸。

沿課程當前啟用分類及 categoryDefinitions 共用說明，課內 description 優先，原碼原名稱才套既有閱讀定義；自訂或更名而缺說明時如實顯示未提供，不將舊定義誤套新碼。內容以 Vue 文字輸出，不信任 HTML。只供閱讀，不推算提及、不修改原稿／選碼／送出內容、不發 AI 或其他查閱請求。作答／回饋切換保留草稿，回饋與 Raw 不顯示此參考；唯讀無 composer 時也不顯示。

新增 CaseCategoryReference.vue，CaseAnalysisChat 在 form 後以 writing v-show 顯示，沿現有結構保持元件。教師／學生兩項新整合測試先紅後綠，涵蓋實際 DOM 順序、目前階段展開、原定義／課內覆寫／改名缺定義、停用分類排除、HTML安全輸出、切回饋隱藏與草稿／請求不變。中途 detached mount 的 jsdom 樣式快取使 isVisible 與實際 display:none 不一致，確認 DOM 後將可見性測試掛到 document.body，沒有以產品改動繞過。

Vue全431/431（chat82）、Vite及Chrome相關9/9通過；Chrome增強既有workspace案例，確認參考在整個form下方、原生summary鍵盤可展開B、說明可讀、未改草稿或發請求，並驗Raw／rules及角色流程。1440淺色／390深色完整畫面已視檢，diff check通過。7173供 index-DbP--17r.js／index-BZ8ytDJ5.css，僅static、不重啟／清Raw、無DB／API／模型／Prompt修改，不跑無關後端，未提交推送。規格／標註UI同步。

## 2026-11-20 未提及分類分區／ABCD換行（現行）

PhaseAnnotatedAnswer 底部按實際作答 stage 分為「本階段未提及」與「其他階段未提及」，每階段獨立 p 行、保留頓號／定義控制。本階段無缺項顯示「無」，其他空階段省略，所有項目已提及時隱藏整區；未知 stage 僅逐階段列「未提及」。切分類 tab 不改本階段的歸屬，修改 props.stage 才變動。選碼、原文／徽章、hover／focus／點選說明均不改，無 API／DB／Prompt／模型修改。

兩項既有測試先重現無分區／行標記，再改至元件47/47；驗切分類頁籤不誤改目前階段、變更stage／空階段／unknown與all-mentioned。Chrome9/9（定義桌面／手機、ABCD行bounds、多選及B淺深）與Vite／diff check通過，1440淺色／390深色截圖已視檢。7173供 index-BXUt-W6y.js／index-BwzGF1L3.css，僅static、不重啟／清Raw、不跑無關後端，未提交推送。規格與標註UI同步。

## 2026-11-20 工作區在上、分析階段在下（現行）

最上層依序為「作答／回饋／AI 對話測試」，作答與回饋下層共用 A 病前功能／B 疾病病程／C 功能評估結果／D 心理社會條件。AI 對話測試時不顯示階段列；沿既有角色限制只提供本課教師／TA測試，學生不因改版取得 Raw 或指定模型權限。教師「正式提交與統計」改為標題旁工具入口，其批閱以相同下層階段頁籤切換，不再重複階段 select。

同階段作答與回饋只改顯示狀態，保留草稿、正式元件、所選作業與回饋；跨階段維持所選上層工作區，沿原離開確認清除未送草稿。離開 Raw 仍確認、清除暫存並隔離上下文；從 Raw 返回時開啟最近的正式階段與明確選取的作答／回饋。初次教師仍沿原測試預設、學生沿原 A 階段／有歷程查看預設。完成連結與複製作答仍分別導向回饋及作答。

兩層各有獨立 tablist／tabpanel／ARIA 關聯；方向鍵與 Home／End 只移焦，Enter／Space 才切換，避免移焦即清除 Raw。手機導覽各自橫向捲動。階段 AI 請求期間上層停用；Raw pending 仍可確認離開並隔離遲到回覆。無 API、資料庫、模型或 Prompt 修改。

新增層級／Raw返回階段測試先紅後綠，既有 helper 改走可見的上層入口再切下層；Vue 全429/429、Vite、Chrome targeted15/15（含Raw位置及手機分類view狀態）與獨立read-only review兩次通過（含form移動，未發現可行動問題），最終完整Chrome68/68、exit0；diff check通過。桌面作答與手機回饋的新兩層畫面已視檢，Raw桌面1440／手機390上下位置補驗2/2，截圖已視檢；上層三tab順序及訊息在輸入框上方皆正確。舊測試預期空階段自動跳作答，依本次「保持上層狀態」改為維持回饋；鍵盤改手動選取及正式審閱入口改button。7173 /courses200提供 index-CN-zKKOx.js／index-B3qSXk2g.css，僅static更新，不重啟／清Raw、不開其他port、不跑無關後端，未commit/push。規格、輪次及既有短plan同步。

使用者追加：AI 對話測試的聊天訊息置於上方，輸入框放在下方；採真實 DOM 閱讀順序（先 log 再 form），保留輸入框下方等待／完成提示。A／B／C／D 作答／回饋仍以原 v-show 分離且保留元件與草稿。既有 Raw 單元先驗失敗再移動 form，桌面／手機 Chrome 增加訊息位於輸入框上方的 bounds 驗證。



## 2026-11-20 已提及分類：未選外框／選取填色（現行）

已辨識分類及全類按鈕預設透明底、ABCD分類色外框與文字；選取畫底線後才填分類色、白字與勾選。取消後回外框；部分選取的大類以虛線外框表示，不填色。深色主題外框／文字沿既有亮分類色，選取填色沿既有白字對比色。顯示／隱藏全部、取消選取與copy等操作保持平台紫色；未提及文字列、徽章、hover定義與底線互動不變。

PhaseAnnotatedAnswer僅局部CSS與hint，更新既有Chrome外觀斷言（含mixed及ABCD色）未新增測試模組。Vue47/47、Chrome相關7/7（1440／1024／390，淺深及多選／B）、Vite及diff check通過，桌面外框與手機深色填色截圖已視檢。7173新bundle index-DWIj2eqn.js／index-BtfCM8Zl.css，無後端／API／Migration／Prompt／模型修改、不重啟／清Raw，不跑無關後端或全套測試，未提交推送。規格與標註UI同步。

## 2026-11-20 分類水平頁籤／版本卡片 ×（現行）

分類accordion改水平tab，只列mentioned phases，優先目前stage否則第一個；藍點代表真實stage，選其他tab不移動，跨phase已選分類保持。RevisionHistoryList每個可整理本人版本新增獨立右上 ×，先確認後原trash API，可restore；移除未選卡不改目前選版／草稿，pending及busy停用，readonly／POV不提供。CaseFormalSubmissions ready事件避免student未載入正式metadata時顯示X。任何formal來源含returned／舊版，parent與後端一律拒trash；同stage lock防submit/trash並行雙成功，legacy已trash formal仍可restore。沒有schema／模型／Prompt改動。

前端全428/428、後端含DB479/479與非空036→042升級／rerun／schema清除通過，修review焦點後focused90/90；Chrome最終68/68（targeted phase／X4及B4皆過），diff check通過，1440／390階段tab及X截圖已視檢。初次VSbuild受原PID24040鎖exe，核對exactpath後只停止該程序，正常VS含Vue重建成功，唯一7173重啟PID16224，/courses200供index-DEvx0Jp2.js／index-BR_B5i4H.css，匿名case API401，5173／5097無listener。Raw暫存因重啟清除，DB歷史保留。規格、輪次、標註UI、權限與短plan已同步；未提交推送。

# 代理工作規則與目前交接

## 2026-11-20 作答版本常駐清單／單一#N（現行）

使用者移除下拉、要求粗體#7標題與日期副標題，不再混合原始／修改次數。RevisionHistoryList.vue/.test.js取代Select版本，native ul/li/button常駐、aria-current／roving Tab／方向鍵HomeEnd；roundOptions依原對話ordinal顯示#N+date，新到舊且trash不重編。主作答標題／latestlink／copy來源提示同步#N，刪除revisionLabel UI祖先計數與過時resetScroll ref。DB source chain、正式版號、native對話select與日期diff不變。

舊dropdown對新list6項測試先全紅，再6/6通過；fullVue419/419、Chrome targeted9/9與full64/64、Vite／diff check成功，獨立review無可行動問題，1440／390常駐清單與日期已視檢。7173 /courses200供index-DHybl6E9.js／index-DNeZEX71.css，無重啟／API／DB／模型／Prompt修改，未跑無關後端、未提交推送。三文件與feedback-rounds同步。

## 2026-11-20 版本選單移除內層捲動（現行）

依截圖要求，RevisionHistorySelect options移除max-height／overflow-y／scrollbar，feedback-rail取消sticky及viewport max-height／overflow；展開全部選項、只沿頁面捲動。既有控制／選取／latest／作答查看保持，未改其他tooltip／diff的必要scroll。Vue picker6/6、Chrome相關4/4（1440／390選版及比較）、Vite／diff check通過，展開截圖已視檢。7173 /courses200供index-D_RtCZYg.js／index-DxXxR4w1.css。僅CSS／既有測試期望，不重啟、無API／DB／模型／Prompt變更、未提交推送；三文件與輪次說明同步。

## 2026-11-20 作答／查看分離與分類圖例去重（現行）

使用者選定同頁「作答／查看回饋」兩tab。CaseAnalysisChat本地workspaceView：有紀錄預設view，空白可寫預設write，closed／trash／readonly不可write。Write只顯示composer／選模／等待與完成連結，view才顯示對話／分析選單、正式版本、分類與readback。V-show保留草稿／來源／正式child，切換不發請求；send／retry留write，latestlink選精確round轉view後focus／scroll，copy確認後轉write聚焦。Raw及staff正式review不變。

後續截圖要求dedupe：PhaseAnnotatedAnswer以完整碼集合＋status＋原explanation精確合卡，每卡保留不同start/end/text引用，重複occurrence只顯一次；不同評語／警示不合，寬度依去重卡數。原annotations／badge-run／底線／DB與Prompt不改。

Vue419/419、focused77及dedupe相關53、Chrome最終64/64（targeted12/12）、Vite／diff check通過。Workspaces獨立review無可行動問題，1440／390作答與查看、dedupe一張3quotes截圖已視檢。初次舊browser helper在Raw→stage async cleanup時提早跳過tab，已修等待，無product defect。最新index-DBQYjJ3B.js／index-LJeSfA8j.css。最終發現7173已無listener／app程序，以現有Debug exe恢復同一7173為PID24040，沒有後端重建／其他環境；/courses200供最新bundle、匿名case API401。無API／DB／模型／Prompt修改，未跑無關後端、未提交推送。規格、history、feedback-rounds、annotation UI及短plan同步。

## 2026-11-20 分類操作改紫色（現行）

依使用者後續指示，分類、show／hide、取消選取與copy原primary藍改與平台.button.primary相同#5b5fc7白字／hover #4a4eb3，mixed外框同步；selected原分類色與✓保持，目前階段header／原文與badge色不變。只改元件CSS與說明、既有Chrome顏色斷言。相關Chrome7/7、Vite及diff check通過，最新index-BxfGzycd.js／index-D7myIkL0.css。無後端／DB／模型變更、不重啟／清Raw、未提交推送。三文件及標註說明同步。

## 2026-11-20 精簡分析選稿摘要（現行）

依截圖移除RevisionHistorySelect所用roundOptions的分析狀態／phase／正式提交資訊，只留日期與第N次分析／revisionLabel；trigger及options同步。移除未使用roundSubmission helper，原生對話與正式功能不變。Vue相關82/82、Chrome日期比較1440／390兩項及Vite／diff check通過。最新index-BtRKXXYP.js／index-BNoU3jhk.css，僅static、不重啟／清Raw，無API／DB／模型修改、未提交推送。規格／歷程／feedback-rounds同步。

## 2026-11-20 分類操作 primary 對比（現行）

使用者要求 clickable action buttons 更明顯。局部調整 PhaseAnnotatedAnswer：分類、show／hide、取消選取與copy改#0d6efd白字／hover深藍；selected保持phase色＋✓、mixed白虛線，未提及列／badge不變。未引入Bootstrap套件或改全站CSS。Vue相關42/42、Chrome相關9/9（1440／1024／390、淺深、多選／定義／B跨phase）、Vite及diff check通過，手機深色已視檢；primary對白字4.50:1。7173最新index-6bjM_rVM.js／index-DxCADvJH.css；僅static，不重啟／清Raw，無DB／API／模型／Prompt改動，未提交推送。規格／歷程與標註UI說明同步。

## 2026-11-20 可選分類優先／未提及列與定義（現行）

使用者要求取消停用分類方塊，已辨識（含父碼）保留選取按鈕與有可選碼的階段；其餘改底部「未提及：代碼 名稱、…」文字列。後續澄清要滑鼠移入定義，例如利手＝慣用手（handedness），故兩種項目都有定義tooltip／focus，未提及可點讀但不畫線。categoryDefinitions.js僅閱讀說明，來自既有professor-rubric；優先用所選回合／正式快照description，只有原碼原名稱才fallback預設，改名或新碼缺說明明示未提供。不改LLM分類、rules、DB、Prompt或授權。

Vue415/415、最終補驗分類元件42/42、Chrome60/60、Vite及diff check通過。審查發現tooltip互斥／焦點捲動／長文內捲／聚焦時mouseleave問題，皆已先加失敗測試再修；桌面／390深色截圖已視檢。7173 /courses200供index-D9MNvlsP.js／index-BdFAoRFZ.css，未重啟／清Raw，未跑無關後端、未提交推送。三持久化文件及標註UI說明同步。

## 2026-11-20 比較欄位用語（現行）

依使用者要求，AnswerRevisionDiff兩側選單／欄標題／aria-label／差異圖例改「基準版本／比較版本」，避免兩側可選卻假設日期先後。更新既有測試locator；相關Vue4/4、桌機／手機Chrome2/2、Vite通過。最新產物index-CJXrYVHS.js／index-CFM5dvgS.css；僅靜態文案、不重啟、無DB／API／模型修改，未提交推送。規格與輪次說明同步。

## 2026-11-20 日期版本選單／並排作答比較（現行）

使用者新增要求取代inline code diff及收合輪次清單。AnswerRevisionDiff沿原有界Unicode演算法，左右各完整原文、分別標色刪除／新增，不用刪除線，日期作欄標題；手機仍雙欄、僅比較區水平捲動，鍵盤可聚焦與scroll。分析歷程新增RevisionHistorySelect，單一combobox＋可換行日期／details options；新到舊與原ID／分析次數保持，主分析／正式快照標題及比較labels日期化。上方原生對話紀錄select不變；trash／draft／正式版／role流程保持，完成連結關選單、reset捲頂後聚焦回覆。

Vue411/411、Chrome58/58、Vite與diff check通過；獨立審查無可行動問題並另驗119相關tests。1440並排、390自身scroll及日期dropdown截圖已視檢。7173 /courses200核對index-DffxwRPS.js／index-Bt5xOGNf.css，僅static更新、不重啟或清Raw，無API／DB／模型／Prompt／授權修改，未跑無關後端、未提交推送。三持久化文件與feedback-rounds同步。

## 2026-11-20 原生對話選單加寬（現行）

使用者要求更多寬度或custom wrapping，採最小變更保留native：將既有history-select搬到feedback-workspace跨欄上方，width:min(100%,52rem)、min-width0／max-width100%防手機overflow，保留formal guard。未加新selector或改labels／sorting／選取／正式提交。相關Vue76/76、Chrome6/6（含1440／1024／390主布局）與full日期label補驗2/2、Vite通過；desktop原210px失敗重現後加寬，canvas驗完整日期與status文字可容納，特寫已視檢。7173 /courses200供index-w-bWWURn.js／index-DkzNE2P-.css。僅static更新，無重啟／Raw清除、API／DB／模型修改，未跑無關後端、未提交推送。規格／歷程與輪次說明同步。

## 2026-11-20 對話紀錄選項格式（現行）

使用者經短問答確認目標為對話紀錄（非正式版本歷程）。CaseAnalysisChat local computed sessionVersions以既有紀錄日期排序／產生display序號，只替換原select options文字成版本—日期—第N次—已提交／撰寫，新到舊；不新增selector／utility或修改跨頁編號。FormalEnvelope關聯決定status，未把AIcompleted算submitted；selectedSessionId與session資料順序不變，正式version及AI輪次保持。Vue405/405、相關Chrome5/5與Vite通過，產物index-iHvwmw5o.js／index-Cx1PvmaY.css；只static更新，無後端／DB／模型變更或重啟／Raw清除，未跑無關後端，未提交推送。規格／歷程／輪次說明同步。

## 2026-11-20 滑入提示／點開圖例及響應欄位（現行）

使用者澄清hover保留局部底線，但tooltip只說「點選開啟分類圖例」，不是tooltip按鈕／其他區導覽。PhaseAnnotatedAnswer hover/focus只短hint，click／Enter／Space才開非模態tag legend，保留引用／原AI說明／status與合併來源。詳細卡片最多3欄、中寬2、手機1；主分類按鈕也修正舊legend-in-rail強制全寬直排，container>=520兩欄，viewport>=1200且container>=760三欄，窄處1欄。

Close／Escape回原trigger，outsidepointer／focus關閉但不搶目的地焦點；pinned變reactive，focusin cleanup、viewport resize／scroll定位與top/bottom clamp。保持選碼、原文、annotations及teacher/student邊界。Vue404/404、Chrome56/56（含新3種viewport場景）及Vite通過，1440／1024／390圖例已視檢，diff check乾淨。7173 /courses200供index-CxLYHwSh.js／index-CCPweT5S.css；僅static更新，無服務重啟／Raw清除，無API／DB／模型／Prompt更動，不重跑無關後端，未提交推送。規格／歷程／標註與輪次說明同步。

## 2026-11-20 原文／徽章兩頁籤（現行）

PhaseAnnotatedAnswer將原「無／底線」合為「原文」（內部仍underline key保持caller相容），保留點選分類畫線與預設無線；編碼徽章旁加blue/white A1示例，aria-hidden、非互動、不列入原文或annotations。移除舊none UI分支、兩tab鍵盤與selected filters保持。Vue398/398、相關Chrome13/13及特寫2/2、Vite成功，390dark特寫已視檢；7173 /courses200核對index-B8cpv9eP.js／index-ZfveVGJu.css。僅前端靜態更新，無重啟／Raw清除、API／DB／模型／Prompt變更，未跑無關後端、未提交推送。規格／歷程與標註說明同步。

## 2026-11-20 11/19會議流程調整（現行）

本輪已依附件完成盤點後增量實作，見[交付／Demo／API／待確認](../docs/case-analysis-2026-11-19-corrections.md)與plan。學生主輸入移右欄上方，大型可resize；左側歷程預設收合、分析與正式版本分開；分類預設無線、多選及徽章local hover，原徽章色／合併保持。最新回饋連結會展開歷程並捲頂及聚焦新回覆。

新增041正式快照與確認提交／退回／重新提交，使用completed本人非practice分析；UUID與scope鎖保護重複／並行，正式原文／回饋／annotations／模型與規則快照不可覆寫。可選FK關聯同課開放個人作業；未選為課內階段作答，percourse/student/stage版本序列，既有grade不改。教師私人草稿ReviewHistory改403，自己的History保留；正式審閱／退回依grading、聚合統計依statistics。學生不能Raw或指定模型，staff本人practice保留測試，前後端同時落實；本節取代早期學生選模／教師全草稿讀取。

新增042課內分類append-only版本／actor／time、消息rule_version/rule_snapshot/prompt_snapshot。後續turn真正載入啟用碼到prompt/schema/parser；失敗重試保留原規則與system，basePrompt版本不同仍409。舊NULL歷史DTO用原靜態catalog，正式提交舊來源也保存此catalog，沒有用新規則重解舊文。只有teacher寫規則，TA讀、student拒絕；整phase可停用但至少一個啟用碼，既有身份停用不刪，reserved A2c/B2c不可enable。

041／042已實際套用public，既有chat／sessions／courses／members／assignments／submissions／grades指紋一致，正式表與rules初始空，未代學生正式提交。唯一7173由核對的PID12840→30356→17908正常VS含Vue重建，同一qwen25-omni預設保持，Raw暫存因重啟清除、正式歷史保留；不開其他port。/courses200／匿名AI401／Swagger新routes已驗。最新bundle index-ieyN-WuW.js／index-1lDeOsds.css，未提交推送。最終476後端／398Vue／53Chrome皆通過，非空036→042升級／rerun／schema清除通過。手機／桌面與儲存規則畫面已視檢，diff check通過；最後所有build完成後才執行Chrome，避免測試讀取Vite清理中的靜態檔。

## 2026-11-19 完成連結／歷程捲至頂端（現行）

使用者澄清prompt link指AI已完成的「查看最新回饋／回覆」。visitLatestResult在選輪及nextTick後同步round-list.scrollTo(top:0)，保留回覆focus／scrollIntoView及reduced-motion；Raw無roundId保持原行為。相關Vue71/71、Chrome桌面／手機2/2（先把歷程捲底再點連結）與Vite成功，靜態產物index-250qcTnD.js／index-BwZRl5dm.css。無API／DB／模型／Prompt更動、無重啟、未提交推送；規格／歷程及輪次文件同步。

## 2026-11-19 Raw 聊天提示文案（現行）

CaseAnalysisChat.vue依使用者原句將Raw說明改為自由AI聊天室／模型回應效能用途；只改文案。Vite成功，產物index-C7WgNFUm.js／index-5zGu9h-9.css。無後端／DB／模型／權限更動、無重啟；低影響文字修改未新增或重跑測試，未提交推送。規格與歷程同步。

## 2026-11-19 回覆診斷側圖示／聊天隱藏模型行（現行）

新增ReplyDiagnostics.vue，以Gauge／CodeXml取代AI泡泡兩文字按鈕；固定位置tooltip有操作說明及該回覆modelName，缺metadata明示未記錄，openPerformance亦不再fallback目前config。使用者後續要求已送出的chat也隱藏model，因此所有user／assistant泡泡移除model footer；header／提交選單、效能詳情、DB記錄保持。僅原有staff request權限顯示CodeXml，學生仍只有效能。無後端／模型／資料更動。

Vue356/356、Vite成功；Chrome完整50/50後，針對resize修正及最後隱藏user footer再驗8/8 desktop/mobile模型選擇／Raw／圖示。初次手機tooltip覆蓋icon已修為上／下載；獨立review另發現short→tall viewport重測問題，補nextTick二次定位及red/green regression。手機深色已視檢。7173 /courses200供index-5vN8HwJF.js／index-DzaaRmMN.css，匿名AI401；僅靜態更新，無重啟／Raw清除，無migration。原chunk警告非失敗，未跑無關後端、未提交推送。同步規格／歷程／輪次與request-dialog文件。

## 2026-11-19 本人作答垃圾桶／還原（現行）

使用者要求學生／教授可trash bad attempts。採可還原的顯示整理：學生本人正式回合、教師／TA本人practice可移除／還原；course需active且case enabled及本人有效成員，closed session亦可整理。他人student review只有查看垃圾桶、不可變更；學生POV仍readonly。正式學生統計／immutable內容／revision祖先保持，無永久刪除endpoint。Raw沿既有清除，不新增DB。

新增040_case_chat_attempt_trash.sql：user message nullable trashed_at及role check；paired assistant DTO以join繼承。CaseAnalysisChat.Attempts.cs沿Access＋stage advisory lock，先session再message row lock；live pending409、expired pending轉failed，late completion拒收；trash／restore idempotent，audit只存actor／course／message／session／stage與action。重試／sameID replay與新revision不得引用trashed來源；舊descendant不破壞。完整history API帶trashedAt，不擦除教學資料，UI正常清單／比較排除trash，垃圾桶可還原。草稿保留，若來源被trash則只清revisionParent與request identity。成功清當輪request capture／latest link，session不跳回active。

後端449/449隔離DB、036→040升級與舊資料指紋／rerun通過、schema已刪；Vue351、Chrome48及標準VS含Vue成功，手機student trash已視檢，安全／concurrency審查無阻擋事項。040已套用實際public schema，既有message／session／course／grade指紋相同、初始全部未trashed；未修改真實作答。只有7173，核對當時listener變更成26464且path為專案bin/Debug後重啟至PID12840，qwen25-omni default保持；/courses200／匿名AI401／Swagger兩route／DTO已核對，bundle index-BV1Pf_QS.js，舊埠無listener。重啟清Raw、正式歷史保留。無模型／Prompt修改，未提交推送。新增plan並同步角色／規格／歷程及輪次文件。

## 2026-11-19 連續相同分類徽章合併（現行）

依使用者要求，編碼徽章模式把相同完整codes集合的連續片段合為一個badge，放在該run最後片段末端。標點／空白可銜接；不同codes集合或未標註實質文字中止，C1,C1,C1→一個C1，C1,C2,C1保持三個；多碼集合需完全相同，順序不影響。只有顯示合併：保留原segments／UTF16／文字，underline／none不變，原始AI annotations及DB不改。

新增annotationBadgeRuns回傳members及原annotation物件聯集，badge tooltip顯示所有原說明／status，並明示合併連續片段；同一annotation跨多segment不重複列。選碼仍針對原始span，copy直接原作答。Vue340/340、Chrome43/43、Vite及diff check通過，1440淺／390深的合併／插碼中止／tooltip警示／原文及三mode／copy已驗，手機深色已視檢，靜態審查無可行動問題。

7173 /courses200供index-CRBaJaqe.js／index-CSIb617G.css，無服務重啟／Raw清除。未改API／DB／Prompt／模型，不跑無關後端；未提交推送。同步規格／歷程／標註說明。

## 2026-11-19 標註新增「無」模式（現行）

依使用者要求頁籤順序改「無／底線／編碼徽章」，預設仍底線。無模式直接以Vue文字插值顯示完整原文，不產生互動span／badge／底線／框／tooltip；分類與既有選碼保留，切回原模式可繼續強調。三個tab維持唯一ID／aria關聯及左右／Home／End鍵，切輪仍記住顯示mode且不寫storage。無模式選碼狀態改「已選取／取消選取」，legend提示須切模式才強調，PhaseAlignmentNotice明示原文標註已隱藏，不冒稱有底線。

Vue全337、後續相關90及Chrome41、Vite成功，無模式原文／Unicode／清tooltip／左分類保留／跨輪／鍵盤順序已驗；390深色已視檢。7173 /courses200供index-DUf17mVc.js／index-DSVzXY9V.css，無服務重啟／Raw清除；無API／DB／Prompt／模型更動，不跑無關後端，未提交推送。同步規格／歷程及標註說明。

## 2026-11-19 左欄 ABCD／下方歷程（現行）

使用者先討論右側分類，隨後改採左側分類、歷程放其下；在任何右欄程式變更前已依新指示切換。CaseAnalysisChat既有左欄擴為feedback-rail，ABCD section在round-sidebar之前；右欄維持學生作答／AI回饋，tabs與copy仍在作答內。桌面左240–280px、sticky top90及viewport內捲動；<=1050px兩欄改上下、rail不sticky／不限高。只有左欄，不另建第三內容欄。

PhaseAnnotatedAnswer以選用legendTarget DOM ref及Vue Teleport搬現有legend／selected狀態，不另建選碼controller；獨立使用無target時inline fallback，顏色palette隨phase-category-explorer搬移。原文／分類三態／disabled／兩模式強調與stage色保持，選輪／session切換清舊選碼，沒有有效annotation顯示空狀態。用DOM ref而非global selector，支援未attach的unit mount與多元件。

Vue335/335、Chrome41/41及Vite通過；驗1440左右欄／1024與390上下載、分類先於歷程、round/session替換、原模式／copy／readonly review／Raw隔離。桌面淺／手機深已檢視，獨立靜態審查無可行動問題。7173 /courses200供index-CY3JHfu1.js／index-DiLuXeex.css，無服務重啟／Raw清除。無API／DB／Prompt／模型變更，不重跑無關後端，未提交推送。同步規格／歷程／標註說明及2026-11-19-left-category-history-rail plan。

## 2026-11-19 未辨識分類改停用外觀與操作（現行）

未mentioned的圖例button新增native disabled，灰字／opacity .55／not-allowed游標，保留完整標籤、不可點選也不占Tab停駐。已辨識（含父碼）仍可選，外框／選取色底及原文強調維持。局部覆寫全站disabled的wait游標及pointer-events，使用not-allowed但仍由native disabled阻止click；無全站樣式異動。legend文案與未辨識aria-label同步。

相關Vue84/84、Chrome相關10/10與Vite成功；手機深色已檢視，未辨識B及C5灰化，C1填色／C2外框保持。7173 /courses200供index-Cs22iH2l.js／index-Sgg0pc7Z.css，無重啟或Raw清除。無後端／DB／Prompt／模型變更，未跑無關測試；未提交推送。同步規格／歷程／標註說明。

## 2026-11-19 圖例辨識／選取視覺分離（現行）

依使用者截圖，分類圖例mentioned但未選取改為該phase色border＋中性底；已辨識且選取才phase深色底白字。未辨識分類保持中性（如沒有B標註時整個B名冊），不因目前stage或展開就著色。深色border用既有較亮phase色以可辨識，選取fill沿既有category深色，原文實心badge不改。保留父碼包含子碼、aria-pressed、再按取消及兩模式原文強調，legend提示同步。

只PhaseAnnotatedAnswer CSS／提示及既有Chrome期望更新，相關Vue83與Vite通過；Chrome38案例原通過，另2選取案例最初同步取色撞到既有160ms transition，改用retrying toHaveCSS後2/2通過（合計40情境）。手機深色已檢視：C1選取有底、C2僅框、未標B中性。7173 /courses200供index-Cgw0F7Es.js／index-ZwLPBCXo.css，無服務重啟／Raw清除。無API／DB／Prompt／模型修改，不重跑無關後端，未提交推送。同步規格／歷程／標註說明。

## 2026-11-19 分類選取依模式改強調方式（現行）

使用者希望點選C1等分類時：底線模式原點線框改實線outline；編碼徽章模式不加框，僅相符原文加所選分類階段色底線，所有實心徽章仍保留。PhaseAnnotatedAnswer按displayMode分流underlinePhases與emphasized class，重疊多碼只畫被選phase一條底線；同phase但不同code（如C2）不因選C1被畫線。既有父碼含子碼／再按取消／顯示全部標註及切模式保留選碼不變，切輪仍清選碼。

Vue334/334、Chrome40/40與Vite通過，1440淺色／390深色驗outline solid1px、badge只所選碼underline、混合phase不多畫線／原文與徽章保留／取消清除；手機深色已檢視。7173 /courses200供index-BLAIWNoW.js／index-DVRD4xIQ.css，僅靜態更新，不重啟／不清Raw。無後端／DB／Prompt／模型變更，因此未重跑後端或migration，未提交推送。同步三文件與標註說明。

## 2026-11-19 標註模式改頁籤／目前階段改 primary（現行）

依使用者截圖，PhaseAnnotatedAnswer「底線／編碼徽章」改為tablist／tab／tabpanel，兩個頁籤對應同份原作答呈現。每個元件獨立ID，aria-selected／aria-controls／aria-labelledby與roving tabindex一致，左右／Home／End即時切換並移焦點。複製到輸入框保留為頁籤外的一般action button；無annotation只顯複製，唯讀不增加操作。保留跨輪次displayMode狀態、原文／tooltip／分類色及修訂流程。

目前階段分類標題從淺色黃底／深色黃字改Bootstrap primary #0d6efd底白字，兩theme一致；不引入Bootstrap套件、不改全站accent或原文ABCD色。Vue333/333、Chrome38/38（1440／390及淺深色、頁籤鍵盤／copy／blue-white computed）及Vite通過，390深色畫面已檢視，靜態審查無可行動問題。只有靜態前端更新，7173 /courses200供index-ZjVKySyV.js／index-CHNX2RI6.css，無服務重啟或Raw清除；本輪不重跑無改動後端／DB。沒有API／Prompt／模型／DB修改，未提交推送。

## 2026-11-19 Omni 標註上限 48／正式輸出 5120（現行，已解除下方8筆問題）

使用者確認提高上限。CaseAnnotationContract compact annotations.maxItems由8改用既有MaximumAnnotations=48；保留compact text160／explanation80／feedback600、codes最多8、UTF16 exact validation及source-clause enum。server原就最多48，其他非compact schema不變。僅qwen25-omni profile CaseFeedbackMaxTokens4096→5120，Raw仍512／context16384／輸入bytecap24000；其他三profile不變。新正式A/C/D版本professor-four-phase-20261119-v6、B為professor-four-phase-20261119-b-v8，舊歷史不重寫，需新提交使用。沒有自動補標舊文或重送真實作答。

預留6144曾使既有B2125字預檢失敗，已退至5120並完整回歸，不擴context或放寬估算。最終Omni合成48分句590字→48有效標註、末端589、input2743／output3253／stop，確認越過舊第8筆且達末段；不等於臨床編碼正確性驗收。先前24分句亦24筆／2809tokens／stop。舊payload測試JSON deserialize未用production binder而漏NumPredict設定，且把ConversationAsync誤認formal override，已修測試使用ConfigurationBinder並分開驗兩API，正式provider無額外變更。

完整隔離DB443/443、036→039指紋升級及schema清除、正常VS含Vue通過；獨立靜態審查無可行動問題。唯一7173正常bin/Debug PID5436／qwen25-omni，反射核對48／5120／512／16384及新版、/courses200／匿名AI401，舊埠無listener。bundle仍index-C7zGXJu-.js；本輪未改Vue，不重跑前端unit／Chrome（上輪332／38）。重啟清Raw、正式歷史保留；無Migration／正式資料寫入，未提交推送。同步規格／歷程／Ollama及標註文件，先前待修紀錄保留時間脈絡。

## 2026-11-19 待修：Omni 分句標註仍限 8 筆

使用者請查C長文中途停止標註是否context不足。唯讀metadata確認近期C回合input2667／output983／done_reason=stop，annotations=8，末端104／原作答574字；沒有讀出／重送學生原文。根因CaseAnnotationContract.SchemaFor(compact:true)仍maxItems=8，Omni CompactCaseFeedback=true，逗號細分比原段落模式更早耗盡名額；並非16,384 context或4,096正式輸出上限耗盡。其他模型非compact最多48，服務驗證亦最多48。下一步應專門調整compact annotation數量及其輸出預算／回歸，保留compact quote／explanation與其他profile差異，勿僅擴context或默默截原文。本輪僅診斷，未改程式／設定／DB或重啟7173，尚未修此8筆上限。

## 2026-11-19 ABCD 範圍核對與複製到輸入框（現行）

保留現有分句候選與底線／徽章。使用者要每份作答也檢查ABCD scope leaks；原有階段核對及misplaced已存在，這輪強化正式每次outputRequirements：依完整脈絡逐片段檢查全部ABCD，不只找目前階段、不改真正碼以迎合目前階段；必要背景／有據多碼保留，錯置才misplaced並在評語說明兩階段及調整方向，不確定待確認、保留否定語意，不憑標題補碼。B長文feedback-only重整現在帶annotation Status並明示背景例外，避免丟失既有錯置發現；不重新分類、不補舊歷史。正式A/C/D版本professor-four-phase-20261119-v5，B為professor-four-phase-20261119-b-v7；system bytes仍A6284/B7717/C6497/D6219，四profile／教授規則／容量不改。不是語意或臨床正確性保證，這輪無真實模型品質比較。

正式學生作答的底線／編碼徽章旁新增「複製到輸入框」，取代上方重複的修改按鈕；沿既有revision來源連結，複製原始字串（含空白換行），不複製badge／回饋／HTML、不碰剪貼簿、不自動提交。已有不同草稿先確認，可取消；聚焦並捲至textarea，尊重減少動態。無標註也能複製，pending／failed／busy／loading不可操作，他人review／唯讀不顯示，Raw不增加此按鈕。

驗證438/438隔離DB、036→039指紋升級及schema移除，Vue332、Chrome38（1440／390、淺深色）及正常VS含Vue通過；390深色複製控制已檢視，靜態審查無可行動問題。唯一7173正常bin/Debug PID31272／qwen25-omni，bundle index-C7zGXJu-.js，/courses200／匿名AI401，舊埠無listener。重啟清Raw，正式歷史保持；無Migration／正式資料寫入／模型切換，未提交推送。舊prompt回合保留原版本，需新提交採新核對。

## 2026-11-19 分句級行內標籤（現行）

使用者要逗號等標點也能分別標年齡／手術等事實。現況renderer原已按有效quote末端顯示，無只依句號規則；原因是模型回整句／整段多碼。提示文字單獨修改後Omni6例仍整段，故正式CaseFeedback新增有界source-clause text.enum：中文／英文逗號、頓號、分號、冒號、句尾標點及換行分候選，保護小數／日期／時間／千分逗號／常見縮寫／括號／引號及短label:value。只限制逐字證據，不猜codes。>=2不同候選、<=128分句且各符合既有quote上限（Omni160、其他16000）才加enum；否則保留原自由引用schema，不截斷作答／丟歷史。多碼、exact occurrence／UTF16驗證保持。

只新增annotation輸出粒度及格式文字壓縮，教授完整TeachingInstructions／Raw／Studio／四profile／抽樣／schema欄位與數量上限不變。新正式A/C/D版本professor-four-phase-20261119-v4、B為professor-four-phase-20261119-b-v6；舊資料不重寫，舊失敗不可冒用新版retry，需新回合。現有粗標註不在UI猜分配，需重新提交才得到新粒度。模型仍有過度編碼及漏標，不能稱臨床正確。

最終433/433隔離DB及036→039指紋升級通過、schema刪；Vue331、標註Chrome8與標準VS含Vue通過，390深色已檢視，靜態審查無可行動問題。實際合成Omni6／Llama2均完整JSON、無整段跨多事實quote，仍有錯碼；最終B label:value例只標一段且多碼，不隱瞞覆蓋／語意限制。唯一7173正常bin/Debug PID41924／qwen25-omni，版本與bytes已核對（A6284/B7717/C6497/D6219），bundle仍index-D7wy7XLq.js、/courses200／匿名AI401、舊埠無listener。重啟清Raw，正式歷史保留。無Migration／正式資料修改，沒有重建B課程；NU1900／chunk為原提示，未提交推送。

## 2026-11-18 等待教授移至編輯器下方／輪播指示器／完成連結

依使用者最新澄清，AiReplyWaiting放在textarea及字數下方，Raw／四階段一致；原i/N可見計數改Bootstrap風格短橫carousel indicators，當前提示高亮，不引入套件。保留暫停／下一則／減少動態／非模型即時進度揭露，指示器是提示輪播位置而非完成百分比。

真正成功回覆才在原位置出「查看最新回饋／回覆」連結，正式回合連到本次requestId配對assistant，點選先恢復該輪再focus及smooth scroll，reduced-motion用auto，保留草稿；Raw用session＋index錨點。失敗／新request／切mode或session／restart／生命週期invalidate清完成狀態；restart不假裝模型生成。僅頁面state，不改API／DB／Prompt／模型。Vue全317、Chrome全36與Vite通過，手機深色已檢視，靜態審查無可行動問題。7173 /courses200供index-D7wy7XLq.js，無後端重啟／Raw清除；原chunk提示非失敗。未跑無關後端測試，未提交推送。

## 2026-11-18 效能速度量尺自動擴展（取代固定上限）

使用者改要儀表刻度依最高速度留約20%餘裕。只效能dialog：本頁已開啟回覆的速度除0.8、向上取50倍數，最低200，最高刻度只增不減以便比較；例如200→250、210→300、320→400，320填80%。重新整理回200，僅頁面numeric ref、不寫storage／DB；未量測／無效仍不顯示，不改真實數值或量測。新增utils/performanceSpeedScale.js共用頁面刻度，動態五刻度與讀屏上限同步，移除固定200溢位提示。Vue相關80、Chrome淺深色桌面／390量尺／持續比較／刷新及原dialog8、Vite通過，已檢視手機深色。7173供index-DaOp2Jec.js、頁面200，無重啟／Raw清除；原chunk警告非失敗。無後端／模型／DB變更，未提交推送。

## 2026-11-18 效能dialog生成速度刻度

只在ChatPerformanceDialog「生成速度」下加固定0–200 tok/s量尺，0／50／100／150／200刻度，128.41填64.205%；數值照實保留。超過200只讓條形滿格並提示超出，缺值／未量測／無效數值不顯示量尺，量測0仍顯示。採role=meter與實際速度aria文字，刻度固定不當成模型容量或品質上限。只前端，既有選模／效能量測／DB／payload不變。相關Vue75、桌面淺色／390深色量尺與原請求dialog Chrome6及Vite通過，已檢視手機深色；7173供index-BHmRCc5y.js、頁面200，沒有重啟或Raw清除。原chunk提示非失敗；無後端改動故不跑後端／DB，未提交推送。

## 2026-11-18 輪次選單移除模型文字

依使用者截圖意見，回饋輪次／草稿sidebar移除長model tag，只留輪次、原始／修改、提交狀態與時間。AI回覆／訊息詳情及效能dialog、輸入區選模與DB model_name保持。只前端一行，既有模型對應測試更新，不改API／授權／模型／DB。Vue相關56、Chrome既有師生桌面／390選模及輪次6與Vite成功，7173供index-COGjXA3f.js，沒有重啟，Raw暫存不清除。原chunk警告非失敗；未跑後端（無變更）、未提交推送。

## 2026-11-18 師生每次提交選一個模型（現行）

使用者確認每次只送一個模型。課程教師／TA／實際修課學生在輸入區「本次回覆模型」下拉選既有四profile：IAN02 Llama3.1／Qwen3、Taipei Breeze／Qwen2.5 Omni；未選沿環境預設，不改全域或他人設定。保留原白名單、各profile相容性／抽樣／容量與既有rate limit。學生視角預覽、未啟用、封存課程及教師查他人紀錄仍不能傳送或選模；學生選模不取得教師請求封包／安全診斷權限。

正式回合沿既有model_name記錄user／assistant實際模型，歷史標籤不隨下拉變動；retry沿原模型／提示，換模型是新requestId。完成時比較起始／當前Practice屬性，升降權不能混入正式／教學練習歷程。Raw新增選用ModelProfile於單次Send，同一LangChain記憶可跨模型，切換保留草稿／成功對話，不再因選模清空；每一成功pair的model tag及量測只存process memory，失敗不入buffer。既有RawCreate預設choice相容保留；省略Send選模沿session預設或環境設定。清除／刷新／閒置逾時生命週期不變，Raw無app system／DB／正式統計。

完整隔離DB411/411與036→039升級／指紋通過、schema刪；Vue301、Chrome34（教師／學生各1440／390及原流程）、標準VS含Vue通過，手機學生畫面已檢視；靜態審查無可行動問題。原NU1900／chunk提示非失敗。健康檢查兩台online且四模型tag可用（Breeze省略tag等同latest）；本輪不重新做生成品質評估。唯一7173正常bin/Debug PID46904／qwen25-omni、bundle index-CjJH7E-c.js、課程200／匿名AI401，舊埠無listener；重啟清Raw、正式歷史保留。無Migration、未改正式資料／模型設定、未提交推送。詳docs/ollama/model-selection.md；已刪B課程不重建。

## 2026-11-18 明確授權永久刪除個案分析課程 B

使用者已明確確認例外永久刪除「個案分析課程 B」及相關成績、作業、教材與分組，保留A；非刪除B疾病病程功能。目標f1e66c4e-7e87-4ca6-a46d-7431ac89e11c／LEARN-101-246／115-1原為archived，已永久刪除。A（897f8770-8a65-49d7-9cac-904eb00dbe53）及其他課程保留。

一次性維護交易先回滾預演，按實際FK關聯限定B子資料，處理既有deferred current_revision FK，不停用約束或trigger。正式提交前53張表其餘資料指紋一致、無跨課共用刪除範圍；保留所有帳號及稽核，新增course.permanently_deleted系統稽核（不冒用教師）。含63筆course_grade_scores、48筆grades、4份assignments、4份report_assignments、48份submissions、15份report_submissions、3份教材、3組及相關紀錄。一般課程安全刪除規則不變，沒有開放UI永久刪除有歷史課程。

只有資料維護／文件更新，無Migration／程式／模型／7173重啟。沒有讀出或存檔學生答案／檔案；忽略的一次性腳本只含ID及SQL，未提交推送。後續不要重新執行任何重建B的demo。

## 2026-11-17 教師選模、B長文評語與Omni協定修正（現行）

教師／本課授權TA可從「本次聊天模型」下拉選四個既有profile，預設沿環境設定；只影響本人，學生／學生POV不能指定。正式新回合保留草稿與歷史，用新requestId比較模型；重試仍用原實際模型及提示版本。user／assistant沿既有model_name保存實際tag，每輪顯示；沒有Migration，不宣稱保存主機、模型digest或完整參數快照。Raw選模需確認並清空舊暫存，session只留設定快照，送出重新授權，不入DB／正式統計。

Omni短Raw也循環，故不是只有B或長文。合成對照：原api/chat達512tokens／length、重複14次；單加repeat_penalty仍循環。僅Omni改ConversationTransport=qwen-chatml-generate，共用HTTP服務送api/generate、raw=true與明確Qwen角色分隔；Raw只含user／assistant，無應用System Prompt，完整LangChain多輪仍在。其他三profile／抽樣／遠端Modelfile不改。實際payload彈窗顯示真正prompt及JSON。

B原文>=1000字時，若回饋有機械循環或大量箭頭編碼配對，最多一次feedback-only重整；送本次作答及有效分類參考，不送壞評語／舊稿，保留首輪annotations。再失敗不保存assistant，教師可看安全原因。B提示版本v5、A/C/D仍v3，舊B失敗不可冒用新版重試，需新提交；舊資料不重寫。兩次呼叫效能合計並標示ProviderCalls=2，正式往返仍1，不是臨床正確性判定。

驗證：完整隔離DB406/406、036→039升級與舊資料指紋保持，測試schema刪除；Vue301/301、桌面／390 Chrome32/32、標準VS含Vue建置通過。合成實際Provider Raw1／Raw2均23tokens／stop、無循環，B2125字prompt4103／response166／stop、完整JSON且無機械重複，不等於教學品質驗收。已修頁籤切換與立即選模競爭及唯讀Raw載入狀態。唯一7173正常bin/Debug PID7332／qwen25-omni，bundle index-CaiDGwMW.js、/courses200、匿名AI401；重啟清Raw、DB歷史保留。保留dirty、未提交推送，其他模型原容量限制保留。細節見docs/ollama/model-selection.md。

## 2026-11-17 聊天頁籤／教師失敗診斷／2125字容量修正（現行）

聊天模式與教師紀錄改tablist/tab/tabpanel，選取底線、桌面平列／手機橫向捲動，左右/Home/End只移焦點、Enter／Space啟用，保留Raw／未存草稿確認。教師／TA本人當次錯誤可看固定診斷碼／說明／HTTP狀態及失敗實際請求dialog；完成後重查課程角色，學生POV／僅修課教授／降權不提供。任意上游本文、inner exception、thinking不傳送／存DB／log；未知明說未知，舊失敗不重建原因。

2125中文被擋根因是UTF8 bytes與token預算混用。CaseChatBudget分離兩限；只有Omni profile bytecap24000、基本CJK估2tokens／字、傳輸預留512，其他profile預設3／16保持原行為及12KB。仍扣輸出、保留8k字限制、不裁字、不加歷史；是估算非精確tokenizer。合成五段2125字預檢／真正Provider通過、原文完整2messages、prompt4031／response567／stop；Chrome也驗前端確實送AJAX。無真實病例進測試。

Vue288、Chrome30、完整隔離DB394與036→039指紋升級通過、schema清除，靜態審查無可行動問題；標準VS含Vue成功。唯一7173正常bin/Debug PID36752／qwen25-omni，部署24k／2／512及bundle index-5twnEPzG.js核對、/courses200／匿名AI401、舊埠無listener。無Migration，重啟清Raw，正式歷史保留。NU1900／chunk提示非失敗，未提交推送。

使用者另回報真實長文重複評語；僅查metadata：prompt4015／response1762／stop、feedback600字／有效ann5，非16K硬上限錯誤，合法JSON不表示品質通過。沒有讀出／重送其原文或存到測試文件。B細碼／混合時點及重複仍有問題，未擅自新增分段分析或自動品質判定，後續應另以合成長短文對照驗證。

## 2026-11-17 正式B回饋v4已部署（品質仍有限制）

依使用者要求開始修正，保留完整教授規則，只在正式B追加ABCD／子碼與時點對照，B提醒有問題才修改，schema先annotations後feedback，仍一次api/chat。A/C/D與Studio原規則／v3、Raw及四profile不變。B用professor-four-phase-20261117-b-v4，workflow持久化／retry及本人請求capture版本一致；舊歷史不重寫，舊B失敗不可用新版冒稱重試，需重新開始B自行提交。

真正Provider最終7原例＋4新例均完整JSON，但細碼、舊手術／本次混碼、無據職災及status仍錯，不是教學品質通過。system7704 bytes，原12KB guard不放寬，755中文字可容納；詳docs/ai-tuning/03-evaluation-results.md。禁止把格式測試當語意正確或程式猜碼修評語。

隔離DB385/385、036→039指紋升級通過且schema刪；Chrome請求／標註11/11、標準VS含Vue通過。靜態審查無需修正事項。初受限testhost逾時，已在允許執行環境重跑成功；NU1900弱點來源與原chunk提示非失敗。唯一7173正常bin/Debug PID27984／qwen25-omni，部署Bv4／Av3反射核對，/courses200／匿名AI401、舊埠無listener，bundle index-BOZ0N_8q.js。重啟清Raw，正式歷史保留。無Migration／正式資料修改，文件同步，保留dirty工作，未提交推送。

## 2026-11-17 B分類／回饋診斷（未調校）

使用者觀察B較困難。現行Omni真正Provider＋教授v3合成7短例均完整JSON／stop，輸入2138–2148，仍有B1當另一階段、B3否認已寫病灶、B7b未來目標誤C5、混合A/B概括錯置及重複回饋。細碼與status不可靠，不能視為教學驗收或都歸因截斷，詳docs/ai-tuning/03-evaluation-results.md新紀錄。

本輪診斷／文件，無正式Prompt／profile／payload／版本／DB／Migration修改、無重啟，未使用真實作答。探針成功建置（NU1900弱點來源網路警告）；無程式改動，未重跑全量產品測試。保留dirty工作，未提交推送。

## 2026-11-17 編碼徽章依ABCD配色

依使用者要求，共用PhaseAnnotatedAnswer的行內編碼改用A藍／B綠／C紫／D橘的分類底色白字；同片段跨phase多碼各自著色，保留共同tooltip觸發與原文。沿既有category palette，淺色與底線色相同，深色用同色系深底維持白字對比（底線仍較亮）。底線切換／分類metadata不變。

先擴充既有測試確認缺少逐碼phase、2項失敗，再修正；相關Vue49/49、Chrome桌面／390淺深色6/6與Vite通過，已檢視390深色合成截圖。只前端，未重啟7173／改模型／DB；現供index-BOZ0N_8q.js。文件同步，原chunk警告保留，未提交推送。

## 2026-11-17 輸入容量診斷（未改設定）

使用者懷疑Taipei截斷Prompt。11次直接合成容量探針＋1次現行Provider合成Stage：Omni在請求16384下實收10079 prompt tokens並找回首／中／尾key；超量時Taipei兩模型及IAN02 Llama3皆回報約8192並丟失前文key，非Taipei獨有固定4096上限。現行Stage合成2375輸入tokens／stop仍有錯碼，分類失準不能全歸因容量。不同tokenizer不可按相同bytes直接比較；未取得host log，不宣稱已定位runner根因。詳docs/ollama/context-size-check.md。

本輪只診斷／文件，四profile、正式Prompt、Raw及Stage策略未改，未用真實作答／寫DB。7173核對仍PID18048／qwen25-omni、/courses200，未重啟；無build／全回歸（無程式改動），保留dirty工作，未提交推送。文件同步亦記history。

## 2026-11-17 等待訊息改處理流程示意

依使用者要求，Stage等待顯示「AI 助教處理中…」，逐字輪播接收作答→閱讀段落→分類→原文標註→底線／徽章著色資料→回饋；label改作答處理流程，明示非模型即時進度。Raw使用訊息送出／聊天前文／等候回覆的獨立流程，不宣稱分組／分類。僅前端copy，原暫停／下一則／reduced-motion與清理保留；不新增真正stream或修改payload。

相關Vue46、桌面Raw／390深色Stage Chrome2及Vite通過，已檢視手機；既有7173無重啟，/courses200供index-DudL5rjP.js，Omni模型／預算不變。原505kB chunk警告仍非失敗；文件／合成截圖同步，保留dirty工作，未提交推送。

## 2026-11-17 Omni階段回饋截斷修正（現行）

使用者回報B階段失敗，僅查指定時點metadata確認provider_failed（非context_limit），未讀取／複製真實作答；上游失敗本文未保存，無法還原該封包。另以全新合成長文重現／修正。Omni Raw仍512，正式CaseFeedback另用CaseFeedbackMaxTokens4096＋CompactCaseFeedback：feedback600字、8筆標註、引用160字、說明80字。只收斂傳輸schema，不改教授Prompt v3／case原文或原文驗證；其餘模型配置不變。獨立sampling複本避免污染Raw，budget按實際Stage輸出預算計。

所有正式Case回覆done_reason=length會明確報輸出上限，不保存半份assistant；資料庫仍沿provider_failed，無Migration。保留原user，same-ID retry可成功，舊失敗作答model／prompt未變仍可重試。後端隔離DB383/383與039升級指紋通過、schema清除；合成長文用實際Provider約7.8s完整JSON／stop，Raw2輪與短Stage亦成功，但模型仍過度分類，不是教學品質驗收。

標準VS含Vue通過；唯一7173正常bin/Debug PID18048，profile=qwen25-omni及Raw512／Stage4096已核對，/courses200／匿名AI401，舊埠無listener。重啟清Raw，正式歷史保留；無正式資料寫入或自動重送使用者作答。文件同步，保留dirty工作，未提交推送。

## 2026-11-17 Taipei Qwen2.5 Omni（現行）

依使用者指定模型，7173與預設Profile現qwen25-omni，Taipei192.168.1.195:11434／rockn/Qwen2.5-Omni-7B-Q4_K_M:latest；新增獨立profile與VS https-Taipei-Qwen25Omni（同7173），原Breeze／IAN02 Llama3／Qwen3設定原樣保留。ProfileNames集中於OllamaOptions，runtime及各測試工具沿同白名單。

實查Ollama0.40.11、模型存在（family qwen2vl／Q4_K_M），模板只有System＋Prompt。新profile合併單system、不重申legacy assessment user要求；保留共用抽樣與16384 context，但用模型原生512輸出上限。初用4096使Raw首回覆過長、次輪budget拒絕；512下2Raw＋簡短Stage JSON成功（約4.1／3.8／2.0s），較長B例仍在512截斷JSON且複述／重複，未通過教學品質驗收，沒有放寬驗證或修補回覆。

後端326通過／54外部DB條件略過（含新profile5個封包回歸），evaluation helper與標準VS含Vue成功；唯一7173正常bin/Debug PID24724、命令列／部署profile與model精確核對，/courses200／匿名AI401，舊埠無listener。無Migration／正式資料改動；重啟清Raw、Stage保留。前端仍index-CunPqfQQ.js。文件同步、保留所有dirty工作，未提交推送。

## 2026-11-17 等待時逐字輪播請求重點

依使用者要求，等待泡泡改為串流風格的逐字提示／游標，輪播公開教學要求摘要（目前階段、分類、原文引用、證據限制、修改方向及該階段API目錄碼）。明示是要求摘要，不是實際生成內容／進度，不讀私有prompt、requestInspection、學生作答或模型thinking。Raw使用獨立無教學提示詞／暫存上下文提示。可暫停與下一則，reduced-motion完整靜態顯示、無自動輪播；完成／錯誤／切模式／卸載清計時器。

新AiReplyWaiting.vue及caseChatRequestGuide.js由CaseAnalysisChat共用；原messages／payload／API／DB／Prompt／模型設定不改。Vue285/285、Chrome26/26及Vite通過，已檢視桌面Raw／390深色Stage；Vite有505.2kB單chunk提示，非失敗，未擴大重構。既有7173 PID34716仍Qwen、無重啟，/courses200供index-CunPqfQQ.js，Raw暫存不因本次部署清除。文件／合成截圖同步，保留既有dirty工作，未提交推送。

## 2026-11-17 切換IAN02 Qwen3（現行）

依使用者要求比較早期Qwen，appsettings預設Profile現qwen（IAN02 qwen3:8b）；三份profile內容原樣保留，新增VS選項https-IAN02-Qwen3，同樣只用7173。Llama3／Breeze選項仍在，沒有自動fallback或採用Breeze實驗提示。

IAN02version0.40.16／tags與2輪Raw＋1Stage實測成功；初輪Raw約51.2s、次輪約4.5s、Stage約46.5s（累計約102.2s）。另1則合成B病程例約71.1s，1筆有效引用、codes B1b/B1c，影像／手術未標註且feedback有要求未提供細節，不能判定教學品質通過。所有實測無DB／真實作答。

相關封包13及標準VS含Vue通過；唯一7173正常bin/Debug PID34716，命令列／部署設定profile=qwen，/courses200／匿名AI401、舊埠無listener。Raw重啟清除，正式歷史保留；建議新開階段對話。無Migration或推論參數變更，文件同步、保留dirty工作，未提交推送。

## 2026-11-17 使用者確認切回Llama3（現行）

使用者已選「切回Llama3，保留Breeze比較」。appsettings預設Profile現llama3，三份profile及兩個VS7173選項不改；四種Breeze實驗均未上線。切換前一度IAN02短名稱解析失敗，DNS／本機名稱查詢解析ian02.local且IPv4可達後，原BaseUrl的version／tags與合成2Raw＋1Stage皆成功，未改成固定IP或調整模型設定。

標準VS含Vue建置通過；唯一7173正常bin/Debug PID36892，命令列明確profile=llama3、部署設定同值，/courses200／匿名AI401、舊埠無listener。Raw暫存因重啟清除，Stage歷史保留；建議新開階段對話，分類仍需教師核對。無DB／Migration，文件同步、保留dirty工作，未提交推送。後續仍重查實際環境。

## 2026-11-17 Breeze分類不穩定（待模型選擇）

已重現Breeze複述規則、引用不是學生原文及錯選分類；實際請求有完整43碼／目前phase／schema，前端沒有漏送。合成3例原版＋4種暫時包裝共15次，均不足以採用，沒有改正式提示或放寬驗證。Llama3後續HTTP比較3例可解析，純B較佳但混合例仍過度分類；兩者皆未通過教學品質驗收。完整證據見docs/ai-tuning/03-evaluation-results.md。

本輪僅診斷及文件，未改正式程式／設定／DB或重啟；目前仍Breeze PID17972。已詢問使用者是否切回Llama3並保留Breeze比較，未收到指示前維持現況。所有試驗資料合成、只留本機忽略結果，沒有讀取真實學生答案。保留先前dirty工作，未提交推送。

## 2026-11-17 Taipei恢復後切回Breeze

依使用者要求先確認服務才切換：Taipei192.168.1.195:11434的version／tags成功（Ollama0.40.11、Breeze模型存在），既有Provider合成2輪Raw＋1輪結構化Stage均成功（首次合計約4.3秒）。切換後另以明確current-stage overload再驗3筆成功；無DB寫入／真實作答，僅傳輸與格式驗證，不是臨床品質驗收。Local／Process／User／Machine無相關三鍵覆寫。

appsettings預設Profile現breeze；Configuration/Ollama三份profile與VS兩個7173選項完全保留，沒有自動failover。相關封包13項及標準VS含Vue通過；唯一7173正常bin/Debug PID17972，命令列明確profile=breeze，/courses200、匿名AI401、舊埠無listener。重啟清Raw暫存，Stage DB歷程保留；建議切模型後新開階段對話。測試helper改用明確stage overload。文件同步、dirty工作保留，未提交推送；後續仍重查現況。

## 2026-11-17 C2雙語顯示名稱

C2共用Label改「Muscle Power（肌力與相關動作檢查）」，圖例／tooltip／徽章說明沿API目錄自動更新，code仍C2。為維持既有prompt長度預算，目錄新增JsonIgnore的選用PromptLabel，C2模型用既有精簡名稱、規則及payload文字保持；不改三profile／v3。相關後端19及標準VS含Vue通過，已查建置DLL確有新Label。唯一7173正常bin/Debug PID39792、/courses200，舊埠無listener。重啟清Raw暫存，正式歷史不改；無DB／Migration，保留dirty工作，未提交推送。

## 2026-11-17 底線／編碼徽章切換

使用者澄清邊界是B1／B2等同色編碼，非標點，並確認兩模式可切換。共享PhaseAnnotatedAnswer預設底線；不同相鄰codes交界各縮3px，形成6px間隙，相同codes仍連續。徽章模式在有效片段末端顯示綠底白字code（多碼同徽章），無底線，支援hover／鍵盤／touch說明與Escape。課內聊天／教師查閱及Studio沿用元件；本頁切輪次／版本保留模式，無storage或DB。原文／分類metadata／授權不變。

Vue280/280、Chrome26/26及Vite通過，已檢視1440淺色與390深色合成畫面。7173無重啟，/courses200供index-DD-5sG5c.js；無後端／Migration／模型變更，原Raw記憶不清除。UI／規格／歷程及合成截圖同步，保留dirty工作，未提交推送。

## 2026-11-17 原文統一分類底線（現行）

使用者確認移除原文黃底／黃字；全部phase（含目前階段）統一分類色底線，多分類疊線，文字繼承原色。只有分類標題保留目前階段強調；已辨識碼色底白字、選取細外框、tooltip不變，階段核對文案同步。相關Vue56、桌面／手機淺深色Chrome8與Vite通過，已檢視390深色。既有7173無重啟，/courses200供index-CGkt_bT-.js；無後端／DB／模型變更，保留dirty工作，未提交推送。

## 2026-11-17 深色模式相符分類黃字

依使用者要求，深色模式目前階段相符原文與分類標題改#ffe066黃字、透明底；淺色保持黃底深字。跨phase底線恢復繼承深色亮色，已辨識分類按鈕仍分類深色底白字。相關Vue12、桌面／手機淺深色Chrome8及Vite通過，已檢視390深色。7173供index-BsBZnsWa.js、/courses200，無重啟／後端／DB／模型變更；保留dirty工作，未提交推送。

## 2026-11-17 回饋輪次最新優先

回饋sidebar改為新到舊，原輪次編號與內部時間序保留；預設仍選最新，教師查閱同規則。Vue40、桌面／手機Chrome2及Vite通過；7173頁面200供index-CDgavGfJ.js，無重啟／後端／DB變更。既有dirty工作保留，未提交推送。

## 2026-11-17 AI回覆等待泡泡

課內Raw／四階段send與retry等待時，在右側回覆區以既有教授SVG及assistant泡泡顯示轉圈與「AI 助教正在回覆…」，不再同時顯示尚無訊息。成功／失敗／模式切換依busy清除，不加入messages／DB／模型context；role=status及減少動態偏好停用旋轉。Vue相關40、Chrome桌面Raw／390深色Stage兩項與Vite通過；7173頁面200供index-DY5UQN2s.js，無重啟／後端修改。保留既有dirty工作，未提交推送。

## 2026-11-17 階段獨立作答與請求入口

四階段每輪只傳目前phase system＋本次user，歷史留DB供查閱／diff／統計；workflow與provider均排除舊user／assistant，Raw LangChain多輪不變。Prompt v3、三profile與抽樣未改，失敗原文仍可重試。Stage 413提示縮短本次作答，不建議靠重開清歷史增加容量。

教師／TA本人新回覆旁「查看 Ollama 請求」直接開實際payload，效能入口保留；學生／預覽／他人紀錄不提供，舊回覆／刷新後不重建。隔離DB375/375（含8輪長歷史與失敗retry）、Vue275、Chrome22＋更新fixture後請求4及標準VS含Vue通過，schema已刪。唯一7173正常bin/Debug PID12164、/courses200、index-CDZEaQS1.js，舊埠無listener。無Migration／public寫入／實際LLM推論；重啟清Raw暫存，保留dirty工作，未提交推送。後續仍重查現況。

## 2026-11-17 分類圖例簡化

移除作答下方重複的「分類圖例／A–D」總列與外層收合，直接顯示四個可獨立展開／收合的分類。保留已辨識分類底色白字、目前階段黃色、原文強調與提示。相關Vue12、Chrome22（桌面／手機、淺深色）及Vite通過，已檢視390深色畫面。7173回應200並供應index-B7VvPu6H.js；僅更新前端，未重啟／改模型／DB，保留既有未提交工作。

## 2026-11-17 已提及分類圖例底色

依使用者要求，作答有效標註中已辨識的分類按鈕用該phase深色底＋白字，淺深主題一致；未提及維持中性，黃色原文／目前phase圖例不變。子碼會連同父類顯示（A2a→A2），父類點選可強調已標註子碼，不能由父碼反推未標註細項。以有效exact-text標註為依據，不讀字面關鍵字假造分類或宣稱答對。

相關Vue12、Chrome1440／390淺深色4及Vite通過，已檢視桌面；7173只更新前端bundle index-KY1YZEZ9.js，無重啟／後端／DB／模型修改。保留既有未提交工作。

## 2026-11-17 效能dialog實際Ollama請求

使用者要求不只讀程式，直接在統計dialog看建構請求。已新增統計／Ollama請求分頁，顯示實際transport payload、可讀訊息／format／options及複製單次HTTP body；多次明示payload陣列。僅有效課程teacher／TA本人新send/retry/Raw有選用requestInspection，完成後重查角色；平台教授在該課僅學生也無權，學生視角／學生／查閱他人紀錄不提供。舊紀錄無擷取，不依目前設定重建。

擷取只在HTTP scope＋Vue頁面map，Stage按replyTo／requestId、Raw按session＋assistant位置綁定；模式／帳號／權限／Raw清除／失效／離開清掉。無DB／storage／log／diagnostics，Raw仍無appsystem／持久化／統計；不含conversation response body／thinking／URL憑證／headers。沒有Migration或profile變更。

後端318＋53條件略過，授權隔離DB完整371/371、Vue273、Chrome22、標準VS含Vue成功，獨立review無程式／安全問題；schema已刪。本輪模型用HTTP mock，未實呼叫LLM、不作教學品質聲明。唯一7173正常bin/Debug PID43760、/courses200、bundle index-CFfvnS5W.js，匿名AI401，舊埠無listener。完整docs/ollama/request-dialog.md；保留工作未提交推送，後續仍核對環境。

## 2026-11-16 目前階段黃色標示

依使用者要求，目前階段相符原文與圖例統一明確黃色#ffe066＋深色字#332a00，取代各phase低透明度底色；篩選淡化仍用不透明淡黃，深色模式同樣可讀。其他phase底線保留，混合碼在黃色上改用較深底線以維持對比。相關Vue10、Chrome桌面／手機淺深色4與Vite通過，已檢視390深色；既有7173無重啟、/courses200供index-DSmCZuoZ.js。無後端／模型／DB變更，既有dirty工作保留。

## 2026-11-16 目前階段與分類核對

使用者截圖B內A被分類但AI只稱讚；修正為stage-aware Provider明傳currentStage/currentPhase/label，prompt v3前置目前階段並要求指出主要錯置。無病例只限制事實核實，不抹除可辨識的分類錯置。Studio共享方法、保留schema。三profile／Raw／DB keys不改，無Migration。

UI明傳stage：同階段淡色背景（B綠）、他階段彩色底線，合法同段多碼可兼有。AI回饋區另列明「階段核對（依AI分類標註）」及系統來源，原AI文字／舊metadata不可改寫；未標記不等於缺漏，必要背景保留。Vue265、一般後端312/50條件略過、隔離DB362/362、Chrome17、標準VS含Vue通過，review無程式blocker；group_test已清。

實際IAN02合成3例：新輸入能讓模型提到目前／錯置，但仍有錯列子碼、不實時序問題，混合例最終未取得有效回覆（2/3格式成功）；不得宣稱教學品質驗收通過。完整docs/ai-tuning/02、03、06已補結果／截圖。唯一7173正常bin/Debug PID42896、/courses200、index-CQCWQczi.js，維持llama3，舊埠無listener。保留dirty工作，未提交推送；後續仍重查程序。

## 2026-11-16 四階段ABCD顯示名稱

依使用者要求，AnalysisStageCatalog及Vue questionStages顯示名統一A 病前功能／B 疾病病程／C 功能評估結果／D 心理社會條件。課內模式、下一階段、教師查閱／統計、案例維護及作答相關選單沿共用標籤；案例學習頁移除重複圈號數字。內部stage key、DB、Prompt及Raw不改。

Vue256、相關後端24、Chrome聊天13、標準VS含Vue成功。唯一7173保持IAN02 llama3，正常bin/Debug PID44276、/courses200、index-B6vVQs2p.js；舊埠無listener。既有dirty工作保留，未提交推送。

## 2026-11-16 IAN02／Taipei雙模型切換

使用者回報Taipei模型不可用，授權切回IAN02且保留兩份設定。appsettings預設Profile現為llama3，刪除基礎檔重複Breeze端點／模型；Configuration/Ollama三份profile完全保留原樣。Visual Studio新增https-IAN02-Llama3、https-Taipei-Breeze兩個互斥啟動選項，同用7173；原https也只綁7173，不同時開另一埠。Local無Ollama覆寫、Process/User/Machine無相關三鍵覆寫已核對。

IAN02:11434實查Ollama0.40.16、llama3.1:8b存在；三profile封包9/9、標準VS含Vue成功，實際IAN02合成2Raw＋1Stage／效能及JSON成功，無DB作答／成績寫入。模型教學品質未重跑，不將舊Breeze結果套到Llama。唯一7173正常bin/Debug PID31760、/courses200；兩份設定及切換操作見docs/ollama/README.md。重啟清除Raw暫存，Stage歷程保留，改模型建議新對話。未提交推送，保留既有dirty工作。

## 2026-11-16 教授方法與原文標註交付

已讀兩份任務及四份DOCX（含07流程註解），共享43碼目錄與professor-four-phase-20261116-v2方法，課內聊天／既有Studio均接上。四階段不變；Raw、正式成績／授權不改。新增唯讀原文底線、四phase圖例、hover／focus／touch tooltip、多碼／重疊與原文版次綁定。AI內部採精確text＋occurrence，server轉UTF-16，無效引用拒絕；公開content純回饋及原範圍metadata相容。

Public039已交易套用；舊038／037聊天、名冊及成績升級指紋保持，舊annotations NULL，metadata不可變。最終Vue256、後端310＋49條件略過，隔離DB完整359/359、Chrome20、標準VS含Vue建置成功；測試schema已刪。唯一7173正常bin/Debug PID33528、/courses200、bundle index-m5Icu7gl.js，匿名AI401，其他舊埠無listener；每次仍重查。

實際Breeze四階段合成測試已執行：先抓到照抄JSON示例、索引失敗，修正後最終12/12格式成功、9筆引用接受／22筆拒絕。**模型臨床教學品質未通過**（錯誤初始GCS、捏造遺漏、修訂判斷等）；不能以程式測試代替教授驗收。課內聊天無獨立可信案例來源，只能條件式引導；Studio沿既有caseFacts。六份[交付文件](../docs/ai-tuning/01-professor-rubric.md)、[逐項失敗與結果](../docs/ai-tuning/03-evaluation-results.md)及[UI](../docs/ai-tuning/06-annotation-ui.md)齊備。仍需教授確認少數編碼邊界及可信案例版本，不啟動新模組，保留所有既有未提交工作，未提交推送。

## 2026-11-16 練習模式驗證提醒

CaseAnalysisChat教師／助教教學練習提示已追加「各階段系統目前為 AI 提供，尚未經過專業調教與驗證。」僅文案修改，不改角色或統計規則。

## 2026-11-16 AI助教泡泡與教授SVG

依使用者要求，課內Raw／四階段／教師查閱的assistant回覆採青綠淡底、非對稱圓角泡泡，標題旁加入原創TutorAvatar inline SVG（眼鏡教授、書本、腦部徽記），沿用theme變數；僅裝飾且保留AI標示。Vue241與Chrome8流程、Vite通過，已檢視390px畫面。7173無需重啟，/courses200已提供index-DFncjnAJ.js；無後端／DB變更，既有未提交工作保留。

## 2026-11-16 回饋輪次與效能彈窗

已完成學生左側選回饋輪次／右側作答與AI配對、明確原文修訂與修改次數、任兩版學生輸入diff、逐回覆效能native dialog。使用者確認diff是學生原文；System Prompt不改。含未提交草稿確認、手動下一階段，沒有自動過關／成績。Raw效能只留暫存、不入LLM上下文或正式統計。舊metric NULL不補造，AvailableFields區別未提供與量測0。

Public038已交易套用，037舊聊天／成績升級指紋保持，revision parent與metadata不可覆寫且雙重授權。Vue241、真實DB330/330（一般283／47條件略過）、Chrome15、標準VS含Vue通過；Ollama合成2Raw+1Stage與量測確認通過。唯一7173正常bin/Debug PID26108、新bundle index-s9KPMSBt.js、/courses200，其他舊埠無listener。完整 [交付](../docs/feedback-rounds.md)。保留既有未提交變更，未提交推送；後續仍重查程序。

## 2026-11-16 個案分析五模式交付

使用者新任務要求擴充AI；Raw LangChain暫存＋四階段DB對話、去重重試、客觀統計／教師查閱已完成，無評分／過關。Public037已交易套用，兩門既有個案課啟用、115上等義轉115-1，IDs／名冊／作答／成績保留並audit；沒有平行課或假聊天。完整 [交付與工具](../docs/case-analysis-chat.md)。

Raw固定ConversationBufferMemory，不走舊40則SessionStore／Summary。成功pair才入記憶，清除／expiry取消inflight，20m閒置、每人3／全站200；刷新新ID、pagehide best-effort，429可明確確認清本人所有暫存。完成前重查授權。Stage user先存，AI保存配對才計往返，lease／attempt防晚回覆與重複。教師practice排除。三profile不改；透明ConversationAsync無appsystem／診斷，同sampling。模型本身有System，不可聲稱所有基礎設施不留資料。

Vue208、完整DB後端325/325（一般280／45條件略過）、Chrome12流程、標準VS含Vue成功；舊036升級／成績指紋與demo重跑通過，隔離schema已清理。實際Ollama合成2Raw+1Stage成功（無DB、內容不輸出）。唯一7173正常bin/Debug PID27380、頁面200、index-nrJjhDuj.js、11組API及匿名401確認，其他舊埠無listener。後續仍重查；未提交推送，正式案例／規準／PHI治理與模型品質仍待客戶。

## 2026-11-16 當學期依系統日期

最終Vue188、後端266通過／35條件式略過；另21項學期DB測試於授權隔離schema通過且已清理；Chrome4流程與標準VS含Vue建置成功。7173已更新正常bin/Debug PID21464，/courses200、新bundle index-ozAiTLef.js，未登入calendar401；其他既有舊埠無listener。無Migration／正式資料寫入／提交推送，後續仍重查執行狀態。

使用者已回答待確認項：改依系統當年日期，目的只是預設收起過往學期。現行`CurrentTerm=null`表示自動判定，取台灣UTC+8日期轉民國學年度，預設8月1日起上學期、2月1日起下學期（月份可設定）；暑修保留手動查詢，必要時仍可用明確CurrentTerm覆寫。這項取代11/13「未指定、不可依日期」的待辦。不改課程status、不刪舊課、不調整授權與歷史成績。若本學期無課但有歷年課，空狀態引導切換篩選，不誤稱未修課。

## 2026-11-13 CSMU UI／UX 與學生帳號

標準VS MSBuild（含Vue）已成功，唯一7173更新為正常bin/Debug PID31956，/courses200、CSMU title、新bundle與calendar／term API確認；5097／5107／5173／5180無listener。public完整36份Migration，最新036；後續仍重查執行狀態。

完成學生管理標籤／誤導進度移除、單元統計精簡、原始附件檔名與下載、影片專屬後端計時、分享登入返回、明確當學期設定與學年／學期篩選、小組組長更換保留成員加入紀錄、檔案繳交作業命名與CSMU品牌。`AcademicCalendar:CurrentTerm` 目前 null，已詢問使用者但未獲指定，不可自行以日期或最新課程推算。既有靜態門檻採正式點閱確認，舊達標／開始依據保留。

使用者續指示學生Email也改為csmu.edu.tw：public已交易更新19個可明確識別的純學生登入帳號，稽核0待改、再跑0更新；ID／密碼／角色／歷程保留，教師／TA／管理員不改。工具具衝突全交易拒絕、preview／apply／audit。新示範學生也採此網域。沒有新Migration，001–036隔離套用及30項DB整合通過，另Email衝突／密碼保留檢查通過；Vue187、Chrome9流程通過。交付與後續環境核對見 [本次交付](../docs/ux-corrections-2026-11-13.md)。保留本來未提交checkbox修正，未提交／推送Git，不延伸AI或個案功能。

## 2026-11-13 全站選項控制項對齊

統一12個Vue檔案、21處checkbox／radio宣告的choice-label＋choice-text，原生控制項固定18px、文字在右且多行首行對齊、整列可點、手機44px點擊列及鍵盤focus。修正全寬文字輸入CSS誤套checkbox（實測1034px）根因，移除互相衝突display:block；同分意願radio補原生同組name支援方向鍵。舊MVC思考開關同步樣板／CSS可存取性。Vue165/165、7個Chrome流程及.NET隔離build通過，既有7173提供新bundle，未新增埠／Migration／資料變更，未提交Git。

## 2026-11-13 展示評語呈現整理

已按使用者要求清理 public 的固定 Codex／展示批改前後綴、PDF 檔名及互評／意願標籤，共 419 列（線上評語125、PDF72、互評216、意願6），只處理有原種子事件證據者。分數、公開值／時間、評分者、PDF bytes、不可變答案與原始稽核保留；既有交卷快照中的展示尾註未回寫。工具提供 preview／apply／audit，可重入且逐筆記錄修訂雜湊；未來種子已去固定文案。見 [維護方式](../docs/demo-presentation-maintenance.md)。後端234通過／28條件式略過，隔離schema保護測試通過；資料即時供7173讀取，不需Migration／重啟，未提交Git。

## 2026-11-13 成績總覽評量 × 學員

依使用者要求，教師成績總覽由五欄分類摘要改為評量項目列、學員欄的對照表，固定左側評量／滿分及上方學號／姓名。每格原始得分與發布狀態，下方篩選範圍分類平均及全課程暫算／已發布總分，單元／類型／活動篩選沿用。學生畫面、計分及發布 API 不改。Vue 165/165、Chrome 多學員矩陣與師生共 3 流程、Vite 通過；既有 7173 PID 17604 提供新版，未提交 Git。

## 2026-11-13 Portal 每頁筆數

所有首頁資訊面板新增每頁 5／10／20／50 筆選單，預設 5，選單在收合時仍可操作且不觸發展開。換筆數回第一頁；訊息與學生待辦真正送出 page/pageSize，其餘對已載入清單分頁，移除教師討論／最近繳交固定六筆截斷。成績仍是最近 12 筆學習活動內的公開成績摘要、行程仍最多讀取 100 項，完整入口保留。每頁設定本次瀏覽有效，收合偏好仍跨次保存。Vue 164/164、師生 Chrome 2 流程與 Vite 通過。原 7173 已停止，重啟既有 bin/Debug PID 17604，未新增埠／後端／Migration；未提交 Git。

## 2026-11-13 Portal 面板收合

我的首頁資訊面板（跨課訊息、行程、待辦／待批改、成績／討論、課程、最近繳交）使用共用 PortalPanel 原生 details／summary，預設展開、標題／數量常駐，支援鍵盤。localStorage 只保存按帳號與教師／學生視角分開的開關值，儲存受限仍能操作。摘要捷徑及錨點會展開目標。Vue 160/160、師生瀏覽器 2 流程（含 reload／鍵盤／手機）通過，Vite 已更新既有 7173；無後端、Migration 或程序變更，尚未提交 Git。

## 2026-11-13 會議差距落實

個人首頁新增跨課活動流／考試行程，課程側欄新增持久化公告；公告沿用助教 materials 能力。正式考試預設同一成績簿的紙本期中／期末全班登分，原線上考試收合保留。小組 PDF 採選組側欄、進階個別調分／回饋，PDF 成績改為完整度與版本檢查後整班交易發布，單份發布明確拒絕。課程首頁新增本課進度摘要。詳見 [會議後續交付](../docs/meeting-followup-2026-11-13.md)。

Migration 036 新增公告、選填考試時間與分數發布時間 trigger，防止新草稿誤成公開成績事件。歷史發布時間以 updated_at 近似回填；不更動既有分數與發布快照。這項取代下方「公告尚無後端」及「正式考試只用 exams」的舊交接，原線上 exams 資料與流程仍保留。

036 已套用 public。最終 Vue 157/157、後端 231 通過／28 條件式略過，另獨立 schema 真跑 13 項 DB 整合與舊資料升級全過；Chrome 4 個合成 API journey 通過。新版 bin/Debug PID 28360 僅綁 7173，Visual Studio 保持開啟，其他舊埠無 listener；下次仍須重查。尚未提交 Git。

## 2026-11-13 評分項目改等比平均

使用者確認移除課程評分項目權重：各項先換算百分制後等比平均，空白不計、0 分計入。成績簿／分類摘要／個人預覽採同一原則；已發布課程總成績保持原快照，重新發布才套用等比平均與既有全班／個人調分。課程權重 UI 移除；相容 API 欄位固定 1、舊資料權重欄位保留但不參與算法。測驗題目配分與題內評分規準不變。這項取代下方保留課程加權算法的早期記錄。

## 2026-11-13 英文課討論示範

原數學課已由使用者改名「英文課」。該課原 3 串示範提問與 9 則教師／同學／助教回覆已原地改成 do/does、did + 原形及咖啡店禮貌對話；IDs、作者、讚數與關閉狀態保持。新增 Development-only `--english-discussion-demo-preview`、`--english-discussion-demo --course=<id>` 及唯讀 `--english-discussion-demo-audit --course=<id>`；只更新該課確定性 demo IDs，不執行全課程 seed。

## 2026-11-13 我的授課影音標示

授課課程卡片在 YouTube 教材數量大於零時，顯示 Video 圖示及「YouTube 影音教材・N 部」。課程清單／詳情既有 CourseSummary 新增 `youTubeCount`，同一個授權查詢按 course_id 與 resource_type 計數，不額外逐課請求、不改資料庫。重新 F5 才會讓執行中的舊後端提供新增欄位。

## 2026-11-13 UX／導覽整合

登入首頁改為教師／學生個人儀表板，重用真實授權 API；全域側欄與右上帳號選單加入我的首頁（Portal），側欄另有跨課／跨學期我的學習歷程。課內使用課程學習進度，隱藏跨課篩選。教師成績預設固定摘要，支援單元／類型／活動與明細；學生合併為一張我的成績表。小組 PDF 顯示完整指定名冊與未交數，分開成績分配／組員回饋，強調個別最終分數與調整原因。後端 API／Migration／授權與計分沒有修改。

操作、限制、11/15 驗收與驗證見 [UX 整合紀錄](../docs/ux-sweep-2026-11-13.md)。公告、獨立同分調查及獨立正式考試跨成績簿整合尚需後端支持。Demo 成績 audit 通過；討論 audit 因課名已變更而未通過。保留 Visual Studio 執行中的程序，不另開 port；狀態需每次重查。

## 2026-11-12 Visual Studio 自動建置 Vue

一般 Visual Studio Build／F5 與 `dotnet build` 現會先檢查 `ClientApp/package-lock.json`：npm 安裝標記缺少或較舊時執行 `npm ci`，並在每次 Build 執行 Vite，避免 Git 忽略的 `wwwroot/portal` 殘留舊 bundle。`DisableFastUpToDateCheck=true` 防止 Visual Studio 在只改 Vue 時略過整個 MSBuild。Publish 復用同一 `BuildVue` target，只收集一次產物；`SkipFrontendBuild=true` 僅供前端已另行建置驗證的隔離流程。Node/npm 缺少或 Vue 失敗會讓 .NET build 明確失敗。

Visual Studio 隨附的 Node/npm 可能不在 PATH；csproj 現由版本／edition 無關的 `$(MSBuildExtensionsPath)` 探測 `Microsoft\VisualStudio\NodeJs\npm.cmd`，存在時優先使用，並只對 frontend Exec 將同目錄置於 PATH 前端，讓 Vite shim 也能找到 bundled `node.exe`；否則退回 PATH 上的 npm。`NpmExecutable`／`NpmNodeDirectory` 可由 CI 明確覆寫。回歸測試移除 PATH 上的 Node/npm，並以含空白的 Visual Studio NodeJs 路徑重現及防止 9009 與後續 code 1。

行為測試涵蓋乾淨 restore、增量跳過、lockfile 更新、skip、publish 單次 build、失敗傳播、Visual Studio npm fallback 及 Fast Up-to-Date policy。一般 build 與 publish 實測 Vite，publish 計數 1 並含 portal index；Vue 100/100、.NET 214 通過／19 條件式略過。7173 已依使用者要求停止，供 Visual Studio F5 使用；5097／5107／5173／5180 無 listener。CLI／CI 若沒有 Visual Studio bundled npm，仍須依 README 安裝 Node/npm 並加入 PATH。

## 2026-11-12 測驗題目排序圖示

課程測驗／作業共用編輯器的「拖曳、上移、下移」文字控制已改為既有 Lucide `GripVertical`、`ArrowUp`、`ArrowDown` 圖示按鈕；沒有新增 Font Awesome。中文 `aria-label`／tooltip、首題上移與末題下移的停用狀態、拖放與儲存順位均保留。TDD 專項先失敗後通過，完整 Vue 33 檔案 100/100，Vite 與標準 .NET build 通過。最新版 PID 30864 只在 `https://localhost:7173` 運行，`/courses` 回 200 並載入 `index-BnAXc7hJ.js`；5097／5107／5180 無 listener。

## 2026-11-12 分層課程工作區

已依核准設計完成平台 → 課程內容 → 單元工作區 → 活動的導覽。課程首頁即單元總覽；單元 canonical URL 為 `/courses/{courseId}/units/{unitId}`，可建立教材、線上／課後測驗與 PDF 作業並跨類型排序。課程層仍保留正式考試、學員、分組、討論、成績、統計與設定；舊 `section=units` 及未歸類活動保留相容。教材、assignment／quiz、PDF 詳情以持久化 `unitId` 返回單元。

Migration 035 已套用 public：三種一般活動新增 `unit_sort_order` 並依既有建立順序回填；正式 `exams` 移出單元但資料未刪。最終審查另補齊未歸類活動的學生相容入口、單元內完整教材管理、授權助教建立活動、重排共用鎖及 PDF 同單元編輯不覆寫並行排序。前端 99/99、後端 214 通過／19 條件式略過、Vite 與標準 .NET build 通過；登入 E2E 因未提供 `PORTAL_DEMO_PASSWORD` 條件式略過。035 已套用 public。最新版 PID 31080 只在 `https://localhost:7173` 運行，`/courses` 回 200 並載入 `index-B7eGRHUa.js`；5097／5107／5180 無 listener。下次仍需重新核對 listener，不要另開其他 port。設計與執行計畫位於 `docs/superpowers/`。

## 2026-11-12 Demo 學員常見姓名

原 6 位仍名為「教學展示學員 1–6」的既有 Demo 帳號已原地改名為陳怡君、林志明、王美玲、張家豪、李雅婷、黃建宏。User ID、學號 DEMO115003–008、展示 Email、登入憑證、修課、交卷、分組與已發布成績均未改；PDF `report_snapshot.display_name` 已同步，避免評閱頁仍顯示舊名。另兩位本來已有姓名的展示同學未更動。

Development-only 入口為 `--rename-demo-classmates`，可安全重跑；audit 已確認 6 個帳號與 PDF 快照一致且沒有舊名。

## 2026-11-12 Demo 成績已全部發布

使用者明確授權後，所有具 Demo 標記且全員已評分的評量已按「同一作業全班一次發布」交易式發布。線上評量共 14 份、151/151 位學生；PDF 共 12 份、72/72 份繳交；小組快照 55 位成員皆有 published score。既有 `course_grade_scores.published_score` 已同步，發布工具留下作業／報告層級 audit 與 PDF grade event。此次沒有替未繳交者建立假 submission，也沒有略過缺分者；完整度不足會讓整筆交易回滾。

入口為 Development-only `tests/PortalSmoke --publish-demo-grades`，唯讀驗證為 `--publish-demo-grades-audit`。發布後 audit：線上 151/151、成績簿 151/151、PDF 72/72、未發布小組成員 0。下方「0 筆發布」紀錄是發布前歷史狀態，已由本節取代。

## 2026-11-12 單元評量與全班批改工作區

一般線上作業、隨堂／課後測驗及 PDF 作業由課程單元統一進入；教師在單元活動旁可直接選「批改作答／批改 PDF」。原外層「測驗與作業」已改為「正式考試」，使用既有 `exams` 功能承接期中、期末等獨立考試；一般評量建立與舊深層連結仍留在相容收合區，資料未搬移或重建。

線上作業批改改為討論區式雙欄：左側已交卷在上、未交卷在下，右側沿用真正 `TeachingPanel` 批改所選交卷；未交學生顯示題目與唯讀空白卷，不建立 submission、不可評分。Development-only `--submitted-assignment-demo` 已為 Demo 課程 14 份評量補齊 151 組真實帳號交卷與未發布 Codex 評分草稿；第二次執行 0 新增，audit 151/151。沒有發布成績。

前端 89/89、後端 210 通過／19 條件式略過、Vite 與 PortalSmoke build 成功；public migration 001–034 全部已套用。實際 Chrome 驗證單元批改入口、10 人交卷 sidebar、答案／草稿評分及正式考試頁。唯一 7173 為 PID 9788；5097／5107／5180 未啟動，下次仍須重新核對程序。

## 2026-11-12 靜態教材點閱與影片觀看統計

教材教師統計已依媒體分流：影片／YouTube 保留學生累積實際與內容觀看時間；其他靜態教材只顯示正式學生點閱名冊、每人點閱次數、最近點閱、總瀏覽與讚數。Migration 034 新增冪等 `resource_views`；教師、助教、學生視角預覽、封存與跨課不寫入。教材卡的靜態入口顯示「點閱紀錄」，即使格式不支援學習計時也可查看。留言數已與讚按鈕同高度同列對齊。

獨立 `group_test_*` schema 已驗證 001–034 舊資料升級與點閱統計整合並刪除。Vue 86/86、.NET 210 通過／19 條件式略過、Vite build 與 .NET build 通過。034 已套用 public；新版只在 7173 運行，app PID 31860，session／Swagger 200，5097／5107／5180 無 listener。實際 Chrome 已檢視靜態／影片入口、點閱名冊及讚／留言對齊；下次仍須重新核對程序。

## 2026-11-11 課程資源改以單元收納

教材管理已改為依課程單元排列的緊湊條列：圖片使用授權 preview API 延遲載入縮圖，其他格式顯示清楚文件／影音圖示；名稱、原檔名、大小、授課日、上傳日、下載數與摘要整齊排列。教師可就地開啟、下載、查看參與、編輯及移動單元；窄版操作移至下一列。新增檔案與 YouTube 教材必須選擇本課單元，既有未歸類資料仍顯示於相容區。

教材 tag 功能已完整退役：前後端 tag UI、搜尋、API 與 policy 移除，Migration 033 實體刪除 `course_resources.tags`／`tags_version`。獨立 `group_test_*` schema 已驗證 028→033 升級，舊教材內容雜湊與繳交紀錄保持不變，測試 schema 已刪除。後端 209 通過／19 個條件式略過，前端 82/82、.NET 與 Vite production build 通過。033 已套用 public；新版只在 `https://localhost:7173` 運行，session／Swagger 200，5097／5107／5180 無 listener。7173 app PID 32148、父 dotnet PID 14144；下次仍須重新核對，不要另開其他 port。

## 2026-11-11 課程討論區

既有「課程問答」已增量改為雙欄課程討論區：左側列出全部討論串，右側閱讀及回覆，頂部與底部皆可前後篇瀏覽。學生、教師與助教都能發起、回覆及按讚；教師／助教顯示 Moderator badge，並可關閉或重新開放討論。Migration 031–032 已套用 7173 public，保留舊問題、答覆、投票與附件並回填主題；舊版服務重啟前仍可相容寫入。後端 228、前端 78 及建置驗證見歷程。

左側入口原為不醒目的 `＋` 圖示，現改為藍色「＋ 新增討論」文字按鈕；展開後改顯示「取消」。只有可寫的正式課程成員顯示，封存與教授唯讀學生預覽仍隱藏。

6 門 active 示範課程各有 3 個可重跑的示範討論，作者與回覆者使用該課實際教師／助教／學生帳號；每課含按讚及 1 個關閉討論。內容依各課主題區分：個案一三五談事實／證據／資料缺口，個案二四六談方案比較／利害關係人／備案，數學談百分比／平均數／估算，科學談變因／對照組／誤差，兩門測試課分別以校園觀察與學習策略為情境。入口為 `tests/PortalSmoke --discussion-demo`，逐課唯讀巡檢為 `--discussion-demo-audit`，兩者僅允許 Development。2026-11-11 public 核對為 18 串、39 回覆；第二次 seed 新增 0。

## 2026-11-11 示範作業批改狀態

6 門示範課程共 12 份已發布 PDF 作業、72 份正式繳交，皆有 Codex 分數、文字回饋、評分者與評分時間，並保留 `codexDemo` 評分草稿事件；0 筆分數發布。唯讀巡檢入口為 `tests/PortalSmoke --assessed-demo-audit`，不依賴已清除的產檔目錄，也不會發布成績。

## 7173 單一開發環境

使用者指定只保留 `https://localhost:7173`，不得因輸出檔或連接埠占用另開 5097／5107／5180 等站台；必要時可先精確確認並結束 7173 的程序。2026-11-11 已確認 001–032 全部套用、正常 Debug 輸出建置成功，並以只綁定 7173 的 Development 程序啟動新版；session 與 Swagger 皆 200。

清理時發現舊 `.codex-build/course-portal-delivery` 的 5180 程序，已精確終止；整個 `.codex-build`（約 1.76 GB）、`test-results`、`output`、`tmp` 已刪除。現只保留專案 `bin/Debug` 的 7173 程序；不要重建其他埠的預覽環境。

教師／助教在課程首頁標題右側新增課程設定圖示，直接進入同課程 `?section=settings`；學生與唯讀學生預覽不顯示。

`/courses` 的擁有者課程卡片已加入快速管理：所有非封存擁有者卡可修改名稱，草稿另可公開及二次確認刪除；公開不可退回草稿，公開課程不可直接刪除。助教、學生入口與學生預覽不顯示。

## 2026-11-11 課程單元與課程生命週期

Migration 030 已套用 7173 public；現有 6 門有活動課程各建立一個相容單元，教材、測驗、PDF 作業及舊考試均無未歸類資料。課程擁有者可版本化編輯、封存及僅刪除完全空白草稿；教師可管理 `course_units` 與活動歸屬，學生唯讀並沿用原發布／小組 audience。操作、API、設計決策與 Demo 流程見 [課程編輯與教學單元](../docs/course-units.md)。

## 2026-11-11 展示同學平台帳號

既有 8 位「教學展示」學員已原地補成可登入的平台 Member 帳號，具有唯一展示 Email、學號與學生 profile；38 筆修課、48 份 PDF 繳交、分組、互評及批改紀錄仍綁定原 user id。可重跑入口為 `tests/PortalSmoke --activate-demo-classmates`，只在 Development 且提供 `PORTAL_DEMO_PASSWORD` 時執行，不把密碼寫入持久文件。

## 2026-11-11 課程問答範圍

作業與測驗頁已移除提問面板及 API。所有提問使用課程層級的「課程問答」。資料庫舊表保留供既有資料相容與後續遷移。

## 2026-11-11 課程側欄

「我的修課」列出本人正式修課及本人擔任教師的所有課程（含草稿）。從此處點選授課課程會直接進入唯讀學生視角，左箭頭返回我的修課。尚未開放的課程僅供任課教師預覽，正式修課學生仍須等課程開放。「我的授課」保留教師及助教管理入口。

## 2026-11-11 分組與 PDF 交接

Migration 029 和小組作業頁面、合成情境及驗收入口見 [課程分組與 PDF 作業](../docs/group-pdf.md)。已完成本機舊資料升級與角色端到端驗收。7173 的共用 public 已套用 029，教師與學生清單 SQL 已驗證。


## 2026-11-10 師生入口交接

課程導覽、唯讀學生預覽、逐人批改、成績發布、角色矩陣與開發示範以[師生入口指南](../docs/course-portals.md)為準。舊學生練習及直接顯示平均的說明保留作歷史紀錄。

最後更新：2026-11-11。此檔是交接摘要，不是完整變更日誌。

## 最新介面：前景播放才計時（2026-11-10）

- 使用者要求在計時說明強調背景播放不算；YouTube卡新增Eye＋「前景播放才計時」醒目區塊，明示切分頁／最小化，即使仍有聲音也不計時；示範與學習時間用詞分開。依既有visibilityState可見性，不宣稱鍵盤focus或注意力偵測，未改計時邏輯。
- LearningResourceView3項測試及build通過，5097合成1440／1024／390px位置／無溢出／無JS錯誤檢查，桌面截圖已檢視。只更新p0-publish前端與文件，不啟停服務／連DB／模型推論；未跑真實YouTube或全套回歸，未commit／push。

## 最新介面：摘要／播放／學生紀錄圖示（2026-11-10）

- 使用者反映摘要收合像播放鍵；CourseTools改FileText＋ChevronDown（展開向上），隱藏原生三角marker且保留原生鍵盤收合。播放入口加Play，師／助教標「播放課程回放（示範）」；原統計按鈕改UsersRound＋「查看學生參與紀錄」，面板明示正式學習時間。原API／權限／計時不變。
- CourseTools既有2測試與Vite build通過；5097合成教材驗證收合／Enter、播放href、紀錄面板及1440／390px無溢出，截圖已檢視。更新p0-publish前端，不重啟服務、不連DB或真實YouTube；未重跑全套回歸，未commit／push。

## 最新介面：教師／助教本地示範計時（2026-11-10）

- 使用者後續改採教師／助教也顯示運行中計時，但明示僅供示範不計入；此節取代下方隱藏數字方案。YouTube教學預覽改本地每秒計算實際／內容時間，播放／暫停／改速／背景／快轉處理，僅當頁記憶體，離頁清理、重新整理歸零，不寫session／正式或練習紀錄。
- 明示本課教授／TA身分、示範、不儲存或計入學習／成績／門檻，倍速提示也標為示範。正式學生與學生體驗沿用原後端session，不受影響。前端69與build通過；5097合成教授／TA動態示範與零session寫入檢查通過，截圖已檢視。已更新p0-publish前端；最終5097原程序已不存在且拒連，重新啟動PID27352後重驗通過，session200。未連DB／改模型或commit／push。

## 最新介面：教師／助教不計時提示（2026-11-10）

- 依使用者要求，YouTube標題／計時卡明示教師／助教預覽不記錄觀看時間，隱藏預覽累積數字／暫停狀態及計時控制／規則。按本課角色辨別；正式學生保留計時、學生體驗另提示本人練習時間，封存學生不誤標教師。
- 僅LearningResourceView前端條件呈現，後端與計時JS未變。Vite build及5097合成教授／TA／學生／練習／封存五情境檢查通過，教師截圖已檢視；已更新p0-publish前端，不重啟服務、未連DB或真實YouTube播放、未重跑全套測試、未commit／push。

## 最新介面：YouTube計時卡片位置（2026-11-10）

- 使用者要求計時移至YouTube播放器右側或下方；LearningResourceView調整wrapper／CSS，≥1280px右側300px欄、較窄視窗下方，新增學習計時標題，非YouTube仍計時在閱讀器上方。播放／計時JS、API與DB均未改。
- 前端66及Vite build通過；5097合成API／播放器在1440／1024／390px確認位置與無溢出，桌面／手機截圖已檢視。未重跑真實YouTube或後端整合。已更新p0-publish前端成品，不重啟服務或改模型；未commit／push。

## 最新實作：通知徽章與複製按鈕（2026-11-09）

- 使用者要求新作業／學生提問紅色數字提醒，續要求複製按鈕搭配重疊圖示。新增025通知已讀表與 /api/notifications、/read，個人逐項持久保存；學生看已發布測驗／PDF，師／助教看本課未讀問題，平台權限不繞過。正式／練習、封存／撤權隔離，初次既有未讀合格項目也計入。
- 導覽／課程卡片／課內頁籤／手機選單紅底白字徽章，0隱藏、99+上限。清單渲染後只標當次顯示項目（問題20筆分頁），同時重送穩定、其他人已讀不受影響；前景30秒／路由／聚焦刷新、帳號切換忽略舊回應。複製連結固定secondary按鈕＋Lucide Copy。詳見docs/notification-badges-spec.md。
- 025已套用，後端223（DB啟用0略過）、前端66、build／publish通過；5107與最終5097各3個browser情境皆通過（新徽章、原互動／複製、原評量給分）。已檢視桌面與390px手機徽章及Copy按鈕截圖；合成QA／state已清理，5107 PID41144停止。
- 5097更新p0-publish，PID30996，contentRoot根／webroot發布wwwroot，session及Swagger JSON200且含通知API；下次重查服務。未修改模型、推論、commit或push。新需求擴充站內通知，前批「無通知」保留歷史範圍，仍無email／瀏覽器推播。

## 最新實作：資源互動與課程問答（2026-11-09）

- 使用者續要求依規格書實作；新增 024_resource_interactions.sql，資源讚／留言／課程問題三表已套用，舊資料／成績／時間未搬移或重算。實作依 docs/resource-interactions-course-qa-spec.md 第九節；本節取代下方「下一批核定／未實作」現行狀態。
- 教材固定網址可分享／複製，一般不可計時檔案也有互動入口；每人一讚可取消，留言 4000 字純文字／20筆分頁，UUID 重送去重、作者由登入者決定。檔案按資源＋類型彙整正式閱讀／觀看、讚及最近留言，本人跨課、師／助教限指定本課，取消讚即移除。無全域管理權繞過。
- 課程問答獨立頁籤，學生問題立即同課可見、師／助教回覆；8000字問題、16000字單份可修訂答覆、版本409保留未存文字。舊作業私人問答完全保留。封存／練習不寫正式互動，檔案僅正式模式；無留言／問題編刪、通知或巢狀討論。
- 已完成測驗與作業／作業評閱與給分／課程成績命名、帳號與課程設定圖示、手機Menu／X及桌機強制隱藏手機選單。後端220（DB啟用0略過）、前端63通過，build／publish成功；5107新功能1項及既有7項browser通過，最終5097新功能／評量給分／課程導覽3個情境分別通過；重跑原因見history。合成QA及state已清理，5107 PID43712已停止，保留5097預覽。
- 5097已啟動新版p0-publish，PID53232，contentRoot專案根／webroot發布wwwroot，session與Swagger JSON200；下次重新查服務。未改模型設定／有效負載或推論，未提交／推送。

## 下一批核定：資源互動與課程問答（2026-11-09）

- 使用者已確認名稱／圖示／配置，要求執行並寫入 Markdown；依 docs/resource-interactions-course-qa-spec.md 開發與驗收。含分享、資源按讚留言統計、學員檔案互動、獨立公開課程問答、評量命名及設定／RWD 圖示。
- 本次先完成規格落地，產品尚未變更／migration 未建立／未部署；後續仍須實作與驗證，不把文件當完工。原作業私人提問保留，分享不開匿名權限，教師只看本課互動，練習不得污染正式資料。
## 最新實作：會議第一批教材與匿名觀摩（2026-11-09）

- 使用者要求依會議規格開發，並明確確認D1–D3：每份教材日期／摘要並依日期分組；TA準備觀摩、教師發布、兩者可撤下；首批申論及另備匿名PDF。真實作答使用授權仍逐項由教師確認，不能把功能完成當全體同意。
- 021新增teaching_date／summary／metadata_version，UI新增／編輯／清除、日期起迄／未指定與tag及q交集、排序分組、閱讀頁教師摘要；空日期不回填，日期不做時區轉換，摘要10,000字純文字，409保留草稿與原版本。名稱／逐字稿／時數／下載不重算。
- 022／023新增course_showcases／versions／publications；一項一個正式已評申論版本或PDF提交來源，來源最新有效學生及正式公布評分驗證；教師審查去識別副本與三確認／授權識別後發布，需來源closed且不可再作答。學生DTO只含匿名快照；原始PDF不公開，只接受另傳20MB內展示副本。
- 草稿編輯及換PDF皆新增版本，不變已發布內容；每次發布保留版本／教師／確認及授權識別，DB拒絕UPDATE舊快照或審查記錄。撤下及來源重新開放／失效後，學生列表／詳情／附件拒讀；封存仍能撤下。原提交與成績不變，practice／跨課／全域管理權不繞過。來源選單目前每類最多檢查200筆候選，無完整分頁。
- 021–023已套用，001–023重跑略過；後端214（DB啟用0略過）、前端60通過，build／publish成功。5107新功能2項及既有5項通過；最終5097共7個browser情境通過（批次6通過，首項啟動前拒連線，HTTP200後補跑通過）。檢視教師桌面／390px手機；只用合成內容，無真人匿名審查／教授驗收或模型推論。
- 5097更新p0-publish、PID51068，contentRoot專案根／webroot發布wwwroot，session及Swagger JSON200；下次重查。新版QA helper補觀摩來源／版本／審查guard及刪除順序，合成QA與state已清理；只停止本次5107 PID32100，使用者開發程序不動。使用者後續已明確要求提交並推送本批程式／文件至兩個repo；本次交接隨實作一併納入，Ollama保存分支不移動。
- D4保留原觀看／倍速門檻，D5通過／完課及第二階段AI仍後續，一般評量AI仍403。工作依據docs/meeting-2026-11-06-gap-spec.md及兩功能實作文件，本節取代下方原僅文件／待確認的現行狀態。

## 會議規格提交交接（2026-11-09）

- 使用者後續明確要求將會議gap／分功能規格一併提交並推送兩個repo，作為後續實作依據；取代下方先前「仍未提交」的交接狀態。本次僅文件提交，未開發或部署。
- 後續依docs/meeting-2026-11-06-gap-spec.md及分功能規格進行；D1–D5仍是待定細節，推送文件不代表教授已逐項核定，也不自動啟用一般作業AI。既有Ollama保存分支不變。

## 開發連線設定交接（2026-11-09）

- 使用者明確要求將實際資料庫連線字串與初始化設定秘密提交至兩個repo，以減少團隊設定負擔。appsettings.Local.json改納Git，移除該檔忽略規則；此決策取代下方「本地設定必須忽略／不含追蹤密碼」的舊描述，不代表可把值複製到Markdown、日誌或瀏覽器。
- 本次只納入連線設定及本決策說明，會議gap草案保留為未提交工作；不更動Ollama分支、模型、DB或服務。環境變數覆寫及publish排除本機設定的行為保留。

## 最新規格：11/6會議差距分析（2026-11-09，僅文件）

- 使用者要求一起讀會議整理、分析現況與目標並先寫規格；本輪不開發。依據是使用者貼上的會議摘要，未取得原始逐字稿／簽核或原12/15驗收清單，不把建議當教授已核定。
- 入口docs/meeting-2026-11-06-gap-spec.md，分出exemplary-work-spec（匿名觀摩）、teaching-material-metadata-spec（授課日期／教師摘要）、ai-draft-feedback-spec（第二階段）。目前缺觀摩、授課日期及教師摘要；標籤／YouTube／逐字稿／Swagger已在程式；歷程已有修課提交成績，正式通過／完課規則未有。
- 觀摩提案為正式已評且成績公布的申論／另備去識別PDF副本、教師最終發布、助教準備／緊急撤下、獨立匿名發布快照、來源及授權私有、關閉評量後發布防洩題。D1–D5（發布權、來源及授權、單元或日期欄、觀看展示、通過定義）均待確認；不自動開學生分享或公開原附件。
- 會議偏好暫緩複雜觀看監控，但使用者後續已核定並完成倍速內容門檻；現況保留，不刪功能／改時間／取消原門檻。AI一般作業端點仍403，獨立案例文字回饋保留，不能宣稱一般申論規準AI已完成。
- 建議先驗收基礎、補日期摘要、再定觀摩政策與範例；僅11/15候選，12/15待原計畫，年底為雛形，無新排程承諾。無全校／社團／視訊串流／新監控擴充。
- 本輪讀程式／schema及文件、核對Markdown連結／差異；未連即時DB／Notion、未分享文件、未跑產品測試／模型推論、未改產品或migration／啟停服務、未commit／push。兩remote雙推是本地Git設定，本輪文件仍待明確提交。

## 最新實作：逐字稿與倍速內容時間（2026-11-06）

- 本課YouTube新增表單可貼逐字稿，回放頁教師／助教可新增、修改、清除，學生唯讀；最多100,000字、純文字保留換行，獨立版本／409及未存離頁提醒。無自動轉錄或字幕擷取／時間同步跳播，封存／學生／跨課拒寫。
- 使用者明確選「影片內容時間計入門檻」：2倍速實看10分鐘計20分鐘，0.5倍速計5分鐘。0.25–4倍速按session分段，實際與內容時間分開，教師逐人與各速度統計、學生雙時間顯示。伺服器wall-clock×速度與位置上限，快轉／暫停／緩衝／背景不計，重看可累積，正式／練習隔離。講義仍實際時間；本人歷程原實際時間保持，不混入倍速內容。取代下方原1倍速限制。
- 020已套用，重跑略過；舊1倍速內容時間等量承接，不造觀看事件／不改成績或舊測驗開始依據。後端199通過（DB啟用0略過），前端55通過，Vite／publish成功；最終5097 browser/API 3項通過，含PDF／WebM、歷程／門檻與逐字稿／1x切2x／內容時間提前達標／跳轉排除／教師統計。手機與統計截圖已檢視，播放器計時採合成IFrame測試；本輪未重跑真實YouTube播放或AI模型品質。
- 5097更新p0-publish，PID41988，contentRoot專案根／webroot發布wwwroot，session200（下次重查）。QA／state清理成功，只停止本次核對的5107 PID39940，保留使用者Visual Studio程序；未提交推送。操作與API見docs/course-materials.md。

## 最新實作：教材標籤與 YouTube 回放（2026-11-06）

- 課內檔案／YouTube回放共用教材清單，教師／助教指定名稱與週次／主題標籤，學生點標籤／未標記或文字搜尋。每份10標籤、各30字，週次正規化，獨立版本／409與未存提醒；資源仍各課獨立。
- YouTube白名單影片ID、官方IFrame API／nocookie嵌入、播放自動計時，沿用伺服器時間／位置上限、背景／暫停／緩衝／倍速與跳轉規則。有效尾段close保存、整秒floor，重看可累積。換影片新增教材；站外觀看／不可嵌入不計。教師可看本課有效學生逐人正式時間／合計，不含練習；可設既有測驗門檻。詳見docs/course-materials.md。
- 018／019已套用，001–019重跑全略過；無真實教材搬移、歷史時數回填／成績重算。後端193通過（DB啟用、0略過）、前端53通過，Vite／publish成功。5107新教材＋舊計時3項通過，最終5097加檔案／改名共5項通過；檢視手機及教師統計。真實YouTube官方示例可載入嵌入與預覽；有效播放／快轉測試採合成IFrame事件，不宣稱真實班級或注意力驗收。
- 當次5097原未啟動，已更新p0-publish並啟動PID9188，contentRoot專案根／webroot發布wwwroot；session與Swagger JSON均200。下次須重查。QA帳號／課程／教材／時間／提交等及state已清理，只停止本次核對的5107 PID49724，未停止使用者Visual Studio。無模型變更／推論，未提交推送。
- 本輪工具可正常提高權限進行DB／本機瀏覽器驗證，取代下方Swagger當時受限的現行環境描述；保留其歷史紀錄。Swagger一併載入新版，原授權政策不變。

## 最新實作：Swagger（2026-11-06）

- 已加入 Swashbuckle.AspNetCore 9.0.6，Development 提供 /swagger 與 /swagger/v1/swagger.json，Production 該路徑404。登入沿用 Cookie，寫入自動取得 CSRF token；平台／課程授權不變，未加入 JWT。
- 產生92個API路徑；新增文件測試已以同程序執行通過，另驗證Dev UI／初始化JS／JSON、Prod404及Node interceptor。build／publish成功，成品swagger-release。VSTest受本機testhost連線限制未完成，不可報完整回歸。
- 本環境無法管理既有服務程序或連線既有預覽，未重啟5097／Visual Studio，也未做真實瀏覽器登入Try it out。開發服務重啟後即可載入；詳見docs/swagger.md。無DB／模型變更，舊服務狀態需下次重新核對。

## 最新實作：學習歷程與教材時間門檻（2026-11-04）

- 使用者已要求「先照規格做下去」，取代本日早先僅文件狀態。完成第一批：本人跨課／學期歷程、評量進度／待辦／課內加權平均，測驗／PDF／案例／線下成績／教材時間來源及分頁篩選。入口 /learning-history，教師／管理員不因新入口取得全校學生內容。
- 教材資源支援PDF／圖片／MP4／WebM學習計時；測驗編輯可逐份設定1–86400秒、全部達標並按開始才傳題目／接受作答。017已套用且001–017重跑略過，三新表保存門檻／計時／開始依據；無歷史回填、真實資料／成績未搬移。
- 實作政策：伺服器時間上限、10秒心跳、超25秒斷點不計、文件60秒互動時限、背景暫停、影片1x／快轉不計／重看可累積。單人跨分頁／裝置只一個計時，正式／練習分開；同資源發布前有效時間可沿用，檔案ID為現行內容版本，改名不重算。PDF內互動不可可靠捕捉，頁上提供繼續閱讀；不宣稱專注度或正式認證時數。
- 後端176通過（PostgreSQL啟用、0略過），前端45通過，build／publish成功；最終5097 browser/API 5通過，含新歷程／門檻、實際PDF／WebM計時、原批改／PDF連動／練習。已檢視歷程桌面／手機及閱讀器截圖，未做真實模型推論。
- 5097已部署p0-publish，PID31220（下次需重查），contentRoot專案根、webroot發布wwwroot；未停止使用者開發程序。合成QA／state已清理，本次5107 PID18380經命令列核對後停止。未提交／推送。
- 後續仍為：校務全修課／可靠身分、退選歷程、完整單元進度／完課／證書、影片已看比例／續播、跨修課匯出、公告與擴充教學報表。AI不擴充。操作／API／採用政策見docs/learning-history-spec.md第一批實作；舊候選表保留規劃脈絡，不等於全部已完成。

## 新增規格：測驗的教材時間門檻（2026-11-04，原規劃）

- 使用者要求先記錄：線上測驗可設定影片／講義等教材有效閱讀／觀看時間，達標才可開始。已記 elearning、learning-history-spec 與 learning-assessments；僅規格，未實作、未新增 11/15 承諾。
- 需個人有效活動追蹤與伺服器門檻檢查；下載不算達標，背景／閒置及重疊不累計，正式／練習隔離，原期限與課程權限仍有效。多教材預設逐份全達標、版本與發布前時數沿用等細節標為設計建議／待確認，勿當已核定細項。

## 最新規劃：全修課學習歷程與 11/15 候選（2026-11-04）

- 使用者要求先規劃納入本校學生所有修課的學習歷程，評估非 AI 功能可否加入 11/15；本次僅文件，未實作。主規格 docs/learning-history-spec.md，含使用者補貼參考的 11 類歷程及 LMS 亮點取捨。
- 建議近期 A 包：平台內本人跨課／學期總覽、正式提交／可見成績時間軸、評量提交進度、站內待辦與基本儀表板；約 4–5.5 人日＋1–2 人日驗收的初估，CSV 視餘裕追加。候選不是核定交付承諾。
- 全校完整修課需可靠校務身分與修課資料；現有 T2 只涵蓋課內案例，不能直接宣稱跨課完整歷程。有效活動時間、影片、完整完課／證明及校級權限分階段，不以下載當已讀或提交率當完課率。
- 管理員不因跨課歷程取得全校學生內容；學生本人跨課、教師限本課，正式／練習／草稿分離。AI 助教／推薦／出題延後優先，未改既有模型功能或設定。下一步按候選範圍排程及校方政策確認，不自行實作全部表列功能。

## 最新介面調整：作業／測驗（2026-11-03）

- 已移除編輯器分析階段選單、四階段快捷出題及閱讀頁階段標籤；保留既有資料與獨立案例／AI功能。前端45測試及build通過，輸出wwwroot/portal；本次未啟動或更新5097發布目錄。

## 最新實作：課程獨立與平台權限分離（2026-11-03）

- 已依使用者新規格實作並部署 5097，取消班別表／欄位及所有分班／調班／限班資源 API／介面。學員、小組、資源直接屬於課程；課內組名唯一，每人每課最多一有效組，資源無跨課共用。
- 使用者明確選擇拆課並各自複製內容：原 LEARN-101 保留 ID，名稱「個案分析課程－一三五」，5 位原班學生＋1 位未分班學生；新增 LEARN-101-246「個案分析課程－二四六」，6 位學生。各有 3 測驗／27 題、1 PDF 作業、3 資源與獨立規準／成績來源；原小組與紀錄保留。映射／班別時間存系統稽核，無私人答案複製。
- 平台僅 Administrator／Member，can_create_courses 獨立。原 Professor 轉管理員＋可建課，原 TA／Student 轉一般成員，原課程角色／帳號不變；015 留逐帳號映射稽核。管理員不繞過課程內容權限；一般成員可任課程教師／助教，擁有者可從最小資料的 eligible-accounts 安排成員。
- Cookie 每次查 DB，角色或建課資格變更舊 session 拒絕；can_teach 從有效課程關係更新。學生體驗按目標課程判斷，跨課混合角色的正式學生不落入練習。全域 A2／A5／A6 與課程案例／私密答案授權已拆分；實際學生課程不顯示體驗切換。
- 015／016 已套用，001–016 重跑略過；168 後端（DB 啟用、0 略過）、45 前端、9 項非模型 browser/API 回歸通過，最終 UI 微調後 focused 4 項再通過。QA／state 全清理、5107 停止。5097 PID 40968、p0-publish（下次須重新核對）；未停止 Visual Studio 程序，未改模型設定／推論、未提交推送。
- 以下「待實作／僅規格」保留前一階段交接脈絡，已由本節完成狀態取代。詳見 docs/course-only-spec.md、docs/role-permissions-spec.md 的實作紀錄；存量課程保留，勿將真實教學內容當 QA 清理。

## 最新決策：平台管理權與課程角色分離（2026-11-03，待實作）

- 使用者採用建議：平台僅「管理員／一般成員」，建課資格獨立授予；課程內才有「授課教師／助教／學生」，各課角色獨立。一般成員可由課程擁有者安排任一課程角色，不再受平台教授／助教／學生限制。擁有者仍須保留本課教師資格。
- 管理員不自動取得各課教學內容權；全域帳號／設定與課程案例／私密答案須分開驗證。practice、首頁與學生資料要求須按目標課程情境，不能只替換 Professor 字串。
- 規格 docs/role-permissions-spec.md 優先於舊「所有教授兼任管理者」。本次僅文件，實際程式仍原三類平台角色；遷移前需列帳號管理權／建課資格映射，保留各課關係與提交成績，不修改真實權限。

## 最新決策：取消班別，只用課程（2026-11-03）

- 使用者要求修改規格並評估異動：一課程＝一實際授課群體，課程直接包含學員、小組、資源、評量與成績；取消課程下班別、未分班、調班與班別限定資源。小組改本課有效學生、每人每課至多一組，組名課內唯一。
- 本次僅規格／影響評估，產品仍有分班實作，尚未變更程式／DB／部署。實作主規格 docs/course-only-spec.md；優先於下方及舊 course-sections 的現行需求效力，不可宣稱已移除分班。
- 實作前須盤點多班、限定資源、同名小組與提交關聯；禁止直接清空 section_id 擴大資源權限或呼叫刪班 API 清掉小組。先定映射，新向前 migration 不改已套用 SQL。每個課程獨立，不提供跨課資源分享或共用檔案庫；不自動拆課／搬移作答或成績。

## 評量內容整理（2026-11-02）

- 使用者確認永久刪除「1029隨堂考試」與「測試題型功能」及關聯紀錄，已交易完成；保留主題案例作業與基礎測驗。勿重新匯入這兩個舊測試測驗。
- 新「課後案例分析：作業內容理解測驗」ID 515b76f9-8953-476c-bd3e-a017af0e71ab，draft、10題100分、5單選／3多選／2是非，全客觀自動批改；依現有課後作業四面向／證據要求編寫，來源 docs/examples/homework-comprehension-quiz.json，待教授審核發布。

## 測驗批改呈現（2026-11-02）

- 教師查看提交統一於 TeachingPanel 顯示題目、勾選／誤選／漏選／正解與逐題得分；移除重複純文字列表。申論顯示已存分數／待評，學生公布前保密政策不變。45 前端測試通過；無後端／SQL變更。

## 課程文件名稱（2026-10-30）

- 課程資源上傳可填文件名稱，卡片「編輯文件名稱」可事後修改；留白回原檔名。原始檔名／內容／下載檔名不變，學生只讀，老師／助教維護，practice／封存拒寫。
- 014_resource_titles.sql 已套用；course_resources.display_title 與 title_version，舊檔預設空字串／1。PUT resources/{id}/title 使用 expectedVersion、交易／稽核，過期409；多列編輯保留最初版本與未存文字，離頁提醒。
- 167後端（DB啟用）、43前端、build／publish；最終5097 titles／files Chrome/API共2通過。001–014重跑略過，QA/state清理、5107停止，實際課程／文件／測驗保留。


## 最新：臨床心理學基礎測驗與配分組成（2026-10-30）

- 使用者提供的「臨床心理學案例分析基礎測驗」已加入 LEARN-101 個案分析課程，ID f99b5828-640f-4eb7-bb2a-9b1ae5204d4a，draft 未發布、13 題、滿分100：單選25／多選15／是非20／申論40。無期限、課程權重暫1（與試卷100分分開），需教授審核／發布。這是使用者要保留的教學內容，不是 QA，勿清理。
- 來源 docs/examples/clinical-psychology-basics-quiz.json，保留提供的客觀答案與申論五段評分參考。013_question_grading_guidance.sql 已套用，參考欄僅有效教學模式讀，學生／practice 學生視角回 null。
- 出題與閱讀頁有即時題型配分表，留白均分、餘分與伺服器一致；合計不符阻止 UI 儲存，後端原驗證保留。教師可修改逐題配分，試卷內配分不等於課程成績權重。
- 167 後端（DB 啟用）、43 前端、build／publish，scoring-plan／autograde／practice／assessments 在最終 5097 共4通過。001–013 重跑略過，QA/state 清理、5107停止，真實草稿保留，無模型推論。


## 最新：教師錯誤對照與確認正式成績（2026-10-30）

- 教師在測驗提交檢閱可看實際勾選、誤選、漏選與正解，申論輸入即時暫算總分。測驗提供「確認成績並寫入正式成績簿」，確認後先保存最新申論／評語（若有修改），再透過原發布交易寫正式成績與公開；取消不寫。仍可另存評分草稿。
- 作答、客觀判定與草稿仍存原 DB 供追溯；「正式 DB」對應正式成績簿／已發布成績，不另造 staging DB。純客觀也用同一確認按鈕。練習仍不入正式成績。
- TeachingPanel 載入申論分項須複製物件，避免編輯時污染原 grade 造成誤判未修改而發布舊分；已有單元及真實 API 回歸。練習教學端提供標準答案對照，練習學生視角不傳實值。
- 167 後端（DB 啟用）、40 前端、build／publish，最終 5097 autograde／practice／assessments 共 3 通過；QA 清理、5107 停止，無遷移。


## 最新：客觀題自動批改與申論題人工評分（2026-10-30）

- 目前 /quizzes 測驗的新提交，系統以伺服器標準答案批改是非／單選／多選；多選集合完全一致才得該題滿分，漏選／多選錯項／未答 0 分，順序無關。可設逐題配分，空白分配剩餘滿分，分幣餘數放最後未指定題。
- 提交交易保存 quiz_grading（綁不可改寫提交快照）。純客觀題產生系統成績，grader NULL 不冒用學生／老師；正式待教師「發布自動評分成績」，練習直接可見。混合題型只讓教師填申論題，所有申論填完才存完整總分，客觀分數不能人工改寫。
- 012 已套用，001–012 重跑略過；新增 quiz_grading、grades.essay_scores、允許系統 grader NULL。舊人工成績不追溯重算。正式發布前不給學生正誤／自動分數，發布才同步正式成績簿；練習與正式仍隔離。沒有模型呼叫。
- 167 後端（PostgreSQL 啟用、0 略過）、35 前端、build／publish 成功；最終 5097 的 autograde／practice／assessments Chrome/API 共 3 通過。QA／state 清理、5107 停止。操作與限制 docs/quiz-autograding.md。


## 最新政策：學生體驗可提交與本人練習評分（2026-10-30）

- 使用者明確改為允許本人學生視角提交測驗、PDF 作業與案例，取代先前禁止 practice 提交。原身份與課程資格不變，期限／封存／提交鎖定仍適用。案例僅文字回饋、不計分。
- 課程成績頁：教學視角「我的練習提交與人工評分」只評閱本人練習，儲存後學生視角「我的練習成績」可讀分數／評語／練習加權平均。不能藉此評閱他人的私人練習；正式成績與統計不受影響。
- 011_practice_reports.sql 已套用且 001–011 重跑略過，PDF 增 is_practice 與 namespace 唯一鍵，既有 false 保留。練習測驗沿用 submissions／submission_revisions／grades；PDF 沿用原提交表，practice 不呼叫正式 grade sync。
- 新 PracticeAssessmentsController 與 PracticeRecords 提供本人獨立檢閱／評分／預覽；教授／TA 真實課程 teacher／ta 資格、學生視角只讀不可評分、來源版本衝突、分數範圍檢查。實際授權仍在伺服器。
- 本輪 157 後端（DB 啟用、0 略過）、35 前端、Vite build／publish 通過。focused practice 與正式 assessments Chrome/API 在最終 5097 共 2 通過；無模型推論。QA/state 清理、5107 停止，5097 已更新。細節 docs/practice-assessments.md。


## 最新補充：分班與資源範圍（2026-10-30）

- 同課程依上課時間建立班別，每位學生每課至多一班；小組限定同班且每人至多一個有效小組。教師／助教安排，調班時結束原有效小組關係。舊學生／小組保留未分班。
- 資源可全課共用或限指定班別，上傳後可調整；列表、計數、下載後端均限制班別。未分班／教學練習僅共用；一般教師／助教可管理本課所有資源。010 已套用，001–010 重跑略過。
- 後端 147（DB 啟用、0 略過）、前端 28、最終 5097 browser/API 4 項通過；QA 與 state 已清理、5107 停止。5097 沿用 p0-publish；保留使用者 Visual Studio 程序。無 AI 推論或設定變更。詳見 docs/course-sections.md；評量與成績仍課程層級，未新增班別派題。

## 開始工作

依根目錄 `AGENTS.md`，讀取本檔、`elearning.md` 及 `history.md`，再檢查實際程式碼與 Git 狀態。需要啟動、部署或測試時，先確認現有程序及設定；不可沿用舊的程序識別碼當成有效狀態。

## 最新補充：恢復課程管理（2026-10-29）

- LEARN-101 現行名稱為「個案分析課程」（使用者要求由「測試課」更名）；原課程識別、draft 狀態與所有關聯保留，無須重新建立課程。
- 使用者要求課程管理加回，資源、學員與測驗必須連結課程。主導覽恢復 /courses，課程工作區有資源／講義、學員／小組、測驗與 PDF 作業、成績、案例五頁籤；維持 S／T／A 案例與最新測驗／PDF 定位，不恢復舊式作業 UI。
- 課程內評量建立固定綁該 courseId；測驗、PDF、案例、歷程與成績有回課程連結。既有實際 FK 沿用，無新增遷移。CourseSummary 新計數不含學生不可見草稿；isOwner 後端推導，成員寫入仍限擁有教授。
- .NET 147（DB 已啟用、0 略過）、前端 28、最終 5097 browser/API 3 項通過；手機與跨課隔離已檢視，無模型推論。QA／state 已清理、5107 停止；詳見 docs/course-hub.md。此政策取代下方「原課程導覽隱藏」的現行效力。

## 目前主站：S／T／A 案例學習＋測驗／PDF 作業（2026-10-29，優先於下方舊導覽）

- 使用者確認新 S1–S3a、T1–T4、A1–A6 取代原導覽；舊資料保留。所有教授兼任管理者，學生先填姓名／學號（系級選填）。教師仍只讀所屬課程正式提交，私人草稿不開放。
- 新 S3 案例三區四階段提供文字 AI 回饋，不提供 AI 分數；008 已套用，案例／答案／模板版本分開。原作業 ai-feedback API 繼續 403，舊 AI 入口不在新導覽。不可直接復原舊 score 契約當新案例回饋。
- 使用者再澄清原命題作答定位為線上／課後測驗；作業是 PDF 報告、教師閱讀後給分。新增 /assessments、/quizzes/{id}、/reports/{id}、/assessment-grades，009 已套用；測驗人工成績發布、PDF 人工分數儲存同交易連動 gradebook，來源只計一次，線下仍可手動登分。
- 來源 grade item 有實際 FK，成績管理只調權重、不手動改連動分數；不要破壞發布前保密、PDF 所有權或將 AI 回饋轉成正式成績。
- 現行完整規格見 docs/case-studio.md、docs/learning-assessments.md。舊五入口／獨立考試文字只保留歷史現況，不代表目前主導覽。

## 最新課程結構與線下評分（2026-10-29）

- 課程改五入口：教學資源／講義、同學（含小組）、作業管理（含提問）、考試管理（含排行榜）、評分管理。預設 resources，query section 可直接連結。原作業／規準歸入 assignments，不可因預設頁不同移除原流程。
- 使用者確認線下評分需要項目權重：各項得分先換算百分制後按相對權重平均，空白不計入、0 分計入；全班平均按有得分學生的個人平均取平均。只登錄線下得分，不自動合併作業／線上考試。
- 007_offline_gradebook.sql 新增項目與得分表；score 可空代表清除，必須保留版本避免 stale resurrection。學生只讀本人得分及匿名統計；staff practice 不寫、不讀真學生分數。詳見 docs/gradebook.md。

## 本次新需求（2026-10-29，優先於下方 AI／舊範圍記載）

- 使用者確認：作業全部停用 AI（含私人形成性回饋），獨立 AI 入口保留；申論 textarea 必須保留，新增是非／單選／多選及私密標準答案。
- 新增課程檔案上傳／下載計數、教師／助教分配小組、學生私人提問與教學端公開控制、獨立考試（四題型／作答／人工成績／排名或學號排序），帳戶頁登出入口及教授學號維護。
- 006_course_tools.sql 已套用；既有題目預設 essay，舊 AI 資料保留。FormativeFeedbackController 一律 403；不要因下方舊交接重新開啟。模型 profile／提示未修改。
- 完整邊界、最新測試與預覽狀態見 docs/course-tools.md；本次新增檔案多為未追蹤，Git 不可重設或任意清理。

## 目前方向

- 2026-10-29 已整理當日進度快照：`docs/progress-2026-10-29.md`，區分功能完成、合成測試、教授驗收與模型可靠度；資料庫查詢確認示範仍為 draft、尚無正式提交／留存 AI 評閱。後續操作仍須重新核對即時狀態。

- P0 的帳號、權限、課程名單、個人作業建立／發布、學生草稿／提交及教師檢閱已完成主要流程。
- 使用者於 2026-10-27 明確授權 P1：提交修訂／比較、人工評分草稿／發布、基本規準管理；優先於原先 P0 範圍凍結。11/15 展示含本次 P1，12/15 AI 整合，12/31 第一階段交付。教授仍需確認教學設計。
- 人工評分已接入指定提交版本；獨立 AI 入口與學生私人形成性回饋分開。不得宣稱已有正式作業 AI 成績或可靠模型校準。詳見 `docs/p1-teaching.md`。
- 待討論功能詳見 `elearning.md` 第十節；沒有新授權時，不自行擴充 P1／P2。

## 架構與重要位置

- Vue 3／Vue Router／Vite：`ClientApp/`；API：`Controllers/`；核心邏輯：`Services/`。
- ASP.NET Core 8 同源提供 SPA 與 JSON API；資料庫採 PostgreSQL／Npgsql。
- `Database/001_elearning.sql`、`002_portal_auth.sql` 及 `003_teaching_workflows.sql` 已在指定資料庫套用。啟動網站不會自動遷移。
- 帳號本地設定在被 Git 忽略的 `appsettings.Local.json`，環境變數可覆寫。讀取時避免將內容印到日誌。
- 舊 `Views/` 與原始 JS／CSS 留作參考；目前使用中的前端為 Vue。
- 本機預覽網址為 `http://127.0.0.1:5097`；最後部署內容位於 `.codex-build/p0-publish`。網址與資料夾存在不代表程序存活。

## 教師／助教學生體驗（2026-10-29）

- 使用者已選擇完整可儲存練習模式。頁首可切換，保留本人與原角色，不冒用學生。詳見 docs/student-experience.md。
- 005 已套用；submissions.is_practice 分開正式／練習，所有 own、AI、snapshot 查詢須保留 namespace。正式名單、數量、Review 及人工評分／發布必須排除 practice，不能只靠 Vue 隱藏。
- X-Portal-View: student 只讓已登入 Professor／TeachingAssistant 宣告練習視角；仍須有效課程資格，不能藉此讀真學生草稿。LearnerExperience 必須 request scoped。
- 一般對話／摘要／設定另外以 practice scope 隔離；OllamaRequestInspection 在 practice 不擷取或回傳。正常教學模式既有行為保留。
- 模式偏好存在每帳號的 localStorage，但權限只以後端驗證為準；auth API 不帶 view header，避免登入／登出角色切換殘留。
- 測試環境缺少 npm；可用既有 Node 直接執行 vitest、vite 及 Playwright CLI。不要為此重裝使用者環境。

## 學生形成性回饋（2026-10-28）

- 使用者已明確授權在作業頁提供私人 AI 練習，詳見 docs/formative-feedback.md；不是正式 AI 成績。
- 004 SQL 遷移已套用；使用 evaluation_runs，rubric 可空，不建立假外鍵。只對本人精確已存答案版本評閱，未存內容需先儲存。
- 直接用 AssessAsync／Schema／嚴格 parser，不得加入 chat memory 或先前作答。各 profile 不變。
- 形成性路由限正式 Student 或已驗證的 staff practice，並核對有效課程與本人 namespace；教授／助教不能讀正式學生私人回饋。學生回應不得包含 requestInspection、raw response、thinking。
- 模型呼叫期間不持有作業列鎖，不阻擋儲存／提交；新答案使結果過期。失敗不更動草稿或人工成績。
- 目前只有首次提交前的私人草稿；不要悄悄改動 P1 提交後修訂政策。未設定階段題目不做預設推論；整份人工 rubric 不換算為單題 AI 分數。
- QA 清理需先刪 evaluation_runs。PostgreSQL .NET 回歸以 FORMATIVE_TEST_CONNECTION 明確啟用，未提供時有 7 項略過；不可把略過當通過。

## 模型現況與限制

- AI 入口提供教授／助教的「系統詞與實際請求（唯讀）」；展開後亦顯示該請求對應的 Ollama 原始 JSON 回應與 HTTP 狀態碼，但後端會遞迴移除所有 `thinking` 欄位。只顯示自己當次操作，學生在後端即排除。`OllamaRequestInspection` 必須維持 scoped，不得改成全域快取或記錄真實作答至檔案。模型或解析失敗時亦回傳當次檢視供教學討論；目前不編輯 prompt。

- 切換方式、相容性與合成封包：`docs/ollama/README.md`。以 `Ollama__Profile=breeze|llama3|qwen` 啟動；設定各自保存於 `Configuration/Ollama/`，目前預設仍為 Breeze。
- `docs/ollama/payloads/` 保存 48 份離線合成範本；不是各模型即時驗收的成功證據。評估工具支援 `--profile` 及 `--export-payloads`。

- 目前設定：`http://192.168.1.195:11434`，`ycchen/breeze-7b-instruct-v1_0`；以 `appsettings.json` 與環境覆寫後的實值為準。
- 提示版本 `rubric-evidence-v3`：評閱合併單一 system 訊息、可讀中文作答 JSON、依案例有無約束 Schema。
- 保持嚴格回應驗證；不得為了畫面成功而硬編碼分數、植入測試答案或放寬證據原則。
- Breeze 格式相容性已有少量成功測試，但獨立強弱作答的分數不可靠。全部四階段及比較模式的 Breeze 即時驗收仍未完成。
- 最新測試範圍與限制見 `history.md`；不可把歷史測試通過數當成當前版本已重跑的結果。

## P1 交接重點

- 2026-10-28 使用者要求建立的虛構案例作業已存入 LEARN-101（測試課），作業 ID `c7b059d4-40bb-4a9d-861f-48ee866a4255`，未發布、四題／四項等權重規準、滿分 100。來源 `docs/examples/clinical-case-assignment.json`。這是使用者要求保存的真實平台作業，不屬於可清理的 QA fixture；勿因課程名稱為測試課而刪除。

- 沿用 Npgsql SQL 遷移，未另建 EF Core；理由與任務工具要求差異見 P1 文件。
- 舊作業 `allow_revisions=false`；開啟修訂後，已提交作答必須直接提交新版本，不以草稿覆蓋。
- `submission_revisions` 是整份提交快照；`grades` 的人工評分綁定快照，未發布草稿不給學生讀取，新版不繼承舊成績。
- 同課程規準可重用；已關聯規準的修改會新增版本，發布後作業關聯鎖定。
- 合成示範：`tests/PortalSmoke --demo`（用 dotnet 執行專案），狀態保存於忽略的 `.codex-build/portal-smoke.json`；清理須用新版 helper 處理 grades／snapshots／rubrics。

## 修改時必須保留

- 平台角色與課程角色分離；課程授權以實際有效成員為準。
- 學生草稿隱私、舊作業預設提交鎖定；允許修訂的新作業保留不可改寫快照、版本衝突保護及伺服器截止判定。
- AI 各帳號／階段隔離；缺少原始案例時不得假裝核實。
- Cookie、CSRF、密碼雜湊與正式環境 HTTPS 要求。
- 合成評估資料不進入正式提示；人工評分一致性與軟體測試分開報告。
- 儲存庫有大量既有未提交變更，禁止重設或清除他人工作。未經要求不提交或推送 Git。

## 建置、測試與部署注意事項

- 後端：`dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj`。
- 前端：在 `ClientApp` 目錄執行 `npm test`、`npm run build`；不要從根目錄假設存在 package.json。
- 瀏覽器測試使用真實 API／資料庫，須先依 `docs/vue-api-migration.md` 準備合成 QA 帳號。清理只能處理已核對的 QA 資料，不可刪除真實課程或帳號。
- `dotnet publish` 預設建置 Vue；`SkipFrontendBuild=true` 僅適用於資源已建置的情況。
- 執行中的 Windows 程序可能鎖定組件；使用隔離輸出目錄，再確認程序後部署。預覽使用發布資料夾，修改原始碼不會自動更新預覽。
- 避免更動內容根目錄造成驗證 Cookie 失效；重新啟動亦會清除程序內 AI 對話。
- API 採自訂 `ApiAntiforgeryFilter`。不可直接改回依賴 MVC ViewFeatures 的防偽 Filter，先前曾因此產生 500。
- 不同建置不要同時寫入同一輸出目錄；`npm ci` 時不要並行執行依賴同一 node_modules 的測試。

## 完成工作後

將日期、需求、變更、理由、實際驗證結果與未完成事項寫入 `history.md`。更新本檔的交接狀態及受影響的產品規格。只紀錄實際執行的驗證，不保留憑證、個資、程序密碼或真實案例全文。

## 最近一次驗證（2026-10-27）

原始模型回應檢視變更後，後端 99、前端 10 項通過，Vue production build 成功；本輪未重跑瀏覽器／真實 API。先前 P1 最終發布版瀏覽器／真實 API 6 項結果仍只代表當時版本。P1 預覽曾在 5097 啟動，不得假設目前程序仍存活；合成 QA／demo 資料及狀態檔已清理。完整 P1 命令、權限驗證、NuGet 警告及限制見 docs/p1-teaching.md。需示範時重新執行 helper --demo，不依賴舊 QA 帳密。

## 最新驗證與部署（2026-10-28）

學生形成性回饋交付：後端 108 項通過（含實際啟用的 7 項 PostgreSQL 測試）、前端 18 項、focused synthetic Ollama 瀏覽器／API 2 項，以及 P0／P1／入口回歸 6 項通過。004 遷移已套用並驗證重跑略過。合成 QA、DB fixture 及狀態檔已清理；5107／11535 測試程序停止，5097 已更新，仍使用 Breeze。未執行真實模型測試；正式成績未接 AI。細節見 docs/formative-feedback.md，舊驗證條目保留歷史範圍。

## 最新交付（2026-10-29）

教師／助教完整學生體驗已部署至 5097，005 已套用。後端 115、前端 21、focused 3 及既有 browser/API 6 項通過，手機深色另驗證。測試全用合成模型與合成資料，QA 已清理；5107／11535 停止。現有真實示範作業仍未發布。操作與 namespace 規則見 docs/student-experience.md；不得把 localStorage 偏好當作授權或移除正式查詢的 NOT is_practice 限制。

## 學生視角提交限制（2026-10-29，取代先前可練習提交政策）

依使用者修正，老師／助教學生視角可儲存私人草稿與取得 AI 回饋，但不能提交；按鈕可見停用，後端 Practice + Submit 拒絕。真正學生可正常提交。既有練習快照不改寫；沒有新增遷移。本次 115 後端、22 前端、focused browser/API 2 項通過，網站更新至 5097。

## 最新交付：課程工具與獨立考試（2026-10-29）

006 已套用並驗證重跑略過；5097 已更新，原發布內容根目錄保留。125 後端（含 DB、0 略過）、25 前端、最終發布版 focused 2 項通過；原作業／人工評分 browser/API 4 項另在 5107 通過。QA 合成資料及 state 已清理，5107 已停止。細節與精確界線見 docs/course-tools.md；舊 AI／可提交練習敘述只保留時間脈絡，現行以本次停用政策為準。未提交／推送 Git。

## 最新交付：課程五入口與線下加權評分（2026-10-29）

007 已套用且重跑略過；5097 已更新並保留原內容根目錄。135 後端（含啟用 DB、0 略過）、25 前端、最終 5097 focused 2 項通過；原作業／人工評閱 browser/API 4 項在 5107 通過。已檢視教師桌面與學生手機。線下分數欄可空以清除，但須保留版本；前端每筆草稿保留開始編輯時的版本，不可在刷新其他列後重綁新版。QA 與 state 已清理、5107 停止，無模型推論。docs/gradebook.md 有公式、權限及限制；舊同頁堆疊課程工具呈現已被五入口取代。未提交／推送 Git。

## 最新驗證／交付（2026-10-29）

001–009 已套用並重跑略過。後端 147（PostgreSQL 已啟用，0 略過）、前端 28、現行新站台 browser/API 4 項通過；最終 5097 focused 2 項通過（測驗／PDF／成績連動與導覽）。S3 AI 僅合成 fixture，未做真實模型品質驗收；三個 profile 序列化驗證保留相容性。QA／state 已清理，5107／11535 停止，5097 更新且保留 p0-publish 內容根目錄及 Breeze 設定。未提交／推送 Git。

## 帳號管理更新（2026-10-30）

- 帳號清單學號唯讀，空值顯示「(空)」；新增教授限定平台角色編輯，課程角色不自動同步。使用者自行設定目標帳號，本輪未更動真實帳號。
- PUT /api/accounts/{id}/role 使用 expectedRole、交易鎖、稽核；禁止自行降權及移除最後有效教授。既有 Cookie 角色驗證使變更後須重新登入。
- 後端 148（DB 啟用、0 略過）、前端 30、Vite build／publish 通過。5097 更新；本輪未執行瀏覽器或模型測試，無 SQL 遷移。

## 假學生名單匯入（2026-10-30）

- 依使用者要求匯入 11 位持續保留的假學生，學號 E2023001–E2023011、平台 Student、測試 Email 現為學號小寫加 @nsysu.edu.tw（僅測試識別，不代表真實信箱）。不是測試清理用 QA，勿自動刪除。未分配課程／班別／小組。
- 本機初始登入資料在 Git 忽略目錄 .codex-build/dummy-students-2026-10-30.secrets.json；勿複製密碼到文件。交易匯入、逐筆比對既有學號／Email，重跑跳過且不重設密碼。

## 圖片與 PDF 預覽（2026-10-30）

- 課程資源 PNG／JPEG／GIF／WebP 顯示縮圖並可放大；PDF 與已繳交 PDF 報告提供按需頁內預覽及下載備援。GET preview 沿用課程／班別／報告本人授權與 practice 限制，不增加資源下載次數。
- 僅允許副檔名與檔頭一致的格式，HTML／SVG 不預覽；不建立公開檔案網址，使用 API fetch 及元件生命週期 blob URL。瀏覽器原生 PDF 已在 Chrome 顯示頁面內容，不新增轉檔／遷移。
- 157 後端（DB 啟用、0 略過）、33 前端、build／publish，focused Chrome/API 1 項在 5107 與最終 5097 各通過；合成 QA／state 清理、5107 停止。限制見 docs/file-previews.md。

## 成員角色操作外觀（2026-10-30）

成員清單角色選單縮為 110px，與藍色主要「儲存角色」按鈕並排；僅前端樣式變更，Vite build 通過並更新 5097 靜態資源，不重啟服務。

## 學生名單直接調班（2026-10-30）

- CourseTools 學生分班名單逐列選班別／未分班，藍色儲存調班；班別表單只改名稱與時間，省略 Members 不再覆寫名單。舊 API 明確 Members 仍相容。
- PUT classmates/{student}/section 帶 expectedSectionId 核對原班別，課程鎖與交易、同課有效學生／班別檢查、稽核；調班結束原組關係，其他學生不改。課程教師／助教限定、封存／practice 禁止。
- 157 後端（DB 啟用）、33 前端、build／publish 通過，focused sections browser/API 於 5107 及最終 5097 各 1 通過；QA 清理、5107 停止，無遷移。

## 刪除班別（2026-10-30）

- 班別卡片垃圾桶，先 GET deletion 範圍，再確認學生改未分班／刪班內小組與其關係紀錄；DELETE 帶 snapshot hash，內容變更 409。保留帳號／課程資格／作答／成績。
- 專用資源未移轉或小組有作業紀錄時禁止刪除；不自動將資源變共用。教師／助教限定，封存與 practice 禁止。課程／班別鎖與交易及稽核，無遷移。
- 157 後端（DB 啟用）、33 前端、build／publish 通過；focused sections Chrome/API 在 5107／最終 5097 各 1 通過，QA 清理、5107 停止。

## 合成帳號登入交接更新（2026-10-30）

- 使用者要求簡化既有匯入測試帳號登入。已核對匯入稽核／姓名／學號／Email，重設該批 11 個合成帳號，保留目前角色（含已被使用者改為助教者）。最新憑證僅在 Git 忽略的原交接檔，勿複製至文件或恢復成舊隨機值。
- 11 個皆以 PortalAccountStore.AuthenticateAsync 實際驗證成功；其他帳號、角色、課程與作答不改。無 schema／產品密碼規則變更，無須重啟。

## 課程資源多欄流式排列（2026-10-30）

- CourseTools 資源改自動換行卡片網格，寬螢幕多欄、600px以下單欄；圖片／PDF 展開預覽時卡片跨整列，保留原授權／班別範圍與下載。FilePreview 僅新增 expanded-change 事件，未改模型／資料。
- 前端43、Vite build通過；最終5097 studio-files Chrome/API 1通過（桌面多欄、預覽跨列、手機單欄／無水平溢位）。靜態檔更新、未重啟。合成QA/state已清理，無遷移或後端測試重跑。

## PDF 收合文件圖示（2026-10-30）

FilePreview 的 PDF 未展開時顯示既有 Lucide FileText 文件圖示與 PDF 標籤，點擊仍開原預覽，收合恢復圖示。43前端／Vite build通過，5097靜態資源更新，未重啟、未改後端／DB。

5180 已依原示範 schema 重新啟動並重驗；未來先檢查埠號。共用 public 仍為 025。

帳號操作已集中右上角選單。5180 已用教師、學生從登入表單實測進入課程；前次重啟嘗試因埠已佔用失敗。

7173 共用開發資料庫 public 已依授權更新至 028，取代先前 025 紀錄。7173 再啟動後師生登入及課程清單／明細 API 通過；下次請重查程序狀態。

7173 示範資料現況（2026-11-11）：既有六門課程皆已開放，各有個人與小組作業、測驗和示範分組。

7173 的 12 份 PDF 作業已補齊 72 份模擬繳交。Codex 評分與評語存為教師草稿，個人作業成績尚未發布到學生與正式成績簿。
