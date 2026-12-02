> 同日後續使用者更正：教師AI試用恢復AI對話，課內規則儲存後直接套用學生後續分析；工程封包／詳細診斷仍管理員限定。下列為Paladin任務交付當下紀錄，最新政策見[chat規格](case-analysis-chat.md)。

# 11/27 Paladin review 差異盤點與交付

本輪僅處理 CSMU 專案。盤點基準：2026-11-30 的 main 工作區；HEAD `b61eb37`（2026-11-25），11/27 至今無新 commit，168 筆未提交／未追蹤項目。星期五成果存在工作區，不能只看 commit 判斷未完成。修改前已保存本輪文字基準，不 reset、不覆蓋前輪成果。

## 修改前盤點

| 需求 | 開始前狀態 | 實際證據／差距 |
| --- | --- | --- |
| 3.1 ABCD 同一份作業 | 已完成 | 045 packages + 四階段快照；CaseFormalPackages，無需重建 |
| 3.1 各階段作答／AI 回饋／歷史 | 已完成 | stage sessions/messages、feedbackHistory、分類與左右版本比較 |
| 3.1 整份交件、審閱、退回重交 | 已完成 | package service/API/constraints、整份 review events、教師名冊 |
| 3.2 舊資料相容及來源關聯 | 已完成 | 041/044保留唯讀；045不虛構回填，source UUID＋不可變快照 |
| 4.1 學生為主、跨視圖不重選 | 部分完成 | 整份名冊已完成，但 AI 草稿另選學生，初始選取與模式轉換需統一 |
| 4.1 選學生後切 ABCD 正式內容 | 需補強 | 草稿可切階段，整份快照原為四個展開區塊；可用小幅頁籤整合 |
| 4.2 評語、接受、退回、歷史 | 已完成 | 既有狀態及 append-only 審閱；不新增重複狀態 |
| 4.3 工程與教學分離 | 與會議衝突 | 教師AI試用內仍有 Raw「AI 對話測試」及工程診斷；需移管理入口 |
| 5.1 固定 ABCD | 已完成 | AnalysisStageCatalog，無需通用階段 CRUD |
| 5.2 分類定義／關鍵字維護 | 已完成 | 042課程版本、Rules API、逐項編輯 modal、停用及快照 |
| 5.2 獨立維護教學回饋及標註規則 | 部分完成／缺口 | 可改分類項目，但無分階段回饋補充與分類補充欄位 |
| 5.3 系統／模型／schema 保護 | 已完成基礎 | 原 CaseChatPrompts、profile設定、JSON schema及server驗證不可交教師全段編輯 |
| 5.4 儲存、生效、版本／課程隔離 | 分類已完成；教學規則缺口 | 沿用既有rule_version及prompt_snapshot，不另造平行版本系統 |
| 5.5 AI 與正式評分界線 | 已完成 | 無新增自動評分，確認完成不是合格或成績公布 |
| 6.1 切階段保留草稿 | 星期五已完成 | stageDrafts同頁記憶保留；已分析作答DB保存；不宣稱未送文字已持久化 |
| 6.2 學生回饋精簡 | 需補強 | PhaseAlignmentNotice額外系統核對仍顯示；保留資料但學生隱藏 |
| 6.3 輔助資訊不壓過作答 | 已完成，保留並回歸 | 原 CaseStageGuidance 的 details 預設收合；不把既有功能算成本輪新增 |
| 7 多模型、標註、版本diff、權限 | 已完成／需回歸 | 沿既有流程，針對新規則／入口驗證不退化 |
| 開發人員專用角色 | 待確認 | 目前只有既有Administrator與課程角色；先用管理入口＋課程授權，不自行新增角色制度 |
| 教授正式教材與教學效果 | 待教授確認 | 原有來源／未驗證提示保留；程式測試不等同臨床品質驗收 |

本輪實作與最後驗證結果將更新於下方，主規格沿用既有 `case-analysis-packages.md`、`case-analysis-chat.md` 與角色權限文件，避免另建重複產品規格。

## 最終需求對照

