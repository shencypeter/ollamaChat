# 2026-12-09 交付文件修訂與實測證據

本目錄保存需求規格書、雛形驗證報告書及使用說明書採用的系統測試證據。以現行 Markdown 已完成且可由實作核對的功能為範圍；測試成功不等於全部需求、正式環境或教學品質已驗收。交付文件由[統一入口](../../delivery/README.md)取得。

| 代碼 | 主要檔案 | 實際支持範圍 |
| --- | --- | --- |
| E01 | [後端結果](backend-results.json)、[逐項清單](backend-test-results-index.json)、[原始測試結果（去識別）](backend-full.sanitized.trx) | 816項全過，其中180項為實際PostgreSQL 18.6子集；49遷移、測試資料區已移除；51需求各自限制。 |
| E02 | [HTTP結果](backend-auth-http-results.json) | 18組實際程序內HTTP；登入、初始化、帳號、Cookie、CSRF、角色、限流、受控時鐘到期。案例限流在准入後終止，不執行分析action或模型。 |
| E03 | [前端單元結果](frontend-unit-results.json)、[介面結果](maintained-ui-results.json)、[介面說明](maintained-ui-results.md) | 89檔710項單元測試；78項現行Chrome情境。API完整攔截為合成資料，不是正式站台端到端驗收。 |
| E04 | [學習歷程Excel](learning-export-synthetic.xlsx)、[成績Excel](gradebook-export-synthetic.xlsx)、[手冊擷取紀錄](../../figures/user-manual-v01/capture-manifest.json) | 本次後端寫出器產生7表及1表合成XLSX；手冊12張新圖來自7組擷取，78次GET。其他沿用畫面的來源仍可查。 |
| E05 | [模型逐輪結果與類別計數](model-results-with-coverage.json)、[驗證程式](model-probe.cs.txt) | 合成A–D輸入、現行模型/提示/規則識別、輸出及錯誤。由正式統計函式重算類別數；格式成功不代表語意或教學品質合格。 |
| E06 | [需求對照](requirements-mapping.json)、[交付文件檢查](../document-review-20261210/README.md) | 51項需求、交付文件頁數/摘要、排版與目錄檢查。這是工具與內容覆核紀錄，不是人工簽核。 |

原始模型初輪保留為 `live-breeze.json`（Breeze與Omni）及 `live-llama3.json`（Llama3.1與Qwen3）；重測另外保留，不能覆蓋初輪失敗。`model-results-with-coverage.json`逐筆保留來源檔名，避免將重測算成新增獨立情境。

介面首次廣泛執行包含已過期的單階段繳交及學生身分預覽斷言，並缺少現行交件API測試資料；相關判讀與原始失敗紀錄另存於介面證據。現行情境的第一輪另遇測試假域名採HTTP而無安全環境的問題；以HTTPS合成域名重建後完整重跑，未修改產品以迎合測試。

所有資料為合成案例或測試產物。連線字串、登入密碼、防偽值及真實學生答案不列入證據；無正式站台資料寫入或網站部署。完整DB字典與ERD、正式環境還原、使用者驗收及開發人員人工審閱未因本目錄存在而視為完成。

`manifest.json`記錄各檔案摘要。原始執行器及部分診斷暫存位於本機忽略目錄；本目錄保存可隨儲存庫轉移的主要結果，來源位置僅供追溯，不是交付文件的正文。
