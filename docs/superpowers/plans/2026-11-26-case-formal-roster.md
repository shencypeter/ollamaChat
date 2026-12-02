# 個案分析正式交件名冊 Implementation Plan

> **For agentic workers:** Use superpowers:executing-plans inline; preserve existing dirty workspace and sole7173.

**Goal:** 教師像批作業一樣由全班名冊辨認已交／未交、選人查看正式作答與評語。

**Architecture:** 擴充既有FormalEnvelope回傳grading授權名冊，不依賴statistics權限。CaseFormalSubmissions重用現有正式快照／接受／評語／退回，在左側嵌入CaseFormalRoster；右側僅選定學生與階段的正式版本。

**Tech Stack:** ASP.NET Core／Npgsql／Vue／Vitest／Chrome。

**Spec / design decisions:** 課內active student全列，即使無AI或正式交件；同課舊正式提交學員另列歷史，不算現班統計。A–D各自以最新正式版判定未交／待審閱／已接受／已退回；草稿不算交件。現班本階段已交=待審閱+已接受，未交與已退回另列；已交置前、未交置後。支援搜尋與狀態篩選，四階段摘要；手機上下排列。學生API不回傳他人名冊；grading TA不依賴statistics，其他原授權保持。無新DB欄位／Migration，不改AI／分數／真實交件。

## Tasks

- [x] 1. 加入Vue先紅測試，及後端名冊／未交／課程與角色隔離測試。
- [x] 2. 擴充FormalEnvelope與授權名冊查詢，新增緊湊名冊元件並整合既有右側審閱。
- [x] 3. 師生／TA／歷史與缺交回歸、桌面淺／手機深Chrome及視檢，獨立審查。
- [x] 4. 原VS含Vite建置、唯一7173部署與health，更新規格／交接／歷程。

## Evidence

56 isolated DB,187 Vue,17 Chrome passed; final27 Vue/2 Chrome passed after repeated-selection guard and screenshot cleanup. Nonempty036→044/rerun passed; schema removed. Review found no actionable issue. VS includes Vite (existing chunk warning), sole7173 PID25140, target course200/anonymous API401. No new migration, model calls or real student writes; dirty work preserved, no commit/push.
