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

核對並停止原7173專案PID30556，套048及正常重建後原bin hidden重啟唯一7173 PID33332；login200、匿名summary/packages401、live JS路徑／SHA256等於最新bundle、stderr空。沒有另開環境；重啟清除Raw暫存，DB歷史保持。沒有真實模型呼叫、真實課程代交／代審或commit／push；教授臨床判斷及12/15真實帳號UAT待人工驗收。詳[需求對照與交付](review-2026-12-01.md)。同步更新規格／角色／用語及本次計畫，歷史舊決策保留。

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

## 2026-11-30 完整教學提示詞依模型與階段維護（現行）

使用者澄清：教師須能調整原先固定於程式的完整階段教學／分類提示詞，不只是附加低優先補充。因此新增「教師AI試用 → 編輯〔階段〕模型提示詞」modal，選既有Llama3、Breeze、Qwen3、Qwen2.5 Omni設定，直接編輯兩份已填入現有內容的文字：AI教學與回饋提示詞、分類標註提示詞。儲存及還原都立即生效於本課、所選模型及階段的新學生分析與教師試用；不另設測試發布流程。教師實際測試仍使用作答區模型選單的選定模型，可先選模型再開編輯器。

原始教學文字移至embedded `Configuration/CaseAnalysis/system-prompts.json` 作初始預設，不重新產生臨床預設；自訂完整文字儲存在既有課內append-only規則版次的model_prompts。未自訂的四階段system及FeedbackRequirements與搬移前逐byte一致。新完整提示詞是生效的教學指令，會取代該模型／階段原臨床指令，不是被舊指令壓住的補充；原逐項分類編輯器及「各模型共用補充」仍分別保留，相容舊資料。

後端載入所選profile與課程規則組合Ollama請求。模型連線／transport／取樣、JSON schema、原文定位／驗證、固定ABCD、證據及隱私防護仍由平台負責。教師不直接改host或格式schema。Raw仍沿既有語言-only及暫存記憶，這次編輯範圍為ABCD，不自動注入Raw。

GET／PUT `/api/courses/{course}/case-analysis/rules/prompts/{stage}/{profile}`；GET回version、stage、modelProfile、teachingPrompt、classificationPrompt、usingDefault。PUT送expectedVersion及兩欄，或useDefault=true只還原該組。實際teacher可寫，本課TA沿原staff讀權；學生／跨課拒絕，非active課程不寫；共用版本409避免覆蓋其他分類／共用補充／模型設定。每欄最多12000 UTF16字元／48000 UTF8 bytes，兩欄非空、不允許錯誤surrogate／多餘控制字元／保留傳輸標記。合計保存上限500KiB，DB保護512KiB。儲存前依選定profile檢查完整system＋最短作答仍可入模；長作答仍受原完整請求預檢與token限制。

Migration047只新增規則model_prompts（舊row為{}）及訊息model_profile（舊row為NULL），後者與原內容一起不可變。新學生／assistant訊息保留profile，避免相同model tag對應不同主機／transport時重試選錯；歷史NULL不猜profile，沿舊相容回查。既有prompt_snapshot／rule_version保留完整有效提示詞，重試不用最新規則。B評語重整與重複標註修復也沿該輪教師指令；自訂B可要求多個不同「原文→碼」對照，真正機械重複及schema仍檢查。教師文字用長度frame保存，內含說明標題／舊補充marker不會誤解析。

介面會警示未儲存內容，切模型／階段／身分／離頁取消過時請求；儲存不自動呼叫模型、不清輸入作答、不重算舊結果。還原一組不影響別課／模型／階段。先前「只能補充、不能改原階段教學文字」由本段取代；固定格式及資料安全邊界保持。

## 2026-11-30 清除舊獨立繳交，正式作業只留彙整（現行）

使用者明確要求刪除先前各階段獨立繳交紀錄。已於目前7173對應DB一次性交易刪除2筆case_formal_submissions及4筆case_formal_review_events；兩表現為0筆。保留1份case_formal_packages、4個階段快照及1筆整份審閱，所有ABCD分析／AI回饋、課程、成員、其他作業、成績、規則及audit資料保持。

