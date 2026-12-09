# 時間軸分類辨識數與增減箭頭

**需求與設計：** 使用者選擇簡化方案：每份 AI 作答顯示辨識數量與相較前一版的上升／下降／持平箭頭。以既有 distinct 有效分類數（分子）作為數量，不加百分比走勢圖。延續既有階段外框與簡單 Bot，數字紅底白字，箭頭同色，不以綠紅評價成績。數字與箭頭作為同一小標籤，完整時間／日期／正式繳交列、原地切階段保持。

**比較定義：** 精確同課、同作業、同學生、同階段的建立序號 n 與 n−1；使用全部版本，不只目前分頁。兩版皆已完成且有有效 coverage 時依 Identified 顯示 ↑／↓／→。第一版、未知／失敗／等待或前一版未知時不顯示箭頭，不跳過未知版。已完成0仍為0；未分析顯示 —，hover／選取詳情解釋狀態。保留歷史快照計數；模型或分類設定可能影響變化，數字不是分數或學習成效。

**資料契約：** CaseLearningTimeline 增 optional Attempts；每份 CaseLearningTimelineAttempt 包含 MessageId、Stage、Number、CreatedAt、Status、TrashedAt、Coverage。沿現有全ABCD scope、canonical排名及ReadLearningCoverage，批次查已保存結果，不新增LLM／schema，不輸出原文。舊Buckets／AttemptTimes相容；新資料用messageId作key，不能以時間戳配對分頁資料。同時刻不同版本保持獨立。舊回應沒有Attempts時仍呈現既有時間軸、不猜數字。

**方案取捨：** 上一回合提出每份badge或百分比折線；本次使用者明確選擇數量＋箭頭。root採保留Bot與44px標記、垂直小數字標籤的實作，維持原日期欄、padding與視窗位置；必要時在不改資料的前提微調圖示尺寸。

## 任務與驗證

- [x] 資料：Models/CaseLearningModels.cs、Services/CaseAnalysisChat.LearningHistory.cs；新增隔離DB測試，驗完整4階段／多頁、同時刻ID、快照／重複標籤／0／未知／刪除、課程／作業／學生／practice隔離及既有時間桶相容。共用計數不另寫公式。
- [x] UI：CaseLearningTimeline.vue與其單元測試；按stage+n−1比較，精確ID選取，數字↑↓→及未知、第一版、同時刻、不同stage、重載／分頁及既有legacy行為。保持44px標記、日期對齊與綠色留白；不新增模型資訊介面。
- [x] 瀏覽器：studio-case-learning.spec.js合成fixture加Attempts，桌機／手機驗數字箭頭、同日多份、階段切換保持viewport、正式事件與日期、0與未知。截圖視檢，不登入真實學生。
- [x] 整合：獨立後端及前端相關測試、正常build，核對既有7173程序後hidden重啟；ready／login／匿名API與asset hash。同步.ai及個案規格，不commit/push，不正式部署。

沿本工作目錄既有大量未提交成果修改，不建立遺漏現有成果的乾淨worktree；不重置檔案、不寫真實答案／秘密至文件。模型提示詞及設定不變。
