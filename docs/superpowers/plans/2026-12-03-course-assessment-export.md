# Course Assessment Export Implementation Plan

> **For agentic workers:** Use superpowers:subagent-driven-development or superpowers:executing-plans to implement task-by-task.

**Goal:** 在既有學習歷程 Excel 加入同課、同批學生的測驗及一般作業紀錄。

**Architecture:** CaseAnalysisChat 同一 repeatable-read 內批次讀 metadata；CaseLearningExportReport 加兩個集合。既有 ClosedXML writer 增兩表，現有入口與安全流程保持。

**Tech Stack:** ASP.NET Core 8、Npgsql、ClosedXML 0.105.1、Vue、Vitest／Playwright。

**Spec:** ../specs/2026-12-03-course-assessment-export-design.md

## Global Constraints

保留工作區未提交成果，不 commit/push；不呼叫 LLM、不讀真實學生紀錄測試、不新增 Schema。單批查詢，不逐學生查詢。未知值不得替換成 0。

## Review Focus

課程或學生範圍外洩；小組轉組造成歷史錯配；PDF/exam 可變分數被套用到假想歷史；草稿與正式版次混算；新表數量上限及公式注入。

## Tasks

- [x] 1. Metadata DTO + query: Models/CaseLearningExportModels.cs、Services/CaseAnalysisChat.LearningExport.Assessments.cs；新增隔離 DB 測試涵蓋 scope、revision、group、practice 與限額，先紅再綠。共用 ReadLearningAssessmentRecords(conn,course,ids,ct) 回傳 QuizRecords／AssignmentRecords，接原交易。
- [x] 2. XLSX writer: Services/CaseLearningExcelWriter.cs 及 writer tests；先確認五表測試因預期七表失敗，再新增兩表、decimal cell、資訊定義、limits 與安全文字測試。兩集合共用 CaseLearningAssessmentRecord。
- [x] 3. 整合原查詢與 counts-only audit；UI 說明改為包含本課測驗／一般作業，保留原下載 endpoint 與名單範圍。Docker Python smoke 更新七表及資訊表定位。
- [x] 4. 協調單一 .NET build slot，隔離 DB/API、writer、相關 Vue 與合成 Chrome 下載驗證；review 新 query／writer，修復後只重跑受影響項。
- [x] 5. 正常 build、核對既有 7173 後 hidden 更新服務、readiness／匿名權限／成品驗證；同步三份 .ai、匯出文件及 README。無 Linux runtime 時保留限制。

## Implementation ledger

已盤點 Git HEAD 761eef4、既有大量未提交成果、現行五表 export、線上 revision、PDF 歷史小組 snapshot 與仍啟用的 exams。使用者已核定同一 workbook 新增工作表。

完成：96 合併後端／writer／分類、34 Vue、3 Chrome 全過；獨立覆核無剩餘問題。7173 已更新 PID28700，login／ready200、匿名401/no-store，實際成品一致；隔離 schema 清除。Docker checker 靜態驗證完成，環境無容器 runtime，不宣稱 Linux 實跑。無 commit/push。

Ruling：線上 assessments 只納既有流程支援的 individual 模式，小組仍由 PDF 歷史快照處理。獨立考試的單次交卷鎖定已核對，所以正式次數可確認 0／1；PDF 未有可靠次數則空白。新表目前狀態與快照欄、已知時間與完整異動歷程明確區別。
