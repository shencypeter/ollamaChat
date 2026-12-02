# UI 用語正規化與繁體中文在地化交付（2026-11-26）

本輪依臺灣大專院校的教學情境調整顯示文字。完整標準與例外見[用語規範](terminology.md)。保留既有未提交工作；下方異動清單依本輪開始時的工作區文字比對，不把前輪所有 Git 差異都計成本輪成果。

## 修改前後與頁面

| 修改前 | 修改後 | 適用頁面與語意 |
| --- | --- | --- |
| 課程擁有者 | 課程負責人 | 課程清單、成員與設定；仍是原 owner 專屬權限 |
| 管理教授 | 平台管理員 | 帳號說明與初始化頁；不更動角色識別值 |
| 學員／學生混用 | 學生／課程成員 | 修課者稱學生，混合教師、助教與學生的名單稱課程成員 |
| 歷史學員 | 原修課學生 | 繳交情形名單；不推定所有人都是退選 |
| 學員檔案 | 學生資料／教材互動紀錄 | 區分基本資料頁與互動紀錄頁 |
| 登入工作區、課程工作區、單元工作區 | 登入系統、課程內容、單元內容 | 登入、導覽與瀏覽器標題 |
| 正式提交／重新正式繳交 | 正式繳交／重新繳交 | 學生交給教師；聊天與 AI 分析仍使用送出 |
| 接受此版本／已接受 | 確認完成／已確認完成 | 師生審閱、名單、歷史、Dashboard；accepted 值與流程不變 |
| 交件名冊／正式版本歷程 | 作答繳交情形／歷次繳交紀錄 | 全班概況與正式繳交版本選單 |
| 關聯作業 | 對應作業（選填） | 原本選填的同課作業對應 |
| 編碼徽章／分類圖例／B 全類 | 分類標籤／分類說明／B 全部分類 | 原文分類、說明對話框、階段選取 |
| 顯示／隱藏全部標註 | 全部加上底線／清除底線 | 明確表示只控制底線，不會移除分類標籤 |
| 正式考試／檔案繳交作業 | 課程考試／檔案作業 | 課程、單元、成績與作業頁；檔案格式限制保持 PDF、20 MB |
| 發布成績／發布得分 | 公布成績／公布得分 | 成績總覽、公布狀態、教師操作、匯出標題與後端錯誤 |
| 回饋模板／稽核軌跡 | AI 回饋範本／操作紀錄 | 平台管理頁、導覽與後端訊息；Ollama 專有模型模板不改 |
| 個案分析全部活動／已授權課程 | 個案分析活動紀錄／有權查看的課程 | Dashboard 完整歷史與範圍提示 |
| Accepted by instructor / Accepted | Marked complete by instructor / Marked complete | 沿用既有英語資源；不使用 Passed 暗示合格 |
| S1、S3、S3a、T1–T4、A1–A6 顯示編號 | 以功能名稱呈現 | 登入、案例／教師／管理頁、回饋錯誤標題及瀏覽器標題；程式識別欄位、規格與測試名稱保留 |

## 主要檔案與用途