| 需求項目 | 任務開始前狀態 | 本次處理內容 | 最終狀態 | 驗證結果 |
| --- | --- | --- | --- | --- |
| 3.1 一份包含固定 ABCD | 星期五完成 | 沿用045整份快照、獨立stage分析，未另建Assignment或狀態系統 | 完成，無需重做 | 隔離DB整份來源／完整性；Chrome師生完整流程 |
| 3.1 各區塊草稿、AI回饋與歷程 | 星期五完成 | 保留DB分析版本、原文標註及左右版本比較 | 完成，回歸 | Vue歷程／diff／分類測試，DB訊息及快照指紋 |
| 3.1／4.2 整份交件、評語、退回重交 | 星期五完成 | 沿用原packages與append-only審閱事件 | 完成，無新增狀態 | Chrome首次→退回→改B→重交→確認完成，舊版及四事件保留 |
| 3.2 相容舊作答、版本及來源 | 星期五完成基礎 | 新046只擴充規則表；新增舊規則非空升級／rerun檢查 | 完成 | 045→046非空升級，舊規則／prompt／訊息指紋一致 |
| 4.1 以學生為主、跨ABCD不重選 | 部分完成 | 將共用學生選單置於檢視及階段切換上方，含未交名冊；整份快照加ABCD頁籤 | 本次補強 | Vue同學生跨正式／草稿／舊紀錄及階段；Chrome補充案例見下 |
| 4.1 指定歷史正式版本 | 已有精確深連結 | 修正切草稿／階段後保留指定package；舊phase連結離開時清除舊目標，避免雙畫面 | 本次補強 | 精確舊版、無效目標拒絕與舊URL切換回歸 |
| 4.3 工程測試與教學分離 | 衝突：教師試用有Raw | Raw移至管理後台「AI工程測試」；一般教師保留階段／模型教學試用 | 本次新增入口及授權補強 | 普通教師／學生拒絕工程路由；Admin仍需本人課程；一般課程無Raw或封包診斷 |
| 5.1 固定ABCD | 已完成 | 保留固定目錄，無新增階段CRUD | 完成，無需修改 | 原階段與schema測試 |
| 5.2 教學回饋與分類標註可分開維護 | 缺少獨立補充欄位 | 新增每課每階段兩欄modal；原分類項目／關鍵字逐項編輯保留 | 本次新增 | 欄位獨立保存、階段／課程隔離、舊分類儲存不洗掉補充 |
| 5.3 保護system／schema／模型調校 | 原有基礎 | 補充是有界JSON資料，不能替換system／角色／transport／schema／驗證器 | 本次補強 | 四profile mock payload；受保護原始檔與本輪基準一致 |
| 5.4 保存、生效、版本、修改紀錄 | 分類已有版本 | 同一append-only規則表擴充，沿rule_version／rule_snapshot／prompt_snapshot；audit只留版本／階段metadata | 本次新增 | 新輪套用、重試沿原快照、並行衝突409、teacher限定、TA／學生／跨課拒絕 |
| 5.4 未設定／清空保持既有行為 | 原版須相容 | catalog_version分離分類內容來源與共用規則版次；舊NULL維持舊版號，教學編輯不重序列化舊catalog | 本次補強 | 舊saved-default精確prompt、教學新增／清空、四profile wire回歸 |
| 5.5 AI與正式評分界線 | 已完成 | 未加入自動評分、分類覆蓋率計分或改成績簿 | 完成，無需修改 | 原正式審閱／評分測試；人工臨床驗收仍需教授 |
| 6.1 切階段保留未送文字 | 星期五完成 | 同頁stageDrafts保持；不宣稱重新整理可恢復未送草稿 | 完成，保留原範圍 | Vue階段切換、DB已分析版本保存 |
| 6.2 精簡學生回饋 | 部分完成 | 隱藏學生額外PhaseAlignmentNotice；保留AI原文／標註／來源紀錄；請求診斷限定工程 | 本次補強 | 學生主畫面、package及舊phase；教師reader保留核對功能 |
| 6.3 作答優先、指引收合 | 已完成 | 維持原預設收合，無新主題或大型版型重設 | 完成，無需重做 | Vue原details未帶open，桌面／手機流程 |
| 7 模型、版本diff、授權、中英文資源 | 已完成基礎 | 不改模型profile、原語言規則與Dashboard中英資源；補相關回歸 | 已保留 | 全Vue及一般後端；四profile mock，無真實LLM品質宣稱 |
| 8 未定案視覺設計 | 尚待討論 | 只做學生選擇層級、頁籤、modal、管理入口 | 留待後續 | 無自行更換整體配色／設計語言 |
| 9／10 驗證、文件 | 需本輪驗證 | 隔離DB、非空升級、Chrome、正常VS流程及持久文件同步 | 見驗證紀錄 | 未以commit message替代實際驗證 |