教師移除「舊階段繳交紀錄」入口，正式操作只顯示整份彙整及AI草稿。學生一般回饋不再顯示空白的舊單階段交件區塊。舊資料表／唯讀API及無效深連結處理保留相容性，舊寫入HTTP409不變，不重建舊資料、不把草稿當作繳交，也不將失效舊連結自動跳到其他版本。此節取代前文「舊phase資料持續保留」的現行效力，保留舊日期決策脈絡。

這是明確授權的目前環境資料清除，不寫成會自動刪其他環境資料的Migration；不新增一般刪除API或放寬既有歷史保護。

## 2026-11-30 教師AI試用保留對話、教學規則直接生效（最新更正）

依使用者本輪明確更正，取代先前「測試專用、確認才套用」構想：右側教師AI試用保留ABCD階段、AI對話及每次選模。一般本課教師／助教可以建立及送出Raw，學生及跨課不得建立或送出；登入及實際課程／功能授權、回覆前重驗、限流、所有人隔離與暫存生命週期保持。刪除仍只清本人暫存，退選後也能清除。管理工程入口保留，詳細封包／錯誤診斷仍需Administrator＋engineering=true＋本課staff，不因恢復教學對話開放。

沿現有課內版本化教學回饋／分類標註補充modal及逐項分類編輯器；儲存後直接生效於本課同階段學生下一次分析及教師試用，不新增測試草稿／發布／套用流程。按鈕明示「儲存並套用至本課」，說明跨模型共用本課同階段規則、其他課程不受影響。歷史回饋／原prompt快照及重試保持當時版本，不重算舊作答。

各模型仍沿各自profile、transport、token與相容性設定；教師編輯的是受保護system之下的教學補充及分類規則，不直接改連線／schema／parser／原始system基底。Raw仍只套既有語言指示，不注入ABCD教學補充；若未來要調整Raw system或逐模型獨立教師規則，須另行定義。本輪沒有新增這類編輯器或資料庫欄位。

## 2026-11-30 教師AI試用靠右試排（現行）

依使用者本輪指定，教師功能列「學生作答歷程」保留左側主入口，「教師AI試用」保留功能並靠同列最右側；只用既有flex及logical auto margin調整排列，窄螢幕沿原頁籤捲動。未移除教學試用或改權限／預設選取／鍵盤順序，後續排版仍可依教授／Paladin討論微調。

## 2026-11-30 學生各階段共同題目

A／B／C／D學生作答區上方顯示使用者指定：「問題一：請依照以下案例分析架構進行作答，並形成個案概念化」。沿原階段標題、撰寫指引及輸入框，不更改模型system或案例內容；未提供的住院案例正文不自行填入。彙整選版改為自動內嵌純文字，見整份繳交規格。

## 2026-11-30 Paladin 審查補強（現行）

課程教學頁保留「學生作答歷程」與「教師AI試用」。查閱先選學生，整份正式／學生AI草稿／舊phase唯讀共用同一學生；草稿ABCD切換不重選，正式快照可切ABCD但一次整份評語／確認完成／退回。精確歷史package連結跨草稿檢視後仍保留指定版；離開舊phase深連結時才清除舊phase目標，不混顯兩種版本。

每階段新增「編輯教學規則」modal，兩欄獨立補充AI回饋與分類標註；原分類定義／關鍵字逐項modal另保留。僅本課教師可寫，TA維持原讀權，學生／跨課／封存寫入拒絕。每欄2000 UTF-16字元／8000 UTF-8 bytes；共用expectedVersion，競態409，不覆蓋另一類設定。留白沿既有提示；完整API及版本保護見[交付](paladin-review-2026-11-30.md)。

046擴充既有append-only規則版本，teaching_guidance保留四階段雙欄，catalog_version保留分類內容來源；教學編輯不改既有catalog wire。新輪附低優先JSON補充；prompt_snapshot、rule_snapshot與rule_version保存當時內容，重試不讀新規則，B重整只帶同輪feedback補充。system基底、JSON schema、解析／原文驗證、防護及各模型profile不能由教師補充取代。

Raw及請求／效能診斷移管理後台「AI工程測試」（/admin/ai-testing）；Administrator仍須本人教師／TA及啟用課程，明確engineering=true才回傳工程細節。普通教師仍有ABCD教學試用與模型選擇，學生及普通教學畫面沒有Raw／工程細節。既有Raw語言規則／LangChain暫存保持，工程工具與API未刪除。

