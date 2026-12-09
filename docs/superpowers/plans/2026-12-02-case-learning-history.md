# 全班統計與個別學生學習歷程 Implementation Plan

> **For agentic workers:** 使用 superpowers:executing-plans 或 subagent-driven-development，先處理不受待確認範圍影響的共用計數；不可自行把課程紀錄冒充指定作業紀錄。

**Goal:** 教師可由全班統計進入學生事件時間序列、各階段分析版本與原文／回饋／Diff。

**Architecture:** 從既有正式繳交／審閱事件及 AI 版本查詢出唯讀投影，不建立重複歷程資料、不呼叫 LLM。使用者已確認同課多份作業與既有 Npgsql；沿用 assignments 表，在 sessions/packages 加 nullable assignment_id，所有讀寫、統計與連結依課程／作業隔離，舊 NULL 保留未指定範圍。

**Tech Stack:** ASP.NET Core 8、Npgsql 8、Vue 3；使用者明確確認沿用 Npgsql／SQL，不引入 EF Core。

**Spec:** 使用者 2026-12-02 全班學習歷程統計與個別學生檢視兩項要求，以及同課多作業／Npgsql 的明確回覆。

## 已確認限制

- 現行 ABCD sessions 與 packages 是課程／學生範圍，沒有 assignment_id；只有停用寫入的舊單階段正式繳交有可選作業關聯。
- 專案目前沒有 EF Core／DbContext。已詢問是否沿用現有 Npgsql 批次彙總，或引入 EF Core。
- 新個別頁需與全班頁連結；兩頁必須用同一明確範圍，禁止以課程數據充作同課各作業數據。
- 統計需課內 teacher 授權，學生視角不得取得全班／個人草稿資料；不可借用 TA 正式審閱權擴張草稿權。
- 正式繳交按整份 package 每列計一次；重新繳交是 version>1；退回只計正式 returned event；教師暫存評語不入正式事件線。
- 現有已繳交＝待審閱＋已完成，與這兩個摘要重疊，需明示，不將五個欄位相加。
- 同一 user message 的失敗重試更新原筆，不是新版本；既有紀錄無法還原每次失敗嘗試的完整明細，禁止補造。
- revises_message_id 代表選取的修改來源，不能證明文字變更。相同內容換模型需呈現為再次分析；不同內容只描述內容差異，不推測學習成效。
- 沿用既有 HistoryRanks 穩定建立順序及版本編號，排序在模型／已刪除篩選前計算。
- 模型優先同輪 assistant 實際 model_name，再用原 user model_name；缺值顯示未記錄。若投影需要 model_profile，從現有不可變來源讀取，舊 NULL 不猜測。
- 分類有效性及 distinct 與既有 Badge 相同，依版本 ruleSnapshot；涵蓋率=identified/total，分母0顯示不適用，不偽造百分比。未完成分析保持尚未分析。
- 提示「分類涵蓋率僅供觀察，不代表正確率、成績或學習進步／退步」；分類設定或模型不同會影響數字，不做排名或趨勢好壞判定。

## 使用者後續確認與範圍

- [x] 同課需要多份個案作業，沿用課程既有 individual assignments 作識別；不另外建立重複作業／歷程表。
- [x] 沿用 Npgsql／SQL 批次 aggregation。
- [x] 049 migration：session/package nullable assignment 複合 FK、scope 唯一性、不可變身分、版本／來源／審閱約束；舊資料保留 NULL，不自動指派到新作業。
- [x] API query assignmentId；畫面 URL assignment。缺省是舊版未指定，非法／外課 ID 錯誤不能回退。學生只能寫已發布且開放期限內的作業；歷史可讀，教師可審閱 closed 作業。
- [x] scoped WithAssignment workflow，歷程／retry／revises／trash／package source／submit／review／draft 全部明確隔離；既有課程級提示詞仍共用。

## 執行

- [x] 先補與前端一致的伺服器分類計數純函式及測試；29 項先紅後綠及獨立 review 通過。
- [x] 範圍確認後定義 DTO、固定查詢數與分頁／同版資料一致性；不得逐學生／逐版本呼叫服務形成 N+1。
- [x] 全班摘要、學生明細及個別事件／版本列表，重用 Badge、版本內容、AI 回饋與 Diff。
- [x] 各範圍／角色隔離、重試不增版本、相同內容跨模型、快照分類變化、深連結、晚到回應及手機驗證。
- [x] 建置、單一既有7173驗證、更新 .ai/spec/history；無 commit/push，無真實資料代寫。

## 個別歷程投影與驗收依據

- 正式事件取 package.submitted_at（version=1 初交／>1 重交）及 published review 的 accepted／returned。先完成後退回的兩個事件都保留，同時間依 sequence_no 保持事件順序；不納入私人評語暫存或初次決定前的舊 comment。
- 分析版本欄位：不可變 messageId、stage、historyNumber、createdAt／completedAt、status、trashedAt、revisesMessageId、modelName／modelProfile、ruleVersion／promptVersion、coverage、內容關係及精確版本目標。
- 跨 session 的 historyNumber 沿原排序 m.created_at、s.started_at、s.id DESC、m.sequence_number、m.id；連結使用 message ID，不能用顯示版號作主鍵。
- 相同文字以同範圍、同學生、同階段原文完全相等判斷。parent 存在仍須比較文字；無 parent 只描述與前輪差異，不推定修改意圖。model/profile 與 prompt/rules 變化分開顯示，不宣稱是控制其他條件的模型比較。
- 原文、回饋及 Diff 按需讀取；Diff 兩端均須同範圍／學生／階段及有效教師授權。現有 AnswerRevisionDiff 可重用，但目前沒有直接比較兩個 UUID 的深連結契約，需要明確新增，不能借用舊正式 submission 入口。
- 一次批次查詢正式事件、另批查分析版本，避免把四階段與審閱事件交叉 join 造成次數膨脹；全班頁只取摘要和最多每學生四筆最近分析快照，不載入所有歷史答案。
- 驗收涵蓋同 ID 重試、同原文新 ID 跨模型、相同 model tag 不同 profile、parent 零差異、歷史分類快照／零分母、同時間穩定排序、已刪除與分頁、初交→完成→退回→重交、拒絕跨範圍 Diff 及撤權後資料清除。

## 驗證完成

驗證：645 項全 Vue、545 項一般後端通過（153 DB opt-in 未啟用）；另 141 項相關隔離 DB／分類／權限／Dashboard 回歸全過，包含 11 項新學習歷程、7 項 scope／非空升級測試，與一般套件有重疊不相加，隔離 schema 已清除。67 項適用 Chrome 全過（新流程6、既有彙整／Badge／Paladin49、case-chat10、品牌2），桌面／手機四張截圖已視檢。2 項依賴已停用 view=preview 的舊 E2E 保留但不列本次適用集合；既有鍵盤測試改用實際教師與 B 頁籤。首次失敗分別為文案期待未更新、合成 review 缺 created_at 及 restore 時鐘差，已逐因修正並重跑；未放寬產品約束。

獨立 scope／品牌 review 覆核完成，正常 VS/MSBuild 含前端與 diff check 通過，保留既有 bundle 大小提示。已套用 049，12 張現有資料表 fingerprint 前後一致，舊 assignment_id 全為 NULL。核對原唯一7173 PID24612專案路徑後正常重建，原 bin hidden 重啟為 PID20724；login200、新匿名端點401、JS 路徑／SHA256 與成品一致、stderr 空。未另開服務、寫入真實作答／代交／代審、呼叫 LLM 或 commit/push。重啟清除 Raw 暫存，持久歷史保持。