## 資料庫及API

沿用Npgsql及專案既有版本化SQL migration機制，未引入EF或平行資料層。046在既有 `case_classification_rule_versions` 新增：

- `teaching_guidance jsonb NOT NULL DEFAULT '{}'`：固定四階段的兩個補充欄位；資料庫要求object且序列化總長度上限66000 bytes。
- `catalog_version integer NULL`：分類內容來源版號；NULL是既有row自己的version。新分類儲存取新version；僅教學補充更新保留原來源版號。

沒有修改既有規則、作答、AI回饋、正式快照或審閱事件。046已套用7173對應資料庫；前後比對13張既有資料表指紋（規則表排除新增欄位），資料保持。未回填虛構歷史或改學生答案。

既有 `GET /api/courses/{course}/case-analysis/rules` 回傳新增 `teachingGuidance`／`catalogVersion`；既有分類PUT保留補充內容。新增 `PUT /api/courses/{course}/case-analysis/rules/teaching/{stage}`，body為 `expectedVersion, feedbackGuidance, classificationGuidance`，回傳整份RuleSet。每欄最多2000 UTF-16字元／8000 UTF-8 bytes，允許換行及tab，其餘控制字元／錯誤surrogate拒絕；並行版本不合409。

原Raw及請求診斷API不刪除。Raw需平台Administrator且實際本課教師／TA；封包／錯誤細節還需明確 `engineering=true`。一般教師仍可驗證ABCD教學規則及選模。Admin資格不等於能讀任意課程或學生。

新 `/admin/ai-testing` 前端入口整合既有管理後台；須明確選本人授課／助教且啟用個案分析的課程，重新驗證會員資格。切課、離頁、身分變更會清空目前畫面並取消過時請求。Raw沿既有暫時LangChain記憶／逾時及語言指令，不套用課內教學規則，也不轉為DB歷程。

## 提示詞分層與相容性

教師新增的兩欄是補充既有規則，不是直接編輯整段System Prompt。回饋補充只指導回饋，分類補充只指導判讀；輸出JSON、原文證據／offset／解析驗證、Prompt Injection防護、模型相容profile及教學基底保持。分類代碼／名稱／定義／關鍵字仍由既有分類modal維護。

新輪次先取既有模型／階段system及catalog來源，再附標示為低優先序資料的JSON補充。B評語重整僅從該輪不可變prompt_snapshot取得同輪feedback補充，不讀最新規則、不重分類。rule_version保留共用版本，catalog_version只防止教學編輯意外改寫舊catalog wire。清空補充可恢復原基底；重試沿原快照。沒有重新生成臨床預設提示詞。

這是權限、資料及輸出格式保護，並非宣稱自然語言可以保證模型永不受注入影響；既有結構驗證仍有效，教學／臨床正確性需人工確認。

## 主要修改檔案

| 檔案 | 用途 |
| --- | --- |
| `ClientApp/src/components/CaseAnalysisChat.vue` | 學生主選擇、精確版本與視圖切換、教學試用／工程隔離、學生核對簡化 |
| `CaseFormalPackages.vue`、`CaseFormalSubmissions.vue`、`StudioFeedback.vue`（同components目錄） | 正式ABCD頁籤及學生額外核對顯示限制 |
| `ClientApp/src/components/CaseTeachingRules.vue` | 每階段雙欄補充指引modal |
| `ClientApp/src/views/AiDiagnosticsView.vue`、`StudioAdminView.vue`、`ClientApp/src/main.js` | 已授權課程選擇與管理工具入口 |
| `Models/CaseClassificationRuleModels.cs`、`Services/CaseTeachingRules.cs`、`CaseAnalysisChat.Rules.cs` | 輸入驗證、補充分層及共用版本儲存 |
| `Services/CaseAnalysisChat.Turns.cs`、`CaseFeedbackText.cs`、`OllamaClient.cs` | 新輪prompt組裝、原快照重試與B回饋補充 |
| `Controllers/CaseClassificationRulesController.cs`、`CaseAnalysisChatController.cs` | 補充API與工程授權界線 |
| `Database/046_case_teaching_guidance.sql` | 相容新增規則補充及catalog來源版本 |
| `tests/AiTeachingAssistant.Tests/CaseTeachingGuidance*.cs`、`CaseEngineeringAuthorizationTests.cs`、`CaseAnalysisTeachingGuidanceTests.cs` | payload／版本／權限／DB回歸 |
| `tests/PortalSmoke/CaseChatUpgrade.cs` | 非空045→046與rerun、舊規則／訊息／prompt指紋驗證 |
| 對應Vue測試、`ClientApp/tests/e2e/studio-paladin-review.spec.js` | 同學生／歷史／工程入口／modal與Chrome合成驗證 |
| `.ai/agents.md`、`.ai/elearning.md`、`.ai/history.md`、既有chat／packages／角色／Ollama文件 | 現行規格、交接與歷史同步 |