學生隱藏額外系統階段核對，不刪AI原文／標註／歷史；撰寫指引原本即預設收合，繼續保持。未送草稿僅同頁記憶，重新整理不恢復。這些規則取代下方較早「教師頁內Raw及封包」敘述，舊日期保留。

> 2026-11-27 會議更正：ABCD各自作答／AI分析，學生到「彙整繳交」選四份完成版次，一次交件；教師只對整份評語、確認完成或退回。舊分階段交件歷史及URL唯讀保留，舊寫入API停用，不再列待辦；Migration045與完整操作／相容規則見[整份繳交](case-analysis-packages.md)。以下舊日期說明保留時間脈絡。

> 2026-11-26 UI 用語更新：目前顯示名稱以[用語規範](terminology.md)為準。「正式提交／已接受」改為「正式繳交／已確認完成」；學生、課程成員、課程負責人依角色區分，分類介面使用「分類標籤／分類說明」，成績使用「公布」。本文較早日期、截圖與測試識別碼保留歷史脈絡；API／狀態值、權限、資料與 AI 提示詞不變。

2026-11-26 最新頁籤名稱：「學生作答歷程」／「教師AI試用」；僅名稱調整，原角色與流程保持。

2026-11-26 最新命名：教師第二個主頁籤為「教師AI試用」，取代先前「教師 AI 驗證」；操作與權限保持。

## 2026-11-26 首頁個案分析活動與待辦（現行）

正式交件及審閱整合至Overview原近期活動與待辦：首次／重交／接受／退回事實各保留，草稿／一般AI分析／comment排除。活動時間倒序，完整歷史modal可查所有授權學期，每頁預設5可調整；各項含課程、A–D、正式版、時間，教師看學生／學號，適用時顯示審閱人及原因。待辦獨立投影最新stage版，學生returned／教師submitted，active課程；閱讀不完成，重交／接受／退回自動轉移，不移除歷史。

沿用041／044，不新增狀態表或Migration；舊returned_at／by／reason無對應event時讀一次，不假造時間。歷史可讀有權限active／archived且啟用個案分析的課程，服務端有效成員／grading TA／學生POV／學期篩選；學生只本人。精確版本deep link、最新returned修正、舊版唯讀及無效目標拒絕，返頁／focus重查，pagehide清資料並在BFCache重驗。新增介面／控制有中英資源，原首頁一般功能保留。詳[交付規格與Demo](case-analysis-dashboard.md)。

2026-11-26 命名更新：教師第二個主頁籤改為「教師 AI 驗證」，取代先前「AI 教學練習」名稱；操作與權限保持。

## 2026-11-26 教師工作區以學生參與優先（現行）

實際教師／TA使用「學生參與狀況」「AI 教學練習」兩個主頁籤，移除原右上「學生作答與提交」按鈕。有學生審閱權時進入頁面預設第一頁，載入既有名冊／正式交件／AI草稿／使用統計；尚未進本人練習，不建立Raw session或讀本人階段歷程。沒有審閱權的TA第一頁停用，不因UI調整擴權。

第二頁進教師本人的階段作答（初始A），內有原作答／回饋／AI對話測試子頁籤。本人模型名、教學練習提示及分類維護留在此頁，學生參與頁不混入本人作答導覽。重新點目前主頁籤不重設內容，離開未送草稿或Raw仍需原確認，取消保持內容與原頁。

一般學生及教師學生POV仍用原學生工作區，預覽唯讀，不顯示教師主頁籤。教師review與本人practice資料／授權繼續隔離；無API、Migration、Prompt、模型或統計算法變更。此節取代前面以右上按鈕進教師審閱的現行入口描述。

## 2026-11-26 個案分析正式交件全班名冊（現行）

教師「學生作答與提交 → 正式提交」改為全班交件名冊加右側選定學員正式作答。名冊包含本課active學生，即使從未使用AI或沒有提交也顯示。每人A–D摘要及目前階段以最新正式版本判定「未交／待審閱／已接受／已退回」，AI草稿不算正式交件。本階段現班統計：已交=待審閱+已接受，未交與已退回分列；已退選但有同課正式版本者另列歷史學員，不算現班人數。已交置前、未交置後，可依姓名／學號搜尋及狀態篩選；篩選不改全班總計。桌面左右、手機上下，名冊內可捲動。

