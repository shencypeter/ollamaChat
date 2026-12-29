## 2026-12-29 Visual Studio設定頁獨立解析修正（現行）

使用者回報publish config仍不工作。盤點本機.pubxml.user的_PublishTargetUrl與VS實際Output，發現先前profile中的MSBuildProjectDirectory／TargetFramework變數在VS獨立解析時分別指向Properties/PublishProfiles及空值，導致目的地變成Properties/PublishProfiles/bin/Release/publish；完整專案MSBuild測試會成功，因此先前驗證沒有涵蓋這項差異。

FolderProfile的PublishUrl與PublishDir改為相同的固定相對路徑bin/Release/net8.0/publish，升級框架時兩者須一起維護。本機忽略的.user快取同步修正，原檔保存於ignored.codex-build；不改來源Portal或其他profile設定。PublishPipeline.Tests新增獨立評估profile的測試，先紅確認錯目錄，再完整通過原Portal-only／環境優先／缺值與壞JSON拒絕等情境。

已重跑VS18 MSBuild發佈，且使用computer-use直接選取AI_TeachingAssistant的Visual Studio Publish頁按Publish；介面11:59顯示成功，Output明確Connecting to正確bin/Release/net8.0/publish，.user快取與目的地一致。成品DLL／Vue入口與資源位元、CSMU品牌及Portal-only設定相符，來源連線值不輸出。未操作另一個LeaveSystem視窗、未啟站或變更DB／LLM，既有Vite bundle警告保留。README與三份.ai同步更新；本輪未commit／push。

## 2026-12-29 恢復中山醫學大學識別並整合主分支

使用者澄清通用「AI虛擬助理技術案例分析系統」名稱只供採購文件，現行產品恢復中山醫學大學／CSMU e-Learning。已核對main原識別，恢復共用branding常數、HTML／路由標題、登入機構名與csmu信箱範例、Razor頁面、學習歷程／成績Excel作者與平台欄位；保留共用品牌引用及新增手機登入檢查。採購Word、截圖、合成驗證證據與文件檔名原樣保留，README及目前技術文件明確區分文件用途，不回溯改寫舊決策。

整合範圍包含原generic分支的技術文件／驗證內容及本次Visual Studio／CLI發佈修正，不變更DB、模型profile、提示詞或帳號政策。main是分支祖先，fetch核對origin/main未比本機main更新；採保留歷史的merge回本機main，保留來源分支，不推送／刪除分支。

恢復識別的登入測試先紅，再重跑89檔710項Vue全過，後端636過／180項DB opt-in略過／0失敗，兩項Chrome的CSMU登入、分享登入返回、桌面／手機及歷史學期檢查全過，Vite build通過，既有bundle大小與Vue警告保留。DB測試本輪未啟用，不把略過當通過；沒有真實DB／LLM操作或網站啟停。發佈pipeline兩份script另依本日發佈紀錄通過。

合併核對：來源提交 `1a14a22`，main整合內容無衝突，合併後再次跑710項Vue及636項非DB後端全過，180項DB測試仍明確略過；兩份發佈script全過，VS Release／FolderProfile重新產出CSMU成品，已核對HTML品牌、DLL位元及Portal最小設定。採購Word／截圖／證據、Configuration、Database與來源Local相對來源分支無差異。整體diff檢查唯一既有問題為歷史backend-full.sanitized.trx的空白／換行，為保留其manifest摘要不改原證據；排除此既有證據後檢查通過。沒有Git衝突、遠端推送或網站啟停。


## 2026-12-29 發佈Portal設定與Windows npm解析

盤點時working tree只有未追蹤PublishProfiles，分支為codex/generic-ai-case-analysis。基線VS資料夾發佈雖成功，但輸出缺appsettings.Local.json，來源Portal僅存在該被排除檔案，故不能以發佈成功推定可啟站。新增FolderProfile明確opt-in產生最小部署JSON，deploy/publish/Write-PortalSettings.ps1只取Portal，環境變數優先，缺值／解析錯誤一律通用訊息失敗，不輸出原文或複製初始化密鑰。

tests/PublishPipeline.Tests.ps1先紅（缺目標），後驗證預設不輸出、opt-in填值／只含Portal、環境優先、缺檔／空值／壞JSON拒絕。初次dotnet red另有telemetry registry限制，使用DOTNET_CLI_TELEMETRY_OPTOUT解決；不將環境失敗當產品測試證據。實際CLI publish又重現Windows引號中npm使%~dp0誤指ClientApp、npm-cli模組不存在；fixture新增wrapper相鄰marker先紅，再讓裸npm／npm.cmd不加引號、完整路徑仍加引號而通過。BuildPipeline亦涵蓋VS含空白路徑與adjacent Node、鎖檔還原、故意npm失敗、skip及缺入口失敗。兩份script最後完整通過。

VS18 MSBuild Build+DeployOnBuild與CLI dotnet publish Release+FolderProfile均實際通過，目標bin/Release/net8.0/publish。另在ignored獨立目錄驗證預設runtime-managed發佈無Local檔。核對成品Portal等於來源且只有該節／鍵、來源Local git diff為空、JS/CSS/entry/DLL位元相等、IIS web.config、49份SQL與4模型profile均存在，logs未含完整連線值。成品以--inspect-database且無Portal環境覆寫成功唯讀連線，不啟站／不改DB。既有Vite>500kB提示保留；未測IIS GUI／容器／遠端站台，不宣稱正式上線。README與維運文件同步更新，三份.ai保留舊歷史；未提交／推送。

## 2026-12-10 唯一交付文件與固定入口

使用者確認交出去的文件只會有唯一版，不需參考過去的產出版本。對外交付固定使用 `docs/technical/delivery/` 的三份無版號檔案；後續文件修訂直接維護此入口，不再以 V0.x 產製版本或文件沿革要求讀者查閱其他舊產出。內部歷程仍保留原日期與決策，這項規則不刪除產品的作答版本、規則快照或真實重測紀錄。

- [需求規格書](../docs/technical/delivery/AI虛擬助理技術案例分析系統_需求規格書.docx)：36頁，51項需求、3圖。
- [雛形驗證報告書](../docs/technical/delivery/AI虛擬助理技術案例分析系統_雛形驗證報告書.docx)：25頁，51項對照、4圖。
- [使用說明書](../docs/technical/delivery/AI虛擬助理技術案例分析系統_使用說明書.docx)：26頁，22個SOP、22圖。

移除規格與報告的版本記錄標題及表格、手冊首個版次表、三份封面和頁首版號及文件中繼資料版號。規格改以需求核定／驗收確認紀錄說明用途；報告移除「歷史版本」與「本版」等文件沿革，保留當次模型失敗、問題及初輪／重測數據，並把「前版箭頭」明確寫為作答版本增減箭頭。手冊刪除指向舊規格／報告及程式路徑的末段查閱依據，第8章改「功能索引」。

Word原生目錄重新更新，36／25／26頁逐頁全幅視檢；目錄48／39／30項全部正確。三份結構驗證均0錯誤，無追蹤修訂／註解；圖片位元摘要與來源相同，需求引用未改，外部文件XML及中繼資料無過往產出版號或舊文件引用。清理Word作者／組織中繼資料後確認document.xml未變。

更新技術與交付索引、原測試證據README之E06入口及三份.ai；保留內部原始文件及時間脈絡。新檔摘要：需求規格書 `a3953444fc1e0bb7016eca58527a616516c0e9690ee15ed037b37dc00fbe85ca`；雛形驗證報告書 `eb2478aa494dbc4eff647fde3a074c655cb042c2aa9ce5551fc56dac0404e87d`；使用說明書 `12b9455604ecdd42ba5feb2d38b0c76c06a0eff6f1bda7fced60e1431a840015`。

本輪僅文件編輯與驗證，未變更產品或驗收狀態，未重新測試API／DB／LLM、啟停服務、提交、推送或部署。

## 2026-12-09 會議修訂與本次交付驗證

本次依使用者會議決議，並以「目前 Markdown 已完成且由實作核對的功能」作為交付範圍。新版文件為需求規格 V0.2（36頁）、雛形驗證報告 V0.6（25頁）與使用說明書 V0.1（26頁）。前版保留，現行審閱以這三份為準。

依會議清除外部交付文件中的版本控制、舊機構／範本與無關開發敘述；規格保留51項識別與12項驗收案例。新增SOP手冊22流程／22圖（12新、10沿用），實際角色、輸入、步驟、確認、注意事項均核對。驗證報告第9章保留未結案與交付條件，未將待辦或未執行項目寫成成功。原文件及參考Word未改。

本次實際驗證：後端建置0警告0錯誤，816 xUnit全過，其中180項真PostgreSQL 18.6、636非DB，0略過；新schema執行49遷移，完成後清除。HTTP18組全過，採現行控制器與真資料庫、依現行Program配置的程序內middleware；8h期限用受控時鐘；案例20/min limiter在准入後終止，不執行模型action。沒有正式HTTPS或站台端到端結論。前端重新build成功，89檔710項Vitest全過。

瀏覽器現行情境78/78、0略過／重試，77.17秒；1461次合成API（1408 GET／35 POST／16 PUT／2 DELETE），0漏接或外部請求。主批次包含fresh兩份XLSX；先前另6項Excel子集與主批次重疊，不加總。教師完整B清單另補擷取1/1，不加到78。手冊7組擷取、78 GET、12新圖均無HTTP或頁面錯誤。全部無真實學生資料與站台寫入。

保留初次舊case-chat廣泛執行紀錄（28通過、19失敗、120未完成）；失敗主要為缺/packages fixture、已退役單階段提交／學生預覽／舊指引及工程權限斷言，不改產品恢復過期行為。新runner首次HTTP假域名造成secure context/crypto.randomUUID問題（74通過4失敗），改HTTPS合成域名後完整78重跑通過，未放寬斷言。

模型初輪16則四階段合成輸入：Breeze4、Omni4、Llama A格式通過，其餘7失敗。追加同設定整輪重測Llama A/C/D與Qwen A–D通過，Llama B仍provider_timeout180秒；另Qwen A單例診斷通過。共25筆呼叫結果＝16初輪＋8整輪重測＋1診斷，不是25獨立案例。引用解析成功仍可能語意錯誤；Omni A短引用掛多類、C重述通則、D3b錯置等未判品質通過。現行CaseClassificationCoverage函式重算每筆有效輸出，原始失敗與每輪時間／提示摘要保留，無改profile。

三份Word更新原生目錄後逐頁全幅視檢，修正規格兩個孤行頁及手冊目錄空白頁；OpenXML Office2021零錯誤，無修訂／註解／舊品牌與能源文字，清理作者與組織中繼資料。最終摘要：需求規格書_V0.2 `3ee474ab8b40c4acce5250d41ea2b1ff7be3e1a5a0ea417e9051a4932cc66bdf`；使用說明書_V0.1 `c2a3b230be72207eeffc9f2cd09efc102b3a8624fd59119e5923181740ee9a9f`；雛形驗證報告書_V0.6 `dbaaa58111cb7ad889930e87425270bcb81da974f4072bcf9467d96d35c79e6b`。

證據已保存 [delivery-20261209](../docs/technical/validation-evidence/delivery-20261209/README.md)，更新技術索引及三份.ai。無產品功能／提示改動、提交、推送、部署或網站啟停。未完成模型品質、正式環境、逐項覆蓋缺口與人工審閱均明列，不出具整體驗收成功結論。

## 2026-12-09 分類清單、滑鼠高亮與教師編輯圖 V0.5

使用者詢問文件是否涵蓋editable categories及mouse-over highlighting，並要求適當展開分類清單。核對需求規格AI-06已提分類維護與版本快照，但V0.4主文未清楚說明hover／click與編輯權限；原圖8-2a裁切只保留原文，未包含已選分類清單。新增 `docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.5.docx`，37頁、10主章、45小節、35表、11張嵌圖，保留V0.4。

第8.2–8.5節加入完整A14／B16／C6／D7分類定義、原文與已辨識分類清單、B5徽章移入時單一原文片段底線及點選引用說明、教師B1c名稱／說明／關鍵詞／啟用欄位。說明清單hover只讀定義、click複選高亮，選取不改標註或辨識數；教師維護、版本衝突、新分析用新版、既有分析／重試／正式快照保留原規則。完整B16項編輯清單另保留原圖，避免主文重複列同一分類目錄。

沿用V0.4隔離前端成品，核對JS／CSS位元一致及相關原始碼未改，本輪沒有重新build。兩組合成Chrome擷取各1項通過：學生9個GET、0非GET／pageerror；教師13個GET、0非GET／HTTP錯誤／pageerror，僅開啟欄位後取消。學生斷言涵蓋43項展開、4種實際選取代碼加父項、未選時hover僅B5一段底線、移開消失、click引用與未驗證狀態。首次hover圖提示右框被crop邊界裁掉，改以作答卡與提示的聯集範圍重拍後通過。沒有真實API／DB／LLM呼叫、規則保存或作答提交。

原圖與擷取／來源紀錄位於 `docs/technical/figures/prototype-v05/`，新ZIP共12 PNG、V0.5及原V0.4兩份manifest與README。獨立內容覆核確認權限／快照／三種互動及新舊測試描述一致；Word更新目錄／頁碼後逐頁視檢37頁，新增圖說與圖片同頁。OpenXML Office2021零錯誤，無追蹤修訂／註解，已清理作者／組織中繼資料。V0.5 SHA256：`758286578d4b35c51cbc0de095f8757399ac761ceba1731879420a994cfdf35d`。

同步技術索引與三份.ai。前版文件及參考原檔保留；沒有應用程式、提示、設定或權限變動，未啟停站台、重跑全套單元／DB整合、提交、推送或部署。分類與高亮圖只支持介面呈現，不替代模型品質與後端驗收。

## 2026-12-09 核心作答流程截圖與驗證報告 V0.4

依使用者要求擷取比登入更有價值的作答畫面，新增 `docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.4.docx`：34頁、10主章、42小節、35表、7張PNG。第8章六組畫面包含學生B階段輸入、原文四種分類與配對AI回饋、兩版文字差異、ABCD最新作答預覽、全班學習統計及個人時間軸；沿用前版的歷史模型案例、類別統計與PostgreSQL證據。原圖及 `capture-manifest.json` 位於 `docs/technical/figures/prototype-v04/`，另提供ZIP，皆不含真實學生資料。

擷取前確認7173未監聽，未為本工作啟動站台。以本分支原始碼隔離執行Vite production build，2121模組成功，保留既有bundle大小提示；三組既有fixture衍生的Chrome mock API擷取各1項通過。學生組9個GET、0非GET、無page error；ABCD預覽10個GET、0寫入，未點確認繳交；教師組16個GET、0未定義端點。所有瀏覽器API由合成資料攔截，無實際後端／DB／LLM呼叫或資料寫入，不以此宣稱正式端到端、模型品質或後端驗收。

圖說與獨立內容覆核核對辨識4／16、刪除11字／新增26字、來源A第3／B第2／C第4／D第1版、曾交2人與目前已交1人、12作答／4正式事件／2次繳交及3→6→4類。教師統計與個人時間軸屬不同作業；三組fixture亦非同一人完整歷程。第3章既有真實模型回覆與第8章指定合成回覆明確分開。擷取清單一處預覽圖高度由556修正為PNG實際557，主要圖檔尺寸與摘要均核對。

Word原生目錄／頁碼已更新，34頁逐頁視檢；新增圖與圖說同頁、續表重複表頭，統計介面細字可由原始PNG放大。OpenXML Office2021驗證零錯誤，7個嵌入圖檔、無追蹤修訂／註解，清理作者／組織中繼資料。V0.4 SHA256：`a53cc713072d5b3e8eb904179d4f29830def25d1454de766f459de5f74c4e79b`。V0.3與前份需求規格書、原始參考Word保持不變。

同步技術索引及三份.ai文件。擷取腳本、隔離建置與渲染暫存位於忽略的 `.codex-build/prototype-report-v04/`；本輪未修改應用程式、提示或設定，未重跑全套單元測試／DB整合、啟停服務、提交、推送或部署。下一步仍為文件審閱與另行安排固定版本的實際驗收。

## 2026-12-09 雛型驗證報告書 V0.3：辨識到幾類

使用者要求加入系統抓到的類別計數作教學統計，後續偏好用「幾類」呈現。保留V0.2，新增V0.3共28頁、10主章、36小節、35表。原L01–L12總覽加辨識類別數欄與歷史跨階段註腳，新增3.10–3.12說明現行定義、A–D類別分布及教師用途。摘要、版本記錄、結論、原生目錄及T06／T07來源索引同步。

以已接受annotations中的codes離線重算，每案去重，不計proposals／rejected或自動補父碼。12案依序為0／4／5／2／1／2／2／1／1／3／0／0類，共9筆接受標註、21組案例×代碼、16種代碼；依代碼字首為A6／B4／C3／D3。兩個獨立盤點及主程式重算一致。L03／L04／L08的跨階段碼保留，狀態8筆unverified、1筆unsupported，缺少歷史規則快照，不能換算16／43涵蓋率或解讀為學生已掌握。原始結果SHA256沿cbf8f58f521c990044b55cf6d527e0e0f7b3539f247d57e8b4b3bc86bc5b49b1。

現行程式與既有測試確認：同階段有效碼去重、原文範圍／文字／完整碼集合驗證，不補父碼；unsupported／misplaced可能仍計數。預設43碼（A14／B16／C6／D7）不是固定歷史分母。已有快照優先、空快照不回退；無快照的教師統計／Excel採系統預設，學生／正式版本畫面沿目前課程設定。箭頭沿同scope/stage n−1數量比較，不跳過未知且不比較百分比。合成Excel唯讀核對第2–5列為1／3=33.3%、0／3=0%、0／0百分比空白及pending分類值空白；明標writer人工fixture，非模型／DB端到端結果。

新增 docs/technical/validation-evidence/classification-statistics-20261209.json 保存來源hash、逐案與聯集、現行43碼名稱及規則／測試定位。獨立內容覆核無實質問題；逐頁視檢28頁，總覽12案同頁且『幾類』欄可讀，續表重複表頭、圖8-1完整。末頁10.3整節保留；補正E04與10.3互指而未列PNG目錄的定位缺口。最終Word欄位已更新，OpenXML Office2021零錯誤、無修訂／註解、僅兩張原有合成圖，作者／組織中繼資料清理。成品SHA256：`18cc8964e5926399aeb3dcba3228881286781b89abd715be788e668c679edb5a`。原V0.2保持不變。

同步技術索引與三份.ai文件。本次只做離線算術與文件／產物查核，未重跑應用測試、模型、DB、建置或容器，未改程式／設定／資料、啟停網站、提交、推送或部署。教師可由類別數回查相關內容，但正式教學效度仍待固定版本與共同判準驗收。

## 2026-12-09 雛型驗證報告書 V0.2：AI教學回饋證據

使用者要求引用教學回饋測試作為測試目的與驗證結果，並確認以AI教學回饋為主。保留V0.1，新增同系列V0.2，24頁、10主章、33小節、31表（含圖片版面表）。新增教學目的／證據方法與逐案結果兩章，保留既有功能、PostgreSQL、介面及待驗收內容，摘要與結論改為教學證據主軸。

唯讀核對教授規準整理、11/16至11/20評估與提示紀錄、ProfessorAlignmentLiveCheck合成輸入及原始JSON。11/16最終12筆傳輸均passed，引用9接受／22拒絕，與當日逐案記錄一致；依既有開發端觀察歸納10未符合、1部分符合、1單次符合，不計為模型準確率。六個L05／L06／L08／L09／L11／L12主案例逐字呈現合成作答與模型短摘錄，另列11/17 B計畫分類及11/20長文標註前後比較；後者只支持機械覆蓋改善。舊rubric-evidence-v3評分路徑不合併統計。

新增 docs/technical/validation-evidence/teaching-feedback-20261116-17.json 保存七個主案例的合成輸入、短摘錄、來源定位、原始檔SHA256及版本限制，摘錄皆與raw逐字比對且各不超過100字。11/16來源raw摘要為 cbf8f58f521c990044b55cf6d527e0e0f7b3539f247d57e8b4b3bc86bc5b49b1。raw沒有逐筆timestamp／promptVersion／prompt hash，日期與修訂系列只據當日文件定位；探測器額外system來源、L11空字串及L12前輪context與現行課內API的差異均明列。沒有引用真實學生答案、教授原始案例全文或12/02使用者指定D內容。

獨立內容覆核修正三處：合成聲明限逐字引用的作答與回饋；L05明確區分來源已知1/3事故日期與模型補出的15:30；L08引號改為原始措辭。Word更新目錄／頁碼後PDF渲染，逐頁視檢；末頁原僅四行，精簡重複來源說明收為24頁。最終OpenXML Office2021驗證零錯誤，無追蹤修訂／註解，僅保留兩張合成介面圖，作者／組織中繼資料清理。成品SHA256：`9781298d84df4505469ca2f72a51ba961c8a803b2b7503e58f2675026265b068`。V0.1、需求規格書及原參考檔摘要均保持原值。

同步技術索引與三份.ai文件；未重跑應用測試、模型、DB、建置或容器，沒有修改程式／提示／設定、啟停服務、提交、推送或部署。後續應固定現行模型／提示／程式版本，記錄實際API資料邊界與重複執行結果，再安排教師依共同判準評閱；未新增核定期限或驗收結論。

## 2026-12-09 雛型驗證報告書 V0.1

使用者詢問雛型驗證報告書意義並要求產出，已建立 `docs/technical/specifications/AI虛擬助理技術案例分析系統_雛型驗證報告書_V0.1.docx`，16頁、8主章、21小節，沿前份需求規格的A4／微軟正黑體／青色需求表／雙線頁首／原生目錄與頁碼。內容以12/01–12/09既有紀錄為基線，涵蓋4項功能案例及4項PostgreSQL資料與交易案例、桌機／手機合成圖、問題處理、待驗收清單、結論及E01–E10來源索引。

唯讀證據盤點核對40個DB／功能來源與20條品牌驗證來源，並直接查核兩份合成XLSX的七表／單表、作者及平台資訊。12/09的710 Vue／50 writer／2 Chrome數字引用歷程與計畫，現存Vitest快取只含檔級狀態且包含舊檔，不能證明逐項數量；未找到該批完整TRX／JUnit／逐案建置日誌，已明列保留缺口。12/01一般套件與隔離套件、12/02及12/03聚焦套件重疊不相加，DB略過不列通過。12/02的Omni實際A–D傳輸驗證只支持當時JSON／引用／完成狀態，不稱為四模型或臨床教學品質驗收；報告未收錄使用者指定原文。

PostgreSQL獨立章包括048非空升級與歷史保留、049範圍／NULL隔離及版本衝突、repeatable-read匯出與評分／歸屬、12/02實際引擎隔離schema的一項遷移checksum／SQL變更拒絕／rollback驗證。目標DB版本／設定本次未重新連線確認；SQL檔存在不視為現場已套用。Linux容器、備份還原、正式UAT、AI教學品質、SLA及容量仍待驗收；完整DB設計規格尚未建立。

文件內容獨立覆核通過，並將問題表Omni措辭收斂為「A–D傳輸完整性驗證通過」。首輪17頁視檢發現一頁只有章末兩行說明、圖表cell寬度未同步造成截圖重疊，已調整為16頁並重新逐頁視檢，全頁無剩餘剪裁／重疊／孤立標題問題。Word更新原生欄位後輸出PDF、Poppler渲染；最終OpenXML Office2021驗證零錯誤，無追蹤修訂／註解，只保留兩張合成截圖，作者／組織及舊列印中繼資料清理。成品SHA256為 `bed021db043b88eba1ea1447c1e97089920226b785ed094904f69336ce0792a2`；暫存與證據清單位於忽略的 `.codex-build/prototype-report/`。

本輪未重跑應用測試、建置、DB查詢、模型或容器，沒有修改應用程式、資料庫、原參考文件或前份規格書；未啟停站台、另作提交、推送或部署。技術索引與三份.ai文件同步，後續可依報告安排有固定版本及可留存結果的驗收。

## 2026-12-09 依參考 Word 起稿現行平台功能規格

使用者提供「耗能審驗系統電子化需求規格書(113年改版後)_RV2_6c.docx」，並確認新文件定位為「現行平台功能規格」。已建立 `docs/technical/specifications/AI虛擬助理技術案例分析系統_需求規格書_V0.1.docx`，共 37 頁、14 主章、35 小節、56 表、51 項需求識別及 12 項驗收案例。採參考文件的 A4、微軟正黑體、封面／版本記錄／原生目錄、章節編號、需求表與操作規則；能源業務、機關標誌、原作者及追蹤修訂不沿用。原文件內指示只作參考資料，不當作本次指令。登入圖來自先前合成驗證，不包含真實學生資料。

內容對照原始碼及既有規格，分開現行實作、歷史驗證與待確認／待驗收事項。獨立覆核修正三處：單元寫入限 teacher；歷程 `submitted` 篩選不含 accepted（「目前已繳交」摘要才含兩者）；管理員建帳號／授予建課資格、具資格者建課與課程負責人成員管理須區分。技術概觀中可誤解為任選 ABCD 舊版的摘要亦改為最新未刪除且分析完成作答，與現行後端拒絕非空 Selections 相符。未改應用程式行為。

文件驗證：51/51 需求均納入；主要索引 32 路徑及需求 70 個不重複來源全存在。首次 Word 開啟暴露 OOXML 屬性順序問題，依 OpenXML validator 修正後零錯誤；另修來源格線導致的過大行距、日期欄斷行與每組操作編號重設。隱藏 Word 更新目錄／頁碼並輸出 PDF，Poppler 渲染後分工逐頁檢查 37 頁。最後三處文字潤飾只改第 19、36 頁像素，兩頁重新視檢，其餘 35 頁與已檢版本逐像素一致；第 2–37 頁頁首亦逐像素一致。最終原生 DOCX OpenXML Office2021 驗證零錯誤、無追蹤修訂或註解、僅保留一張合成登入圖片；整理非視覺作者／組織及日期中繼資料，差異空白檢查通過。

參考原檔 SHA256 前後一致：`44a1638de320a5f310e8d4eaddc9c7b4a475ebb320e205b5bc1bdf50c250eabf`。成品 SHA256：`61ffd2035936cb09a569e9caf6c0919c5a90f762f2c1d6cfee0a06699364a018`。Word 更新後匯出覆寫舊 PDF 遇唯讀問題，改用新暫存檔名完成；未修改參考原檔。渲染與分析暫存留於忽略的 `.codex-build/spec-mirror/`。

技術索引、系統概觀、規格與交接同步。此次僅編製及查核文件，沒有重新執行應用功能測試、DB 整合、真實模型或 Linux Docker；前輪 710 Vue／50 writer／2 Chrome 紀錄在文件中明列為歷史基線。本次沒有啟停網站、操作真實資料、提交、推送或部署。後續依 V0.1 逐章審閱並補合成畫面；未定功能及服務指標不視為核定承諾。

## 2026-12-09 通用品牌與技術文件起稿

依使用者澄清，先在 main 提交既有 163 檔成果為 `3dc11bd93f3c5f882aa6b6daf5dd40899ef79e78`，再建立並切換 `codex/generic-ai-case-analysis`，未建立 fork。新分支完整品牌為「AI虛擬助理技術案例分析系統」、導覽短名「AI虛擬助理」。Vue 共用常數、登入／導覽完整 aria 與 title、初始 HTML／路由頁名、舊 Razor 及兩個 Excel writer 同步，登入示例改為 `name@example.com`。沿用功能、角色、API、DB、namespace、ABCD 領域與提示、四 profile、Data Protection 識別及機構信箱工具。

新增 `docs/technical/` 四份繁體中文初稿（索引、系統概觀、架構與資料流程、操作與驗證），含兩張 Mermaid、原始碼來源、資料／API／授權、AI 回合、部署與測試邊界。明列品牌通用化不等於領域規則全面通用化；舊品牌與決策保留歷史。README、規格、交接與本輪計畫同步。獨立覆核指出可信代理需使用 `__0` 陣列索引，以及項目平均／含調分暫算總分／公布總分快照應分開，已依實際設定讀取器與 SQL 修正文案。

驗證：既有登入測試期待先紅後綠（2項）；改名後全前端 89 檔／710 項通過。隔離 Vite production build 成功，保留既有大 bundle 提示。2 項既有 Chrome mock API 流程通過，含新頁名、登入返回、390×844 完整頁尾與無橫溢出；1440×1050 桌機及手機截圖均已視檢。隔離後端及測試專案建置成功，首次 sandbox testhost 90 秒 IPC 逾時，未執行測試；使用相同新 DLL 在允許 IPC 的環境重跑，50 項 Excel writer 全過、0略過。實際合成 xlsx 的兩個 author 與學習歷程資訊表均核對為完整新名稱；最初檢查假設固定 core.xml 路徑不符 OpenXML 產物，改讀實際 core-properties part 後通過。新文件相對連結與差異空白檢查通過；品牌獨立覆核無問題。

本輪沒有重跑 DB 整合、真實模型或 Linux Docker，沒有啟停／部署網站、操作真實資料或推送。品牌與新文件保留於新分支工作目錄，尚未另作提交；使用者要求的分支前 checkpoint 已完成。原受追蹤 Vitest 結果與未追蹤 Python bytecode 保留且排除成果。後續可依技術索引深化資料字典、API 契約與部署驗收文件；相關建議不視為新功能核定。

## 2026-12-09 通用品牌分支前的 checkpoint

使用者先要求通用品牌及技術文件，隨後指定先 commit，並澄清 fork 是指 branch。依序保留現有原始碼、測試、Docker 部署準備與文件為 checkpoint，再建立 `codex/generic-ai-case-analysis`；品牌改名及文件起稿安排在新分支。未推送遠端、改動模型設定、啟停網站或操作資料庫。

提交前重新執行 `ClientApp` 的 `node node_modules/vitest/vitest.mjs run --reporter=dot`：89 檔、710 項通過；保留既有 Vue 元件列舉警告。差異空白檢查通過，候選路徑與常見私鑰／token signature 檢查未發現新增命中；此檢查不代表完整安全稽核。既有受追蹤的本機設定保持原狀，未輸出內容。產生的 Vitest 結果及 Python bytecode 排除，保留在工作目錄；本次沒有重新驗證後端、DB、瀏覽器或 Docker。

## 2026-12-03 課程成績 CSV 改為真正 Excel

使用者澄清「找到了，是課程成績的 CSV 想要直接匯出 EXCEL」。盤點 GradebookPanel 原 CSV、GradebookController 原讀權限／計分及既有 ClosedXML 後，沿目前完整學生列與精確所選項目欄實作單表匯出。先前個案七表成果保留，沒有用新需求覆寫或刪除。

共用 GradebookSnapshot／GradeFinal，原 GET 保持原 JSON 形狀與 GradebookPolicy，POST export 只收 itemIds；空陣列不放大範圍、重複／跨課／缺項400，1000人／500項／250000格上限413。所有保存成績與全課總分由同一 repeatable-read 取得；原教師／TA（含限制登分TA）及封存課程讀權限保持，生成後重驗並鎖會員，audit只存筆數。Writer保留文字學號、0／未知、四種公布狀態、原生數值、凍結／篩選／欄寬，防公式注入，不量測字型。UI沿原api下載，取消過期scope回應、清除失權資料及可重試；不改計分／公布／Schema／LLM。

Writer 15項先紅後綠，DB/API 5項先紅後綠；合併原計分共32項全過，0skip，隔離schema清除。前端28項通過（新增13項先紅），最終合成Chrome5項全過，含1440／390px下載、精確篩選／空項／完整名單、未存輸入、封存TA、失敗重試／失權清除及原成績矩陣。第一輪Chrome因合成檔路徑不同而未讀到fixture，修正測試helper以repo根目錄輸出後重跑通過；合成xlsx 7107 bytes，原生型別／可載入／篩選已驗。獨立完整review無剩餘阻擋問題，桌機手機截圖視檢完成。

正常MSBuild／Vite更新7173，核對PID28700後hidden重啟PID9540；login／ready200、匿名新POST401/no-store、stderr0。實際 index-C_c3wE1I.js SHA256 0EE8C1A145E21D191423F9DA896E43AA55AA273D64D1887079D59634F9DE64FA 與成品一致。已同步gradebook、README、計畫及三份.ai；本機無Docker，Linux runtime未實跑，無真實學生資料操作、正式部署、commit/push。

## 2026-12-03 測驗與一般作業併入同份 Excel

先盤點現有五表匯出、普通線上 submissions/revisions、PDF/report_snapshot、仍啟用的 exams，以及其他 CSV。使用者確認採同份工作簿新增兩表，非另建匯出入口。CaseLearningExportReport 新增共用 metadata DTO 與 QuizRecords／AssignmentRecords，原 LearningExport 在相同 repeatable-read 依精確名單批次讀取；資訊表與 UI 明示一般評量跨本課活動，不以 case assignmentId 誤篩。audit 僅新增兩表列數。

線上依不可變 submission_revisions 及各版最新保存／已公布 grades；無正式版本保留草稿／未開始。PDF 只列目前紀錄，歸屬依歷史 report_snapshot；override 0 與個人公布 0 保留，不以目前小組或代交者推斷所有權。檔案版次不當正式次數，舊檔沒有逐版成績不套現分；exams 沿原唯一學生／考試與交卷鎖定確認 0／1，並行 version 不輸出為正式版號。純線下登分無提交，本輪不列。新增每表 20,000 列預檢與 writer 防線，超限不截斷；無全文、機密、Schema 或 LLM。

Writer RED 14 fail／21 pass 後 GREEN35；資料 reader 原4項 RED，再補不支援線上 group、較晚公布時間及 started-only 時間的 RED，最終5項 GREEN。覆核修正目前狀態與歷史快照區別，欄名改「目前繳交狀態」「已知更新時間」。最終合併96項全過、0skip（Learning32／writer35／分類29），34Vue與最終3Chrome下載全過，合成七表檔含兩表各3列；桌機手機截圖視檢及獨立完整覆核通過。測試 schema 已清除。

正常 MSBuild／Vite 成功（原 bundle 提示），核對本機 7173 後 hidden 更新 PID21912→28700；login／ready200、匿名 export401且no-store、stderr空。index-DHtlk1Vk.js SHA256 20A547117472A45F172CD1E38754EE09A05D220A11D2B37FB9B232C4B8A61426 與成品一致。Docker checker 改七表與按名稱定位資訊表，Python 語法通過；無 Docker/Podman，未宣稱 Linux runtime 已驗證。同步 README、匯出／部署文件、規格計畫與三份 .ai；保留既有未提交成果，未真實學生資料操作、正式部署、commit/push。

## 2026-12-03 歷史作答與繳交紀錄移除 Badge 底色

使用者要求歷史作答與繳交紀錄也移除紅色 Badge，隨即澄清保留紅色文字。僅修改 CaseClassificationCoverageBadge 樣式：透明背景、零內距／邊框／圓角，已分析紅字 #dc2626、深色 #f87171，未分析維持 muted。共用 span 與原命名保持，師生版本標題及正式階段頁籤一致；分類數、快照、百分比提示及非成績說明未改。

70 項 Vue 與 8 項既有師生桌機／手機 Chrome 全過；既有 E2E helper 更新為純紅字／透明容器期待，截圖停用轉場，未新增案例。驗證涵蓋未分析、0／0分母、歷史快照／階段切換、百分比、無新增 API；桌機淺色與手機深色截圖視檢通過。Vite staged／正式 build 成功（原 bundle 提示），7173 維持 PID21912，login／ready200、stderr空。實際 index-CL6HZhf8.js SHA256 166FF771EDAD4F4BDE87864741940D777A67511604AE191F097E08BF1D7BAF3F 與成品一致。規格與交接同步，保留舊決策沿革；無後端／DB／LLM／真實資料操作或 commit/push。

## 2026-12-03 時間軸移除彩色與分數 Badge

使用者要求「no color in the timeline, just red score number」，因此以 CaseLearningTimeline 局部色彩變數統一中性色，移除階段／正式事件色彩綁定，選取反白改灰色。數字容器改透明、無內距與圓角；只有已分析分類數紅字，箭頭維持中性，未知 — 灰色，深色模式另設有對比的紅字。分類數與緊接前版比較沿前筆實作，逐份標記、日期欄、尺寸及上下留白不改；其他頁面共用紅白 Badge 不受影響。

更新既有兩項 Chrome 樣式驗證，未新增測試案例。49 項 Vue 與 2 項桌機／手機合成 Chrome 通過，獨立 CSS review 無阻擋問題。正式 Vite build 成功（既有 bundle 提示），7173 維持 PID21912；login／ready200、stderr空。實際 index-Bsh6m5tY.js SHA256 B89C181196E0B195E8EC3FE153C3EDE081B7245BBBE5DB202B71C67A65C6D9D8 與成品一致。同步三份 .ai 與個案規格，保留先前色彩決策的時間脈絡；無後端／DB／LLM／真實資料操作或 commit/push。

截圖檢查發現原 0.16 秒背景轉場可能被截進深色畫面，因此既有兩處截圖加 animations:disabled；同一測試補核對穩定深色背景、紅字與中性箭頭，紅字對比至少 4.5:1。兩項 Chrome 再次通過，桌機淺色／手機深色截圖視檢完成。

## 2026-12-03 時間軸分類辨識數與前版箭頭

使用者在「涵蓋率接到時間軸」討論後指定簡單辨識數量與gain/loss/flat箭頭。沿原Bot與階段外框加入紅底白字數字及↑／↓／→，例如6↑、4↓、4→；使用既有distinct分類數，非自動評分。比較同scope、stage的canonical n−1，不跳過未知；首次／任一未分析無箭頭、完成0仍為0、等待／失敗／缺結果顯示—。已刪除保存版仍依原版本順序，模型／分類快照不同可能影響數字，不解讀為學習進退。

CaseLearningTimeline DTO加optional Attempts與CaseLearningTimelineAttempt，單批沿LearningHistoryRanks及ReadLearningCoverage取得全ABCD exactID/n/status/coverage，與頁面清單共用觀測時間與既有repeatable-read／授權。原文瞬時驗證但不進metadata；原100bins每階段／400桶及AttemptTimes由同批記錄重建，無額外N+1／Schema／LLM。前端用messageId而非重複timestamp索引，驗完整metadata再呈現；缺漏回原相容時間軸不猜數。44×36框以Bot14＋小數字標籤保留列高、日期中心、12px留白、正式事件及原地階段切換。

新4Vue／3DB測試先紅後綠。62相關Vue、27隔離LearningDB/API（含舊export）、29分類全過；19Chrome桌機手機回歸含新數字箭頭、精確同時刻ID、0／failed／pending／不跳版、正式事件與日期、選取及scroll保持、原Excel下載。4004attempt仍最多400桶；測試schema清除。另做UI唯讀review並修首次pending tooltip優先狀態說明，明暗截圖已視檢。

正常VS/MSBuild含Vue成功（沿既有bundle提示）。核對原7173PID18416後hidden重啟PID21912；login/ready200、匿名history401、stderr0，實際index-asb22p01.js SHA256 3F5BCF5129CFA2A3049D83F922420350E4B397E3F9C31447D4BFCCC41A131076與成品一致。同步三份.ai、個案規格及實作計畫，保留前述Excel等未提交成果，未commit/push、正式部署、模型或真實學生資料操作。

## 2026-12-03 教師個案分析學習歷程 Excel 匯出

依使用者完整開發需求先盤點Git HEAD761eef4及大量既有未提交成果，確認現有Vue/Npgsql多作業、全班／個別歷程、分類快照、ABCD package與舊Studio CSV；保留成果、不用舊規格覆寫。新增ClosedXML0.105.1（MIT），5表真正xlsx及metadata-only DTO，兩頁共用匯出按鈕和GET learning-export。沿已套用條件、不限分頁，個別完整ABCD，NULL精確scope；資料層共用原統計、版本排序／內容關係、分類distinct驗證和正式事件，單一repeatable-read，不重算第二套公式、不呼叫LLM。

原文僅於分類驗證瞬時讀取，不進report；正文、AI全文、評語、提示詞／profile及機密排除。正式事件精確對應當次來源messageID版號；分類缺快照明示系統預設，全停用與未知／零辨識分開。學號文字、日期UTC+8原生值、比例數值、無公式／外連、LF正規化、安全檔名。1000學生／20000版本／20000事件在讀payload前拒超限；同作答重試歷史未保存者不推造。

權限沿teacher/assignment/person，生成後fresh transaction再驗權及counts-only case_learning.exported audit，no-store。獨立review發現匯出403/404後頁面仍留資料，補scope-invalid與四項先紅後綠；同時把同文關係的逐列LATERAL全掃改等價分區LAG，保留parent優先語意。沒有改既有作業寫入流程或Schema。

驗證：24隔離Learning DB/API（16既有＋8新增）、29分類、22writer全過；涵蓋57人跨頁、20,001版本／1,001人上限、並發snapshot、不同scope／原修課、快照／預設／失敗／零、模型、精確package、撤權／audit及實際controller FileResult。689Vue全套通過後36項受影響再過；17Chrome含桌機手機真實合成xlsx bytes下載及既有時間軸／Diff／階段回歸，截圖視檢。OpenXML schema、重開／排序／篩選及typed cell通過。隔離schema清除，沒有模型或真實學生資料操作。

Docker原smoke延伸check-learning-export.py，僅一次性空stack建立合成師生，憑證stdin、cookie/tmp清除、真下載驗5表與型別。PythonAST／Shell語法通過；本機無Docker/Podman及WSL distro，Linux runtime沒有執行，文件明示待驗，不把Windows／CI設定當已驗收。

正常VS/MSBuild含Vite成功，既有bundle大小提示保持。核對7173 PID22840後hidden重啟PID18416；login/ready200、匿名export401/no-store、ClosedXML部署檔存在、stderr0。實際index-DJ0u1g3E.js SHA256 E63CB9A852298D412ED870395BF65C405A0D5C0ECA6126CA39CBB2A90CBD173F與成品一致。同步三份.ai、README、個案／部署文件及新增完整匯出文件／實作計畫，未commit/push或正式部署；舊歷程保留。

## 2026-12-03 A列上方增加未反白留白

使用者追加要求A列往下保留相同未反白空間。以.timeline-chart:not(:empty)增加12px padding-top，留白位於A反白之外，選取任一階段皆保持；空chart的formal-only不增加留白。原行內12px、日期中心與資料保持。沿既有2項桌機／手機Chrome驗證通過、截圖視檢及獨立review完成；無新增測試邏輯，Vite staged／正式build成功（原bundle提示）。7173 PID22840未重啟，login／ready200，實際index-BtoJqrO5.js SHA256 F0AE3C2A5F4D943C94F0F1A81DDE43364EF24F1807390D962C869871BBF4E230與成品一致。同步規格／交接，無API／DB／模型／真實資料操作、commit/push。

## 2026-12-03 時間軸反白留白與日期幾何對齊

使用者要求綠色反白有留白、時間軸置中並檢查日期位置。synthetic Chrome先確認A–D正常54px圖示／日期群貼齊78px列頂，上0／下24；新bbox斷言先紅。CaseLearningTimeline僅以.timeline-chart限定stage列padding-block12、正常plot54及sticky左右欄min-height0／stretch，達成上下各12px且列高維持78；date明示text-align:center。正式事件列不在chart內、舊range inline90px及超寬日期sticky維持，沒有改資料、日期分組、序號或選取邏輯。

39Vue及6受影響桌機／手機Chrome通過；更新原sample timeline流程驗證上下留白差≤2px與非超寬日期文字Range中心對圖示群中心差≤1px，另保留共享橫捲、日期可見、ABCD viewport、詳情與深色流程。獨立唯讀review無阻斷問題，桌機／手機截圖視檢完成。Vite staged與正式build成功（原bundle提示）。

既有7173 PID22840未重啟，login／ready200；實際index-BdjsjnkQ.js SHA256 C56A286023DE613802D836B9F0B582A527DEB5181EE43DA063269A53F5C34E2C與成品一致。無API／DB／LLM／真實資料操作或commit/push；三份.ai與個案規格同步，保留原歷程。

## 2026-12-03 分類辨識紅白 Badge、百分比提示與「歷史」頁籤

使用者要求分類數鮮紅、考慮mouseover百分比，隨後明確澄清紅底白字；又要求截圖中的「回饋」頁籤改「歷史」。CaseClassificationCoverageBadge已分析背景#dc2626／白字（4.83:1），未分析沿中性色。沿原span/title/aria，依既有identified／total用Intl percent最多1位小數，0/0顯示百分比不適用，未分析不顯示%。既有distinct有效分類與快照定義不變，不新增模型請求或巢狀互動元件。CaseAnalysisChat同步頁籤文案、nav無障礙名稱與學生操作說明；原view key及AI回饋內容語意保持。

更新既有Badge與頁籤測試期待、Chrome helper百分比／實際紅白色驗證，160Vue通過（3Badge、22計數、18packages、117chat），8師生桌機／手機合成Chrome全過，涵蓋明暗、所有階段／快照／版本、零結果與未分析、學生歷史頁籤及無新增API。Badge獨立唯讀review無阻斷問題，桌機淺色及手機深色截圖已視檢。Vite staged／正式build成功，保留原bundle大小提示。

7173維持PID22840未重啟，login／ready200；實際index-DkEf93nD.js SHA256 7DE2D18E3AC03A460376F1D15A9CD745D0553E755722642BC02438D41A464120與成品一致。無後端／API／DB／LLM／真實資料操作，未commit/push；三份.ai及個案規格同步，保留舊決策沿革。

## 2026-12-03 退役舊單階段繳交入口

使用者表示舊版繳交可退役。盤點確認舊單階段POST繳交／退回／完成／評語原已回409，教師常規審閱預設也是ABCD。此次移除CaseLearningStatistics／CaseLearningHistory的「舊版正式繳交」按鈕、導引後句與defineEmits，CaseAnalysisChat同步移除兩個legacy事件綁定；保留NULL範圍的ABCD計數說明。歷史動態仍會產生review／formal URLs、舊write書籤仍需唯讀相容，因此保留原CaseFormalSubmissions與target parser、資料保護及教師授權。未將NULL「舊版／未指定作業」範圍誤當舊功能刪除，不混算舊單階段與ABCD，也未更改API／SQL或清理資料。

更新既有舊入口測試期待及合成Chrome流程，141項Vue通過（117主元件、20歷程、4連結解析）；2項桌機／手機Chrome通過，覆蓋兩頁NULL範圍無舊按鈕、目前package連結／Diff及多作業切換。獨立唯讀review無阻斷問題，Vite staged／正式build通過（原bundle提示），diff check通過。既有7173 PID22840保持未重啟，login／ready200；實際index-DomBtOkK.js SHA256 F0F8DC0BCDB831634A6EDE835813C4010D59398FB377D7208149AD92477F30AD與成品一致。無後端／Migration／LLM／真實學生資料操作、commit/push，三份.ai與個案規格已同步並保留歷史決策。

## 2026-12-03 共用日期欄、逐份作答外框與同日事件橫排

使用者明確放寬一致線性尺度，要求每份作答各自一個階段外框、同日正式紀錄橫向並排，可將較早日期左移騰出空間，並將「事件」改「繳交次數」。CaseLearningTimeline 改以本地完整年月日（ordinal避免DST）共用欄位；每欄取各列最大圖示數預留寬度，日期間有最小間距與依日期差分配的剩餘空間。每個實際作答各一Bot／外框，不再雙圖合框或多筆數字收合；正式事件仍逐筆、同時刻沿API次序、Send下標取formalVersion，右總數只計submitted／resubmitted。五列一個橫捲viewport，sticky標籤／總數與focus留白；超寬同日欄日期靠左並sticky，舊彙總range分行保留高度。

原時間桶只有min／max／count，無法可靠把跨日多筆分到實際日期，因此CaseLearningTimelineBucket新增optional AttemptTimes；原LearningTimeline SQL同一scope批次加array_agg(created_at ORDER BY created_at)，reader讀取第七欄，保留重複時間。最多400桶不變，但timestamp總量為O(作答數)，不聲稱整體固定大小。原course／nullable assignment／student／非practice與教師授權前後檢查保持，無額外查詢、Schema／Migration、模型呼叫或重複歷程。前端驗證完整時間陣列並用stage＋實際時間＋同時間序號保存選取；舊缺明細資料保留可證實單／雙端點或明示範圍彙總，不插值猜測。新要求取代前筆嚴格比例與垂直碰撞分列。

後端4項時間軸回歸先紅後綠，16項Learning隔離DB測試全過，含同桶跨本地午夜、同時刻重複、4004份全部時間、scope／stage／page；schema已清除。前端12項新語意初測紅，最終19項時間軸＋20項整合共39項通過。14項合成桌機／手機Chrome通過：15份作答與7正式事件的日期分布、D同日兩個獨立外框、同日四事件同列、日期欄跨列對齊、正式版次、總數、連結、深色與ABCD scrollY保持。review補正超寬日期標籤後39Vue及6受影響Chrome再通過，新增手機橫捲前後MM/DD均位於sticky欄間的bounding檢查。最終獨立唯讀review無阻斷問題，桌機／手機與深色截圖視檢完成。

正常VS/MSBuild含前端通過，保留原bundle大小提示。核對原7173唯一路徑PID13844後hidden重啟為PID22840；login／ready200、匿名history401、stderr空。實際index-KiMgAhsI.js SHA256 E4FA321A296879A92AA52BB8FD084282D60EBB9E65F1AB13DD24E6ED813B0DCC與成品一致。只使用合成測試紀錄，未另開站台、正式Migration、LLM或真實學生作答操作、commit/push。同步三份.ai、個案規格與原正式時間軸計畫，保留歷史沿革。

## 2026-12-03 正式事件比例定位與簡單 Bot

使用者最新要求正式事件也在時間軸、助教圖樣簡單一些。CaseLearningTimeline 事件採與A–D同一domain、position與plot寬度，依真實timestamp決定x；52px碰撞間距不足時加入76px下方平行列，只改y。每筆事件仍獨立，保留同時刻原API次序、日期、類型、Send實際正式版次、精確版本連結與正式繳交總數。event ID key不含row／位置；formal-only以事件plot作ResizeObserver來源。此需求取代前筆等距橫列，不回復事件聚合。時間軸助教圖改Lucide Bot，原1圖／2圖／多筆加數字保持，其他TutorAvatar使用處不動。

六項語意回歸先紅後綠，最終23項時間軸加20項整合全過；涵蓋共用0／50／100位置、同時刻四列、60筆密集保留、formal-only實際寬度與選取、Bot數量及正式版次2／3／5／缺值。12項合成Chrome全過，新增desktop／mobile實際plot左緣與寬度一致、事件中心符合timestamp比例（1px內）、同日四筆上下不重疊；既有範圍連結、長評語、深色對比及ABCD scrollY保持。獨立唯讀review無阻斷問題，截圖視檢通過。

Vite staged／正式build成功（原bundle提示）。7173 PID13844未重啟，login／ready200；實際index-fBZWgluD.js SHA256 0B6BB4237843ABFB7E36ADA3451862584DB1F5D518C40E515F9D82A5BFAF09E3與成品一致。無API、SQL、Migration、LLM或真實學生資料操作，未另開網站／commit／push。同步三份.ai、個案規格及原時間軸計畫，保留歷史沿革。

## 2026-12-03 AI 助教圖示、事件位置及紙飛機下標

依使用者連續指示完成三項視覺調整：A–D timeline count1／2 分別顯示1／2個既有 TutorAvatar，count>=3 顯示1圖加數字；標記44×32維持日期間距，完整次數仍在 aria-label／title／詳情。使用者反映繳交／退回不易看到並確認維持時間序，將逐筆正式事件列移至 D 正下方、首末日期前；事件排序與無比例距離說明保持，取代前筆日期說明後的位置。重交依要求改與首次相同紙飛機，以該筆正式 formalVersion 作右下 subscript，圖例紙飛機₂；不把事件序號當版次，缺值不猜測。

39 項既有 Vue 通過；4 項桌機／手機既有流程通過並視檢單圖／雙圖／多筆、日期及正式事件。事件位置調整後4項另通過；最後紙飛機下標後39項Vue及2項正式事件Chrome再通過，確認第三個事件是正式第2版而非第3版、事件列緊接D、同日逐筆順序與範圍連結、深色對比及階段切換捲動保持。獨立唯讀review無阻斷問題，最後截圖及Vite build通過，原bundle提示保持。

7173 PID13844 未重啟，login／ready200；實際 index-CljwYOZv.js SHA256 B8582981FBA690335DF6B959D6A1B1832D4B8A8514846B7AFB5734A45CDD2ED3 與成品一致。只改前端視覺及相關既有驗證，無 API／SQL／Migration／模型／真實學生資料操作，未另開網站或commit/push。同步三份.ai與個案規格，保留前述決策沿革。

## 2026-12-03 同日正式事件逐筆呈現

使用者明確要求事件不要合併，讓同日繳交／退回／重交／退回各成一塊。CaseLearningTimeline 正式事件改 direct map，每筆 event ID 為穩定 key，不使用 cluster／比例 position／多筆圖例；保留同時刻原 API 順序、種類圖示及短標籤、MM/DD、該筆詳情與精確正式版連結。事件列置於比例軸後，明示依序及間距不代表時間差，窄畫面僅該列可橫捲。A–D 原比例圖、聚合、日期與右欄不變；正式總數仍僅 submitted／resubmitted。本筆取代前述正式事件聚合規格。

整合測試先因四筆合併為一塊而紅；元件七項語意回歸亦先紅後綠，最終 19 項元件與 20 項整合全過。12 項合成 Chrome 全過，包含同日四筆逐筆點擊／日期／順序／個別連結、手機末筆橫捲可達、只顯示選取事件、長評語捲區、深色對比及 ABCD 切換保留詳情／scrollY。獨立唯讀 review 無阻斷問題，桌機與手機截圖視檢通過。

Vite staged／正式前端 build 成功，原 bundle 大小提示保持。7173 PID13844 未重啟，login／ready200；實際 index-QO9MbQ6B.js SHA256 D7A406B231EB4E3CB352BEC3F18761C3E7AAFF671AC6EC215CCC241A1C0B08CB 與成品一致。無後端、SQL、Migration、模型呼叫或真實學生資料操作；未另開站台、commit/push。同步三份 .ai、個案規格與原正式時間軸計畫，保留舊決策時間脈絡。

## 2026-12-03 時間軸標記下方日期與右側總次數

依使用者附圖補上 MM/DD 日期與列總數。CaseLearningTimeline 依本地完整年月日判斷同日，單日只一個標籤，跨日密集群顯示兩行起迄日期；原完整年份／時間詳情保留。ABCD 各列右側總數加總所有 count，正式事件列只計 submitted／resubmitted，不把審閱算繳交。日期寬 44px、聚合間距 52px、端點 24px 留白與右側 64px 總數欄共用對齊；階段代碼／總數與時間線對齊。沿現有 timeline／events，不新增查詢、資料、Migration 或模型呼叫。

四項新語意測試及加強間距回歸先紅後綠；18 項時間軸與 20 項整合測試全過。12 項合成 Chrome 全過，新增日期與標記數對應、MM/DD 格式、正確作答／正式繳交總數及桌機／手機 label bounding 檢查；最終 CSS 對齊後 2 項階段切換流程另通過，保留選取、scrollY 與無水平溢位。獨立唯讀 review 無阻斷問題，截圖視檢通過。

Vite staged／正式前端 build 成功，沿原 bundle 大小提示。既有 7173 PID13844 未重啟，login／ready200；實際 index-BK1sBQHY.js SHA256 FDAE6978B6D4A8C226439272DA144BB219C953619695342C98F612A0E972D0C3 與成品一致。未讀寫真實學生作答、另開站台、commit/push；同步三份 .ai 與個案規格，保留舊歷程。

## 2026-12-03 正式繳交與評閱事件加入同一時間軸

使用者認為獨立「正式繳交時間序列」重複，改將正式繳交／重新繳交／退回修改／確認完成顯示於既有個別時間軸。CaseLearningHistory 移除舊區塊、文案映射與 CSS，把既有 events 傳入 CaseLearningTimeline，event-link slot 沿既有 target 保留每筆正式 package 的精確課程／作業／學生連結。無後端／SQL／資料表／模型改動。

顯示軸採作答首末與有效正式事件時間聯集，避免最後作答後的評閱被錯壓到作答端點；軸端標活動開始／最後活動，擴展時保留原作答首末。這項後續要求取代前筆「顯示尺度僅限作答首末」；後端 timeline DTO 定義不變。事件用現有 Lucide 圖示與主題色區分，密集事件合併但保留每筆、同時刻維持 API 順序。選取詳情含日期、版號、教師、評語及連結，260px 上限可捲；跨階段同值回應保留選取與高度。文字仍採 Vue escaping。

新增整合回歸先紅後綠；時間軸六項新事件測試亦先紅後綠，含事件種類、範圍前後擴展、僅正式事件、同時刻、60 筆密集完整保留及同值選取／安全文字。最終 34 項時間軸／歷程加 17 項 tooltip／原文／Diff／作業範圍測試全過，共 51 項。12 項合成 Chrome 全過；視檢後修正連結與日期相黏、事件標記高度及深色選取對比，4 項受影響流程最終皆通過。新對比檢查最初捕捉既有 .16 秒主題背景 transition 的中間色，改以 expect.poll 等待穩定後驗 >=4.5；不是略過對比。亦驗事件末筆鍵盤焦點、詳情捲區、原地切階段 scrollY 與已選內容保持。

獨立唯讀 review 無阻斷問題，桌機淺色／手機深色截圖視檢通過。Vite staged 與正式前端 build 成功，保留原 bundle 大小提示。既有 7173 PID13844 未重啟；login／ready200、匿名 history401，實際 index-C0Yhh4WD.js SHA256 4A02284B0C0563CB128C0ED1F4FA240D5124FA5174D9A6D5B66F7CDC1FF2B2FD 與成品一致。未另開網站、套 Migration、查閱／寫入真實作答或呼叫 LLM、commit/push。同步三份 .ai、個案規格與本次計畫，保留舊歷史。

## 2026-12-03 個別學習歷程比例時間軸與模型資訊tooltip

依使用者最新圖片與說明，保留模型資訊為tooltip，加入依首次／最後作答比例呈現的個別時間軸，ABCD只換列表並保持viewport。新增LearningModelDetails與CaseLearningTimeline，統計列表／個別卡使用共用資訊按鈕；沿用metadata不刪改歷史。時間軸四列共享完整course／assignment／student範圍，位置依真實時間，手機密集點合併保留count與實際起迄，單點置中與空資料說明明確，不表示成績／學習效果。

LearningHistory新增可選timeline DTO與單批metadata SQL，在repeatable-read及原教師授權前後核對內讀取user-message時間，最多100bin／階段，共400；涵蓋等待／失敗／刪除，排除practice／其他範圍。3項新DB測試先因缺timeline紅，再實作後15項全部學習歷程隔離DB回歸通過，包含4,004筆作答聚合至400區間仍保留全筆數、跨階段／頁碼範圍一致、空／同時刻及範圍排除。未呼叫模型，group_test_ schema已清除。

跳頁根因為CourseDetailView的CaseAnalysisChat key包含URL stage；ABCD RouterLink會重建整個視圖。改local selectedStage與button，只清版本區，保留學生／正式事件／圖／控制列；必要min-height僅保留viewport所需高度，不永久保留整份20筆高度，不以scrollTo拉回。新深連結不誤帶原階段messageId，generation／Abort防過期回應，401／403／404階段讀取失權時清summary。原正式歷程、分類覆蓋率與Diff維持。

Tooltip5項、timeline7項與history新回歸皆先紅後綠；150項相關Vue批次通過。獨立review找到同值timeline新物件清除選取可能改上方高度，新增1項先紅後綠並改按marker.key保留／更新選取，受影響32項全過（與150項重疊不相加）。10項Chrome桌機1440／手機390全過，涵蓋長20筆→短1筆→空→2筆時scrollY在2px內不變、URL不改、父config只載一次、模型tooltip換行與範圍；最後2項重跑另驗選取標記及軸範圍不變、載入中手動捲動不被拉回。明暗既有流程及時間軸／tooltip截圖視檢，獨立覆核無剩餘阻斷問題。

正常VS/MSBuild含前端完成，保留既有bundle大小提示。核對原唯一7173 PID340專案路徑後同步前後端hidden重啟PID13844；login200、ready200、匿名history401、實際index-C_9vuWhf.js SHA256 0D54640245D4C8BC840F64D243C8E649873851C4699712E58492AF3FA6748E9F與成品一致、stderr空。無正式Migration、真實學生資料寫入／模型呼叫、另開網站或commit/push；重啟Raw暫存清除，持久歷史保持。同步三份.ai、個案分析規格與本次計畫，保留前筆分組需求與歷程。

## 2026-12-03 學習歷程區分已交與未交學生

依使用者要求，CaseLearningStatistics新增兩組切換／全班人數與選中樣式。已交依本課本作業正式package次數>0，包含returned；草稿／分析及其他作業提交不算本作業已交。原summary handed保持submitted＋accepted，改可見名稱「目前已繳交」並說明；查詢／分頁／scope及個別連結沿用。後端只在既有status allowlist及filtered CTE增加hasSubmission，SQL分頁前套用，不新增Schema、Migration或DTO。

新前端切組及預設回歸先紅（3失敗、11通過）後綠；133項相關Vue通過。新DB回歸先因未支援hasSubmission回400而紅，最終12項學習歷程／權限／scope等隔離DB回歸全過，5名合成學生驗returned／accepted／submitted、draft-only、other-assignment-only、搜尋、三頁分組及summary不變，未呼叫Provider；group_test_ schema已清除。Chrome fixture改為真正按status/search/page篩選，8項桌面／手機流程通過，包含新2項分組流程；主色樣式後重跑2項通過（不重複加總）。四張明暗／桌機手機截圖視檢，頁面無橫向溢出，表格沿原橫捲。

獨立唯讀review無阻斷問題。隔離build、正常VS/MSBuild含Vite成功，保留既有bundle大小提示。為避免新前端hasSubmission被舊後端拒絕，核對原唯一7173 PID13836／專案路徑後同步建置並hidden重啟PID340；login200、ready200、匿名統計401，實際index-B7BdH99p.js雜湊CBEF6AF763A3BB8D628BE1712E9D2D9A947EFB97639F1495A5684851BB5D26F0與成品一致、stderr空。未另開站台、正式migration、真實學生資料寫入／模型呼叫或commit/push。重啟清除Raw記憶體，持久歷史保持。

更新三份.ai、個案分析規格與本次計畫，保留舊摘要／分頁與部署歷程。

## 2026-12-03 重開機後恢復 7173

依使用者要求，讀取持久文件、Git狀態及啟動設定，確認7173無listener，以既有Debug成品／專案content root／Development hidden啟動PID13836。驗證127.0.0.1及::1僅該PID監聽，HTTPS login200，啟動stderr空。未重建、套Migration、呼叫模型或改產品功能；更新agents執行狀態與本歷程，規格無改動。

## 2026-12-02 Docker 可移植性與部署文件準備

依使用者要求檢查九項 Docker 準備，先盤點後確認原專案無 Dockerfile／Compose，仍沿既有 .NET8／Vue／Npgsql／PostgreSQL／Ollama。新增多階段 Dockerfile、預設拒絕的 .dockerignore、Compose、外部 DB overlay、無密碼 .env.example、秘密產生／DB 初始化／備份／空目標還原／合成 smoke 腳本、TLS proxy 範例與部署手冊。未引入 EF、Kubernetes、內建 GPU 或新學習資料表。前端 Node22、runtime UID1654，DB 非超級使用者；PG18 volume 掛 parent path，另保存 DP keys。Local 檔依既有要求仍 tracked，但不進 Docker context／publish。

新增 DeploymentConfiguration／DeploymentHealthChecks，接 Program 與 CaseChatModels：secret files 後 env 覆寫、固定 DP ApplicationName／路徑、明確可信代理、匿名最少 live／ready。四 profile 的 endpoint 切換保留各自 payload／採樣／模型參數。ready 不依賴 LLM，三秒上限且核對 migration 集合與 checksum；不隱含正常啟動自動 migration。

MigrationChecksum 對新 ledger 使用 LF canonical，接受原 raw／LF／CRLF 及五份經 HEAD canonical 核對的歷史 mixed 雜湊，綁定檔名與內容；不回寫舊 ledger，實質 SQL 改動仍拒絕。沿 DatabaseMigrator 的 transaction／advisory lock，.gitattributes 增 SQL／sh／Dockerfile LF。最初回歸先紅（30失敗、6通過、1 DB略過），實作後補 readiness 新版 ledger 測試先紅（40通過、1預期失敗、1略過）再綠。

最終隔離 build 0 warnings／errors，完整後端586通過、154 DB opt-in略過。另以隨機 group_test_ schema 執行1項真實 migration整合通過：舊 CRLF ledger 換 LF重跑不改列、新 checksum canonical、失敗 SQL 整筆 rollback、實質更動拒絕；fixture已清除 schema，無正式 migration。隔離 Release publish核對 DLL、49份SQL、4份模型設定、SPA index與其JS存在，Local不在成品。前端以對齊Docker COPY的隔離來源、既有套件與Node24.22.3建置通過（原bundle大小提示保留）；首次因隔離目錄無node_modules解析失敗，連結既有套件後通過，沒有修改產品依賴。

五份 shell 逐檔 bash -n、Compose／external overlay／CI YAML靜態解析與部署約束檢查通過。獨立 review 找到並補正：Vite跨目錄共用JSON需COPY至frontend stage；Postgres初始化暫存socket不能算ready，改TCP probe；ready拒絕較新DB ledger；smoke明確驗CSRF200、真實DP key checksum還原與SPA資產。CI固定Node22並新增Linux合成Docker build／health／migration／bytea與key備份還原腳本，無push或遠端workflow觸發。

本機確認無Docker CLI／Engine、無WSL發行版；**實際Docker context、image build、容器權限／網路、backup／restore仍未實跑**，不可將靜態或Windows結果當Linux驗收。部署手冊列完整新裝、更新、外部DB TLS、同機／遠端Ollama、秘密與備份限制；.NET8於2026-11-10結束支援，正式發布前另需升級與回歸，不暗中升級本專案。

原7173 PID20724專案路徑及login200唯讀核對保持；未停止／重啟／另開網站、無真實學生資料讀寫／模型呼叫、無正式環境部署、未commit/push。同步更新三份.ai、README、Ollama說明、實作計畫與部署手冊；保留先前歷程與未提交變更。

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

同步更新三份 .ai、個案分析規格、多作業實作計畫及逐檔文案對照；保留既有決策時間脈絡。

## 2026-12-02 版本階段分類辨識 Badge

使用者要求 ABCD 標題旁顯示 distinct 有效 Tag／階段有效分類總數，並確認位置為所選版本階段標題及正式繳交頁籤。新增共用 classificationCoverage helper 與 CaseClassificationCoverageBadge，沿用原文 validateAnnotations、版本 ruleSnapshot／config fallback；排除停用／缺父或停用父碼子類及 A2c/B2c，不補父碼、不受標註選取影響。PhaseAnnotatedAnswer 標題及各版本入口傳入明確 hasFeedback，無完整同輪 assistant 顯示尚未分析，完成空結果顯示 0/N，零分類設定顯示 0/0。正式快照以伺服器僅允許 completed 建立的不變量識別已分析；StudioFeedback 維持原 answerVersionId 與完成狀態門檻。固定說明涵蓋率非正確率／成績。

helper／Badge 25 新測試先紅後綠，Phase 整合新增 1 項先紅後綠，師生／歷史／正式入口新增 7 項整合，最終 83 檔共 631 項前端全過。8 項師生 1440／390px Chrome 全過，驗證版本快照、0/N、0/0、尚未分析、兩處 Badge 一致、分類選取不改數字且無新增請求。第一輪正式快照測試錯放不可能的 null feedback，依 Packages.Write 已完成前提修合成 fixture，產品契約未改。截圖視檢無橫向溢出，獨立 review 無剩餘問題，Vite build 與 diff check 通過；既有 bundle 大小／Vue 測試警告保持。

7173 login200，實際 index-CMOIrHLI.js 與本機成品路徑及 SHA256 fc9fc48bd033347fa5d0128be98defceb66649fe797e56ddaf18f3da6ef2532a 一致。只更新前端、測試與三份 .ai／chat 規格／計畫，無新增 API、LLM、後端、DB 或真實資料操作，無服務重啟或 commit/push。

## 2026-12-02 移除兩個底線快捷操作

依使用者附圖刪除 PhaseAnnotatedAnswer 的「全部加上底線／清除底線」、專用 selectAll／hideAnnotations 函式及無用樣式；保留 clearSelection 與原有其他操作。同步既有 Vue／Chrome 流程改走保留的分類選取或原文頁籤，沒有新增產品測試。首次 Vite 從根目錄執行誤用 cwd，修正為 ClientApp 後建置通過，無產品編譯問題；既有 bundle 大小提示保持。更新三份 .ai，不涉及後端、模型、DB、真實資料或服務重啟，未 commit/push。

48 項既有元件測試通過；20 項受影響桌面／手機 Chrome 案例分批全數通過，保留多階段選取、原文、引用範圍、tooltip、深色與歷史分類快照。回歸另遇既有舊階段提醒、分類編輯入口及單階段快照入口期待，依現行元件／單元測試改為不存在提醒、齒輪選單及明確歷史深連結，沒有改產品或放寬證據驗證。node語法、diff check與截圖視檢通過；7173 login200、JS路徑／SHA256與最新成品一致。

## 2026-12-02 模型測試說明移至 placeholder

依使用者連續兩項指示，CaseAnalysisChat 的 Raw placeholder 改為指定完整用途文字，並刪除上方 data-raw-purpose 段落。同步既有 Chrome 驗證新位置，並將其中過時的教師成功回覆無效能期待調整為前筆已核定的保留效能；學生與原始工程封包隔離保持。145 項相關 Vue、3 項 teacher／student／administrator Chrome 流程及 Vite build 通過，既有 bundle 提示保留。只改前端文案／說明位置及測試，更新三份 .ai，未新增產品測試、呼叫模型、寫真實資料、重啟或 commit/push。

## 2026-12-02 Omni D 輸出上限診斷、ABCD 實測與教師效能

依使用者授權，以指定作答查詢匹配紀錄的狀態／長度及原請求快照；作答與模型原文均未寫檔或文件。昨日同 prompt 曾 stop，今日失敗為 provider_failed。對既有 Omni 服務重現：207 字、3949 input tokens，66.84 秒／8192 output tokens／done_reason=length，JSON 未完成；81 次證據輸出中同一證據重複 80 次，確認為生成循環。原輸入容量沒有超限。

僅 Omni 新增 UseFixedCaseAnnotationSlots=true，短作答沿用固定分句 schema 與 Normalize；不放大 token、關閉驗證、接受部分輸出或改其他模型。模型提示保存的最小組合預檢同步固定欄位格式。成功／失敗效能原被 engineering UI gate 隱藏，恢復一般課內教師／助教；controller 重驗課內角色才回 safe diagnostic，原始封包仍 engineering。CaseChatFailure 增加安全模型名與 Clean(performanceMetrics)，截斷／空回覆保留數據，缺值依 AvailableFields 顯示未提供。

修正後同一 Omni 實測 A／B／C／D：A 15.58 秒、input 5248／output 1661；B 7.89 秒、4548／898；C 19.93 秒、4453／2402；D 11.74 秒、4282／1384。四者皆 stop、JSON／固定欄位及原文引用驗證通過。ABC 使用合成作答與本課設定，D 使用指定原文及失敗輪快照；未代寫課程資料或正式繳交，這只驗傳輸完整性，未宣稱臨床內容正確。

教師 UI 先紅後綠，598 項全 Vue 通過；safe diagnostic controller 先紅後綠，151 項聚焦後端／隔離 DB 回歸全過，schema 已清除；桌面／手機失敗效能 Chrome 2 項通過，原階段選單 2 項通過。Chrome 初次因測試誤用關閉按鈕名稱超時，改為既有「關閉效能資訊」後通過，無產品關閉缺陷。後端 sandbox testhost socket 超時，改 elevated 本機 vstest 後正常；不改測試逾時或產品限制。新增 Omni 分句 32 項回歸全部通過，涵蓋四 profile×ABCD、單句與原文位置、缺／重複／未知欄位、保存最小輸入容量邊界。獨立 review 發現 Normalize／Parse 驗證錯誤遺失效能，三項先紅後綠補齊；修復後多呼叫指標不重計數，review 覆核無剩餘問題。最終全套一般後端 516 通過、135 DB opt-in 略過、0失敗；與前述151相關套件有重疊，不相加。

正常 VS/MSBuild 含 Vite 完成，核對原唯一7173 PID33892專案路徑後停止，原bin hidden重啟 PID24612；login200、實際 JS 路徑／SHA256 相同，四 profile 檔案與source一致，只有Omni fixedSlots=true、原輸出8192保持，其他三者false/4096，stderr空。無Migration／歷史改寫／真實課程代存、未commit/push。重啟清除Raw暫存，持久歷史保持。同步三份.ai、chat／Ollama規格及會議交付更正。

## 2026-12-02 分類說明四欄清單

依使用者附圖「make this four columns」，將 CaseClassificationRules 的四階段 section 包入 grid，清單模式加寬至 1440px，依容器寬度呈現四／二／一欄；單項表單保持原尺寸。只改前端結構與 CSS，同步交接、規格及交付補記。

3 項既有分類元件、2 項桌面／手機 Chrome 流程及 Vite build 通過；另以合成長分類名稱檢查 1440／1100px 四欄、900px 兩欄、390px 單欄，確認無橫向溢出、編輯／返回焦點正常且無寫入請求。桌面與手機深色截圖已視檢，獨立 review 無問題；7173 login／JS 200，實際 bundle 路徑與 SHA256 等於新成品。既有 bundle 大小提示保留；未新增產品測試、重啟服務、變更 DB／模型、commit／push。

## 2026-12-02 階段選單文字調整

依使用者要求將選單「階段提示詞」更名為「修改階段說明」，同步既有 Vue／Chrome 預期文字及交接、規格、交付補記；先切階段再編輯的行為不變。25 項 Vue、2 項 Chrome 桌面／手機流程與 Vite build 通過；沿用既有 bundle 大小提示。更新 7173 靜態成品，未重啟服務或 commit/push。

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

本輪首跑 Chrome 的兩項分類視窗版面斷言未計入既有 header padding，確認原因後改按標題內容邊界比較，重跑八項全過；產品原位置正常，沒有為測試取消留白或放寬右上角要求。同步三份 .ai、12/01 交付補記與本次計畫。

## 2026-12-02 使用者授權的單一帳號密碼重設

最初指定 Email 在現有資料庫查無帳號，唯讀查詢找到同名既有帳號後由使用者確認正確網域，才執行重設。使用者指定本次密碼，作單一帳號維護，不修改產品一般建立／變更密碼的 12 字元規則。沿用 PBKDF2 PasswordHasher 210000 次設定，不將密碼或雜湊保存到文件、工具原始碼或稽核 metadata。

忽略目錄內維護工具鎖定唯一且 active/local 的目標，核對登入 Email，使用既有雜湊條件避免覆蓋其他修改；交易僅更新一筆憑證的密碼雜湊、失敗次數及鎖定時間，並新增一筆 account.password.reset 維護稽核。提交前比對所有其餘帳號／憑證欄位一致，提交後以 PortalAccountStore.AuthenticateAsync 驗證成功，再讀取並核對最終持久化雜湊。工具建置 0 警告／0 錯誤，執行 exit 0。未變更角色、課程或學習資料，未重啟服務或執行模型；未宣稱瀏覽器驗收，未 commit/push。同步 agents 交接；產品行為未變，elearning 規格保持。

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

主要檔案：CaseModelPrompts／CaseAnalysisChat.ModelPrompts／CaseChatPrompts／OllamaClient／CaseFeedbackText／Rules／Turns／DTO／Controller、CaseModelPrompts.vue與父元件、Configuration/CaseAnalysis/system-prompts.json、047、對應測試與PortalSmoke upgrade；README、chat、Ollama、角色及.ai文件同步，保留前輪未提交與舊決策日期。

## 2026-11-30 清除舊獨立繳交，正式作業只留彙整（現行）

使用者明確要求刪除先前各階段獨立繳交紀錄。已於目前7173對應DB一次性交易刪除2筆case_formal_submissions及4筆case_formal_review_events；兩表現為0筆。保留1份case_formal_packages、4個階段快照及1筆整份審閱，所有ABCD分析／AI回饋、課程、成員、其他作業、成績、規則及audit資料保持。

教師移除「舊階段繳交紀錄」入口，正式操作只顯示整份彙整及AI草稿。學生一般回饋不再顯示空白的舊單階段交件區塊。舊資料表／唯讀API及無效深連結處理保留相容性，舊寫入HTTP409不變，不重建舊資料、不把草稿當作繳交，也不將失效舊連結自動跳到其他版本。此節取代前文「舊phase資料持續保留」的現行效力，保留舊日期決策脈絡。

這是明確授權的目前環境資料清除，不寫成會自動刪其他環境資料的Migration；不新增一般刪除API或放寬既有歷史保護。

先查筆數及外鍵（只有old reviews引用old submissions），再交易試刪後rollback；正式交易於public、核對預期2／4筆與外鍵、鎖定兩舊表、只暫停舊review immutable trigger，依序清old reviews／submissions並恢復trigger，13張保留表前後指紋一致才commit。未停用FK或整份trigger，最終舊表0／0、彙整1／4／1。未輸出答案或連線憑證。

UI入口回歸先紅後綠，543全Vue、20Chrome合成師生桌面／手機及Vite建置通過，舊元件唯讀／分類回歸改由元件直接測試、沒有保留已移除的入口供測試點擊；有效彙整歷史及交件／退回／重交／確認保持。7173提供最新bundle、登入200，diff check通過，既有bundle大小提示保留。無後端／Prompt／Migration變更、真實代交／代審、commit/push，保留原dirty工作區。

文件同步packages／chat及.ai三份文件，舊資料保留政策由本輪明確刪除要求取代。

## 2026-11-30 繳交狀態色彩與未交停用（現行）

依使用者要求，正式繳交名冊以文字＋色彩區分：首次已繳交藍、重新繳交紫、已退回橘、未交灰、既有已確認完成綠，淺／深色皆適用。重交為status=submitted且version>1的顯示投影，退回／確認完成以目前狀態優先，未新增API或DB狀態。整份版本選單文字與所選版本狀態同步，保留原交件／審閱流程。

未交學生留在名冊、計數及篩選，正式名冊按鈕及正式檢視的共用學生下拉選項停用；舊phase名冊也停用當階段未交列。教師仍可在「學生AI草稿」選這些學生查看已有AI歷程，不以正式未交隱藏其草稿。已有交件與歷史版仍可選，既有來源／權限不變。

CaseFormalPackages、CaseFormalRoster與共用選單顯示補強，新增純呈現caseSubmissionStatus工具及theme狀態token，保留既有整份選版純文字、教師試用與權限。新行為先紅後綠，543全Vue、20Chrome合成桌面淺色／手機深色及Vite建置通過；每種badge計算色均不同，未交原生button／option.disabled及草稿仍能選已驗。首輪Chrome option的toBeDisabled判斷與DOM不符，改驗原生disabled property，沒有改產品遷就測試。7173提供最新bundle，既有bundle大小提示保留；無後端／Migration／Prompt或真實資料變更，未commit/push。

## 2026-11-30 教師AI試用保留對話、教學規則直接生效（最新更正）

依使用者本輪明確更正，取代先前「測試專用、確認才套用」構想：右側教師AI試用保留ABCD階段、AI對話及每次選模。一般本課教師／助教可以建立及送出Raw，學生及跨課不得建立或送出；登入及實際課程／功能授權、回覆前重驗、限流、所有人隔離與暫存生命週期保持。刪除仍只清本人暫存，退選後也能清除。管理工程入口保留，詳細封包／錯誤診斷仍需Administrator＋engineering=true＋本課staff，不因恢復教學對話開放。

沿現有課內版本化教學回饋／分類標註補充modal及逐項分類編輯器；儲存後直接生效於本課同階段學生下一次分析及教師試用，不新增測試草稿／發布／套用流程。按鈕明示「儲存並套用至本課」，說明跨模型共用本課同階段規則、其他課程不受影響。歷史回饋／原prompt快照及重試保持當時版本，不重算舊作答。

各模型仍沿各自profile、transport、token與相容性設定；教師編輯的是受保護system之下的教學補充及分類規則，不直接改連線／schema／parser／原始system基底。Raw仍只套既有語言指示，不注入ABCD教學補充；若未來要調整Raw system或逐模型獨立教師規則，須另行定義。本輪沒有新增這類編輯器或資料庫欄位。

542全Vue、454一般後端（112 DB opt-in另略過）、101隔離DB／模型mock／授權相關及18Chrome合成桌面／手機通過；一般與DB相關有重疊，不相加。隔離非空升級／rerun及schema清除完成，無新Migration。教師課內儲存後下一學生分析取得新補充、舊重試仍用原快照已驗；一般teacher／TA可Raw、學生／跨課拒絕、診斷仍Admin＋顯式工程模式已驗。新權限測試先紅後綠；舊Vue fixture補明確canUseTesting能力，Chrome套用狀態文案同步。

正常VS/MSBuild含Vite及diff check通過，既有bundle大小提示保留；已確認原7173 PID8496路徑後停止並原bin重啟唯一7173 PID9228。login200、匿名rules／raw401、最新bundle一致、stderr空。啟動清除舊Raw記憶，持久化歷史保持；未呼叫真實LLM、未調整實際課內規則內容或代交／代審／commit／push。模型實際遵循及臨床品質仍由教授驗收。

文件更新chat／role／Ollama、README、交付最新註記及.ai三份文件；保留先前Paladin決策時間脈絡，本段更正其Raw教師權限現行效力。

## 2026-11-30 教師AI試用靠右試排（現行）

依使用者本輪指定，教師功能列「學生作答歷程」保留左側主入口，「教師AI試用」保留功能並靠同列最右側；只用既有flex及logical auto margin調整排列，窄螢幕沿原頁籤捲動。未移除教學試用或改權限／預設選取／鍵盤順序，後續排版仍可依教授／Paladin討論微調。

8項聚焦Vue及Vite建置通過；沿既有Chrome安全旗標2項桌面／手機回歸通過；桌面截圖已視檢，7173提供最新bundle，diff check通過。無後端／Migration／Prompt更動，保留原dirty工作區，未commit/push。

## 2026-11-30 彙整選版僅顯示作答（現行更正）

使用者澄清：彙整繳交選版區只要查看該版自己的作答。已移除選版區可展開的AI回饋入口，仍自動顯示所選不可變版本純文字；正式繳交快照／教師審閱原AI回饋及DB紀錄保留。彙整繳交頁籤加入既有Lucide Files圖示。此更正取代前段「選版回饋可展開」的現行效力，不改資料、API或Prompt。

20項聚焦Vue測試、2項桌面／手機Chrome及Vite建置通過；7173實際回傳最新bundle，diff check通過；既有bundle大小提示保留。未commit／push，保留前輪修改。

## 2026-11-30 學生題目與彙整選版內嵌核對

依使用者截圖加學生ABCD共用題目「問題一：請依照以下案例分析架構進行作答，並形成個案概念化」，不將「住院案例……」佔位內容當案例正文。CaseAnalysisChat學生composer顯示，教師試用／工程Raw不更動。

CaseFormalPackages沿原choices快照API改為選版即取、直接純文字顯示；保留換行／安全插值，AI回饋可展開，無額外預覽步驟或分類render。切選／取消清舊預覽、返回時重取有效選項，仍以generation/token/id防晚回覆覆蓋。更新原舊手動預覽測試，不降低來源／四階段及歷史保護。

兩項新行為及競態／HTML安全回歸先紅後綠；541全Vue、18Chrome（1440淺／390深學生各階段題目、四份純文字、整份退回重交確認與Paladin教師／工程流程）通過；Vite build成功，既有>500KB提示保持。無Migration、後端／Prompt／模型變更、真實作答操作、commit/push。文件同步現行學生規格與交接。

## 2026-11-30 Paladin review 差異完成與驗證

依11/27會議任務先讀持久規格、Git工作區、045實際package／API／UI及DB metadata，確認星期五整份ABCD選版、審閱及Dashboard已有，未用commit缺席誤判未完成。開始main HEAD b61eb37、168個dirty項目，保留前輪成果。新交付見docs/paladin-review-2026-11-30.md逐項表。

教師共用學生選擇在檢視前、整份ABCD tabs；草稿／正式／舊phase同人。教學回饋及分類標註補充分欄modal，046擴原規則版本，不另建Prompt表。catalog_version保留分類來源版，解決教學改版意外更動legacy saved-default wire；rule_version／rule_snapshot／prompt_snapshot保留，B repair只帶同輪feedback補充。輸入上限／控制字元／角色／課程／封存／409並行保持；基底／schema／模型profile不可教師覆寫。

Raw移管理入口/admin/ai-testing，保留API與LangChain／語言設定；需Admin＋本人staff課程，診斷須engineering=true，普通教師保留ABCD試用。學生額外核對隱藏、不刪原回饋／標註。原指引收合已存在，僅回歸不算新增。獨立審查發現legacy目標覆蓋新視圖及exact package返回草稿後跳最新版，均修並加測。最後視檢將本輪查閱方式選中按鈕改沿既有action token，修mint底白字對比，未換整體主題。

454一般後端通過／112DB條件略過，隔離101相關測試全過（有重疊不相加）；PortalSmoke非空分段升級至046／rerun及舊規則／訊息／prompt指紋、schema清除通過；539Vue／20Chrome（沿安全旗標，1440／390、整份流程／工程／學生選擇／兩欄modal）通過。C#及helper0警告錯誤；正常VS含Vite成功、既有chunk>500KB提示。受保護6檔對基準一致，Dashboard中英資源保持。

046正式遷移完成，13張舊表指紋一致、舊規則新增值{}／NULL。實查7173原無服務，原bin隱藏啟動PID8496；login200、匿名rules/packages/raw401、stderr空。未真實呼叫模型／代交／代審；沒有HR系統變更／commit／push。尚待教授驗臨床品質與UI、developer細權限、多case作業；未送草稿仍只同頁保留，舊歷史文不抹除。

文件同步：README、chat/packages/role/Ollama規格及.ai三份持久文件更新本輪現行效力；補交付矩陣／Migration／API／Demo／風險，保留舊日期敘述。

## 2026-11-27 會議更正：四階段選版彙整與整份教師審閱

使用者更正：ABCD可以獨自建立草稿，作答另加彙整繳交頁籤選階段版本，全四階段完成才能交；教師只對整份處理。沿現有完成分析選版條件，不改AI提示詞／臨床分類。以case_formal_packages、case_formal_package_stages、case_formal_package_reviews擴充正式交件，保留041/044舊phase資料與讀取API，HTTP舊寫入409；不把不完整歷史自動拼成整份。

新/packages GET／choices預覽／POST與accept/comments/return皆沿原課程授權，teacher／grading TA審閱，學生本人與active寫入；交易鎖、UUID冪等、前版核對，四階段來源屬本人同課non-practice completed未刪除，配對assistant須同session；快照包含模型／Prompt／規則版本。045以trigger及deferred constraint enforce完整性／來源／不可變／版本連續／狀態／append-only事件。package引用作答也不能刪。新5後端測試及2Dashboard組加入原partial fixture；fixture有不可變整份時由schema teardown清除，避免測試誤刪。

Vue新增CaseFormalPackages與作答第五頁籤，ABCD未送草稿各自同頁記憶保留；整份選版預覽、師生精確歷史、全班名冊含未交／原修課、一次評語／確認／退回。教師整份頁不列無效階段篩選，查草稿及舊階段才切ABCD。舊phase標為唯讀。首頁package事件一次一筆，最新整份才列待辦；舊phase事件及精確URL保留但不列待辦，中英文完整作答標籤與嚴格package deep link。獨立檢查找到選單不刷新、只變package UUID仍沿舊資料，補active刷新與route key／回歸。另一輪獨立SQL／權限／鎖／歷史檢查無未修項。

全Vue513通過；隔離DB70相關測試通過。PortalSmoke分段升至044插入舊submitted／returned／accepted及review，再045／rerun比對指紋與空新表；未虛構回填，測試schema已清除。Chrome2完整流程先因斷言匹配名冊「已退回0」而過早換角色、取消尚未送出的return，修測試等選定版本實際狀態後1440淺／390深全過；涵蓋三階段不可交、四階段選版預覽、整份退回、僅改B重交、整份確認、舊版唯讀與4筆首頁事件，合成選版／教師手機審閱截圖已視檢。沒有改產品來遷就測試。

045已明確套用既有7173，指紋確認原課程／修課／作業／成績／聊天／正式階段作答與審閱未變。C#、Vite、原Visual Studio含Vite建置通過，只停止驗明10664並同bin隱藏重啟21416，Raw暫存清除已告知；既有bundle大小提示保持。未讀出真實答案、代交／代審或呼叫模型，未開其他環境／commit／push。規格、README、權限、用語與計畫同步，保留所有原dirty變更；詳docs/case-analysis-packages.md。

## 2026-11-27 取消教師學生視角與模擬修課入口

使用者要求取消教師學生視角。App移除課內切換、課內／全域學生視角修課連結及預覽banner；一般學生保留我的修課。experience.canSwitch固定false、setStudentExperience不再啟用、bind清舊帳號／目前帳號preview-course鍵；router每次清預覽，教師/student/courses轉/courses，view=preview轉teaching並保留section／其他query／hash。CoursesView移除taughtPreview混入授課／草稿課程及預覽連結，正常學生通知保留。Program對已登入的舊X-Portal-View回403，課程及AcademicCalendar studentPortal條件改實際student，不再模擬teacher修課。保留既有API欄位、角色、教師AI試用、下層practice歷史與DB紀錄，無Migration／Prompt改動。

原experience單元測試改驗退役偏好與無header，課程清單測試改只列真實學生資格。初輪因課卡殘留兩處taughtPreview判斷造成渲染失敗，移除後全494 Vue通過。新增CourseUnit資料庫回歸驗教師不混入學生Portal且教師授課／真正學生清單保持；隔離schema29課程／學期案例通過、既有非空升級與重跑完成，finally清除schema。新增2Chrome驗師生正常入口、舊URL轉回、預覽暫存清除、無X-Portal-View與手機不溢位；首次學生連結與麵包屑同名，測試改限定平台導覽後2通過。Chrome沿現有Windows空密碼探測防護旗標，未修改安全設定。

C#獨立建置、前端build、正常Visual Studio含Vite建置通過，diff check通過。只停止已驗證7173 PID33480，同bin隱藏重啟PID10664；Raw暫存清除已告知，DB歷史保留。無真實學生資料／模型操作、未開其他埠／commit／push，其他未提交變更保留。保留舊版預覽測試作歷史／下層隔離參考，本輪僅宣稱新入口回歸，不宣稱舊版完整Chrome全套通過。

最終匿名檢查：登入頁200，未登入舊預覽header請求由既有授權層回401，stderr空；未用真實帳號測試403。

## 2026-11-26 Chrome 自動化觸發 Windows 帳號鎖定的啟動修正

使用者先要求診斷反覆 PIN 問題，補充密碼亦失敗並顯示帳號鎖定，再明確授權套用修正。唯讀電源與安全事件確認：睡眠已停用，但帳號政策為 10 分鐘內 5 次登入失敗鎖定 10 分鐘；當日四次 4740 均與 chrome.exe 的 4625／type 2／0xc000006a 相鄰，最近一次 16:24–16:30 五次 Chrome 失敗於 16:30:27 觸發鎖定。未保存帳密或完整事件／個資。

依 [Chromium 541310282](https://issues.chromium.org/issues/541310282) 及其 11/20 測試框架 workaround，於 `ClientApp/playwright.config.js` 的 `use.launchOptions.args` 加入 `--disable-features=AutofillAiWalletPrivatePasses,AutofillAmbientAutofill` 並註記原因。這是抑制新 profile 啟動空密碼探測的測試用暫時措施，不代表 Chrome 本體已修復。原 channel/headless/worker/baseURL/viewport 等保持；已追蹤程式未找到其他獨立 browser launch 或設定覆寫。

先查帳號未鎖定且 BadPasswordAttempts=0，再依修改後設定逐次驗證。初次 Browser.getBrowserCommandLine 因 Chrome 未帶 enable-automation 而拒絕，finally 已關閉該隔離瀏覽器，事件複查無新增失敗；改讀隔離瀏覽器 chrome://version 的 command line，不輸出完整參數。其後 Chrome 157.0.8103.79 三次獨立啟動，均確認兩旗標存在、合成按鈕互動成功；每次等待事件寫入後查 Security，新增 4625／4740 皆 0，BadPasswordAttempts 皆 0，帳號維持未鎖定。未為重現而再次啟動未加防護的 Chrome。

設定語法與 git diff --check 通過。額外全域 `playwright test --list` 因兩個既有 spec 頂層讀取已不存在的 `.codex-build/portal-smoke.json` 而未能完成；改限定 `studio-case-chat.spec.js --list` 成功載入 99 項（僅列舉，非執行通過）。未因此重建 QA 帳號或資料；這項全域 discovery 限制不影響上述直接載入設定的三次實際 Chrome／Security 驗證。

獨立審查無待修項；交接文件補後續直接啟動亦須沿用參數及 CUA／外部工具不自動涵蓋的限制。僅測試設定與交接／歷程更新，產品規格無變更；不跑無關全套測試、不改 Windows PIN／密碼／鎖定政策、不重啟服務或操作資料庫／模型，未 commit/push，保留原未提交工作。

## 2026-11-26 全系統用語正規化與繁中在地化

依使用者要求建立docs/terminology.md，按角色／用途調整Vue導覽、頁面標題、表單、提示、對話框、狀態、Dashboard繁中／英文與後端明確顯示錯誤。正式繳交、已確認完成、課程負責人、學生／課程成員、原修課學生、分類標籤／分類說明、公布成績、課程考試／檔案作業、AI回饋範本／操作紀錄統一；移除可見S1／S3／S3a／T1–T4／A1–A6，保留代碼欄位。確認完成沿accepted、仍可退回，不引入評分或更改重交規則。更新README、操作規格與本輪完整檔案清單，舊日期決策保留脈絡。

原工作區先保存文字基準，再逐檔比對。46份前端script AST除文字外相同，19份C#差異限顯示字串，SQL／原始Prompt／Models／Configuration／Migration／Vue路由保持；FormativePrompt只改拋出例外的顯示文字，不改Prompt。未讀寫真實答案／教師評語，沒有呼叫模型。

全Vue494通過。後端一般434通過、99 PostgreSQL opt-in初輪略過，另授權group_test_* schema下96相關測試全過（含部分一般測試，不視為新增96個不同一般案例），涵蓋個案流程／授權、首頁、單元、分組、形成性回饋與考試登分；沿既有helper完成非空升級至044／rerun與資料指紋，finally清除schema。22 Chrome通過（16個案＋6首頁／成績／淺深1440／390），合成登入／管理／教師頁再驗標題／無設計編號／不溢位，已視檢代表截圖。首輪三處舊預期／共用文案未同步已修；首頁因移除Portal後重複同名連結，測試改限定帳號選單，未修改產品行為以迎合測試。

一般CLI建置曾遇7173鎖DLL，隔離輸出驗證完成；更新時CLI npm查找失敗，改用現有Visual Studio MSBuild執行含Vite成功，不修改專案設定。只重啟驗明所屬的7173同bin程序，最終PID33480，登入200、未知API繁中404、匿名tasks401、stderr空；Raw暫存清除、DB歷史保持。前端最後移除遺漏的舊教師頁T編號／回饋S3a後再建置，static以當前index為準。Vite既有>500KB提示保留，未新增Migration／其他埠／commit／push，所有前輪未提交變更保留。交付見docs/terminology-2026-11-26.md。

## 2026-11-26 教師頁籤改稱作答歷程／AI試用

依使用者先後指示，教師主頁籤名稱改為「學生作答歷程」／「教師AI試用」，取代「學生參與狀況」／「教師 AI 驗證」。只調顯示名稱及既有測試預期，原預設／切換／角色／Dashboard／API保持。4聚焦Vue、2Chrome桌面／手機、Vite與diff check通過；7173頁200，static index-_H6TW1vt.js／index-CbUnf7sR.css。不重啟、不清Raw，無Migration／Prompt／資料修改，未commit/push；README及規格／權限／交付命名註記同步，歷史決策保留。

## 2026-11-26 首頁正式交件活動、目前待辦與精確版導向

使用者要求學生及教師首頁納入個案分析正式首次／重交／接受／退回四事件、完整歷史及目前待辦。稽核已有041不可變正式版本、044 append-only審閱事件、原Overview／PortalActivity／PortalPanel與分頁，沒有共用Vue i18n。依此新增CaseDashboardProjection共享有效成員／course role／grading／preview／學期SQL，activities/tasks只讀API；原portal-feed UNION事件metadata，新case id用來源事件前綴避免碰撞，舊類型UUID字串保持。正式row submitted_at是真實交件；review_events只accepted／returned；044前returned欄位僅無returned event時補讀，不捏造accepted／不回填事件，無新Migration或重複狀態。

待辦只最新course/student/stage版：學生returned，教師submitted；閱讀／comment不清待辦，正式重交／接受／退回才轉移。歷史可讀授權已啟用active／archived，待辦active；首頁沿既有學期，全部個案歷史不套當學期。Overview原待辦嵌CaseActionItems並合併件數，近期跨課訊息改標近期活動、保留所有原類型；CaseActivityItem顯示完整metadata與原因，全歷史modal預設5筆可調整及分頁。新增集中zh-TW/en資源和首頁語言選單、PortalPanel可選英文控制，未引入框架或宣稱全站翻譯。

CourseDetail傳受限query並按目標掛載，CaseAnalysisChat驗role／stage／UUID；teacher review導向人與版，student formal只指定快照且不讀私人stage／不顯示提交input，student write先驗最新returned才帶原文與來源作答到composer，不自動AI／交件。CaseFormalSubmissions未知／他人／錯stage目標拒絕，不fallback最新版。新增pagehide清活動／名冊／快照與取消請求、focus／pageshow重查，正式歷史BFCache不讀私人stage且保持指定版；API沿全站no-store。

新近期活動顯示及精確歷史／BFCache測試先紅後綠。63後端整合通過（59 CaseAnalysisChat＋4原PortalFeed），含真實隔離DB四事件流程、待辦轉移、comment／read不完成、legacy去重、分頁／排序／teacher TA grading獨立statistics／學生／跨課／preview／封存／學期。221相關Vue及24Chrome最終全過，含12步完整流程1440淺／390深、歷史第一版、英文與分頁、同儕／錯role拒絕、BFCache、舊首頁與原批閱／預覽。首次新Chrome未等保存成功就導航，合成AJAX被取消，修測試等狀態後通過；舊首頁測試抓到本頁N則被簡化，恢復原語意後過。SQL metadata白名單不讀答案正文，aggregate顯式排序。非空036→044／rerun／指紋／不可變性與schema清除完成；獨立審查含生命週期追加無待修項，三張桌面／深手機／英文圖已視檢。

原VS含Vite／diff check通過，既有chunk>500KB提示保持；只停止已驗證PID25140，同bin隱藏重啟唯一7173 PID32284，首頁200、activities/tasks及portal-feed匿名401，stderr空，static index-CJbWqB2D.js／index-lFyK43RS.css。無新Migration／模型／Prompt／真實學生資料操作，Raw暫存重啟清除已告知，DB歷史保留。新交付文件、README、規格／權限／交接同步，plan勾選，未commit/push、前輪未提交修改保留。其他分頁操作以返首頁／focus刷新，未做背景推播或整站翻譯。

## 2026-11-26 教師第二主頁籤改名

依使用者要求，第二個主頁籤「AI 教學練習」改為「教師 AI 驗證」，只調顯示名稱與既有Vue／Chrome標籤預期。4聚焦Vue、2Chrome桌面／手機、Vite及diff check通過；7173頁200，static index-CjfP78Mb.js／index-B03llycs.css。不重啟／不清Raw，無API／Migration／Prompt／權限變更，未commit/push；規格／權限與交付命名註記同步，舊決策保留。

## 2026-11-26 教師先看學生參與、本人AI練習改第二主頁籤

依使用者截圖，移除CaseAnalysisChat右上「學生作答與提交」button，新增教師「學生參與狀況／AI教學練習」primary tablist。重用原review/chat狀態；有review權的教師／TA初始化review並讀既有records、正式名冊，不建立Raw或載入本人stage。第二頁才以lastStage/write進本人練習，原作答／回饋／聊天測試為子導覽；學生參與頁隱藏本人模型、練習說明及分類維護。一般學生／教師學生POV不顯示教師主頁籤，無review權TA學生頁停用；grading TA即使statistics=false仍可預設正式批閱。主頁籤重點不重設內容，沿原未送／Raw離開確認，取消維持內容及原頁。

新預設／第二頁／取消與預覽測試先驗缺primary tabs而紅，另將目前tab不重設情境先紅再修。既有107個主元件測試原本部分假設教師起始Raw，更新helpers明確進本人練習、換新教師tab selector及層級panel斷言，不降低角色／資料隔離條件；2個TA grading與statistics獨立情境補驗。最終111主元件＋27正式＋4學生歷程＋49分類=191Vue全過。19聚焦Chrome先過，完整個案頁99首輪96過3失敗：1分頁測試先進練習A再Raw再A造成兩次初始讀取，2Raw隔離測試仍假設不讀records。改分頁場景直接進練習與保留一次讀／按鈕續載斷言，Raw改驗每次教師頁先讀聚合records且不讀私人records/student路徑；4聚焦重跑全過，合計99個不同情境完成。未把首輪失敗算通過，也沒有改產品分頁來迎合測試。

1440淺／390深新主頁與練習畫面已視檢，獨立審查無本次待修項。Vite及diff check通過（既有chunk>500KB提示保持），無後端／Migration／模型／Prompt／真實資料修改，因此未重跑後端DB測試。唯一7173沿PID25140提供更新前端，指定課程頁200／匿名API401，static index-BiNfBVts.js／index-BnDqsKAt.css；不重啟／不清Raw。更新plan／agents／elearning／權限／個案流程及同日交付，未commit/push、原dirty work保留。

## 2026-11-26 正式交件全班名冊與缺交狀態

使用者要求個案分析教師能像批作業一樣知道誰交／誰未交。原FormalEnvelope只含有正式紀錄的人，無法辨認缺交。本次追加CaseFormalStudent／students欄位：在原授權交易中查本課active student及同課歷史正式submitter；students僅teacher／grading TA回傳，學生固定空陣列，statistics限制獨立。未使用AI的在課學生也列出，歷史學員不算現班分母；沒有改動資料模型或Migration。

新增CaseFormalRoster，取各student／stage最大version計狀態（未交／待審閱／已接受／已退回）。目前階段已交=待審閱+已接受，未交與已退回另計，總計不受姓名／學號或狀態篩選影響。已交前／未交後，歷史另列，A–D摘要保留；桌面左名冊右審閱、手機上下，內名冊限制高度可捲動。CaseFormalSubmissions只取選定學生與階段，未交顯示姓名及階段空狀態，不回退到他人答案；原快照、比較、評語／接受／退回保留。選人同步上層studentId以切AI草稿，重複選同人保留未存評語。舊統計「顯示全部學生」按鈕移除，完整名冊仍持續可見。

新增2Vue行為測試先驗無名冊／篩選而紅，完成後187相關Vue與56DB整合通過。DB涵蓋零AI／零提交在課學生、歷史提交、只有他課學籍不可混入、學生無同儕名冊、grading TA不需statistics；非空036→044升級／rerun與正式快照指紋回歸亦通過，授權group_test schema由finally清除。17Chrome通過（新增2名冊場景、原15正式／師生預覽等），最終同人評語保留及清楚截圖版本再驗27Vue／2Chrome通過，1440淺／390深截圖視檢。獨立審查未發現本次需修項，未宣稱檢驗臨床品質，未讀寫真實學生答案或呼叫模型。

原VS含Vite及diff check通過，既有chunk>500KB提示保持。只停止已驗證7173 PID33836並同bin隱藏重啟PID25140；使用者指定course頁200／匿名API401，static index-BKhJHOK8.js／index-Bw5irYKB.css，stderr空。Raw暫存清除已告知，DB歷史保留；無新Migration／Prompt／模型／成績變更、未commit/push。更新plan／agents／elearning／角色權限／個案流程與同日交付，前輪未提交工作保留。

## 2026-11-26 教師獨立評語與正式版本接受

使用者指出教師評語不限退回，也應可接受版本。擴充原正式提交流程，教師／具grading權限TA只能處理最新正式版本：儲存1–2000字評語不改狀態，接受可留白，退回需原因。accepted仍可退回，學生需退回後新建下一正式版；latest returned可追加評語，不能直接再接受。未引入自動評分／成績發布或替學生正式交件。

044擴充status check並新增append-only case_formal_review_events，保留snapshot不可變與returned不可覆寫；接受後不能倒回submitted。事件記錄教師身分、時間、動作、文字及穩定順序，UUID請求重送不重複，跨動作／內容衝突拒絕；return沿原同理由冪等並只於首次轉換追加事件。FormalSubmissions依原授權結果批次讀事件，學生只得本人紀錄；Vue提供三按鈕與師生共用處理歷程，正常文字安全輸出。

新增2DB與2Vue回歸；Vue先驗缺少接受／儲存按鈕失敗後通過。擴大測試初次1Vue失敗為原「無textarea」假設需區分唯讀學生作答與可編教師評語；修為composer不存在、評語存在。初次5DB失敗全為fixture cleanup刪正式資料被review FK保護阻擋；測試保留immutable事件，由原獨立group_test schema teardown清除，未放寬產品trigger。新Chrome初次2失敗因合成資料只種教師本人歷史，學生無可重交來源；改為先種學生再切教師，未改產品以通過。

最終55DB、185Vue、15Chrome通過；師生1440淺／390深驗評語獨立、接受空評語、reload保存、學生可讀／不可代審、接受鎖重交、退回後可重交、舊快照保留及既有預覽／草稿查閱／正式來源刪除保護。非空043 submitted／returned升級044及rerun保持全行指紋與退回理由，事件初始為空；既有036→043課程／成績／聊天升級一併通過。審查無需修項，兩張桌面／深手機評語紀錄截圖已視檢。測試schema於finally刪除，不使用真實答案／模型。

VS原建置流程含Vite通過（既有chunk>500KB提示保持），正式Migration044 transaction committed。停止已驗證PID5344後，唯一7173同bin重啟PID33836，courses200／匿名API401、static index-7dDVQWSc.js／index-DbojxaY2.css，stderr空。Raw暫存清除、DB歷史保留，未代教師接受／評語／退回真實版本；未commit/push、原變更保留。更新plan／agents／elearning／權限／個案流程與同日交付文件，diff check通過。

## 2026-11-26 教師全部學生AI草稿查閱與選版直接交件

使用者實際操作反映教師看不到學生分析、學生難以單獨交選定版本、正式交件出現疑似其他課作業。必要的正式DB READ ONLY metadata核對顯示：同課有效學生已有完成的A–D分析與回饋，但正式提交為零；選單皆同課，混有測驗等其他評量，未發現跨課查詢。只讀身分／計數／作業來源，未取出或保存真實答案、未代交或更動任何正式資料。一次SQL以雙引號導致$1被PowerShell展開，改literal here-string後唯讀查核成功，連線dispose未留交易。

先詢問查閱範圍，使用者明確選擇「教師可直接查看本課全部AI草稿」，據此取代11/19草稿對教師一律403。ReviewHistory限實際本課teacher、驗target學生／同課歷史non-practice，再讀既有ReadHistory／ReadHistoryPage並回傳前重驗身分；新canReviewDrafts及唯讀CaseStudentDraftHistory，按學員／階段五份續載與已刪除篩選，無代編／刪／還原／他人請求診斷。TA保持原正式grading／statistics，平台角色不繞過成員權限、預覽拒絕，其他教師practice／Raw不開放。前端身分／學員／階段切換取消請求、忽略遲到資料；pagehide清快取、BFCache返回重新授權。

學生Formal元件顯示所選#N／日期／本課程，主要按鈕「正式提交給老師」，本課作業關聯收進選填details。不同未送草稿不再阻擋交選定的已分析版本，明確警告及確認只交messageId指定快照、不含未送修改，原草稿保留；不更動既有正式API、快照、冪等、來源完成／未刪除／已交需退回及作業同課／開放／個人限制。前後端無新增Migration或Prompt／模型變更。

新增teacher權限／非practice／跨課與目標隔離／分頁／不得代刪DB測試先驗403失敗；學生UI原稿不符guard先紅後綠，新增唯讀viewer及頁面生命週期回歸。最終53隔離CaseAnalysisChatTests、183Vue（107主元件／23正式／49分類／4學生歷程）、22Chrome通過；最終生命週期版本再驗4Vue與桌面／手機2交接通過。原正式退回流程兩個Chrome停用斷言按新選版行為更新為啟用，同時保留警告、快照／新版內容驗證；新同課草稿API fixture分離student與teacher practice資料，不用教師本人資料冒充學生。

非空036→043升級／rerun／指紋／不可變性通過，授權group_test schema已清除。正常VS含Vite與diff check通過，既有>500KB chunk提示保持；合成教師桌面／學生手機截圖已視檢，未跑無關全站全套或呼叫真實模型。只停止已驗證7173 PID39812，同bin隱藏重啟PID5344，static index-CrqzMu2J.js／index-D7hibM0Z.css；Raw暫存清除已告知，正式歷史保留。未commit/push，保留前輪未提交修改；新增交付文件並同步agents／規格／權限與舊稽核最新決策註記。

## 2026-11-25 垃圾桶改名已刪除並移到版本比較下方

使用者先要求名詞改「已刪除」，執行中追加位置要在版本比較下方。CaseAnalysisChat更新標頭／切換入口／保留說明／空狀態及確認，將入口與說明移到AnswerRevisionDiff之後，display:flex及上距確保上下排列。RevisionHistoryList X動作改「刪除作答」／「刪除 #N」aria；Attempts／Submissions／Turns只調錯誤訊息，不改trash/restore路徑、授權、資料或任何永久刪除行為。

既有2角色流程新名稱／DOM位置斷言先紅後綠，最終117Vue、15後端契約／model DTO、6Chrome師生1440淺／390深通過；Chrome驗toggle實際bounds在比較下方、名稱／沒有舊名、確認取消、刪除／reload／還原及正式來源保護，兩張sidebar截圖已視檢。中間編輯腳本曾誤將含相同selector的script catch/finally移至template，編譯檢查攔下；已還原原位置並限定匹配HTML按鈕，測試另改用DOM selector修正未匯入元件引用，均修正後實跑，不部署中間失敗狀態。

正常VS含Vite及diff check通過，既有chunk>500KB警告保持；無DB邏輯／Migration／模型／Prompt更動，未為文案重跑無關全套。只終止已驗證7173原PID14664、同bin隱藏重啟PID39812，courses200／匿名API401、static index-CiDYZ44v.js／index-DTSo1O4P.css。已告知Raw暫存清除，正式DB歷史保留；無其他環境，未commit/push。同步agents／規格／輪次文件，前輪稽核修改保留。

## 2026-11-25 11/19至今32項UAT完成度稽核

使用者要求依新貼32項清單檢查完成度。從乾淨b61eb37檢查原11/19任務附件、現行規格／程式／migration／測試及後續核定介面；沒有把既有報告當成當次驗證，也沒有聲稱重讀完整會議逐字稿。完整逐項證據與界線在docs/uat-2026-11-25-case-analysis.md：UI9/9、提交9完成＋1部分、角色6/6、規則7/7，合計31/32完整。唯一部分是未送出草稿持久化；已分析／失敗作答DB保存已有，是否需另存長文待確認。教授臨床驗收、私人草稿查閱政策、完整Prompt編輯範圍、評分映射及未存規則預覽均明列，不以功能完成代表臨床可靠。

當次Vue五元件198全通過；後端契約／Prompt／四profile payload／Raw記憶101全通過，隔離CaseAnalysisChatTests組50全通過，Chrome議題20全通過。DB組含AI10次／正式1次、正式快照不可變、退回→重交、課程／角色／私人歷程隔離及新舊規則。036→043非空升級／rerun與指紋保持通過，授權group_test schema於finally刪除。另以READ ONLY transaction僅查設定DB結構：040–043四筆migration、正式提交表／規則版本表及rule_version／rule_snapshot／prompt_snapshot三欄均存在；未讀真實答案或修改正式資料。

首輪Chrome18通過2失敗，原因是前輪將文字清單的無dash預期誤套到保留dash的回饋分類按鈕；首輪隔離DB49通過1失敗，原斷言漏掉11/24已明確要求的Raw語言-only system。只校正tests/e2e/studio-case-chat.spec.js及CaseAnalysisChatTests.cs預期（嚴格驗language system＋當輪user／無format），產品功能完全未改；重跑後如上全通過。沒有為過關移除權限或快照驗證。

執行環境先遇sandbox testhost IPC等候，只終止已驗證指向uat專用OutDir的3個dotnet/testhost程序，改用可用IPC重跑；首次以Windows PowerShell5啟動DB helper在Add-Type階段失敗、尚未建立schema，改當前PowerShell7後執行成功。失敗都未計通過。C#隔離OutDir建置及Vite通過（既有>500KB chunk提示保持），diff check通過；未重跑無關全套、不呼叫真實模型做臨床品質評估。

7173維持原服務，courses200／匿名API401，static index-AO2vXhI5.js／index-CXxD3b3e.css；無重啟／清Raw、無新Migration／Prompt／產品修改，未commit/push。新增稽核報告、更新agents／規格備註及11/19舊交付文件連結，保留歷史狀態。

## 2026-11-24 左側課程導覽以AI助教為首

使用者認為個案分析AI助教才是重點，希望置於左側navbar上方。courseNavigation將原討論後的case-analysis移至課程功能第一項，新增primary標記及已安裝BrainCircuit SVG；App依標記以加粗、背景及側邊色條突出。保留上方課程名稱／返回入口及所有原功能，不改課程首頁落點、API／權限或未啟用課程行為。

既有courseSections測試加入三角色順序／停用home第一／primary斷言，先紅後綠；3相關Vue與4Chrome師生1440淺／390深驗第一項、唯一路徑、active aria、其他入口仍在及無溢位通過。桌面教師／手機深色學生sidebar截圖已視檢。Vite及diff check通過，既有chunk>500KB警告保持；未重跑無關全套。唯一7173提供static index-AO2vXhI5.js／index-CXxD3b3e.css，不重啟／清Raw，無後端／DB／Prompt／模型改動，未commit/push；agents／規格同步。

## 2026-11-24 問題下方與分類定義上方留白縮小

使用者圈出核心問題至描述、右欄分類定義前的空白。CaseStageGuidance將描述收入guide-topics與ul同欄，使右側定義從描述首行開始；展開summary移除底padding、資源區頂margin歸零並縮小一般margin。保持24%階段欄、原文字／手機堆疊／native details與tooltip，不用負margin覆蓋內容。

106相關Vue、8Chrome（師生／預覽1440淺／390深、描述與定義頂端對齊、草稿與定義互動）、Vite及diff check通過，桌面淺與手機深截圖已視檢；既有chunk>500KB警告保持。唯一7173提供static index-Bzy3R7C5.js／index-Cdi19Rq5.css，不重啟／清Raw，無後端／DB／Prompt／模型改動，未commit/push；agents／規格同步。

## 2026-11-24 分類定義由方塊改行內文字

使用者喜歡前輪整合位置，但希望採本階段／其他階段未提及段落的頓號文字格式。CaseCategoryReference改為粗體階段名稱＋「代碼 名稱」行內列舉，移除每項框線／背景／padding與側邊分隔線，保留定義tooltip與鍵盤／點選／Esc及安全文字輸出；不改資料篩選、AI分類、未提及判定或Prompt。

既有2角色測試先驗新文字格式失敗，修復後106 Vue通過；8 Chrome驗師生／預覽1440淺／390深、零border透明底／行內排列、頓號及hover／鍵盤／收合／草稿保留，桌面與手機截圖已視檢。首輪新CSS斷言假定原生button計算display必為inline，Chromium實為inline-block；修正測試接受inline與原生inline-block，仍檢查零框透明及無溢位後通過。Vite／diff check通過，既有chunk警告保持。

唯一7173提供static index-pK3lYULm.js／index-J8q91uzz.css，不重啟、不清Raw，無後端／DB／Migration／模型／Prompt變更，未commit/push。agents／規格／個案流程同步。

## 2026-11-24 階段條列旁整合分類定義

使用者要求將composer下方分類定義參考併入上方問題／指引，標籤放條列旁自成一欄。CaseAnalysisChat移除獨立參考卡與import，改向師生CaseStageGuidance傳現行classifications。CaseStageGuidance於各階段topics旁嵌入單階段CaseCategoryReference，教師階段欄由36%改24%、1000px以下堆疊。教師指引只於作答顯示；學生及預覽仍只本階段，沒有新增跨階段學生入口。

CaseCategoryReference改為單階段標題／標籤，移除自己的四階段details，沿原課內定義／停用篩選及hover／focus／click／Esc tooltip，更新theme phase選擇器。外層指引與階段toggle及workspace可見狀態控制tooltip生命週期，避免收合後浮在頁面。原來源限制、問題／撰寫重點／學生四階段對照保留，無AI／API／DB變更。

既有2角色單元測試先驗新指引內參考缺失而失敗，修復後106 Vue通過。8 Chrome通過：師生／教師學生預覽1440淺／390深、問題下方指引及標籤旁欄／手機堆疊、課內定義hover與鍵盤長文捲動／Esc、收合tooltip、草稿／正式工作區／無額外API。初次Chrome顯示舊ul margin覆寫造成10px頂端差，增CSS specificity後重跑通過；一段更新腳本初次工作目錄錯誤，已改正重跑，未算成功。桌面淺與手機深截圖已視檢。

Vite建置及diff check通過，既有>500KB chunk警告保持；未重跑無關後端／全套測試。唯一7173沿PID14664提供static index-Dci5lOes.js／index-CVFXvDAh.css，不重啟／清Raw，無Migration／模型／Prompt／歷史修改，未commit/push；agents／規格及個案流程同步。

## 2026-11-24 共用錯誤紅框跟隨撰寫區

使用者仍見「模型暫時無法回應」紅框於上方。檢查7173已提供前輪新bundle，發現推論catch已在下方卡片，但startRaw／loadStage等共用report仍走固定頁首error-box。CaseAnalysisChat以showComposerError判斷目前有可見撰寫區，將共用紅框放textarea及字數列下方；沒有可見composer時保持頁首fallback。兩處互斥、原教師診斷與失敗封包保護保持，不改模型或API。

新增模型初始化失敗及推論失敗後歷程刷新失敗兩測試，先驗下方notice缺失而失敗；修復後111相關Vue通過。6Chrome通過（新增1440淺／390深的初始化紅框bounds與無重複、既有4師生錯誤診斷／重試），手機深色截圖已視檢；Vite及diff check通過，既有chunk>500KB警告保持。只用合成API，不呼叫模型／寫資料。static index-C_3y-H-w.js／index-D-YehcAR.css已供唯一7173，原PID14664不重啟、不清Raw。無後端／Migration／Prompt／模型改動，未commit/push；agents及規格同步。

## 2026-11-24 Omni正式輸出8192與下方回覆失敗卡

使用者回報正式回饋output_limit且希望中斷顯示於composer下方，並確認為Taipei Qwen2.5 Omni 7B。檢查現行formal5120／Raw512／context32768後，僅Configuration/Ollama/qwen25-omni.json正式輸出改8192；不改其他三profile、Raw額度、教學Prompt版本、當輪原文或DB歷史策略。CaseAnnotationContract.EnsureComplete及OllamaClient在length錯誤加入數字額度／可用eval_count，缺數明說未提供；不接受部分JSON、不洩漏provider本文。

AiReplyWaiting新增terminal failed與failure slot，停止timer／spinner／carousel controls，保留教授圖卡並顯示未完成。CaseAnalysisChat將送出／重試錯誤與當次診斷／失敗請求快照交給下方卡片，避免必須捲頁首；一般載入／CRUD錯誤仍頁首。卡內原作答保留、就地重試沿既有failedDraft路徑，教師診斷／payload沿原授權；新請求、模型／模式切換及清除重設。錯誤只留當頁，不存聊天／log／storage。

先紅：profile測試期望8192實際5120、length診斷缺數值、Vue缺failed卡；修正後105聚焦後端（含4profile×4phase完整prompt／2125字及缺eval_count）、109Vue、8Chrome通過。Chrome1440／390師生驗卡內錯誤、無頁首重複、停止動畫、權限及相同requestId重試恢復，另覆蓋RawEnter／pending；桌面淺色及手機深色截圖已視檢。3隔離DB測試通過：不發布部分正式回饋、原失敗作答重試不虛增往返、教師診斷授權；非空036→043升級／rerun與資料指紋保持，測試schema已刪除。未重跑無關全套。

以獨立合成661字／66片段、實際完整A階段system經現有OllamaClient測Omni，無DB／歷史。5120額度：27.47秒、input4111／output3160／stop；8192額度：25.36秒、input4111／output3164／stop；兩者皆經全部片段結構檢查。沒有重現使用者原文截斷，也未重送或保存該原文／模型本文；只記數值，不作臨床品質或必然修復保證。提高額度留餘裕，仍可能遇length／逾時／分類不可靠。

正常VS含Vite建置通過（既有>500KB chunk警告）、diff check通過。只重啟唯一7173同bin，PID14664，courses200／匿名API401；bin非秘密設定確認formal8192／Raw512／context32768，static index-B7EwF-Ce.js／index-B6oflx8_.css。Raw暫存清除、正式歷史保持，無Migration、未commit/push。agents／規格／Ollama及輪次文件同步，保留舊額度時間脈絡。

## 2026-11-24 分類頁籤所有字母加分類色徽章

使用者先要求藍點改字母，隨即補充其他A等亦須徽章。PhaseAnnotatedAnswer將所有可見分類phase字母改對應色白字徽章，中文字不填色，避免字母重複；目前階段以該字母徽章細外圈／title及原aria-label指示，移除藍點及文案。底線仍標瀏覽tab，跨分類選取不變，目前未提及的stage不製造假tab。

原角色／頁籤測試增所有字母徽章檢查先紅後綠，49Vue通過；6Chrome（B混合分類1440／390淺深4＋跨頁籤2）驗所有徽章實色／白字、目前外圈不漂移、aria、原文／多選／fallback與無新增請求。Vite／diff check通過，桌面與手機截圖已視檢。static index-C_nglg3B.js／index-Cd4Y5nbL.css供7173，不重啟／清Raw、無後端／DB／Prompt／語意分類更動，未commit/push；規格／agents／標註UI同步。

## 2026-11-24 移除範例徽章數字1

使用者更正只要D而非D1；範例改A／B／C／D，不改色彩／目前階段依據／文章內真實代碼。同步既有測試，49Vue、2Chrome桌面淺／手機深及Vite／diff check通過。static index-CG0cDsgW.js／index-Cgusnev-.css供7173，不重啟／清Raw、無後端／DB／Prompt改動，未commit/push；規格與agents同步。

## 2026-11-24 編碼徽章範例改隨目前階段

依使用者要求，把PhaseAnnotatedAnswer固定A1／category-A範例改為currentPhase的首碼及同色（A1藍、B1琥珀、C1紫、D1玫紅），無stage維持原A1 fallback，裝飾aria-hidden與頁籤可及名稱不變。舊測試增加四phase切換先在B1預期失敗，改後49元件測試全過；原兩Chrome分句流程改核對B1與實際琥珀白字，1440淺／390深2/2，Vite／diff check通過，桌面範例截圖已視檢。只更新7173 static index-CjyZ3Y0L.js／index-Dn85U33t.css，不重啟／清Raw，無API／DB／Prompt／分類變更，未commit/push；規格與agents同步。

## 2026-11-24 將階段指引移到核心問題下方

依截圖將教師phase-guide的描述／topics／writingFocus包為內容區，桌面對齊右欄問題，手機同問題縮排；表頭改「階段／核心問題與撰寫指引」。學生單階段內容、資料來源、Prompt及原生details不動。既有Chrome增實際文字左緣及上下位置驗證，先重現桌面／手機兩項不符，再修為4師生1440／390全過；103Vue、Vite與diff check通過，截圖已視檢。7173 static index-D2vJDsVH.js／index-B1O_tgjl.css，無重啟／Raw清除／DB／API改動，未commit/push，規格與agents同步。

## 2026-11-24 分類區文案與高亮按鈕寬度精簡

使用者要求重寫ABCD分類及縮短按鈕寬度。將標題與可及region改作答分類標註，縮短階段說明與legend-hint，保留原文模式文字、臨床非驗證與未標註不代表錯誤提醒。主legend-codes移除所有容器／手機的固定欄grid，改flex自然寬度／換行，最長100%並可斷行、最小高度44px，保留選中✓預留，避免選取時寬度跳動；說明dialog的多欄grid不變。

既有元件測試加新標題／短說明檢查先紅後綠，49標註＋103聊天＋22正式共174Vue通過。原Chrome改驗實際compact短鈕<140px、所有按鈕不超容器且高度>=44，不再用等寬欄數作驗收；保留說明dialog 3／2／1欄與證據、選取、hover、原文／徽章測試，1440／1024／390淺深共8/8通過，截圖已視檢。Vite／diff check通過，static index-CEIYq4HM.js／index-QbdXrYNr.css供7173，不重啟／清Raw、無後端／DB／Prompt／分類語意改動，未commit/push；agents／規格／標註UI同步。

## 2026-11-24 移除教師本人AI測試的未正式提交提醒

使用者確認自己是教授帳號後要求不顯示未正式提交。CaseFormalSubmissions以非review＋教師／TA或isPractice條件不渲染正式提交區，CaseAnalysisChat正式交件引導僅給非practice實際學生；保留教學練習說明。教師審閱學生的正式快照、空狀態／退回及學生提交流程不變，不以隱藏介面改後端授權。

新教師／TA兩項檢查先紅後綠，CaseAnalysisChat103＋CaseFormalSubmissions22共125Vue通過。既有Chrome補個人teacher view無正式區／提醒、學生仍有正式區，連學生提交→teacher review→退回完整流程，師生1440／390共6/6通過。Vite／diff check通過；只更新7173 static index-ClxCPL1-.js／index-ncOD_3sK.css，不重啟／清Raw、無API／DB／Prompt更動，未commit/push；規格與agents同步。

## 2026-11-24 Raw新增語言指示，中文偏好zh-TW

使用者要求Raw依提問語言回覆、中文優先臺灣繁體。明確將原無應用system模式改為language-only instruction：Respond in the language of the user's current message, unless they explicitly request another response language. For Chinese responses, use Traditional Chinese (Taiwan, zh-TW), not Simplified Chinese (zh-CN).

RawChatSessions.Send先放唯一system，再接完整LangChain history及當次user，原CaseChatBudget計入此指示；成功後仍只把user／assistant加入buffer。換模型／換語言不遺失歷史、不把system當聊天回傳，不用profile全域強制中文prompt；A–D與其版本完全不改。QwenChatML transport註解及效能dialog文案明確標語言-only、不再稱Raw無system，四profile設定與低層provider行為保持。

新增4模型實際wire mock＋budget測試共5項先紅（缺system／舊預檢可過）後綠；更新原Raw序列檢查以涵蓋system並保留完整buffer／隔離／清除／失敗／容量測試。84相關後端通過，含兩輪換語言、exact角色順序、唯一指示、Omni generate ChatML、無全域prompt、A–D原system不受影響。4隔離DB測試確認Raw不建立session／message或正式統計、選模記憶、完成前授權及學生拒絕；非空升級036→043／rerun指紋通過，schema已刪。24 dialog Vue、正常VS含Vite、diff check通過，無介面流程變更，未跑無關完整套件或真實模型語言品質驗證。

只停止已驗明7173舊PID31388，同bin/Debug重啟PID36420，courses200／匿名API401，static index-DEoMdYjt.js／index-DL59iGy8.css；Raw暫存清空、正式DB歷史不動。無新Migration／模型設定修改，未commit/push；agents、規格、Ollama及個案流程同步。本節取代先前Raw完全無應用system的現行效力，舊記錄留作時間脈絡。

## 2026-11-24 教師階段說明與核心問題合併

依使用者截圖合併重複區塊：教師／TA每個native details summary含階段中英名稱及coreQuestion，桌面雙欄、650px以下上下排列；詳細描述／topics／writingFocus在原row下展開，刪除教師底部重複table，學生原單階段與四核心問題表保留。仍共用stage-guidance.json、不改其內容／System Prompt，預展目前階段及原說明限制保留。

先於既有三角色Vue流程加合併檢查，教師／TA兩項因舊table存在失敗；實作後103/103通過。四既有Chrome師生1440淺／390深通過，含核心問題收合仍可讀、Enter展開／收合、學生不變、草稿及零新增請求；截圖已視檢。Vite與diff check通過，static index-CDFFRM79.js／index-ZkweeFXR.css供7173，不重啟／清Raw、無Migration／API／授權變更，未commit/push；規格與agents同步。

## 2026-11-24 功能頁籤新增Lucide圖示

依截圖要求，以已安裝@lucide/vue的PencilLine／ClipboardCheck／MessagesSquare為作答／回饋／AI對話測試加入17px裝飾SVG，不裝FontAwesome；保留文字、鍵盤、可及名稱及權限。相關103Vue、原4Chrome師生桌面／手機（補圖示數及aria-hidden驗證）、Vite及diff check通過，桌面已視檢。static index-BPZ_ANmJ.js／index-OjgOwlXe.css供7173，無重啟／Raw清除／後端／DB／Prompt改動，未commit/push；規格與agents同步。

## 2026-11-24 僅Raw新增預設關閉的Enter傳送

依使用者要求新增Raw-only原生checkbox role=switch，標示Enter傳送且預設off；開啟顯示Shift+Enter換行。狀態只在Vue記憶體，不寫storage，重整off。鍵盤處理先判Raw／開關，再排除Shift／Ctrl／Meta／Alt、IME組字狀態／isComposing／229；未修飾Enter preventDefault，repeat不送，其他走原send guards與重試。A–D無開關且Enter維持換行，不改API／授權／模型／Prompt。

兩個Vue流程先因缺開關而失敗、實作後相關103/103通過，涵蓋off／modifier／IME／repeat／防雙送／formal隔離／新頁off。兩Chrome1440淺色／390深色驗實際Enter換行、Shift換行、IME不送、按Enter僅一個合成Raw請求、A–D不送及reload關閉；首輪因Playwright預設dismiss原Raw離開警告而未切頁，測試補明確accept後2/2，未改離開保護。Vite與diff check通過、手機開關截圖已視檢。static index-DIrj1uEv.js／index-IGV6GYEa.css供唯一7173，無重啟／清Raw／Migration，未commit/push；規格與agents同步。

## 2026-11-24 階段頁籤只將字母包為分類色徽章

依使用者截圖，CaseAnalysisChat phase tabs拆為字母badge與中文span，僅A／B／C／D使用theme分類深色底白字。完整aria-label及原文字空白保留，選取／路由／鍵盤／中文樣式不變。首輪101測試有1項發現字母中文空白遺失，補顯式空白後101通過；原2Chrome預覽流程加入四徽章色／白字／中文透明及accessible name檢查，1440淺色／390深色2/2通過，Vite與diff check通過、桌面截圖視檢。靜態index-B5AaW4p6.js／index-Dewg2_Hr.css已供7173，不重啟或清Raw，無後端／DB／API／Prompt變更，未commit/push；規格與agents同步。

## 2026-11-24 捨棄Teams配色與強化功能對比

使用者要求各頁功能有更明確視覺區分，後補充ABCD亦可改色。檢查既有App／style.css／PortalPanel／課程與個案分析CSS，原紫色同時用於導覽、按鈕、原文及選取。新增獨立theme.css集中light／dark語意色，保留既有Vue與排版；main原style後載入，style.css只保留排版與字型基礎。深藍導覽／明確selected列、青綠實心執行按鈕、有框替代按鈕、panel標頭與資料body分色、輸入框邊界、表格斑馬紋；原文暖底、AI綠底、composer藍灰底。scope內硬碼紫色同步改tokens，危險按鈕深紅底與深色錯誤文字亮紅分離。

ABCD使用藍#1d4ed8／琥珀#9a5b05／紫#7c3aed／玫紅#be185d，深色outline／underline用#93c5fd／#fcd34d／#c4b5fd／#f9a8d4。徽章／選中白字及✓、未選外框、混合選取、文字代碼／ARIA、目前階段藍點、hover與圖例保持；參考標題亦沿分類色。不改分類內容、Prompt、模型、授權或DB。

154相關Vue通過；Chrome初版12及補充7通過後，最終23/23涵蓋師生Dashboard／grades／unit、教師學生預覽、原文完全保留與四分類徽章、跨分類選取、局部hover／tooltip／legend、作答／回饋切換及草稿／copy。新增4個1440／390×light／dark實際composited對比檢查，代表性標題／提示／nav／主操作／input text>=4.5、input border與外層>=3、無橫向溢位。Vite build及diff check通過；現有500KB chunk提醒保留。初次轉換腳本cwd錯誤而未執行，修正至repo root後重build；新對比測試getByLabel參數語法修正後7及最終23成功，不為測試改業務流程。未重跑無關完整測試，不宣稱全站WCAG驗收。

人工視檢1440淺色首頁／作答、390深色課程表單／B回饋，截圖皆使用合成API fixtures，不寫DB或使用真實答案。唯一7173仍PID31388，courses／CSS200、匿名API401；新bundle index-Bopz87Kt.js／index-BQzxVR6L.css，沒有重啟或清Raw。無Migration、未commit/push，其他未提交成果保留；agents／規格／標註UI同步。

## 2026-11-23 Qwen3 provider timeout 診斷與修正

使用者提供Qwen3實際封包並補充早上增加token預算。只解析長度／選項：system2583字、本輪answer745字、66slots、num_ctx32768／num_predict4096，沒有歷史或think欄。預設短合成請求64輸出token全用於thinking、無content；think=false回3tokens。66欄合成256token探測預設亦無content、think=false開始產生JSON，兩者約29–33秒；這是刻意限輸出，非分類完整性驗證。正式規模但全替換為無敏感合成片段的compact／think=false請求最後340.68秒、input4067／output2793／stop、66欄全部回填、thinking0。原180秒不足以容納此實測，不宣稱重現原使用者逾時或模型語意正確。

唯讀Ollama0.40.16 show列Qwen3 thinking能力；32K載入footprint9.62GiB、VRAM4.01GiB，可能有記憶體與速度代價，未推定確切硬體／GPU offload率。官方thinking控制文件確認省略think採模型預設。未修改遠端Modelfile或服務log策略，不把應用端不儲存當基礎設施無留存。

僅qwen profile改Think=false、既有compact格式及HTTP600秒；其餘三profile不受本次修改。OllamaOptions／wire nullable Think只在指定時送出；timeout診斷使用實際HttpClient.Timeout且不帶敏感例外。pending lease原只覆蓋一／兩次呼叫，修為分類＋有界重試2次，B長文含可選評語修復3次，加30秒；不增加實際呼叫數。

先紅：兩個mock/profile測試缺think／秒數、DB lease預期1230實得630；後綠73聚焦payload／容量／模型／評語／inspection＋1隔離DB lease（A1230秒、B1830秒），非空036→043升級與rerun指紋保留、group_test schema已刪。正常VS含Vite build及diff check通過；無前端行為變更，未重跑無關Vue／Chrome／完整後端。唯一7173已重啟PID31388，courses200／API401，新bin四profile核對，static維持index-DSVpev3x.js／index-eR4FEaQw.css；Raw暫存清空、持久化歷程不動。無新Migration、未commit/push。600秒仍為有界等待，長文與負載可能繼續逾時，品質需人工核對。

## 2026-11-23 學生作答預覽可讀與測試範圍精簡

使用者要求教師學生POV可開作答、看各階段要求，但input disabled並回教學模式做模型測試；另問是否需500–600tests。稽核舊readonly同時阻擋tab與整個form，故CaseAnalysisChat分離studentPreview／canViewWriting與readonly。預覽預設write、保留四階段student guidance與分類參考、停用input／submit且send/retry內仍拒preview；不改後端、Prompt或學生作答權。教學練習提示在preview隱藏，另給預覽說明及原生同課view=teaching連結，沿原router／experience權限還原，不在學生POV直接開測試模型。

新單一Vue流程先失敗再修復，一個case走四phase、頁籤往返、學生指引、禁用輸入／submit、禁止model／Raw／維護，模擬繞過input也不POST。相關101/101，Chrome1440教師預覽淺色／390深色2/2（全部階段、零mutation、返回教學Raw可選模）、Vite／diff check通過，手機disabled樣式截圖已視檢。沿現有fixture補真實X-Portal-View唯讀flags，不用UI隱藏替代API。此UI-only未重跑完整後端／全Vue／全Chrome；上次515／460／81完整結果留其歷史脈絡。

唯讀盤點後端52個測試來源檔／515 runner案例、前端70檔，總數包含參數化角色／模型／階段與平台其他功能。未以降數刪除有用保障，新增npm test:case-chat與test:e2e:case-preview、docs/testing.md及README分層指引；實跑新指令101約4.5秒、Chrome2約2.5秒。一般sandbox discovery受loopback限制，改唯讀提升後列項完成，未執行DB寫入或改測試結果。

只更新7173 static index-DSVpev3x.js／index-eR4FEaQw.css，原PID35924／courses200，不重啟／清Raw，無Migration、後端／模型配置改動，未commit/push。規格、權限、交接同步。

## 2026-11-23 依使用者要求啟動7173

唯讀確認7173無listener／HTTP000後，以既有bin/Debug app在Development隱藏啟動，固定https://localhost:7173。新PID35924，/courses HTTP200。沒有重建、修改程式／資料或開啟第二環境；agents執行狀態同步。

## 2026-11-23 AI回饋歷程fetch按鈕每次五筆

使用者要求fetch append5且只按鈕觸發，非infinite scroll。稽核發現舊stage GET與所有mutation都傳整段歷史，故新增可選分頁DTO／HistoryPage partial與route query，連Send／Retry／trash/restore一起有界；不指定paged仍保留舊API。SQL先以created_at／session排序／sequence穩定排名，再套model／trash／before，LIMIT6僅lookahead IDs，body只取前5份user及同session reply；同repeatable-read metadata提供全部模型／總數／實際active尾筆，session統計仍完整。無Migration、原文／快照／模型與Prompt不改。

Vue沿api(fetch)明確button續載、ID合併去重、保留選取與草稿；先紅後綠驗5→10→餘數、捲動不fetch、失敗重試、雙擊鎖定、過期model頁取消。獨立review再驗出並修復：selected trash清filter、併發新首頁與舊prefix gap、完成／idempotent回覆不在前五、filter外失敗沒走retry、修改來源#N漂移、還原舊項錯選。加入有界owner-scoped Target直查（不自動掃頁）／focused prefix重設／失敗刷新帶本次request／捕獲revisionParentNumber，另補filterGET失敗回復、晚到restore generation guard及還原維持model。新回歸先失敗再修，最終review無其他可行動問題。

完整隔離DB515/515（含新增4項paging測試）、非空036→043升級／rerun與指紋通過並刪schema；Vue460/460；Chrome81/81及最終分頁2/2（1440教師淺色／390學生深色、filter/trash、錯誤重試、併發完成目標）通過；VS含Vite與diff check通過。最初重用舊compiled upgrade helper錯套到043造成039指紋假失敗，確認是舊helper未分段，重建當前source後升級通過，未改Migration或正式DB；跨課程拒絕沿原404，測試不擅改成403。截圖已視檢，去除截圖時固定nav遮罩不改產品UI。

只重啟已驗明唯一7173的bin/Debug，PID11408→28444，courses200、匿名paged history401，index-zB-ie8v_.js／index-C6LzIue2.css。Raw暫存因重啟清空，持久化歷史不改，未建立平行埠／儲存、未commit/push。同步規格／權限／輪次與短plan，保留舊全載歷程設計的時間脈絡。

## 2026-11-23 全profile context與byte預算修正

使用者回報預檢UTF8 14056/48000、估token14056/12288、context16384／output4096，未呼叫模型。稽核為三舊profile context16K＋CJK3近似byte計數，CaseChat外層仍預設12KB；Omni已CJK2／24KB但亦16K。show唯讀核對Llama131072／Qwen3 40960／Breeze與Omni32768後採共同32K，不取消guard。四profile分別增num_ctx32768／CaseChat48000、三profile模板overhead16補512以與Omni一致；不改CJK係數、num_predict、ChatML／chat、system合併、重申、抽樣或Prompt，原文／DB歷史／Raw隔離不動。

四profile同14KB尺寸、輸出仍預留、模型選擇載入與full wrapper測試先確認舊配置10項失敗，再修設定。四phase×四profile驗2125字85分句（含重複slot文字）、完整課內prompt／原文與num_ctx，Raw三則無system及原輸出額度。首版測試誤把GeneralChat enum納入stage，改明確四階段，未改產品。相關47通過；最終可執行後端426通過／85條件DB略過（無DB邏輯變更，不另建schema），標準VS含Vite與diff check通過，保留既有chunk提醒。

兩主機四模型bounded1-token合成實測皆接受num_ctx32768，input tokens依序Llama3033／Qwen3 3026／Breeze6021／Omni3026；done_reason length是刻意num_predict1，僅證傳輸／容量，不證正式JSON或分類品質，無真實答案／DB寫入。Local與相關環境容量無覆寫。只終止已驗明7173舊PID26768，建置後同bin/Debug重啟PID11408，courses200／匿名API401，bin四份容量核對正確；Raw暫存清除、持久化資料不改，無Migration或第二埠／環境。規格／Ollama同步，未commit/push。

## 2026-11-23 分類modal改為單項表單

使用者澄清要逐項選擇編輯，而非一次列全分類輸入欄。重用同一modal/API：預設精簡分區清單→單項表單→儲存返回清單。分類列不掛input／textarea；返回取消以savedData還原，成功以伺服器回傳版本為準，焦點回原列，既有expectedVersion／409與權限隔離保留。新增分類也經單項設定才儲存；既有分類不可移除，舊規則與快照不變。

新增單項隔離／取消不夾帶／payload其他項目相同測試先失敗再修復，調整原多項暫存測試為單項新增取消與保存身分保護；Vue449/449、Vite、Chrome1440／390深色2/2及diff check通過。Chrome驗清單零textarea、單項僅兩個textarea、返回還原、Esc／焦點、儲存回清單、新規則下輪使用／舊回覆快照保持；桌面清單與手機單項截圖已視檢。首次load完成不移焦新增按鈕，原header初始焦點維持。只更新7173 index-Pfpdydt9.js／index-DV5yUXLi.css，不重啟／清Raw，無DB／Migration／後端／API／Prompt更動，未commit/push。規格、交接與標註UI同步並保留前次modal設計時間脈絡。

## 2026-11-23 教師分類說明清單移入modal

依使用者要求，原CaseClassificationRules頁內details改為單一紫色編輯入口＋native dialog，重用全部既有欄位／增減／驗證與版本API。沿專案dialog風格，新增有名稱的modal、原生背景隔離、可見控制的Tab循環、回入口焦點、固定header/footer與可捲內容。關閉／Esc還原最近接受的規則並清新增欄；取消GET遞增generation／abort避免遲到覆寫，重開新controller。PUT期間不允許關閉，避免不明儲存結果；permission/course/user切換仍立即清除。舊snapshot、AI prompt配置及授權不改。

先改modal可見性／取消／新分類／晚回應／保存中保護測試確認失敗，再實作；另用失敗測試抓出重開沿用已abort的signal並修正。Chrome首輪顯示native modal末端Tab會移至body，沿既有dialog方式補顯式focus循環後桌面1440／手機390深色皆2/2，含取消不PUT、重開還原、儲存版本與下一輪採新規則／舊回饋快照不改；截圖已視檢。Vue全448/448、Vite與diff check通過，既有bundle大小警告保持。普通sandbox無法讀取loopback，改唯讀提升檢查確認7173仍200、PID26768與新static index-CPiil10V.js／index-CIkHRmNG.css；沒有重啟或清Raw。UI-only無DB／Migration／後端變更，未跑無關後端，未commit/push；規格、交接、分類UI同步。

## 2026-11-23 ABCD分類收進徽章模式

使用者要求把ABCD工具放入分類徽章頁籤。PhaseAnnotatedAnswer原已同annotation-panel，新增badgeMode&&hasAnnotations可見性，plain不再顯示分類工具／空提示；外部legacy Teleport host同樣hide，保留DOM及原state操作。hide-all切原文並聚焦tab，原mode watcher清選取、預覽與定義／dialog，無孤立tooltip。原文copy及撰寫定義參考保持。

新單元測試先失敗再修復，驗同panel／plain隱藏／badge顯示／hover清除／焦點；舊phase tab可見性測試明確切徽章。Vue全444/444、Vite、Chrome相關14/14與完整78/78、diff check通過，1440淺色原文／徽章與390深色徽章截圖已視檢。新增Chrome首次選到較新source而比對原稿，改明確選原稿；舊互動測試在plain直接按現已隱藏的分類（含合併徽章測試末尾hide-all），改先啟徽章，原文斷言及分類／證據檢查保留，沒有為測試改產品預設。UI-only，7173提供index-BIQdpuRV.js／index-BEP4FGGE.css，無重啟／Raw清除、後端／DB／API／Prompt／模型改動，不跑無關後端；規格、輪次、標註UI同步，未commit/push。

## 2026-11-23 扁平回饋歷程與已用模型篩選

使用者釐清Raw如Teams多輪，但正式instructor feedback應一份作答／回饋為一項，不再以多版本房間分層，並將select改模型篩選。稽核確認既有DB已可精確配對user與reply且後端允許同人同課同階段跨session completed revision來源，因此採API既有history的純前端投影，不移資料或改服務。新增caseFeedbackHistory按日期／舊缺日期穩定順序編號，reply只在owner session配對，歷史model回覆優先／request fallback／unknown保守顯示，篩選前定#N。移除session／restart UI，closed歷史不再鎖composer，active尾筆retry限制保留；diagnostic/trash鍵沿真實owner。

新紅綠測試含跨房間同模型／單房間不同模型、退役／NULL模型、單份配對、全域編號、篩選不改草稿或下一模型／request body、closed copy跨房間ancestry、新結果跨篩選揭露、僅trash模型空詳情。原7項舊導覽測試改驗模型與統一歷程，不移除正式快照／草稿／權限意圖。Vue443/443、Vite、Chrome全76/76及diff check通過，獨立read-only review無可行動問題。新completion測試先遇jsdom缺scrollIntoView，補測試stub而不改產品。新Chrome起初以getByLabel精確選取含options文字的label無法定位，改用實際可存取combobox名稱；keyboard測試選無AI的歷史attempt後要求next-stage造成等待，改回選有feedback來源，保留取消離開斷言。桌面／手機淺深截圖已視檢無溢位。

只在既有7173提供新static index-0PXAQKoZ.js／index-DYWbBA_F.css，courses200／受保護API401，PID26768保持，無重啟／Raw記憶清除。無DB／Migration／後端／API／Prompt／模型設定改動，不跑無關後端測試。維護規格、權限、輪次及短plan同步，未commit/push，保留先前對話房間設計的歷史脈絡。

## 2026-11-20 四階段通用撰寫指引與評閱提示

使用者提供A–D四段說明／面向／撰寫重點與核心問題對照，註明並非原始教材摘錄；後續「一起改」明確擴至教師、學生、AI。新增同源stage-guidance.json及CaseStageGuidance.vue，教師／TA可查四段、預展目前段，學生composer看目前段，兩者均有核心問題表與未核對來源聲明。Raw隱藏、學生POV無教師區，點閱不改草稿或發請求。C# CaseWritingGuidance從embedded resource讀同份JSON，CaseChatPrompts user.outputRequirements帶當前指引，不把整理稿當事實／必填表，不新增分類或變更停用碼。原教授system全文與課內規則不動，A/C/D版本v8、Bv10；無新DB／API／Migration。

獨立review指出B長篇評語重整會漏新指引，補失敗wire測試後在RepairRequest可信system追加相同B指引。新增完整wrapper容量預檢；測出B2125字受重複user指令擠壓，精簡B重複user敘述（原system仍完整），AI引用省略已重複的一般B描述，核心問題／全部面向／撰寫重點保持，四階段Omni2125字實際wrapper皆通過，未調profile/context/token預算。Brepair fixture改用已部署Omni16384／CJK2，與過往跳過wrapper預檢的預設估算分開，未放鬆產品限制。

503DB後端（含新指引／四階段容量／Brepair與原文隔離）、436Vue、非空升級rerun、Chrome9及VS含Vite通過；測試schema刪除。新Chrome起初選view後填隱藏composer，確認是測試步驟而非產品問題，明確選write後9/9。1440教師與390深色學生指引截圖視檢正常，keyboard／role／無多請求／草稿保持通過。真實Omni既有合成66分句以新指引正常stop，input4116/output3677，65非空唯一標註至末744/745，所有slot回填且容許空碼；不宣稱分類品質或臨床正確。無合成答案或回覆新增DB，文件只記統計。

7173已重啟PID26768，bundle index-Bzzk7Ace.js／index-mHeLbH0X.css，courses200／受保護API401，Raw暫存因重啟清空，歷史及正式快照不重寫；新作答才使用新版。NuGet probe脆弱性查詢仍暫不可連線（快取相依可建置）；Vite既有大bundle提醒。更新agents、規格、Ollama、維護／輪次及評估；保留前決策時間脈絡，未commit/push。

## 2026-11-20 複製操作靠右與移除重複刪除入口

依使用者調整，actions slot加靠右flex容器，窄寬換行仍靠右；一般round-heading的「移至垃圾桶」移除，只保留trashView還原。側欄卡片X、取消確認、配對回覆trash／restore、closed session、pending／正式提交保護、草稿保持等既有流程不變，相關測試改走選取卡片X。

新增操作排列斷言先紅後綠；相關Vue130/130、Vite、Chrome7項trash／closed／卡片保護及3項1440／1024／390按鈕right-bound幾何／分類通過，合計10/10。1440淺色與390深色截圖已視檢，複製在右、無重複垃圾桶文字、未溢位。diff check通過；7173更新index-CndzKNyp.js／index-G2Ca_jsR.css，僅static不重啟／清Raw、不改DB／API／Prompt／模型、不跑無關後端，未commit/push。同步agents、規格與輪次，保留舊時間脈絡。

## 2026-11-20 紫色完成按鈕與輪播狀態整合

使用者希望「AI已回覆」入口紫色且留在carousel效果內。AiReplyWaiting新增completed／resultHref／resultLabel及view-result事件，父層以同一元件從等待切完成，原avatar／輪播指示線保留，完成圖示、紫底白字連結取代打字／spinner／提示控制。完成停timer，新請求清pause重播；未假裝真實token streaming。parent沿既有latest-result事件導向、#N、版本選取、history捲頂、smooth／reduced-motion捲動與focus；狀態卡不算聊天歷史，failure無完成入口。

新completed lifecycle測試先紅後綠，再補「先暫停→完成→下一輪」重現paused殘留並修復。相關Vue86/86、Vite、Chrome4/4（1440Raw／390正式完成卡及兩尺寸workspace跳轉）通過；新增確認紫色白字／無spinner／完整狀態線與原跳轉，桌面淺色與手機深色截圖已視檢、無溢位。僅static更新7173：index-EXuKRheX.js／index-uzDMnNJ2.css，不重啟／清Raw、無DB／API／Prompt／模型修改；不跑無關後端，未commit/push。更新agents、規格、輪次文件，保留前版時間脈絡。

## 2026-11-20 長文分類中止根因與有界分句傳輸

使用者合成全階段範例745字／66分句的舊回覆到332字停止；唯讀統計與同模型重現均48原始／48保存，24唯一位置碼組，單一手術碼同位置重複24次。input2774/output3160、stop，排除這輪token截斷與前端漏失。僅提高上限128實測仍因迴圈用完5120而length，故未以提高token額度當修復。

長文32–128有界分句改用固定欄位schema，模型逐一回碼（允許空）後精確還原原文位置的舊annotations陣列；無語意自動補標。缺漏／重複／未知欄拒收。短文機械重複另有一次fresh retry；原碼集合／狀態及不同出現位置保留區別，重試不帶舊稿或壞回覆，效能合計呼叫。正式上限128、Studio獨立保留48，四profile／Raw／正式5120不改，新A/C/Dv7／Bv9提示快照版本。真實Omni同範例新66筆／66唯一位置、末744/745（末標點不標）、input3964/output3905/stop，不是碼正確性驗收。

043新增相容CHECK升級，保留role／array／NULL及歷史trigger。非空042含48筆歷史升043、rerun、原資料指紋／trigger相同、49／128筆持久化、129及user標註拒絕通過；正式public已套，七表指紋不變。新增失敗測試先紅後綠，495DB後端、432Vue、Chrome68及VS含Vite通過。獨立review無可行動問題，補四profile長文及壞slots測試。NuGet脆弱性來源暫無法連線僅probe警告、正式VS建置成功；Vite既有大bundle提醒。合成原文與回覆未寫入文件或新增DB學習紀錄。

追加UI steering：ABCD工具改位學生文章下，移除parent前置Teleport host，元件inline工具／無標註提示與history側欄保持。DOM順序單元先失敗後修復，Chrome幾何改為answerBottom<=categoryTop，桌面／手機與淺深色互動通過；1440淺色及390深色完整截圖已視檢，工具在文章下、欄位換行與對比正常。只有7173更新，PID27164，bundle index-H9-uCcCN.js／index-CmBP1hjR.css；courses200、API401，Raw暫存因後端重啟清除，不動持久化歷史，未commit/push。同步規格、Ollama、分類UI、評估及維護文件，保留舊決策的時間脈絡。

## 2026-11-20 原文純文字／選分類自動徽章（現行）

使用者要求原文固定純文字，分類啟用選取時自動切徽章，避免沒有代碼的底線。PhaseAnnotatedAnswer 沿原 underline key 保持caller相容；只有 badgeMode 渲染 annotated spans／references，且原文 spans 不再 role=button 或處理hover／focus／click。emphasize與showAll有選碼時切badges，sync mode watcher在顯式plain清篩選，hideAll真正回plain；取消最後一碼／取消全部選取保持badge但無持續底線。徽章局部hover／focus／說明dialog、ABCD色／引用快照／run合併／文字copy均保持。PhaseAlignmentNotice同步plain未顯示標註文案。

新增自動切換／嚴格plain／show-hide流程測試先紅後綠；更新既有14項對舊無代碼span的假設，說明操作改走badge，來源比對移除呈現的badge文字、選取只計有underlinePhases者，沒有刪證據測試。Vue全432/432、Vite與diff check通過；獨立read-only review無可行動發現。Chrome新增驗收整合於原測試（總數68不變），targeted26/26、compact2/2及最終full68/68皆exit0，1440淺色／390深色的選取與嚴格原文截圖已視檢，無溢位或可行動問題。7173 /courses200已供 index-BAo8G1w5.js／index-mXH6VVv2.css。Chrome適配中修正CancelAll在legend外的定位、notice舊文案及既有compact測試在resize後直接讀到舊座標，後者改expect.poll仍要求實際viewport範圍，沒有為測試修改產品定位。僅前端、不重啟／清Raw、無DB／API／Prompt／模型改動、不跑無關後端，未提交推送。規格、標註UI、輪次與既有短plan同步。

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

新增層級／Raw返回階段測試先紅後綠，既有 helper 改走可見的上層入口再切下層；Vue 全429/429、Vite、Chrome targeted15/15（含Raw位置及手機分類view狀態）與獨立read-only review兩次通過（含form移動，未發現可行動問題），最終完整Chrome68/68、exit0；diff check通過。桌面作答與手機回饋的新兩層畫面已視檢，Raw桌面1440／手機390上下位置補驗2/2，截圖已視檢；上層三tab順序及訊息在輸入框上方皆正確。首輪瀏覽器舊測試仍依自動切換空階段與上層狀態的假設，先調整兩個workspace斷言；後發現手機的fixture從A切C後仍在作答，修helper在明確要求檢閱時先點上層回饋，multiselect／badge回歸恢復，未改產品來迎合舊假設。舊測試預期空階段自動跳作答，依本次「保持上層狀態」改為維持回饋；鍵盤改手動選取及正式審閱入口改button。7173 /courses200提供 index-CN-zKKOx.js／index-B3qSXk2g.css，僅static更新，不重啟／清Raw、不開其他port、不跑無關後端，未commit/push。規格、輪次及既有短plan同步。

使用者追加：AI 對話測試的聊天訊息置於上方，輸入框放在下方；採真實 DOM 閱讀順序（先 log 再 form），保留輸入框下方等待／完成提示。A／B／C／D 作答／回饋仍以原 v-show 分離且保留元件與草稿。既有 Raw 單元先驗失敗再移動 form，桌面／手機 Chrome 增加訊息位於輸入框上方的 bounds 驗證。



## 2026-11-20 已提及分類：未選外框／選取填色（現行）

已辨識分類及全類按鈕預設透明底、ABCD分類色外框與文字；選取畫底線後才填分類色、白字與勾選。取消後回外框；部分選取的大類以虛線外框表示，不填色。深色主題外框／文字沿既有亮分類色，選取填色沿既有白字對比色。顯示／隱藏全部、取消選取與copy等操作保持平台紫色；未提及文字列、徽章、hover定義與底線互動不變。

PhaseAnnotatedAnswer僅局部CSS與hint，更新既有Chrome外觀斷言（含mixed及ABCD色）未新增測試模組。Vue47/47、Chrome相關7/7（1440／1024／390，淺深及多選／B）、Vite及diff check通過，桌面外框與手機深色填色截圖已視檢。7173新bundle index-DWIj2eqn.js／index-BtfCM8Zl.css，無後端／API／Migration／Prompt／模型修改、不重啟／清Raw，不跑無關後端或全套測試，未提交推送。規格與標註UI同步。

## 2026-11-20 分類頁籤與未提交版本右上角移除

使用者先要求將A／C／D分類標題改水平tabs及真實階段藍點，再要求每張未提交作答右上×先確認再刪除。沿既有可還原trash流程，沒有永久刪除：parent依正式快照analysisMessageId保護所有歷史來源，含returned；學生正式metadata讀取成功前不提供刪除。pending的X停用，busy全部停用；唯讀／POV不提供。刪未選卡保留選版與草稿，原source被移除才清連結但保留文字；版本號不重編、formal snapshot／統計保持。分類tab只列mentioned groups，預設current或first，切換不清跨phase分類選取；ARIA／方向鍵／HomeEnd／手機內部水平nav保持。

SetAttemptTrashed在與SubmitFormal相同stage lock內檢查任何正式來源，回409且不寫trash audit。SubmitFormal仍排除trashed source，race只允許一方成功；舊版已trash正式來源可還原。測試先重現正式來源／已退回可刪及並行兩方成功三個失敗，再修guard；新增3backend cases，原returned test改409。授權獨立group_test schema內479/479與非空036→042 migration／rerun指紋通過，finally清schema。無新增migration或修改public資料。

新parent X兩case先失敗再修；list11、parent79、formal20皆過，全Vue428/428。獨立review發現focus在busy解除前被disabled控制忽略，已移finally解除busy並nextTick後還原焦點，補Chrome nativefocus斷言，focused90/90通過；其餘鎖／metadata／權限／恢復無發現。Chrome首輪65/68通過，三項既有B色彩檢查直接evaluate讀到CSS transition中間值；改retrying toHaveCSS仍精確比對同一色，不改產品樣式，targeted B4/4及新phase／X4/4通過。最終完整Chrome68/68、exit0（1440／390含X位置、取消、選版／草稿、busy／pending／readonly、legacy restore、原生焦點與階段tab／藍點／跨phase選取），diff check通過。1440／390分類tab及X截圖已視檢：dot標真正stage、所選tab獨立、手機nav內捲／body無overflow，X在未提交卡右上、pending停用、formal隱藏。

初次標準VSbuild受原7173 PID24040鎖exe失敗（隔離環境process檢查不可見），提升唯讀檢查確認listener與exactpath後只停止該程序，重跑標準VS含Vue成功。恢復同7173 PID16224，實際/courses200、新bundle index-DEvx0Jp2.js／index-BR_B5i4H.css、正確API匿名401；首次誤用/config不存在route為404，後以真正GET base驗401。未開其他環境；Raw memory因restart釋放、正式DB歷史保留。規格／交接／輪次／標註UI／權限及既有短plan同步，保留舊決策時序、未commit/push。

# 開發歷程與決策紀錄

## 2026-11-20 下拉選版改為平面#N版本清單

使用者要求移除dropdown行為，黑色標題改#7、日期作副標題，避免7次分析卻又出現原始／第二次修改的雙重計數。新增RevisionHistoryList取代Select元件及其測試，原生ul/li/button全部常駐、無重複selected摘要或內捲、aria-current單一選取及單一Tab入口，方向鍵／Home／End同時選取與移焦，busy停用。標題使用theme文字色，保留淺深可讀性。

CaseAnalysisChat沿既有conversation內round ordinal產生#N/date，未因trash改編；所選heading與latestlink同步#N，copy以#N來源說明，刪除僅用於UI的revisionLabel祖先計數與已無用途的roundPicker.resetScroll。保留後端revisesMessageId、immutable歷史、正式version、native對話紀錄與日期diff及作答／查看狀態。沒有資料遷移或重新呼叫模型。

以新native-list6項測試對舊dropdown重現全紅後實作，最終fullVue419/419（含chat77及list6）通過。Chrome更新常駐按鈕／#N日期／keyboard／latest及trash編號期望，targeted9/9與full64/64皆exit0。Vite、diff check與獨立read-only review通過，桌機／手機常駐與日期清單已視檢。7173 /courses200核對index-DHybl6E9.js／index-DNeZEX71.css，未重啟、不清Raw、無API／DB／Prompt／模型變動、不跑無關後端、未提交推送。規格／交接與feedback-rounds同步。

## 2026-11-20 下拉歷程自然展開，不再多層捲動

使用者指出已是下拉選單，不需要其中垂直捲軸。移除RevisionHistorySelect的320px／40vh上限與overflow，history rail取消sticky／viewport高度限制／overflow，讓全部選項自然展開並使用頁面捲動；保留原收合／ARIA／鍵盤／日期／ID及完成連結。未更動分類長說明或雙欄diff的必要內捲。

更新既有Chrome測試，不再注入80px maxHeight製造內捲，改驗options與rail皆maxHeight none／overflowY visible、完整高度、選版及latest focus。Picker Vue6/6、Chrome4/4、Vite及diff check通過，1440展開圖已視檢。7173 /courses200供index-D_RtCZYg.js／index-DxXxR4w1.css，未重啟／清Raw、無API／DB／模型／Prompt改動、不跑無關後端與fullsuite、未提交推送；規格／交接／feedback-rounds同步。

## 2026-11-20 作答／查看分頁籤及分類圖例重複說明合併

使用者指出編輯與閱讀疊在一起，確認採同頁「作答／查看回饋」兩個頁籤。建立[短設計與驗證計畫](../docs/superpowers/plans/2026-11-20-case-workspace-modes.md)，以既有CaseAnalysisChat本地state分離，不建新路由／後端。Write為單欄editor／model／send／waiting／ready，view才顯示session／round／formal／分類／原文與AI回饋。既有紀錄預設查看，空階段作答，關閉／垃圾桶／readonly停用write。本地tab切換保留draft、revisionParent、模型與正式child狀態且不request；跨mode／session／離頁仍沿原確認。Send/retry留write，完成連結才轉view／選當次round／reset清單／聚焦reply；copy在確認替換後轉write聚焦。Raw、教師正式審閱與正式來源相符／發布權限不變。

實作中使用者追加截圖顯示三張相同C5說明。PhaseAnnotatedAnswer改本地legendEntries：以完整codes集合（排序比較）／status／explanation精確合卡，保存每段不同引用，start/end/text相同occurrence去重，位置不同相同字串保留。不同完整分類或評語／警示保留分卡；寬度依實際卡數，三個相同C5為一張352px含三quote。原始標註、DB、模型輸出、badge-run與底線不重算或刪除，不用文字近似／語意判斷。

新workspace兩項先失敗，再修至fullVue416；dedupe兩項先失敗，再修至最終Vue419/419，相關chat77及annotation/helper53通過。獨立review未發現workspace可行動缺陷；root核對dedupe不改來源。Browser加2個雙狀態及2個去重1440／390情境，原60項adapt visible state。首輪舊helper在async Raw cleanup／stage loading時提早跳過localtab，修為等待focused outer mode選取及formal tabs可見，targeted12/12後最終full64/64、exit0。驗草稿／assignment保留、busy／readonly、keyboard／ARIA、manual latest／copy、完整正式流程、原圖例3種viewport與一張三quote，所有截圖已視檢。Vite及diff check通過，僅既有chunk警告。沒有以隱藏元素操作代替使用者流程。

7173中途可供初版bundle，最後確認無listener／AiTeachingAssistant程序且curl拒連；依單環境授權用既有Debug exe／Development／--urls https://localhost:7173 hidden恢復PID24040，不重建後端、不開替代port。/courses200核對最終index-DBQYjJ3B.js／index-LJeSfA8j.css，匿名case API401。無API／DB／模型／Prompt／migration修改、不重跑無關後端、未提交推送。三持久化文件、輪次／標註說明與短計畫同步。

## 2026-11-20 操作按鈕沿用平台紫色

使用者要求將剛新增的blue primary改purple action。先核對style.css既有.button.primary為#5b5fc7、hover #4a4eb3（不直接採dark --accent，避免淺紫白字），局部套用分類／show-hide／取消與copy的background／border／mixed outline；保留selected phase色＋✓、目前階段藍標題與所有annotation色。說明改紫底，更新原Chrome顏色斷言。相關1440／1024／390、淺深、多選與B跨phase Chrome7/7、Vite／diff check通過。最新index-BxfGzycd.js／index-D7myIkL0.css，僅靜態色彩，不重啟、不清Raw、無API／DB／Prompt／模型／權限修改，未跑無關後端與unit、未提交推送。規格／交接與標註UI同步。

## 2026-11-20 移除分析選單三行重複資訊

使用者截圖反白分析完成／階段／尚未正式提交三行，要求刪除。CaseAnalysisChat roundOptions改為date title＋原分析次數／revisionLabel單行，觸發器及每個選項共用，未改通用picker元件；刪掉已無用途roundSubmission helper。原訊息狀態、正式快照、審閱及上方對話選單狀態保持。更新既有unit期望與Chrome的trigger／option一行details斷言；相關Vue82/82、1440／390 Chrome2/2、Vite及diff check通過。最新index-BtRKXXYP.js／index-BNoU3jhk.css；僅前端、不重啟、不清Raw、無API／DB／模型／Prompt或權限更動、未提交推送，規格／交接／輪次文件同步。

## 2026-11-20 提升分類操作按鈕對比

使用者要求以Bootstrap primary風格加強可點操作。PhaseAnnotatedAnswer局部分類選取、show／hide、取消選取與copy按鈕改primary #0d6efd白字，hover深藍，兩theme一致；selected沿ABCD色並加✓，mixed白色虛線保留。原文徽章、未提及文字及其定義提示不變，沒有套件／全站CSS、API／DB／Prompt／模型變更。說明文案同步新狀態，CSS規則置於通用button樣式之後避免cascade覆寫。

先更新既有Chrome顏色期望，重現舊surface白底失敗；實作後Vue42/42、相關Chrome9/9與Vite成功，涵蓋desktop1440／1024／mobile390、淺深、selected顏色＋✓／取消／mixed、原文字線與定義。Primary白字計算對比4.50:1，手機深色截圖已視檢，diff check乾淨。7173供index-6bjM_rVM.js／index-DxCADvJH.css，不重啟／清Raw、不跑無關後端、未提交推送。規格／交接與標註說明同步。

## 2026-11-20 分類可操作性排序與定義閱讀

使用者先要求可點選分類在前、未提及改中文CSV，接著澄清仍需學習定義，最終指定滑鼠移入顯示意義（利手＝慣用手）。PhaseAnnotatedAnswer將已辨識及父碼保留在原階段按鈕，空階段不顯示；未辨識碼集中底部頓號文字列，僅供定義閱讀，不套用底線／aria-pressed。分類多選／預設無線／原文徽章／hover及正式快照沿用，不因UI重算AI分類。

新增categoryDefinitions.js，從既有docs/ai-tuning/01-professor-rubric.md整理短閱讀提示，不是keyword分類或新增醫療判斷；課內／歷史snapshot description優先，原碼原名稱才用預設，改名或新碼缺定義明示未提供，安全文字輸出。兩類控制均有hover／focus tooltip，手機可點未提及文字。提示viewport定位、Escape／外部關閉、長文可內捲，keyboard聚焦時不因指標移走而消失，與原文annotation hint互斥。

先以新測試重現缺少compact列與定義tooltip，後實作；read-only審查指出focus自動捲動關閉提示、兩種tooltip並存、長文不能捲及focused tip mouseleave消失，各補red／green回歸後修正。Vue全415/415，最後custom label不誤用default補驗42/42。Chrome首輪兩案例仍用已選A1a取neutral底色，修正fixture斷言來源；最終全60/60（含1440／390定義、新增260px高視窗長文內捲、focus／mouse離開保留，與原58項AI／正式版本流程）通過。Vite成功、既有chunk警告保留，diff check通過。桌機與手機深色定義截圖已視檢；7173 /courses200核對index-D9MNvlsP.js／index-BdFAoRFZ.css。無API／DB／模型／Prompt／授權修改，不重啟、不清Raw、不跑無關後端、未提交推送；規格／交接與標註文件同步。

## 2026-11-20 基準版本／比較版本標籤

使用者指出兩側可自由選版，故將較早／較新改為「基準版本／比較版本」，同步選單文字、ARIA名稱、欄標題與差異圖例；diff演算法、日期、選取與資料保持。更新既有Vue／Chrome定位，相關Vue4/4、1440／390 Chrome2/2及Vite成功，產物index-CJXrYVHS.js／index-CFM5dvgS.css。無後端／DB／模型變更、不重啟、未提交推送；規格、交接與輪次文件同步。

## 2026-11-20 寫作雙欄比較與日期版本選單

使用者先要求inline diff改寫作導向左右兩欄，後追加分析修訂歷程改單一自訂選單、標題日期化。保留diffAnswers的有界LCS與fallback，只將equal／remove映射左欄、equal／add映射右欄；兩側各完整原文與段落，不合併讀文或加刪除線。對話框加寬至最多1280px，手機保留至少18rem雙欄，在focusable區域內水平scroll；標色含淺／深色，focus trap納入捲動區。

新增RevisionHistorySelect，單一combobox觸發可換行日期與details清單，保留原分析ID／次數／新到舊、trash與draft狀態。方向鍵／Home／End移候選、Enter／Space選取，Escape／Tab／外部pointer／focus關閉並清listener；disabled／空選項及獨立ARIA IDs有測試。分析標題／正式快照與diff labels改原始紀錄日期，缺日期明示尚無紀錄；版號／狀態作次要資訊。既有加寬原生對話選單不變。完成連結適配resetScroll，不搶回覆焦點、不展開選單，草稿保持。

先以舊合併diff重現3項失敗，再完成雙欄；picker6項新測試及整合回歸，全Vue411/411。Chrome全58/58（新增1440／390長文雙欄、保留Unicode與空白、各側標色、mobile內捲與keyboardfocus，既有正式版本比較／退回／privacy等亦過）。Vite成功、既有chunk>500KB警告保持；獨立read-only審查無可行動發現，另驗119項。桌機雙欄、手機右欄與日期選單截圖已視檢。7173 /courses200供index-DffxwRPS.js／index-Bt5xOGNf.css，不重啟、不清Raw、無API／DB／授權／Prompt／模型變動，不重跑無關後端、未提交推送。三持久化文件與輪次說明同步。

## 2026-11-20 對話紀錄寬度脫離窄側欄

使用者允許加寬或custom wrapping；選擇保留native互動、讓同一select跨工作區兩欄放上方，不擴大整個側欄或壓縮作答區。原label／option／ID與changehandler不變，移出formal rail後補formal條件防Raw顯示舊歷史。CSS最大52rem且100% viewport容器限制，未建新元件／依賴。

Chrome先重現desktop210px不滿足閱讀寬度，移動後確認超600px且實際字型canvas完整label可容納；補合成完整timestamp，避免只驗未知日期placeholder。相關Vue76、Chrome6個情境及完整label兩viewport補驗2皆通過，涵蓋原性能／Diff、草稿選取保護及主區布局無水平overflow；Vite及diff check成功，desktop特寫已視檢。7173 /courses200核對index-w-bWWURn.js／index-DkzNE2P-.css，無後端／DB／模型變動、未重啟／未清Raw、不跑無關後端，未提交推送。三持久化文件與輪次說明同步。

## 2026-11-20 對話紀錄顯示日期與版本狀態

使用者要求select menu標籤為版本—date—依日期自動編號的倒序attempts—已提交或撰寫。先確認目標為對話紀錄後，只修改既有select的options與local computed排序，不另建輪次選單／共用工具，不修改其他正式版本／Diff選單。用每個session最早user createdAt（fallback既有lastActivityAt）排序，顯示舊到新序號但新到舊列出；缺日期不編造。status只依目前正式submitted且source在本session，AI分析完成仍撰寫。保留selectedSessionId與來源資料順序、readonly／confirmDeparture機制及原正式版號。

新增一項聚焦測試先重現亂序舊options，驗三日期／number3..1／正式status、保留中間session選取與正式第7版不被重編。更新兩viewport既有學生流程檢查撰寫→正式已提交label；Vue405/405、相關Chrome5/5與Vite通過，diff check乾淨。產物index-iHvwmw5o.js／index-Cx1PvmaY.css；僅前端，無API／DB／模型／Prompt或服務重啟／Raw清除，未跑無關後端，未提交推送，三文件及回饋說明同步。

## 2026-11-20 Hover短提示、點選圖例與2／3欄

依使用者連續澄清，最終互動為hover保留原片段底線＋tooltip文字「點選開啟分類圖例」，click tag才開原完整說明；沒有tooltip內按鈕或導覽其他分類區。將PhaseAnnotatedAnswer原pinned旗標改ref、短hint和非模態legend分開，保留原quote／codes／explanation／clinical status及merged-run provenance。圖例卡片依viewport／entry數3／2／1欄，少量不留空白；主分類列表也以container queries改2／3欄，解掉先前left-rail殘留style在mainarea強制1欄的問題。

既有hover全文測試改短hint→click檢查完整legend，保留Unicode／XSS／merge／分類／原文／焦點等回歸。先重現短hint差異；read-only review抓到source捲出viewport時top負值，補clamp；另先重現focus離開nonmodal後會攔其他dialog Escape，再以focusin自動dismiss修正。關閉／Escape回tag，outsidefocus維持目的地，不搶焦點；resize保持證據與正確寬度。小型提示不放可互動按鈕，ARIA description／expanded／controls分開。

最終Vue404/404、Chrome全56/56（新增1440／1024／390三場景）、Vite及diff check通過，實際grid、局部preview／persistent filters、原文與merged證據、close／keyboard／outside政策、原效能／Diff與正式提交流程皆驗。首次Chromeoutside焦點期望太廣，改與既有nonmodal focus政策一致（只有close／Escape回trigger），診斷鍵盤測試移開pointer避免同時hover另一個icon的干擾；未修改診斷產品碼。靜態特寫已視檢，7173 /courses200核對index-CxLYHwSh.js／index-CCPweT5S.css。無後端／DB／模型／Prompt變更、不重啟／不清Raw、未提交推送；三文件、標註與輪次文件同步。

## 2026-11-20 合併原文頁籤並加入A1範例

依使用者截圖，預設無線使無／底線重複，合併成「原文」並保留selected-only underlines；編碼徽章title加同既有category-A藍底白字的A1範例。範例在tab內aria-hidden，讀屏名稱仍編碼徽章，不是可選類別、不產生原文標註／tooltip或copy內容。DOMkey underline保留，badge／hover／filter及兩tab keyboard切換不變，移除不可達none template分支。

先更新既有元件測試重現三tab而非二tab失敗，實作後32元件通過；一項main-chat跨輪測試仍找none，改驗原文模式跨輪保留及無預設線。Vue全398/398、相關桌面／手機／淺深Chrome13/13、特寫2/2與Vite通過；CSS檢查A1白字／藍底，390dark特寫已視檢。7173 /courses200供index-B8cpv9eP.js／index-ZfveVGJu.css，只有static更新，不重啟／不清Raw。無DB／API／模型／Prompt改動，不跑無關後端；未提交推送，三持久化文件及標註說明同步。

## 2026-11-20 11/19會議：正式提交、角色分離與分類篩選

先讀附件／README／三持久化文件與Git、實際service／controller／Vue／Migration及測試，建立[差異表與plan](../docs/superpowers/plans/2026-11-20-case-formal-submissions.md)。既有四phase／Raw記憶／不可變AI歷史／Diff／trash已完成，缺正式快照與規則管理；教師全草稿存取需按新隱私政策收回。保留髒工作區所有既有變更，不提交推送。

依parallel-agent skill分離annotation呈現、主UI／正式版本與分類規則實作，root整合正式後端／migration／部署。新041正式版有course/student/stage序列、來源AI與optional同課assignmentFK、immutable answer／feedback／annotations／model／prompt／rules快照、退回人／理由／時間。completed本人非practice來源才可確認，active course才寫；latest退回後新增版，requestID replay一致，跨來源409；review查出跨stage全域UUID競態與pool1 replay二次conn問題後，加request advisory鎖與讀envelope前釋放原連線，新增並行／pool1 regression。無自動分數，不把既有AI草稿回填正式版。

分類Vue預設完全無線、多選ABCD／子碼與全顯／隱，未選不用互動span；hover inline badge只畫自身run，keyboardfocus同等、pointerleave恢復既有選取，保留合併與原文UTF16。主composer上移／長文resize、收合歷史、學生乾淨學習畫面，teacher review只正式版／聚合統計。正式版可Diff，退回後再分析並建立新版；private History API403且本人歷程不減。學生Raw／指定模型後端403，staff測試保留，TA grading/statistics獨立。

042規則版本metadata與turn prompt／catalogsnapshot，透過JsonIgnore per-call metadata把啟用碼帶到provider schema與parser，無全域可變catalog、不改Raw provider本質與四profile差異。版本0沿原規則；新規則修改不重解舊分析，legacy DTO與新正式快照明確沿static defaults。重試用原system／規則，base版不同拒絕。review抓出.NET $接受末尾LF，改\A..\z並加LF／CRLF回歸；UI review抓出A7誤刪A70與關閉作業ID卡住重送，皆先重現再修。瀏覽器另抓出parent config更新導致規則編輯區重設，改多來源watch，保留儲存版本／成功提示。

後端最終476/476、0略過；036→042非空升級／重跑／指紋及schema清除通過。Vue398/398、正常VS含Vue通過；Chrome53/53（桌機／手機、淺深色、多選與局部hover、完整正式版本／退回／再提交、新規則保留舊快照）皆通過。初次Chrome的並行build靜態檔清除、modal焦點還原測試等待亦已修正，穩定最終assets全套重跑成功，截圖已視檢。初次dotnet test sandbox IPC逾90秒中止，升權正常執行成功，未以略過測試代替；chunk>500KB既有警告非失敗。未用真實病例呼叫模型或宣稱分類品質改善，四profile HTTP Mock驗規則payload，真實臨床驗收仍需教授。

Production public僅041／042 pending後套用，七表資料指紋一致、新正式表／ruleversions空、舊message rulemetadata NULL。7173核對project path後正常VS pipeline重啟PID12840→30356→17908，qwen25-omni保持；Raw清除，正式內容保存。/courses200、匿名AI401及Swagger三組新routes核對，bundle index-ieyN-WuW.js／index-1lDeOsds.css。未開其他環境、未seed正式學生作業，三文件、README、角色／五模式／回饋／Ollama／標註及交付說明同步，未提交推送。

## 2026-11-19 查看最新回饋時讓輪次清單回到頂端

使用者要求完成提示連結也捲動history panel，隨後確認指AI已完成回合的連結。擴充既有visitLatestResult，選最新round後重用相同auto／smooth設定將round-list捲至0，再沿原邏輯聚焦／捲到對應AI回覆。只於使用者點選時執行，不改草稿、Raw或歷史資料。

既有completed-round兩種reduced-motion測試先重現scrollTo零呼叫失敗，實作後相關Vue71/71通過；既有1440／390 Chrome流程增加歷程捲底後點連結驗scrollTop=0，2/2成功。Vite成功，產物index-250qcTnD.js／index-BwZRl5dm.css；既有chunk警告非失敗。無後端／DB／模型變更或重啟，未提交推送，規格／agents與輪次說明同步。

## 2026-11-19 自由 AI 聊天室提示文字

使用者指定Raw說明改為「此為自由 AI 聊天室, 用來測試不同模型環境的回應. 可在允許長度內自由測試 AI 回應效能」，CaseAnalysisChat.vue原句精確替換。僅文案，Raw記憶／上限／不持久化／統計與模型選擇規則不改。Vite成功（既有chunk警告），輸出index-C7WgNFUm.js／index-5zGu9h-9.css；無後端或DB變更／重啟，未跑不相關測試、未提交推送，agents與規格同步。

## 2026-11-19 診斷文字按鈕改側邊圖示，模型藏於 tooltip

依使用者截圖將效能／Ollama請求改為AI回覆右側Gauge及CodeXml圖示，沿既有Lucide，不新增UI套件。獨立ReplyDiagnostics負責hover／focus tooltip、aria名稱與描述、Escape／leave清理及viewport定位；tooltip顯示當輪保存模型，舊metadata缺漏明示未記錄。效能dialog同樣不以目前環境模型猜歷史。後續依「hide model name from sent chat history」移除user與assistant的model footer，保留提交選擇、DB模型資料及診斷詳情；不更動原模型retry。

先重現舊按鈕缺圖示／aria的測試失敗，再實作；初次Chrome手機回歸發現tooltip擋住自身icon，改空間不足時above／below並加bbox不相交斷言。獨立read-only review發現resize使用舊受限高度，補nextTick二次量測；新增short→tall單元測試，舊版本936>870失敗，修正後通過。清listener／timer、權限改變清tooltip、學生無request圖示及模型變更不混歷史均覆蓋。

完整Vue356/356與Vite成功；完整Chrome50/50，最後resize及user footer修正後針對desktop/mobile、師生模型選擇／Raw／圖示8/8再次通過，390深色視檢。7173 /courses200核對index-5vN8HwJF.js／index-DzaaRmMN.css，匿名AI401；服務無重啟、不清Raw，不改API／DB／模型／Prompt，未跑無關後端或migration。chunk>500KB為既有警告。保留工作區既有變更、未提交推送，三持久化文件與輪次／Ollama dialog說明同步。

## 2026-11-19 師生本人回合可移至垃圾桶及還原

使用者要求trash bad attempts。選擇可還原soft trash、僅本人namespace，不抹除正式學習證據／統計；此設計假設已在進度明示。新增040 user-only trashed_at，history assistant繼承user flag；完整API保留all rows，UI正常view與diff過濾，提供垃圾桶及還原。學生formal與staff自己practice可管理，teacher review學生只讀，live pending禁整理，closed session在active course可整理。沒有永久刪除介面。

workflow Access＋scope advisory lock後以session→message順序鎖定（與completion相同），owner／course／stage／practice及user role均核對。過期pending轉failed，晚到completion guard不接受；trash／restore相同目標狀態不重複audit。audit不寫作答，原immutable trigger保留。Retry／same-ID replay／new revision guard排除trashed來源，既有descendant FK／修訂計數保持。UI保留草稿、清被trash來源／request ID，清該輪payload capture與latest link，選留同session相鄰round；trash view不顯composer／copy／retry，還原最後一筆返回正常view。

依parallel-agent skill分工frontend及root backend／migration／測試。新增owner三role／cross-scope／paired flag／stats／lineage／idempotent audit／pending／expired late reply／preview等六個DB Facts；首次測試attribute誤用不存在Theory，改用既有DB Fact迴圈，再重現缺method contract後實作。PortalSmoke驗036→037→038→039→040分階段升級及NULL default／data fingerprint／migration rerun。最終全後端449/449、Vue351/351、Chrome48/48、標準VS含Vue成功；Chrome四種師生desktop/mobile trash取消／確認／refresh／restore及closed／readonly，已視檢390 student screenshot。獨立安全與鎖序review無可行動問題。

實際public schema確認僅040 pending後套用，前後message／session／course／grade完整資料指紋相同、原回合均NULL，不對真實學習內容做trash操作。部署前listener已由先前PID變成26464（專案bin/Debug、無額外URLargs），重新驗path／7173後停該process，用VS正常pipeline重建並於唯一7173啟動PID12840，qwen25-omni不變。/courses200／匿名AI401、bundle index-BV1Pf_QS.js及Swagger trash／restore routes核對，舊埠無listener；PowerShell缺MVC dependency的controller reflection無法解析，改由runtime OpenAPI確認，workflow／DTO reflection正常。Raw因重啟清除，正式歷史保留。原chunk警告非失敗，無模型／Prompt改動、未提交推送；更新三文件、roles、五模式、輪次及plan。

## 2026-11-19 合併連續相同 inline badge

使用者要求避免C1C1C1連續出現，遇C2再出C1需分開。先以C1三段／C2／C1與emoji原文重現5徽章而非3的失敗；新增純顯示helper annotationBadgeRuns，只接受既有驗證後segments，按完整code set（忽略順序）分run，標點／空白可跨，未標註實質文字或code set變更中斷。run以最後member的start定位badge，保留members及原annotation聯集，不改原segment／text／範圍。

PhaseAnnotatedAnswer只在badge run末端輸出徽章，tooltip active按run查詢，保留每段說明／status，加入合併片段數提示。原underline邏輯、None純文字、左分類三態及copy保持；多碼需完整相同才合併，不能僅看共有C1。unit驗碼順序／未標 prose／中途分類／no mutation及tooltip警示。

Vue340/340、Chrome43/43及Vite通過；新增1440淺／390深驗一個run一徽章、C2中斷、各說明及unsupported保留、Unicode原文完整、選碼仍強調每個原span、切underline五段及none／copy保持。手機深色已視檢，靜態審查無可行動問題。7173 /courses200核對index-CRBaJaqe.js／index-CSIb617G.css，僅前端靜態更新、不重啟／清Raw；無API／DB／Prompt／模型異動，不跑無關後端。原chunk提示非失敗，三文件及標註說明同步，未提交推送。

## 2026-11-19 新增「無」標註頁籤

使用者要底線／編碼徽章最左側加「無」。新增none與activeMode處理，保留underline預設；none render完整content文字而非隱藏互動span，因此無徽章／底線／outline或原文焦點入口。模式切換沿既有watch清tooltip，左側分類及選碼保留，切回可強調；none狀態／legend說明及PhaseAlignmentNotice改為標註隱藏／已選取，取消選取不誤稱顯示全部標註。

先以none頁籤／純文字／清tooltip測試重現缺入口，再實作。更新原兩tab keyboard expectation為三tab，另驗none後換輪保持、無storage寫入及phase notice隱藏提示。Vue全337/337，後續文案及跨輪檢查相關90/90，Chrome41/41與Vite通過；Chrome桌面淺／390深驗三tab順序、Home到none、左右恢復底線／badge、exact原文及左工具存在，已檢視手機深色。

7173 /courses200核對index-DUf17mVc.js／index-DSVzXY9V.css，只靜態更新、不重啟／清Raw，無後端／API／DB／Prompt／模型異動，未重跑無關測試。原chunk提示非失敗，同步三持久化文件及標註說明，未提交推送。

## 2026-11-19 分類置左、歷程在其下

使用者從右側分類提案改為左側分類及下方revision history，採用最新要求；未實作原右欄提案。寫短plan後擴既有Chrome selected-category情境，先重現缺ABCD region，再將legend／selected-status透過選用Vue Teleport移到CaseAnalysisChat左側DOM ref target。原分類controller及source tabpanel繼續負責原文與強調，不複製互不相通狀態；standalone target為null仍inline，palette變數補到移動wrapper。新增有效annotation空狀態與提示位置文案，保留session／比較controls及分類各態。

左feedback-rail先category-sidebar再原round-sidebar，右側response／AI不變；桌面240–280px、sticky top90、max-height100dvh-110可捲動，<=1050堆疊且解除rail高度／sticky。formal chat-log解除內部overflow，避免多層橫向限制；Raw原log不變。Vue既有paired-round測試補驗分類離開原作答、進左欄，切pending輪消失並顯空狀態。

全Vue335/335、Chrome41/41及Vite通過；Chrome含1440分類左於答案、1024／390分類歷程在上、分類先於歷程，並回歸teacher/student模型／copy／readonly／原文annotation及Raw等。已檢視桌面淺與手機深截圖，獨立靜態審查無可行動問題。7173 /courses200核對index-CY3JHfu1.js／index-DiLuXeex.css，只有前端靜態更新，不重啟／清Raw，沒有API／DB／Prompt／模型修改，不跑無關後端。原chunk提示非失敗，未提交推送；更新三持久化文件、標註說明及plan。

## 2026-11-19 未辨識圖例灰化停用

使用者要求unmentioned有disabled look。新增native disabled與灰字／.55透明度／not-allowed游標，局部覆寫全站wait及pointer-events讓游標正確但不解除native停用；保留標籤與未辨識aria說明、更新legend。既有mentioned父碼／子碼可用及兩模式選取強調不變。

先以未mentioned A3應disabled／父碼A1可用測試重現失敗，實作後相關Vue84通過；Chrome既有相關10案例驗整組B與C5disabled、opacity／游標、原生click不改選碼、mentioned外框與selected底色及淺深色桌面／390手機。Vite成功、手機深色已視檢、diff check通過。7173 /courses200供index-Cs22iH2l.js／index-Sgg0pc7Z.css，只靜態更新、不重啟／清Raw。無API／DB／Prompt／模型異動，未重跑無關後端，未提交推送；同步三文件及標註說明。

## 2026-11-19 圖例改為 mentioned 外框／selected 色底

使用者指出B沒有AI標註，並希望圖例辨識狀態與選取狀態分開。保留mentionedCodes及parent mapping，僅把category-mentioned改中性底與phase色border，category-mentioned[aria-pressed=true]才category色底白字；未辨識保持一般狀態，原文實心badge不改。深色外框沿phase較亮色、選取fill沿category原深色，保留focus-visible。刪多餘的通用pressed外框規則，legend-hint同步三態解釋。

調整既有Chrome情境驗C1/C2 mentioned中性底有框，C1 selected填色、C2仍框；整個B未辨識均中性，再按C1恢復外框。先在舊bundle重現兩案例失敗；CSS修改後38案例通過，2案例同步讀background遇全站160ms transition而失敗。確認非狀態錯誤後用toHaveCSS重試等待過渡，針對兩案例復驗2/2通過；不修改全站動畫。相關Vue83/83及Vite通過，手機深色已視檢，diff check通過。

只前端CSS／說明與既有E2E期望，沒有新業務行為；7173 /courses200核對index-Cgw0F7Es.js／index-ZwLPBCXo.css，不重啟或清Raw。原chunk提示非失敗，無後端／DB／Prompt／模型改動，未重跑無關測試，未提交推送。三份持久化文件及標註說明同步，舊決策保留時間脈絡。

## 2026-11-19 分類選取：底線用實線框，徽章用局部底線

依使用者C1例，原先共用虛線框改為按模式呈現：底線保留分類線並以solid outline強調匹配文字；徽章不加框，只在選碼相符文字畫其phase一條底線，其他同phase不同code不畫。保留完整徽章、多碼／父子碼匹配及toggle／clear／模式切換狀態，未改原文或分類演算法。

先加C1／C2同phase及C1+A1a重疊案例，重現徽章模式缺所選底線，再改underlinePhases只在badge有選碼匹配時回所選phase；無匹配保留空style，underline模式仍全部phase原行為。emphasized class只用於underline，CSS dashed→solid。Vue334/334、Chrome40/40與Vite通過；新增1440淺／390深驗computed solid1px、badge匹配有線／不匹配無線／沒有框、所有徽章及原文保持、再按取消。已檢視手機深色。

7173 /courses200核對index-BLAIWNoW.js／index-DVRD4xIQ.css；只靜態更新，無服務重啟／Raw清除，無API／DB／Prompt／模型更動，未重跑無關後端／migration。原chunk提示非失敗，三份持久化文件及標註說明同步，未提交推送。

## 2026-11-19 標註模式頁籤與 primary 階段標題

使用者截圖要求將底線／編碼徽章按鈕改頁籤、目前階段黃色改Bootstrap primary。保留共用displayMode與actions slot，新增唯一ID的tablist／tab／同tabpanel關聯、aria-selected及roving tabindex，ArrowLeft／Right／Home／End即時啟用並focus；copy不放進tablist。原文、分類legend、tooltip與readonly不變。刪過時黃底／黃字vars，phase-current兩theme固定#0d6efd白字，不改ABCD原色或全域accent／引入Bootstrap。

先加鍵盤及panel linkage測試重現缺tablist，再實作並將既有mode assertions從aria-pressed改aria-selected。第一次CSS腳本cwd誤設ClientApp造成找不到檔案，未寫入任何CSS，改回repo root後執行成功。最終Vue333/333、Chrome38/38及Vite通過；Chrome驗1440／390淺深色、keyboard選模式／切輪保留／copy仍一般button、目前階段computed primary底白字及原文分類色不變，已檢視390深色截圖，獨立靜態審查無可行動問題。

7173 /courses200供新index-ZjVKySyV.js／index-CHNX2RI6.css；僅靜態前端，不重啟服務、不清Raw，不重跑無關後端／DB。原chunk提示非失敗，無Prompt／模型／API／Migration異動，未提交推送。同步三份持久化文件及標註／輪次說明，保留先前決策時間脈絡。

## 2026-11-19 解除 compact 8 筆限制並保留長文輸入相容

使用者確認提高診斷出的annotation ceiling。先改compact schema／wire測試為48，重現3個失敗後改SchemaFor使用既有MaximumAnnotations48；保留compact各欄位長度／8codes／標註驗證及其他模型。新增4個compact／standard及annotationsFirst組合，包含enum有第48片段、Validate保留第48及不收第49筆。正式版本升A/C/D20261119-v6、B20261119-b-v8，舊資料不改。

直接呼叫同provider的合成24分句回24筆、input2412／output2809／stop，末端184／185；為增加48筆輸出餘裕，先嘗試Omni正式輸出6144，full suite顯示會擋既有B2125字，故拒用此設定，選5120後該容量及全部回歸通過。Raw512、context16384、bytecap24000、其他profiles／抽樣／transport保持。正式payload測試另揭露既有JsonSerializer Deserialize與帶snake-case attributes的sampling不等於production binder，以及ConversationAsync不使用formal override的錯誤測試假設；改用ConfigurationBinder並分開驗ConversationAsync／CaseFeedbackAsync，不改provider呼叫行為。

最終5120真實Omni合成48分句590字回48有效annotation，最末end589，input2743／output3253／stop，越過舊8筆且達末段。只用新編合成觀察，無真實學生內容／DB寫入；此為結構容量驗證，不聲稱臨床正確。最終完整隔離DB443/443、036→039指紋升級及schema移除，標準VS含Vue建置通過；靜態審查無需修正。未改前端，不重跑無關Vue／Chrome，bundle保持。新建ignored probe首次缺assets，正常restore後建置成功，無正式依賴新增。

核對PID31272後唯一7173重啟正常bin/Debug PID5436、qwen25-omni不變，反射確認48／5120／512／16384及新版，/courses200／匿名AI401，舊埠無listener。Raw記憶清除、正式歷史保留，沒有Migration。同步三份持久化文件及Ollama／標註說明，未提交推送。

## 2026-11-19 C 分句標註中止：查明 compact 8 筆上限

使用者保留inline tags供檢查並詢問context。按systematic-debugging追查schema／profile／預算／保存metadata：Omni CompactCaseFeedback=true，schema annotations.maxItems=8（非compact48），compact quote160／explanation80。近期C回合metadata為574字／1698bytes、輸入2667tokens、輸出983tokens、stop，8筆code序列C1五筆／C2兩筆／C5一筆，最後annotation end104。此metadata對得上使用者描述，並非模型16,384 context或正式4,096輸出上限耗盡；分句粒度耗盡舊段落時代8筆限制。舊同長度回合6筆到476，僅作結構對照、不讀內容或作準確度比較。

唯讀交易只選長度、token、finish、codes及offset，未選原文／姓名、未重送模型／改DB；首次string_agg JSON cast語法錯誤已回滾，修正後完成讀取並回滾。記錄待修compact名額與輸出預算，不以擴context當修正。本次使用者只請檢查，未改設定／程式、未建置測試或重啟服務；後續修正需合成資料測試與新prompt版本，舊回覆保持。

## 2026-11-19 ABCD 跨階段核對與原作答複製

使用者希望保留分句顯示但注意ABCD範圍，後續要求底線模式旁「copy to text area」方便重新跑模型。稽核既有prompt及PhaseAlignmentNotice已有錯置／背景例外，不重建功能；強化正式user.outputRequirements明確逐片段查全部ABCD及語意不確定性，原完整system規則、catalog、schema clause enum與四profile保持。正式版本由A/C/D v4→v5、Bv6→v7，已保存舊版本不改；system仍6284/7717/6497/6219 bytes。另發現B長文feedback-only repair原僅帶Text/Codes，漏掉Status；新增Status並要求保留錯置發現與必要背景例外，不重新分類或把跨階段一概判錯。

UI用PhaseAnnotatedAnswer actions slot把既有修改入口搬到標註控制旁，命名「複製到輸入框」，無annotation時也顯示此入口；共用既有revision保護／來源與傳送流程，不新增自動提交。原字串含空白換行保留，不從帶badge的DOM抓字、不改Clipboard；有不同草稿先確認，成功聚焦編輯器及尊重reduced-motion捲動。pending／failed停用、review／唯讀隱藏，Raw不變。

TDD先重現toolbar位置與聚焦缺口、四階段scope提醒缺口及repair Status遺失；測試均轉綠。舊pending測試調整為無標註但可見停用入口；Chrome初跑因仍找舊按鈕名稱卡住，停止後同步改名。最終Vue332/332、隔離DB438/438（036→039與其餘資料指紋保持，獨立schema已移除）、Chrome38/38及標準VS含Vue全部通過；手機深色控制已檢視，獨立靜態審查無可行動問題。未用真實學生答案或重跑模型品質比較，不將prompt測試冒稱可靠分類。

核對PID41924後同7173正常build／重啟至PID31272，qwen25-omni預設保持，/courses200、匿名AI401、JS index-C7zGXJu-.js及新版本已核對，舊埠無listener。Raw暫存因重啟清除，正式DB歷史保留。無Migration或正式資料寫入，NU1900及chunk為原提示，未提交推送。同步三份持久化文件及輪次／五模式／Ollama說明。

## 2026-11-19 中文／英文標點的分句級分類證據

使用者希望不要每句都綁A1/A2/A3，範例是年齡及手術各有tag。先查renderer，已有任意exact span末端sup徽章，並無只處理中文句號的regex；根因模型回句／段大小text並綁多碼。新增14種標點的renderer原文／emoji／小數日期／tooltip測試，證實不需修改顯示演算法。初tooltip測試誤以為會顯示原文，依現有tooltip只顯示分類說明修正測試，未改UI擴大範圍。

先加4profile實際wire新提示測試重現失敗，再改AnnotationOutputInstructions粒度。追加文字令A/C/D超6500 guard，僅壓縮重複的輸出格式文字（完整教授TeachingInstructions原樣），保留所有約束，最終A6284/B7717/C6497/D6219 bytes，既有6500／8500及12k／24k context不放寬。正式版本A/C/D professor-four-phase-20261119-v4、B professor-four-phase-20261119-b-v6。

第一輪Omni6合成短例仍都把整份text作一個quote，提示文字不足，因此再寫wire enum失敗測試並新增CaseClauseEvidence：只從原始作答切標點分句，保護括號／引號、數值、小數、日期時間、千分位、常見縮寫與短欄位名稱冒號。對>=2個不同候選、總分句<=128、每句未超既有quote長度才在正式schema text加enum；其餘fallback原schema，不截文、不猜代碼。欄位／格式／8或48 annotations、8 codes、原驗證及重複occurrence契約保持。OllamaClient只對正式CaseFeedback傳本次原文，Raw／Studio／profile sampling及兩種transport保持，不建平行provider。舊回覆不重新分類，不把舊pipeline冒稱新版本retry。

實際最終Omni6、IAN02 Llama2合成例均完整JSON且無一quote跨多個指定事實；英文／中文comma形成多個quote，括號內comma與3.5／18/30等保留。語意仍有明顯過度編碼，例如純年齡帶其他人口學碼，肌力帶其他功能碼；B短label:value保護後只標影像一段且加B5、漏手術／診斷。故只證實quote粒度改善，不宣稱每碼或覆蓋正確，沒有以程式重分碼／刪模型碼。結果只存忽略的合成probe檔，沒有讀出或重送真實學生答案、沒有正式DB聊天寫入。

最終隔離DB433/433、036→039升級／指紋及舊metadata保持、schema finally清除；Vue331、Chrome標註原文／逐分句／淺深色1440與390共8通過，手機深色已檢視。fresh-context靜態審查無可行動問題。標準VS含Vue成功，原NU1900弱點來源及511.75KB chunk提示非失敗。確認PID46904為本專案後同7173更新正常bin/Debug PID41924／qwen25-omni，部署四stage version／bytes反射核對，/courses200／匿名AI401、舊埠無listener；bundle原index-D7wy7XLq.js不變（無前端production修改）。重啟清Raw、DB歷史保留，無Migration／正式資料修改／重建B。規格／交接／標註／Ollama／評估／計畫同步，保留dirty未提交推送。

## 2026-11-18 等待教授位置及最新結果連結

使用者要求把人工教授等待動畫放在textarea下方，完成後提供連結選最新回饋並動畫捲動；後補澄清以Bootstrap carousel indicators取代1/N計數。AiReplyWaiting移入composer，改短橫current高亮及整組可讀label，沒有新增Bootstrap或將示意當實際進度，原typewriter／pause／next／reduced-motion及清timer保持。

CaseAnalysisChat新增本頁latestResult錨點與replyPending，Raw用session/index，正式用saved assistant ID且按requestId找到配對與輪次。成功／retry才記完成連結，點後nextTick恢復該round、focus preventScroll及scrollIntoView smooth／reduce用auto，保留草稿；切context／session／restart及新request清狀態，失敗不留成功連結。用獨立replyPending避免restart等管理操作假裝模型正在生成。不改任何API／DB／權限／Prompt／模型。

先更新測試重現5個等待位置／完成link／carousel缺口；之後修正式pending fixture以真正送出requestId回傳，避免用不相符replyTo測成功。最終Vue317/317，Chrome全36/36：等待區在textarea之後、carousel current／pause／next、正常smooth及減少動態auto、舊輪選回最新、焦點／viewport、所有原模型／歷史／dialog／標註。已檢視390深色等待畫面，靜態審查無可行動問題。Vite成功，原511.75KB chunk提示非失敗；7173 /courses200供index-D7wy7XLq.js，無後端重啟／Raw清除，無後端變更故未跑後端／DB。三持久化文件及輪次說明同步，保留dirty，未提交推送。

## 2026-11-18 速度量尺加動態餘裕

使用者要求Ferrari式可增加最高刻度，最快值約在圓整上限80%。採最低200、速度／0.8後向上取50倍數，本頁已開啟回覆之最高刻度只增不減，讓慢機器在相同比例下比較；刷新重設，不加storage／DB。128.41仍用200，200用250、210用300、320用400。這是呈現刻度，不改測量或推論參數，也不新增圓形儀表。

新增performanceSpeedScale.js共用numeric ref及觀察函式；只有dialog開啟且有有效量測才擴尺，動態刻度／aria一致，刪固定上限溢位提示。更新既有測試先重現6個動態及跨dialog比較失敗，再驗dialog24＋chat56共80通過；新增既有E2E中的桌面／390動態400→較慢仍400→refresh回200案例，連原dialog淺深色共8通過。已檢視390深色320/400畫面；Vite成功，原509.81KB chunk提示非失敗。7173 /courses200供index-DaOp2Jec.js，沒有後端重啟／Raw清除，無API／模型／DB或Migration修改，故不跑後端測試。規格／交接及dialog文件同步，保留dirty，未提交推送。

## 2026-11-18 回覆效能速度條

使用者要求只在效能dialog將生成速度視覺化，依本地觀察採0–200 tok/s固定刻度。ChatPerformanceDialog加role=meter、0／50／100／150／200標記，實際128.41填64.205%，超過上限滿格且保留真實數字與提示。缺值／availableFields未包含速度／非finite／負數不畫條；已量測0照實顯示。只有UI，不改服務量測／API／模型／DB或聊天頁其他區域。

先加測試確認4個有量測案例缺meter失敗，再實作；覆蓋0、128.41、200、250及缺值／無效／未量測。dialog19＋chat56共75通過，既有Chrome輪次／效能案例加入實際bar比例斷言，1440淺色／390深色及原請求dialog共6通過，手機深色畫面已檢視。Vite成功，原509.67KB chunk提示非失敗。7173 /courses200供index-BHmRCc5y.js，無後端重啟／Raw清除，無後端變更故未重跑其測試。規格／交接及請求dialog文件同步，保留既有dirty，未提交推送。

## 2026-11-18 草稿選單模型文字降噪

使用者指出左側選稿的長模型名稱造成視覺雜訊。只刪CaseAnalysisChat.vue round-option內modelName小字，保留輪次／修訂標籤／提交狀態／日期、AI回覆訊息模型及效能dialog／DB metadata。更新既有Vue／Chrome「換模型保留歷史」斷言為sidebar不含tag、右側回覆仍含原模型；先驗Vue該斷言失敗，再刪一行。相關Vue56、既有Chrome教師／學生1440／390選模及輪次6、Vite通過，/courses200供index-COGjXA3f.js。無後端／模型／API／DB或Migration變更，沒有服務重啟／Raw清除，不跑無關後端回歸。原508.53KB chunk提示非失敗。交接／規格／輪次與模型文件同步，保留工作區，未提交推送。

## 2026-11-18 師生每次提交選模

使用者希望教授及學生可自行切Llama3、Breeze、兩種Qwen，已確認「One model per submission」。重用既有CaseChatModels白名單／scoped resolver，四份profile內容及全域預設不改；前端原教師頂部選單移至輸入區，標示本次回覆模型，實際學生可用，預覽仍唯讀。選模保留草稿／歷史／修訂來源，忙碌時鎖定；不新增多模型並送／比較引擎。原模型重試／新ID比較保持。

後端Configuration只對active且enabled及非預覽開放選模，正式BeginTurn保留Access write檢查但移除teacher-only；user／assistant沿model_name保存每輪實際tag。Turn捕捉起始Practice布林，完成前比對目前角色，學生升權及教師降權均拒絕保存到不同種類歷程。全DB首次發現舊降權capture測試失敗：新403在Run原篩選外，雖未回封包但scope capture未清，改為所有當次錯誤重新驗角色並於非staff清除。學生仍無teacher request／diagnostic。

RawChatInput新增選用ModelProfile，Send按當次profile解析provider及limits；Entry仍LangChain完整buffer，新增每pair模型tag暫存，回傳RawChatMessage.ModelName，不寫DB。不同模型沿同次user／assistant上下文，metadata不送模型，失敗的較小預算不裁字、不丟舊記憶、不污染下一模型。既有CreateRaw選模作session預設相容保留；新UI只在Send選模，切換不清空，clear／refresh／TTL不變。前端舊payload缺逐訊息tag時只補新pair，保留既有模型標籤。

TDD：Vue先重現student不可選、選單未在form、Raw切模丟草稿4個失敗；隔離DB新增學生正式選模／白名單測試2個因403失敗後修改。最後隔離DB411/411（含選定模型／原模型retry、他人ID、退選／升降權、student controller Raw無DB及inspection、Raw混合模型完整history／limits）及036→039升級指紋通過、schema清除。Vue301、Chrome34／1440與390師生流程、標準VS含Vue成功，手機合成畫面已檢視；靜態審查無需修正。原NU1900弱點來源及508.62KB chunk提示非失敗，JS專案無獨立型別指令。

透過同resolver唯讀health確認IAN02／Taipei online、四模型可用；初probe把Breeze無tag與server的:latest作字面比較誤判，修正probe alias比對，沒有改正式profile／health。僅驗連線及已安裝，不宣稱推論品質。核對PID7332後同7173部署正常bin/Debug PID46904，qwen25-omni default保持，bundle index-CjJH7E-c.js、/courses200／匿名AI401及舊埠無listener核對；重啟清Raw、正式歷史保留。無Migration及正式DB寫入／真實答案測試，未重建已刪B。同步規格、交接、Ollama、五模式及輪次文件，保留先前資料清理文件，未提交推送。

## 2026-11-18 永久刪除個案分析課程 B（使用者明確確認）

先釐清使用者要刪整門課，非B階段或對話。盤點發現「個案分析課程 B」原已封存，有63筆課程成績及其他關聯資料；使用者再明確確認永久刪除相關成績、作業、教材與分組並保留A。依此做單次資料維護，不修改一般API安全限制。

交易限定B UUID f1e66c4e-7e87-4ca6-a46d-7431ac89e11c／代碼LEARN-101-246／115-1及原封存狀態，展開實際FK子資料；其餘課程展開範圍不得重疊，鎖定相關表確保一致性。保留帳號及既有稽核，新增actor為NULL的系統course.permanently_deleted紀錄，只存授權、ID與數量，不存敏感內容。刪除63筆course_grade_scores、48筆grades、4份assignments、4份report_assignments、48份submissions、15份report_submissions、348份answer_revisions、3份教材、3組與相關討論／互評／關聯紀錄。

預演先遇暫存表AS語法及循環依賴，兩者均完整回滾；依實際有值的FK排序、沿既有DEFERRABLE current_revision語意處理，不停用constraint／trigger。最終完整回滾預演成功後執行正式交易；提交前53張關係表中所有非B資料指紋完全一致，B=0／A=1，稽核插入後提交。新連線再驗B與各course_id引用均為0、A保留，細節不輸出學生內容。無學生答案／教材另存備份，檔案本來存DB bytea，隨授權關聯列一起刪除。

只有資料與三份持久化文件異動，無程式／Migration／模型變更、無建置測試或7173重啟需求，未提交推送。A為897f8770-8a65-49d7-9cac-904eb00dbe53，其四階段入口及既有歷史保留；不可將此例外解讀成允許一般UI強制刪除歷史課程。

## 2026-11-17 教師逐次選模與Omni聊天循環修正

使用者要求教授自行比較四個既有模型並記錄model，且補充短Raw問候也重複，推翻只因B長篇的假說。新增scoped CaseChatModels白名單resolver，重新從base／environment appsettings→選定profile→Local→env載入，不繼承active profile overlay；每request獨立HttpClient/options，不改全域。正式turn在開始鎖runtime，user／assistant沿model_name保存實際tag，same-ID不得換模型，retry須原model／prompt，完成前重查角色。Raw entry只存設定choice，不保留scoped provider／inspection；每次送出另建provider並檢查owner／course／Practice，無DB／統計。前端staff-only native下拉、保留正式草稿／歷史、Raw切模確認清除、actual model逐輪顯示，學生POV同步隱藏。

長B>=1000才追加自然語言評語提醒及機械檢查。重複佔主要內容或大量箭頭編碼配對觸發最多一次feedback-only；只送當次作答與有效annotation參考，不重新分類、不送先前壞評語或歷史。第二次仍失敗明確報feedback_repetition，不存assistant，原user保留。原首輪annotations原樣保留，ProviderCalls2及數值量測合計，缺少的量測保持不可用，正式往返仍1。B版本v5，其他phase／Studio未改。這是輸出呈現守門，不是臨床品質評分，也不以程式去重冒充模型原回饋。

以不同於使用者的合成短句比對Omni：原api/chat模板512tokens／length、重複14次；repeat_penalty1.15仍512／length、重複9次，未採用；api/generate raw=true＋明確Qwen user／assistant delimiters只23tokens／stop，有無額外stop皆同，未新增stop。因此只Omni採qwen-chatml-generate選用transport；共享SendAsync產生實際prompt、raw=true及既有options／format，normalize response欄位，Raw不加system、Stage仍完整教授提示。其他profiles及抽樣保持，遠端模板不改。本人請求dialog顯示真正generate prompt，不假造messages。最終實際C# Provider Raw兩輪均23tokens／stop，合成五段2125字B prompt4103／response166／stop、完整JSON且無循環；未使用真實病例／學生作答，不代表分類全正確。

新增授權／並發／原模型retry／實際DB tag、Raw snapshot、no-system ChatML與完整Raw roles、長B最多兩次／保留標註／不送舊稿、量測合計與workflow不存循環回覆回歸。完整隔離DB406/406及036→039指紋升級通過，finally刪schema。Vue301/301、最終Chrome32/32、VS含Vue建置成功。初E2E新案例揭露chooseMode在Raw清除await期間loading=false，立刻選模會取消切頁；先補deferred cleanup失敗測試再修。靜態審查另發現唯讀切Raw載入不結束，先重現再修startRaw early guard；另補fixture等待初始化，沒有用固定sleep掩蓋。Chrome最終手機畫面已檢視。NU1900弱點來源及原>500KB chunk提示仍非失敗，沒有獨立型別檢查命令（專案JS／Vite）。

核對PID36752確為本專案後重啟唯一7173為正常bin/Debug PID7332，qwen25-omni、部署generate設定、bundle index-CaiDGwMW.js、/courses200／匿名AI401核對，5097／5173／5174無listener。Raw清除、正式歷史保留，無Migration／正式資料寫入。初步其他模型容量探針使用預設JSON escaping而非正式序列化，不以其數字宣稱產品可用容量或放寬原profile限制。不同模型仍有細碼／時點／語意問題，不新增自動評分。文件／交接／Ollama／五模式／輪次／評估／計畫同步，未提交推送。

## 2026-11-17 教師診斷、聊天頁籤及中文容量

依使用者要求將模式按鈕改語意／視覺頁籤，5個聊天tab加授權紀錄tab，單一關聯panel，左右/Home/End僅移焦點、native Enter／Space啟用，既有Raw清除／草稿確認保持；桌面平列、手機橫向捲動。新增固定CaseChatFailure碼／原因／HTTP狀態，涵蓋preflight、輸出length、空回覆、provider JSON、feedback JSON／格式、連線／逾時及已知HTTP error分類。已知上游原因只轉固定文字，不回任意error本文／inner／thinking。Send／Retry／Raw錯誤在server完成後重查course teacher／TA，排除學生POV、教授但只修課及降權；本人失敗payload沿同capture權限回傳。API／Vue顯示教師診斷並可開失敗請求dialog，離頁／角色變更清除；不存DB／storage／log、不重建舊原因。

使用者同時回報2125中文預檢拒絕。先以五段合成文重現；根因是UTF8bytes當token及12KB硬cap混用，非Vue8000字驗證。分離bytes與估計tokens：Omni profile增加CaseChat bytecap24000、CJK2／overhead512；其他三profile未改，預設CJK3／overhead16重現原計算。ASCII及非基本CJK仍依UTF8bytes保守估，扣除Stage4096或Raw512輸出；不裁字、不加舊稿。測試中文2125接受、ASCII token及byte兩上限分別拒絕。真正Provider合成2125字五段原文完整、2messages、HTTP200、prompt4031／response567／stop；未寫正式DB。

測試先確認UI缺tabs及教師診斷2項失敗，再修正；後續Vue全量288/288、Chrome30/30（含2125字真的AJAX、teacher/student、失敗dialog、鍵盤、390深色及全部既有流程），已檢視桌面／手機合成截圖。初Chrome4失敗是舊滿版按鈕CSS期待及新fixture模型名寫錯，按實際tab設計／fixture修正後通過。後端完整隔離DB394/394、036→039升級指紋保持，schema finally清除；新增當次staff／TA／student／降權／Raw與原因去敏、容量回歸。靜態審查無可行動問題。標準VS含Vue成功，NU1900弱點來源與506.13kB chunk提示非失敗。

核對PID27984為專案後更新唯一7173正常bin/Debug PID36752、qwen25-omni，部署profile24k／2／512、bundle index-5twnEPzG.js、/courses200／匿名AI401，舊埠無listener。Local與Process/User/Machine無容量覆寫；模型／sampling及Bv4、其他phase版本不變。重啟清Raw、正式歷史保留，無Migration。規格／交接／Ollama／請求dialog／五模式與計畫同步，保留dirty工作，未提交推送。

完成部署期間使用者提供長病例與重複回饋。未複製／重送病例作測試；只讀指定時間窗metadata：prompt4015／response1762／done_reason stop、feedback600字、有效ann5。這不是16K硬上限或num_predict4096耗盡，且JSON合法故不觸發失敗診斷；重複及分類品質仍未解決。8筆配額不能單憑有效ann5推論漏標原因，上游原回覆未留存，不反推原提議數。不擅自啟動分段管線或自動品質判定，後續應用合成情節做長／短及逐段對照。

## 2026-11-17 B回饋修正實作與部署

正式B新增短層級／時點示例，保留教授完整規則；只對B用較中性的outputRequirements，取消每次強迫改錯。B schema先annotations後feedback，欄位／上限／精確引用驗證不變，仍一次api/chat，無舊稿重新送入。A/C/D、Studio與Raw不改；四profile與appsettings相對HEAD無差異。B新增stage-aware版本professor-four-phase-20261117-b-v4，user／assistant保存、retry版本檢查、教師本人請求capture及live工具均採對應stage。舊記錄保留v3，不能將新版誤算舊版重試。

先擴充封包測試確認VersionFor不存在，再驗schema順序斷言失敗後修正；相關25通過，普通全後端329／56外部DB略過。隔離schema初新增測試以UPDATE種舊version，被既有metadata不可變trigger正確擋下；改為INSERT合成舊記錄，不放寬保護。完整385/385、036→039升級／指紋及舊可選欄位NULL保持通過，schema清除。B system7704bytes，測試界線8500、其他階段6500不變，實際12KB guard不放寬，755個合成中文字可用。

合成試驗包含hierarchy重申、ChatML、generate、縮短教授規則、user例子與兩次模型回饋，均未部署；採完整規則＋B指南＋先標註的一次呼叫。真正Provider最終原7＋新4完整JSON／stop，輸入2493–2503：B1/B3/B5/B7b同階段誤判及重複改善，純A回饋能說與B不符，但IADL細碼／status、舊手術與本次混碼、無據職災等仍不穩，不能稱教學品質驗收。沒有程式補標／猜碼／重寫AI評語。詳細方法與限制已寫評估文件。

依requesting-code-review技能作一次靜態審查，無可行動問題（審查者未另跑測試）。最終Chrome請求dialog與標註桌面／390淺深色11/11、標準VS含Vue成功；NU1900為NuGet弱點資料來源網路警告，504.08kB chunk提示非失敗。首次受限testhost無法連線而逾時，切到允許環境後測試成功。驗證PID18048確為本專案後，唯一7173更新正常bin/Debug PID27984，qwen25-omni、Bv4／Av3部署DLL反射核對，/courses200／匿名AI401、舊埠無listener，bundle index-BOZ0N_8q.js。已告知重啟清Raw、正式歷史保留，舊B失敗需重新開始再自行提交。無Migration／正式資料寫入，規格／Ollama／評估／交接／計畫同步，未提交推送，保留既有dirty工作。

## 2026-11-17 B階段困難分解

使用者觀察B較困難，依最新HEAD90aeaa6及當下profile檢查（原模型設定等工作已由使用者提交，不沿舊dirty清單推定）。建立忽略的BPhaseProbe，用現行CaseFeedbackAsync／教授v3／compact schema測7個全新合成短例，無歷史或DB。2138–2148輸入tokens、全完整JSON／stop，B1卻判misplaced並要求改階段為B1；B3否認已寫病灶；B7b未來目標混B7a/C5；A1e／本次B5混合時回饋概括A且建議切到已選B。B5及B2細碼可辨識但回饋重複；純A放B能辨識A但細碼／status不穩。這是具體模型遵循失敗，不能稱B比其他階段的統計性結論或都歸因截斷。

沒有改教授原規則、版本、payload、profile或來源驗證，不硬修模型status；後續調校候選為ABCD與子碼層級、時點及有據回饋，尚未實驗／部署。本輪探針建置成功，NU1900是NuGet弱點資料來源網路警告；正式程式未改，不重跑全量測試、不重啟7173。詳docs/ai-tuning/03-evaluation-results.md，規格／交接／本歷程同步，未提交推送，既有dirty工作保留。

## 2026-11-17 行內編碼徽章分類配色

使用者要求徽章與ABCD底線的分類配色一致，取代先前全部綠底。PhaseAnnotatedAnswer共用既有category-A/B/C/D底色白字，各code獨立span以處理同片段跨phase碼；同組button與tooltip／鍵盤／touch維持。A藍、B綠、C紫、D橘；深色保留分類深色底，避免把亮底線色當白字背景造成低對比。原文／UTF-16／metadata／模型payload不變。

擴充既有Vue測試先2項失敗，再驗49/49；既有Chrome流程加入四phase實際computed背景色／白字、跨phase同組、原文、切換與tooltip斷言，桌面1440及手機390淺深色6/6。已檢視390深色合成畫面，Vite成功（504.08kB chunk提示，非失敗），部署index-BOZ0N_8q.js。只前端無重啟、DB／Migration／模型改動，Raw記憶不清除。規格／交接／標註與回饋說明同步，保留dirty工作，未提交推送。

## 2026-11-17 Taipei輸入截斷假說驗證

區分輸入截斷與上一輪輸出length問題。唯讀show確認Omni模型預設context4096、native32768；Breeze預設8000、native32768，兩者模板簡單；profile實際仍送16384。11次合成首／中／尾key探針（Taipei各4、IAN02 Llama3共3）同步讀ps，實際載入context全匹配請求。Omni同23,167-byte輸入在4096時回報2050 tokens／key錯，16384時10079 tokens／三key全對。46,167-byte超量輸入於兩Taipei模型降至8194／8195，key錯；Llama3因tokenizer較省仍13088可讀，另69,167-byte溢位同降8194且首中key遺失。故有超限截斷證據，但無Taipei固定較低上限證據。Breeze中型例11105輸入、輸出128達length，本身不能判定key可讀性。

再用既有實際Provider及合成骨折Stage，2375輸入／747輸出、stop、完整JSON約8.3s，仍過度分類；不把教學遵循失敗當截斷證據。未取得遠端host／proxy／runner log，亦無法重建前次失敗封包，不改遠端模板、sampling、Prompt或放寬驗證。所有資料全新合成、無真實學生作答／DB寫入、無Migration。新增docs/ollama/context-size-check.md保存方法／表格／官方參考；Ollama索引、規格／交接／本歷程同步。未跑build／全回歸（無程式改動）；7173仍正常bin/Debug PID18048／qwen25-omni、/courses200，未重啟。保留dirty工作，未提交推送。

## 2026-11-17 等待提示改接收／閱讀／分類／著色流程

使用者希望動態訊息模擬助教收到作答後閱讀、分類及著色。改caseChatRequestGuide為流程文案：前端接收提交、閱讀段落、核對編碼、整理原文引用、準備底線與徽章著色資料、整理回饋；保留目前stage及該phase公開分類參考。AiReplyWaiting的Stage標題改處理中、label改作答處理流程，caption明示非模型即時進度，Raw改用聊天前文及等待回覆流程。沒有新增server進度事件／SSE／串流回覆或自動宣告儲存／標註完成。

更新既有文案斷言，相關Vue46/46、Chrome桌面Raw／390深色Stage2/2及Vite通過，驗證暫停、下一則、reduced-motion、成功後移除及request content原樣，已檢視手機深色。既有7173無重啟，/courses200供index-DudL5rjP.js，Vite原chunk警告非失敗。無後端／DB／Prompt／模型設定改動，Raw不因部署清除；交接／規格／回饋說明及合成截圖同步，保留dirty工作，未提交推送。

## 2026-11-17 Omni長作答回覆失敗修正

使用者提供失敗畫面與作答。僅讀production指定時點status／failure_code／字數／stage，確認provider_failed而非context_limit；沒有讀出、重送或保存該內容，上游失敗本文原本未留存，不能逐包證實舊回覆。使用完全不同的新合成長案例做探針，確認既有512輸出會截斷；試驗階段獨立4096＋compact schema後可完整JSON／stop，約7.8s，仍有不正確過度分類，未宣稱教學品質通過。

新增選用CaseFeedbackMaxTokens與CompactCaseFeedback，只於qwen25-omni啟用。Raw仍512；Stage用4096，feedback600、最多8標註、引用160、說明80。CaseAnnotationContract原預設仍12000／48／16000／200，其他profile檔完全未改；SendAsync只複製sampling、絕不改共享Options，CaseChatBudget預留Stage實際輸出。Prompt文字／v3不變，未改評分／Studio／Raw策略或來源資料。正式回覆length在provider（含空content）及workflow拒絕，明確安全錯誤、不存partial assistant；仍用既有provider_failed，不需Migration／變更資料庫check constraint。

先以新2項HTTP mock回歸重現512／未報截斷，再修正；新增DB回歸驗證截斷後只留user、0往返、同ID retry產生1正式回覆。初次全DB回歸發現舊修訂成功fixture用length作量測樣本，改成stop，截斷語意由新測試獨立覆蓋。最終隔離schema383/383、036→039升級與舊資料指紋通過、finally刪schema。真實修正Provider（非臨時HTTP轉換）合成長文完整JSON／stop約7.8s，2Raw與短Stage也成功；沒有實呼使用者答案。標準VS含Vue成功（原chunk警告仍在），唯一7173由核對PID24724更新正常bin/Debug PID18048，profile=qwen25-omni、部署Raw512／Stage4096／compact核對，/courses200／匿名AI401、其他舊埠無listener，bundle仍index-CunPqfQQ.js。原失敗user不改、不自動retry，重啟清Raw、正式歷史保留。規格／交接／Ollama／評估／README同步，保留dirty工作，未提交推送。

## 2026-11-17 切換Taipei指定Qwen2.5 Omni

使用者要求Taipei的rockn/Qwen2.5-Omni-7B-Q4_K_M:latest（訊息末尾反斜線視為排版，不是tag）。核對version0.40.11／tags精確存在，show為qwen2vl／Q4_K_M、單純System＋Prompt模板、原生num_ctx4096／num_predict512；沒有改遠端Modelfile或新增多模態功能。先新增5個profile封包案例重現檔案不存在，再新增獨立qwen25-omni.json，不覆寫原三份。沿模板採MergeAssessmentSystemMessages=true、RepeatAssessmentRequirements=false；共用seed／temperature／top_p／top_k與16384 context保留。

初先沿4096輸出，Raw首輪約31.9s回覆過長，次輪完整history budget拒絕；未截斷記憶或放寬budget，改新profile沿模型原生512上限。再驗2Raw及簡短Stage均成功，累計約4.1／7.9／9.9s；另1則合成B病程HTTP200、512 tokens以length結束，JSON截斷被CaseAnnotationContract拒絕，內容重複且混淆B階段與B1子碼，未宣稱分類／教學驗收通過。所有輸入合成、無DB歷程／成績寫入。輸出上限不同，不能拿延遲當同參數模型排名。

OllamaOptions.ProfileNames集中四個白名單，Program及3個PortalSmoke工具／AssessmentEvaluation沿用，保留原拒絕未知profile的檔案路徑保護。新增VS https-Taipei-Qwen25Omni並設appsettings預設qwen25-omni，全部沿7173。新5個封包案例與舊模型布局通過；全後端326通過／54外部DB略過（未跑DB，模型設定無schema變更），evaluation helper及標準Visual Studio含Vue成功；Vite仍僅505.2kB chunk警告。核對舊PID34716後重啟為正常bin/Debug PID24724，明確profile=qwen25-omni、部署Model精確值，/courses200／匿名AI401，其他舊埠無listener，bundle仍index-CunPqfQQ.js。Raw清除、Stage歷史保留，未提交推送，文件同步並保留既有dirty工作。

## 2026-11-17 等待泡泡輪播請求教學要求

使用者希望長時間等待時輪播Ollama請求中的要求、呈現AI串流感。採前端公開教學要求摘要，明示不是即時生成內容或實際模型進度，不假造partial response／thinking。新增caseChatRequestGuide（對照既有教授要求＋目前stage與授權API分類目錄）及AiReplyWaiting（40ms逐字、短暫停留後輪播、游標、暫停／下一則、reduced-motion靜態）。Raw有獨立摘要，避免宣稱Raw帶教學prompt；沒有讀取私有System Prompt、requestSnapshots或學生作答。CaseAnalysisChat用原busy生命週期掛載，成功／錯誤／切模式及卸載清計時器，不動HTTP payload或持久化。

新增timer／暫停／手動切換／卸載清除、reduced-motion動態變更、Unicode／HTML安全及Raw／Stage摘要隔離測試；先確認功能不存在，完成後Vue全量285/285。既有延遲API Chrome流程擴充逐字文字、暫停／下一則、提示模式正確、reduced-motion、原送出content不變，完整26/26；已檢視1440淺色Raw與390深色Stage。Vite成功（單chunk505.2kB警告，gzip164.11kB；未因此重構），/courses200供index-CunPqfQQ.js。模型Qwen與既有7173 PID34716無重啟，未實呼LLM、無後端／API／DB／Migration／Prompt／模型參數變更，Raw暫存未因部署清除。規格、交接、回饋說明及合成截圖同步；保留既有dirty工作，未提交推送。

## 2026-11-17 使用者要求切換Qwen3比較

核對持久文件、Git、三profile與覆寫；IAN02解析／version0.40.16／qwen3:8b存在成功，無本地或環境相關覆寫。沿既有Provider／抽樣作合成2輪Raw＋1輪明確Stage成功，累計51.2／55.7／102.2秒；單輪差值約51.2／4.5／46.5秒，未將第一輪延遲全歸因載入。另以同批純B合成作答做1次分類：HTTP200、JSON可解析、1筆精確引用、B1b/B1c，約71.1秒、prompt2173／response1035 tokens。影像與手術未標，feedback要求未提供的細節，僅是初步觀察而非教學品質驗收。

appsettings預設llama3→qwen，新增VS https-IAN02-Qwen3並沿7173；保留Llama3、Breeze及三profile原內容，不改think flag、sampling、Prompt或Provider。相關三profile／conversation封包13/13及標準VS含Vue建置成功。核對原PID36892後，唯一7173更新正常bin/Debug PID34716，明確--Ollama:Profile=qwen，部署設定同值，/courses200／匿名AI401、其他舊埠無listener，bundle仍index-DD-5sG5c.js。無DB／Migration／真實作答，Raw暫存重啟清除，Stage歷史保留。README、模型說明、規格／交接／評估同步；保留所有dirty工作，未提交推送。

## 2026-11-17 確認切回Llama3、保留Breeze比較

使用者回覆模型選項，明確要求切回Llama3。先重查持久文件、Git、三profile與模型覆寫，沒有相關覆寫；初次IAN02的version／tags因名稱解析失敗，未停止7173。再查DNS及本機名稱得到ian02.local、IPv4 ping成功，原IAN02 BaseUrl重試version0.40.16／模型存在，既有Provider合成2輪Raw＋1輪明確stage結構化回饋皆成功，無DB寫入。未猜測固定IP、未修改hosts／BaseUrl或模型相容設定。

appsettings預設breeze→llama3；三份profile及VS雙選項原樣保留，未套用上一輪Breeze實驗。核對原PID17972後，標準Visual Studio含Vue建置成功，唯一7173更新正常bin/Debug PID36892，命令列--Ollama:Profile=llama3、部署appsettings同值，/courses200、匿名AI401，其他舊埠無listener。前端bundle仍index-DD-5sG5c.js，無Migration／正式資料或metadata改寫，Raw重啟失效。README／模型說明／規格與交接同步，保留既有dirty工作，未提交推送。

## 2026-11-17 Breeze分類遵循問題診斷（尚未修復）

使用者指出Breeze不如Llama遵循分類標籤。依systematic-debugging先核對實際payload／模板：43碼目錄、目前phase與enum schema均存在。3則新合成基準皆可解析，但Breeze有抄規則、非原文引用被拒絕、錯選A1b／A1d等；不是UI漏送碼或服務不回覆。僅在忽略目錄建暫時診斷程式，以原Provider生成payload，測4種提示包裝共12次；重申／plain／重複instruction／精簡分類皆未達可靠程度，精簡版雖有6筆有效原文引用，仍錯碼及英文，且刪掉教授方法，未上線。

IAN02version／tags可達、短Raw成功，初始helper比較失敗不能當網路斷線；HTTP邊界重測3例皆200，純B例有B1c/B3/B5，但混合例Llama也有過度分類與無據評論。只接受格式／原文驗證不等於語意正確，沒有放寬驗證或補造標註。完整小樣本表及限制見docs/ai-tuning/03-evaluation-results.md。

本輪未修改正式Prompt／profile／Provider／前端，未重啟7173或寫DB，所有輸入為合成資料，本機結果在忽略目錄。不因實驗失敗改掉Llama設定或自動換模型；目前仍Breeze PID17972，已詢問使用者後續模型選擇。文件紀錄同步，保留先前dirty工作，未提交推送。

## 2026-11-17 Taipei連線恢復驗證與切回Breeze

使用者要求先確認Taipei能產生回覆再切回。先核對持久文件、三profile、dirty Git、Local及Process／User／Machine三項Ollama覆寫；沒有覆寫。實查version／tags成功（0.40.11，Breeze模型存在），以既有Provider／抽樣做合成2輪Raw＋1輪結構化Stage，全部回覆成功，首次合計約4.3秒；未寫DB或輸出模型內容。發現舊live helper仍用相容二參數方法，改為網站使用的明確Premorbid overload後再次3筆皆成功；驗證實際currentPhase包裝與annotation JSON合約，非教學品質驗收。

依條件切換appsettings預設llama3→breeze，不修改三份profile／參數／VS兩個7173選項。相關三profile／conversation封包13/13及標準Visual Studio含Vue成功。核對舊程序後將唯一7173由PID39792更新正常bin/Debug PID17972，命令列明確--Ollama:Profile=breeze；/courses200、匿名AI401，5097／5107／5173／5180無listener。前端bundle仍index-DD-5sG5c.js，無Migration、正式資料或歷史model metadata變更；Raw重啟失效，Stage保留。README／Ollama／交接與規格同步，所有dirty工作保留，未提交推送。

## 2026-11-17 C2擴充顯示名稱

依使用者指定，CaseCodingCatalog.C2.Label改「Muscle Power（肌力與相關動作檢查）」，沿共享目錄更新圖例／tooltip／徽章描述，規準表文案同步。初始直接延長catalog Label使B／C的既有6500-byte prompt保護測試失敗；不放寬限制或動教學規則，改新增JsonIgnore選用PromptLabel、C2保持原「Muscle Power」模型名稱，prompt組裝採精簡名fallback，維持既有payload文字／v3與三profile。API目錄仍只有原有可見欄位，code及歷史不改。

相關後端19/19及標準Visual Studio含Vue建置通過，建置DLL直接核對C2 Label精確值；無實際模型呼叫／DB／Migration。確認原7173為本專案程序後更新正常bin/Debug PID39792，/courses200，其他舊埠無listener，前端bundle仍index-DD-5sG5c.js。重啟清Raw暫存，正式歷史保留。交接／規格／規準／Ollama紀錄同步；既有dirty工作保留，未提交推送。

## 2026-11-17 同色編碼邊界與行內徽章模式

使用者先提標點後立即澄清是B1／B2不同class同色底線的界線；未實作標點切割。於相鄰不同code集合的交界各留3px底線縮排，相同集合維持連續，保留原segments／文字／UTF-16 offset。接著使用者確認底線／Wikipedia式編碼徽章可切換；PhaseAnnotatedAnswer新增displayMode model及原生按鈕群組，預設底線。徽章模式每個有效顯示片段末端加綠底白字code，多碼共用徽章；純文字渲染、不畫底線，鍵盤／hover／touch沿原tooltip。CaseAnalysisChat及Studio以頁面ref保留輪次／版本間選擇，無storage／API／DB寫入；階段核對依模式同步文案，Raw不改。

先以同色邊界／徽章測試重現失敗，修正後Vue完整280/280、Chrome完整26/26、Vite成功。測試含原文去除顯示徽章後逐字不變、編碼／多碼／說明、XSS文字、不同code有間隙／相同code不切、鍵盤／手機touch／Escape、切回底線、輪次模式保留及既有chat／payload／spinner流程。首次手機新測試未開hasTouch而失敗，補上正確觸控context後新2項與完整26項通過，未更動產品行為。已檢視1440淺色／390深色合成圖，文件截圖同步。

既有7173無重啟，/courses200供index-DD-5sG5c.js；無後端／Migration／Prompt／LLM／正式資料改動，Raw暫存保留。交接／規格／回饋／UI文件同步，既有dirty工作保留，未提交推送。

## 2026-11-17 取消原文黃色、統一分類底線

使用者指出黃色削弱分類底線效果，明確選擇原文統一分類底線、目前階段只在標題標示。PhaseAnnotatedAnswer將底線集合改為全部有效phases，不再排除目前phase，移除原文背景及字色注入、保留current-phase metadata供核對。多碼保持疊線，選取細外框與分類按鈕仍照原規則；PhaseAlignmentNotice及提示文案同步，沒有改原AI回覆或資料。

更新既有component與瀏覽器斷言：Vue56/56、Chrome1440／390淺深色8/8與Vite通過，驗證透明底、原字色、目前phase底線、多phase疊線、互動及原文不變，已檢視390深色。7173無重啟，/courses200供index-CGkt_bT-.js。無後端／DB／Prompt／模型修改；交接／規格／UI文件與合成截圖同步，保留dirty工作，未提交推送。

## 2026-11-17 深色模式黃字取代黃底

依使用者截圖，PhaseAnnotatedAnswer在dark覆寫目前階段背景變數為transparent、字色#ffe066，同時影響原文及目前phase標題；淺色保留黃底。移除原本為深色黃底強制設深底線的segment變數，讓深色底線回用亮色；分類按鈕配色與資料不變，說明文案同步。相關Vue12/12、Chrome1440／390淺深色8/8與Vite通過，已檢視手機深色，UI文件與合成截圖同步。既有7173無重啟、/courses200供index-BsBZnsWa.js，無後端／DB／Prompt／模型修改；既有dirty工作保留，未提交推送。

## 2026-11-17 回饋輪次降冪排列

依使用者要求，CaseAnalysisChat新增由原rounds衍生的displayRounds，先保存原輪號再反轉，sidebar最新在上；原rounds及latest預選、回饋配對、效能／修改／diff不變。更新既有排序與輪號斷言，擷取測試由末項改取首項以對應新顯示。Vue40/40、Chrome1440／390回饋流程2/2、Vite通過，/courses200供index-CDgavGfJ.js。無重啟、後端／DB／模型改動。規格／交接與回饋文件同步，保留既有dirty工作，未提交推送。

## 2026-11-17 AI回覆區轉圈提示

依使用者要求，在CaseAnalysisChat既有回覆區追加busy專用assistant泡泡，沿用TutorAvatar及Lucide LoaderCircle，保留約110px內容空間、文字狀態與減少動態偏好。Raw與四階段送出／retry共用busy生命週期，成功／失敗／切換模式即消失，沒有訊息／持久化／API改動。初始空白文案在busy時隱藏。

deferred API測試先確認兩模式缺少placeholder，再修改後相關Vue40/40通過（含成功與錯誤保留草稿）；Chrome1440 Raw／390深色Stage、轉圈與reduced-motion兩項通過並檢視截圖。首次手機E2E因未等待切換完成、輸入被原有clearComposer清掉而逾時，修正測試等待正式階段按鈕可見後通過，無業務邏輯變動。Vite成功，既有7173無重啟，/courses200與index-DY5UQN2s.js核對；未改後端／DB／Prompt／模型。持久文件與回饋說明同步，保留既有dirty工作，未提交推送。

## 2026-11-17 四階段排除歷史上下文、直接檢視請求

追查使用者413：BeginTurn確實全讀session歷史組裝context。依新要求改只傳目前phase system＋本次作答，provider也排除先前user／assistant，Raw多輪不變。DB歷程、diff、統計、immutable metadata與授權保留。Prompt v3／原文與三profile不改，以保留既存失敗作答重試相容；無Migration。Stage 413與說明文案區分本次輸入及資料庫歷史，另新增staff本人「查看 Ollama 請求」直接開對應capture；學生隱藏，舊回覆不重建。

三profile封包先重現4則而非2則、dialog直接入口先失敗，修正後通過。隔離DB375/375（8輪長歷史仍每次2則，DB16則與8往返完整，拒絕後可retry）、Vue275/275、Chrome22/22；更新synthetic fixture只回本輪後另跑4/4桌面／手機淺深色請求流程並檢視截圖。schema finally刪除，039升級與舊資料指紋保留。標準VS含Vue通過，唯一7173由核對PID43760更新正常bin/Debug PID12164，/courses200供index-CDZEaQS1.js，舊埠無listener。無public寫入、實際模型推論或臨床品質驗證；重啟Raw暫存失效。交接／規格／聊天／Ollama／回饋文件與合成截圖同步，保留dirty工作，未提交推送。

## 2026-11-17 移除重複分類總列

依使用者圈選截圖，PhaseAnnotatedAnswer外層details改為具可存取名稱的section，移除頂部總summary及無用樣式，保留下方四個phase-group與說明。調整既有測試，直接操作各階段分類，不再先展開外層。相關Vue12/12、Chrome22/22及Vite通過，已檢視390深色合成畫面並同步截圖文件。7173頁面200且供應index-B7VvPu6H.js，沒有重啟、後端／模型／Migration或正式資料修改。agents／elearning／UI規格同步，保留既有dirty工作，未提交推送。

## 2026-11-17 圖例已辨識分類底色白字

使用者提供分類圖例截圖，要求作答提及的類別以分類色底＋白字呈現。PhaseAnnotatedAnswer從已驗證原文segments取碼，包含已知父類，標示category-mentioned與data-mentioned／aria-label；未提及維持中性，不以文字關鍵字猜分類。父類點選同步匹配子碼，已辨識狀態與selected按鈕狀態獨立。深色模式採相同深版A/B/C/D底色維持白字對比，黃底原文／目前phase圖例不變。

更新既有component與Chrome回歸檢查：相關Vue12/12、1440／390淺深色4/4、Vite通過，驗證已提及父／子碼、未提及保持中性、父類篩選、藍／綠底白字及黃底不變，已檢視桌面合成畫面。7173頁面更新index-KY1YZEZ9.js，不重啟，不修改後端／DB／模型。UI規格與合成截圖同步；既有未提交工作保留，未提交推送。

## 2026-11-17 效能dialog加入實際Ollama請求

使用者要求直接檢視建構請求，先讀clean HEAD7c24509、持久規格、既有readonly inspection及三模型profile。選擇重用request-scoped OllamaRequestInspection，以明確course access啟用conversation capture，在真正Serialize的HTTP body擷取，不用目前prompt拼湊歷史。新controller選用requestInspection僅成功本人send/retry/Raw可回，完成後重查teacher／TA；一般student、教授在課內僅student、preview及GET／review不提供。無DB schema／模型profile改動。

新增效能dialog統計／Ollama請求頁籤，可讀messages／schema／sampling、完整payload及複製。單次JSON是實際payload，不是inspection wrapper，多次明示陣列。原只有closebutton的Tab處理改為正確循環新頁籤／copy／code focus，保留Escape、backdrop及焦點回復。CaseAnalysisChat以獨立頁面map按replyTo/requestId或Raw session/index綁定；不進messages／後續模型context／localStorage，generation及帳號／角色／view變更阻擋晚回覆，Raw清除／失效與離開釋放。原AI內容、efficiency及Raw正式統計不改。

TDD先重現缺少capture入口／新UI；後端一般318通過、53外部DB條件略過，另授權獨立schema完整371/371及舊升級指紋通過、schema刪除。新測試比較實際HTTP serialized body，含teacher/TA平台普通Member、Professor課內student、preview、完成後demotion、冪等重送、GET無capture、DB無wrapper；舊Raw default不capture／無schema/system與三profile保持。Vue273/273、Chrome22/22（含5新請求流程、1440/390淺深色／copy／old-unavailable／student隱藏）、標準VS含Vue成功，已檢視合成截圖。獨立review無安全／正確性blocker。此輪無實際LLM呼叫，無模型品質聲明。

擷取僅本次HTTP scope與頁面、URL移除憑證/query/fragment，request去thinking且conversation不擷取response body／headers，不入DB／log／diagnostics。原服務端／模型內建行為及可能留存限制不變。唯一7173核對後由本專案PID42896更新正常bin/Debug PID43760，/courses200、新bundle index-CFfvnS5W.js、匿名401，5097／5107／5173／5180無listener。README、Ollama及feedback-rounds文件同步；沒有正式資料寫入、commit或push。

## 2026-11-16 相符分類改黃色

使用者反映淡色標註與作答容器混淆，要求目前階段統一黃色。PhaseAnnotatedAnswer改不透明#ffe066背景、#332a00深色字，legend目前phase同色；篩選淡化採不透明淡黃，避免深色模式失去字色對比。跨phase底線不變，黃色內混合碼使用深版底線顏色。更新既有樣式斷言與四個瀏覽器顏色檢查，沒有新增鏡像測試或更動業務。

初次從repo根執行Vitest未載入Vue設定、無測試執行；改回ClientApp後相關10/10通過，Vite及Chrome1440／390淺深色4/4通過，已檢視手機深色混合標註。僅前端，不重啟既有7173，/courses200提供index-DSmCZuoZ.js；無後端、Migration、模型或正式資料操作。UI規格與合成截圖同步，未提交推送。

## 2026-11-16 B內A錯置回饋及相符背景色

使用者以B階段提交病前內容，AI辨識A卻只稱讚，要求錯置底線、目前B背景色。追查發現元件未接目前stage，只能按碼一律畫線；Prompt無病例用unverified的指示又可能掩蓋獨立的階段錯置。先寫失敗Provider三參數／UI測試，再加明確stage-aware相容overload（舊Provider二參數保留），workflow由已授權stage傳currentStage/currentPhase/label。Studio由saved answer.stage提供同資訊，四階段方法v3置前目前階段、要求主要錯置要說明且必要背景可留；未改模型profile／抽樣、Raw或正式業務流程。

共享UI依目前stage將相符碼做淡色背景、他phase細底線，合法多碼可兼具；tooltip保留事實未核實與unsupported／misplaced。另在AI回饋區加明確系統來源PhaseAlignmentNotice，只依exact原文通過的annotations及當前stage列核對，不改舊AI文字，不把無B標註推成無B內容；未標記不算缺漏，背景引用不一概判錯。相同版次、教師查閱、Raw隱私及安全文字渲染保留。

最終Vue265/265、一般後端312通過／50條件略過、隔離DB完整362/362（含stage實傳、授權／immutable／舊升級）、Chrome17/17及標準VS含Vue成功，獨立review無程式／授權blocker。已檢視1440淺色及390深色，合成截圖更新docs/ai-tuning/screens；沒有Migration或public資料寫入，測試schema清除。

IAN02 llama3.1:8b實際全合成三例，原始使用者畫面內容未複製到測試／日誌。首輪3/3格式成功但混合背景仍過度判錯；補強措辭後最終2/3有效回覆，能提目前B與A分類，但仍錯列未寫子類／不實時間問題，混合例失敗。詳03最新段落，不能以程式通過宣稱模型教學品質合格，不改用硬編造臨床回覆。所有檢查均不寫正式學生聊天或成績。

核對並替換原本專案7173程序後，正常bin/Debug PID42896、僅7173，/courses200與index-CQCWQczi.js確認，維持IAN02。02／03／06及agents／elearning同步；保留既有dirty工作，未提交推送，本次止於階段核對與顯示改善。

## 2026-11-16 四階段顯示ABCD

使用者要求依教授文件在階段名稱前標ABCD。修改後端共用AnalysisStageCatalog.Label與前端questionStages.Label；自動涵蓋課內聊天tab／下一階段／教師查閱、既有案例學習／維護與其他分析選單。StudentCaseView移除①–④避免雙重編號。既有聊天測試fixture也改成正式完整標籤，確認下一階段及師生閱讀仍正常；不新增鏡像測試，不改stage keys／Prompt／DB／授權／模型設定。

Vue256/256、相關後端24/24、Chrome聊天／註記13/13與標準Visual Studio含Vue建置通過。唯一7173由核對後的本專案PID31760更新正常bin/Debug PID44276，維持IAN02 llama3；/courses200、新bundle index-B6vVQs2p.js，5097／5107／5173／5180無listener。合成UI截圖同步更新；無Migration、資料寫入或模型呼叫，文件同步、既有dirty工作保留，未提交推送。

## 2026-11-16 由Taipei切回IAN02，保留雙設定

使用者回報Taipei服務不可用，要求切回IAN02 llama3，隨後指定保留兩份config方便切換。先讀持久文件／Git、Ollama組裝與全部profile；Local沒有Ollama覆寫，Process/User/Machine相關Profile／BaseUrl／Model三鍵無覆寫。IAN02服務實查0.40.16及llama3.1:8b存在，未嘗試更名／下載模型或覆寫Breeze相容規則。

appsettings只設預設Profile=llama3，移除基礎層重複Breeze端點及模型，實值由獨立profile載入。Properties/launchSettings新增https-IAN02-Llama3及https-Taipei-Breeze，均為https://localhost:7173；既有https去除額外5084綁定。既有三份Configuration/Ollama無差異。VS切換需停止再選另一profileF5，CLI亦可--launch-profile指定。README、Ollama、agents／elearning同步操作及限制。

9項三profile封包回歸全過，隔離工具build與標準Visual Studio MSBuild含Vue成功。實際IAN02以合成資料完成2Raw＋1Stage，確認多輪與逐筆效能／回饋JSON；內容未輸出、不建立DB歷程。未重跑完整教學品質／教授評估，不將先前Breeze實測判定當成Llama表現。沒有Migration、作答／成績資料寫入或模型profile payload修改。核對原7173為本專案PID33528後更新正常bin/Debug PID31760，/courses200，未另開埠。Raw暫存隨重啟清除，Stage歷史保留，新模型應新開對話。保留所有既有未提交工作，未提交推送。

## 2026-11-16 教授四階段對齊與互動分類標註

使用者授權兩份任務、提供四份DOCX；先核對dirty main及持久文件、三模型profile與現有CourseChat／Studio。參考文本含表格段落、07流程20則註解且無圖片；不將原病例全文放進通用prompt／tracked文件。採較晚明確編碼定義，保留參考演進差異：A2c／B2c no coding、C5不分細碼、B4歷史／C1目前、實際照顧與聯絡角色。43碼共用catalog，四階段方法與五種按需回饋，保留不代寫／無成績／證據限制。文件01–06記錄規準、變更、實測、疑義、下一輪及UI，流程註解的最終版／採納率等未擅自擴充。

課內CaseFeedbackAsync透過既有Ollama傳輸及抽樣提供內部JSON envelope，最新user包成decoded answerText＋格式提示，DB原文不改；Raw不包裝、不帶schema或system。Stage公開content仍純文字，另保存annotations；Studio維持原四欄並追加optional annotations，使用既有caseFacts和精確answer.Text。共享Vue標註元件依原版及replyTo／answerVersionId顯示，union範圍不重複文字；純文字插值、四色細線、無color-only語意、hover／focus／touch、Escape及圖例強調。教師讀回、手機深色／長文及原編輯流程保留。

TDD先重現缺少contract／UI、quoteanchor與舊prompt失敗，實作後Vue256/256、一般後端310通過／49條件略過；授權group_test schema完整359/359、036→037→038→039含既有成績／聊天指紋及重跑通過，schema已刪。Public039已交易套用，僅nullable annotations與不可變trigger，沒有改歷史答案／成績或編造舊標註。Chrome20/20合成API流程（13聊天／標註＋7師生／成績）及標準VS含Vue成功，已檢視1440淺色／390深色，截圖為合成fixture。完整歷史E2E／實機螢幕閱讀器／其他模型即時品質未跑。

實際公司Breeze多次合成測試揭露JSON示例複誦、英文及不可靠數字索引；移除具體示例、明確目前answerText，最後AI改逐字引用text＋0起算occurrence，由server嚴格轉UTF-16，不修補無效offset／混用表示。最終實際12次格式成功，9筆引用採用／22筆拒絕、往返0.863–6.175秒。逐筆開發者檢視仍見錯誤GCS、虛構時間、不實遺漏及修訂問題，**模型教學品質未通過**；程式成功不代表專業驗證，不擅自換模型／profile或硬編造正確回覆。無教授病例／學生答案送外站或寫測試日誌，合成測試無DB歷程。

完成時唯一7173更新正常bin/Debug PID33528，/courses200及index-m5Icu7gl.js、匿名課內AI401，5097／5107／5173／5180無listener。兩次獨立review未見程式／授權blocker。README、Ollama及agents／elearning同步；後續仍重查環境，保留所有既有dirty工作、無提交推送，不再延伸新AI模組。教授需審閱實際輸出、指定可信來源與少數編碼歧義；詳03／04／05。

## 2026-11-16 補充教師練習提示

依使用者指定，在教師／助教本人練習／不計正式統計說明後追加「各階段系統目前為 AI 提供，尚未經過專業調教與驗證。」只改CaseAnalysisChat顯示文案，規格與交接同步；Vite成功，7173 /courses200提供index-BddY0QGk.js。無後端／Migration變更，未為單純文案新增測試。

## 2026-11-16 AI回覆泡泡與心理健康教授剪影

依使用者視覺要求，CaseAnalysisChat新增message-author標題列，僅assistant顯示TutorAvatar原創inline SVG（眼鏡／書本／腦部徽記）。AI回覆改12%青綠混合主題surface底、柔和邊框與18px不對稱圓角，行高1.9；Raw／正式／教師讀回共用，不改學生泡泡。SVG依主題accent／surface著色，42／48px響應尺寸，裝飾aria-hidden，不假稱真人或更動提示詞。

Vue60檔241/241、Chrome8個聊天流程與Vite成功，已檢視手機泡泡／頭像，效能與diff／修訂仍正常。既有7173 /courses200提供index-DFncjnAJ.js，不重啟後端、不增Migration或新埠。文件同步記錄視覺規則，保留所有既有未提交變更，未提交推送。

## 2026-11-16 AI回饋輪次、作答diff與效能dialog

依使用者截圖與補充，確認「任兩版prompt」是學生作答／提問。沿既有五模式新增四階段feedback sidebar、user/replyTo配對閱讀、從選中原文修訂、新requestId與明確parent、修改次數及手動下一階段。老師查看維持唯讀；沒有Prompt編輯／自動評分／過關。原文與metadata不可變，retry沿同user不重複；所有既有未提交變更保留。

原生dialog顯示每筆AI的Token、tok/s、模型及往返耗時（ns／ms正確換秒）；舊無資料保留NULL。新Conversation回覆解析逐項AvailableFields，避免缺少快取Token等欄位時把default0當實測。只存白名單數值／結束碼。Stage持久化與assistant原子保存，Raw只在原LangChain entry暫存，不入DB／模型context／正式往返統計，清除或expiry同時釋放。三profile／outbound payload不改。

Student diff採prefix/suffix＋250k cell有界LCS，Unicode codepoint／空白可完整重建，過大明示整段刪增fallback，純文字防XSS、不送LLM。任選同學生／課程／stage歷史兩版，切換學生／階段會清除對話框。Review找到覆寫／切換會丟未提交草稿，補confirm與取消還原後無blocker。

038已交易套用public。036→037→038含既有user/assistant、名冊及已發布成績升級／重跑指紋不變，舊metrics與parent為NULL，所有隔離schema已刪。後端一般283通過／47條件略過，另DB完整330/330；Vue60檔241、Chrome15流程（其中8個聊天，含1440／390 native dialog／diff／草稿鍵盤）及標準VS含Vue成功。同Provider合成2Raw+1Stage成功，逐筆效能可用性確認且未輸出內容／種DB聊天。測試先紅後綠，無待修失敗。

核對舊7173 PID27380執行檔後更新，新正常bin/Debug PID26108僅綁7173；/courses200與index-s9KPMSBt.js確認，5097／5107／5173／5180無listener。README、五模式與Ollama文件、agents／elearning及[本次交付](../docs/feedback-rounds.md)同步。未提交推送；完整歷史E2E、獨立TS檢查（未設定）及教學品質未測，原基礎設施隱私限制保持。

## 2026-11-16 五模式個案分析聊天整合

使用者提供附件與Raw LangChain修正，要求直接實作。先盤點clean main 7234dc5及codex/pre-vue-ollama 66b67953e070e2c45244b7c176566703c444f1fd，重用LangChain.Core0.17.0 ChatMessageHistory／ConversationBufferMemory與四階段舊無分數提示；舊Buffer受40則截斷、Summary自加system、Session缺課程scope，未直接沿用。新CaseChatPrompts適配校名、多輪與無通過判定，版本legacy-66b6795-chat-v1。現有有分數評閱、三profile、作業測驗流程保留，沒有新AI自動分數或解鎖。

Raw每user/course/randomID獨立暫存成功完整pair，無DB／summary／browser storage／HTTP Session／內容log／正式統計。新ConversationAsync共用Ollama transport，同模型／sampling且無隱含system／schema／diagnostics／thinking。20m閒置、每人3／全站200；清除／expiry取消inflight，重整與BFcache新ID。Pagehide DELETE為best effort，遺失舊ID429時需明確確認才清本人所有暫存，不自動干擾其他分頁。

四階段DB先存原user，再無交易推論，成功保存assistant才算往返；requestId／replyTo唯一、租約與attempt守衛防並行／重試重算及舊回覆覆寫。錯誤僅存通用code。原文字含空白保留，超context413保留history，不偷偷摘要／截斷。學生限本人，教師／statistics能力TA查本課正式名冊、階段／全課次數與完整歷程；教師practice另存且不進正式統計。課程擁有者設定開關。

037已交易套用public，既有課預設opt-in。沿用現有個案分析課程A／B兩門啟用，115上等義轉115-1留audit，IDs／名冊／教材／作答／成績保留。工具preview2、apply2、audit0、再跑0，不建平行課、不種假聊天。隔離036舊課與已發布83分升級037／重跑指紋不變，demo啟用保留成員成績。

最終Vue57檔208通過、後端一般280／45條件式略過，另完整隔離DB325/325無略過；Chrome12流程（五個新聊天＋七個既有課程／批改）與標準VS MSBuild含Vite通過。真實同Provider合成兩輪Raw（4則memory）＋一輪Stage收到回覆，無DB內容寫入／輸出。全DB回歸揭露兩個舊CourseUnitTests JSON大小寫fixture錯誤，改Web options後通過；舊資料fixture補必填weight。審查另重現並修正Raw中途撤權、刷新孤兒context、空白retry與課程設定並行40P01死鎖；新增lease過期／晚回覆測試。各次隔離group_test schema均刪除。

唯讀實查目前Ollama0.40.11／Breeze有模型System、template與parameters；無主機／代理管理權限，不能保證遠端日誌／APM／swap等不留內容。正式案例、規準、PHI治理及模型教學品質仍待確認。唯一7173更新正常bin/Debug PID27380、/courses200、新bundle index-nrJjhDuj.js、11組case-analysis API與匿名401確認，其他舊埠無listener；未提交推送。README、Ollama、elearning／agents與[交付](../docs/case-analysis-chat.md)同步，設計／執行文件在docs/superpowers，後續仍核對執行狀態。

## 2026-11-16 當學期依系統日期預設收起歷年課

使用者回答11/13學期待確認問題：依系統當年日期即可，功能只為預設收起已結束學期。AcademicCalendarOptions新增共用判定，Controller沿用既有TimeProvider／授權回傳當學期；null／空白自動，明確值仍相容覆寫。採台灣UTC+8、既有民國學年度，預設8月1日上學期、2月1日下學期，兩月份可設定且驗證先後範圍；暑修保留手動查詢。此為可調整產品預設，非宣稱校方正式上課日。2026/11對應115-1，跨年1月仍同學年度。只改預設篩選，不更動課程status、成績或授權，舊課仍可歷年篩選。

若本學期沒有課但有歷年課，CoursesView空狀態改提示「目前篩選沒有符合的課程」與歷年查詢方式，避免誤稱沒有修課。保留所有既有未提交變更。README、elearning、agents與原交付報告新增11/16現行規則，取代早先「必須人工指定／未設定」待辦；歷史決策仍保留日期脈絡。

先新增日期／月份設定／權限API回歸，確認缺少實作失敗；空狀態測試亦先重現失敗。最終後端266通過、35條件式DB略過；另授權group_test隔離schema完整001–036及21項AcademicCalendar測試通過、0略過，完成即刪除。Vue54檔188項、Chrome師生首頁／當學期歷年／分享共4流程通過。標準VS MSBuild含Vite成功，無Migration／正式資料寫入。確認7173舊PID31956為本專案bin/Debug後更新，新PID21464僅綁7173；/courses200並提供index-ozAiTLef.js，未登入calendar401，5097／5107／5173／5180無listener。未提交推送Git，未擴充其他功能。

## 2026-11-13 CSMU 會議 UI／UX 修正與學生Email

最終檢查補齊舊靜態教材歷程的媒體類型標記：原事件／歷史值保留，畫面不再顯示為觀看秒數；共用影片簽名判斷。相關回歸先重現失敗再修正，Vue最終187通過，30項DB與9個Chrome流程重新通過。本次3個隔離建置輸出目錄已清除，保留唯一7173執行日誌與驗證摘要。

依使用者11/13逐項需求盤點並增量修正：學生管理狀態／繳交比例進度／重複總數移除，安全原始附件名與格式下載，靜態教材後端不再計時，分享登入返回本機教材，明確AcademicCalendar設定與學年／學期篩選，小組換組長／取消指定／增減成員保留原加入時間，檔案繳交作業命名與PDF20MB限制提示，CSMU品牌及現行說明文件。原未提交checkbox／radio修正保留，未引入UI框架或擴充AI／個案功能。

當學期未獲校方指定，設定null並明示，不猜日期。舊靜態門檻原秒數／已達標／開始依據保留，未達標者採正式點閱確認；新要求僅能選影片。無新Migration。使用者另要求學生帳號改校域：19個明確純學生登入原地改csmu.edu.tw，Email與normalized login同步交易更新，碰撞先拒絕，原密碼／角色／ID／學習歷程保留，逐筆audit；教師／TA／管理員排除。public preview19、apply19、audit0、再跑0，未建立校方信箱或舊Email別名。

Vue54檔187項、Vite、.NET253通過／35外部DB條件式略過；授權隔離schema完整001–036及30項DB整合通過，另學生Email碰撞回滾／preview／原密碼雜湊驗證／教師排除／可重入通過，測試schema已刪。Chrome9流程（含師生、1440／390、分享登入返回、靜態附件、當學期與歷史暑修、評分）通過。Code review找出舊示範帳號啟用工具可能只改顯示Email而未改登入key，已修正為已有憑證時不擅自更名，由專用交易工具處理。未執行完整歷史E2E、獨立TypeScript檢查（專案無設定）或外站YouTube實播。

標準Visual Studio MSBuild（含Vue）成功。核對舊7173 PID17604為本專案bin/Debug後停止，僅以新版同路徑PID31956綁7173；/courses200、CSMU title、index-BnImiIQw.js及academic-calendar／term API均確認；5097／5107／5173／5180無listener。完整結果、主要檔案、Demo步驟及業務待確認見 [CSMU交付](../docs/ux-corrections-2026-11-13.md)。README、學習歷程規格及agents／elearning同步最新規則，保留早期決策時間脈絡；未提交／推送Git。

## 2026-11-13 全站核取方塊與標籤位置修正

使用者要求全站checkbox及label位置一致。查明通用input寬100%、padding及label input的margin-top流入原生選項；只有部分標籤使用choice-label，其他混用grid／block，甚至另有inline display:block。先以真實PDF建立頁的合成API瀏覽器測試重現：原checkbox寬1034px，預期18px而失敗。用Vue模板AST盤點並改好12個Vue檔案21處choice宣告，保留綁定與權限，補choice-text文字容器，統一18px、首行對齊、10px間距、整列可點及44px手機列。補原生focus-visible；同分意願radio加相同submission的name以支援方向鍵。平台帳號列操作允許換行，舊MVC思考開關尺寸／aria-label亦更新。

驗證：Vue48檔165/165、Vite production build、.NET隔離OutDir編譯0警告錯誤。新增桌面1440px與手機390px Chrome檢查PDF個人／小組、長組名、教材門檻、命題選項、助教權限、帳號建立／表格及學生同分意願，測量18px／文字右距與首行中心差，驗證label文字點選、Space取消、focus outline與radio方向鍵；與既有師生／小組批改／紙本登分／成績矩陣共7流程全過。初次測試的精確select標籤名稱包含option文字導致定位逾時，改用現行語意定位後通過。已檢視桌面與手機截圖，無整頁橫向溢出。

只改呈現及原生鍵盤分組，不改資料、授權、計分或Migration。既有7173 PID17604保持，前端bundle index-ea1aQqqd.js；舊MVC樣板已編譯驗證。agents／elearning同步更新，未提交Git。

## 2026-11-13 清理固定展示評語與檔名

使用者指定目前教師評語中的「Codex 示範批改」及相關不自然展示標記。先盤點只有資料種子產生這些字樣，前端／正式API沒有固定Codex文案。新增 DemoPresentationText 精確規則及 Development-only DemoPresentationCleanup 工具（preview／apply／audit），只依線上 assignment seed 事件及 PDF codexDemo 事件確認來源，避免修改一般教師文字或正常提及 Codex 的檔名。移除固定前綴與 PDF 評語的展示草稿尾註，確定性檔名改作業報告.pdf，互評／意願去展示前綴；未來種子同步修正。

public 單交易完成 grades 125、report_submissions 72（含草稿／公開評語與檔名）、report_peer_reviews 216、report_votes 6，共419列；複查0待整理、再套用0修改。操作逐筆新增文字修訂稽核（欄位與前後雜湊，不存敏感內容），原種子／評分事件不改寫。前後保護欄位雜湊一致，分數、發布值／時間、評分者、PDF內容bytes及作答歷史均未變。不可變交卷快照仍保留原展示尾註，不停用trigger或重建交卷。

新增純規則測試先編譯失敗後通過；後端最終234通過／28條件式略過、PortalSmoke建置0警告錯誤。獨立group_test_* schema實跑預覽／套用／稽核／重跑，驗證無標記但含相同前綴者不變、NULL保持、分數與發布、PDF bytes、不可變快照及原始audit保留；新增5筆維護audit，重跑0，schema已刪除。合成fixture初次漏attempt_no與submitted_at，補齊後通過。無Migration，沒有修改正式畫面計分或重啟7173，資料重新整理即生效。agents／elearning及維護文件更新，未提交Git。

## 2026-11-13 成績總覽改評量列、學員欄

使用者希望把總覽的作業放 rows、學員放 columns。GradebookPanel 教師總覽改為所有篩選評量的逐項對照表，包含 PDF／線上作業、測驗及紙本考試；首欄顯示活動連結、單元、類型與滿分並固定，上方學號／姓名亦固定。各格顯示原始分數及發布狀態，0 不視空白，草稿不混成公開值。原作業／測驗／平時／正式考試分類平均改為表尾列，另顯示全課程暫算及公開快照；篩選範圍與全課程範圍明確分開。可鍵盤聚焦的表格區獨立捲動，說明文字放外側避免水平捲動時被裁掉。得分查詢按 item/student ID 建 Map，避免寬表每格重複掃描完整分數清單。

先修改舊總覽斷言取得預期失敗，再驗證多位學員分數欄位對應、0 分、缺分、另有草稿、公開零總分及單元篩選。Vue 48 檔 165/165、Vite build 通過；Chrome 8 位學員矩陣驗證固定欄（水平捲動 420px 仍保持位置）、學員欄數、得分與單元篩選，加上既有師生流程共 3 項全過，390px 無整頁溢出。初次多學員 fixture 漏掉既有 itemAverages 欄位，補齊後重跑通過。已檢視桌面與手機畫面。

無資料庫、後端或發布算法變更，不需 Migration；既有 7173 PID 17604 未重啟，新 JS index-C6K-xmxA.js。agents／elearning 更新記錄此顯示方向取代五欄摘要；未提交 Git。

## 2026-11-13 Portal 每頁預設五筆

依使用者要求，在共用 PortalPanel 加入每頁 5／10／20／50 選單、局部清單分頁與 remote 分頁事件；用具名稱的 select，收合時可見，阻止點選／鍵盤事件冒泡造成誤切換。OverviewView 所有資訊面板與 PortalActivity 訊息／行程均接入，換筆數回第一頁。學生待辦與訊息會實際以 page/pageSize 查詢，換訊息頁不重置行程分頁；教師討論與最近繳交移除 slice(0,6)。維持原近期 12 筆活動的成績摘要及行程 100 項來源範圍，不宣稱新增全量成績 API。每頁筆數在新進首頁時回預設 5，收合偏好照原規格保存。

新增失敗後通過的分頁測試涵蓋 12 筆資料按 5／10 顯示、最後一頁不漏、remote 換筆數回第 1 頁、學生待辦實際換 API 頁及訊息／行程相互獨立。最終 Vue 48 檔 164/164、Vite build 通過；Chrome 師生 2 個 fixture journey 驗證所有選單預設 5、收合時改成 10 仍保持收合且送出 API pageSize=10，鍵盤、reload 及手機無溢出仍過。已檢視新桌面／手機截圖。

瀏覽器初跑發現 7173 connection refused；確認無 listener 後重啟既有 bin/Debug，PID 17604，僅使用 https://localhost:7173。未修改後端、資料庫或開第二環境。最終 JS index-PJij9hnb.js；agents／elearning 同步更新，未提交 Git。

## 2026-11-13 Portal 原生收合面板

使用者希望資訊豐富的 Portal 每個區塊可收合。新增共用 PortalPanel，沿用既有設計與 Lucide chevron，以原生 details／summary 提供整列點擊、鍵盤、持續可見的標題與數量；接入 OverviewView 全部資訊面板及 PortalActivity 訊息／行程。預設展開，localStorage 依帳號 ID、教師／學生視角及固定面板 key 存開關值，無帳號不寫、儲存被禁不阻擋操作；不存課程內容。內容保留 DOM，避免關閉後重掛 API 或遺失表單／篩選。摘要捷徑可再次打開已收合的待辦／批改／討論，原錨點導航保留。兩欄面板頂端對齊，關閉時不被鄰欄拉長。

先確認缺元件的失敗，再加入狀態保存、帳號／視角隔離、儲存例外、內容保留及錨點專項。最終 Vue 48 檔 160/160、Vite production build 通過；既有 7173 上的教師／學生 2 個 Chrome fixture journey 加入 Enter／Space、收合後數量、reload 還原、摘要展開及桌面／390px 手機無橫向溢出，全數通過。已檢視完整收合的桌面與手機截圖。沒有後端或資料庫變更，沒有重啟程序／新增埠；新 JS index-BO9310bi.js，由既有 7173 提供。agents／elearning 同步更新，尚未提交 Git。

## 2026-11-13 會議差距：訊息、行程與基本評分

使用者核准差距示意後，補齊跨課活動流與行程、持久化課程公告、同成績簿的紙本期中／期末考後登分、左側選組的 PDF 批改，以及課程首頁本課進度。基本小組流程先填基礎分、全組同分，已有個別調整會自動展開且收合／儲存不遺失；互評與同分意願獨立收合，不自動計分。正式新增 PDF 個人／小組整班發布 API，核對完整名冊／指定組、快照、分數及版本後同交易同步成績簿與稽核；單份發布拒絕。缺交、退回及空白不偷偷變成零分。

公告管理沿用 materials 能力（助教權限標籤改教材與公告編輯），封存／預覽不可寫；新公告也列入安全刪課依賴。跨課 feed 僅授權範圍，學生只有本人公開成績事件，不含分數或私密評語。行程含一般評量及線上／紙本正式考試；審查發現線上考試原連結誤落紙本區，已拆 onlineExam query、自動展開線上區且只選本課授權清單 ID，外課 ID 不發明細請求。

Migration 036 已套用 public 並 COMMIT：新增 course_announcements、選填 scheduled_at、course_grade_scores.published_at 與維護 trigger。歷史公開分數以 updated_at 近似回填時間，既有分數及發布快照未改；之後未發布草稿不會更新公開訊息時間。獨立 group_test_* schema 實跑 035→036 舊資料升級，項目／歷史權重／草稿與公開分數雜湊一致。13 項新 DB 整合全部通過（公告／角色／跨課／發布時鐘 4、紙本整班登分 4、PDF 全班發布 5），包含失敗後真正交易回滾；schema 均已刪除。初次 DB run 揭露兩套新 fixture 漏填舊 weight NOT NULL，已修正後重建重跑。

最終 Vue 47 檔 157/157，後端一般回歸 231 通過／28 需外部條件略過；13 項上述 DB 測試另實跑全過。Visual Studio MSBuild 正常 Build 自動建置 Vue，0 錯誤；Chrome 4 個 fixture journey 通過（師生首頁／公告／成績／單元、小組 PDF、紙本全班草稿與發布），已檢視桌面及手機截圖、檢查整頁無橫向溢出。瀏覽器使用合成 API，沒有在真實學生資料執行交卷或發布。

精確停止原 VS app PID 36860，保持 Visual Studio 開啟；新版由 bin/Debug 啟動 PID 28360，只綁 https://localhost:7173。session 200，/courses 載入新 production bundle；5097／5107／5173／5180／5084 無 listener。沒有新增工作樹或平行站台。操作流程、假設與後續項目見 docs/meeting-followup-2026-11-13.md；文件同步更新 agents／elearning，尚未提交 Git。

最後視覺檢查修正首頁課程篩選標籤斷行，Vite 與 4 個瀏覽器流程重跑通過；最終 JS 為 index-DC1ODivo.js。暫存 exam／report／meeting 編譯與升級目錄均清除，保留忽略的瀏覽器截圖供驗收；執行站台來自正常 bin/Debug，沒有依賴暫存輸出。

## 2026-11-13 移除評分項目權重

使用者要求權重留在測驗命題層，並明確確認課程平均採每項百分制等比平均。GradebookPolicy、分類摘要、練習平均及發布總成績 SQL 均移除 course_grade_items.weight 因子；未評空值排除、0 分計入，發布只採已發布分數並保留調分。既有 published_total 不改寫，下一次教師明確重新發布才採新算法。相容 input Weight 固定回傳 1、忽略舊 payload；歷史資料欄位不刪、不批次更新。學習歷程仍讀已發布總分快照。測驗配分／題內評分規準未改。

驗證：Vue 41 檔案 134/134、Vite production build、後端編譯與 217 測試通過／19 條件式略過。另於獨立 group_test_* schema 套用 001–035，實跑 2 項資料庫整合：舊權重 30/70 得分 10/20 與 80/100 的平均為 65，已發布快照 71 保持，明確重新發布後為 65；前一項 YouTube 教材按課程與型態計數亦通過。測試 schema 已刪除。Chrome 兩個 fixture journey 通過，新增成績頁不含權重／加權文案的斷言。既有 VS 程序不重啟，使用者須重新 F5 載入新的後端算法。

## 2026-11-13 數學改英文後的討論內容調整

唯讀確認英文課 f7ffac9b-a7e0-437e-bc2f-cd3a517a1679 仍有原數學百分比／平均數／估算示範討論，依使用者要求原地更新 3 串與 9 則確定性 demo 回覆，內容為 do/does、一般過去式 did + 原形與咖啡店情境對話。交易保留作者、IDs、投票及關閉狀態，沒有更新其他討論或課程。增加 Development-only 指定課程 refresh／preview／唯讀 audit；未來一般 seed 也識別英文課名。工具建置 0 警告／錯誤，資料庫 audit 逐一核對 3 串標題／問題與 9 則回覆全文通過。原全課程 audit 仍可能因其他已改名課程而失敗，本次只宣稱英文課專項 audit。

## 2026-11-13 我的授課顯示 YouTube 教材

使用者希望課程清單即可辨識含影音的課程。CourseSummary 增加預設 0 的 YouTubeCount，同課 course_resources 按 youtube 型態計數，List／Get 均提供；沿用原 membership 隔離。授課卡片增加 Lucide Video 圖示與實際部數，零部隱藏。沒有 Migration。前端 132/132、Vite build 通過；新後端在 ignored youtube-verify 編譯／測試為 215 通過／19 條件式略過。新增課程隔離／型態計數整合案例，但未設 FORMATIVE_TEST_CONNECTION，此 DB 案例未實際執行。保持既有 VS 程序，使用者重新 F5 後才會載入新增 DTO。

## 2026-11-13 11/15 展示 UX 修正

依使用者完整 UX sweep 要求，重用既有課程／單元／通知／成績／學習歷程／PDF API，將登入導向個人儀表板，補全域歷程及帳號選單 Portal 入口；課內歷程改為課程學習進度。成績介面由活動橫向膨脹改為摘要與可篩選明細，學生取消重複表；保留既有相對權重與課程調分。小組回饋與教師成績分開呈現、增加全名冊與載入／重試；單元儲存失敗保留編輯內容。沒有 Migration、後端或模型設定修改。

展示資料唯讀 audit：成績線上 151/151、成績簿 151/151、PDF 72/72、未發布小組成員 0；舊討論 audit 因「個案分析課程A」不在內容對照中失敗，未覆寫討論。後端一般測試建置被 Visual Studio 正在執行的 apphost PID 35060 鎖定，改以無重新建置模式執行既有後端測試，214 通過／19 條件式略過。實作、瀏覽器驗證範圍及未完成項目記錄於 docs/ux-sweep-2026-11-13.md。

整合驗證為 Vue 41 檔案 130/130、Vite 2023 modules production build 通過。完整 VS MSBuild 改至 ignored ux-verify 暫存輸出以避開執行中 DLL 鎖後通過，沒有啟動第二服務。Chrome 兩個教師／學生 fixture journey 通過，測試 Portal 選單、課程／單元、成績、跨課歷程與 1440px／390px 無整頁溢出；已實際檢視教師首頁與學生手機成績截圖。視覺檢查後將手機學生成績改為完整六欄卡片，避免得分被橫向裁切。討論儀表板連結加入同課授權清單內的 thread 深連結，新增跨課 ID 不會送出明細請求的測試。

最終獨立審查另修正成績連結一般作業誤用 quiz-only 路由，新增回歸後完整 Vue 131/131，Vite 重建成功。審查無其餘 Important／Critical 問題。此次沒有執行登入後交卷／調分／發布的資料庫寫入 E2E。

## 2026-11-12 修正 Visual Studio npm 9009

Visual Studio F5 首次使用一般 Build target 後回報 `npm run build` code 9009。查核 csproj 並無 `npn` 拼字錯誤；系統 PATH 只有 Codex runtime 的 Node，沒有 npm，但 Visual Studio 2026 Community 自己隨附 npm 11.19.0 於其 MSBuild `Microsoft\VisualStudio\NodeJs` 目錄。根因是該目錄未加入 Visual Studio build process PATH。

採版本與 edition 無關的修正：由 `$(MSBuildExtensionsPath)` 衍生 Visual Studio npm 路徑，存在時設定可覆寫的 `NpmExecutable`，否則退回 PATH 上的 `npm`；restore 與 build Exec 共用並引用該值。TDD 先將假 npm 移出 PATH、提供含空白的 Visual Studio npm 路徑，確認舊 target 精確回傳 9009，再完成 fallback 後通過。Visual Studio 18 Community 的真實 MSBuild property 解析到 bundled npm 並完成 Vite／.NET Build；完整 Vue 100/100、.NET 214 通過／19 個條件式略過。沒有安裝系統軟體或寫死本機 Visual Studio 路徑，7173 保持關閉供使用者 F5。

使用者實際 F5 後進一步出現 npm code 1；Visual Studio Output 的第一個錯誤為 `"node" 不是內部或外部命令`。根因是 bundled `npm.cmd` 本身可用相鄰 node 啟動，但 `npm run build` 執行 Vite shim 時仍由 PATH 尋找裸 `node`；先前 Codex shell PATH 恰有 Node，掩蓋此差異。回歸測試因此升級為 PATH 同時沒有 Node/npm、bundled 路徑含空白且 npm package script 必須再次解析 node。csproj 現只對兩個 frontend Exec 將 bundled NodeJs 目錄置於 PATH 前端，並以 MSBuild Escape 保留完整既有 PATH；不修改系統或 Visual Studio 全域 PATH。真實 Visual Studio MSBuild 在 PATH 僅保留 .NET 與 Windows 目錄時已完成 2019 modules 的 Vite build。

## 2026-11-12 修正 Visual Studio 啟動舊 Vue bundle

查核同事取得 stale site 的交付鏈：兩個 GitHub main 均為同一 SHA，Vue source、lockfile、Vite 與 launch settings 皆已提交；根因是 `wwwroot/portal` 正確被 Git ignore，但原 csproj 只在 Publish 執行 npm，普通 Visual Studio Build／F5 不重建，故舊 ignored bundle 可長期殘留。未改為提交 generated bundle，而是在 csproj 新增增量 `RestoreVueDependencies` 與一般 Build 前執行的 `BuildVue`，並設定 `DisableFastUpToDateCheck=true`，避免 Visual Studio 在只改 Vue 時跳過 MSBuild；Publish 只復用並收集產物。npm working directory 錨定 `$(MSBuildProjectDirectory)`，避免從不同 caller directory 執行錯誤目錄。

先建立隔離 MSBuild 行為測試並確認舊專案因不存在 `BuildVue` 而失敗；完成後涵蓋初次 `npm ci → npm run build`、未變更 lockfile 只 build、lockfile 更新再 ci、skip 不呼叫 npm、publish build 一次及 npm 失敗使 MSBuild 失敗。實際一般 build 自動執行 Vite且 0 警告／錯誤；publish 只出現 1 次 Vite 並包含 `wwwroot/portal/index.html`。本機 Codex runtime 只有 Node 無 npm，實測使用 ignored adapter 將 `npm run build` 轉到既有 Vite，且拒絕意外 `npm ci`；正式開發先決條件仍是 README 的 Node/npm PATH。

獨立審查發現 Visual Studio Fast Up-to-Date Check 仍可能完全跳過 MSBuild；先新增 property evaluation 回歸並確認空值失敗，再設定 `DisableFastUpToDateCheck=true` 後通過。完整回歸為 Vue 33 檔案 100/100、.NET 214 通過／19 個外部條件測試略過；最終一般 build 再次自動執行 Vite且 0 警告／錯誤。最新版 PID 32760 只綁定 7173，`/courses` 回 200 且載入 `index-BnAXc7hJ.js`；5097、5107、5173、5180 無 listener。

## 2026-11-12 測驗題目排序改為圖示控制

使用者確認不新增 Font Awesome，沿用專案既有 `@lucide/vue`。`AssignmentEditor` 的拖曳、上移、下移由文字按鈕改為 `GripVertical`、`ArrowUp`、`ArrowDown`，使用全站 `icon-button` 樣式並保留中文 `aria-label`／title、disabled 邊界、既有 drag/drop 與 `move()` 資料流程。沒有修改單元活動或單元卡片排序。

新增真實元件測試，先因舊控制沒有題號化 label／SVG 而失敗，再驗證圖示無可見文字、首末邊界及第二題上移後送出的題目順序。專項 1/1、完整 Vue 33 檔案 100/100 通過；Vite production build 及標準 .NET build 成功。精確停止舊 PID 31080 後，最新版 PID 30864 只綁定 7173；`/courses` 回 200 且載入 `index-BnAXc7hJ.js`，5097、5107、5180 無 listener。

## 2026-11-12 課程分層工作區與 Migration 035

使用者選定並核准「分層工作區」。參考 `teacher-course-creation-flow.html` 的逐層脈絡，但未搬入固定週次、歷史教材標籤、假資料、先教材後測驗限制或連鎖刪除。前端新增單元 canonical route 與聚焦工作區；課程首頁合併單元總覽，側欄移除重複的單元／教材入口，單元內仍可切換課程討論、分組、成績等課程層功能。教材、線上評量及 PDF 作業可在所屬單元建立並回到同一單元；正式考試頁只保留既有 `ExamManager`。

Migration 035 為 `course_resources`、`assignments`、`report_assignments` 新增 `unit_sort_order`，跨表依 `created_at,id` 穩定回填並建立索引；既有 `exams.unit_id` 清空，使期中／期末等正式考試回到課程層，未刪除任何考試、作答或成績。新增同課單元詳情與完整重排 API，拒絕跨課 ID、重複、漏項及 exam kind；新建或移動活動會在 transaction 內配置單元順位。

最終程式審查發現並修正五個相容／並行缺口：學生仍須看見已發布的未歸類舊活動；單元內教材要保留完整編輯與統計；授權助教可建立教材與評量；重排與移動共用單元交易鎖；PDF 作業同單元編輯不可用舊讀值覆寫並行排序。另將 E2E 返回連結定位限制在單元導覽區，避免文字相同造成歧義。專項測試均先取得失敗再修至通過。

最終驗證：Vue 32 檔案 99/99；.NET 214 通過、19 個需特定 PostgreSQL／外部條件的測試略過；Vite production build 與標準 .NET build 均成功；登入 E2E 1 項因未提供 `PORTAL_DEMO_PASSWORD` 條件式略過。035 已由既有 migrator套用 public 並 COMMIT。收尾時發現原 PID 31332 已失去 7173 listener 但仍鎖定 DLL，核對命令列後精確終止並重建。最新版 PID 31080 只綁定 `https://localhost:7173`，`/courses` 回 200 且載入 `index-B7eGRHUa.js`；5097、5107、5180 均無 listener，沒有建立 worktree 或平行環境。

## 2026-11-12 Demo 學員改為常見姓名

依使用者要求將編號式「教學展示學員」改為菜市場名。安全查核發現實際只有 6 位仍使用編號舊名，首次以預估 8 位執行時因數量不符而整筆回滾；沒有部分改名。修正範圍後，DEMO115003–008 依序改為陳怡君、林志明、王美玲、張家豪、李雅婷、黃建宏，另外已有姓名的展示同學保留。

新增 Development-only、可重跑的 `--rename-demo-classmates` 及 audit。工具只鎖定 `.invalid` Demo Email、Member 且不可建課的編號帳號，保留 ID、登入與所有關聯，同步 PDF `report_snapshot` 顯示姓名並寫入 rename audit。第二次執行 0 修改；audit 6/6 帳號及快照一致。PortalSmoke 與主專案建置 0 警告。

## 2026-11-12 全部 Demo 成績交易式發布

使用者明確要求發布全部成績。先唯讀確認 14 份線上評量的 151 組學生作業及 12 份 PDF 作業的 72 份繳交均已有非 null 草稿分數，再新增 Development-only `--publish-demo-grades` 與 audit。工具在單一 PostgreSQL 交易內逐份重算 active 應評名單；線上作業鎖定最新提交快照與最新 grade，PDF 個人作業要求全班皆有有效繳交／分數，小組作業要求每個指定小組皆有繳交且保留成員快照。任一不完整即全部回滾。

發布成功：線上 14 份／151 位學生，PDF 12 份／72 份繳交，小組成員 55 人。`grades.released_at`、PDF `published_score`／`published_feedback`、小組個人 `published_score` 及 `course_grade_scores.published_score` 同步更新；作業／報告 audit 與 PDF batch release event 已寫入。發布後 audit 為線上 151/151、成績簿 151/151、PDF 72/72、未發布小組成員 0；原 AssessedDemo audit 逐份確認 72/72 PDF 均已發布。未新增假 submission，未發布課程總成績，亦未觸及非 Demo 課程。

## 2026-11-12 單元評量、雙欄批改與全課程示範交卷

依使用者要求把一般線上作業、隨堂／課後測驗與 PDF 作業的作答／批改入口收進課程單元。`CourseUnits` 對教師顯示「批改作答／批改 PDF」，Assignment／Report 深層頁返回單元；側欄移除獨立「批改與評分」，原「測驗與作業」改名「正式考試」。`AssessmentsView` 接回既有但先前未掛載的 `ExamManager`，讓期中／期末等獨立考試成為外層主功能；一般評量建立及舊清單保留在 staff 相容收合區，沒有搬移資料或另建成績系統。

新增 `AssignmentReviewWorkspace`，沿用 class-roster 與 `TeachingPanel`。左欄先列已交、再列未交，組內依學號／姓名排序並可前後切換；已交顯示真正版本、答案、自動得分、人工評分與草稿歷程，未交只渲染唯讀空白卷且不呼叫 submission／grade API。TDD 先確認元件不存在與單元無批改入口的預期失敗，再完成 5 項專項測試。

新增 Development-only `--submitted-assignment-demo`／`--submitted-assignment-demo-audit`。它只處理 active 且具 Demo 標記的課程、已發布／關閉個人線上評量，使用實際 active 學生建立缺少的 submission、answer revisions、submission snapshot 與 quiz grading，並為沒有 grade 的最新快照建立未發布 Codex 草稿。第一次執行涵蓋 14 份評量，新增 149 份交卷與 125 份草稿；第二次新增 0；最終 audit 為 151/151 學生作業皆已交卷且有未發布草稿。既有作答未覆寫，0 筆因本工具發布。

驗證：Vue 29 檔案 89/89；後端 210 通過、19 個外部條件測試略過（sandbox 內 testhost 連線兩次逾時，改於 sandbox 外執行後全綠）；Vite production build、PortalSmoke build 0 警告。Migration runner 重跑確認 public 001–034 全數已套用並 COMMIT。精確停止舊 7173 PID 31860，最新版 PID 9788 只綁 7173。實際 Chrome 驗證「正式考試」側欄、單元批改連結、10 人交卷 sidebar、答案／Codex 草稿評分及正式考試頁；未操作發布按鈕。

## 2026-11-12 靜態教材點閱名冊與影片觀看時間分流

依使用者要求，教師教材統計改依媒體類型呈現。影片／YouTube 沿用正式學生實際時間、內容時間、倍速分段與最近觀看；非影片教材不再於教師面板顯示時間，改列曾點閱學生、每人點閱次數、最近點閱、總瀏覽與現有讚數。課程資源列中影片顯示「觀看紀錄」，靜態素材顯示「點閱紀錄」，不支援計時的格式也可開啟點閱統計。教材互動的留言數量改成與按讚按鈕相同高度、邊框與排列。

Migration 034 新增 `resource_views`；教材頁以 UUID request id POST 點閱，同一次失敗重送不重複。後端只為 active、非練習、非封存的正式學生寫入；教師／助教與預覽安全 no-op，跨課仍由課程授權拒絕。既有 learning sessions 與測驗門檻資料未移除或重算，靜態時間只是不再顯示於本教師面板。

TDD 先取得四項預期失敗，再實作。第一次 PostgreSQL 整合測試發現名冊 reader 未關閉前查讚數的命令衝突；將讚數查詢移至 reader 前後，獨立 `group_test_*` schema 的 001–034 升級及真實點閱冪等／名冊／讚統計測試通過，schema 已刪除。完整回歸為 Vue 28 檔案 86/86、.NET 210 通過／19 條件式略過；Vite production build 及 .NET build 成功。034 已套用 public。最終 7173 app PID 31860，session／Swagger 200，5097／5107／5180 無 listener；Chrome 實際檢視靜態「點閱紀錄」、影片「觀看紀錄」、靜態名冊總覽與讚／留言同列對齊均正確。

## 2026-11-11 課程資源條列與教材 tag 退役

依使用者確認，教材改以單元作為唯一主要分類。`CourseTools` 由長卡片／日期與 tag 分組改為單元順序的緊湊條列；新增 `ResourceVisual`，圖片透過既有授權 preview API 延遲載入且失敗回退圖示，其他文件與 YouTube 顯示格式圖示。每列整理名稱、原檔名、大小、授課日、上傳日、下載數、兩行摘要與角色允許的操作；教師可就地移動單元。搜尋只涵蓋名稱、原始檔名與摘要。

新增 Migration 033 實體刪除 `course_resources.tags` 與 `tags_version`，並移除 tag controller、policy、前端工具及建立／查詢欄位。檔案與 YouTube 新增 API 現要求同課 `unitId`；缺少、空值或跨課單元均拒絕。既有 null-unit 教材仍可讀並顯示於相容區，不猜測歸屬。獨立 `group_test_*` schema 由 001–028 建立含教材與繳交的舊資料，再升級至 033；教材內容／名稱／課程歸屬雜湊與繳交雜湊均不變、教材全數回填單元、tag 欄位不存在，重跑 Demo seed 可重入，schema 最終已刪除。

TDD 先確認必填單元與新清單測試在舊實作失敗，再完成實作。驗證結果：.NET 209 通過、19 個需要特定外部條件的測試略過；Vue 27 個檔案共 82 項全數通過；主專案與 Vite production build 成功且 .NET 0 警告。033 已由既有 migrator 套用 public 且重跑顯示 001–033 全數已套用。新版 bundle `index-e0FgNjt1.js` 實際含「課程資源」「未歸類教材」「請先建立課程單元」且不含「教材標籤」。最終 7173 app PID 32148（父 dotnet PID 14144），session／Swagger 皆 200；5097、5107、5180 均無 listener。

## 2026-11-11 課程編輯、生命週期與教學單元

完成現況稽核後沿用既有活動與授權，沒有重建評分或作答。新增 Migration 030：`course_units`、課程版本／更新時間，以及教材、`assignments` 線上測驗、PDF 作業和相容 `exams` 的同課複合外鍵。隔離 schema 以完整 001–029 舊資料升級驗證，四種活動回填同一相容單元，線上提交與 PDF 提交均保留；測試 schema 已刪除。030 後套用 7173 public，查核 6 個有活動課程、6 單元、四種活動未歸類皆為 0，既有 3 份線上提交與 72 份 PDF 提交仍存在。

課程擁有者可用 expected version 編輯基本資料、封存或只刪除完全空白草稿；有成員、單元、教材、評量、成績、分組、案例或問答一律拒絕破壞性刪除。教師可 CRUD／原子排序單元、移動同課活動，空單元才可刪；學生與預覽唯讀、草稿評量隱藏、小組 PDF audience 保留。課程首頁與側欄改為單元導向，新增教材可直接選單元。

驗證：獨立舊資料 migration 通過；含 PostgreSQL 的後端 227/227、Vue 78/78、.NET 與 Vite production build 通過。新增整合測試涵蓋教師／TA／學生寫權、學生草稿隱藏、預覽唯讀、排序、跨課拒絕、占用刪除限制、課程版本衝突／刪除／封存。正式考試重整、公告、開放選課、拖曳排序與單元學習分析列後續。詳見 `docs/course-units.md`。

## 2026-11-11 全課程示範討論與批改巡檢

新增 Development-only `--discussion-demo`，以固定 SHA-256 衍生 ID 交易式建立示範討論；只處理同時具有 active 教師與學生的 active 課程，使用各課實際成員帳號，不建立占位作者。6 門課各新增教材整理、避免過度推論及小組分工 3 串，共 18 串、39 回覆；每串 3 個主題讚、回覆各有少量讚，每課第三串關閉。第二次 seed 為 0 新增。

新增唯讀 `--discussion-demo-audit`，逐課以固定 ID 驗證 3 串、至少 6 回覆、9 個主題讚、6 個回覆讚及 1 串關閉，6/6 通過。另新增 `--assessed-demo-audit`：12 份個人／小組 PDF 作業共 72 份正式繳交，72 份均有 Codex 分數、非空回饋、評分人／時間及草稿事件，0 筆 published score；沒有把示範評分發布給學生。

PortalSmoke 連同主程式建置 0 警告／0 錯誤。7173 重啟時，受限沙箱因無開發憑證造成一次診斷執行失敗；Windows 使用者內容中的背景子程序實際已啟動，最終 `https://localhost:7173/api/auth/session` 與 Swagger 均為 200，未啟動 5097／5107／5180。

## 2026-11-11 示範討論改為課程專屬內容

依使用者回饋移除 6 門課共用的泛用討論文字。原 18 個 deterministic Demo 討論 ID 原地更新：個案一三五涵蓋事實與推論、證據強度及資料缺口；個案二四六涵蓋方案標準、利害關係人及風險備案；數學課涵蓋百分比分母、平均數與估算驗算；科學 A 涵蓋變因、對照組及測量誤差；兩門測試課依其作業情境分別改為校園觀察與學習策略。教師／學生／助教回覆亦同步改寫，作者、時間、按讚與關閉狀態保留。

先擴充巡檢要求 18 個課程專屬標題，對舊資料執行如預期失敗；更新 seed 與 public 後逐課巡檢 6/6 通過，第二次執行新增 0 討論、0 回覆。PortalSmoke 與主程式建置 0 警告／0 錯誤。

## 2026-11-11 將既有展示同學補成真實平台帳號

依使用者要求，沒有另造一批同學，而是把既有 8 位「教學展示」學員原地補齊展示 Email、學號、local identity、`portal_credentials` 及 `studio_profiles`。帳號為 Member、不可建課，Email 使用 `.invalid`；原 38 筆有效修課、48 份 PDF 繳交、分組、互評與 Codex 評分草稿因 user id 不變而保留。每筆建立 `demo.student_account.activated` 系統維護稽核，不冒用教授。

新增 Development-only、交易式且可重跑的 `tests/PortalSmoke --activate-demo-classmates`；要求由環境變數提供至少 12 字元密碼，文件不保存密碼。第一次執行新增 8 個憑證，第二次執行新增 0、驗證 8，並逐一核對 PasswordHasher、Member 權限與不可建課。PortalSmoke build 0 警告／0 錯誤；資料庫最終查核為 8 帳號、8 profile、38 修課、48 PDF 繳交及 8 稽核。7173 當時沒有 listen，故未做該埠瀏覽器 session 驗證。

## 2026-11-11 移除作業與測驗內提問

依使用者指示移除測驗頁的「提問（公開設定）」導覽、提問面板、前端元件及作業討論 API。課程層級「課程問答」維持原入口與權限。既有 assignment_discussions 資料表暫時保留，避免在介面調整時刪除歷史資料。

本檔保存對話中已確認的專案歷史，供後續代理恢復脈絡。初始紀錄整理於 2026-10-22；未有明確日期的早期工作以階段標示，不推定精確完成時間。新工作以日期追加於本檔末尾。

## 早期階段：教學助教與評分實驗

- 起點為 ASP.NET Core MVC／Razor 概念驗證，連接內網 Ollama。逐步加入四階段臨床案例分析及修改前後比較。
- 使用者要求以繁體中文呈現 1–4 級規準，並對修改前後分別評分。
- Llama 曾將刻意不完善的答案評為 4 分；後續提示調整一度植入與測試答案幾乎相同、附預期分數的範例，形成測試污染。
- 決策：移除答案特定提示與答案鍵，保留證據、推論及無支持結論的區別。建立獨立合成評估資料，預期分數待專業人工確認。
- `rubric-evidence-v2` 加入證據發現、單次推論結構化輸出、JSON Schema、後端驗證、缺案例限制及開發專用去識別診斷。
- 當時模型為 `llama3.1:8b`，端點為 `http://IAN02:11434`。歷史原題在無答案鍵情況得到 2 分，但仍有內容品質問題；部分未見作答測試逾時，未證明評分可泛化。

## 2026-10-22：Vue／Web API 與資料庫基礎

- 依使用者要求改為 Vue 3 前端及 ASP.NET Core Web API，採類似 Teams 的工作區與淺／深色主題；既有表單移入 AI 入口。
- 使用者提供 PostgreSQL DDL 並授權套用。最初網路逾時，遠端調整防火牆後重試成功。
- 套用領域結構及獨立帳號認證遷移，交易提交並以校驗碼遷移紀錄確認可重跑。實際伺服器回報 PostgreSQL 18.6。
- 建立第一位教授初始化、後續帳號管理、課程與名單、Cookie 驗證、CSRF 與密碼雜湊。憑證留於本地忽略設定，不記於本檔。
- 顯示姓名按使用者要求移除中文第一個姓氏字元；資料庫完整姓名不變。
- 修正 API 防偽 Filter 對 MVC ViewFeatures 的依賴及發布時前端資源重複衝突。舊 MVC 檔案保留作參考。

## 2026-10-22：P0 個人作業交付

- 完成課程教師／助教建立、編輯、發布及關閉個人文字作業；學生儲存草稿、重新載入及正式提交；教師／助教檢閱已提交版本與歷史。
- 沿用既有資料表，沒有為 P0 另加遷移。保留學生草稿隱私、一次提交、提交鎖定、交易、版本衝突與時間限制。
- 未實作分組、附件、遲交例外、重交、人工正式成績及作業 AI 整合。
- 當次驗證：後端 72 項、前端 8 項、瀏覽器／真實 API 4 項通過；完整發布成功，桌面淺深色及行動版畫面已檢視。
- QA 帳號、課程及相依作答資料已依專用識別碼清理，保留真實資料。詳見 `docs/p0-assignments.md`。
- 使用者決策：停止擴充 P0，於 11/15 展示前試用系統，優先修正缺陷。POC 是邀請教授討論的具體素材，並非已確認的完整教學設計。

## 2026-10-22：改用 Breeze 與格式相容性修正

- 使用者要求改用 `http://192.168.1.195:11434` 的 `ycchen/breeze-7b-instruct-v1_0`。確認伺服器可達且安裝 `:latest` 標籤，更新後端與預覽設定。
- 使用者回報「AI 評閱結果不符合證據與評分格式」。直接重試並非每次都失敗，故視為間歇性契約問題，未宣稱所有失敗均由同一原因造成。
- 檢查安裝模型模板為舊式 `[INST]`；將評閱多個 system 訊息合併。原始作答 JSON 的中文編碼為跳脫序列，改成可讀中文；依是否提供案例約束旗標與空陣列，單份比較欄位限空字串。
- 提示版本更新為 `rubric-evidence-v3`，保留單次推論、嚴格解析及無答案鍵原則。一般對話記憶仍維持原行為。
- 當次後端 73 項測試通過，包含新增輸入與 Schema 回歸；發布成功，已更新本機預覽組件。
- 最新三次即時評閱皆通過格式驗證：獨立弱作答 2 分、獨立強作答 1 分、歷史原始作答在無案例與無答案鍵情況 1 分。此結果顯示模型仍不能可靠區分品質，不支持準確率改善主張。
- 未完成：Breeze 全四階段與修改前後比較的完整即時驗收、重複與改寫一致性、專業人工校準。本次未重跑前端及瀏覽器測試。
- 原始評估輸出位於忽略的 `tests/AssessmentEvaluation/results/`；最新三筆報告檔名為 `20261022T082437Z-report.json`。該資料夾可能不隨儲存庫移轉，以上結論因此一併保留於本檔。

## 2026-10-22：持久化規格與代理交接

- 依使用者要求，以繁體中文建立 `.ai/elearning.md`，整理已完成範圍、規準、技術與待教授確認事項。
- 進一步新增根目錄 `AGENTS.md` 作為代理入口，填入原本空白的 `.ai/agents.md`，新增本歷程檔。
- 文件職責：`elearning.md` 記錄產品規格；`agents.md` 保存當前工作規則與交接；`history.md` 保存決策與驗證的時間脈絡。
- 根入口要求每次工作讀取三份文件，並在實質變更後維護。這是支援遵循 AGENTS.md 的代理的專案指示；不代表任意工具均會自動載入隱藏目錄文件。
- 驗證：檢查入口連結、檔案存在與繁體中文內容；本次僅整理文件，沒有修改執行程式，也未重跑測試。

## 2026-10-22：保存各模型設定與有效負載

- 使用者要求保留 Qwen → Llama3 → Breeze 的相容性經驗，以便日後切回模型。
- 新增三個獨立啟動 profile，保存端點、模型、訊息布局與抽樣參數；預設仍為 Breeze。Llama／Qwen 保留多 system，Breeze 保留單 system 及輸入附近格式要求；共同沿用最新安全與證據契約，不復原答案污染。
- 評估工具支援 --profile 及 --export-payloads，以真實序列化路徑離線保存四階段、比較及案例存在性共 48 份合成請求。明確標示不是歷史原始封包或即時成功紀錄。
- 修正模型 metadata 查找，支援未寫 :latest 的名稱。Qwen 的目前契約未驗證，Llama 舊結果亦不能代表 v3。
- 驗證：後端 76 項通過；48 份離線匯出成功。本輪未做即時推論、未重跑前端及瀏覽器。模型切換說明及驗收流程見 docs/ollama/README.md。

## 2026-10-27：P1 人工評閱與教學流程交付

- 使用者貼上完整 P1 任務，明確擴充原先 P0 凍結範圍；11/15 展示含 P1，12/15 預定 AI 整合、12/31 第一階段交付。
- 盤點確認無 EF Core；延用 Npgsql／交易式 SQL 遷移，未引進平行 EF 歷史。此工具要求差異已明確說明，細節見 docs/p1-teaching.md。
- 003_teaching_workflows.sql 已提交並驗證重跑略過；新增可選修訂、滿分、課程規準版本、整份提交快照、人工成績草稿／發布。舊作業預設維持提交鎖定；舊提交回填快照，不重寫答案歷史。
- Vue 新增課程規準編輯、作業政策設定、整份提交比較、指定版本人工評分、回饋發布及學生已發布成績。新提交不繼承舊版成績，已使用規準的修改建立新版本。
- 權限及隔離在後端執行；並行提交與評分採版本檢查及交易，規準編輯與作業關聯有列鎖。所有成績修改新增紀錄，保留評閱者與前筆關聯。
- 最終測試：後端 88、前端 8、瀏覽器／真實 API 6 項通過（含原有 4 項 P0／入口回歸）；生產前端建置及發布成功。最終瀏覽器驗證對象為發布版 5097。
- 修正首次提交重複逐題版本、可辨識欄位標籤及瀏覽器登出競態；登入限流測試等待恢復，未修改保護規則。
- 真實 PostgreSQL 驗證學生隔離、跨課規準拒絕、修訂競爭、規準版本保留、評分草稿保密及發布後可見。檢視教師桌面與學生手機深色截圖。
- 合成示範 helper 支援 --demo，隨機帳密與識別碼只存本機忽略檔；建立／清理均實際驗證。最終 QA／示範紀錄及狀態檔已清理，保留真實資料。
- 預覽仍為 http://127.0.0.1:5097，內容位於 .codex-build/p0-publish（已覆以 P1 發布組件）；5107 測試服務已停止。不得依舊程序編號操作。
- PortalSmoke 建置有 NU1900 弱點資料查詢網路警告；沒有完成該次弱點清單查詢。無 AI 推論、正式環境部署或負載測試。
- 後續限制與精確 demo 步驟見 docs/p1-teaching.md；沒有提交或推送 Git。

## 2026-10-27：教授／助教唯讀 AI 請求檢視

- 使用者希望教授／助教看見實際送給 Ollama 的系統詞與請求，便於討論日後是否自行 tune；明確選擇先做唯讀，不提供編輯。
- 新增 scoped OllamaRequestInspection，在送出 HTTP 本文處擷取；教授／助教自己的成功或失敗回應可含 requestInspection，學生及匿名不擷取也不回傳。無全站歷史查詢、資料庫／日誌／對話歷史保存，重新載入即清除頁面狀態。
- Vue 新增「系統詞與實際請求（唯讀）」；分列 system、案例與作答／對話脈絡、options、完整 JSON／Schema；摘要記憶請求以 memory-summary 另列。明確說明 Ollama 還會套用模型模板及預設值。
- 不顯示 thinking；端點移除 userinfo 與 query。前端純文字呈現，沒有 prompt 編輯能力。舊開發去識別診斷未開啟或放寬。
- 實際驗證：後端 98 項、前端 10 項通過；新增 1 項瀏覽器／真實登入 API 整合測試通過。模型部分使用明確標示的 loopback 合成 Ollama HTTP fixture，驗證實際傳輸組裝、教授／助教可見、學生成功與失敗皆無欄位、錯誤格式時可檢視及重載後清除；沒有藉此宣稱真實模型評分改善。
- Vue 建置及發布成功，檢視截圖；已更新 5097 預覽並保留 Breeze 設定。測試 API 5107、合成模型 11535 已停止，合成 QA 帳號及狀態檔已清理。此次無資料庫結構變更。
- 本輪未重跑全部 P0／P1 瀏覽器套件；先前 P1 交付的 6 項結果保留其歷史範圍。PortalSmoke 仍有 NU1900 弱點資訊網路查詢警告，建置成功。

## 2026-10-27：唯讀檢視加入模型原始回應

- 使用者要求在展開唯讀 Ollama 檢視時一併顯示模型原始回應。每筆已擷取請求現與其 HTTP 狀態碼及 Ollama JSON 回應配對，教授／助教可直接比對實際請求、原始模型輸出與後端解析結果。
- 保留既有隱私邊界：`OllamaRequestInspection` 仍為 HTTP request scoped；學生成功與錯誤回應都沒有檢視欄位；內容不寫入資料庫、日誌或對話歷史。後端遞迴移除請求及回應內所有 `thinking` 欄位，非 JSON 回應不向前端暴露未清理本文。
- `OllamaClient` 只讀取回應本文一次，先將安全化副本交給檢視，再由同一本文反序列化既有回應 DTO；未改變各模型 profile、評閱 Schema、提示版本或抽樣參數。
- 驗證：後端 99 項、前端 10 項通過；Vue production build 成功。受限沙箱內的 vstest testhost 連線兩次逾時，改以相同已建置 DLL 在沙箱外執行後全部通過。本輪未啟動合成 Ollama fixture、未重跑瀏覽器整合測試，也未向真實模型發送推論。

## 2026-10-28：學生作業提交前私人 AI 形成性回饋

- 依使用者明確授權，將學生作業頁串接私人形成性回饋；不是正式評分，不改動／發布 grades。保留既有工作樹，未重設、提交或推送其他變更。
- 完整盤點 AGENTS、規格／交接／歷史、Ollama／P1 文件及目前 Vue／Npgsql 程式。發現 evaluation_runs 已綁答案版本但 rubric 必填；004_formative_feedback.sql 以最小附加遷移允許 rubric 空，新增 purpose、requestor、profile、hash 與索引，沒有假外鍵或平行評閱表。
- 學生逐題先儲存再請 AI；POST 僅接受整份 expectedVersion 及精確 answerRevisionId。伺服器組裝作業、參考資料、題目、配置階段及本人版本，直接 AssessAsync，不含一般對話記憶或其他答案。
- 推論前短交易建立 pending 後釋放鎖，允許同時修改／提交；成功只存嚴格解析的 Assessment，失敗存安全本地化訊息。版本 pointer／本地未存文字變動都會標過期。無／舊／失敗回饋只有提交確認，不會阻擋提交快照或人工評分。
- 平台 Student 角色、有效課程 student 及作答所有權共同限制；教授／助教無權讀取私人形成性端點。學生沒有 requestInspection、raw response 或 thinking。獨立入口的 memory、三種 profile 及 staff request／HTTP status／安全化原始 JSON 檢視保持原樣。
- 只適用首次正式提交前；P1 沒有私人提交後修訂草稿，本次不暗中改變。題目未設階段時停用，整份人工規準不套成單題正式計分。參考欄位仍是混合的作業說明與案例資料，教學指示本身不是案例證據。
- 資料保留：只存 parsed findings、練習 score、身份／版本／模型／抽樣／hash／時間與狀態；不存 raw model output、thinking、完整 payload 或端點。沒有新增自動清除／背景恢復工作；崩潰留下 pending 可重試且不阻擋提交。
- 實際測試：dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj（隔離 OutputPath／UseAppHost=false；程序環境 FORMATIVE_TEST_CONNECTION 啟用真實 PostgreSQL）108 項通過，其中 7 項形成性 DB 測試，不是略過。npm test 18 項通過；npm run build 與 publish 成功。
- Focused loopback synthetic Ollama browser/API 2 項通過（形成性流程及 staff 檢視）；原 P0／P1／入口 browser/API 6 項亦通過。模型全為合成 fixture／fake，沒有向真實模型送出測試，也不宣稱評分品質改善。
- 首輪 DB 測試清理的多命令參數化問題已修正；8 個遺留合成 fixture 課程經核對 email／UUID／成員／無真實資料後清理，後續 DB 測試正常清理。PortalSmoke 更新為先刪 evaluation_runs；本輪 QA 合成紀錄與狀態檔已清理。
- 004 已交易提交，重跑 001–004 均略過。已檢視學生回饋／失敗提示畫面。測試 API 5107 與 fixture 11535 已停止；5097 更新為新發布版本，仍用 Breeze，沒有測試端點配置寫入共用 profile。
- PortalSmoke 建置仍有 NU1900 弱點清單查詢網路警告；發布不含 local secrets 或 QA state。完整交付、限制與重跑方式見 docs/formative-feedback.md。

## 2026-10-28：加入教授可檢視的虛構案例作業

- 使用者接受四階段個案功能分析草案並要求加入系統。先查核資料庫，只有一門既有 LEARN-101（測試課）且尚無作業；核實擁有教授與有效 teacher 成員後，沿用 AssignmentWorkflow／規準服務建立。
- 作業「從案例證據分析個案功能與適應」ID c7b059d4-40bb-4a9d-861f-48ee866a4255，保留為 draft，沒有發布、截止日期、學生答案、AI 評閱或正式成績。
- 四題對應 premorbid、illnessCourse、functionalAssessment、psychosocial。人工規準四項等權重，各有四級描述，作業滿分 100，正式提交後預設鎖定；教授發布前可調整。
- 虛構案例、題目與規準保存於 docs/examples/clinical-case-assignment.json，不寫入系統提示或測試答案鍵。此為使用者需要的實際平台內容，不是 QA 暫存資料，測試清理不得刪除。
- 寫入後重新讀取並核對狀態、完整案例、題數、階段及規準關聯；再次執行得到 already-exists，沒有重複建立或覆寫。沒有新遷移、應用程式修改或模型呼叫；本次未重跑軟體測試。

## 2026-10-29：教師與助教的完整學生體驗模式

- 使用者要求教師／助教也能從學生入口操作，並明確選擇以自己身分完整儲存、AI 回饋與提交，但不計正式學生紀錄。
- 新增 request-scoped LearnerExperience 與 X-Portal-View: student；後端驗證已登入真實 Professor／TeachingAssistant，仍檢查有效課程資格，沒有更改 Cookie 角色、actor ID 或課程名單。真正學生或匿名偽造 header 被拒絕。
- 005_student_experience.sql 已交易提交，新增 submissions.is_practice、個人作答唯一鍵 namespace 與約束／索引；既有紀錄保留 false。正式名單、計數、Review 及人工評分排除 practice；實際 snapshot 與 eval 仍沿用原表，避免虛構學生帳號。
- 教師／助教學生模式各自保存本人草稿、答案版本、形成性回饋與不可改寫提交；其他教師及真學生無權讀取。只見已發布作業，沿用截止／關閉／封存政策，沒有重設練習或越過期限功能。
- Vue 頁首切換／返回按鈕與明確提示，依帳號本機保存偏好；切換經原本離頁 guard。學生模式隱藏並在伺服器拒絕教學管理功能，回到教學視角恢復原功能。
- 一般 AI 對話、摘要與設定用獨立 practice scope；學生模式不擷取／回傳 staff 原始請求／HTTP／JSON 診斷。正常教學模式及正式學生的既有行為保持。
- 驗證：後端 115 項通過（FORMATIVE_TEST_CONNECTION 啟用真實 PostgreSQL，未略過），前端 21 項通過；Vite production build、dotnet publish 成功。Focused synthetic browser/API 3 項通過，P0／P1／入口 6 項通過；學生視角另加助教提交與手機深色寬度檢查後再次通過，檢視桌面／手機截圖。
- 本輪環境沒有 npm，使用既有 Node 絕對路徑直接執行 vitest.mjs、vite.js 及 Playwright cli.js；未安裝／改寫全域環境，沒有向真實模型送測。完整命令與功能矩陣見 docs/student-experience.md。
- 005 重跑正確略過；合成 QA 與狀態檔已清理，5107／11535 測試程序已停止，5097 更新為新發布版，仍用 Breeze。LEARN-101 使用者建立的案例草稿不屬 QA，保留未發布。
- .ai 規格／交接及 README、形成性／P1／Ollama 文件同步更新。沒有提交或推送 Git。

## 2026-10-29：學生視角改為可看交作業、不可實際提交

- 使用者補充因並非該學生本人，老師／助教學生視角應能看流程與 AI 評閱，但不能實際提交。此要求取代同日先前允許 practice 提交的決策。
- Vue 保留提交按鈕但停用並說明；Save handler 另擋，後端 AssignmentWorkflow 對 Practice + Submit 回傳 403。自己的草稿與 AI 回饋保留；真正學生提交與原快照流程不變。既有練習快照不刪除或重開，無新遷移。
- 實測：後端 115 項通過（啟用真實 PostgreSQL）、前端 22 項通過，Vite build／publish 成功。Focused browser/API 2 項通過，分別涵蓋真正學生提交與教師／助教禁止提交、仍可草稿及 AI；全用合成模型，未向真實模型發測試。
- 本輪未重跑先前全部 9 項 browser/API。使用現有 Node CLI，未改裝 npm；QA 已清理，測試程序停止，5097 更新。未提交或推送 Git。

## 2026-10-29：計畫進度盤點

- 依使用者要求整理 docs/progress-2026-10-29.md，明確區分已實作功能、測試證據、待教授確認、未實作與里程碑。
- 核對目前程式及最新學生視角禁止提交政策；唯讀資料庫確認 001–005 已套用、LEARN-101 的四題示範仍為 draft，目前無正式學生提交及留存 evaluation_runs。
- 報告引用實際歷史驗證：最新 115 後端、22 前端及 focused 2 項；前輪 3+6 瀏覽器結果不冒稱最新全部重跑。AI 合成測試不能代表模型評分準確；仍待教授與真實課堂驗收。
- 本次僅文件與唯讀盤點，不修改應用、帳號、作業、成績或 schema，未重跑測試、未呼叫模型、未提交／推送 Git。

## 2026-10-29：作業題型、課程資源、小組、問答與獨立考試

- 使用者提出七項調整並確認：作業全部停用 AI、保留獨立 AI 入口；是非／單選／多選存標準答案且保留原申論 textarea；課程資源與下載計數；帳戶頁登出；教學端分配小組；提問預設私人、由教師／助教決定公開；獨立考試管理及成績／學號排序。取代先前作業形成性回饋與只規劃分組的現行效力，保留歷史。
- 新增 006 附加遷移，既有題目 essay；不更改 001–005，不刪原內容。API 與 Vue 加入四題型驗證、管理端私密答案鍵、課程檔案（20 MB）與原子下載計數、沿用分組資料表、學生提問／教學答覆與可見性、獨立考試草稿版本／時間／一次提交／人工成績及排序。教授可維護唯一選填學號，不假造既有學號。
- FormativeFeedbackController GET／POST 全部 403，作業頁移除 AI 元件與確認提示；舊回饋保留。獨立 AI 模組／profile／提示未改，沒有模型推論。帳戶頁沿用原 signOut 清除身份與 CSRF，再回登入頁切換真人帳號。
- 考試固定滿分 100、人工儲存立即給學生本人看，不自動對答案計分，不套用作業規準／修訂／發布成績政策；小組只分配名單不共交作業。公開提問包含姓名；計數是授權下載請求，非獨立人數。界線均寫入 docs/course-tools.md 與規格。
- 實測後端 125、前端 25 通過；PostgreSQL 測試啟用，0 略過。Vite build／publish 成功。最終 5097 focused browser/API 2 項通過，既有 P0／P1 browser/API 4 項在 5107 通過。桌面／手機截圖已檢視。未重跑獨立 AI 瀏覽器全套或模型品質驗收。
- 過程的 sandbox testhost 連線逾時改以可連線環境 vstest 成功；舊 apphost 鎖定改隔離輸出；登入 429 等待恢復後重跑，題型選單補 aria-label 後 UI 通過。這些失敗不算成功數，不放寬保護。
- 006 套用與重跑略過均成功。5097 更新至本次發布，沿用 .codex-build/p0-publish 與環境提供設定；未更改使用者開發程序。QA helper 新增資料清理與非 QA 記錄拒絕保護；合成帳號／課程／答案／資源／提問／考試已清理，state 移除，5107 停止。保留真實課程／未發布示範作業。
- 同步更新 .ai/agents.md、elearning.md、history.md 與原形成性／學生體驗文件政策註記；文件變更亦納入本紀錄。未提交或推送 Git。

## 2026-10-29：課程五入口與線下加權評分管理

- 使用者要求功能結構為課程 → 教學資源／講義、同學、作業管理 → 提問公開控制、考試管理 → 排行榜（名次／學號）、評分管理（線下作業／小考／期中等僅登分與平均）；並明確補充每項需要成績權重。依此調整現有應用，未僅整理文字架構。
- 課程改 query section 五入口，可直接連結及重新整理；預設資源。原小組歸入同學並新增受課程授權保護的學生名單（無郵件／成績）；作業內新增提問導覽，考試有獨立排行榜表格與名次／學號排序，保留原教師／助教排行榜權限。
- 007 附加遷移新增 course_grade_items／course_grade_scores。線下項目有類型、滿分與相對權重；個人按已登錄項目換算百分制加權平均，空白不計、0 分計入；全班平均取已有成績的有效學生個人平均再平均。完整 decimal 計算後以兩位小數四捨五入顯示；不混入線上作業／考試，無 AI／題目／學生作答。
- API 後端驗證有效課程角色、有效學生、分數範圍、版本衝突與封存唯讀；修改滿分不得低於已存分數。學生只看本人原始得分及匿名統計，staff practice 不讀真學生個別分數也不寫。清除保留空值 tombstone 與遞增版本，避免舊分頁重新覆寫。
- 前端逐人儲存保留其他未存輸入，切換項目／功能與離頁提醒。初次瀏覽器發現 Object.hasOwn 對新增草稿 key 的反應性不足，改可追蹤 key 檢查後通過；每筆草稿另保留原始 expectedVersion，實測他人先修改、刷新其他列後仍拒絕過期覆寫。
- 實際驗證後端 135（含已啟用 PostgreSQL，0 略過）、前端 25、最終 5097 focused browser/API 2 項通過，原作業／P1 browser/API 4 項在 5107 通過。Vite build、publish 成功，教師桌面／教師與學生手機已檢視。未呼叫模型，未重跑獨立 AI 完整瀏覽器或模型品質驗收。
- 007 已交易套用並驗證 001–007 重跑略過。5097 更新、原內容根目錄與環境憑證方式保留；新增 QA 清理順序與非 QA 作者／學生拒絕保護，合成帳號／課程／成績與 state 已清理，5107 停止。真實內容保留，未提交／推送 Git。
- 同步更新規格、交接、歷史與 docs/gradebook.md、course-tools.md；文件異動亦記於本條。未進行教授／真實班級驗收，不將團隊計算方式描述為教授核定政策。

## 2026-10-29：S／T／A 案例學習站台重構

- 使用者要求 S1 登入、S2 基本資料、S3 三區四階段作答與 S3a 逾時／重試；T1 學生清單、T2 個別歷程、T3 全班統計、T4 匯出；A1–A6 管理首頁、帳號、案例、標準答案／重點、回饋模板、參數／稽核。確認取代原主導覽、舊資料保留；目前所有教授兼任管理者；只文字 AI 回饋不給分，教師只看所屬課程正式提交與對應回饋，私稿維持私人。
- 008 新增獨立案例／素材提示與重點版本、私人答案版本、回饋／模板、基本資料與參數。原作業 AI API 仍 403，舊獨立 AI／課程長清單 UI 不再主導覽。原示範與真實資料未轉公開或刪除。
- 新 FeedbackAsync 有文字 schema 與嚴格 parser，無 score／thinking／raw response；沿用三 profile 的合併與 sampling 規則，不改 Configuration/Ollama。回饋只綁本人已存階段與原案例版本，不持有作答鎖等待模型；失敗不阻擋正式提交。模板／案例／答案版本可追溯，新案例不覆寫進行中原版本。
- T2／T4 後端只回正式各階段最終 revision 與對應回饋，不帶私人初稿／原始標準答案；統計只算正式、不做能力分數。CSV 有公式開頭及引號保護。A3／A4 新版本草稿與發布分開；A5 版本化風格；A6 啟停、逾時（仍受部署 timeout 上限）、次數及安全稽核。
- 補上回饋刷新只更新狀態、不重綁編輯版本與案例，使其他分頁更新時仍 409；OwnContext 綁原 attempt／案例，practice 不冒用也不提交。超過 310 秒的 pending 可恢復重試。
- 實際後端 147 通過（啟用 PostgreSQL、0 略過），前端新增文字元件後 28 通過。三 profile 文字封包、嚴格契約與 CSV 單元測試皆通過；新 S／T／A browser/API 2 項用 loopback synthetic 模型，涵蓋逾時／重試、正式提交、所有管理頁的維護及跨角色隔離。未做真實模型品質／教授驗收。
- 測試重跑時修正登入後等待跳頁的競態，並讓合成案例／逾時標記每次獨立，未改登入限流。舊 UI suites 保留歷史，不冒稱適用新路徑；Playwright 主設定只跑 studio*.spec.js。
- 008 套用與重跑略過成功。主站 5097 已更新，原內容根目錄與 Breeze 保留；後續使用者在同輪補充測驗／PDF 定位，最終清理、驗證與交付續見下一條。文件以 docs/case-studio.md、規格第十四節及目前 agents 頂部為準，保留舊決策時間脈絡。

## 2026-10-29：命題作答改定位測驗、PDF 作業與加權成績連動

- 使用者補充：原線上作業命題／作答是線上／課後測驗；作業是繳交 PDF 報告讓老師閱讀給分，均納入先前測驗／作業成績管理。保留 S／T／A 案例學習，補上測驗／PDF／成績入口；此要求取代先前完全不合併線上評量的 gradebook 現行政策。
- 009 新增 PDF 作業／提交與 grade item 的真實來源外鍵／唯一索引。測驗沿用申論／是非／單選／多選、提交版本與人工成績草稿／發布；新測驗一次提交、不做 AI 或客觀題自動計分。新建來源評量與 grade item 同交易，舊未連動資料不自動發布或匯入。
- 測驗成績發布才同交易同步 gradebook；PDF 教師閱讀後儲存分數同交易同步。更正更新原列、不重複計項，連動項目在成績管理只改權重，不手動覆寫來源分數。原線下小考／期中等可手動登分，平均公式及空白／0 分規則不變。
- PDF 限單份 20 MB，副檔名／檔頭檢查、bytea 儲存、附件下載與 nosniff，學生只能讀本人、教師／助教限所屬課程；繳交鎖定、伺服器期限與評分版本保護。逐人給分保留其他未存輸入與原版本，離頁取消保留編輯。PDF 與測驗均無 AI 評分。
- 實測學生測驗作答、評分草稿不計分／發布才連動、PDF 上傳／壞檔／重複／截止拒絕、同學隔離與老師下載位元組、人工給分更正、權重修改、不重複計分與多人未存編輯。10/20 權重 30 加 80/100 權重 70 得 71，已由真實 API／DB 驗證。
- 最終後端 147、前端 28 通過，PostgreSQL 測試實際啟用且 0 略過；Vite build／publish 成功。現行站台全 4 項 browser/API 在 5107 通過（案例 AI 全用 synthetic），PDF 多人未存回歸另 focused 通過；最終 5097 的測驗／PDF連動與新導覽 focused 2 項通過，未觸發真實 AI，並檢查未殘留 inspection-test 模型。已檢視教師桌面與學生手機。
- 009 交易套用，001–009 重跑略過。QA helper 加入 PDF／來源成績清理順序及非 QA 作者／學生／評閱者拒絕保護；合成帳號、課程、PDF、測驗／案例作答、回饋、模板／成績與 state 已清理，設定值回復測試前；5107／11535 停止，5097 留供試用。真實資料、原內容根目錄與模型 profile 保留。
- 同步新建 docs/case-studio.md、learning-assessments.md，更新 .ai 規格／交接／歷史、README 與原 gradebook／課程工具／形成性／Ollama 文件的現行政策註記。未提交或推送 Git；沒有真實班級／教授驗收、壓力測試或模型內容校準主張。

## 2026-10-29：恢復課程管理並集中課程關聯

- 使用者要求課程管理加回，資源、學員與相關測驗都連結課程；本次優先於先前隱藏原課程導覽的決策，但保留新 S／T／A 與測驗／PDF 作業定位。
- 恢復 /courses 與課程工作區，教授建立課程，資源／講義、學員／小組、測驗與 PDF、成績、案例集中於課程。嵌入評量頁固定 courseId；原捷徑與測驗／報告／案例／歷程補回所屬課程連結。A3 從課程進入時預選／篩選本課。
- 沿用既有 FK 與授權，不新增遷移或搬移舊資料。CourseSummary 新增實際資源／有效學生／線上測驗／PDF 數與擁有者旗標；學生／practice 不數草稿。完整名單讀取維持教師／助教，加入／角色更新只給擁有教授，學生無郵件或管理入口。
- 原加權成績、來源連動、PDF 私密與各模型設定保持；補強成績編輯在任一課程頁籤／課程切換的離頁保護。手機 inline 卡片斷裂改 block 後重檢；測試使用唯一課名修正重跑時舊 QA 同名選取競態。
- 實測後端 147（含真實啟用的 PostgreSQL，0 略過）、前端 28 通過；Vite build／publish 成功。新課程 browser/API 及既有測驗／PDF／成績、導覽回歸共 3 項最終 5097 通過，含雙課隔離、草稿計數、資源下載、課程內評量建立、A3 預選、案例往返、角色限制與頁籤取消離頁。檢視教師桌面、學生手機。
- 本輪沒有模型推論，未重跑完整 S3 合成模型套件或模型品質驗收，先前結果保留原時間範圍。合成 QA 與 state 已依所有權核對清理，5107 停止，5097 更新且保留原 p0-publish 內容根目錄、真實資料與 Breeze；未提交／推送 Git。
- 新建 docs/course-hub.md，同步更新規格／交接／歷史與 README、案例／評量／課程工具文件的現行政策註記；文件修改亦記於本條。未新增完整課程生命週期或名單匯入承諾。

## 2026-10-29：既有課程更名為個案分析課程

- 使用者因目前沒有改名介面，要求將「測試課」更名為「個案分析課程」。查詢確認唯一目標為 LEARN-101、115上，課程 ID 897f8770-8a65-49d7-9cac-904eb00dbe53。
- 以交易鎖定目標、核對原名稱後僅更新 courses.title；留下 actor 為 NULL 的系統維護 course.renamed 稽核，記錄原／新名稱及使用者要求維護來源，不冒用教授身分。
- 提交後重讀確認新名稱；交易內比較除 title 以外的完整課程欄位及學員、命題作業、資源、PDF 作業、案例、成績項目筆數均一致。原 draft 狀態保留，無新增課程、發布或資料搬移。
- 使用忽略目錄 .codex-build 中的一次性 Npgsql 工具，未變更產品程式或結構，無須重建或重啟站台；未重跑功能測試。同步更新 agents 與 elearning 的現行名稱說明，歷史舊名稱保留原時間脈絡。

## 2026-10-30：課程分班、同班小組與資源範圍

- 使用者要求同課程不同時間分班、小組限定同班，資源可限本班或全課通用。新增 010_course_sections.sql，課程學生／小組／資源加 section_id 與課程複合外鍵；未移動或推斷真實學生班別，既有資源共用，舊小組未分班保留。
- 新增班別列出／建立／編輯、時間說明與學生分配 API／介面。每人每課最多一班與一個有效小組，班內小組可同名但同班唯一；跨班、跨課成員或班別拒絕。調班／取消分班結束原小組關係，歷史不刪除；非學生角色變更也釋放班別與小組。沿用課程列鎖，班別更新留稽核。
- 資源上傳與後續範圍編輯可共用或指定班。資源列表、下載與課程卡片計數都檢查班別，拒絕下載不累計次數；學生練習仍無管理權且只看共用。評量、PDF、案例、加權成績保持原課程與個別提交流程。
- 010 交易套用、001–010 重跑略過。後端 147 通過（DB 啟用、0 略過）、前端 28，production build／publish 通過。既有 Visual Studio 程序鎖住預設 bin，改隔離輸出完成測試，未停止使用者開發程序。初次 CLI 路徑／沙箱連線失敗已改正，最終 5097 四項 browser/API 全通過，涵蓋分班隔離、調班、資源範圍、課程工作區與評量成績／導覽回歸。檢視教師與學生手機畫面，沒有模型推論。
- 最終預覽 PID 32960（執行前仍須重新核對），5097 沿用 p0-publish 與本機設定；5107 測試服務已停止。QA helper 加入班別清理順序，合成帳號／課程／資料／state 全清理，真實課程及資料保留。未提交或推送 Git。
- 新增 docs/course-sections.md，更新 elearning／agents 與課程工作區文件；本輪未新增班別刪除、匯入、依班派題或成績篩選，未做真實班級驗收。

## 2026-10-30：帳號學號唯讀與平台角色編輯

- 使用者要求學員管理學號不再可編輯、空設定顯示「(空)」，並可自行將既有帳號調整為助教／學生。本輪提供功能，未直接修改真實帳號或課程角色。
- MembersView 清單改唯讀學號，加入角色選單與明確儲存；後端教授限定 PUT /api/accounts/{id}/role，expectedRole 衝突檢查、交易／advisory lock、變更前後角色稽核、有效教授與自行降權保護。既有 Cookie 驗證使角色更新後須重新登入。無 schema 變更。
- 實測 dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/account-roles-verified/ --verbosity quiet：148 通過、0 略過，FORMATIVE_TEST_CONNECTION 啟用真實 PostgreSQL、僅合成帳號並清理。首次沙箱內 DB 測試無進展已取消，改具網路權限後通過。
- 於 ClientApp 使用既有 Node 執行 node_modules/vitest/vitest.mjs run：30 通過；node_modules/vite/bin/vite.js build 成功。dotnet publish --no-restore -p:SkipFrontendBuild=true -p:UseAppHost=false 成功。5097 更新並保留原內容根目錄；未執行瀏覽器或真實模型測試。
- 同步規格與交接，保留既有未提交工作；未提交／推送 Git。

## 2026-10-30：匯入使用者提供的 11 位假學生

- 只取中文姓名與 E2023001–E2023011 作學號；忽略職稱、部門、主管、員工旗標與原始時間欄。使用現有 app_users／portal_credentials 建立有效 Student，測試 Email 使用學號小寫加 @students.example.invalid，獨立隨機密碼經既有 PasswordHasher 雜湊，本機登入交接檔置 Git 忽略目錄，不寫文件。
- 一次性 Npgsql 工具使用整批交易與既有 advisory lock，遇學號／Email 衝突整批拒絕，不覆寫既有帳號；系統維護 audit actor NULL，不冒用教授。未增加課程、班別、小組、作答或成績。
- 實際執行：初次缺少一次性專案 restore 資產未執行資料寫入；還原後匯入 11、跳過 0，提交後查核 11 個有效 Student。再次執行新增 0、跳過 11，未重設密碼；建立時驗證密碼雜湊可核對。此為使用者要求保留的展示資料，不屬自動清理 QA。
- 無程式行為／schema 修改，不重跑軟體測試、不重啟網站；保留既有未提交工作。同步交接及歷程，未提交或推送 Git。

## 2026-10-30：假學生登入 Email 後綴調整

- 依使用者要求，僅指定 11 位 E2023001–E2023011 假學生登入 Email 改為學號小寫加 @nsysu.edu.tw，作測試識別；未建立或寄信至實際信箱。
- 交易鎖定帳號、核對原 Email 與 Student 角色、檢查衝突，同步 app_users.email 與 portal_credentials.normalized_email 並留稽核。提交後查核 11 筆一致；本機 Git 忽略登入交接檔同步更新，密碼未改。
- 未改程式／schema、未重啟或重跑軟體測試，未提交／推送 Git。交接現行後綴同步，原匯入紀錄保留歷史。

## 2026-10-30：課程圖片縮圖與 PDF 報告預覽

- 依要求加入課程圖片縮圖／點開大圖與 PDF 頁內閱讀，PDF 報告也提供預覽；使用原生 PDF，不新增上傳轉檔管線。FilePreviewPolicy 僅接受 PNG／JPEG／GIF／WebP／PDF 的副檔名與檔頭一致，HTML／SVG 保留下載。
- 課程 GET resources/{id}/preview 沿用班別／有效成員／practice 授權，且不更新 download_count。資源列表讀 16-byte header 提供 previewType。報告 preview 共用原下載授權查詢，新增 report.previewed 稽核，不開放其他學生。API no-store／nosniff，Vue 用帶身分與 view header 的 fetch 取得 Blob，切換／卸載釋放 object URL、忽略過期回應；無公共網址、無 schema 遷移。
- 實測 dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/file-preview-tests/ --verbosity quiet：157 通過、0 略過（FORMATIVE_TEST_CONNECTION 啟用）。ClientApp 既有 Node 執行 vitest.mjs run：33 通過，vite.js build 成功。dotnet publish --no-restore -p:SkipFrontendBuild=true -p:UseAppHost=false 成功。
- focused studio-files.spec.js Chrome／真實 API 1 項於 5107 及最終 5097 各通過，使用合成圖片／完整單頁 PDF；驗證圖片 naturalWidth、PDF 正確 bytes／MIME、no-store、不計下載、跨班／非成員／practice／報告本人隔離，並檢查手機無水平溢位。已檢視桌面截圖，Chrome 原生閱讀器實際顯示 Synthetic PDF preview。第一次測試檔路徑重複 ClientApp 而失敗，修正後通過；非成功結果未計入。
- 合成帳號／課程／資源／報告及 state 透過 scoped helper 清理，5107 停止；5097 更新、使用者資料與原內容根目錄保留。未呼叫模型，未重跑全套 browser/API。文件同步規格、交接與 docs/file-previews.md；未提交／推送 Git。

## 2026-10-30：縮窄成員角色選單與藍色儲存按鈕

- 依使用者要求，MembersView 角色選單固定 110px，與主要藍色儲存按鈕並排，保留原 disabled／儲存行為。
- Vite build 成功，靜態資源複製到現行 5097 發布目錄，未重啟。初次從根目錄使用不支援的 --root 參數失敗，改 ClientApp 工作目錄正常完成。樣式調整未新增測試、未重跑後端或瀏覽器。同步規格與交接；未提交／推送 Git。

## 2026-10-30：學生名單直接移動班別

- 使用者反映班別整份名單難維護；新增逐人選擇班別／未分班與藍色儲存，班別名稱／時間表單不再提交 Members，因此不覆寫全班名單。舊明確 Members API 保留相容；提供重新載入清除未存選擇。
- 新 PUT /api/courses/{course}/classmates/{student}/section：限定有效課程教師／助教、拒絕 practice／封存，課程交易鎖、同課有效學生與班別檢查、必要 expectedSectionId 原班別核對與 409、稽核。只移目標學生，退出原有效小組保留歷史，不改其他學生、作答或成績；無遷移。
- 實際 dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/student-move-tests/ --verbosity quiet：157 通過、0 略過（DB 啟用）；ClientApp Node vitest.mjs run：33 通過、vite.js build 成功。dotnet publish 與 PortalSmoke build 成功。
- 擴充 studio-sections.spec.js，真實 Chrome／API 使用合成資料驗證逐人 UI 移動、同學班別保持、小組退出、過期來源班別 409、跨課班別 400、學生／practice 403、時間更新保留名單、助教取消分班。5107 與最終 5097 各 1 項通過；既有分班資源隔離亦同測試通過。未呼叫模型、未重跑其他 browser/API。
- scoped QA／state 已清理、5107 停止，5097 已更新並保留原內容根目錄／真實資料；同步規格、交接及 docs/course-sections.md。未提交／推送 Git。

## 2026-10-30：班別垃圾桶與影響範圍確認

- 使用者要求刪除空班別，並確認小組刪除與學生移出班別。CourseTools 新增 Trash2 與明確可及名稱；先讀刪除影響範圍，再原生 confirm 顯示學生數、小組名稱及關係紀錄刪除，不刪學生帳號／課程資格／作答／成績。
- 新 GET sections/{id}/deletion 與 DELETE sections/{id}：有效教學權限、封存／practice 拒絕，課程及班別鎖、學生／小組／關係／資源狀態 hash 綁確認，變更 409。刪除學生班別關聯與班內小組，保留其餘資料、留下計數稽核。專用資源未移轉或小組有任何作業紀錄拒絕，FK 競態轉 409；不自動改共用。無遷移。
- 實際後端 dotnet test（隔離 section-delete-tests OutputPath、FORMATIVE_TEST_CONNECTION 啟用 PostgreSQL）157 通過、0 略過；ClientApp Node vitest.mjs run 33 通過，vite.js build／dotnet publish 成功。
- studio-sections.spec.js 擴充取消／確認、空班助教刪除、學生改未分班、小組刪除、專用資源保護、過期確認 token、學生／practice 拒絕；5107 及最終 5097 各 1 項通過。首輪 dialog handler 提早重綁競態已以等待按鈕恢復修正，未放寬產品限制。未重跑其他 browser/API，也未呼叫模型。
- QA 合成帳號／課程／資料／state 已 scoped 清理，5107 停止、5097 更新，真實資料保留。同步規格、交接與分班文件；未提交／推送 Git。

## 2026-10-30：開放本人學生體驗提交與獨立練習成績

- 使用者要求自己切學生視角也可提交作業／測驗，並查看自己成績；明確選擇切回教學視角、從獨立本人練習紀錄人工評分，再回學生視角查看。取代 10/29 禁止 practice 提交政策，保留舊決策時間脈絡。
- AssignmentWorkflow／Vue 開放既有 practice 提交，沿用精確版本、不可改寫快照及截止等政策。StudioWorkflow／StudentCaseView 開放本人案例 practice 提交，仍排除教學歷程／統計，不新增案例成績，也未改模型 profile 或提示。
- 011_practice_reports.sql 新增 report_submissions.is_practice default false、唯一鍵含模式；PDF 提交、清單狀態、讀取／下載／預覽皆依 namespace，正式 grade endpoint 只處理非 practice。原帳號／內容／成績不搬移。011 交易提交，重跑 001–011 略過。
- 新 PracticeAssessmentsController 的課程 practice GET、quiz／report grade PUT、本人 practice PDF preview GET；均實際核對平台 staff 與有效 course teacher／ta，actor 只取身份、不接受指定學生；教學模式才可評分，封存拒寫。所有查詢只綁本人 is_practice。測驗 grades 綁快照與前 grade ID 樂觀衝突、PDF version 衝突；範圍／精度驗證，不呼叫正式 GradeSync。沒有將私稿／他人資料開放給 staff。
- 課程成績頁 PracticeRecords 教學模式可檢閱本人作答／PDF 並人工評分，學生模式只讀得分／評語與練習加權平均。多列未存草稿保留原評分版本，離頁／重整提醒。正式 GradebookPanel 在練習 UI 不顯示，正常學生及教學正式成績流程保留。
- 實測 dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/practice-submit-tests/ --verbosity quiet：157 通過、0 略過，PostgreSQL 明確啟用。原拒絕練習提交的 DB 回歸已改驗證成功快照且正式名單不含。ClientApp Node vitest.mjs run 35 通過，Vite build／dotnet publish 成功；首輪前端舊「禁止提交」預期已依新政策修正後重跑通過。
- focused studio-practice.spec.js 與原 studio-assessments.spec.js 在 5107 共 2 通過；補強教學 UI 人工儲存與案例提交／統計再 focused 1 通過，最終 5097 完整這 2 項通過。驗證本人／其他 TA 隔離、學生／practice 拒絕評分、分數與版本錯誤、10/20 權重30及80/100權重70得71、練習不寫正式成績、實際 TA 視角測驗／PDF 提交、真正學生原發布／評分與連動流程。無模型請求或品質主張，未重跑其餘 browser/API。
- QA 合成帳號／課程／練習／正式作答與 state 已 scoped 清理，5107 停止，5097 保留原內容根目錄更新。本輪無真實學生提交或評分。同步規格、交接、學生體驗／評量文件與 README；未提交／推送 Git。

## 2026-10-30：測驗客觀題全對得分與申論題人工合計

- 使用者確認是非／單選／多選電腦批改，多選完全吻合才得分，只有申論由教師評分；混合測驗待申論完成才完整評完。取代先前現行測驗全部人工評分。
- 新 QuizGrading 以伺服器答案鍵和提交快照計算，逐題明確配分或剩餘均分，精度與總分驗證；多選忽略順序但漏／多／錯／未答 0，非法索引／重複選項仍拒絕。客觀題可留白提交得 0，申論仍須填答；一次提交、期限、封存、版本快照保持。
- 012 交易套用並重跑略過，新增 quiz_grading FK 到提交快照、grades.essay_scores；grader 可 NULL 表示自動評分。CaptureSnapshot 同交易保存判定，純客觀產生系統成績；正式不自動公開或寫正式成績簿，教師發布後才連動，練習自動完整分數立即可見。混合題由教師評所有申論，伺服器驗證範圍、總分與原 grade ID，不允許修改客觀題。單申論舊 API 可用總分相容，仍扣除固定客觀分並驗證申論上限。
- TeachingPanel 顯示客觀題已批改、待評申論、各題正誤／配分與申論欄；純客觀只有發布按鈕。新 quiz-grading GET 沿用 snapshot ownership／practice namespace，學生發布前遮蔽正誤與自動分數，不回答案鍵。PracticeRecords 同規則評本人申論，不同步正式 gradebook。出題器加入選填配分，原一般作業／規準／PDF／案例政策保留；舊人工提交不追溯重算。
- 實際 dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/quiz-auto-tests-final/ --verbosity quiet：167 通過、0 略過，FORMATIVE_TEST_CONNECTION 啟用 PostgreSQL。新增 10 項全對得分／均分與餘數／申論邊界單元測試，調整未答客觀題舊拒絕預期。ClientApp Node vitest.mjs run 35 通過，Vite build／dotnet publish 成功。
- loopback API 5107 的 studio-autograde、studio-practice、studio-assessments 共 3 通過；最終 5097 再驗這 3 項皆通過，新增純客觀 UI 不顯示人工分數且可發布、教師 UI 申論 60 加客觀 30 得 90、學生發布前隱藏／發布後可見、是非對單選錯多選順序／漏選／多錯項、練習自動 50 分、正式成績連動、既有 PDF／練習回歸。無真實學生／模型請求，不宣稱模型評分改善；未重跑其他 browser/API。
- QA helper 清理 quiz_grading（FK cascade 亦保留），合成帳號／課程／成績／state 已 scoped 清理；5107 停止，5097 保留原內容根目錄更新。001–012 重跑略過，無既有人工成績改寫。同步規格、交接、README／評量／練習文件與 docs/quiz-autograding.md；未提交／推送 Git。

## 2026-10-30：教師錯誤對照、即時計分與確認正式成績

- 使用者要求教師打開測驗看到學生錯在哪、即時計分，教師確認後寫入正式 DB。以既有正式成績簿／已發布成績作正式界線，作答、客觀判定、草稿仍持久化供恢復，不建立第二份 DB。
- 新 QuizAnswerReview.vue 將選項索引轉為可讀勾選，文字標示誤選／漏選／選對，色彩只輔助；學生 showKey=false 不呈現標準答案。TeachingPanel 即時總分／待評小計與統一確認按鈕，確認最新分數時必要先存新 grade，再原發布交易同步成績簿；保留另存草稿。PracticeRecords 同步可讀對照與練習暫算，後端僅教學模式本人 practice 查詢給答案鍵實值。
- 回歸抓到 essays 直接參照已載入 grade.essayScores，修改 60→65 污染原 grade，會誤判沒修改並發布舊 90 分；改複製原分項後修正。新增 TeachingPanel 單元驗證最新 95 分會存新 grade 再發布、取消完全不 POST；瀏覽器重現並驗證修復。
- 實際 dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/teacher-review-tests/ --verbosity quiet：167 通過、0 略過，PostgreSQL 啟用。ClientApp Node vitest.mjs run 最終 40 通過（新增 3 項答案對照及 2 項確認回歸）；Vite build 與 dotnet publish 成功。
- 5107 首輪三套 browser/API 中 2 通過／1 抓到舊分問題，不計成功；修正後 autograde／practice／assessments 共 3 通過，最終 5097 再跑同 3 項通過。驗證誤選 2／漏選 1、90→95 即時預覽、取消無正式 95、確認發布最新 95，以及既有真正學生／PDF／練習隔離。未呼叫模型、未重跑其他 browser/API。
- 無遷移，QA/state 已 scoped 清理，5107 停止、5097 更新並保留原內容根目錄與真實資料。同步規格、交接與 quiz-autograding 文件；未提交／推送 Git。

## 2026-10-30：簡化已匯入測試帳號登入

- 使用者要求測試階段不要使用交接 JSON 中複雜隨機密碼。以原始匯入稽核、名單、學號與 Email 核對，只重設該批 11 個假帳號，密碼內容不寫文件。原 Git 忽略交接檔已同步更新。
- 首次嚴格 Student 條件發現一個假帳號已被改為 TeachingAssistant，交易回滾、無更動；核實後保留該角色，依這批測試帳號範圍重設。其他既有帳號與所有角色／課程／作答保留。
- 採現有 PasswordHasher PBKDF2 210000 次雜湊，重設失敗計數與鎖定；不存 DB 明文，不放寬正式建立／修改密碼規則。交易提交後以 PortalAccountStore.AuthenticateAsync 逐一驗證，11 個皆成功。
- 本次帳號資料維護無產品程式／schema 變更，無須重啟，未重跑全套功能測試或模型推論；同步交接與歷史，未提交／推送 Git。

## 2026-10-30：匯入臨床心理學基礎試卷與配分組成

- 使用者提供 GPT 產生的完整測驗，要求鍵入系統並考慮老師日後設計100分組成。保存 docs/examples/clinical-psychology-basics-quiz.json 為教學草案，逐字保留題意、客觀答案、案例與申論五段評分參考；不作模型提示／答案校準資料，無學生真實作答。
- 查核唯一 LEARN-101 個案分析課程及有效擁有教授／teacher後，以單一交易建立 quiz draft、13題、grade item 真實來源 FK。ID f99b5828-640f-4eb7-bb2a-9b1ae5204d4a；單選25、多選15、是非20、申論40，滿分100、無期限、課程權重1。grade item 依現有 NOT NULL 建立者欄關聯課程擁有者，quiz.imported actor NULL、source user_requested_clinical_basics_quiz 記錄系統代建，不建立登入或發布。重跑確認 already-imported，不覆寫或重複。此非 QA，必須保留。
- 013_question_grading_guidance.sql 加教師參考欄；AssignmentWorkflow 寫入、校驗並只在教學角色 Load 回傳，學生 null；practice 查詢同樣僅教學模式提供。出題器／TeachingPanel／PracticeRecords 支援參考，不將40分五區間誤套4級規準或交LLM批改。
- 新 QuizScoringPlan／quizScoringPlan 顯示題型、題數、每題配分、小計、自動／人工總計，與後端均分／尾差規則一致；出題總分不符 UI停用保存，後端驗證保留。閱讀頁亦顯示，明確分開試卷配分與課程成績權重；同步修正評量頁舊「全部人工」說明。
- 013 交易套用、001–013重跑略過。dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/quiz-composition-tests/ --verbosity quiet：167通過、0略過，PostgreSQL明確啟用。ClientApp Node vitest.mjs run：43通過（新增3項配分規劃測試），Vite build／dotnet publish成功。
- studio-scoring-plan.spec.js 合成副本驗證13題25／15／20／40、配分40改35時禁止保存、改回40保存／讀回、老師參考可見與學生不可見、客觀全對60且申論待評40。與autograde／practice／assessments在5107共4通過，最終5097再跑同4皆通過。沒有對真實試卷發布／提交，無模型推論，未重跑其他browser/API。
- scoped QA／state已清理、5107停止，5097沿用原內容根目錄更新；真正測驗草稿保留。同步規格／交接／quiz-autograding與README，未提交／推送Git。

## 2026-10-30：課程資源多欄卡片flow

- 使用者要求資源多×多排列。CourseTools 以auto-fill網格、最小260px卡片自動換行，600px以下單欄；保留原DOM順序，檔名斷行、下載按鈕置卡片底部。FilePreview新增expanded-change事件，展開大圖／PDF時卡片跨整列，收合恢復。
- ClientApp既有Node執行vitest.mjs run：43通過；vite.js build成功。靜態資源直接更新現行5097發布目錄，沒有重啟／DB遷移／後端修改，未重跑後端測試。
- studio-files.spec.js最終5097 Chrome/API 1通過，新增桌面實際多欄、預覽卡片全寬及390px單欄斷言，既有資源／報告授權與預覽回歸沿用。已檢視桌面截圖；本輪不主張新增PDF跨瀏覽器支援。合成QA及state經scoped helper清理，真實課程／資源／測驗保留，無模型呼叫。
- 同步產品規格與交接；未提交／推送Git。

## 2026-10-30：PDF 非預覽狀態文件圖示

- 使用者喜歡 PDF 預覽，要求未預覽時顯示文件 glyph。FilePreview 使用既有 Lucide FileText 加 PDF 標籤與可聚焦按鈕，展開時隱藏 glyph、收合恢復；保持按需載入與原預覽／權限／下載流程。
- 更新既有 PDF 元件測試檢查初始／展開／收合圖示狀態；ClientApp Node vitest.mjs run 43通過，vite.js build成功。靜態資源更新5097，未重啟、未改DB／後端、未重跑瀏覽器或後端測試。同步規格／交接，未提交／推送Git。

## 2026-10-30：課程文件名稱與事後修改

- 使用者要求檔案有可自行指定、事後修改的文件名稱。新增上傳選填名稱與資源卡片編輯，保留原始檔名供辨識／下載；空白回原檔名，不重傳／改原bytes。名稱200字，顯示經Vue文字逸出，不視為HTML。
- 014新增course_resources.display_title空字串及title_version=1，既有檔保留。列表回名稱／版本，上傳存名稱；新PUT /api/courses/{course}/resources/{id}/title只限有效課程教學角色，拒practice／封存；課程share鎖、expectedVersion與409、交易稽核，不在稽核複製名稱全文。版本只追名稱，不與下載計數混用。
- CourseTools多列名稱草稿保留各自最初expectedVersion，其他列保存重新載入不洗掉未存名稱；衝突重新載入後可取消重開，離頁／重整提醒。FilePreview與資源flow保留，圖片可及名稱使用顯示名稱。
- 實際dotnet test tests/AiTeachingAssistant.Tests/AiTeachingAssistant.Tests.csproj --no-restore -p:UseAppHost=false -p:OutputPath=D:/AI_TeachingAssistant/.codex-build/resource-title-tests/ --verbosity quiet：167通過、0略過，PostgreSQL啟用。ClientApp Node vitest.mjs run：43通過，vite.js build與dotnet publish成功。
- studio-resource-titles與studio-files：5107首輪學生基本資料前置未完成而導頁，補齊合成profile後共2通過；最終5097同2項皆通過。驗證上傳命名／既有檔案改名／清空回退／長度／跨課／Student與practice拒絕、原bytes與下載檔名不改、多列未存與他人先改409，以及預覽／多欄手機回歸。無模型呼叫，未重跑其他browser/API。
- 014套用且001–014重跑略過，QA/state scoped清理、5107停止，5097沿用原內容根目錄更新，實際內容保留。同步規格、交接及文件預覽文件；未提交／推送Git。


## 2026-11-02：測驗作答改為批改呈現

- 使用者要求 /quizzes 的學生提交顯示評分與作答／正解。AssignmentView 移除重複純文字檢閱；TeachingPanel 在相同版本的每題顯示題目與 QuizAnswerReview 判定／分數。選項清楚標學生作答、誤選、漏選與正確答案，申論只用已存教師評分，不虛構分數。既有發布前遮蔽與教師答案鍵授權不變。
- 切換版本先清空舊判定／申論，切換學生 keyed remount；無 schema、後端、模型、既有學生資料變更。
- ClientApp 以既有 Node 執行 vitest.mjs run：45 通過，包含新增逐題0分與選項標示、未發布隱藏、申論0分測試。未執行後端／瀏覽器／真實模型驗證，未登入或更改使用者指定的真實提交。同步交接／規格／quiz-autograding 文件，未提交或推送。
- Vite build 成功，輸出至 wwwroot/portal；localhost:7173 若為開發執行個體可重新整理讀取新資源。本輪未重啟使用者開發程序。


## 2026-11-02：清除1029測試評量與新增作業內容測驗

- 先唯讀盤點；無1029命名PDF作業，確認使用者選擇永久刪除1029隨堂考試（211294c0-4093-4e03-be2b-a63ab5cf1fd9）與測試題型功能（af489c42-dc7c-4caf-b09a-2b098b7b2818），含相關紀錄；保留主題作業。
- 精確ID＋課程＋標題核對、列鎖、單交易刪除：2測驗、5題、2提交／2快照、6答案與6版本、1提問、1來源成績項目；無grades／quiz_grading／course_grade_scores／evaluation_runs待刪。保留purge稽核，未刪帳號／課程／資源／PDF作業。交易後查詢確認三份主題線上評量與一份PDF作業仍在。
- 新草稿515b76f9-8953-476c-bd3e-a017af0e71ab，10題100分，5單選3多選2是非，依現有課後作業說明編寫；來源docs/examples/homework-comprehension-quiz.json，不取私人學生答案、不做模型提示或專業核定宣稱。原匯入邏輯QuestionPolicy校驗、100分分配校驗及DB讀回題數／總分／draft驗證成功；未發布。
- 維護工具初次NuGet網路解析失敗，改用既有組件；本地受限網路改以授權資料庫連線完成，憑證未輸出。僅內容維護無產品／schema變更；未重跑單元／瀏覽器／模型測試，無遷移或服務重啟。同步規格／交接，未提交推送。

## 2026-11-03：取消班別，改一課程一授課群體（規格與評估）

- 使用者要求修改規格並評估異動，明確取消班級／班別、僅用課程。本次範圍為文件，不推定已授權搬移／刪除真實資料或部署程式。
- 重新讀取 agents／elearning／最新 history，核對 Git 狀態及原 001／010 schema、課程／班別／資源／小組控制器、課程列表與工作區、CourseTools 及相關瀏覽器／QA 引用。程式仍為分班實作；未連線盤點即時 DB，未宣稱目前沒有班別或限定資源。
- 新 docs/course-only-spec.md 定義學員、小組、資源直接屬於課程，一人每課最多一有效組、組名課內唯一；授課群體分開建課，沿用 code＋term_code 唯一性。資源只限本課有效成員，跨課分享另案；上課時間欄與改名 UI 不自動擴成新增需求。測驗／PDF／案例／成績沿用 course_id、既有批改發布及正式／練習隔離。
- 盤點 UI、API、資源列表／預覽／下載／摘要權限、角色變更、小組檢查、section_id／FK／索引退役、測試與 QA 清理。規劃新向前 migration，不改已套用歷史 SQL；頁籤 query.section 不是班別，不應誤刪。
- 遷移前須確認多個真實授課群體、限定資源可見對象、同名組與重複有效組員、時間與所有提交／成績關聯。禁止直接清空 section_id 導致擴權，禁止用刪班 API 代替轉換而刪小組；不自動拆課或搬移提交／成績。既有多班拆課與資源授權映射需另外明確核定。
- 同步更新 elearning／agents、course-hub／course-sections／course-tools 的新決策與待實作標記，保留舊時間脈絡。僅文件核對，未改產品程式／設定／SQL、未執行 migration／測試／服務重啟／模型推論，未提交或推送 Git。

## 2026-11-03：明確取消跨課程資源共用（規格補充）

- 使用者指定「取消跨課程共用資源，每個課程都是獨立的」。取代本日先前將跨課分享列為另案的現行規劃：不提供跨課分享、多課授權、共用檔案庫或同步更新。
- 同教材於各課分別上傳，資源紀錄／版本／下載數獨立，單課修改或刪除不影響其他課程；不因同名課程或同一教師自動授權。既有拆課資料轉換亦不得保留共用連結或複製歷史次數冒充新增下載。
- 同步修改 docs/course-only-spec.md、course-hub.md、course-tools.md 與 .ai/elearning.md、agents.md，新增獨立資源驗收規則。保留前條歷史脈絡，複製評量不列入本次新增需求。
- 本次僅文件更新及文字一致性核對，未修改程式／SQL／資料或部署，未執行測試或模型推論，未提交或推送。

## 2026-11-03：採用平台管理權與課程角色分離（規格）

- 使用者接受上一輪建議並要求寫入規格。新增 docs/role-permissions-spec.md：平台管理員／一般成員、獨立建課資格、每課教師／助教／學生；一般成員可任各課角色，取消全域教授／助教／學生的搭配限制。管理員本身也不自帶建課資格；建課者成為本課擁有教師，撤銷建課權不移除既有擁有關係。
- 管理員只管理全域帳號／資格／設定與稽核，不自動取得所有課程教學內容；課程擁有者仍管理本課成員。混合 A 區全域設定與案例／答案端點需拆開授權。學生體驗、首頁與基本資料要求依課程情境判定，保留正式／練習與私稿隔離。
- 核對現行 PortalRoles、CoursesController 的平台角色搭配限制與 StudioAdminController 全域 Professor 保護。新增認證／claims、帳號欄位、獨立建課權、課程授權、前端導覽、QA／測試及遷移映射的影響與驗收；包含撤權生效、最後管理員保護及不自動擴權。
- 同步 agents／elearning、course-only-spec 與 course-hub，明確新規格優先於舊「教授兼管理員」政策，歷史保留。本次僅文件更新，未改程式／SQL／真實權限、未執行 migration／測試／服務重啟，未提交推送。

## 2026-11-03：依新規格完成課程獨立及平台權限分離

- 重新核對工作文件、程式、schema、Git 與即時 DB。初盤 LEARN-101 有 2 班、11 已分班成員＋1 未分班學生、1 原小組，無限定資源、同名組或重複有效組員；3 測驗、1 PDF 無提交，無待搬移學生成績。另一數學課保留。未讀私人答案或輸出憑證。
- 使用者兩次明確回答：拆成兩課；兩課各有獨立內容副本、未分班學生留一三五。以交易保留原課 ID 897f8770-8a65-49d7-9cac-904eb00dbe53／LEARN-101 為「個案分析課程－一三五」6 學生與原小組；新 f1e66c4e-7e87-4ca6-a46d-7431ac89e11c／LEARN-101-246 為「個案分析課程－二四六」6 學生。各 3 測驗27題、1 PDF、1獨立規準／級別、4成績來源與3資源；新ID／新檔案紀錄，bytes與名稱核對一致，下載計數各自獨立。保留原狀態、題目答案、配分／規準／權重，不自動重算或複製私人提交。班別時間與關係快照存系統稽核。
- 015 將原 Professor 能力保留為 Administrator＋can_create_courses=true，其餘原 TA／Student 為 Member＋false；13 原帳號與各課角色保持，逐帳號留遷移稽核。016 在映射完成且無限定資源／重名／重複組員才移除班別表及三表 section_id，組名改課內唯一，未改已套用 SQL。001–016 已套用並重跑略過。
- 全部班別／調班／限班範圍 API 與介面移除，舊端點404；query.section仍為頁籤參數。小組直接本課有效學生，每人每課最多一組；資源列表／預覽／下載／摘要以課程成員授權，無跨課分享。文件名稱與版本、預覽、下載計次、未存提醒保留。
- 平台角色僅管理員／一般成員，建課獨立授予；擁有者成員安排與教學權限不要求平台教授，新增 owner-only eligible-accounts 最小資料。平台權限修改帶舊值、409衝突與稽核，自行降管理權／最後管理員有保護。Cookie逐請求核對角色與建課資格，異動拒絕舊session，canteach依有效課程更新。
- A2／A5／A6與概況限管理員；案例與私密答案維護／發布查本課教師／助教，管理員不自帶跨課內容權。先驗權才載入案例，修正未發布 active_version_id null 造成的讀取例外。T端按課程角色；middleware解析課程／測驗／PDF／案例／歷程的目標course，以實際角色判定練習，混合角色帳號的正式學生課程不被全域學生體驗誤寫到practice。UI按課程情境顯示切換與成績／PDF提示，基本資料獨立於practice header。
- 最終後端168（PostgreSQL啟用、0略過）、前端45通過，Vite build／publish成功。最終5097非模型browser/API回歸共9項已通過（課程、權限、客觀／申論批改、PDF成績、練習、檔案預覽、文件名稱、配分、導覽）；最後課程情境UI微調後focused4再通過。新權限測試含無建課權管理員、有建課權一般成員、跨課混合角色正式測驗／PDF／案例、撤權舊session401／重登後403、過期變更409及未入課管理員拒讀／發布。檢視教師桌面及學生手機。
- 測試初次含舊角色fixture／舊UI斷言與案例null讀取錯誤，已修正重跑；部分批次受原15次／分鐘登入限制429，測試加入有界重試，未調低產品限制。沒有模型推論、沒有修改各模型profile或有效負載；未重跑S3模型品質套件，未宣稱真實班級驗收。
- QA helper按新結構清理，合成帳號／課程／檔案／提交／成績／案例與state已清理，5107停止；5097 PID40968（後續操作須核對）沿用p0-publish並保留本機設定，spec-release保存成品。未停止Visual Studio開發程序；舊登入需重登。未提交／推送Git。
- 同步agents／elearning及course-only、role-permissions、course-hub／sections／tools與README的現行狀態，歷史脈絡保留。下次操作不得依舊「待實作」文字復原分班或全域教授權限。

- 最後補強課程頁籤／獨立評量頁的學生體驗情境更新，避免只切 query.section 後重新顯示不適用的切換；前端重新 build，5097 focused 權限＋課程2項再通過。再次清理新一輪QA/state並核對真實兩課、資源bytes與原角色映射仍正確；5097存活、5107無監聽。git diff --check無錯誤（僅既有CRLF/LF警告）。

## 2026-11-03：作業與測驗移除分析階段介面

- 依使用者要求，AssignmentEditor 移除分析階段選單與四階段快捷新增，AssignmentView 移除閱讀／作答頁階段標籤及不用的階段匯入／函式。既有 stageCode 仍保留於編輯負載，新題目沿用 null；無 DB、模型設定或有效負載修改。獨立案例學習／AI入口維持。
- ClientApp vitest 45項全通過；首次 Vite 命令誤用 --root，改在 ClientApp 執行 build 成功，輸出 wwwroot/portal。文字搜尋確認兩個介面不再引用階段呈現。未新增測試、未執行瀏覽器／後端／模型驗證。
- 即時5097未查到監聽；未啟動服務或更新發布目錄。同步規格、評量文件與交接；未提交／推送Git。

## 2026-11-04：本校跨修課學習歷程規格及11/15功能評估

- 依使用者要求先規劃、不開發，新增 docs/learning-history-spec.md。分享網址兩次擷取失敗，使用者隨後補貼完整參考文字；依其11類歷程與LMS亮點，轉為本校學生所有修課／跨學期情境，不沿用企業職務培訓或市場趨勢宣稱。
- 核對現有課程成員、測驗／PDF／案例提交、成績與教師課內歷程程式及SQL，現有T2僅案例來源，不等於全修課歷程。未連線即時DB或存取私人答案。
- 定義修課、進度、時數、影片、教材、測驗、作業、完課、證明、查詢與報表；評量提交率非完課率、下載非閱讀完成、頁面停留非實際學習時數。正式校務修課、學分與證書須可靠身分及校方資料／政策；未追蹤舊事件不造紀錄。
- 11/15建議A包為本人修課總覽／歷程、站內待辦、提交進度與基本儀表板，粗估4–5.5人日加1–2人日驗收；CSV視餘裕，教材開啟／公告另列條件候選。列明11/11功能凍結建議、驗收門檻與工作量不確定性，非教授核定承諾。AI助教／推薦／出題後期，既有客觀規則批改仍可展示。
- 保留學生本人跨課、教師限本課、管理員不自帶學生內容權及正式／練習／私稿隔離；補上退選／封存歷程、來源版本／去重、成績遮蔽、CSV稽核與後續完成規則設計。同步elearning／agents。
- 本輪僅文件與連結／內容核對，未改產品、設定、SQL或真實資料，未部署／啟停服務／執行產品測試或模型推論，未提交推送。

## 2026-11-04：新增線上測驗教材時間門檻規格

- 使用者要求先記規格：影片、講義與其他教材的閱讀／觀看時間可作線上測驗門檻。同步elearning、learning-history-spec、learning-assessments及agents。
- 記錄可選啟用、指定本課教材與最低有效累積時間、學生進度／尚差時間、未達標阻擋開始與寫入、達標仍遵守期限與權限。時間追蹤排除背景／閒置／重疊，不以下載當完成；保留本人／課程／版本依據及正式／練習隔離。
- 多教材逐份全達標列初版設計建議；倍速／重看、閒置門檻、發布前時數及教材改版沿用須實作前確認。發布固定門檻及開始時保存依據為規劃，不追溯使已開始／提交失效。
- 僅文件，尚未實作；依賴有效活動追蹤，未自動納入11/15。未改程式／SQL／資料／模型、未部署或執行產品測試，未提交推送。

## 2026-11-04：實作第一批學習歷程及測驗教材時間門檻

- 使用者要求「先照規格做下去」，依序完成先前A包及新教材門檻；本條取代同日前兩條僅文件的現行狀態，不把全部11類後續目標視為已交付。
- LearningHistory唯讀投影與本人API：有效正式學生課程（含封存）、跨課／學期卡片、評量提交進度／待評／原權重課內平均、待辦、類型／日期／分頁時間軸。整合最新測驗快照／公布成績、PDF提交／成績、案例正式提交、線下分數及教材累積時間；不讀答案鍵／私人草稿／附件bytes、不建立提交、不重複計來源成績，0分不當空值。教師／管理員無全修課繞過權。
- 新LearningTime及閱讀器：授權PDF／圖片／MP4／WebM（沿用20MB），人工開始、10秒心跳、伺服器經過時間上限、25秒斷點不計；文件前景且60秒內頁面互動，PDF內部事件不可靠，明示使用繼續閱讀；影片1x、跳轉不計、重看片段可累積，不聲稱影片不重複觀看比例。單人跨分頁／裝置／namespace單一有效計時，正式／練習累計分開。前景活動訊號仍依瀏覽器，不是監考或理解保證。
- 測驗編輯勾本課教材、各1–86400秒且全部達標；未開始伺服器不回題、Save拒寫。明確Start交易驗證原期限／封存／身分及門檻，保存教材／要求／累積時間證據；發布後不可變更，原開始依據保留。沿用同資源發布前有效紀錄，現行內容不可覆寫，檔案ID為內容版本、名稱版本不影響時間。
- 新017三表quiz_learning_requirements／learning_time_sessions／quiz_learning_starts，DB交易套用成功，001–017再跑略過；初次受限網路socket拒絕，經工具核准的資料庫連線完成，憑證未輸出。無真實資料搬移、無歷史時數回填、無成績重算、無模型profile／有效負載變更。
- 後端完整176通過、DB啟用0略過（新增8項含多教材、時間隔離／去重、偽造elapsed拒絕、截止仍拒、未公布遮蔽、分頁與不建立草稿）；前端既有45通過。Vite build與dotnet publish成功。
- 5107新門檻／歷程Chrome/API及真實PDF／WebM計時皆通過，既有assessments／autograde／practice3項通過。最終5097相同5項全通過，實測教師UI設定、學生計時及解鎖、提交後未公布遮蔽／公布0分、跨學期查詢、無權帳號拒教材、桌面與390px手機無橫向溢出；檢視歷程與兩閱讀器截圖。未執行其他全套browser/API、校方真實全校驗收或模型品質測試。
- 測試修正：初版學期select缺明確aria-label造成exact查找逾時，補標籤；重跑保留上一輪合成已公布評語導致測試跨輪干擾，改每輪唯一評語。測試呼叫ReleaseGrade參數順序修正後重跑通過。首建置需指定csproj，單次Vite工作目錄錯誤已更正，最終build無警告／錯誤。
- 部署learning-release至p0-publish，5097啟動PID31220、contentRoot專案根／webroot發布wwwroot，最終session HTTP200（下次須重新查程序）。原5097無回應，未停止使用者開發程序。QA helper補新表範圍／非QA guard，合成帳號／課程／教材／計時／門檻／開始／提交／分數及state清理成功；只停止本次命令列核對的5107 PID18380。
- 同步elearning、agents、learning-history-spec、learning-assessments與README。待後續：校務全修課身分／匯入、退選歷史、完整單元／完課證書、影片比例／續播、新跨修課匯出與公告／擴充教師報表；AI仍後期。未提交或推送Git。

## 2026-11-06：加入開發環境 Swagger API

- 使用者詢問是否已導入並要求開啟；核對原 csproj／Program 無 Swagger。新增 Swashbuckle.AspNetCore 9.0.6、AddPortalSwagger／UsePortalSwagger 與開發UI／v1 JSON；Production顯式404，避免SPA fallback假200。
- 沿用Cookie登入，端點文件標登入需求與401／403；UI每次寫入先同源取得CSRF token，不繞過防偽／授權。GET不額外取token，跨源或token失敗停止請求。未加JWT或保存真實憑證。IFormFile移除多餘FromForm，保留自動表單綁定與原上傳限制。
- 新文件生成測試涵蓋所有控制器、主要路徑、匿名／登入標示與兩類檔案multipart。完整文件成功產生92個API路徑。以同程序pipeline驗證Dev UI／初始化JS／JSON及Production404，Node測實際interceptor成功。build／publish 0警告錯誤；swagger-release成品已建置。
- 環境限制：提高權限的程序啟動回OS存取被拒，正常shell可還原既有Swagger套件與建置，但本機HTTP／CIM及VSTest testhost連線受限；編譯改單節點、停用共享編譯避named pipe timeout。VSTest未完成，改直接執行新測試方法通過；未聲稱既有176回歸或瀏覽器登入通過。額外TestHost工具依賴還原失敗，未加到正式專案，改無socket同程序pipeline。
- 未管理或重啟原5097／Visual Studio；短暫本輪前景服務啟動後已終止，原Data Protection設定不變。沒有資料庫變動／QA建立／模型推論。啟動現有開發服務新版後即可開/swagger，本輪沒有宣稱預覽已更新。
- 同步README、docs/swagger、規格與交接／歷史；未提交推送。外部依據為Microsoft .NET8 Swashbuckle文件、NuGet版本頁與維護者FormFile說明，連結見docs/swagger.md。


## 2026-11-06：教材週次標籤及 YouTube 回放觀看時間

- 使用者先要求教材上傳由老師加tag供每週查詢，續要求YouTube回放嵌入及觀看時間；本輪合併完成。新增018標籤／獨立版本、019來源類型／影片ID，檔案bytes與歷史資料保留；001–019重跑全略過。
- 教師／助教新增檔案或YouTube教材與自由標籤，週次正規化、去重／10個各30字限制；學生依週次／主題／未標記及名稱／檔名搜尋。標籤API有課程權限、封存阻擋、409版本與稽核，未存離頁提醒；標籤不重設原下載次數／學習時間。
- YouTube只保存白名單11碼ID，支援常用影片網址但不接受任意HTML／外站／僅播放清單；官方IFrame API與nocookie嵌入，無影片代理下載。影片ID不覆寫，改片須新增。回放自動播放事件連結017計時，背景／暫停／緩衝／倍速停止、快轉不給跳過時間，伺服器wall-clock及位置雙重上限，10秒心跳／超25秒斷點不計。close保存有效尾段，時間投影floor避免四捨五入提前達門檻；序列化心跳避免關閉事件被在途請求吞掉。
- 新課內教師／助教正式時間統計API與介面，列有效學生逐人秒數／最近觀看／未看0及總計；學生及練習視角拒讀，無跨課繞過。YouTube可加入既有測驗教材門檻並由伺服器鎖題／拒作答。不可嵌入／載入失敗與站外觀看不累計，仍為平台活動而非注意力或YouTube官方觀看數。
- 後端193通過（DB啟用、0略過），前端53通過；新增政策與DB影片時間／練習隔離／統計授權測試，前端標籤篩選／衝突保留及播放器事件。Vite build與publish成功；首次publish缺npm，改用已完成的前端輸出並SkipFrontendBuild發布，無產品依賴變更。
- 初次新browser測試因合成iframe滿高令測試按鈕溢出被連結遮住逾時，改合成iframe高度後通過；另修正教材template中插入統計導致v-else錯接、意外顯示同學區的問題。5107教材／既有計時3項通過，最終5097檔案預覽、PDF／WebM計時、跨課歷程／門檻、新標籤／YouTube／統計、檔名共5項通過。桌面／390px手機截圖檢視，合成播放約9秒達門檻且快轉不膨脹；真實官方YouTube示例播放器成功載入且無頁面錯誤，未做真實學生影片完成率或模型品質驗收。
- 原5097未啟動，materials-release複製p0-publish並以contentRoot專案根／webroot發布目錄啟動PID9188，session／Swagger JSON均200（下次重查）。合成QA及state清理成功，核對命令列後停止本次5107 PID49724。未動真實課程／教材／模型設定，未停止使用者開發程序，未提交推送。
- 同步docs/course-materials、elearning、agents及README；下方前次Swagger受限為當時紀錄，本輪工具已可正常執行提高權限DB／瀏覽器驗證。


## 2026-11-06：YouTube逐字稿與播放速度／內容時間

- 使用者要求YouTube教材提供逐字稿，播放速度和觀看時間共同參考。新增YouTube表單選填逐字稿、回放頁逐字稿區，教師／助教新增／修改／清除、學生唯讀。最多100,000字、純文字保留換行／時間文字，不執行HTML，不自動擷取／轉錄或同步跳播。獨立版本與409衝突，保留未存草稿、離頁提醒，稽核不存逐字稿正文；課程／封存／練習授權沿用。
- 提問速度如何計入門檻，使用者選「以影片內容時間計入（2倍速實看10分鐘計20分鐘）」，取代原1倍速限制及當次暫採實際時間的建議。0.25–4倍速固定session分段，切速關閉舊段、新開新段，伺服器實際經過時間及位置／速度共同限制；跳轉／背景／暫停／緩衝仍不計，重看可累積。
- 觀看時間保留實際credited_milliseconds，另保存content_milliseconds與playback_rate；門檻Gate改採內容（文件內容與實際相同），本人歷程原實際秒數不膨脹。學生顯示兩種時間與當前速度；教師逐位實際／內容合計、各速度實際／內容分段。既有已開始測驗依據不重寫，舊成績不變。
- 新020增加transcript／transcript_version及速度／內容欄位，已交易套用，001–020重跑全略過；舊1倍速已計入時間等量承接內容欄，未製造站外／歷史觀看事件或搬移真實教材。無模型設定／有效負載變更、無AI推論。
- 最終後端199通過（DB啟用、0略過），新增2倍速實10秒／內容20秒達門檻、錯誤速度／快轉不給分、0.5倍速及無效速度邊界等；前端55通過，含逐字稿純文字／學生唯讀／衝突草稿與清空。Vite及publish成功。首次後端test輸出被使用者開發程序apphost鎖定，改獨立replay-tests通過，未停止該程序。
- 5107原政策3項browser通過後，依使用者答覆改門檻並重新驗證最終5097共3項通過：PDF／WebM、跨課歷程／門檻、新逐字稿／學生唯讀／HTML純文字／清除與409／教師UI編輯／1倍切2倍／實際少於25秒而內容達25秒解鎖／快轉不膨脹／正式統計。測試合成播放器的緩衝回播回呼補狀態檢查，避免按暫停後測試碼自行恢復播放；手機及統計截圖已檢視。未宣稱真人影片完成率或注意力驗收，本輪未重跑實際YouTube播放或模型測試。
- 部署replay-release至p0-publish，核對命令列後更新本專案預覽；最終5097 PID41988，contentRoot專案根／webroot發布wwwroot，session200，下次重查。QA合成帳號／課程／教材／逐字稿／計時／提交及state已清理，僅停止本次5107 PID39940；未停止使用者開發程序，未提交／推送。
- 更新elearning、agents、course-materials、learning-history-spec及README，以新確認的內容時間政策取代舊限制；歷史原決策保留。


## 2026-11-09：11/6會議閱讀、gap分析與分功能規格

- 使用者貼上11/6專案討論整理（李志堅、沈欽譽、李冠億），要求先共同閱讀分析與規格，不開發；來源為所貼摘要，未宣稱取得原始逐字稿、簽核或原12/15驗收項。
- 核對課程／角色、四題型／PDF／加權成績、歷程、教材018–020、YouTube／逐字稿／計時、一般AI停用403與案例回饋、公開提問及Swagger程式。確認新缺口為匿名觀摩、授課日期、獨立教師摘要；通過／完課規則仍缺，已提交不能當通過。公開提問有作者名稱，不當成匿名觀摩。
- 新增docs/meeting-2026-11-06-gap-spec.md差距矩陣／來源優先序／里程碑／驗收與D1–D5；exemplary-work-spec定匿名副本、不可變來源版本、授權確認／個案檢查、教師發布提案、助教準備與緊急撤下、防洩題、附件獨立授權及撤下；teaching-material-metadata-spec定可空授課日／教師摘要／版本及日期查詢；ai-draft-feedback-spec定第二階段規準／私人草稿／版本及資料政策。新增欄位／API／權限細節皆標草案，未視為教授已核定。
- 保留歷史與後續決策脈絡：會議偏好暫緩複雜觀看監控，但11/6後續使用者已核定倍速內容時間並實作，本輪不移除／重算／停門檻；一般測驗／作業AI仍403，既有案例AI保留。11/15為候選範圍、12/15待原計畫、年底雛形不等於商用；不新增全校／社團／視訊或監控範圍。
- 更新elearning、agents、README與教材文件導引。僅文件／程式讀取、Markdown連結與diff核對；沒有存取即時DB／學生內容／Notion、沒有模型設定／有效負載或產品／SQL變更，沒有執行產品測試／服務操作／推論，也未commit／push。Notion分享另由擁有者確認授權，本輪未發送或分享。


## 2026-11-09：依使用者要求追蹤團隊開發連線設定

- 使用者明確確認將實際資料庫連線與設定秘密保留在repo，且推至原origin及paladin兩目的地；僅appsettings.Local.json納入實際設定，Markdown不寫值。
- 移除該檔.gitignore規則、更新README及agents的現行交接；原設定值未改，環境變數覆寫及publish排除原行為保留。會議gap文件與其他待提交修改不納本次連線設定commit，既有pre-vue Ollama分支不移動。
- 驗證本機JSON可解析、只含ConnectionStrings:Portal及Portal:BootstrapToken兩項，沒有輸出值；本次設定追蹤／文件變更不跑產品測試、不連DB或執行模型，不改執行中服務。


## 2026-11-09：提交會議規格作為後續實作依據

- 使用者明確要求將待提交的會議規格推至兩個repo，供團隊後續開發。納入會議gap入口、匿名觀摩、教材日期／摘要、第二階段AI四份文件，及README、教材導引、elearning與代理交接／歷程。
- 僅文件提交；不把D1–D5待確認項自動變成已核定，不修改產品、SQL、模型或執行中服務，不移動pre-vue Ollama分支。檢查Markdown本地連結及git diff --check，不重跑產品測試。


## 2026-11-09：會議第一批教材日期／摘要與匿名觀摩實作

- 使用者要求依會議規格開發，另透過問答確認採提案工作流：助教準備、教師發布、兩者可撤下，申論及另傳去識別PDF；教材每份日期／摘要並依日期分組。D1–D3範圍定案，逐案學生展示授權仍由教師確認；D4不改已完成計時，D5與第二階段AI後續。
- 新021欄位及metadata GET／PUT、檔案與回放新增表單；API／UI日期交集篩選、穩定排序、未指定與日期分組、摘要搜尋。日期用DateOnly／YYYY-MM-DD，不跨時區；舊資料null／空摘要。摘要與逐字稿／原bytes分開，版本409及離頁保護保留未存輸入；檔案新增補課程鎖／稽核交易，封存不可競態新增。
- 新022課內觀摩項目／新增式版本、023逐次審查確認／授權識別及DB拒UPDATE trigger；私有來源綁正式最新申論快照／PDF提交，正式已評且公布才可選，關閉且不可再作答才可發布。來源資料、作者、成績與原附件不進學生DTO；PDF另傳展示副本、固定下載名。發布前確認同版本匿名／授權／防洩題，TA不能發布，雙方可撤下；重新開放來源或資格失效後學生讀與下載同時拒絕。編輯published的新草稿不變舊發布，來源／舊成績不重寫。
- UI新增課程觀摩頁籤、來源選單、去識別草稿／教學說明、學生預覽、教師三確認及授權識別、展示PDF與撤下。僅純文字呈現，無自動去識別／IRB判定／AI摘要；來源選單每類最多200筆候選，完整分頁後續。QA helper新增觀摩建立／審查者guard與先刪觀摩再刪來源順序。
- 001–023交易套用且重跑全略過，無真實課程內容搬移／日期回填／成績或時數重算；schema部署不代表真人作答可自動公開。後端214通過（PostgreSQL啟用0略過）、前端60通過；Vite／dotnet build／publish成功，新增日期政策、觀摩版本／發布權／關閉門檻／去識別副本／撤下／來源重開／DB不可變及前端學生視圖／TA／篩選測試。
- 測試修正：PDF草稿上傳補先檢教學權，避免先讀草稿造成權限回應不一致；舊tag單元測試改以資源名稱定位，避免新穩定排序改變索引；vi beforeEach加區塊避免回傳mock被當cleanup。新browser修正multipart的CRLF斷言與PDF提交清單端點，產品不因測試降低限制。
- 5107新教材／觀摩2個browser/API及舊批改／歷程／閱讀器／回放／權限5項通過；最終5097同7個情境通過，含教師／TA／學生UI、舊版409、HTML純文字、未填／未來授課日及洛杉磯時區不偏移、摘要逐字稿同頁、教師發布／新草稿不變舊公開、另備PDF與撤下封鎖URL。首項批改測試在新服務ready前ECONNREFUSED，其他6通過，確認session200後補跑該1通過，非隱匿單次全綠。手機與教師截圖已檢視，無真實班級／教授內容審查、校方驗收、壓力或模型品質測試。
- p0-publish載入meeting-release，5097 PID51068、contentRoot專案根／webroot發布wwwroot，session與Swagger JSON200（下次重查）。合成QA／state已清理，只停止本次核對的5107 PID32100，使用者Visual Studio程序不動。生成截圖保留忽略的.codex-build，還原本輪重寫的追蹤測試圖，避免二進位雜訊。
- 同步會議gap、兩功能規格、course-materials、README、elearning／agents；產品及文件尚未commit／push。原pre-vue Ollama分支不動，未切換模型／改有效負載或推論。


## 2026-11-09：提交會議第一批實作

- 使用者明確要求push本批教材日期／摘要與匿名觀摩實作；納入程式、021–023遷移、單元與browser測試、QA清理補強及更新規格／交接，推送至已設定的origin與paladin兩目的地。
- 使用上一輪已完成的214後端、60前端與7個browser情境驗證；本輪只核對差異、Markdown及Git狀態，不因提交重跑產品測試，不改DB／模型／服務或保存的pre-vue分支。

## 2026-11-09：資源互動與課程問答規格落地

- 使用者確認畫面名稱、Lucide 圖示及功能配置，要求執行，續要求寫入 Markdown 規格書；新增 docs/resource-interactions-course-qa-spec.md 並同步 elearning／agents。
- 記錄分享仍需原授權、資源 ID 統一讚／留言、本人與課內教師互動檔案權限、課程問答未回覆即同課可見及師／助教回覆、保留作業私人問題、評量名稱區隔與桌機隱藏手機漢堡；另列驗收及尚未逐項核定細節。
- 核對目前 Vue、控制器、migration 結構與 Git；本次僅規格，尚未改產品、DB、模型或服務，未跑產品測試、未提交推送。後續依文件實作，不將規格建立宣稱功能完工。


## 2026-11-09：依規格實作資源互動、學員檔案與課程問答

- 使用者再次要求依 Markdown 規格實作；新增 024 三表、CourseInteractions／InteractionProfiles API，教材分享、互動元件、學員檔案與課內名單入口，以及獨立課程問答。舊作業私人提問不變，未複製私人答案／附件或重算成績／時數。
- 每資源每人一讚可取消；留言4000字、問題8000字、答覆16000字、每頁20筆。留言／問題UUID重送去重與嚴格拒絕作者欄位，答覆expectedVersion／409保留文字。單題一份可修訂答覆，未回覆即同課可見，教師／助教皆可答；本批無編刪／附件／通知／巢狀討論。
- 互動檔案依資源＋類型彙整正式計時、目前讚及最近留言；本人有效學生修課跨課，師／助教指定本課，其他學生／未任教管理員拒讀。封存／練習不寫社群；讀寫鎖課程／成員／資源防狀態競態，讀取分頁與總量使用一致快照。一般不可計時格式也能分享／互動／下載，下載不當已讀。局域網HTTP的UUID使用getRandomValues備援，複製失敗可手動選取網址。
- 完成測驗與作業／作業評閱與給分／課程成績名稱與圖示，帳號設定人像齒輪、課程設定滑桿及既有管理集中入口，手機Menu／X與aria-expanded，桌機以較高CSS優先序隱藏手機漢堡。學員檔案篩選補明確可存取名稱。
- 024已交易套用，001–023略過；原受限環境DB連線遭socket拒絕，使用工具提高權限後成功，未輸出憑證。後端220通過（DB啟用0略過，新增6項含並行讚、重送留言、分頁、答覆權／版本、封存／練習、檔案範圍及偽造作者），前端63通過（新增3項唯讀、純文字、重送ID及衝突草稿）。Vite、dotnet build／publish成功。
- 5107新互動1項及既有評量、教材閱讀器、歷程門檻、回放計時、日期摘要、匿名觀摩、混合角色權限共7項browser通過。最終5097評量給分、課程導覽及新互動3項分別通過；新互動包含一般格式下載、固定分享網址、重複讚／純文字留言、檔案權限／課程篩選、未答即見、TA與教師答覆、409保留、桌機與390px手機且無頁面JS錯誤。截圖已檢視；未做真人課程／校方驗收、壓力測試或全裝置原生分享驗證。
- 測試過程：首輪把瀏覽器原生分享預期為已複製，改驗證另設的複製按鈕；最終跨課檔案已含先前合成資料，改先篩選本次課程；選單標籤含選項文字導致exact定位逾時，補aria-label後重跑通過。非隱匿首輪全綠。最初npm不在PATH改直接Node執行既有Vite／Vitest；一次腳本工作目錄錯誤已更正。發布複製層級亦已修正並核對最終API／靜態成品。
- 5097原無回應，更新p0-publish並啟動PID53232，contentRoot專案根／webroot發布wwwroot，session與Swagger JSON200。僅停止本輪5107 PID43712及本輪發布更正時的短暫5097程序，未停止使用者開發服務。QA helper增加新表非QA guard與問答刪除順序；所有合成QA資料及state清理成功，helper已自刪state，後續重複移除提示不存在，未影響清理結果。
- 同步專項規格／API、README、elearning與agents；下方原僅文件狀態由本條取代。未切換模型、變更Ollama設定／有效負載或執行模型推論，未commit／push。


## 2026-11-09：新作業／提問通知徽章與Copy按鈕

- 使用者要求紅色數字徽章提示新作業及學生問題，過程續要求複製連結按鈕與重疊圖示；本輪合併完成。新增025_notification_reads.sql與NotificationsController，讀取即時授權投影，學生已發布測驗／PDF、教師／助教本課問題逐人計數，草稿／closed／封存／無效成員／學生體驗不列；初次既有符合條件未讀項目仍計數，不偽造歷史已讀。
- 已讀主鍵user＋kind＋item，POST只接受登入者有資格的整批ID（最多200），無權混入整批拒絕；交易鎖成員／課程／帳號並ON CONFLICT支援多分頁並行重送。清單渲染後只標記所顯示項目，問答分頁外及讀取後新項保留；不同師／助教互不消除。GET不寫已讀，無另外通知內容表或站外發送。
- 工作區側欄／圖示列、課程卡片／分類入口、課內頁籤與手機選單顯示紅底白字1／99+，0隱藏。前景30秒、路由與聚焦刷新；帳號／視角切換清空且忽略舊回應，刷新失敗不阻斷導覽。課程標題及導航保留可存取名稱，徽章另提供實際筆數。問答與評量新增重新整理按鈕。
- 教材「複製連結」固定顯示secondary按鈕及Lucide Copy重疊方框；分享、剪貼簿成功訊息及無權時手動選取備援保留。
- 025已套用，001–024略過，無真實作答／成績／時間搬移或重算。後端223通過（DB啟用0略過，新增3項通知整合測試含草稿發布、並行已讀、個人隔離、未知ID拒絕、分頁／新問題、練習封存撤權），前端66通過（新增3項徽章／99+、跨帳號延遲回應、已顯示ID已讀）。Vite、dotnet build／publish成功。初次前端build發現try/for缺右括號，修正後全測與build重跑通過；未將初次失敗報為全綠。
- 5107及最終5097各3個Chrome情境全通過：既有測驗／PDF給分、分享讚留言／學員檔案／問答、以及新作業發布出現1、渲染後清除／重新載入保持、學生問題出現1、教師已讀不替TA消除、手機徽章及無JS錯誤。桌面／390px手機與Copy按鈕截圖已檢視；未做真人班級、全裝置或壓力驗收。
- p0-publish部署並以PID30996啟動5097，contentRoot根／webroot發布wwwroot，session及Swagger JSON200且有/api/notifications。先核對並僅停止本專案舊預覽PID53232；合成QA／state及通知已讀資料已清理，僅停止本輪5107 PID41144，未動使用者開發程序。
- 新增專項規格、同步resource-interactions／README／elearning／agents及QA清理順序；舊「無通知」由此新要求擴充站內徽章，仍無email或瀏覽器推播。未更動Ollama設定／有效負載或執行模型推論，未commit／push。


## 2026-11-10：YouTube計時資訊移至播放器右側／下方

- 使用者要求將影片計時放到YouTube播放器右側或下方；改LearningResourceView呈現結構與scoped CSS，1280px以上播放器＋300px計時欄，較窄畫面垂直排列、播放器先於計時卡。保留原計時數值／狀態／控制／說明，新增學習計時標題；其他教材用order保留計時在閱讀器上方。修正全域相鄰surface樣式額外24px margin，避免右側卡片頂端錯位與手機雙倍間距。
- 播放事件、播放器元件／ref、心跳、位置與倍速換算、權限、資料及成績均未修改。前端66項全過、Vite build成功；使用本地Chrome及合成API／播放器驗證1440px右側、1024px／390px下方、無水平溢出與JS錯誤，並檢視桌面／手機截圖。驗證腳本及截圖放忽略的.codex-build，未建立DB測試資料，未重跑後端或真實YouTube播放。
- 5097操作前session200；只更新p0-publish/wwwroot/portal的index及assets，不啟停服務。初次並行前端測試／build仍執行時先複製到舊成品，待build完成後已重新複製最終成品並重跑瀏覽器配置核對通過。同步elearning／agents／course-materials；未commit／push，既有未提交功能全保留，未改模型或推論。


## 2026-11-10：明示教師／助教YouTube預覽不記錄觀看時間

- 使用者要求頁面明確說明教授及助教帳號不追蹤觀看；利用已取得的本課courseRole與meta.isPractice辨別教學預覽，在頁首及計時卡加明確提示，可正常播放但不記錄學習時間／學生正式紀錄。
- 教學預覽不顯示誤導的累積數字、計時已暫停或自動計時規則，正式學生保留原功能；學生體驗明示只記本人練習，封存學生維持唯讀提示。依目標課程角色判斷，不讓跨課任教者的正式學生紀錄被誤判。播放／心跳／倍速／後端政策完全未變。
- Vite build成功，5097以合成API／播放器驗證教授、TA、正式學生、練習、封存學生五種呈現；檢視教授畫面，無JS錯誤或測試中的session寫入。僅更新p0-publish前端，不建立DB資料、不重啟服務，未宣稱真實YouTube播放驗收或全套測試重跑。同步course-materials、elearning、agents；未commit／push。


## 2026-11-10：依後續決策改為教師／助教本地示範計時

- 使用者改採教授／TA也可看到計時運行，但因本課教學身分僅供示範、不計入紀錄，取代同日先前隱藏數字決策的現行效力；保留歷史。
- LearningResourceView新增獨立demoActualMs／demoContentMs與1秒本地取樣，以performance時間、影片位置及倍速保守計算，排除超25秒間隔、快轉／負位移、改速重設樣本；暫停／緩衝／背景停止，離頁清理，重整歸零。教學預覽事件分支不進start／session API，沒有DB或後端政策變更；學生與學生體驗仍原持久session路徑。
- 介面保留右側／下方配置，明示本課教師／助教、計時僅供示範，不儲存或計入學習時間／成績／測驗門檻。示範數值與速度／狀態皆用示範名稱，避免誤認正式累積。
- 新增LearningResourceView測試3項（teacher及TA參數化各1、正式／練習原session1），完整前端69全通過與Vite build成功。5097合成API／播放器動態檢查教授／TA播放累加、改2倍、暫停不增、重載歸零，無session請求／JS錯誤；檢視教師示範截圖。未進行真實YouTube或後端／DB整合回歸。
- 更新p0-publish前端成品，不重啟服務、無測試資料建立，更新course-materials／elearning／agents；未commit／push，未改模型或推論。

- 本輪最後文字微調後重驗時5097拒連；查無對應程序，未停止其他服務，重新啟動同一p0-publish預覽PID27352，合成教授／TA動態示範重驗通過且session200。此補記更新本條前述「不重啟服務」的最終狀態；無後端程式或DB變更。


## 2026-11-10：區分教師摘要、播放及學生參與紀錄動作

- 使用者指出教師摘要收合三角像播放，要求教師播放圖示及另一種學生參與紀錄圖示。教材卡片摘要改FileText＋ChevronDown，展開箭頭旋轉、移除原生marker，保留原生details／summary與focus-visible／Enter操作。
- YouTube播放連結加Play，教師／TA顯示播放課程回放（示範）、學生原觀看／計時名稱保留；原查看學習時間改UsersRound＋查看學生參與紀錄，ResourceLearningStats標題同步明示正式學習時間，更新對應既有e2e定位名稱。不新增其他參與監控或出席／成績判定，原統計API／權限及示範計時不動。
- 既有CourseTools2項測試通過、Vite build成功；5097合成API教材Chrome驗證滑鼠／Enter收合、原播放href、學生紀錄按鈕開啟原統計面板，1440／390px皆無橫向溢出或JS錯誤，桌機／手機卡片截圖已檢視。未執行修改定位後的完整materials e2e、後端或真實YouTube測試。
- 更新p0-publish前端靜態檔，不啟停服務、不建立DB資料；同步course-materials／elearning／agents。未改模型或推論，未commit／push；既有未提交工作保留。


## 2026-11-10：計時說明強調背景播放不計入

- 使用者附實際YouTube示範畫面並要求把前景計時特點放入說明；新增醒目Eye圖示／邊框區塊「前景播放才計時」，明示本教材分頁可見且影片播放才累計，切其他分頁或最小化後即使仍有聲音也不計時。老師／TA區塊稱示範時間；學生稱學習時間。
- 核對程式使用document.visibilityState，文字採「可見／前景」而非過度宣稱window focus、專注／眼神偵測。只改提示及樣式，不變更示範或正式計時政策。
- LearningResourceView既有3項測試、Vite build通過；5097合成API／播放器檢查1440／1024／390px位置／無橫向溢出與JS錯誤，檢視桌面提示截圖。未新增鏡像文字測試，未跑全套回歸或真實YouTube播放。已更新p0-publish前端，不連DB、不啟停服務；同步course-materials／elearning／agents，未commit／push。

## 2026-11-10：課程導向師生入口與多課示範

依 11/10 review 實作單一響應式側欄、唯讀預覽、教材清單、背景暫停、限時與大題、全班批改、評分草稿與發布、調分及總分發布。另含逐課 TA 限制、組長、多方問答、PDF 附件、投票、選用通知、學籍唯讀及學期欄位。新指南記錄站台地圖、權限矩陣與啟動步驟。保留既有工作區修改及舊功能資料。

隔離 PostgreSQL 套用 001–028。含 DB 的後端測試 224 通過，前端 71 通過，Vite 與 .NET 建置成功。兩個 Chrome/UI 與直接 API 情境通過，覆蓋預覽禁寫、跨課授權、個人提交、批改草稿及發布、PDF 歷程隔離、手機導覽、分組與討論。校務同步、作業專屬分組及真實 YouTube 播放未驗收；既有全套 Playwright 未重跑。臨時 QA schema 與程序已清理。另建乾淨示範 schema，種子第二次執行略過，5180 教師及學生已實際登入。未變更共用 public schema、提交或推送。

## 2026-11-10：恢復 5180 課程清單
5180 無監聽後重新啟動，沿用獨立示範 schema；實際登入教師、學生各取得兩門課。共用 public 查到版本 025。清單載入失敗提供重試並避免同時顯示空課程，Vue production build 通過。

## 2026-11-10：右上角帳號選單
個人資料、更改密碼及登出移入使用者選單；Vue build 成功。5180 Chrome 教師 1366px、學生 390px 從登入表單進入課程首頁，驗證三個入口及實際登出。未更改帳戶密碼。補正上筆服務判讀：restart-error.log 顯示啟動嘗試因 5180 已佔用失敗，上筆驗證命中既有服務。

## 2026-11-10：修復 7173 共用開發站課程清單
使用者明確同意後，public 由 025 套用 026–028，交易已提交。初次驗證 7173 拒連且 QA 已清理；確認埠可用後啟動開發站，再以合成教師與學生登入 https://localhost:7173，兩者皆取得所屬課程清單與明細。QA 已清理。

## 2026-11-11 小組 PDF 作業交付

- 在既有 PDF 作業、課程分組與成績項加入指定小組、組長／代交、繳交快照、退回重交與版本下載。調整學生可見名單、通知、作業清單、成績簿及歷程。教師可分別檢視私人五級互評、完成度與同分表態，儲存基礎分和個別調整後再發布。
- 新增 Migration 029、三課六組示範、含舊資料升級驗證、權限／成績 API 及 Playwright 流程與共識元件測試。測試發現學習歷程的線下成績分支誤用了小組欄位，已修正。
- 本機 PostgreSQL 以實際 028 個人 PDF、草稿分、已發布分及回饋升級 029，驗證檔案摘要、成績與異動紀錄並重跑 seed。後端 224/224、Vue 74/74、Chrome E2E 3/3 通過，前後端建置成功。測試服務已停止。共用開發站仍待部署 Migration 029。

## 2026-11-11 同步 7173 共用開發資料庫
依使用者授權將 public 從 028 升級至 029，交易已提交。重新連線確認版本與 report_group_audience 視圖。直接執行教師及學生課程清單 SQL，兩次均成功並返回零筆。檢查時 7173 無監聽，留給 Visual Studio 啟動。

## 2026-11-11 正式修課與授課側欄
同一帳號依課程身分分別列出授課／助教與正式修課，課內唯讀預覽移到側欄。加入醒目課名、學期與班別，以及依課程身分返回清單的左箭頭。Vue 76 項測試及 production build 通過。Chrome 使用模擬混合身分課程資料，驗證桌面及 390px 手機側欄導覽。

## 2026-11-11 老師在我的修課查看授課課程
學生入口清單加入已開放與封存的本人授課課程。授課課程以學生可見範圍統計評量，點選時自動切至唯讀預覽，返回箭頭回到我的修課。正式修課維持原學生身分。前後端建置及 76 項 Vue 測試通過，以模擬課程在 Chrome 驗證桌面、手機進入及返回。

## 2026-11-11 修復 7173 草稿授課課程漏列
共用資料庫課程全為草稿。清單、路由及後端允許任課教師唯讀預覽草稿，正式學生仍等課程開放。以實際清單 SQL 在 public 抽驗教師取回 4 筆草稿、學生 0 筆。獨立輸出後端與 Vue 建置成功、Vue 76 項通過、Chrome 模擬草稿課程導覽通過。執行中的 Debug 程序鎖住 exe，Visual Studio 須停止再重新啟動以載入新版後端。

## 2026-11-11 開放 7173 示範課程
依使用者指示將現有六門草稿課程開放。各新增一份個人 PDF、一份支援互評與同分表態的小組 PDF、一份兩題測驗及兩個小組，原分組保留。六份合成小組繳交可供批改。交易提交後重新連線核對六門 active、12 份 PDF 作業、6 份測驗、12 個新組、6 份示範繳交、12 筆互評與 12 筆表態。

## 2026-11-11 Codex 示範繳交與批改

- 為 12 份示範 PDF 作業產生 72 份一頁中文答案，依六個主題填入證據、解釋、限制、後續驗證及小組分工。PDF 已以 Chromium 產生並用 Poppler 渲染抽查，中文字型、卡片、長文與頁尾均正常。
- 72 份應繳全部完成，分數介於 72 至 96。每份有 Codex 批改評語與評分異動紀錄。小組作業共保留 55 位成員快照、216 筆互評及 55 筆同分表態。
- 分數目前是教師評分草稿。自動核准審查拒絕將模擬成績發布至學生正式成績簿，因使用者尚未明確授權發布。資料庫核對為 72 份繳交、72 份 Codex 草稿、0 份已發布。

## 2026-11-11 課程討論區雙欄化

- 在既有課程問答上完成雙欄討論區：左側全部討論串、新增主題表單，右側選取閱讀、上下前後篇、公開回覆、討論串與回覆按讚。教師／助教依本課角色顯示 Moderator badge，可關閉／重新開放；關閉只停止新回覆，閱讀與按讚保留。
- 新增 031 主題及回覆按讚表，保留舊問題／答覆／投票／附件並回填主題；032 放寬部署切換相容，舊 API 可暫存空主題，新 API 以內容摘要顯示。兩 migration 已交易套用 7173 public。
- 獨立 `group_test_*` schema 從 028 舊資料升級至 032、重跑 demo seed，後端 228/228 通過後刪除 schema。前端 78/78、討論元件 3/3、Vite production build及獨立輸出 .NET build 通過；原 Debug 程序鎖住預設 bin，未停止使用者服務。尚未重啟 7173 或執行真實瀏覽器驗收。

## 2026-11-11 7173 單一環境與 migration 確認

- 使用者指定只使用 7173，後續不得為避免占用另開其他站台。檢查時 7173 無監聽程序，因此未執行強制終止；重跑 migration 後 001–032 全部顯示已套用並提交。
- 正常 `bin/Debug/net8.0` 建置零警告成功；以 `--no-launch-profile --urls https://localhost:7173` 啟動 Development，避免原 https profile 同時開 5084。`/api/auth/session` 與 Swagger JSON 均回 200，Swagger 含回覆按讚端點；未開 5097／5107／5180。

## 2026-11-11 清理舊建置與執行環境

- 盤點專案程序後只發現新版 7173 與一個舊 `.codex-build/course-portal-delivery` 5180 程序。核對 PID／命令列後終止舊 5180，保留 7173。
- 驗證路徑均位於 `D:\AI_TeachingAssistant` 後，刪除 `.codex-build` 約 1.76 GB、`test-results`、`output`、`tmp`；首次因舊 5180 鎖檔未完全刪除，程序結束後重試成功。保留正式原始碼、`bin`／`obj` 及前端相依套件。

## 2026-11-11 新增討論入口顯著化

- 使用者找不到新增討論入口；確認原入口只是「所有討論串」旁的小 `＋`。改為藍色「＋ 新增討論」文字按鈕，展開時顯示「取消」並提供 `aria-expanded`。
- 討論元件 3/3 通過、Vite production build 成功。7173 實際回傳新雜湊資產，內容包含「新增討論」與「所有討論串」。公司 Work 設定停用瀏覽器控制，未進行登入後畫面截圖；正式可寫成員顯示、封存／學生預覽隱藏政策不變。

## 2026-11-11 課程首頁設定捷徑

- 教師／助教課程首頁標題右側加入 `SlidersHorizontal` 設定圖示，具「進入課程設定」可存取名稱，直接導向同課程 `?section=settings`。學生及教授唯讀學生視角不顯示，不擴大設定權限。
- Vite production build 成功；7173 回傳最新雜湊資產且包含設定圖示標籤與 settings 路由。公司 Work 設定停用瀏覽器控制，未取得登入後截圖；未開其他埠。

## 2026-11-11 課程清單快速管理

- 使用者確認安全生命週期並指定按鈕直接顯示於 `/courses`。擁有者卡固定顯示修改名稱；草稿另顯示公開課程與刪除課程。助教、學生入口及學生預覽無快速管理。
- 改名沿用完整課程欄位與 expectedVersion；公開沿用既有單向 activate。刪除第一次只展開卡片內不可復原警告，第二次確認才呼叫既有安全 DELETE；後端仍只允許完全空白草稿。
- 前端 80/80 與 Vite production build 通過。7173 最新資產含五個快速管理／確認文字。未新增 migration 或 API，未以真實課程執行刪除，未開其他埠。