## 驗證紀錄

- 後端／PortalSmoke建置：各0錯誤、0警告。
- 全部一般後端：454通過；112個DB opt-in略過（無測試連線的普通輪次）；不是112項失敗。
- 獨立 `group_test_*` schema：101項相關測試通過、0略過；涵蓋整份繳交／事件、教學規則、授權及模型選擇。與454可能重疊，不相加稱總數。
- 非空036至046分段升級、045→046舊規則資料、rerun與指紋通過；finally已刪除測試schema。
- Vue全套：77個檔案、539項通過。最終Chrome：20項通過，包含桌面1440／手機390、原整份生命週期、教師學生導航、管理入口／權限、同學生跨檢視／階段、歷史精確連結、舊phase切換及兩欄modal。沿既有Chrome安全旗標，API全攔截，不使用真實模型或學生資料。合成手機modal與桌面審閱截圖已視檢。
- Vite build通過；既有bundle >500KB提示仍在。專案為JavaScript Vue，沒有獨立TypeScript型別檢查命令；未虛報tsc通過。
- 交叉審查已修：舊saved-default catalog wire相容、精確歷史package保持、舊phase deep link卡住視圖；均有回歸案例。
- 正常Visual Studio/MSBuild含Vite成功。7173啟動前實查無服務；沿原bin隱藏啟動PID8496，只監聽指定環境。login200、匿名rules／packages／Raw401、stderr 0 bytes。最終diff check通過（既有換行格式提示不屬失敗）。

## 仍待確認／未驗證與風險

1. 教授／Paladin仍需驗收補充教學指引與正式分類的臨床品質、視覺排版；本輪沒有呼叫真實LLM，也沒有代學生正式繳交或代教師審閱。Mock驗證的是送入正確內容、歷史與權限，不是模型必定依從或分類必定正確。
2. 目前課內整份作答沿用星期五「每學生每課一條整份版本序列」。若同一課未來要多個獨立個案／週次作業及截止日，需明確定義，不在本輪自創多Assignment實體。
3. 尚無開發者專用角色，工程入口保守使用既有Administrator＋本課教師／TA。是否建立較細開發權限待決策；不因此讓普通教師失去ABCD教學試用。
4. 未送出文字目前只在同頁記憶體保留；重新整理後恢復未送草稿仍是額外需求。已分析內容與正式快照持久化不變。
5. 046是相容新增欄位，但服務必須先套用migration再啟新版；已完成現有環境升級。其他人拉取後仍應沿README正常遷移流程。
6. Raw應用不寫DB並不保證外部Ollama／代理／主機沒有記錄；沿既有基礎設施限制。所有模型profile、原始system、分類目錄／撰寫指引及Dashboard中英文資源保留，本輪沒有擴建全站多語框架。
7. main有大量前輪未提交修改，未commit／push，也未清除其他目錄或變更無關HR系統。未宣稱舊規格Raw／教師預覽E2E全套通過。

## 本週Demo驗收

1. 學生進啟用個案分析課程，在A／B各寫未送文字，來回切換確認保留；分別取得四階段AI分析後，查看各自歷程與版本差異。
2. 彙整繳交四份完成版本，少一階段不得交；一次正式繳交。
3. 教師「學生作答歷程」選學生，再切正式ABCD／AI草稿與階段，確認不用重選人；查看整份狀態與原AI回饋。
4. 教師退回一次；學生只改B、重新選四階段重交；教師整份確認完成；雙方首頁活動仍有兩次交件、一次退回及確認完成。
5. 教師到「教師AI試用」，選階段，分別調整兩類補充；新分析套用新版本，舊分析仍是舊快照；原分類項目另開modal。
6. 普通教師不見Raw／工程診斷；具課程資格的管理員從管理後台進「AI工程測試」，選本人課程後測模型／封包；不同課不能冒用。