點選未交者右側顯示姓名／階段與尚未正式提交，不借用其他人作答或提供接受／退回操作。選定已交者保留正式版本歷程、比較、評語、接受及退回；切至學生AI草稿沿同一選定學員。重複點目前學員保留未儲存評語。名冊由既有正式提交API的students欄位提供，僅同課教師／grading授權TA可讀，不依賴statistics權限；學生回傳空名冊、預覽唯讀與其他原授權保持。無新Migration、AI／Prompt／成績或真實交件異動。

## 2026-11-26 正式版本評語、接受與退回（現行）

教師評語獨立於退回。最新正式版本提供「儲存評語」（1–2000字、狀態不變）、「接受此版本」（評語可空白）及「退回修改」（原因必填）。submitted→accepted→returned，或submitted→returned；accepted與submitted均需教師退回才能重新提交。已退回的最新版本仍可追加評語，不能直接再接受；學生修正後另建新正式版本。接受不代表自動給分或發布成績。

沿用本課教師／具有grading權限助教及WritableView，學生只能讀本人評語與處理紀錄，跨課／學生代審／教師學生預覽／封存寫入拒絕。044擴充既有狀態並新增append-only case_formal_review_events；作答／AI回饋／模型／Prompt／規則快照不可變，歷史評語／接受／退回事件不可覆寫或刪除。評語／接受以requestId冪等，退回保留原API與同理由重送行為。既有returned欄位保留，升級不偽造歷史事件。

## 2026-11-26 教師學生作答與直接交件（現行）

教師「學生作答與提交」提供正式快照及本課學生AI草稿唯讀查閱，後者按學員／A–D五份續載；這是使用者新授權，取代早期教師草稿禁讀。學生回饋區選#N後直接正式提交給老師，作業關聯收在本課選填項；不同未送草稿以警告／確認隔離，不阻擋選定快照，也不混入／清掉該修改。詳[交付與權限](case-analysis-2026-11-26-review-and-submission.md)，既有資料及正式版本保護保持。

## 2026-11-24 分類定義文字列舉（現行）

指引旁分類不再使用方塊按鈕外觀，改為粗體階段名稱＋頓號分隔代碼及名稱；文字項目仍可滑入／聚焦／點選查看定義，Esc關閉。沿用前輪整合位置與師生範圍，不改AI分類或回饋的未提及判定。

## 2026-11-24 階段指引與分類定義合併（現行）

作答區的階段問題／撰寫指引直接包含分類定義標籤：條列重點旁一欄，窄畫面上下排列，不再在composer下方重複一張參考卡。教師可展開四階段，學生與教師學生預覽維持目前階段。只顯示課內啟用分類，標題hover／focus讀定義、click聚焦長文、Esc關閉返回；收合或離開作答亦清除tooltip。來源說明、草稿、模型Prompt與分類結果不變。

## 2026-11-24 Raw語言偏好（現行）

Raw每次僅額外提供回覆語言system：使用當次提問語言，或明確指定的回覆語言；中文採臺灣繁體zh-TW。取代早期「無任何應用System Prompt」設定，仍不帶教學／階段／分類背景。它不進入LangChain聊天buffer或DB，但納入完整請求容量預檢；原暫存多輪、角色／Session隔離及正式A–D提示與統計保持。教師實際請求dialog可以核對語言指示；不是保證模型必定遵守。四profile保留相容設定，84聚焦後端＋4隔離DB＋24 dialog Vue及VS含Vite通過。

2026-11-23 歷程：正式各階段改為單層「每份作答＋配對回饋」清單，跨全部已授權舊session，#N篩選前按日期定義。舊房間select改「模型篩選／全部模型」，取實際歷史reply.modelName、request fallback或未記錄模型，與下一次提交模型分離。移除restart/session導覽，closed completed可copy進當前作答，active尾筆retry及正式／角色保護保持。只改Vue投影、無DB／API／Prompt／模型設定變動，Raw仍獨立多輪。詳[輪次](feedback-rounds.md)。

2026-11-20 撰寫指引：教師／TA「教師階段說明」可展開四階段全文及核心問題表；學生作答區可查當前指引與對照，Raw不顯示。共用Configuration/CaseAnalysis/stage-guidance.json，明示尚待原教材核對；正式AI及B評語重整帶當前面向／撰寫重點，不視為事實／必填清單或新分類。原system方法與課內規則保持，A/C/D新v8、Bv10，新作答生效、舊歷史不重寫。503後端、436Vue、Chrome9及VS建置通過；無新Migration。