- `ClientApp/src/main.js`、`App.vue`、`utils/courseNavigation.js`：路由顯示標題、帳號選單、麵包屑與導覽名稱，不改 URL。
- `components/CaseFormalSubmissions.vue`、`CaseFormalRoster.vue`、`CaseStudentDraftHistory.vue`：繳交、教師確認完成、退回及原修課學生用語。補充確認完成不代表評分合格或自動公布成績。
- `components/PhaseAnnotatedAnswer.vue`、`PhaseAlignmentNotice.vue`、`CaseAnalysisChat.vue`、`ReplyDiagnostics.vue`：分類標籤、分類說明、底線操作與 AI 回覆效能名稱；不改分類規則或原文。
- `utils/caseDashboardLocale.js`、`components/PortalActivity.vue`：同步既有繁中／英文事件、狀態與提示文字，保持原語系鍵值與事件類型。
- `views/CoursesView.vue`、`CourseDetailView.vue`、`UnitWorkspaceView.vue`、`components/CourseRoster.vue`、`CourseTools.vue`：課程負責人、課程成員、學生與單元內容。
- `views/AssignmentView.vue`、`ReportAssignmentView.vue`、`components/ExamManager.vue`、`TeachingPanel.vue`、`GradebookPanel.vue`、`OfflineExamGrades.vue`、`utils/gradebookView.js`：繳交／交卷、檔案作業、評分與公布成績狀態。
- `views/LoginView.vue`、`StudioAdminView.vue`、`TeachingStudioView.vue`、`components/StudioFeedback.vue`：移除可見設計編號，改用平台管理員、AI 回饋範本、操作紀錄及學生名單。
- `Controllers/`、`Services/`、`Program.cs`：只改明確的回應／檢核顯示字串。`Services/FormativePrompt.cs` 只調例外訊息，原提示詞原文不變。
- 既有 Vue 與 Chrome 測試：同步畫面預期；「我的首頁」改從帳號選單明確定位，保持原操作與版面斷言。
- README 與相關規格／操作文件：加入目前用語與規範連結；保留較早日期的決策脈絡。

## 驗證

| 驗證 | 結果 |
| --- | --- |
| 全部 Vue／JavaScript 單元測試 | 73 檔、494 項通過 |
| 一般後端測試 | 434 通過、99 個需 PostgreSQL 的案例依原 opt-in 條件略過 |
| 獨立 PostgreSQL schema 下的相關測試 | 96 通過、0 略過；涵蓋個案繳交／審閱／Dashboard、課程單元、分組、形成性回饋、考試登分等相關測試組，含部分一般測試，不與 434 簡單相加 |
| 既有資料升級 | 沿既有 helper 驗證非空資料至 044、重跑與資料指紋；只操作授權的 group_test_* schema，finally 已清除 |
| 個案分析 Chrome | 16 通過：桌面／手機、教師預覽、診斷、標籤、名單、評語／確認完成／退回、首頁完整歷史與精確版本連結 |
| 首頁／課程／成績 Chrome | 6 通過：師生首頁、帳號選單、成績、1440／390px 與淺／深色版面 |
| 額外介面檢查 | 合成登入／管理／教師頁於 1440／390px：標題、S1／A6／T1–T4 移除、無水平溢位；已視檢手機管理頁、英文歷史、教師待辦及成績頁截圖 |
| 前端 production build | 通過；沿用既有大於 500 KB 的 bundle 提示 |
| Visual Studio 實際 MSBuild 流程 | 通過，含 C# 與 Vue；使用既有 VS 內建 npm 設定，不改專案建置設定 |
| 相容性差異檢查 | 46 份前端程式的 AST 除顯示文字外相同；19 份 C# 的差異限顯示字串，SQL、原始提示詞、Models、Configuration、Migration 及 Vue 路由均保持 |
| 唯一 7173 | 登入頁 200、未知 API 404 並顯示繁中錯誤、匿名待辦 API 401；stderr 為空 |

測試過程曾出現未同步名稱及舊 S3a 預期，以及帳號選單「我的首頁」定位不唯一；修正共用元件與測試定位後重跑通過。一般 CLI 建置先遇既有程序鎖 DLL，之後又因 shell 的 npm 查找失敗；改用實際 Visual Studio MSBuild 流程驗證成功，未藉此修改埠號或開新站台。

沒有操作真實學生作答、教師評語或模型服務。本輪未跑其餘不相關的資料庫整合案例與全部 Chrome 歷史情境；不以程式測試宣稱模型或臨床判讀通過。

## 語意與風險

