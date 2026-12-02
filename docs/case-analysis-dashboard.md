## 2026-12-01 首頁待辦分流（現行）

教師及具批改權助教的上方主要統計依序顯示「個案分析待審閱」、「一般作業待批改」、「課程問答待回覆」及授課數。個案分析卡片置於第一個位置；有待審閱時直接連至目前最新待辦的指定學生／繳交版審閱畫面。待審清單獨立放於主要統計下方，沿用既有 CaseActionItems、分頁與精確版本路由，不新增審閱模組。

`GET /api/case-dashboard/teaching-summary` 支援既有 courseId、term／year／semester，回傳 `ordinaryPending`、`casePending`、`unansweredQuestions`、`caseReviewUrl`。同一 SQL statement 計算三項；以有效登入者／課程成員及角色檢查，僅 active 課程；學生與學生體驗不取得教師統計。一般作業只讀既有 submissions／report_submissions：正式非練習、評量非草稿，最新快照尚無評分，或未退回且未填分數的檔案作業；TA grading 限制排除此範圍及個案待審，但保持原可回覆課程問答。問答只含未鎖定、尚未正式回覆且沒有回應的討論。一般作業與個案套用不同來源，不將個案包再加進一般待批改數。

個案數與清單共用既有 Tasks 投影：每課／學生最新 submitted 包才是待審閱；教師私人評語草稿保持 submitted，故不改計數；accepted 及 returned 未重交均排除；重交產生新待辦。原單階段歷史不列待辦。`GET /api/case-dashboard/tasks` 另提供全查詢範圍 `firstTaskUrl`，不受目前分頁影響，用於刷新主要卡片的有效連結；目前頁面項目仍使用原 items／total 合約。統計失敗明示待確認，保留成功載入部分，避免以零假裝成功。

活動仍只投影首次／重新繳交、正式確認完成與退回事件；私人評語草稿不加入活動，不刪改已處理歷史。沒有新增 DB 欄位／Migration、通知、排程或狀態機。前端聚焦回歸 16 項通過；實際後端／完整建置與 Chrome 驗證由本次主流程統一執行與記錄。

> 2026-11-27 會議更正：ABCD各自作答／AI分析，學生到「彙整繳交」選四份完成版次，一次交件；教師只對整份評語、確認完成或退回。舊分階段交件歷史及URL唯讀保留，舊寫入API停用，不再列待辦；Migration045與完整操作／相容規則見[整份繳交](case-analysis-packages.md)。以下舊日期說明保留時間脈絡。

# 個案分析正式交件：首頁活動與待辦（2026-11-26）

## 完成範圍

| 需求 | 現行行為 |
| --- | --- |
| 學生活動 | 僅本人首次正式繳交、重新繳交、確認完成及退回修改；含課程、A–D名稱、正式版、時間、適用審閱者／原因 |
| 教師活動 | 具課內教學／grading審閱權的課程，同上並顯示學生姓名／學號；statistics限制不阻擋grading讀權 |
| 學生待辦 | 每課／學生／階段最新正式版為returned才列出，帶回指定原文修正；待審閱不是學生待辦 |
| 教師待辦 | 最新正式版submitted才列出，區分首次／重交並計數；讀取或僅儲存評語不算完成 |
| 完成轉移 | 退回移除教師待辦並建立學生待辦；重交反向轉移；確認完成後雙方該項均無待辦 |
| 活動保留 | 歷史從不可變正式快照與append-only審閱事件讀取，完成待辦不刪事件；同一輪可保留先確認完成後退回 |
| 歷史查詢 | 原首頁近期活動混合既有課程訊息；查看全部活動開啟個案分析歷史對話框，倒序、預設5筆、可選5／10／20／50及分頁 |
| 精確導向 | 歷史固定course/student/stage/submission；教師待審對應人與版；學生待修正只接受最新returned，過時／錯誤目標拒絕 |
| 權限 | 伺服器以登入actor、有效成員、course_role與TA grading限制篩選；學生只本人，preview不提升權限，跨課無資料 |
| UI | 沿原PortalActivity、PortalPanel及Overview待辦，保留一般作業、成績、課程、公告、行程、收合及頁數；桌面／深色手機驗證 |
| 語言 | 本次新增內容及活動／分頁控制有zh-TW／en集中資源，首頁語言選單切換；不宣稱整站其他既有頁面已翻譯 |

## 資料及API

**無新Migration、資料表或狀態寫入。** 沿用041正式版本、044審閱事件與既有FK／不可變保護。每個formal row的submitted_at代表實際交件；version=1為首次，version>1為重交。accepted／returned從review_events讀取，comment不入本次活動。044以前有returned_at／returned_by／return_reason但無returned event的舊正式版，只讀一次已記錄退回事實；不捏造接受時間、不回填假事件、不按最新status反推完整歷史。