2026-11-20 容量修正紀錄：Migration043將正式annotations上限提高128，長文32–128有界分句由模型回固定slot並轉回原文範圍陣列，防止同處標註迴圈占滿輸出；模型仍負責語意分類，不強迫有碼。缺欄等結構不完整明確拒收，短文機械重複最多一次fresh重做，舊稿及壞回覆不再送模型。舊歷史不重寫；當時A/C/D提示v7、Bv9。ABCD分類工具位學生文章下，版本歷程側欄。模型配置、Raw及正式token額度不改；詳[評估](ai-tuning/03-evaluation-results.md)。

2026-11-20 現行：AI分析與正式提交分離，教師不再讀學生全部AI逐輪草稿；舊紀錄本人仍可查。學生直接進A階段，Raw／模型測試限staff；課內規則版本實際影響後續schema／Prompt，舊歷史快照不變。Migration041–042及[交付／Demo](case-analysis-2026-11-19-corrections.md)取代下方較早可全草稿審閱／學生測試選模的現行效力。

# 課程個案分析五模式：交付與維護

## 2026-11-19 本人回合垃圾桶

學生formal／教師與TA本人practice可將某輪及配對回覆移到垃圾桶，確認後從一般歷程與比較隱藏，可切垃圾桶還原。教師review其他學生仍只讀；trash保留歷史、revision祖先及正式統計，不是永久刪除。原始作答／模型／PromptVersion／效能／annotations不重寫，full History只新增可選trashedAt。

POST `stages/{stage}/messages/{userMessage}/trash`／`restore`沿現有登入、學生POV、course Access和owner／stage／practice界線。Live pending409、expired可整理但不收晚reply，closed本人session在active課可整理；trashed不可重試或作新revision來源。040新增nullable user欄位，舊資料NULL，audit僅識別碼。詳[角色](role-permissions-spec.md)與[輪次](feedback-rounds.md)。449後端、351 Vue、48 Chrome及VS含Vue通過，040實際已套用且舊資料指紋保持，唯一7173部署。

## 2026-11-19 保留分句並核對全部 ABCD

正式每輪outputRequirements強化逐片段、完整脈絡的ABCD範圍檢查：不只找目前階段，保留實際碼，明確錯置才misplaced並說明目前及真正階段；必要背景與合理多碼保留，不確定待確認。B長文評語重整帶首輪Status避免漏掉錯置，不重分類。原分句候選、各profile及完整教授system保持，A/C/D prompt版本20261119-v5、B為20261119-b-v7；舊歷史不重寫，需新提交。僅為模型指令與狀態傳遞，不是準確率或臨床驗證。

學生作答新增「複製到輸入框」，沿既有修訂流程，詳[回饋輪次](feedback-rounds.md)。438後端、332 Vue、38 Chrome及正常VS含Vue通過，唯一7173已更新，無Migration。

## 2026-11-18 師生輸入區逐次選模

教師／TA／實際學生均可在提交按鈕旁選一個既有模型；只影響本人下一次提交，正式回合沿model_name保存實際模型，retry仍需原模型／版本。Raw每次Send選模型、同一LangChain對話保留，切換不清草稿或history，各pair暫存模型標記，仍不入DB及正式統計。覆寫較早teacher-only及Raw切模清空說明；學生預覽仍唯讀，學生不取得教師診斷／請求彈窗。四profile與原有Prompt／容量均保持。DB411、Vue301、Chrome34與VS建置通過，唯一7173已更新；詳[操作／限制](ollama/model-selection.md)。

## 2026-11-17 教師模型比較與回饋循環修正

課內教師／TA本人新增本次聊天模型下拉，學生／預覽無此權限；四個現有profile獨立載入，不更動他人或環境預設。正式新回合保存實際model_name、保留既有歷史及草稿；retry用原模型／提示，換模型是新提交。Raw選模確認清除再建session，仍LangChain暫存完整多輪、不加app system、不寫DB或正式統計。

僅Omni聊天改為Qwen role delimiters＋api/generate raw=true，實際prompt可在本人請求彈窗查閱。長B機械循環最多再整理一次評語，保留首輪有效標註，失敗不存assistant；Bv5，其他階段v3。舊B失敗須新提交，不用新版偷偷重試。原長度／授權／登入檢查保留，其他profiles容量未放寬。驗證406後端、301 Vue、32 Chrome及VS建置通過；無Migration，詳細[選模說明](ollama/model-selection.md)。

