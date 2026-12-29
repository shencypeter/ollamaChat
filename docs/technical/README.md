# 中山醫學大學個案分析 AI 助教系統：技術文件

> 現行產品使用 CSMU e-Learning／中山醫學大學識別。下列採購交付 Word 及歷史證據保留通用採購名稱；兩者的用途不同。

## 交付文件

對外交付以 [delivery](delivery/README.md) 目錄的三份文件為準。每份文件均可獨立閱讀，封面、頁首及交叉引用使用文件名稱，無須查閱其他產製版本。

| 文件 | 用途 |
| --- | --- |
| [需求規格書](delivery/AI虛擬助理技術案例分析系統_需求規格書.docx) | 51項需求、功能與欄位、角色權限、PostgreSQL技術條件及驗收規劃。 |
| [雛形驗證報告書](delivery/AI虛擬助理技術案例分析系統_雛形驗證報告書.docx) | 實際測試方法、逐項證據、AI教學回饋、類別計數與尚未完成的驗收條件。 |
| [使用說明書](delivery/AI虛擬助理技術案例分析系統_使用說明書.docx) | 22個SOP與22張畫面，涵蓋輸入、執行、結果確認及注意事項。 |

文件整理日期為2026-12-10；驗證報告的實際測試日期為2026-12-09。文件整理不代表重新測試、部署或完成驗收。

## 驗證證據與狀態

[測試證據索引](validation-evidence/delivery-20261209/README.md)保存後端816項（包含180項PostgreSQL）、HTTP18組、前端710項與現行瀏覽器78項的結果。不同層級與重測不得相加為已驗收需求數。

模型初輪16則中9則格式通過；整輪重測8則中7則通過，另Qwen3 A單例診斷通過。Llama3.1 B重測180秒逾時及部分回饋內容錯誤未結案。正式環境、逐項覆蓋缺口、品質及使用者驗收、開發人員人工審閱仍須完成；詳見報告。

[文件檢查紀錄](validation-evidence/document-review-20261210/README.md)保存交付檔案摘要、結構與逐頁檢查結果。操作圖使用合成資料，不是真實學生紀錄；[手冊畫面清單](figures/user-manual-v01/capture-manifest.json)記錄擷取範圍。

## 開發與維運閱讀順序

| 文件 | 主要內容 |
| --- | --- |
| [系統概觀](01-system-overview.md) | 系統用途、主要模組及案例方法的適用範圍。 |
| [架構與資料流程](02-architecture.md) | 前後端、模型、資料庫、API與授權邊界。 |
| [操作與驗證](03-operations-and-validation.md) | 建置、測試、部署準備及尚待確認事項。 |

完整DB資料字典與ERD仍待另冊；PostgreSQL技術條件與資料驗證已納入交付文件。

## 實作與功能文件

- [程式組裝與HTTP管線](../../Program.cs)、[前端入口](../../ClientApp/src/main.js)、[API存取](../../ClientApp/src/api.js)。
- [案例分析](../case-analysis-chat.md)、[ABCD整份繳交](../case-analysis-packages.md)。
- [角色權限](../role-permissions-spec.md)、[課程結構](../course-only-spec.md)。
- [課程成績](../gradebook.md)、[學習歷程Excel](../case-learning-excel-export.md)。
- [Ollama設定](../ollama/README.md)、[測試範圍](../testing.md)。
- [Docker部署準備](../docker-deployment.md)、[Swagger](../swagger.md)。

專案工作仍須遵守 [AGENTS.md](../../AGENTS.md)，讀取持久化文件並核對現行程式與環境。產品行為變更同步更新規格，交接與決策記錄於 `.ai/agents.md`、`.ai/elearning.md` 及 `.ai/history.md`。內部紀錄保留時間脈絡；對外交付入口只列上方三份文件。