- 「確認完成」是原教師審閱動作的新顯示名稱，不是收件、自動評分或合格認證；原 submitted／accepted／returned 與再次繳交限制保持。
- 沒有新增 Migration，沒有改寫既有資料、歷史答案、AI 回覆或評語。已儲存的原文可能仍含舊用詞，不批次改寫。
- 既有 ABCD、臨床定義、教學分類規則及 AI 系統提示詞保持；「案例」教材與「個案分析」專業名稱依原模組區分，不擅自合併，教授若希望統一可另定規範。
- 沿用既有英文資源範圍，不宣稱這次已新增全站英文翻譯。框架自動產生的欄位驗證文字與專家診斷代碼仍依既有機制，不改 API 的驗證結構。
- 「原修課學生」不等於一律退選；「檔案作業」不表示已支援 Word／PPT；課程成員含教師／助教，不改學生人數計算。
- 7173 重啟會清除自由聊天的暫時記憶，資料庫歷史保持。沒有開其他埠、commit 或 push。

## 本輪完整異動清單

以下依本輪開始時的工作區文字比對，共 120 個檔案，包含程式、相關測試與文件。

### 前端頁面、元件與資源

- `ClientApp/src/App.vue`
- `ClientApp/src/components/AssignmentEditor.vue`
- `ClientApp/src/components/CaseAnalysisChat.vue`
- `ClientApp/src/components/CaseClassificationRules.vue`
- `ClientApp/src/components/CaseFormalRoster.vue`
- `ClientApp/src/components/CaseFormalSubmissions.vue`
- `ClientApp/src/components/CaseStudentDraftHistory.vue`
- `ClientApp/src/components/CourseProgressSummary.vue`
- `ClientApp/src/components/CourseRoster.vue`
- `ClientApp/src/components/CourseTools.vue`
- `ClientApp/src/components/ExamManager.vue`
- `ClientApp/src/components/FormativeFeedback.vue`
- `ClientApp/src/components/GradebookPanel.vue`
- `ClientApp/src/components/OfflineExamGrades.vue`
- `ClientApp/src/components/PhaseAlignmentNotice.vue`
- `ClientApp/src/components/PhaseAnnotatedAnswer.vue`
- `ClientApp/src/components/PortalActivity.vue`
- `ClientApp/src/components/PracticeRecords.vue`
- `ClientApp/src/components/ReplyDiagnostics.vue`
- `ClientApp/src/components/ReportModeFields.vue`
- `ClientApp/src/components/RubricManager.vue`
- `ClientApp/src/components/StudioFeedback.vue`
- `ClientApp/src/components/TeachingPanel.vue`
- `ClientApp/src/components/UnitAssessmentCreator.vue`
- `ClientApp/src/main.js`
- `ClientApp/src/utils/caseChatRequestGuide.js`
- `ClientApp/src/utils/caseDashboardLocale.js`
- `ClientApp/src/utils/courseNavigation.js`
- `ClientApp/src/utils/formative.js`
- `ClientApp/src/utils/gradebookView.js`
- `ClientApp/src/views/AccountView.vue`
- `ClientApp/src/views/AiPortalView.vue`
- `ClientApp/src/views/AssessmentsView.vue`
- `ClientApp/src/views/AssignmentView.vue`
- `ClientApp/src/views/CourseDetailView.vue`
- `ClientApp/src/views/CoursesView.vue`
- `ClientApp/src/views/InteractionProfileView.vue`
- `ClientApp/src/views/LearningHistoryView.vue`
- `ClientApp/src/views/LoginView.vue`
- `ClientApp/src/views/OverviewView.vue`
- `ClientApp/src/views/ReportAssignmentView.vue`
- `ClientApp/src/views/StudentCaseView.vue`
- `ClientApp/src/views/StudentProfileView.vue`
- `ClientApp/src/views/StudioAdminView.vue`
- `ClientApp/src/views/TeachingStudioView.vue`
- `ClientApp/src/views/UnitWorkspaceView.vue`

### 後端顯示訊息