## 2026-11-17 模式頁籤／容量／安全診斷

五模式改tablist／tab／tabpanel，手機橫向捲動，左右／Home／End只移焦點、Enter／Space啟用，既有未存提醒保留。本人課程教師／TA當次錯誤可看安全分類原因及失敗請求，學生／學生POV／降權不提供；不回任意服務本文、thinking或stack，頁面外不保存，舊錯誤不重建。

bytecap與估計token分開：Omni使用24000bytes、基本CJK估2tokens／字及512tokens傳輸預留；其他模型保留原12000bytes及UTF8保守算法。仍扣輸出預算、8k字限制、不裁字、不丟完整Raw history，Stage只送本輪。估算不是精確模型tokenizer。合成2125中文字五段已完整送模型（4031prompt tokens／stop），未用真實病例。以下舊12KB描述對Omni由本節取代，其他模型不變。

合法JSON仍可能有重複評語／錯碼；本輪不新增分段分析或自動品質判定。Vue288、Chrome30、隔離DB394及舊資料升級通過，無Migration。

> 後續更新：038已加入回饋輪次sidebar、原始作答修訂關聯／次數、任兩版學生原文diff及逐回覆效能dialog。舊量測維持NULL，Raw仍不持久化。現行操作與新增驗證見 [回饋輪次交付](feedback-rounds.md)，下列037為前次實作紀錄。

更新：2026-11-16；開發站 https://localhost:7173。只以去識別化合成內容測試，不代表臨床資料／IRB／教學品質認證。

## 1. Git來源與實際重用

舊分支`codex/pre-vue-ollama`，commit **66b67953e070e2c45244b7c176566703c444f1fd**。`b4da694`將一般聊天與單次TA評閱分開，`75c58af`含原始四階段內容。舊版及現版均使用 **LangChain.Core 0.17.0**，沒有升級套件。

重用`ChatMessageHistory`、`ConversationBufferMemory`與Human/Ai角色保留方式，不使用0.17.0不相容的`WithHistory()`。舊Buffer其實被SessionStore截成40則，Window只保留近期、Summary為應用自寫摘要且加system；因此Raw沒有直接沿用該store／HTTP Session／summary。現有資料存取為Npgsql＋SQL Migration，並無EF Core，本次不另外引入ORM。

## 2. 五模式與Provider

| 模式 | Memory／Prompt | DB／正式統計 |
| --- | --- | --- |
| 純AI聊天（無教學提示詞） | 每user/course/randomID各自ConversationBufferMemory；完整成功user/assistant順序，無應用system | 不寫DB、不計入 |
| 病前功能 | 本人本課該階段DB歷程＋專用system | 持久化、計入 |
| 疾病病程 | 同上，階段互不混用 | 同上 |
| 功能評估結果 | 同上 | 同上 |
| 心理社會條件 | 同上 | 同上 |

新增透明`IOllamaClient.ConversationAsync`，共用原`SendAsync`HTTP transport。Raw與Stage同模型、同`AssessmentSampling`（temperature、seed、top_p、top_k、num_ctx、num_predict），不修改三份profile或既有Assessment／Feedback路徑。新路徑不加全域system／語言限制、不加schema或格式重申、不執行summary、不捕捉diagnostics／inspection，thinking及敏感exception內容不外傳。Stage明確傳server system；Raw只傳user/assistant。Raw可能不使用繁體中文，符合baseline用途。

`CaseChatPrompts`從66b6795無分數教學模板抽離，版本 **legacy-66b6795-chat-v1**。保留各階段分析範圍、證據／推論、不補造案例／不過度診斷；修正舊校名、舊stateless-only限制與通過／解鎖措辭，以支援同session多輪。這是明示適配，非宣稱舊提示已獲客戶核定。原`AnalysisStageInstructions`評分契約不改。

## 3. Raw記憶生命週期與隱私

