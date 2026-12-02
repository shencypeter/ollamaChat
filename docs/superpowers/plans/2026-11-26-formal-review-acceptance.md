# 正式作答評語與接受版本 Implementation Plan

> **For agentic workers:** Use superpowers:executing-plans to implement this plan inline, preserving the existing working directory and unrelated changes.

**Goal:** 教師可儲存評語、接受正式版本、退回修改；學生可讀評語與處理紀錄。

**Architecture:** 擴充既有正式提交狀態為 submitted／accepted／returned；新增 append-only review events 保存評語及處理歷程。沿用課程 grading 權限、最新正式版本檢查、交易鎖與現有 Vue 元件，不改作答快照或 AI 功能。

**Tech Stack:** ASP.NET Core／Npgsql／PostgreSQL／Vue／Vitest／Playwright。

**Spec:** 使用者本次要求及本文件決策：接受評語可空白；儲存評語與退回理由需1–2000字；接受後學生不能直接重交，教師仍可退回再重交；舊返回紀錄與資料完整保留。

## Global Constraints

- 僅7173環境，不覆蓋既有未提交修改，不commit/push。
- 同課教師／原grading授權TA可處理；學生／跨課／預覽／封存不可寫。
- 正式快照不可變；review events不可覆寫／刪除；重送同requestId不重複。
- 不修改舊Migration；先驗非空升級與隔離DB，再套用044。
- 不使用真實作答驗證或代替教師接受真實版本。

## Tasks

- [x] 1. 以DB／Vue回歸測試定義評語獨立保存、接受、退回、權限／重送／舊版不可改。
- [x] 2. 新增044及review service／DTO／API，擴充舊return記錄並保留相容。
- [x] 3. 更新既有正式版本UI與合成Chrome師生驗收，學生可看接受及評語。
- [x] 4. 非空043→044與既有整合回歸、套用Migration、正常VS建置及唯一7173重啟、同步規格／交接／歷程。

## Execution evidence

55 isolated database tests, 185 Vue tests, 15 Chrome regressions passed. Nonempty 043→044 migration/replay preserved submitted and returned snapshots; full 036→044 upgrade passed. VS build includes Vite; existing chunk warning remains. Targeted reviewer found no actionable issue. 044 applied to configured database; sole7173 PID33836 verified200/401. Prior workspace changes retained; no commit/push or real student review mutation.