- `Controllers/AiController.cs`
- `Controllers/CourseUnitsController.cs`
- `Controllers/CoursesController.cs`
- `Controllers/GradebookController.cs`
- `Controllers/LearningAssessmentsController.Groups.cs`
- `Controllers/LearningAssessmentsController.Publication.cs`
- `Controllers/LearningAssessmentsController.cs`
- `Controllers/StudioAdminController.cs`
- `Program.cs`
- `Services/AssignmentPolicy.cs`
- `Services/AssignmentWorkflow.cs`
- `Services/CaseAnalysisChat.Attempts.cs`
- `Services/CaseAnalysisChat.Reviews.cs`
- `Services/CaseAnalysisChat.Submissions.cs`
- `Services/CaseAnalysisChat.cs`
- `Services/CaseFeedbackText.cs`
- `Services/FormativePrompt.cs`
- `Services/OfflineExamGradePolicy.cs`
- `Services/TeachingWorkflow.cs`

### 相關測試

- `ClientApp/src/components/CaseAnalysisChat.test.js`
- `ClientApp/src/components/CaseDashboardPanels.test.js`
- `ClientApp/src/components/CaseFormalSubmissions.test.js`
- `ClientApp/src/components/FormativeFeedback.test.js`
- `ClientApp/src/components/GradebookPanel.test.js`
- `ClientApp/src/components/OfflineExamGrades.test.js`
- `ClientApp/src/components/PhaseAlignmentNotice.test.js`
- `ClientApp/src/components/PhaseAnnotatedAnswer.test.js`
- `ClientApp/src/components/StudioFeedback.test.js`
- `ClientApp/src/utils/dashboard.test.js`
- `ClientApp/src/utils/gradebookView.test.js`
- `ClientApp/src/views/AssessmentsView.test.js`
- `ClientApp/src/views/OverviewView.test.js`
- `ClientApp/src/views/ReportAssignmentView.test.js`
- `ClientApp/tests/e2e/assignments.spec.js`
- `ClientApp/tests/e2e/portal.spec.js`
- `ClientApp/tests/e2e/request-inspection.spec.js`
- `ClientApp/tests/e2e/student-experience.spec.js`
- `ClientApp/tests/e2e/studio-assessments.spec.js`
- `ClientApp/tests/e2e/studio-autograde.spec.js`
- `ClientApp/tests/e2e/studio-case-chat.spec.js`
- `ClientApp/tests/e2e/studio-case-dashboard.spec.js`
- `ClientApp/tests/e2e/studio-choice-layout.spec.js`
- `ClientApp/tests/e2e/studio-course-portals.spec.js`
- `ClientApp/tests/e2e/studio-courses.spec.js`
- `ClientApp/tests/e2e/studio-csmu-corrections.spec.js`
- `ClientApp/tests/e2e/studio-grade-matrix.spec.js`
- `ClientApp/tests/e2e/studio-group-reports.spec.js`
- `ClientApp/tests/e2e/studio-group-review.spec.js`
- `ClientApp/tests/e2e/studio-interactions.spec.js`
- `ClientApp/tests/e2e/studio-layered-workspace.spec.js`
- `ClientApp/tests/e2e/studio-permissions.spec.js`
- `ClientApp/tests/e2e/studio-practice.spec.js`
- `ClientApp/tests/e2e/studio-preview.spec.js`
- `ClientApp/tests/e2e/studio-ux-sweep.spec.js`
- `ClientApp/tests/e2e/studio.spec.js`
- `ClientApp/tests/e2e/teaching.spec.js`

### 規格、操作與交接文件

- `.ai/agents.md`
- `.ai/elearning.md`
- `.ai/history.md`
- `README.md`
- `docs/case-analysis-2026-11-19-corrections.md`
- `docs/case-analysis-2026-11-26-review-and-submission.md`
- `docs/case-analysis-chat.md`
- `docs/case-analysis-dashboard.md`
- `docs/course-hub.md`
- `docs/course-portals.md`
- `docs/course-units.md`
- `docs/feedback-rounds.md`
- `docs/gradebook.md`
- `docs/learning-assessments.md`
- `docs/role-permissions-spec.md`
- `docs/superpowers/plans/2026-11-26-terminology.md`
- `docs/terminology-2026-11-26.md`
- `docs/terminology.md`