- 後端`RawChatSessions`是process-local registry，**每個entry各有一個LangChain Memory**，沒有跨人共用單一memory。查找同時比對登入user、course、random ID；猜他人ID404。
- 前端只送本次content及session route ID，不接受前端角色、system、歷史或學生ID。成功human/assistant一次加入buffer；失敗草稿留前端，不製造假assistant。
- 前端內容只在Vue記憶體；不寫localStorage、sessionStorage、IndexedDB、cookie或後端HTTP Session。Raw沒有歷史GET恢復API，也不建立CaseAnalysisSession／Message、持久summary、cache、教師統計或應用內容log。
- 新頁／重新整理／切回Raw建立新ID。清除／離開取消inflight、清空前端及server Memory，晚回覆不可補回；模式切換、路由、關頁有未保存提醒。BFcache返回不恢復Raw，四階段則重讀DB。
- `pagehide`同步清本地並用keepalive DELETE嘗試釋放；**關頁刪除不能保證送達**。斷線／強制關閉時依20分鐘閒置回收（每分鐘掃描），服務重啟亦清空。
- 預設每人3個／全站200個context。新配置429時提供明確確認的「清除本帳號的暫存聊天並重新開始」，只清本人所有課程／分頁，不清他人，亦不自動中斷其他分頁。
- Raw推論完成前再次驗證帳號、修課、課程狀態與開關；中途退選、停權、封存／停用即拒絕晚回覆並移除記憶。本人清除可在退選後執行。

## 4. History與模型Context上限

原始Conversation History與當次LLM Context分開看待。預設單則8,000字、回覆16,000字，context12,000 UTF-8 bytes＋role開銷，並扣除既有模型輸出token預算。這是**保守估計，不是精確tokenizer／模型容量保證**。

超限明確413，原history保留，不偷偷window、摘要或截斷。Raw可清除另聊。2026-11-17依使用者修正：Stage每輪僅送目前階段system與本次作答；歷次學生／AI原文仍完整保存DB供輪次、diff、查閱及統計，不再送入模型。Stage context檢查只計本次輸入，超限需縮短作答，另開session不增加容量。Raw LangChain仍送本次聊天完整多輪。保留原文不表示任何長度都可一次送入模型，不新增向量DB或長期記憶。

## 5. 資料庫與統計

**037_case_analysis_chat.sql**新增：

- `courses.case_analysis_enabled`預設false，既有課opt-in。
- `case_analysis_sessions`：課程／學生／stage／practice、active/closed、開始／活動／完成時間與sequence。相同組合僅一active。
- `case_analysis_messages`：原始content（含前後空白）、role、sequence、狀態、replyTo、modelName、promptVersion、attempt token與lease。Trigger保護內容／身分／版本不可變；assistant只可連同session user，replyTo／sequence唯一。System不作學生可見訊息保存。

學生提問先短交易保存pending，**不持有交易呼叫LLM**；成功後再短交易重查授權、保存assistant。失敗仍保留原user與通用failure code，不存上游error body。Lease過期可重試，attempt token拒絕舊慢回覆；並行送出409，同requestId／成功retry不重算。只允許最後一則未完成提問重試，否則可開始新session。重新開始只關閉舊session，無聊天刪除API。課程開關先鎖exclusive row，避免並行SHARE升級死鎖。

統計可由DB重新計算：學生訊息＝正式user數（含AI失敗），AI成功回覆＝已保存assistant數，完整往返＝有唯一assistant且user completed的提問數。失敗只增加提問，重試成功只算一次往返。各階段、全課合計、最後互動時間均可查。Raw、教師／助教practice完全排除，沒有互動次數換成績。

## 6. 師生操作與授權

學生：課程 → 左側「個案分析 AI 助教」→ Raw或四階段。階段重新整理／登入可恢復；Raw不恢復。教師：同入口可本人試聊（practice明示），點「學生紀錄與統計」查看全名冊（含0次）、分階段／全課合計，再選學員、stage、session讀完整對話。歷史退選學生仍列教師查閱；學生退選後不可存取。封存課程只讀。

TA必須具本課statistics能力才可看正式紀錄。課程擁有者在課程設定啟用／停用，停用不刪歷程。學生不能指定他人ID讀取。所有API在`/api/courses/{course}/case-analysis`，含configuration、settings、stage history/send/retry/restart、Raw create/send/delete、教師records；沿用登入／CSRF，配置／送出／重試每帳號20次/分鐘、body64KB及字數限制。UI隱藏不是授權。

## 7. 現有課程與部署

Public已交易套用037，001–037完整。沿用兩門既有「個案分析課程A」及「個案分析課程 B」，沒有建立平行課程。兩課`115上`等義正規化`115-1`、啟用模組並留audit；IDs、名冊、教材、作答及成績不變。未種假聊天或正式互動次數。

