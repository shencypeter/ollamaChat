# 通用品牌與技術文件實作計畫

> **For agentic workers:** Use superpowers:subagent-driven-development or superpowers:executing-plans; track the deliverables below.

**Goal:** 在既有成果 checkpoint 後的新分支，改名為「AI虛擬助理技術案例分析系統」並開始技術文件。

**Architecture:** 沿用 Vue／ASP.NET Core／PostgreSQL／Ollama 架構，修改可見品牌與匯出中繼資料。技術文件依目前程式整理，不將改名描述為已完成領域模型通用化。

**Tech Stack:** Vue 3、Vite、ASP.NET Core 8、Npgsql、PostgreSQL、ClosedXML。

**Spec:** 本輪使用者要求及澄清：先 commit 現有成果；建立 branch 而非 fork；採上述精確名稱；開始技術文件。

## Global Constraints

- checkpoint 為 `3dc11bd93f3c5f882aa6b6daf5dd40899ef79e78`；分支 `codex/generic-ai-case-analysis`。
- 完整名稱「AI虛擬助理技術案例分析系統」，導覽短名採「AI虛擬助理」。
- 沿用既有 namespace、API、DB、角色、ABCD 規則、模型提示與四個 profile。
- Data Protection 識別及學生地址正規化是相容性／業務設定，不作品牌字串批次替換。
- 文件不得包含憑證、真實作答或未驗證的測試／部署成功敘述。
- 不推送、部署或操作真實資料；保留產生的既有快取，不納入成果。

## Review Focus

- 長名稱在窄螢幕可讀，短名仍有完整可存取名稱。
- 登入頁、初始 HTML、路由頁名及 Excel metadata 使用一致品牌。
- 無學校地址 placeholder 殘留於登入入口；實際地址政策另作明確限制記錄。
- 文件的現行權限依程式碼，歷史規格保留時間脈絡。
- 文件連結可解析；區分已實作與本輪實際驗證。

## Task 1: 品牌文字

- [x] 更新 `ClientApp/src/utils/branding.js`、`index.html`、`App.vue`、`views/LoginView.vue` 與既有登入／品牌測試期待。
- [x] 更新 `Views/Home/Index.cshtml`、`Views/Shared/_Layout.cshtml` 舊入口標題，以及兩個 Excel writer 中繼資料。
- [x] 執行既有登入測試、品牌 mock 瀏覽器驗證、隔離 Vite build 與 Excel writer 測試；不新增只重述字串的測試。

## Task 2: 技術文件起稿與交接

- [x] 新增 `docs/technical/README.md`、`01-system-overview.md`、`02-architecture.md`、`03-operations-and-validation.md`，提供程式來源與 Mermaid 架構圖。
- [x] 更新根 README 導覽及 `.ai/agents.md`、`.ai/elearning.md`、`.ai/history.md`；舊品牌決策保留為歷史。
- [x] 檢查 diff、Markdown 相對連結與品牌改動範圍；獨立覆核後記錄驗證及剩餘工作。

## 執行紀錄

- checkpoint 已完成；建立分支前 89 檔／710 項 Vue 測試通過。
- 本計畫只處理使用者已指定的改名與文件，不新增功能或更換案例分析方法。
- 改名後 710 項 Vue、50 項 Excel writer、2 項 Chrome mock 流程通過；隔離前後端建置、桌機／手機視檢、實際 xlsx 中繼資料及文件連結已驗。
- 文件覆核補正可信代理陣列索引與成績平均／總分區別；完整紀錄與限制見 `.ai/history.md` 本日條目。
- 新品牌及文件尚未另作提交／推送；服務與資料庫未操作。
