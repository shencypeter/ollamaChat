# ABCD 彙整繳交與整份審閱

使用者修正：ABCD 可各自建立草稿；作答階段另有彙整繳交頁籤，學生選四階段版次、全數完成才可繳交。教師只對整份確認完成／退回一次。直接實作，不改 AI 提示詞或刪除歷史。

## 共同介面與邊界

- 新表 `case_formal_packages`、`case_formal_package_stages`、`case_formal_package_reviews`，Migration 045（相容保留041/044）。package 每course/student版本遞增，submitted/accepted/returned；不可覆寫四階段快照。每份必須恰有premorbid/illnessCourse/functionalAssessment/psychosocial四個已完成、未刪除、本人同課non-practice分析。
- `GET /api/courses/{course}/case-analysis/packages` 回 `{packages,students,choices}`。package 欄位：id/courseId/studentId/studentName/version/status/submittedAt/returnedAt/returnReason/stages/reviews。stage 快照含 stage/analysisMessageId/answer/feedback/annotations/modelName/promptVersion/ruleVersion/ruleSnapshot。choices為學生本人可交選項（至少stage/messageId/number/createdAt），教師空choices。students沿原全班名冊含原修課者。可增加選版預覽端點。
- `POST .../packages` 接收 `{requestId, selections:{premorbid:UUID,illnessCourse:UUID,functionalAssessment:UUID,psychosocial:UUID},expectedPreviousId}`，缺任一不可交，交易／鎖／冪等與最後版本比對；已交或確認完成須先退回才可重交。
- `POST .../packages/{id}/accept`、`comments` 沿 `{requestId,comment}`；`return` 沿 `{reason}`，整份處理並保留不可變審閱事件。都回同envelope。
- 舊 `/submissions` GET保留歷史；舊POST／accept／comments／return在真實使用時拒絕，告知改用整份。不要更動舊workflow單元方法，以保留既有測試／歷史讀取。
- 前端新增學生作答下ABCD旁「彙整繳交」，選版及整份歷史／處理；階段回饋不再提供單階段交件。教師第一主頁以整份名冊審閱，ABCD用於查看內容、不是分開處理。教師AI試用不加入交件頁籤。
- 首頁新package事件為一筆整份事件，待辦只最新整份；舊phase歷史事件照讀、保持原精確連結與唯讀，不將缺階段歷史拼作業。新URL `caseView=package&student=...&package=UUID`；學生退回作答用 `caseView=package` 進彙整頁再切階段修正，歷史固定package ID。
- 前端／老師draft查閱／Raw／模型與Prompt保持。垃圾刪除保護需涵蓋package來源；不得藉舊API繞過全份完成規則。

## 工作分配

- [x] 後端package model/service/API、045、刪除保護、主要授權／快照／重交測試。
- [x] Vue彙整選版與整份師生審閱、舊phase歷史唯讀、路由導向、元件測試。
- [x] Dashboard／portal事件與待辦投影、英中顯示及回歸測試。
- [x] 非空升級、相關後端／Vue／Chrome、VS建置、唯一7173更新。
- [x] 文件／權限／交接與結果報告。

設計假設：完成沿既有可交條件（AI分析completed）；重交可沿用未修改階段，但四份快照都重選保存。舊pending phase不列新待辦，不改寫舊狀態；舊版記錄仍可查。所有新資料先合成測試，不代真實學生交件或教師審閱。

驗證：70DB／513Vue／2Chrome、非空升級與實際045套用及指紋、VS建置完成。兩項獨立審查P1修復並補測試；唯一7173已更新。詳交付規格。
