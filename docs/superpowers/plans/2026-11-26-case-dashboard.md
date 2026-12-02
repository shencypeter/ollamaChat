# 個案分析正式交件 Dashboard Integration Plan

> **For agentic workers:** Use superpowers:executing-plans inline; keep dirty work and sole7173.

**Goal:** 將正式交件／重交／接受／退回的歷史與目前待辦投影納入首頁，安全導向指定學員階段及版本。

**Architecture:** 新CaseDashboardProjection共用course/member/grading授權CTE，讀既有formal_submissions及review_events，不存重複狀態。新分頁case-dashboard activities/tasks API；原portal-feed UNION正式事件。Overview既有待辦內嵌CaseActionItems；PortalActivity既有近期動態渲染事件，提供全部個案活動dialog分頁。CourseDetail把受限query傳CaseAnalysisChat，初始化指定teacher review或student正式歷史／退回修改；Formal元件驗target，不得fallback他人／最新版。

**Tech:** ASP.NET Core/Npgsql/PostgreSQL/Vue/Vitest/Chrome。新內容集中zh-TW/en資源；現有Vue無i18n框架，不引入大型UI框架。

**Data decisions:** 不新增狀態表或Migration。每一formal row是真實submitted事件，version>1為resubmitted；review_events只accepted/returned入活動（comment排除）。044以前returned_at/by/reason是已記錄退回事實，僅無returned event時補讀一次，不捏造accepted時間。活動保留歷史、待辦只最新stage版：student returned／teacher submitted，僅active課程；歷史可查active/archived。依actor、有效同課role、grading TA、學生POV、啟用與學期範圍server filter，學生只本人。

**UI decisions:** 近期活動沿首頁目前學期，全部活動可查所有可存取學期；每頁預設5可選。待辦計數與一般待辦合併首頁摘要，錯誤不假裝0；返回頁面／focus重查。已繳待審不列學生待辦。歷史link指定formal UUID／stage／student與實際course view，舊版唯讀；returned action只驗最新returned才帶原文到composer，不自動提交或AI呼叫。

## Tasks

- [x] 1. 後端投影與既有feed整合：測首次／退回／重交／接受四歷史、待辦、legacy去重、角色／課程／封存與分頁。
- [x] 2. 首頁活動／待辦及全歷史dialog整合，中英文、counts、錯誤／空狀態、5筆分頁與生命週期隔離。
- [x] 3. Deep link安全target初始化、歷史精確版唯讀與最新退回修改；測非法／跨人目標及原流程。
- [x] 4. DB隔離回歸、Vue、合成Chrome完整流程＋桌面／手機／英文視檢、獨立審查，VS建置及唯一7173更新／文件。

## Execution evidence

63 isolated DB tests,221 Vue tests,24 Chrome tests passed; nonempty036→044 upgrade/rerun and fingerprint protections passed, group_test schema removed. Two read-only review passes found no actionable issue. Desktop light/mobile dark/English screenshots inspected. Original VS build includes Vite, diff check passes; existing chunk warning remains. No new migration or real data/model writes. Sole7173 PID32284 verified home200 and new anonymous API401. Earlier dirty work retained, no commit/push.
