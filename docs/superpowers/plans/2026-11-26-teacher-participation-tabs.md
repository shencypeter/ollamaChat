# 教師以學生參與為優先的工作區 Implementation Plan

> **For agentic workers:** Use superpowers:executing-plans inline, preserve dirty workspace and sole7173.

**Goal:** 教師預設先看學生參與，第二主頁籤才進自己的AI教學練習；移除右上學生入口。

**Architecture:** 重用CaseAnalysisChat既有review/chat狀態，加入教師主tablist（學生參與狀況／AI教學練習），自己的作答／回饋／聊天測試保留為第二頁籤內子導覽。教師有審閱權時初始化review及既有records/formal名冊，直到進入教學練習才讀本人stage／建立Raw。一般學生及教師學生POV維持原工作區。

**Tech Stack:** Vue／Vitest／Playwright，既有API與CSS。

**Spec / decisions:** 教師／授權TA同一主導覽；無學生查閱權TA第一頁籤停用，不新增權限。參與區只展示既有名冊／交件／草稿／統計，隱藏本人模型名／練習提示／作答子頁籤／分類維護；教師本人練習第二頁籤預設stage作答，Raw仍要明確選。切換沿既有未送草稿／Raw離開確認；取消不能清內容或切走。角色／課程／學生POV隔離不改，無API／DB／Prompt修改。

## Tasks

- [x] 1. 新Vue先紅驗證教師預設review無Raw、第二tab作答、取消離開及預覽隔離。
- [x] 2. 調整教師導覽／初始化與原同頁切換，保持學生原導覽。
- [x] 3. 調整既有測試以明確進教學練習；Chrome桌面淺／手機深驗教師預設與回歸，視檢及獨立審查。
- [x] 4. 前端建置與唯一7173資產確認，更新規格／交接／歷程；不commit/push。

## Evidence

191 Vue tests passed. All99 distinct case-chat Chrome scenarios passed across full first run96pass/3old navigation expectation failures and focused4pass rerun after correcting those tests. New primary tabs/default/read isolation and same-tab no-reset have red/green evidence. Desktop light/mobile dark inspected; independent reviewer found no actionable issue. Vite/diff check passed; existing chunk warning remains. Sole7173 PID25140 unchanged, course200/API401, updated assets. No backend/migration/model changes, real data writes, restart, commit or push.