- `GET /api/case-dashboard/activities`：正式活動分頁。
- `GET /api/case-dashboard/tasks`：目前待辦分頁與精確total。
- 兩者支援view=student／teaching／all、courseId、term／year／semester、page=1、pageSize=5（最多50）。SQL參數化；同一statement計算total／頁面，時間倒序與穩定事件鍵排序。
- 原`GET /api/portal-feed`保留既有類型，新增case_submitted／case_resubmitted／case_accepted／case_returned及caseActivity metadata。新case id用來源前綴事件鍵避免碰撞，舊類型id仍原UUID字串，原url保持。首頁不傳送作答正文、AI回覆、Prompt或分數。
- 歷史僅讀仍有存取權且已啟用個案分析的active／archived課程；待辦僅active。課程停用或失去權限時不再列出，不刪DB資料。首頁近期依既有學期篩選；全部個案活動不套首頁當學期，可查所有已授權學期（仍保留明確課程篩選）。
- 確認完成／退回修改／重交仍走原正式作答API，沒有平行狀態機或新增自動評分。

## Deep link與瀏覽器生命週期

連結使用section=case-analysis、caseView=review／formal／write、student、stage及submission UUID。`view=teaching`清除預覽狀態，實際課程角色仍由伺服器判定，學生不會因此取得教師權限。CourseDetail依目標重新掛載，query切換沿未送草稿離開確認。

學生歷史僅正式快照與配對AI回饋，不混入最近AI草稿或可提交輸入框。錯誤／他人／不同階段版本顯示拒絕，不回退到最新作答。教師舊正式版仍不可確認完成／退回修改；最新待審才可操作。學生修正連結先驗最新returned及可寫，帶原文與其AI來源版本到composer；不自動呼叫模型或交件，正常分析後才能選版正式交件。

回首頁、視窗focus或pageshow時重新查待辦／活動，沒有背景推播／輪詢。pagehide清除活動、名冊與正式快照並取消舊請求；BFCache回來重驗API授權，歷史連結仍保持指定版本且不額外讀學生私人stage歷程。API沿全站Cache-Control:no-store。身分／視角／學期變更清畫面，遲到回應不混用。

## 主要檔案

- Services/CaseDashboardProjection.cs：共用授權與歷史／待辦SQL投影，metadata白名單。
- Controllers/CaseDashboardController.cs、PortalFeedController.cs：分頁API與既有混合活動。
- OverviewView.vue、PortalActivity.vue、PortalPanel.vue：首頁待辦計數與近期活動／全部活動入口，保留原功能。
- CaseActionItems.vue、CaseActivityItem.vue、CaseActivityHistoryDialog.vue：待辦、活動內容、歷史modal及分頁／空狀態／錯誤／生命週期。
- caseDashboardLocale.js、caseDashboardTarget.js：中英資源及受限目標解析。
- CourseDetailView.vue、CaseAnalysisChat.vue、CaseFormalSubmissions.vue：精確版導向、退回修正與快取還原保護。
- CaseDashboardTests.cs及相關Vue／Chrome tests：真實隔離DB狀態流程、授權與合成瀏覽器驗收。

## 驗證結果

- **63後端整合通過**：包含59 CaseAnalysisChat相關及4原PortalFeed，實際隔離PostgreSQL流程驗首次→退回→重交→接受、雙方待辦轉移、四活動保留、讀取不完成審閱、comment不變決策、legacy去重、時間排序／分頁、學生／TA／教師／跨課／preview／封存／學期。
- **221 Vue通過**：新活動與雙語、分頁／計數／失敗與遲到回應、精確舊版／未授權拒絕／最新退回修正、BFCache清除重驗，以及原分類／正式版／首頁功能。
- **24 Chrome通過**：師生1440淺／390深完整流程（需求1–12）、四歷史及精確第一版、分頁／英文、快取恢復、不同學生／教師模式拒絕，並回歸原首頁、正式交件、teacher tabs、學生預覽及刪除來源保護。
- 首輪新Chrome曾因點操作後未等待儲存成功就導航而取消合成AJAX，已改成驗正式狀態成功後再導航。原首頁回歸曾抓到近期活動筆數標示被簡化，恢復「本頁N則」後通過。生命週期新測試先紅再修；沒有以放寬授權或刪除斷言過關。
- 非空036→044升級／rerun／指紋與原快照保護通過，group_test獨立schema於finally清除；沒有真實學生資料／模型呼叫。
- C#隔離建置及原Visual Studio含Vite建置通過，diff check通過；既有前端chunk>500KB提示保持。JS專案無獨立tsc指令，未宣稱另做TypeScript檢查。

## Demo順序

1. 學生完成AI分析並正式繳交第一版；回首頁看首次活動，不列待修正。
2. 教師首頁點個案分析待審閱，確認學生／A–D／第一版；單純閱讀後回首頁仍有待辦。
3. 教師填原因退回；回首頁教師待辦消失，學生首頁出現待修正與原因。
4. 學生點前往修正，改原文、取得AI分析並正式繳交第二版；學生待辦消失，教師待辦標示重新繳交。
5. 教師接受第二版；雙方待辦皆清空。
6. 查看全部活動，核對接受第二版、重交第二版、退回第一版、首次第一版四筆；點退回第一版仍看第一版唯讀。
7. 切English驗新內容，調分頁；以其他學生開同一歷史連結應被拒絕。

## 限制與風險

既有Vue沒有共用i18n框架，本次集中資源覆蓋新增功能與其控制，不做全站翻譯。活動中的課程／學生／教師名稱沿現有帳號目前名稱，文字理由為原已保存值；既有缺漏資料不偽造。首頁不是即時推播，其他分頁操作後以返回或focus刷新。草稿、一般AI分析、模型品質、成績簿與自動評分不在此範圍。