Development工具在`tests/PortalSmoke`：首參數專案root，再用`--case-chat-demo-preview`／`--case-chat-demo`／`--case-chat-demo-audit`，搭配既有`ConnectionStrings__Portal`與Development環境。Preview不寫入；本次apply2課，audit0待改，再跑0修改。只有完全沒有個案課時，才從既有教師教學群體建立可重入示範課。

## 8. 驗證

- Vue **57檔208/208**；Chrome **12/12**，其中5個case chat流程涵蓋1440／390、Raw三輪、刷新新ID、BFcache、卸載遺失／429明確恢復、教師查閱／設定；另7個既有教材、首頁、作業評分／全班發布流程。
- 後端一般 **280通過／45條件式DB略過**；另啟用隔離PostgreSQL後完整 **325/325、0略過**。包含真LangChain48則buffer、角色、隔離、清除、expiry、Raw實際controller不建DB／統計、Stage失敗／去重／lease／撤權／並行設定及既有作業測驗。
- 真正036舊課／名冊／已發布83分fixture升級037及重跑，protected fingerprint不變；課程啟用／等義學期轉換重跑亦保留名冊／成績。所有group_test schema已刪。
- 三profile wire tests驗證Raw無應用system/schema、Stage明確system、參數相同、診斷啟用仍不擷取、thinking／敏感錯誤不外傳。原有assessment／feedback測試保留。
- 真實Ollama合成傳輸：**兩輪Raw（4則記憶）＋一輪Stage成功**，沒有DB寫入、內容不輸出。這不是模型教學品質／Prompt效果驗收。
- 標準Visual Studio MSBuild含Vite成功。唯一7173正常bin/Debug、頁面200、新bundle、11組case-analysis路徑，未登入401。未跑所有歷史E2E；專案無獨立TypeScript設定，Vue由Vite編譯。
- 全DB回歸最初發現兩個舊CourseUnitTests沒有採HTTP Web JSON大小寫，修正fixture後全過；升級fixture缺必填weight亦已補。審查發現的中途撤權、刷新孤兒記憶、空白重試、並行開關死鎖均有重現失敗再修正的回歸。

## 9. Ollama與基礎設施限制

唯讀`/api/show`、`/api/version`實查：目前Breeze `ycchen/breeze-7b-instruct-v1_0`，Ollama **0.40.11**，模型有非空System、template引用System與model parameters。**應用不注入System不代表模型沒有預設指令**。[官方API](https://github.com/ollama/ollama/blob/main/docs/api.md)、[官方Modelfile](https://github.com/ollama/ollama/blob/main/docs/modelfile.mdx)說明messages、system、template與context參數。

沒有遠端主機／代理管理權限，無法確認其OLLAMA_DEBUG、body logging、APM、備份／swap／crash dump政策，不宣稱全部基礎設施不可能留資料。應用未新增request-body或Npgsql敏感參數logging。Raw是單process記憶，多節點需另決定路由／生命週期，不偷偷用Redis／DB持久化。

正式案例、Highlight、評估重點／規準、回饋語氣深度、通過條件及PHI/IRB治理仍待客戶提供；未新增自動分數、過關、排名或品質量測報告。

## 10. 主要修改檔案

- `Services/CaseAnalysisChat*.cs`、`CaseChatPrompts.cs`：持久對話、重試、統計與舊prompt適配。
- `Services/RawChatSessions.cs`、`CaseChatBudget.cs`、`CaseChatException.cs`與`Options/CaseChatOptions.cs`：暫存LangChain與限制。
- `Services/OllamaClient.cs`：單一transport的透明ConversationAsync。
- `Controllers/CaseAnalysisChatController.cs`、`Models/CaseAnalysisChatModels.cs`／`RawChatModels.cs`、`Program.cs`：API、DI、角色／速率。
- `Database/037_case_analysis_chat.sql`、`CoursesController.cs`／`PortalModels.cs`：課程開關、相容模型與安全刪除。
- Vue `CaseAnalysisChat.vue`、`CourseDetailView.vue`、`courseNavigation.js`及對應單元／E2E測試。
- `tests/PortalSmoke/CaseChatUpgrade.cs`／`CaseAnalysisDemo.cs`／`CaseChatLiveCheck.cs`：升級、啟用與合成真實傳輸工具；README、Ollama與.ai交接文件。
