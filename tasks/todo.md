# 2026-10-15 中信金三年研究

## Acceptance criteria

- [x] 中信金（2891）研究涵蓋最近三個完整年度2023／2024／2025，年度各有業務、品質、資本觀察，數字逐筆附官方來源與版本。
- [x] 分開呈現金控、銀行、台灣人壽；不加總子公司、不混原公告與追溯EPS、不把RBC或合併淨利當可配現金。
- [x] 金融首頁有中信金三年研究入口，公司頁並列三年度，七年財報與配息情境繼續可用；缺資料明示。
- [x] 驗證來源／發行資料契約、三年覆蓋、建置及桌面／手機頁面；記錄實際限制。

## Checklist

- [x] A 核對現有研究契約與使用者偏好，定義年度2023–2025。
- [x] B 查證官方三年度獲利、銀行／壽險業務與資本配息資料（部分簡報頁碼及台壽2024投報率留缺口）。
- [x] C 加入版本化研究來源、首頁入口與三年覆蓋回歸測試。
- [x] D 建置／測試／瀏覽器驗證，更新本機服務與文件。

## Risk & Rollback

- Risk: low；延伸既有研究資料與入口，不新增依賴、資料庫schema或自動追蹤。
- 回復：移除中信金研究JSON與載入檔名／入口文案；既有股票、財報、股利與觀察清單保留。

## Dependencies & Environment

- .NET10／Razor Pages／SQLite；官網IR、年報與MOPS。2026未結束，近三年採2023–2025完整年度。
- 重建前確認並停止自己啟動的5050服務，避免DLL鎖定；不停止未知程序。

## Working Notes

- 使用者指定中信金為必要標的，不能因既有四家公司試點而略過；本輪以中信金為主。
- 官方法說中不同年度EPS可能追溯配股，需保留口徑；壽險2026制度轉換不混入完整年度比較。

## Results

- 新增中信金 2023–2025 三年度 58 筆官方來源觀察，分成業務 18、獲利品質 22、資本與配息 18；金控、銀行、台灣人壽分層，逐項保留期間、口徑、來源與限制。
- 金融首頁將中信金列為研究入口；中信金公司頁一次可看七年 EPS／配息、股價與 5% 參考、股利情境，以及三年研究對照，不需再切進另一個年度頁。
- `dotnet build RoceTool.Tests\RoceTool.Tests.csproj -c CtbcResearch --no-restore -m:1 -v:minimal` 成功，0 個錯誤；NuGet 弱點資料服務無法連線，產生 `NU1900` 警告。`dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c CtbcResearch --no-build --no-restore -v:minimal`：71 通過、0 失敗。
- 瀏覽器實際檢視金融首頁與中信金公司頁：41 檔金融股、排序入口仍在；中信金研究摘要與三類資料表正確載入。390px 手機寬度無整頁水平溢出；資料表可在其容器內閱讀。瀏覽器主控台 0 錯誤、0 警告。
- 未填補台灣人壽 2024 投資報酬率與 2023–2024 FXVR 餘額等未確認資料；母公司現金／子公司上繳勾稽、完整八季重編鏈仍未完成。此研究資料不構成合理價或配息安全判斷。

# 2026-10-15 金融研究試點實作

## Acceptance criteria

- [x] 富邦、國泰、玉山、元大原公司頁增加業務來源、獲利品質、資本與配息證據；至少兩年度資料逐筆附官方來源、期間、口徑、單位與查核日。
- [x] 研究資料與既有七年財報分開保存；原公告／重編及會計制度未知時明示，不生成 Core EPS 或自行判定安全配息。
- [x] 配息情境採同盈餘年度現金股利，可調整股利及目標殖利率；歷史申報、官方證據、使用者假設分列。
- [x] 保留外層排序、一次進入即看七年、搜尋／公司切換條件；非試點公司明示研究尚未收錄。
- [x] 建置、針對性測試、來源檢查及桌面／手機操作驗證，記錄實際覆蓋與未完成的八季／資本鏈。

## Checklist

- [x] A 對照既有頁面、公式、經驗記錄與研究規格。
- [x] B 定義研究資料契約與配息情境計算。
- [x] C 取得四家公司兩年度官方證據，實作同頁研究與口徑提示。
- [x] D 執行測試／建置及瀏覽器驗證，更新文件與本機服務。

## Risk & Rollback

- Risk: medium；新增金融研究顯示與純計算。研究採版本化 JSON 隨程式發行，載入失敗明示；不覆寫既有財報、股利或追蹤。
- 回復：移除研究區塊、資料載入註冊與發行檔即可，無破壞性 schema 或資料移轉。
- 八季完整鏈、重編歷史、普通股權益與股數、母公司可匯入現金、掛牌目錄核對仍需後續補證據；不以兩年度樣本宣稱已完成。

## Dependencies & Environment

- .NET 10／Razor Pages／SQLite；既有股利為本機資料，新研究資料來自官方 IR。未知日期或口徑不補造。
- 本機發布前確認 5050 程序歸屬；保留使用者未提交修改，不自動加入觀察清單。

## Working Notes

- 子公司自身獲利不當母公司貢獻百分比；CSM、FVOCI、報表 EPS 不混算。
- 研究資料保留各期制度、文件版本及來源；不同期間／制度不自動算成長。

## Results

- 新增 Core 研究契約／配息純計算、Web JSON 載入器、公司頁研究／情境 partial 及發行檔設定。資料：富邦36、國泰45、玉山16、元大16，共113筆；四家皆有2024／2025三類證據，壽險兩家另有部分2026H1。國泰橋接76516+89350=165866（新臺幣百萬元），不換算Core EPS或核定股利。
- 來源逐筆保留版本／制度／頁碼；未知資料為null，期末日、文件基準日與未知日期分別驗證。初次整合因股利事件日與null日期契約不符失敗，已保留原始日期、修正契約並補回歸測試；不捏造12/31日期。
- `dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-restore -m:1 -v:minimal`：70通過、0失敗／略過；新增研究測試21項。建置曾因自啟服務鎖定DLL失敗，停止自己session64044後成功。
- 後續工作目錄有同步的一般股功能修改；額外Verification建置一度遇StockAnalysisService的nullable型別暫態錯誤，原檔隨後已修正，本輪未覆寫該程式。重建已成功，0錯誤；NU1900為無法連NuGet弱點服務，未完成線上套件弱點資料查詢，本輪未新增套件。
- 桌面1365／手機390檢查：四家公司各筆觀察完整載入、七年主表保留、來源版本可展開、各區定位約100px、頁面無水平溢出。研究表手機逐指標逐期排列；原年度／情境表可獨立橫捲。
- 實際操作情境年度2024、股利−30%、目標6%，富邦→國泰→返回及行情頁往返皆保留；輸入−100%正確為0股利且無正股利參考價。非法數字abc、目標0、年度2010均不試算、明示錯誤；非試點彰銀明示缺研究；台積電金融入口HTTP404。
- 原列表股價升降冪已操作核對，研究入口4家，搜尋／排序保留。正常頁面無主控台錯誤；故意abc測例有原生number輸入警告、故意404測例有預期資源錯誤，未誤當正常頁面錯誤。
- 行情往返以SQLite online backup副本驗證（5057）；正式DB五表逐列SHA256前後相同：Stocks1992、Watchlist22、FinancialStatements9971、AnnualDividends287、FinancialSubsidiaryIncomes14，quick_check=ok。證據 `.playwright-mcp/finance-research-data-audit-20261015.json`。
- 畫面：`.playwright-mcp/finance-research-cathay-20261015.png`、`finance-research-esun-20261015.png`、`finance-research-mobile-20261015.png`；README／roadmap同步。來源檔不是自動更新，重新建置／重啟後載入。
- 最新Verification建置成功，`dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Verification --no-build --no-restore -v:minimal`再次70通過、0失敗／略過。已停止5057驗證服務、檢查絕對路徑後刪除自己的副本；5050確認無監聽才啟動最新Verification版，session65167。
- 5050實際GET確認：4個研究入口、富邦36筆、三個研究區及七年主表；POST無新增寫入。實際情境GET變更−20%：現金3.4、5%價68、原5%買價殖利率4%；定位約100px。正常主站頁面主控台0錯誤／警告。最後情境畫面 `finance-dividend-scenarios-20261015.png`，本機入口已開啟／排入Codex側欄。

# 2026-07-22 專案流程循序圖

## Acceptance criteria

- [x] 以目前程式碼為依據，呈現應用程式啟動、個股分析／刷新與全市場掃描的主要循序。
- [x] 圖中標示 Web、核心服務、資料庫、官方資料源與背景工作者的責任邊界。
- [x] 圖表可讀，且沒有把未在程式碼中確認的行為當成既定流程。

## Checklist

- [x] 檢視 README、入口與核心服務，確認專案實際流程
- [x] 整理主要循序與分支，建立流程圖
- [x] 檢查圖表語法與流程對應，完成呈現

## Working Notes

- 應用程式入口為 `RoceTool.Web/Program.cs`；啟動時建立 SQLite 目錄、初始化資料庫並映射 Razor Pages 與 API。
- `StockAnalysisService` 負責目錄同步、個股分析、評分、觀察清單與 MOPS 年報刷新。
- `MarketScanWorker` 由背景服務逐檔抓取 MOPS 年報，並將進度與結果保存到 SQLite。
- 官方資料分為 TWSE／TPEx OpenAPI（目錄、最新季、估值、行情）與 MOPS iXBRL（完整年度／最新季補充）。

## Results

- 以 Mermaid sequence diagram 呈現啟動、個股分析／刷新、全市場掃描與篩選三條主流程。
- 圖中參與者與分支均對應目前 `Program.cs`、`StockAnalysisService`、`MarketScanService`、`MarketScanWorker`、官方資料提供者與 SQLite 實作。
- 驗證方式：逐一對照入口、服務方法與資料表寫入路徑；未修改產品程式碼。

## 2026-07-22 專案視覺化頁面

### Acceptance criteria

- [x] 建立 `docs/architecture.html`，包含系統架構圖、Sequence Diagram、模組依賴圖、啟動流程圖。
- [x] 每個圖中的節點都有中文說明，並能在瀏覽器正常顯示。
- [x] 建立 `docs/architecture.md`，記錄圖表範圍、程式碼依據與驗證結果。

### Checklist

- [x] 盤點 workspace 的專案入口、模組、資料來源與背景工作流程
- [x] 設計四種視覺化並建立 architecture.html 與 architecture.md
- [x] 渲染、檢查 DOM/腳本與瀏覽器實際顯示

### Results

- 新增 `docs/architecture.html` 與 `docs/architecture.md`；HTML 以四個原生 SVG 視圖和按鈕切換呈現。
- 靜態驗證：輸出內含 4 個 SVG、4 個圖表 panel、4 個切換按鈕與 4 個可存取圖片描述；內嵌 JavaScript 通過 Node 語法檢查。
- 瀏覽器驗證：本機 HTTP 載入成功，四個視圖均完成切換與快照檢查；Playwright console 為 0 errors、0 warnings。

### Working Notes

- HTML 需能離線開啟，因此圖表使用內嵌 SVG 與原生 JavaScript，不依賴外部 Mermaid runtime。
- 來源分層：Web（Razor Pages／Minimal API）→ Core（介面、模型、計算）→ Infrastructure（SQLite、官方資料、背景掃描）。
- 啟動時由 `Program.cs` 建立資料目錄、初始化資料庫、註冊 DI 與 hosted `MarketScanWorker`。

## 2026-07-26 Git v0.1 基準與 Spec／VMe 功能盤點

### Acceptance criteria

- [x] 目前可執行的程式、測試、設定、範例與文件可由第一個 Git commit 還原。
- [x] 產生 `v0.1.0` 第一版規格基線，逐項列出目前可觀察功能與程式碼依據。
- [x] 明確確認 workspace 內是否存在原有 Spec／VMe；沒有來源的部分不得假裝已覆蓋。
- [x] `dotnet test`、`dotnet build`、Python 語法檢查與 Git 差異檢查有可追溯結果。

### Checklist

- [x] 盤點 Git、檔案範圍、README、架構文件與 Spec／VMe 候選檔案
- [x] 盤點 Web 頁面、API、核心計算、資料來源、背景掃描、CSV 與價格提醒功能
- [x] 建立 `docs/spec-v0.1.md` 並更新 README 導覽
- [x] 執行測試、建置與靜態檢查
- [x] 建立第一個 commit 與 `v0.1.0` tag

### Working Notes

- 目前 `.git` 存在但 `master` 尚無 commit；沒有設定 remote，因此本次只建立本地基準，不推送外部 Git。
- workspace 內沒有檔名或內容明確標示為 Spec／VMe 的既有文件；README 是目前最完整的功能清單，`docs/architecture.md` 是架構與流程依據。
- 第一版採目前程式碼可觀察行為，不擴張產品功能；外部資料需網路，資料庫與 Data Protection keys 仍為本機執行時產物並由 `.gitignore` 排除。

### Results

- `docs/spec-v0.1.md` 已建立 18 類功能的實作對照，並明確記錄 workspace 沒有既有 Spec／VMe。
- `dotnet test RoceTool.slnx`：12 通過、0 失敗、0 略過。
- `dotnet build RoceTool.slnx --no-restore`：0 警告、0 錯誤。
- `python -m py_compile tools/price_roce_watch.py`：通過；產生的 `__pycache__` 已排除且未納入 Git。
- Web 煙霧測試：`GET /` 與 `GET /api/score-template` 均回傳 200。
- Git stage 已納入 56 個原始碼、測試、文件、設定與範例檔；未納入 logs、bin/obj、SQLite、keys、狀態檔與 Python 快取。
- 已建立本地 root commit 與 annotated tag `v0.1.0`；本次未設定 remote，也未推送。

## 2026-07-26 自由現金流每股趨勢

### Acceptance criteria

- [x] 詳情頁在既有五年 ROCE 旁新增五年 FCF/股趨勢，必要時顯示五年中位數。
- [x] 每年可回溯 `OperatingCashFlow`、`CapitalExpenditure`、`Fcf`、`WeightedAverageShares`、`FcfPerShare`。
- [x] FCF 採簡化定義：營業活動現金流量 - PPE 資本支出絕對值；無形資產支出暫不納入，並在 UI/文件明確標示。
- [x] MOPS iXBRL 年報解析、CSV 匯入與 SQLite schema backfill 都支援新增欄位。
- [x] 沒有現金流或股數資料時安全顯示缺資料，不影響既有 ROCE 評分與篩選。

### Checklist

- [x] Locate existing implementation / patterns
- [x] Design minimal approach + key decisions
- [x] Implement schema/model/calculator changes
- [x] Implement MOPS parser and CSV import support
- [x] Add details-page FCF/股 trend and statement fields
- [x] Add/adjust tests
- [x] Run verification: tests, build, targeted parser checks
- [x] Summarize changes + verification story
- [x] Record lessons if a new correction or mistake is discovered

### Risk & Rollback

- Risk level: medium.
- Affected components: `FinancialStatement` model, SQLite schema initializer, MOPS parser, CSV import, stock details UI, tests.
- Rollback strategy: revert this additive change; existing databases only receive nullable columns, so older code can ignore them if reverted.
- Monitoring signals: parser tests for cash-flow concepts, UI build, missing-data display on detail page.

### Dependencies & Environment

- Runtime: .NET 10 project with SQLite via EF Core.
- Required services for live data verification: MOPS iXBRL / official filing HTML; local tests use fixtures and do not require network.
- Seed data: existing `RoceTool.Web/App_Data/roce.db` may lack new nullable columns until `DatabaseInitializer.InitializeAsync` runs.

### Working Notes

- Existing yearly statements already live in `FinancialStatement`; keep FCF fields there to match ROCE annual-history selection and source-priority behavior.
- Existing units store monetary fields as TWD thousand; `WeightedAverageShares` should stay as shares, so `FcfPerShare` must convert FCF thousand TWD back to TWD before division.
- Do not make FCF/股 a hard score gate in this slice; it is explanatory quality evidence next to ROCE.
- MOPS samples confirmed stable cash-flow concepts for operating cash flow, PPE purchase, and intangible purchases. Weighted-average-share concepts were not stable in checked samples, so V1 estimates from `NetIncome / Eps` when no explicit shares field is available and labels the source.
- TWSE/TPEx annual cash-flow OpenAPI endpoints were not wired in this slice because checked `t187ap08` endpoints did not return the needed cash-flow JSON shape; MOPS annual filings and CSV are the supported paths for the new fields.

### Results

- Added FCF/股 fields to the annual statement model, SQLite schema backfill, MOPS parser, CSV preview/import, details UI, focus-metrics API, sample CSV, and README.
- FCF calculation uses `OperatingCashFlow - abs(CapexPpe)` and converts stored thousand-TWD FCF back to TWD before dividing by shares.
- Details page now shows five-year FCF/股 median plus per-year OCF, PPE capex, FCF, weighted shares, share source, and manual-review notes for large jumps.
- `dotnet test RoceTool.slnx --no-restore`: 14 passed, 0 failed.
- `dotnet build RoceTool.slnx -c Release --no-restore`: 0 warnings, 0 errors.

## 2026-07-26 年度 ROCE 股價參考與懸停提示

### Acceptance criteria

- [x] 最新行情仍取官方最新交易日收盤價；5、10、20、60、120、240 日均線行為不被改壞。
- [x] 七年年度資料各自取得該年度最後一個有效交易日收盤價，沒有資料時安全顯示缺資料。
- [x] 年度切換後，選定年度 ROCE 與七年 ROCE 趨勢數值都能用滑鼠／鍵盤焦點查看該年度股價參考。
- [x] 年度股價參考有快取，避免每次畫面刷新重複抓取同一年度行情。
- [x] 測試、建置、Web smoke check 通過，且不覆蓋本工作樹既有的七年／FinMind 變更。

### Checklist

- [x] 盤點目前最新收盤價、240 日均線、七年年度切換與資料來源
- [x] 設計以年度最後交易日收盤價作為歷史參考，缺資料不回退到最新價
- [x] 新增年度股價參考抓取、30 分鐘快取與核心選價規則
- [x] 在選定年度 ROCE 與七年趨勢 ROCE 加入 hover／focus tooltip
- [x] 執行測試、建置與 Web smoke check

### Working Notes

- 年度股價參考定義為曆年最後一個有效交易日的未還原收盤價；這是「該年度股價」的可重現單點，不使用平均價或最新價代替。
- TWSE／TPEx 個股歷史行情以月份查詢；每年度先查 12 月，沒有有效收盤時由 11 月往前回退。
- 年度資料是財報年度，股價參考先採同一曆年；若日後要改成財報公布日前股價，需要另訂事件日期規則。

### Results

- 新增 `AnnualPriceReference` 與核心選價規則：每年選最後一個有效交易日收盤，跨年資料不會誤用。
- TWSE 歷史月行情改用現有 Python 工具已驗證的 `/rwd/zh/afterTrading/STOCK_DAY` 路徑；TPEx 維持個股月行情端點。
- 年度價格採每年 12 月往前回退查詢，並以股票／市場／年度為 key 快取 30 分鐘；缺資料不回退到最新收盤價。
- 個股頁選定年度 ROCE 與七年 ROCE 趨勢共輸出 8 個可滑鼠懸停／鍵盤 focus 的 tooltip，顯示年度末收盤價與交易日。
- `dotnet test RoceTool.slnx --no-restore`：21 通過、0 失敗。
- `dotnet build RoceTool.slnx -c Release --no-restore`：0 警告、0 錯誤。
- Web smoke check：`GET /` 與 `/Stocks/Details/2330?year=2024` 回傳 200；頁面包含年度股價提示與 8 個 `roce-hover` 元素。
- 目前受限執行環境無法直接連線 TWSE／TPEx，因此 live page smoke 會安全顯示缺資料；provider stub test 已確認 TWSE URL 與年度末收盤選取邏輯。
- `dotnet build RoceTool.slnx --no-restore`: blocked by the existing 5050 Debug server locking DLLs, not by compile errors.
- `python -m py_compile tools\price_roce_watch.py`: passed; generated `tools/__pycache__` was removed.
- Temporary local preview on `http://127.0.0.1:5051`: `/`, `/api/score-template`, `/api/stocks?query=2330`, and `/Stocks/Details/2330` returned 200; the 2330 details HTML contained the new FCF section and `FCF/股` column.

## 2026-07-26 七年全市場資料補齊

### Acceptance criteria

- [x] 個股刷新改為最近 7 個完整年度。
- [x] 高品質篩選頁可啟動連續 7 年全市場掃描，不再只支援單一年度。
- [x] 全市場掃描會把缺 FCF 基礎欄位的既有 MOPS 年報視為待補資料。
- [x] 既有失敗掃描可在七年補齊時重新嘗試，不被舊失敗紀錄永久卡住。
- [x] 文件與 UI 的「五年」語意更新為「七年」。
- [x] 啟動目前 2025 至 2019 的補資料流程，並回報背景掃描狀態。

### Checklist

- [x] Inspect current scan/year selection behavior and local database coverage
- [x] Implement seven-year refresh and range scan state
- [x] Update screen UI, details labels, README/spec wording
- [x] Add or adjust tests for range scan and FCF completeness
- [x] Run verification: tests, build, smoke check
- [x] Start seven-year backfill and record current status

### Risk & Rollback

- Risk level: medium.
- Affected components: `MarketScanState`, scan worker, screen page, individual stock refresh, SQLite schema backfill, documentation.
- Rollback strategy: revert code; added nullable scan range columns can be ignored by older code.
- Monitoring signals: scan status row, `MarketScanItems` counts by year, annual statement counts by year, data errors.

### Working Notes

- Current local annual coverage: 2025 and 2024 are nearly complete; 2023 and older are sparse.
- Existing `MarketScanItems` has many 2023 failures; a seven-year fill needs a retry path or those failures will keep 2023 marked completed.
- Existing 2025/2024 MOPS records were fetched before FCF fields existed, so the scanner must treat missing `OperatingCashFlow` or `CapexPpe` as incomplete for the new backfill.
- An old `5050` worker was still running pre-change code and briefly marked the new range scan complete; stopping it and restarting the new Release worker on `5050` fixed the race.

### Results

- Individual stock refresh now fetches the latest 7 complete fiscal years.
- Market scan state now stores `RangeStartFiscalYear` / `RangeEndFiscalYear`, and the scan page defaults to latest year + 7 continuous years.
- `/api/market-scan/start-range/{latestYear}/{years}` can start the same multi-year backfill programmatically.
- The scanner treats MOPS annual reports without `OperatingCashFlow` or `CapexPpe` as incomplete, so old reports are revisited to fill FCF data.
- Seven-year backfill was started for 2025 through 2019 on `http://127.0.0.1:5050`; latest checked status was running with total 12,418 work items and progress continuing.
- `dotnet test RoceTool.slnx --no-restore`: 15 passed, 0 failed.
- `dotnet build RoceTool.slnx -c Release --no-restore`: 0 warnings, 0 errors.
- `python -m py_compile tools\price_roce_watch.py`: passed; generated `tools/__pycache__` was removed.
- Smoke check: `GET /api/market-scan/status` on `5050` returned running range status for 2025 to 2019; `GET /Screen` loaded after restart.

## 2026-07-26 全市場掃描小批次加速

### Acceptance criteria

- [x] 掃描可用受控批次一次抓多檔 MOPS 年報。
- [x] SQLite 寫入仍集中在單一流程，避免多 worker 搶寫同一筆。
- [x] 批次大小可由設定調整，預設保守，不做無限制並發。
- [x] 重新啟動服務後 2025 至 2019 七年補資料可從現有進度續跑。

### Checklist

- [x] Inspect current running status and failure pattern
- [x] Add configurable scan batch size and delay
- [x] Refactor worker to fetch a small batch concurrently and write results sequentially
- [x] Run tests/build
- [x] Restart local service and confirm progress resumes

### Risk & Rollback

- Risk level: medium.
- Affected components: `MarketScanWorker`, appsettings, seven-year backfill runtime behavior.
- Rollback strategy: set `MarketScan:BatchSize` back to `1`, or revert the batch worker change.
- Monitoring signals: scan status progress, failed count, MOPS/network errors, SQLite write errors.

### Results

- Added `MarketScan:BatchSize` and `MarketScan:DelayMilliseconds`; current defaults are batch size 3 and 1 second between batches.
- Worker now selects a small pending batch, fetches MOPS reports concurrently, then writes DB updates sequentially through one `DbContext`.
- Restarted `5050` with the batch scanner; 7-year scan resumed from SQLite state.
- Status check after restart: progress moved from 393 to 477 completed items in about 30 seconds, with no observed SQLite write errors.
- `dotnet test RoceTool.slnx --no-restore`: 15 passed, 0 failed.
- `dotnet build RoceTool.slnx -c Release --no-restore`: 0 warnings, 0 errors.

## 2026-07-26 FinMind 七年 fallback 補資料

### Acceptance criteria

- [x] 全市場掃描完成判斷改為年度資料同時具備 ROCE 與 FCF 所需欄位，不限 MOPS 單一來源。
- [x] 新增 FinMind 逐檔七年補資料工具，能從損益表、資產負債表、現金流量表合併成可用年度資料。
- [x] 補資料工具每檔只抓一次 2019-2025 區間，支援速率限制、狀態檔與斷點續跑。
- [x] FinMind 補充資料不覆蓋 MOPS 原始列，並以 `SourceName` 清楚標記資料來源。
- [x] 用少量樣本驗證 API 欄位解析、SQLite 寫入與掃描狀態計算。
- [x] 重新啟動本機服務並啟動長時間 fallback 補資料。

### Risk & Rollback

- Risk level: medium.
- Affected components: scan completeness rules, annual source selection, local SQLite data backfill, background runtime.
- Rollback strategy: stop fallback process, remove or ignore `SourceKind=FinMind` rows, revert source-selection and scan-completeness changes.
- Monitoring signals: `/api/market-scan/status`, `MarketScanItems` success/failure counts, FinMind state/log files, DB rows with `SourceName='FinMind 合併補充'`.

### Working Notes

- MOPS worker is still progressing but success rate is low because many requests return security pages or lack cash-flow concepts.
- FinMind free tier requires `data_id` for these datasets, so fallback must run per stock. Without token, default rate limit should be conservative.
- `python tools\finmind_statement_backfill.py --max-stocks 1 --sleep-seconds 0.2` confirmed one stock can upsert 7 annual rows and mark 7 scan years complete.

### Results

- Added `SourceKind.FinMind` and changed scan completeness to require annual ROCE + FCF inputs rather than MOPS-only source.
- Annual source selection now prefers complete ROCE/FCF rows, so `FinMind 合併補充` can be selected when MOPS lacks cash-flow fields.
- Added `tools/finmind_statement_backfill.py`; it fetches FinMind income, balance sheet, and cash flow per stock for the selected year range, merges with existing annual rows, writes state to `RoceTool.Web/App_Data/finmind_backfill_state.json`, and logs to `RoceTool.Web/App_Data/finmind_backfill.log`.
- Local service was restarted on `http://127.0.0.1:5050` during verification; the final restart attempt was blocked by Codex approval usage limits after the service was stopped.
- MOPS seven-year scan reached database status completed: total 12,418, completed 12,418, success 625, failed 11,793.
- FinMind backfill is running with PID 32984; latest checked state was 63 processed stocks, 439 upserted years, 427 complete years, 0 errors.
- A legacy `MarketScanItems.Success=1` row for `1409`/2025 lacked the new required fields; it was reclassified as attempted failed, and code now counts any attempted incomplete row as failed.
- `python -m py_compile tools\finmind_statement_backfill.py`: passed.
- `dotnet test RoceTool.slnx --no-restore`: 18 passed, 0 failed.
- `dotnet build RoceTool.slnx -c Release --no-restore`: 0 warnings, 0 errors.
## 2026-10-13 Razor 頁面切換效能與 AJAX 載入

### Acceptance criteria

- [x] 頁面間導覽以 AJAX 軟切換，保留 URL、返回／前進、表單與一般重新載入 fallback。
- [x] 頁面 GET 不等待可延後的外部行情／年報請求；初始內容先顯示，資料再非同步補上。
- [x] 不改動既有財報計算、篩選條件或資料來源優先序。
- [x] 完成建置檢查；本機伺服器無法連線時記錄未完成的瀏覽器實測。

### Checklist

- [x] Locate page handlers and identify blocking network work
- [x] Move stale catalog refresh off ordinary page requests
- [x] Move watchlist/detail price retrieval to AJAX after initial render
- [x] Add same-origin soft navigation with history and fallback behavior
- [x] Run build and inspect diff for compatibility

### Working Notes

- `Stocks/Details` GET currently may fetch seven annual MOPS reports and several quarter reports before responding, then fetches daily and annual price histories.
- `Index` GET fetches annual price history for every watchlist item; ordinary pages may also synchronously refresh the catalog after its one-day TTL.
- AJAX navigation alone does not shorten server work, so defer those external-data calls from the HTML response as part of this change.

### Results

- `_Layout` 導覽連結與一般表單改用同源 `fetch` 載入，更新主內容與標題，支援瀏覽器上一頁／下一頁；失敗時回退完整頁面導覽。
- 過期公司清單改在背景刷新；首頁年度行情改為展開區塊時載入，個股均線與年度估值在頁面顯示後載入。
- 個股詳情 GET 不再同步抓行情或補 MOPS 年報；缺少欄位時由頁面載入後透過 AJAX 背景補抓，原有手動刷新仍保留。
- `dotnet build RoceTool.Web/RoceTool.Web.csproj -c Release --no-restore -m:1 -v:minimal`：成功，0 警告、0 錯誤；`node --check RoceTool.Web/wwwroot/js/site.js` 通過；`git diff --check` 無差異錯誤。
- 尚未完成瀏覽器實測：此執行環境連線本機 `127.0.0.1:5050` 被 sandbox 拒絕（socket access denied）。

## 2026-10-13 高品質篩選查看連結中斷

### Acceptance criteria

- [x] 掃描進行時，點擊結果列「查看」不再被舊頁完整重載取消。
- [x] 掃描進度改為輪詢狀態 API，不重載整個高品質篩選頁。
- [x] 離開高品質篩選頁後，中止舊頁的進度輪詢。

### Checklist

- [x] 在本機掃描進行中重現「查看」請求被中斷
- [x] 找到掃描頁每五秒觸發完整 AJAX 重載，會 abort 前一個導航請求
- [x] 改為只輪詢掃描狀態並更新進度區
- [ ] 在更新後的執行中網站驗證掃描中「查看」可打開個股詳情
- [x] 建置並檢查差異

### Working Notes

- 實測第一列 `3529` 的詳情 GET 有送出，但頁面仍停留在 `/Screen`；掃描頁的 5 秒 `roceNavigate` 會用相同全域導航器取代並 abort 當前請求。
- 本機掃描狀態 API 可正常回應；每次整頁重載會重跑整個 `ScreenAsync` 與結果表渲染。
- 使用者確認要新增金融業專區頁，顯示金融／特殊業公司清單與財報摘要，不套用一般業 ROCE 分數。

### Finance section checklist

- [x] 新增金融業專區導覽項目與頁面
- [x] 顯示可搜尋的金融／特殊業公司、最新年度與財報摘要
- [x] 每筆摘要可連到個股詳情；金融詳情頁顯示 ROE、EPS、淨利、利息收入、資產與權益，不顯示一般業 ROCE／季度評分區

### Results

- 新增「金融專區」導覽與 `/Finance` 頁，列出支援財報的金融／特殊業公司，可依代號、名稱或產業搜尋；摘要顯示年度、EPS、ROE、淨利、資產與來源。
- 金融公司詳情頁補上年度財報摘要，並略過一般業 ROCE 與品質分數區塊。
- 高品質篩選頁改為每五秒只更新掃描狀態與進度；點擊其他頁面時會取消狀態輪詢，不再讓舊頁的計時器 abort 查看連結。
- `dotnet build RoceTool.Web/RoceTool.Web.csproj -c Release --no-restore -m:1 -v:minimal`：成功，0 警告、0 錯誤。
- `node --check RoceTool.Web/wwwroot/js/site.js` 與 `git diff --check` 通過。
- 尚未在更新後的執行中網站完成瀏覽器確認；目前 `127.0.0.1:5050` 仍載入舊版本，為保留進行中的掃描未重啟該服務。重啟後即可看到新選單與頁面。

## 2026-10-13 背景單次資料收集工具

### Acceptance criteria

- [x] 一次啟動最近七年全市場年報掃描，不必開啟瀏覽器或等待頁面。
- [x] 掃描進度與結果寫入既有 SQLite，背景工作完成後工具可結束。
- [x] 已有掃描執行時不重複啟動，改為監看既有進度。
- [x] README 記載一鍵啟動、前景監看、日誌位置與資料範圍。

### Checklist

- [x] 檢查既有掃描 API、HostedService 與續跑狀態
- [x] 建立背景啟動器，必要時隱藏啟動網站 Host，完成後只停止自己啟動的 Host
- [x] 更新 README 使用方式與增量掃描範圍
- [x] 驗證 PowerShell 語法、建置與安全的啟動流程檢查

### Working Notes

- `MarketScanWorker` 已獨立於瀏覽器頁面執行，但需要網站 Host 存活；掃描狀態與每檔結果存於 SQLite。
- 掃描只補齊指定年度範圍缺少或不完整的年報，不會強制覆寫已完整年度，也不更新股價快取。
- 同一個 SQLite 資料庫不可同時啟動第二個掃描器；背景啟動器先讀狀態，已有 Running 時只監看。

### Risk & Rollback

- Risk level: low；新增本機 PowerShell／CMD 工具與文件，不變更資料表或既有 API。
- Rollback: 移除新增工具檔並還原 README 對應段落。
- Dependencies: Windows PowerShell、.NET 10 SDK、同一個本機 SQLite 資料庫與 MOPS 網路連線。

### Results

- 新增 `tools/start_market_scan_background.cmd` 一鍵入口與 PowerShell 背景監看器；預設掃描最近七年，全程不必開啟瀏覽器。
- 若網站已執行，工具透過本機掃描 API啟動或監看既有工作；若網站未執行，建置並隱藏啟動 Host，掃描完成後停止該 Host。
- 進度寫入 `RoceTool.Web/App_Data/market-scan-background.log`；工具使用獨佔鎖，避免多個工具實例同時啟動掃描。
- PowerShell Parser：語法通過；外部 URL 防護檢查：拒絕非本機 HTTPS 網址。
- `dotnet build RoceTool.Web/RoceTool.Web.csproj -c Release --no-restore -m:1 -v:minimal`：成功，0 警告、0 錯誤；README 與工作紀錄 `git diff --check` 通過。
- 未實際啟動全市場收集：該流程會改寫本機財報資料並可能執行數小時；啟動方式與狀態處理已檢查，第一次執行由使用者的一鍵操作開始。

## 2026-10-13 金融股年度財報盤點與補齊

### Acceptance criteria

- [x] 依金融專區實際呈現欄位定義年度核心完整度，逐股票與年度盤點。
- [x] 以 MOPS 年報補缺，保留一般股掃描範圍與金融業不計 ROCE 的規則。
- [x] 寫入前建立可還原的 SQLite 備份；補資料採逐筆 upsert，避免覆蓋其他來源。
- [ ] 完成後回查年度涵蓋率、核心欄位與明細欄位，列出仍缺與抓取失敗的股票。

### Checklist

- [x] 確認金融專區欄位、既有資料來源與掃描工作狀態
- [x] 盤點 2019–2025 支援金融股年度資料缺口
- [x] 建立可續跑的金融年報補資料工具與單檔 dry-run
- [x] 備份 SQLite 並啟動缺漏金融股年報收集
- [ ] 【進行中】完成全部金融股歷史年報收集
- [ ] 回查寫入筆數、年度完整度及失敗清單，重試暫時性失敗
- [x] 更新 README 與金融專區核心完整度提示

### Working Notes

- 目前資料庫支援金融／特殊業股票 209 家；2019–2025 年度財報均未有任何一筆。2026 年已有 169 家的 Q1/Q2 資料，但不屬於年度報告。
- `/Finance` 依年度列出 EPS、ROE、淨利與資產；核心完整度以 NetIncome、TotalEquity、Eps、TotalAssets 同列非空為準。營收、利息收入、負債及現金流另列欄位覆蓋率，避免金融業未提供特定指標時誤判核心摘要。
- `RefreshStockAsync` 明確略過非一般股；`MarketScanWorker` 只掃描一般股。本工作使用獨立資料路徑，不改變通用 ROCE 評分或掃描狀態。
- SQLite `roce.db` 有 WAL 檔且可能仍由網站開啟；寫入前用 SQLite 線上備份 API 建立一致性備份，確認全市場掃描狀態非 Running，並以獨佔鎖避免重複金融回填。
- 官方 MOPS 的 2882／2025 年報唯讀探測回應 HTTP 200，HTML 約 818 KB；單檔 dry-run 解析出 10/14 欄位，淨利、權益、EPS、總資產及利息收入皆有值。
- 正式掃描每批抓取 3 筆並逐筆儲存；截至 2026-10-13 16:05:23，已處理 99/1,463 個股票年度，資料庫有 94 個核心完整年度；MOPS timeout／無法解析項目待後續重試。
- 一般股掃描仍是 Paused；一般股 2019–2025 年 ROCE/FCF 五欄完整度分別為 532、108、107、110、111、112、207 / 1,783。既有 12,451/12,481 次嘗試中，11,080 次訊息為「找不到完整年度年報」，不可把嘗試完成數當成資料完整數。

### Risk & Rollback

- Risk level: medium；逐筆新增／更新金融股年度財報至既有 SQLite，來源為官方 MOPS，無刪除與 schema 變更。
- Rollback: 以補資料前建立的 `RoceTool.Web/App_Data/roce-finance-backup-<timestamp>.db` 還原 `roce.db`（需先停止網站 Host），或逐筆移除本次新增且 `SourceName = 'MOPS iXBRL'` 的指定年度列。
- Dependencies: .NET 10 SDK、SQLite WAL、官方 MOPS HTTPS 連線；預設範圍 2019–2025，逐筆執行並可從資料庫現況續跑。

### Current Results

- `tools/FinanceBackfill` 已建置；2882／2025 dry-run 核心四欄完整，解析 10/14 欄位。
- 背景回填已開始；寫入前備份 `roce-finance-backup-20261013-155138.db` 通過 SQLite `quick_check`。
- 截至 2026-10-13 16:05:23，已新增 94 個核心完整金融／特殊業股票年度；全數完成與最後覆蓋率待背景工作結束後回查。

## 2026-10-14 使用流程調整：年度匯出、評分解釋、金融名單與月度發現

### Acceptance criteria

- [x] 資料管理可選擇財報年度並匯出該年度 CSV，欄位可供閱讀與沿用現有匯入格式。
- [x] 評分設定逐項說明指標意義、計算公式、權重比例代表的影響與預設比例設計理由。
- [x] 金融專區只列出金融保險業，不把其他特殊編製類型公司當金融股顯示。
- [x] 月度發現改成名稱與操作清楚的外部名單驗證流程，說明資料由使用者提供、結果如何使用。
- [x] Web 建置通過；檢查 CSV 年度篩選與公式／名單邊界，保留目前資料匯入、評分與篩選行為。

### Checklist

- [x] 閱讀網站修改指引、現有工作紀錄及四個功能頁的程式流程
- [x] 核對金融產業代碼／標籤與目前金融專區的分類依據
- [x] 實作年度 CSV 匯出與明確的欄位／單位標示
- [x] 加入指標定義、公式與權重解讀
- [x] 修正金融專區篩選並釐清「月度發現」的實際用途
- [x] 執行 Release 建置與必要的靜態查核
- [x] 更新 README／規格文件及本節 Results

### Working Notes

- 使用者要的是既有本機網站調整；不涉及 Sites 註冊或部署。
- CSV 匯入以 ThousandTWD 保存金額；匯出應選擇單一 FiscalYear，包含 FY 與 YTD 列及來源名稱。
- 目前月度發現實際是驗證使用者從外部收集的股票清單，不會自動搜尋媒體或產生新候選名單；導覽名稱與功能不符。
- 財報編製型態分類會把部分非金融產業標成 Financial；需以官方金融保險產業代碼收窄 Finance 頁顯示範圍，不能無意間改變其他頁既有篩選規則。
- 外部產業代碼 `17` 是現有官方目錄映射中判斷金融保險業的代碼；Finance 頁只收窄顯示條件，保留其他頁面依 `StatementKind` 排除一般 ROCE 的既有規則。

### Risk & Rollback

- Risk level: low to medium；影響資料管理匯出、設定說明與 Finance／Discover 顯示，不改動評分計算或財報資料。
- Rollback: 還原本次涉及的 Razor Pages、頁面模型、導覽、樣式及文件變更。

### Results

- 資料管理新增年度選單；匯出該年度所有 FY／YTD 與不同來源資料，沿用現有 CSV 匯入欄位，金額標示為 `ThousandTWD`。
- 評分設定新增五項指標的簡易意義、公式、預設權重設計考量，以及加權總分／缺漏覆蓋率說明；評分公式與預設權重未改動。
- 金融專區加上官方產業代碼 `17` 條件，特殊財報編製型態不再單獨使非金融產業出現在該頁。
- 導覽與頁面改稱「外部名單驗證」，明說名單由使用者提供、不會自動搜尋或加入觀察；結果顯示公司清單未命中的數量，只讓通過門檻的股票提供手動加入操作。
- 更新 README 與規格基線的對應功能描述。
- `dotnet build RoceTool.Web/RoceTool.Web.csproj -c Release --no-restore -m:1 -v:minimal -p:RestorePackagesPath='C:\Users\zx304\.nuget\packages'`：成功，0 錯誤；1 個 `NU1900` 警告，因目前網路無法取得 NuGet 弱點資料。
- `git diff --check`：通過，沒有空白錯誤。
- `dotnet test RoceTool.slnx -c Release --no-restore`：未能進入測試；舊 `RoceTool.Tests/obj/project.assets.json` 指向 `C:\Users\weichen\.nuget\packages`，目前環境的套件位於 `C:\Users\zx304\.nuget\packages`。測試專案的 restore graph 也未成功完成，因此測試結果尚未驗證；網站 Release 建置已涵蓋本次 Razor 與頁面模型編譯。

## 2026-10-14 金融專區排序與年度 EPS 比較

> 此版將七年 EPS 放在公司列表的設計已由使用者退回；後續以「可排序公司摘要與公司年度詳情」取代。此節保留實作紀錄，不代表使用者接受。

### Acceptance criteria

- [x] 金融專區可依股票代號或指定年度 EPS 排序，搜尋條件可保留。
- [x] 金融專區表格以最近七個年度 EPS 橫向比較為主，缺漏年度清楚顯示，並保留公司詳情入口。
- [x] 其他個股頁與 ROCE 評分流程不受影響。

### Checklist

- [x] 確認現有金融專區只顯示最新年度摘要且沒有排序控制。
- [x] 確認資料庫年度 EPS 範圍為 2019–2025，存在部分年份缺漏。
- [x] 建立金融專區年度 EPS 比較表與排序選項。
- [x] 建置網站並檢查差異與頁面查詢參數。

### Working Notes

- 年度資料須按股票與年度分組，沿用金融專區現有 `ChooseSource` 優先順序選擇同年度來源。
- 預設依最新可用的完整年度 EPS 由高至低排序，並提供逐年度 EPS 與股票代號排序。
- 以資料庫最新完整年度為終點並列最近 7 個年度；無該年度資料使用「—」，不可把缺漏當成 0。

### Risk & Rollback

- Risk level: low；僅變更金融專區頁面模型、Razor 表格、局部 CSS 與功能文件，不改資料、不動一般股評分。
- Rollback: 還原 `Finance.cshtml`、`Finance.cshtml.cs`、`site.css`、README、功能規格及本節紀錄。

### Results

- 金融專區新增股票代號與逐年度 EPS 高至低排序；搜尋與排序共用 GET 表單，套用排序時保留搜尋字串。
- 表格改為最近七年 EPS 對照，依股票／年度沿用來源優先順序取值，空白年度標示「—」，並顯示 EPS 資料年數、最新年報及個股詳情連結。
- README 與功能規格同步更新。
- `dotnet build RoceTool.Web\RoceTool.Web.csproj -c Release --no-restore -m:1 -v:minimal -p:RestorePackagesPath='C:\Users\zx304\.nuget\packages'`：成功，0 警告、0 錯誤。
- `git diff --check`：通過；Git 僅提示既有 LF 檔案未來轉換 CRLF。
- 未執行測試。

## 2026-10-14 金融專區：可排序公司摘要與公司年度詳情

### Acceptance criteria

- [x] 外層每家公司一列摘要，使用全金融名單的同一比較年度；缺該年度不回退到其他年份。
- [x] 可點表頭對公司、市場、EPS、簡化 ROE、淨利及 EPS 資料年數切換升冪／降冪；缺值置底且保留搜尋條件。
- [x] 公司連結進入金融專用詳情，內層並列七個年度的 EPS、連續年度差額與來源，可切換年度財報。
- [x] 無年報、缺 EPS、缺中間年度及不存在公司皆有明確處理；從詳情返回保留原列表條件。
- [x] 金融詳情以盈利與年度報表為主，不展示一般股 ROCE 評分；現有個股頁提供金融詳情入口。

### Checklist

- [x] 閱讀金融列表、個股金融分支、來源選擇與導覽流程，記錄上一版誤解。
- [x] 實作摘要排序及金融股年度詳情。
- [x] 更新樣式、README、規格文件與 lessons。
- [x] 驗證來源選擇、同年度排序、缺值、返回條件及年度切換；建置與桌面／窄螢幕檢查。

### Working Notes

- 原金融列表七年 EPS 欄位過寬；原個股金融分支只有最新年度摘要，沒有年份切換，且均線先於財報。
- 外層的比較年度與七年視窗應取全部金融名單的年度上限，不因搜尋結果改變。
- 簡化 ROE 沿用淨利／期末權益，清楚標示口徑；EPS 缺漏維持 null，不當成 0。
- 金融頁來源優先保留使用者指定，再看 EPS／金融核心欄位與官方來源；兩層共用選擇規則。
- 本次不抓外部資料、不改財報或股票目錄；UI 驗證以 SQLite 副本執行。

### Risk & Rollback

- Risk level: low to medium；新增金融詳情路由，修正列表排序與比較年度顯示，無 schema 或資料寫入。
- Rollback: 還原本節涉及的金融 Pages、共享金融資料選擇、個股金融入口、CSS、文件與驗證程式。

### Dependencies & Environment

- .NET 10、ASP.NET Razor Pages、EF Core SQLite；頁面使用本機年度財報，不要求即時官方 API。
- 測試專案新增 Web 專案參照以驗證 Razor Page 模型與金融資料選擇；以本機 NuGet 快取完成離線 restore，修正舊 assets 的其他使用者路徑。
- 沙箱測試主機初次因 VSTest／testhost 本機通訊逾時（90 秒）中止；改用可進行本機通訊的環境後通過。預覽改放工作區內，避免不同沙箱暫存資料夾的存取限制。

### Results

- 外層 `Finance.cshtml` 改為同年度摘要，六個表頭支援雙向排序、缺值置底；預設 EPS 降冪。比較年度與七年視窗由整個金融名單決定，搜尋不改變基準。
- 新增 `/Finance/Details/{stockNo}`；歷年 EPS 以七列呈現，可選有資料或缺資料的年度，查看財報明細、原始來源與取得時間；返回保留 Query／Sort／Direction。現有金融個股頁補上專用詳情入口。
- `FinancePageData.cs` 共用金融範圍、來源與排序；保留使用者指定來源，再優先 EPS／金融核心欄位、MOPS 與來源時效。EPS 差額只比較相鄰曆年，零 EPS 仍計為有效資料。
- 新增 `FinancePageTests.cs`：金融頁面 8 個案例通過；全測試 `dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-build --no-restore -v:minimal`：32 通過、0 失敗、0 略過。
- `dotnet build RoceTool.Web\RoceTool.Web.csproj -c Release --no-restore -m:1 -v:minimal`：成功，0 警告、0 錯誤；本次追蹤檔案 `git diff --check` 通過。
- Playwright 以 SQLite 副本檢查：六欄共 12 次升／降冪排序符合數值順序；搜尋 288 → ROE 排序 → 富邦金 → 缺漏 2024 → 已收錄 2022 → 返回，原查詢／排序完全保留。
- 桌面 1365px 與手機 390px：頁面本體無橫向溢出、表格獨立橫捲、公司欄固定；手機切到國泰金 2024 年 EPS 顯示 7.29。鍵盤 Enter 可排序、方向鍵可橫捲；瀏覽器主控台 0 錯誤／警告。
- 宏遠證無年度資料時仍顯示 2019–2025 七個缺漏年度與資料管理入口，未回退或假造數值。
- 畫面證據：`.playwright-mcp/finance-overview-20261014.png`、`.playwright-mcp/finance-company-20261014.png`。README、規格與需求誤解 lessons 已同步。
- 驗證預覽 Host 已停止，暫存 SQLite 副本與執行檔已清除，僅保留畫面證據。

## 2026-10-14 金融年報補漏、股利與獲利口徑

### Acceptance criteria

- [x] 富邦金等金融股缺年度先確認官方來源，補入實際取得的年報，不把暫時抓取失敗當作不存在。
- [x] 外層保留可排序公司摘要，加入有年度口徑的普通股配息；現金／股票股利與殖利率區分。
- [x] 點一次公司即可並列年度 EPS、股利及財報核心欄位；同頁切公司／返回列表保留原條件。
- [x] 金控分析標示合併與歸屬母公司淨利，納入已取得的子公司獲利來源，不重複加總。
- [x] 缺漏、資料口徑、來源與驗證範圍明確；其他股評分與使用者追蹤資料不受影響。

### Checklist

- [x] A 理解現有資料缺漏、官方資料來源及上下層導航。
- [x] B 修正年報取得與來源口徑，取得股利／子公司獲利並安全回填。
- [x] C 改善公司摘要與單層年度工作頁，加入回歸測試。
- [x] D 建置、測試與瀏覽器確認，記錄結果及限制。

### Working Notes

- 先前回填已結束，120 筆無法解析、113 筆請求例外；須區分官方無資料與請求失敗。
- 股利以盈餘年度對照 EPS，並註明實際發放年度；不得用目前殖利率推算歷史配息。
- 金控合併獲利已包含子公司，子公司數據只用於組成分析，不再加進合併淨利。
- 年度比較放在公司主頁直接展示，選年度只調整同頁補充明細。

### Risk & Rollback

- Risk: medium；年報解析、金融頁面與新增資料表，既有來源及使用者指定資料保留。
- 資料寫入前以 SQLite online backup 保存一致快照；按公司／年度／來源 upsert，無刪除或追蹤變更。
- Rollback: 還原本次頁面／解析程式；新增表可保留不用，回填資料按來源與取得時間辨識；完整 DB 回復需停止程式後使用備份，避免覆蓋後續使用者資料。

### Dependencies & Environment

- .NET 10、EF Core SQLite、MOPS／TWSE／TPEx與公司投資人關係公開資料；外部請求需保留 TLS 驗證、限時與重試上限。

### Results

- 年報缺漏來源：富邦 2021／2023／2024 前次逾時；四家上櫃券商前次 TLS 連線失敗。現有 iXBRL 標籤／context 正常，保留 TLS 驗證，增加 65 秒逾時及一次有界重試。
- 實際回填缺漏 62 筆：首輪 61 成功，上海商銀 2022 再試成功。現有產業代碼 17 名單 41 家的 2019–2025 共 287 個年度核心欄位已收錄；此為本機名單覆蓋，仍含先前已說明的下市三商壽舊目錄列，不等於 41 家均仍掛牌。
- 股利取自 MOPS 新版 `ajax_t05st09_2`、`qryType=2`，普通股共 287 筆（41 家 × 7 年）。保留盈餘／公積、現金／股票分項及擬議狀態；不推算除息日或入帳日。富邦 2025 盈餘年度現金 4.25，股票 0；國票金 2025、康和證 2024 仍標示含擬議。
- 富邦與國泰七年 MOPS 歸母淨利已補齊；原 EPS／來源／使用者偏好保留。新增欄位與原財報來源口徑核對一致；新舊核心數值或報表口徑不同時拒絕混入。合併本期淨利與歸母淨利並列，不將子公司淨利再加進母公司。
- 子公司獲利候選與實際入庫 14 筆：富邦／國泰 2024、2025 的主要子公司官方法說來源，逐筆保存損益口徑。未宣稱全部金融公司／七年獲利組成都完整；不做未知匯率換算、加總差額或貢獻百分比。
- 公司頁直接顯示七年 EPS／股利／淨利／權益與其他財報欄位，無年度第二層頁面；列表九個表頭可雙向排序；上一家／下一家依原排序及搜尋切換。行情頁來回也保留條件。原個股金融入口直接導向專用分析。
- 修正 `site.js`：相同頁面的 native hash `popstate` 不再重新抓頁並重設捲動；真正換公司／回上一頁仍更新正確內容。
- 完整股利不會被缺分項的新回應覆寫，官方查詢失敗保留舊資料；公司頁的股利更新已用資料庫副本實際 POST 成功，7 年更新並保留原搜尋／排序。
- `dotnet build RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-restore -m:1 -v:minimal`：網站、Infrastructure、Core 與測試建置成功，0 警告／錯誤；兩個回填工具也已成功建置。
- `dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-build --no-restore -v:minimal`：42 通過，0 失敗、0 略過；包含普通／特別股、年度、分期去重、null、配發率、雙向排序、來源口徑、相容 schema、資料保留。
- 瀏覽器：桌面 1365px 與手機 390px，九欄共 18 次排序、單次進公司看到七年、富邦→國泰→返回、行情來回及 native hash／上一頁皆已驗證。表格獨立橫捲、鍵盤 Enter 排序、方向鍵橫捲；頁面本體無水平溢出。區塊頂端約 100px、導覽底緣約 79px，無遮擋；主控台 0 錯誤／警告。
- SQLite `quick_check=ok`；線上備份後寫入。對照首個備份：Stocks、Watchlist、範圍外財報差異皆 0；資料稽核 `.playwright-mcp/finance-data-audit-20261014.json`。畫面證據 `.playwright-mcp/finance-overview-income-20261014.png`、`.playwright-mcp/finance-company-income-20261014.png`。
- 驗證使用 SQLite 副本；不代表正式部署。預覽服務與暫存副本收尾清除，保留官方診斷回應與畫面證據。
- 已另外啟動本機主站 `http://127.0.0.1:5050/Finance` 供使用者查看（exec session 85411）；實際主站 GET 確認 41 家七年 EPS 齊全、富邦七年資料與現金股利 4.25，無額外年度第二層。資料副本的驗證服務已清除。

## 2026-10-14 金融股價與 5% 配息參考

### Acceptance criteria

- [x] 公司列表直接顯示官方收盤股價、交易日期與來源，股價可排序。
- [x] 顯示現金殖利率與達到 5% 的現金股利參考價，可排序／篩選；計算採同盈餘年度股利。
- [x] 股利面額合計另作參考，現金／股票分開說明；不把官方不同口徑殖利率直接拿來判斷現金 5%。
- [x] 無股價、交易日期未知、零／負值、股利缺漏／擬議都有明確處理；舊價格不冒充即時行情。
- [x] 公司切換、返回列表、行情往返仍保留查詢與排序條件；測試、建置及瀏覽器驗證通過。

### Checklist

- [x] A 確認股價資料覆蓋與官方交易日來源，定義殖利率口徑。
- [x] B 實作計算與列表／詳情價格區塊，補入最新官方價格。
- [x] C 驗證數值、排序、缺值、篩選及手機／桌面操作。
- [x] D 重啟自己啟動的本機服務，交付可直接檢視的版本與限制。

### Working Notes

- 使用者更正：股利與 EPS 已展示，但股價藏在行情頁，無法在金融比較頁判斷配息／價格關係。
- 現金殖利率 = 普通股現金股利（含公積現金）÷ 最新可用官方收盤價 × 100%；5% 參考價 = 現金股利 ÷ 0.05。
- 股票股利另列；「現金＋股票配發面額」僅為股利合計參考，不能當實際現金收益或總報酬。
- 5% 為使用者觀察門檻；已申報年度股利不保證未來維持，來源不提供實際入帳日。

### Risk & Rollback

- Risk: medium；金融顯示與價格更新。沿用既有官方價格來源，保留來源／交易日，不改財報、追蹤或評分。
- 寫入前 online backup，僅更新金融股票的行情欄位；官方錯誤保留舊資料。還原新增頁面／計算程式即可回復 UI，行情備份保留。

### Results（2026-10-15）

- 新增收盤、現金殖利率、5% 現金參考價三個排序欄與只看達5%篩選；公司頁將股價、交易日、現金股利、試算與公式並列。篩選依最近7日內有效收盤與未四捨五入值；擬議仍明示。
- 既有官方來源有各股票交易日期，不更換來源或用取得日期冒充交易日。實際金融行情更新40家，未取得新價1家保留。富邦資料：2026-10-14收盤160.50、2025盈餘年度現金4.25、試算2.65%、5%現金參考價85.00。
- 用online backup後更新，行情服務只複製金融17／支援股票的報價欄位；PE/PB/官方殖利率、一般股、財報、追蹤不變。修正既有錯誤未來日期造成新官方有效資料無法修復的問題。
- `dotnet build RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-restore -m:1 -v:minimal`：成功，0警告、0錯誤；`dotnet test ... -c Release --no-build --no-restore -v:minimal`：49通過，0失敗／略過。行情工具建置成功。
- 瀏覽器驗證：股價／殖利率／參考價共6次雙向排序正確；checkbox篩選6家公司、進公司、返回仍保留條件；公司頁七年資料保留。1365px／390px無頁面水平溢出，價格區塊定位約100px；主控台0錯誤／警告。股價更新POST實際成功40家、保留1家並保持OnlyTarget與排序。
- 本機原有服務期間被關閉；一次重啟遇5050已占用，因此先檢查既有服務並驗證其頁面。之後確認已釋放才啟動最後版；現行自己的exec session15683、本機5050，可供使用者檢視。未停止未知程序。
- 畫面證據：`.playwright-mcp/finance-price-overview-20261015.png`、`.playwright-mcp/finance-price-company-20261015.png`。README與功能規格同步；`git diff --check`通過。

## 2026-10-15 專業金融分析調整方向

- [x] 閱讀使用者附件，對照現有財報／股利／行情模型。
- [x] 查證IFRS17／TW-ICS、FVOCI與CSM官方定義；未將附件中的固定影響分數或數值當成已驗證模型。
- [x] 整理六項優先順序及分階段驗收至 `docs/finance-analysis-roadmap.md`。
- 此節為研究與建議；資料版本、業務KPI、配息能力、正常化估值及總體事件映射尚未實作。

## 2026-10-15 個股 ROCE 核心分析架構建議

### Acceptance criteria

- 依目前程式碼與測試盤點一般個股分析，明確區分既有功能與建議。
- 以少數指標、ROCE 核心為原則提出優先方向，不推定未提供的書籍內容或作者門檻。
- 建議涵蓋期間／來源／缺資料、品質與估值的角色，保留金融業獨立分析。
- 本輪為架構諮詢，不變更產品程式、財報、評分設定或觀察清單。

### Checklist

- [x] A 閱讀既有規格、經驗記錄與目前分析入口。
- [x] B 核對公式、評分、篩選及個股呈現，整理少指標方案。
- [x] C 完成既有測試執行嘗試及限制記錄，查證必要財務概念的一手來源。
- [x] D 提供具體優化順序與驗收方式，記錄證據及限制。

### Dependencies & Environment

- .NET 10、Razor Pages、Core 計算與 SQLite 分析服務；本輪不啟動資料回填或外部財報更新。
- 工作目錄有既有未提交變更，以目前工作目錄為準，不還原其他修改。

### Working Notes

- 目前已有七年 ROCE、FCF、年度末 PE、TTM EPS 與同業／規模排名；優化應先整理判斷層級，避免重複新增指標。
- 風險低：僅追加本輪諮詢與驗證紀錄；無產品或資料庫異動。

### Results

- 新增 `docs/stock-analysis-roadmap.md`：五項方向、現況證據、建議流程、實作順序與驗收條件。保留現有 Core／Infrastructure／Web 分層。
- 優先缺口：YTD／FY 分數差、篩選同業混年度、TTM 未檢查相鄰季度、部分資料仍能滿分與 FCF 核對 null 顯示 OK。未量測本機資料實際受影響公司數。
- 程式的預設權重已核對；未查詢資料庫目前的自訂範本，因此不宣稱使用者目前一定採預設設定。
- 一手財務資料：ACCA Financial statements interpretation；IFRS IAS 7。建議與書中方法分開，未假定未提供的作者門檻。
- .NET SDK 10.0.402；執行 `dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Audit --no-restore -m:1 --filter 'FullyQualifiedName~FinancialCalculatorTests|FullyQualifiedName~ScoreEngineTests|FullyQualifiedName~StockScreenTests' -v:minimal`。Core、Infrastructure、Web、Tests 已建置成功；vstest.console 在 90 秒後無法連線 testhost，測試回合中止，exit code 1，不能宣稱測試通過。
- 未為架構諮詢變更測試執行環境；之後可在可用的測試環境用相同命令重跑。無瀏覽器、實際供應商或投資績效回測驗證。
- `git diff --check -- docs/stock-analysis-roadmap.md tasks/todo.md` 未發現空白錯誤；只有既有行尾轉換提示。本輪沒有修改產品程式或金融資料。

## 2026-10-15 ROCE 失效情境與漏網機會研究題綱

### Acceptance criteria

- 將使用者的報表造假、結構性風險及 Apple／NVIDIA 機會遺漏疑問，整理為可直接交給其他 AI 的研究題目。
- 提供可獨立理解的專案基準，區分程式預設、使用者實際策略未知項目及尚未實作提案。
- 要求案例使用當時可取得資訊、失敗對照及防護規則的誤殺成本，不預設策略必然獲利或一定漏掉贏家。

### Checklist

- [x] A 核對現行公式／預設與前輪建議邊界。
- [x] B 查閱監管案例與回測偏誤的一手參考。
- [x] C 製作共用背景、獨立研究問題及統一交付格式。
- [x] D 檢查題目完整性、來源與文件，交付研究題綱。

### Working Notes

- 本輪是準備研究問題，不先執行完整歷史回測或修改投資篩選規則。
- Apple／NVIDIA 為使用者指定的案例；需先檢驗是否被實際公式排除，不能以今日成功預設過去一定可識別。
- 風險低；僅新增文件與本輪稽核紀錄，無產品或資料異動。

### Results

- 新增 `docs/roce-research-questions.md`，整理 7 個可獨立研究的題目：舞弊、結構性衰退、投入資本口徑、Apple／NVIDIA 是否漏選、估值、投資組合風險，以及最小防護取捨。
- 文件包含可直接貼給其他 AI 的共用背景與總提示，列明專案公式、程式預設權重與篩選條件；清楚標記實際使用設定尚未確認、歷史買賣策略尚未定義。
- 規定使用事件發生時已公告的資料重算，成功案例要有相似失敗對照，補強提案要同時計算錯殺代價；未把事後股價表現當作當時可知資訊。
- 第一手研究入口包含 SEC 的 WorldCom、Luckin Coffee 文件及 CFA Institute 的回測偏誤說明；案例只作研究起點，須由研究者核實策略是否曾選入。
- `git diff --check -- docs/roce-research-questions.md tasks/todo.md` 無空白錯誤；只有 `tasks/todo.md` 行尾轉換提示。未執行測試，本輪只製作文檔，沒有修改產品程式與財務資料。

## 2026-10-15 ROCE 產品調整順序

### Acceptance criteria

- [x] 將使用者提出的翻車風險和錯過機會疑慮轉為分階段產品調整建議。
- [x] 先保留嚴格 ROCE 篩選規則，另提供人工例外研究空間；不把回顧案例直接變成買入規則。
- [x] 每階段列出實作重點、使用者可見效果與驗收方式。
- [x] 本輪僅提供產品路線建議，不更動程式、資料庫及評分設定。

### Results

- 在 `docs/stock-analysis-roadmap.md` 新增四階段實作建議與最小首版：資料狀態及期間正確性、個股 ROCE 主流程、嚴格篩選／例外研究分流、舞弊警訊／估值／績效邊界。
- 特別保留人工例外研究清單，不將其視為買入建議，也不默默降低原篩選門檻。
- 確認目前財報模型沒有標準化應收款、存貨及關係人交易等欄位，因此暫不能直接聲稱產品可偵測完整舞弊風險。
- `git diff --check -- docs/stock-analysis-roadmap.md tasks/todo.md` 無空白錯誤；產品程式與資料未修改，本輪未執行建置或測試。

## 2026-10-15 ROCE 個股分析第一階段

### Acceptance criteria

- 修正季報 YTD 與年度分數直接相比的畫面訊息。
- TTM EPS 只在四季連續且每季數值完整時標示完整。
- Screen 預設使用共同年度，逐項顯示選用年度與完整性；缺值仍保留未知。
- 現金流沒有足夠比較資料時明確顯示「資料不足」，不以 OK 代表已核實。
- 建置通過、文件與程式差異檢查完成；不改寫工作樹上先前未提交的財務研究功能。
- 將完成版本推至使用者指定的 GitHub 儲存庫 `https://github.com/Weichen5700/FROCE`。

### Checklist

- [x] A 確認共享工作樹與既有改動，定位第一階段最小變更。
- [x] B 實作同期間呈現、TTM 連續性及資料狀態。
- [x] C 執行建置和差異檢查，確認敏感資料與生成檔不進版控。
- [ ] D 提交目前可版本化的專案變更並推送至 GitHub。

### Risk & Rollback

- Risk: medium；修改財報判讀與篩選呈現，不調整既有 ROCE 門檻、評分權重、財報或追蹤資料。
- Rollback: 推送的變更以單一 commit 提交；必要時可 revert 該 commit。

### Dependencies & Environment

- .NET 10、Razor Pages、Core／Infrastructure／Tests 專案。
- 當前 `master` 沒有 Git remote，且工作樹包含大量既有未提交的金融功能與本機資料；僅納入相關版本化程式／文件，不納入資料庫、金鑰、個人清單、快取及瀏覽器證據。

### Working Notes

- 使用者指示先做建議的第一階段並推送此版本。
- 推送目的地為使用者指定的 `https://github.com/Weichen5700/FROCE`；遠端目前沒有 refs，預計推送 `master`。

## 2026-10-16 ROCE 風險提示與例外研究佇列

### Acceptance criteria

- 個股頁提供可追溯的財報風險提示；觸發時只標示待核對，不判定舞弊；缺資料與未觸發明確分開。
- 初版只使用現有年度營收、淨利、營業利益與營業現金流欄位，呈現透明規則及期間／數值證據。
- 使用者可從個股進入例外研究佇列，記錄未通過 ROCE 的原因、研究筆記、狀態與下次檢視日。
- 例外佇列與正式篩選／觀察清單分開，資料存於忽略的本機 App_Data。
- Release 建置與差異檢查完成；不覆蓋工作樹上既有的金融研究變更。

### Checklist

- [x] A 核對現有財報欄位及外部名單／狀態儲存模式。
- [x] B 實作保守的年度風險提示與本機例外研究佇列。
- [x] C 執行 Release 建置、diff check，檢查個人資料不會進版控。
- [x] D 只提交本輪檔案並推送至 FROCE。

### Risk & Rollback

- Risk: medium；新增本機研究狀態與可解釋提示，不變更 ROCE 門檻、評分或持倉。
- Rollback: 單一 commit，可用 `git revert <commit>` 回復；佇列 JSON 為本機狀態，不進版控。

### Working Notes

- 使用者希望把討論的舞弊／結構性風險及錯過高成長公司的問題轉成產品改善。
- 推送後已存在未提交的金融研究變更；本輪需逐檔 stage，避免混入其他工作。

### Results

- 個股頁新增近三年現金流／淨利差異與營收／營業利益連續下滑提示，使用三個連續年度及一致財報口徑；逐張卡顯示數值、來源、資料不足狀態及限制，不判定舞弊。
- 新增本機例外研究佇列，可記錄一般業股票、研究理由、狀態及下次檢視日；與正式 ROCE 篩選及觀察清單分開，JSON 保存在被忽略的 `RoceTool.Web/App_Data`。
- `dotnet build RoceTool.slnx -c Release -m:1 -v:minimal -p:BaseOutputPath=tmp/phase2-build/` 建置成功，0 個錯誤；只有 NuGet 弱點資料服務無法連線警告。未執行測試。
- `git diff --cached --check` 通過；本輪提交 `18476dc` 已推送至 FROCE `master`。未提交既有 CTBC／金融研究工作樹變更。

## 2026-10-21 長期投資框架與跨領域網站優化規劃

### Acceptance criteria

- 先保存目前網站來源版本與既有未提交的中信金研究，將備份分支推至使用者確認的 GitHub 儲存庫；維持原工作分支及暫存區。
- 根據兩份使用者附件及目前程式碼，區分個人投資哲學、策略、共同提問、領域應用與研究回顧。
- 提出企業、銀行股、國家、房地產的不同指標／主體／來源要求，以及可逐步實作的修改位置與驗收。
- 附件中的示例分數、配置比例與文字公式視為待評估素材，不直接成為網站規則。
- 本輪交付備份及規劃文件；產品頁面、篩選規則、財報及個人資料維持目前行為。

### Checklist

- [x] A 閱讀記憶索引、兩份附件、經驗紀錄及目前程式碼；平行取得框架與 repo 盤點。
- [x] B 建立修改前來源快照，經使用者確認後推送至獨立 GitHub 備份分支。
- [x] C 完成哲學／策略與四領域的分期設計、資料契約、驗收及回復方式。
- [x] D 核對遠端 SHA、備份內容、來源差異與本機測試結果，完成交付紀錄。

### Dependencies & Environment

- .NET SDK 10.0.402、Razor Pages、Core／Infrastructure／Web／Tests；不新增套件或替換技術堆疊。
- `origin` 為 `https://github.com/Weichen5700/FROCE.git`；起點 `master`／`18476dc07d4e15c21f0b4c98c473158d8138b557`。
- GitHub 連接工具回覆 unavailable；Git 預設連線遇憑證鏈錯誤，改用單次 `-c http.sslBackend=schannel`，維持 TLS 驗證，不修改全域設定。
- GitHub push 初次被自動核准審查拒絕，要求確認儲存庫與 payload；使用者明確回覆同意後才推送成功。

### Risk & Rollback

- Risk: low（本輪文件）；GitHub 備份為新增分支，不移動遠端 `master`。
- 備份含 10 個已檢查的現況異動檔案及既有版本樹；排除忽略的 App_Data、資料庫、金鑰、個人清單與產出檔。這是來源版本備份，不是本機執行資料的完整災難復原。
- 後續檢視舊版可用 `git worktree add --detach ../FROCE-baseline-20261021 f5235b42250b46ecb63a80af547b59c9d03d1ee8`，在另一個資料夾執行；目前不建立 worktree，也不切換或重設使用者工作目錄。
- 本輪文件可單獨移除新增文件及本節以回復；後續新增研究功能應獨立提交，不遷移既有 FinancialStatements 或觀察清單。

### Working Notes

- 使用者希望先理解與提出陸續修改方式；本輪不直接把四領域全部做成正式功能。
- 原首頁是觀察清單；先增加哲學與策略入口，之後新總覽成熟再調整首頁。
- 保留企業 ROCE 與金融獨立流程；國家與房地產不塞入股票代號或 FinancialStatement。
- 跨領域共用問題 ID 與證據／反證流程，不共用財務門檻、總分或投資排名。
- 原附件中的評級與示例分數有不一致；建議先使用研究狀態，不採自動配置／買賣規則。
- 備份分支 `codex/baseline-before-investment-framework-20261021`，快照 `f5235b42250b46ecb63a80af547b59c9d03d1ee8`；原 `master` 與未提交變更保留。

### Results

- 新增 `docs/long-term-investment-framework-roadmap.md`：哲學／策略／提問／應用／回顧五層，完整八問領域轉譯、現有程式對照、資料契約及四期修改／驗收。第一期建議先加唯讀入口，第二期接企業與銀行並保存研究，第三期加入國家／房地產，第四期做回顧與跨領域假說驗證。
- 獨立審閱核對目前路徑與契約，補上研究標的當時快照，避免之後修改 ETF、房屋用途或銀行研究主體時改寫舊回顧語意。
- 原網站快照 `f5235b42250b46ecb63a80af547b59c9d03d1ee8` 已推送備份分支，`git -c http.sslBackend=schannel ls-remote origin refs/heads/master refs/heads/codex/baseline-before-investment-framework-20261021` 核對成功；遠端 master 維持 `18476dc07d4e15c21f0b4c98c473158d8138b557`。
- 備份的 8 個產品／研究來源異動檔案與本機 Git blob 全數相符；另外 2 個 tasks 檔案在備份後只追加本輪紀錄。版本樹未含 App_Data、資料庫或憑證路徑，本機維持 master 且原暫存區為空。新規劃文件留在本機，未混入修改前快照。
- 初次工作樹驗證：`dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-restore -m:1 -p:BaseOutputPath=tmp/investment-framework-baseline/ --logger 'trx;LogFileName=baseline.trx' --results-directory tmp/investment-framework-verification -v:minimal` 在測試開始前遇 `MSB3021`；舊 bin/tmp 產物被重複納入，路徑超過上限。已保留診斷概要，核對絕對路徑後清除本輪建立的四個失敗輸出目錄，未刪除既有產物或改產品設定。
- 將上述精確 Git 快照用 `git archive` 展開至乾淨的 `tmp/framework-baseline-src`。方案預設平行還原回報失敗但無具體錯誤，改用專案單節點還原：在該目錄執行 `dotnet restore RoceTool.Tests\RoceTool.Tests.csproj --disable-parallel --ignore-failed-sources -m:1 -p:NuGetAudit=false -v:minimal`，四個專案還原成功。NuGetAudit=false 僅用於此還原命令，不修改專案，也不代表已完成弱點檢查。
- 乾淨快照的 `dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-restore -m:1 --logger 'trx;LogFileName=baseline.trx' --results-directory ..\investment-framework-verification -v:minimal` 完成 Core／Infrastructure／Web／Tests 編譯，但受限執行環境的 vstest 在 90 秒後無法連線 testhost，回合中止，不能算通過。
- 放行本機測試程序後，在同一乾淨目錄執行 `dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-build --no-restore -m:1 --logger 'trx;LogFileName=baseline-verified.trx' --results-directory ..\investment-framework-verification -v:minimal`：**71 通過、0 失敗、0 略過**。證據：`tmp/investment-framework-verification/baseline-verified.trx`；驗證的是修改前快照既有測試。
- `git diff --check` 及新文件 `git diff --no-index --check -- NUL docs/long-term-investment-framework-roadmap.md` 無空白錯誤，只有行尾轉換提示。沒有產品程式／財報／資料庫異動；本輪未做瀏覽器、實際供應商 API、部署或投資績效驗證。

## 2026-10-21 哲學與策略第一階段實作

### Acceptance criteria

- 主導覽可進入穩定網址 `/Philosophy`，現有觀察清單與分析入口保持可用。
- 清楚區分原則草稿與策略待定項目，不代填配置比例、風險承受度或個人正式偏好。
- 共通八問可以切換企業／銀行股／國家／房地產的提問、證據需求與反證提示；切換後重新整理／返回均對應正確。
- 企業與銀行連到既有分析入口；國家與房地產明示研究模板，沒有虛構分數、資料或可保存表單。
- 桌面／手機、鍵盤、原生展開、AJAX 往返與無 JavaScript 情況可用；建置及適用既有測試通過。

### Checklist

- [x] A 核對規劃、既有導覽／樣式／AJAX 與備份界線，分工唯讀內容及相容性檢視。
- [x] B 新增唯讀領域內容、Razor 頁、專區樣式與導覽入口。
- [x] C 對乾淨來源副本建置／測試，檢查實際桌面／手機、鍵盤及連結往返。
- [x] D 獨立 diff 審閱，更新規劃實作狀態與驗證紀錄，交付本機頁面。

### Dependencies & Environment

- 沿用 .NET 10／Razor Pages／既有 CSS，不新增套件。套用 Sites 技能的 local-only 流程；不註冊或發布新的託管網站。
- 對目前來源建立忽略的乾淨驗證副本，避免舊 bin/tmp 產物再被遞迴納入。測試需要允許本機 testhost 連線。
- 伺服器啟動前查核埠；不終止未知程序。預覽使用獨立的乾淨副本資料目錄，不連到原本 App_Data。

### Risk & Rollback

- Risk: low；增加唯讀頁與導覽，不改財報、資料庫、評分、清單或既有金融研究內容。
- 回復方式：移除新增頁／內容／專區 CSS 與新增連結即可；無資料遷移。既有備份 `f5235b4` 保留。

### Working Notes

- 領域切換使用伺服器端白名單與原生 GET 連結，問題使用原生 details，不需要額外初始化腳本。
- 專區樣式透過既有全站 CSS 引入，確保由既有 AJAX 導覽進入時也已載入；選擇器以 `.framework-` 為範圍。
- 第一期只讀框架與研究提示，保存答案、編輯策略、版本回顧留在後續階段，不呈現無法使用的操作按鈕。

### Results

- 新增 `RoceTool.Web/InvestmentFrameworkCatalog.cs` 與 `Pages/Philosophy/Index.cshtml(.cs)`；主導覽新增哲學與策略，專區 CSS 沿用既有暖色／綠色視覺，並在 1180px 以下提早換行主導覽。原首頁仍為觀察清單。
- 專區包含五項原則草稿、六項策略待定問題，以及四領域共 32 組研究／證據／反證提示。`domain` 只接受 `company`、`bank`、`country`、`real-estate`，未知值回退企業；沒有額外 JavaScript、評分或儲存。
- 企業／銀行連到既有 `/Stocks/Search` 與 `/Finance`；國家／房地產明示未串接資料。個人研究保存、正式策略編輯與歷次比較尚未實作，不顯示無法使用的儲存按鈕。
- 驗證副本為 `tmp/framework-phase1-src`，來源為目前版本化檔案與待納入來源，排除忽略的 bin／obj／tmp／App_Data。以下建置結果來自此乾淨副本；沒有變更原本資料庫、財報、篩選或清單。
- `dotnet build tmp\framework-phase1-src\RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-restore -m:1 -v:minimal`：最終建置成功，0 警告、0 錯誤。
- 在副本執行 `dotnet test RoceTool.Tests\RoceTool.Tests.csproj -c Release --no-build --no-restore -m:1 --logger 'trx;LogFileName=phase1-final.trx' --results-directory ..\framework-phase1-verification -v:minimal`：**71 通過、0 失敗、0 略過**。測試需要允許本機 testhost 連線；證據為 `tmp/framework-phase1-verification/phase1-final.trx`。
- Playwright 實際驗證 1365／1024／850／390／320px：頁面與主導覽無水平溢出，章節錨點都在 sticky header 下方。四領域切換、重新整理、上一頁／下一頁、八問展開收合、鍵盤 Enter／Space 與焦點樣式、既有企業／金融／觀察清單 AJAX 往返均通過。
- 關閉 JavaScript 的 390px 情境：領域切換與原生鍵盤展開通過；空字串、未知、HTML 及大小寫不符的 query 安全回退，不將原輸入當 HTML。瀏覽器錯誤 0、警告 0。
- 視覺檢查發現中文緊接隱式 Razor 表達式被當成字面文字，已改為 `@(domain.Name)`，重新建置及測試後，完整瀏覽器流程再次通過；另逐領域確認 32 個標題都正確顯示名稱，已記錄 lesson。
- 瀏覽器重現腳本與結果：`.playwright-mcp/framework-phase1-qa.js`、`framework-phase1-results.json`；畫面：`framework-desktop-20261021.png`、`framework-bank-desktop-20261021.png`、`framework-real-estate-mobile-20261021.png`。生成證據均忽略，不提交個人或測試資料。
- 獨立代理唯讀審閱新增頁、白名單、路由、ARIA、CSS 與功能界線，無待修實質問題。README 及本方案狀態已更新；`git diff --check` 與新檔空白檢查通過。沒有 stage、commit 或 push 本期變更，原本其他未提交修改保留。
- 交付預覽為 `http://127.0.0.1:5051/Philosophy`，在獨立副本資料目錄執行，不使用原網站的 App_Data；因此原清單不會出現在此預覽。此服務只監聽 loopback，尚未公開部署。
- 預覽執行命令（副本的 RoceTool.Web 資料夾）：`dotnet bin\Release\net10.0\RoceTool.Web.dll --AppUrl=http://127.0.0.1:5051 --OpenBrowser=false --Logging:LogLevel:Microsoft.EntityFrameworkCore.Database.Command=Warning`。本期執行 session 92637；若之後重建須先停止自己啟動的預覽以釋放 DLL。記錄層級只對此程序生效。

## 2026-10-21 金融股提問與衍生分析缺口盤點

### Acceptance criteria

- 依使用者澄清，先提供 MD 問答衍生分析與現有工具的差距，不先修改查詢 UI。
- 每項以「提問 → 原始資料 → 衍生分析 → 現有支援／缺口」對照；區分銀行、上市金控、壽險及國家銀行體系。
- 清楚區分資料已收錄但尚無計算、真正缺資料，以及需要證據支持的因果假說。
- 財務定義以一手來源核對；例子明示期間、主體、公式與資料來源，未知不補零。

### Checklist

- [x] A 閱讀使用者 MD、既有金融頁／計算／研究資料，確認本輪為分析資料交付。
- [x] B 核對金融指標定義、盤點現有支援與新增資料需求。
- [x] C 整理優先順序與一個可重現的研究資料例子。
- [x] D 檢查來源、公式與證據界線，交付盤點文件及重點說明。

### Dependencies & Environment

- 以目前工作樹及 samples/finance-research-*.json 為現況；不把前次乾淨預覽沒有原資料庫當成產品沒有資料。
- MD 為使用者多次問答的討論成果；其傳導鏈、評分與配置範例仍需逐項驗證。
- Risk: low，僅新增研究盤點及執行紀錄；不更新財報、行情、個人資料或程式。

### Working Notes

- 使用者澄清重點是 MD 針對問題延伸的不同數據分析，可能超出現有工具；不是只多加幾個搜尋欄位。
- 保留第一階段已完成的哲學／策略頁與原本金融研究修改，不更改現有網站行為。

### Results

- 新增 `docs/finance-question-derived-analysis-gaps.md`：九個研究問題對應原始數據、衍生分析及現有缺口；提供 NII 量價拆解、信用比率、資本層級、ROE／P/B 的分析方向，以及優先補資料清單。
- 盤點目前 5 家、171 筆觀察，其中 6 筆數值為 null／未量化；金控、銀行及壽險主體分開，保留原本一組國泰獲利橋接。部分公司未提供 bridges 屬性；計數時不把 PowerShell 的空值集合包裝算成橋接紀錄。
- 以本機中信銀行 2024FY→2025FY 資料示範：NII +21.57%、淨手續費 +10.89%、年度 NIM +16 bp；CAR +0.69 個百分點而 CET1 −0.09 個百分點。計算前逐項核對主體、單位、Basis、SourceVersion、AccountingRegime；來源版本不同的群組不拼成因果橋接。
- 一手定義核對 BIS／IFRS；FDIC 官方研究以搜尋摘錄核對，全文回覆 403。原 MOPS PDF 本輪無法開啟，例子明確標記為目前研究檔的歷史值，未宣稱重新驗證官方數字或最新公告。
- 獨立代理唯讀審閱公式條件、現況及資料缺口、null 與版本限制，無待修實質問題；新文件空白檢查通過，只有既有行尾提示。
- 本輪沒有新增金融查詢或分析功能，沒有執行建置／測試／瀏覽器；沒有把前輪 71 項通過當成金融衍生分析已實作的證據。第一階段網站維持原狀。

## 2026-10-21 金融股缺口補齊可行性

### Acceptance criteria

- 回答是否能補及如何分批補，區分資料可取得、程式可實作與因果判斷的界線。
- 實際核對至少一個官方公開來源及既有中信法說原檔，確認資料欄位與主體，不只列可能來源。
- 給出現有資料可做的最小分析卡、需要新增的資料、人工覆核項目及可驗收條件。
- 本輪是可行性評估與來源驗證；不宣稱已將新分析放入網站或完成全公司資料擷取。

### Checklist

- [x] A 重讀缺口盤點、程式模型及既有來源；平行分工來源取得與最小分析實作評估。
- [x] B 核對官方公開資料與本機留存 PDF 的可擷取欄位、主體、期間及來源。
- [x] C 寫出補齊順序、相容契約與驗收條件，核對推論限制。
- [x] D 獨立複核可行性文件、檢查變更與結果，提供具體結論。

### Dependencies & Environment

- 本機有 tmp/pdfs/ctbc-20261015/4q23.pdf、4q24.pdf、4q25.pdf 等留存來源，使用 PDF 技能查核；不把既有檔案名視為已驗證公告版本。
- 既有資料模型尚未具備穩定 MetricId／量測期間型別；分析需先建立明確可比性。
- Risk: low，僅文件與忽略的驗證產物，不寫原資料庫或網站程式。

### Results

- 在 `docs/finance-question-derived-analysis-gaps.md` 第 8 節補上可行性、官方來源實際開啟狀態、分批實作與驗收條件。
- 留存中信 2025Q4 法說封面為 2026-03-12；用 pypdf 擷取文字、pdfplumber 轉圖，人工核對第 13／15／21／39 頁。確認原檔已有存放款、結構、年化呆帳提存率、成本效率比等欄位；2025 為自結數，沒有直接覆蓋既有研究 JSON。
- 發現應保留的口徑差異：平均存放比不能由期末餘額代替；備抵／放款排除政府放款；3 月原檔與目前記載 5 月來源的 Q4 NIM 不同，待複核後才能比較或修正。
- 已開啟中信第三支柱 2023 年及 2025 上半年附表三、金管會 2024 年 8 月資產品質實表；銀行局與央行資料集已確認欄位，但 CSV 本體／連續歷史／最新數據尚未驗證。半年數據不當全年，監理申報不直接當合併財報。
- 獨立代理完成工程可行性與來源取得盤點，第 8 節唯讀複核無待修實質問題；文件空白檢查通過，git diff --check 只剩既有行尾轉換提示。本輪不修改產品程式、原始研究檔或資料庫，不執行產品建置與功能測試。
## 2026-10-22 金融分析卡與前八大銀行

### Acceptance criteria

- 將已核准的三項改動寫入網站：歷史比較分析卡、至少八大銀行資料、資本金額與 RWA 變動分析。
- 前八大使用明示日期與官方資產排名口徑，保留銀行與上市母公司映射；不可把金控當銀行排名。
- 至少八家皆有可核對的存放款／資產品質歷史資料；資本資料以同主體、同口徑的官方表格補充，不齊須明示，不得補零。
- 畫面串起「提問 → 原始資料 → 計算 → 可以觀察的變化 → 尚缺證據」，來源可展開，保留既有研究與股利功能。
- 通過計算與資料契約測試、解決方案建置、既有回歸及桌面／手機瀏覽器驗證。

### Checklist

- [x] A 確認前八大官方排名／原始資料、既有頁面與資料契約。
- [x] B 實作歷史比較計算、八大銀行資料讀取及頁面整合。
- [x] C 加入同口徑資本金額／RWA 變動分析與完整缺口提示。
- [x] D 執行測試、建置、瀏覽器驗證與獨立審閱，修正實質問題。
- [x] E 記錄來源、覆蓋範圍、驗證結果與本機預覽，交付修改。

### Risk & Rollback

- Risk: medium；新增金融研究的唯讀計算／頁面／打包資料，不更動個人清單、既有財報與股利資料庫，不改 ROCE 篩選。
- Rollback: 移除本輪新增銀行頁入口與分析 partial，恢復本輪修改的 DI／專案資料打包設定；新 JSON 與純計算可分別移除，不需資料庫回復。
- 使用現有工作樹，保留之前所有未提交改動；不自動推送新版本。原始備份分支已在先前獲授權推送，本輪不重做備份。

### Dependencies & Environment

- .NET 10／Razor／SQLite；研究資料由 samples 打包到發行目錄，與 App_Data 分離。
- 使用 Sites 技能的既有本機專案流程，不註冊或部署到新代管服務。
- 比較期間區分全年／單季／累計／期末；監理全行、銀行合併與上市金控分開。
- 以乾淨來源副本建置及本機 loopback 預覽，避免既有 tmp 輸出遞迴與原 App_Data 寫入；測試主機若受 sandbox 限制再用所需權限執行。

### Working Notes

- 使用者明確要求至少銀行前八大，不能只交付中信範例。排名以可驗證官方全行總資產排序，畫面須顯示日期與非合併範圍。
- 平行工作：一位代理處理前八大營運資料、一位處理第三支柱資本原始資料、一位處理既有五家公司分析引擎；根代理負責資料契約、頁面與驗證整合。
- 前次發現中信 2025Q4 NIM 版本差異保留待查，不覆蓋舊值；未知不補零，不從單一比率推導配息安全。

### Results

- 新增八家 2023–2025 營運／品質 408 筆與 2024／2025 年底本行資本 112 筆；兩份來源文件記錄官方 URL／頁次、排名、單位、跨年度比較及原期統計與查核／期後版本差異。
- 新增 FinanceAnalysis／BankAnalysis 純計算、BankResearchStore 資料契約、銀行研究頁、共用分析卡／來源／原始資料／資本拆解；連接金融專區、哲學銀行提問及對應金融公司詳情頁。
- 獨立代理發現資本與 RWA 比較年份不一致、選定兩年外舊名稱影響匹配兩個邏輯缺口；已修正且加入回歸測試。匯入驗證銀行主體／分類／日期／HTTPS／單位／期間；未知與缺紀錄文案分開。
- 驗證副本 `tmp/bank-analysis-20261022-src`：`dotnet build RoceTool.slnx -c Release --no-restore -m:1 -p:UseSharedCompilation=false`，0 警告／0 錯誤；`dotnet test RoceTool.slnx -c Release --no-build --no-restore`，136 通過、0 失敗、0 略過。預設平行 MSBuild／編譯伺服器受沙箱 IPC 限制，改單節點與關閉共用編譯；測試及 loopback 服務使用必要本機通訊端權限。
- Playwright：八家各有三卡、18 項可比較指標及可用資本橋接；1365／1024／850／390／320 寬度無頁面橫向溢出，錨點不被頂列遮住，來源開合／鍵盤操作、年度及銀行切換、返回／重載、無效銀行／年度、既有路由與無 JavaScript 皆通過，page error／console error 為 0。腳本與截圖位於忽略的 `.playwright-mcp/bank-analysis-*`。
- 瀏覽器回歸使用測試副本專屬資料庫：僅補 8 筆上市公司基本識別供詳情頁載入，沒有模擬財報／股利／行情，也未讀寫原 App_Data。副本已標記測試用，原個人清單不會出現。
- 本機預覽 `http://127.0.0.1:5051/Finance/Banks?bank=822`，目前服務 session 90149；只監聽 loopback。更新研究資料需重新建置並重啟；沒有自動 CSV 更新或公開部署，亦沒有 stage／commit／push。
- README、金融路線圖與先前缺口文件已標明本批已實作及尚缺資料，保留歷史盤點時間。147 個產品／測試／資料檔 SHA-256 與乾淨驗證副本一致；git diff --check 與新增檔空白檢查通過，只有既有 LF／CRLF 提示。
## 2026-10-22 回到原始草案：國運專區與後續改善

### Acceptance criteria

- 依原始 MD 的國運／企業／房地產／跨領域傳導／評分／年度回顧章節，整理銀行以外的可落地改善。
- 清楚區分目前已完成的比較卡與尚未實作的評分；國運仍為提問模板，國家資料與比較頁不宣稱已串接。
- 補回既有優化方案：國運專區的比較範圍、提問、數據、衍生分析、來源可行性、分期驗收與其他改善優先順序。
- 原稿的國家分數與配置比例視為示例，不直接轉成產品結論；研究資料與投資工具、幣別、可取得報酬分層。

### Checklist

- [x] A 重讀原始 MD 與現有網站／方案，確認本輪為討論及文件更新。
- [x] B 盤點其餘模組，核對國家公開來源與可比性限制。
- [x] C 更新優化方案及狀態，列出國運最小可用功能與建議先後順序。
- [x] D 獨立複核、文件檢查與交付。

### Dependencies & Risk

- Risk: low，僅更新工作區規劃文件與執行紀錄；不改 Downloads 原稿、網站、資料庫、評分或配置。
- 國家數據候選來源先核對官方文件；API 說明可讀不等於六國歷年數值已取得。

### Results

- 原稿第 5.1／12／13.1 節已規劃國運，網站目前僅 country 八問模板。更新 `docs/long-term-investment-framework-roadmap.md` 狀態與第 10–12 節，補國運三層（國家／上市市場／工具）、六國比較、八問對照、來源與資料契約、完整第一版覆蓋目標及七項改善優先順序。
- 分清既有銀行分析卡／資本拆解與尚未實作的額外分數；評分、品質／價格與資料覆蓋率分開，原稿 A+ 例子與再平衡比例未直接採用。
- 本輪實際開啟 World Bank Indicators API 官方文件與 IMF WEO 資料頁；主計總處僅開到入口，未取得明細。沒有下載六國歷年序列或宣稱 API／國運功能已串接。
- 本輪僅更新規劃文件及 tasks，不更動原始 Downloads 文件、產品或資料。獨立複核無待修實質問題，六國×至少五共同年度×六核心指標作完整第一版覆蓋目標；文件空白檢查與 git diff --check 通過。未執行產品建置／測試，不重用前批 136 項作為國運已實作的證據。
## 2026-10-22 國運八問到百萬元配置的需求校正

### Acceptance criteria

- 依最新澄清，把國運定位補成「每國八問 → 具體優劣勢／反證 → 市場與工具 → 建議比例、金額與理由」，而非止於數據比較。
- 允許在明示個人條件或示例假設下產生可解釋配置情境；不把舊版不產生配置的規劃當作拒絕新需求的理由。
- 缺少幣別、期間、風險與現有部位時，不冒稱已給出個人適用的合理比例；問題待回答時先完成不依賴答案的產品規格。
- 比例與金額可勾稽、工具重疊可穿透、研究缺口及調整條件可見；不聲稱已實作配置功能或預測報酬。

### Checklist

- [x] A 確認新需求並詢問示例／實際條件，閱讀既有設計。
- [x] B 核對配置設計原則，修正優化 MD 與輸出契約。
- [x] C 獨立複核配置理由鏈、資訊缺口及金額驗收，交付說明。

### Scope & Risk

- 本輪為需求澄清與規格更新，僅修改工作區文件；配置情境規則的設計已獲新需求授權，未授權自動交易。
- 百萬元幣別及是否全為可投資資金尚待回答；不自動把推薦選項視為使用者已選。

### Results

- 已修正 `docs/long-term-investment-framework-roadmap.md` 第 10–12 節，新增第 13 節：每國八問結論／具體優劣勢／反證與證據完整度，連到工具、價格及可解釋的百萬元配置情境。
- 新規格將配置納入國運核心，取代先前僅數據比較及延後配置的範圍；允許明示情境的建議比例，不把原稿固定比例或國家總分直接換成權重。
- 已開啟 Investor.gov 資產配置及國際投資官方說明，核對期間、風險、基金重疊與匯率／費用等需納入條件；官方資料不被當成各國權重來源。
- 示範或個人條件的非同步問題尚未回答，沒有自動採用預選情境；本輪沒有產生個人化國家比例，沒有新增網站、交易或修改原始資料。
- 獨立複核無待修實質問題；另補工具配置表與國家穿透曝險表分開，避免全球 ETF 重複計入預算。文件空白檢查及 git diff --check 通過；本輪無產品程式異動，不執行產品建置／測試。
## 2026-10-22 國運百萬元示例：六國八問與可操作配置設計

### Acceptance criteria

- 已確認示例條件：新臺幣100萬元、10年以上、緊急預備金另留、可承受約30%暫時跌幅；不再重問同一條件，不冒稱實際個人化方案。
- 六國各完整八問、具體優勢／劣勢／反證與配置意義，逐項引用官方來源及期間；估計／預測與現況分清。
- 提供可檢視、可調整的配置示例與金額勾稽，說明權重形成、為何不更高、暫不配置及改變條件。
- 明示風險情境及匯率連乘、計價幣別與工具範圍；30%不是保證上限，不假裝求得最佳化權重或預測報酬。
- 新頁為研究／配置設計示例，不宣稱已完成原規劃六國五年六指標的正式國家資料平台。

### Checklist

- [x] A 核對六國官方研究、工具與市場估值資料。
- [x] B 形成起始配置理由與壓力假設，建立六國完整研究檔。
- [x] C 產生可操作示例頁、純計算與測試，以及完整Markdown研究報告。
- [x] D 驗證算術／資料／瀏覽器／回歸，獨立複核並交付。

### Risk & Environment

- Risk: medium（投資情境示例）；不自動交易、不改原投資資料或觀察清單。
- 使用現有 .NET 網站承載 buildless HTML／CSS／JS 示例，沿用 Sites 本機流程；保留現有框架與正式研究入口，功能狀態明示。
- 權重為有條件、可調整的起始研究情境，不是從分數正規化。未知持倉不猜填；先假設本示例沒有其他持倉並明示此限制。
- 官方市場資訊以2026-10-22查核；指數與工具名稱／估值範圍不互套。印尼分類諮詢須標示為提案而非已降級。

### Results

- 新增 `samples/country-example-{us-tw,cn-in,vn-id}.json` 與 `country-allocation-example.json`，六國48問30來源；每問含支持、限制、反證、配置意義，保留指數／ETF範圍、日期、估計／預測與來源查核限制。印尼MSCI分類為2026-10-15諮詢提案，未標成已降級。
- 新增 `/country-example.html` 與獨立 CSS／資料／控制／純計算，從哲學頁國家入口可進入。完整研究報告 `docs/country-allocation-example-20261022.md` 與網頁由 `node tools/country-example/build.cjs` 同源生成；README及優化路線圖第14節更新目前狀態。
- 使用已確認情境及「示例無其他持倉」假設；手動起始權重美國30／臺灣10／印度7／中國5／越南3／印尼0／臺幣現金45，金額合計100萬元。各部位含理由、為何不更多與重新檢視條件，未最佳化／回測；現金不是緊急預備金，六國並非完整全球配置。
- 壓力情境以工具美元報酬與USD/TWD只連乘一次，未重乘底層貨幣；50%股價跌／10%美元跌為29.75%損失，60%股價跌為34.8%，明示可能超過30%且未計稅費／利息。非法預算／比例／壓力輸入會清除或隱藏舊結果，不正規化使用者比例。
- `node --test tools/country-example/calculator.test.cjs`：16通過；生成斷言驗證6國×8問、30來源及全部巢狀sourceIds。隔離來源副本 .NET 建置0警告0錯誤，136既有測試通過0略過。保留小數權重邊界的fail-first回歸，已修正浮點加總的假警示。
- Playwright實測六國各8問、切換／返回／重載、200萬元與7元分配、空／負／非整數／超額預算、錯誤比例合計、手動加碼及印尼提示、空壓力／40%／50%／60%／匯率0情境、鍵盤與來源錨點；1365／1024／850／390／320寬度無頁面橫向溢出。無JavaScript仍有48問且控制停用，計算檔缺載明示錯誤；page error／console error為0。
- 實際點擊哲學入口發現asp-page無法產生靜態HTML URL；已改靜態入口href及data-no-ajax，保留Razor入口；重建後實際點擊已進入並初始化計算，既有銀行頁正常。獨立代理複核算術、研究界線、來源引用、轉義及安全失敗；補齊MD無其他持倉、VTI估值方法與未計稅費限制。
- 原 App_Data／觀察清單未更動；本機預覽仍使用隔離副本及loopback，最新服務session 67606，網址 `http://127.0.0.1:5051/country-example.html`。未公開部署或新增commit／push。正式歷年資料庫、保存、自動更新、完整穿透及交易成本／實際個人適配尚未完成。
- 最終唯讀複核無阻擋問題；三份生成產物重建前後SHA-256一致，七個本輪產品檔與實際預覽副本一致。git diff --check及34個新增文字檔空白檢查通過；只保留既有LF／CRLF提示。

## 2026-10-22 國運持有期間與匯率累計影響

### Acceptance criteria

- 依使用者澄清「10年匯率也可能影響10%上下」，新增長期持有試算，分清整段累計USD/TWD變動與每年報酬，不當成年度CSV匯入需求。
- 以目前有效配置並列美元兌臺幣整段下跌10%／持平／上漲10%，與工具幣別年化總報酬連乘；美元ETF已含底層匯率，不重乘當地貨幣。
- 預設年化報酬0%僅隔離匯率影響；顯示期末臺幣金額、相對匯率持平的差額及等效年化參考，±10%為情境而非預測／上下限。
- 不把期末報酬當中途最大跌幅；一次投入、含息再投入、不再平衡、未計個人稅費／通膨等界線明示。
- 無效輸入不留舊結果；金額／權重變動同步更新；既有研究、配置與壓力計算維持可用。

### Checklist

- [x] A 澄清需求並確認現有匯率計算與期間缺口。
- [x] B 新增純計算／必要測試與持有期間匯率情境介面。
- [x] C 同步研究MD／README／路線圖，驗證瀏覽器與錯誤情境。
- [x] D 獨立複核、產物同步與交付。

### Risk & Environment

- Risk: medium，新增假設試算，不改實際配置、不取得個資、不下單、不變更CSV或App_Data。
- 沿用靜態產生器與本機預覽；回復本輪calculator／app／builder／style變更並重建產物即可回復。
- 核對Investor.gov國際投資的匯率影響說明；不以其作為±10%發生機率、上限或報酬預測的證據。

### Results

- 新增calculator.project及長期區塊：持有10–50年、美元工具／臺幣股票／現金年化報酬假設、整段USD/TWD累計-10／0／+10；期末資產、匯率差額、組合累積／等效年化與匯率等效年化並列。先複利再換算，未知不補零；預設0%僅隔離匯率，不是預測。
- 100萬元起始配置下、0%報酬為955000／1000000／1045000元；股票年化5%、現金0%、10年為1272592／1345892／1419192元（顯示四捨五入），匯率差額依成長後資產約±73300元。10年累計-10／+10約等於年化-1.0481%／+0.9577%；20年報酬0仍只套累計FX一次。
- 6個新增計算測試先因缺project失敗，完成實作後共22項通過；包含無效年數／報酬、全臺幣／全美元、現金成長、美元歸零、拆解勾稽及安全金額範圍。獨立複核未見阻擋問題，補年數改動後的中性標題及元級四捨五入註記。
- Playwright實測0%／5%、10／20年、200萬元、權重同步、空／9／10.5／51年、空／-101／101%報酬、超安全範圍、無效權重、重設及鍵盤；五尺寸1365／1024／850／390／320頁面與卡片無溢出，page error／console error為0。無JavaScript仍可閱讀48問及靜態三情境、控制停用，計算檔缺載明示錯誤。
- 無JS測試最初以滑鼠點擊在平滑捲動穩定性等待超時；改reducedMotion與原生Enter驗證details可開啟。最後明確reload後核對更新的標題／註記；同文件hash導航不當作重新載入產物的證據。截圖在忽略的.playwright-mcp/country-long-term-fx-*-final.png。
- 生成研究MD新增長期情境與Investor.gov參考，README與優化路線圖14.5同步。僅靜態程式與文件異動，未重跑.NET，不沿用136項宣稱本批新功能已驗證；未新增歷史匯率供應器、年度CSV、個資、交易或原App_Data寫入。保留本機隔離預覽服務67606。

## 2026-10-22 國運數字色彩與版面層級

### Acceptance criteria

- 依使用者更正「不同的顏色」，保留數字、單位及精度，以一致色彩區分金額、比例、匯率及正負變動，不改寫成模糊詞句。
- 正負變動採臺灣常見紅漲／綠跌，搭配正負號／文字；絕對金額、配置、匯率及警示各有語意，不能用漲跌色暗示國家品質。
- 靜態初始／無JavaScript與動態更新／正負切換／還原皆一致；無效狀態不殘留舊數字色彩，原有計算與來源保持不變。
- 國運頁漸進改善留白、數字層級與卡片對比；桌面及320px手機無新增溢出，鍵盤與數字對比可讀。

### Checklist

- [x] A 核對更正、目前元件與預覽基線。
- [x] B 建立語意色與數字元件，微調版面。
- [x] C 驗證動態切換、無JavaScript、對比及響應式，獨立複核。
- [x] D 同步文件／產物與交付。

### Risk & Environment

- Risk: low，僅國運示例呈現層；不改calculator、研究／配置數據或原App_Data，不新增相依套件。
- 保留既有綠色品牌與正式.NET網站；用現有本機隔離預覽，不部署或推送。
- 回復本輪style／app／build呈現修改並重新生成HTML即可回復。

### Results

- 國運頁新增語意數字色與圖例：金額深藍、比例藍、匯率標示紫、增加紅、減少綠、零灰、警示琥珀；白卡、數字字重、留白、邊線與小幅陰影改善閱讀，維持綠色品牌。生成器先帶靜態標記，app以textContent／DOM更新，無JavaScript也一致。
- 實際計算決定各欄正負色，不以整張FX情境決定報酬色；5%及-5%年化反向情境、0與±0.00000001的顯示近零、空值／錯誤權重、重設均通過，無效金額清為灰色—，絕對金額恢復藍色。補近零正負號按顯示精度歸零，未改計算模型。
- 首次實測發現CSS numeric-change與動態numeric標記不符，實際色仍為黑；修正為.numeric[data-tone]後，預設負／零／正的computed color分別為rgb(19,118,91)／rgb(94,109,126)／rgb(180,35,63)。獨立唯讀複核確認靜態／動態及輸入標記一致，未見阻擋問題。
- 額度不足時自動審查未能執行最後瀏覽器檢查；使用者回覆額度恢復並要求重跑後，已用原工具重新執行成功，沒有繞過審查。1365／1024／850／390／320寬度頁面及卡片無溢出，無JavaScript保留48問、控制停用、原生details可鍵盤展開，三情境綠／灰／紅正確。
- 本輪重跑22項計算測試通過0失敗0略過，app.js／build.cjs語法檢查通過。91個可見數字元素實際文字對比最低5.1577:1，page error／console error均0；桌面／手機截圖在.playwright-mcp/country-color-*，已目視檢查。
- 六個受保護檔（calculator、四份samples及生成研究MD）SHA-256與修改前一致；未新增套件、未改研究來源／配置／原App_Data。README及路線圖14.6補呈現規則及驗證範圍；僅國運頁呈現更新，不冒稱全網站完成改版或重新執行.NET。

## 2026-10-22 全系統版面、用詞與數字色彩一致化

### Acceptance criteria

- 使用者已確認整個系統一起檢查與調整；涵蓋主要導覽九個入口、股票詳情、金融詳情／八大銀行與既有國運頁。
- 共同導覽、頁首、卡片、表格、表單與手機留白協調；保留既有綠色品牌及功能，不另換框架或新依賴。
- 金額／比例／分數／年份及代號區分；變動紅增綠減灰零、風險琥珀，門檻通過／未通過有明確文字，不以正值直接暗示品質。
- 動態載入及更新的數字跟隨一致規則，靜態／無JavaScript也可讀；保留未知、單位、期間與資料主體界線。
- 修正可確認的錯字、含糊或衝突文案，不重寫研究結論、資料來源或公式。
- 以主要路由、桌面／手機、鍵盤、來源展開、動態／返回、無JavaScript與回歸測試驗證；未驗證或空資料狀態如實記錄。

### Checklist

- [x] A 確認全站範圍，盤點共同樣式／用詞／數字接點。
- [x] B 擷取基線並決定最小共用呈現方案。
- [x] C 調整共同樣式及逐頁數字／文字標記，保留資料行為。
- [x] D 建置／回歸／瀏覽器與獨立複核，修正觀察到的問題。
- [x] E 更新文件、驗證產物同步並交付。

### Risk & Rollback

- Risk: medium（共用呈現影響多頁）；不改資料供應器、財報／股利計算、評分、匯入或觀察清單邏輯。
- 使用既有工作樹，保留所有前輪dirty檔；不stage／commit／push，不讀寫原App_Data。
- 回復本輪共用CSS／JS／Razor呈現修改即可回復；沿用隔離來源及測試資料庫，本機loopback預覽。

### Dependencies & Working Notes

- .NET10/Razor、現有buildless國運頁與Node22項計算測試；沒有新套件或自動公開部署。
- 平行唯讀盤點：共同CSS/JS、一般頁面及金融頁面，根代理負責實際瀏覽器與整合。
- 財務指標正負不等同好壞；NPL、成本或負債增加不可畫成『優秀』。年份／股票代號不當金額，缺值不補零。

### Results

- 完成共同CSS、佈局導覽／skip link、一般8頁與金融9個頁面／片段的數字標記及可確認用詞；保留綠色品牌、資料與計算。NumberPresentation依顯示精度判色，動態行情延續金額／比率／缺值分類；均線持平明示0.00%。
- 首次65組矩陣有5組溢出，定位金融長按鈕、股票操作／均線網格及掃描區最小寬度後修正；最終13路由×1365／1024／850／390／320共65組HTTP、整頁溢出及主要導覽檢查全通過。1225次可見明確增減／缺值元素的計算色檢查通過；次導覽與空data-tone不混入主要導覽／方向色斷言。
- 無JavaScript13頁390px基本閱讀／SSR導覽／整頁寬度通過；八家銀行逐一切換及來源鍵盤展開、Discover兩筆提交（1已知／1未知）、Settings欄位、CSV僅預覽、AJAX及返回／skip link通過。均線使用瀏覽器測試回應驗證正／負／零／近零／缺值，不當作官方行情API驗證。
- 隔離Release建置0警告0錯誤，.NET140通過0失敗0略過，Node22通過，site.js語法通過；獨立唯讀複核無阻擋問題。可見數字最低對比約4.648:1，並修正eyebrow及空分數文字；不宣稱完整無障礙認證。
- 目視桌面／手機截圖、來源副本SHA-256及diff空白檢查已完成，README及路線圖14.7連結docs/site-presentation-audit-20261022.md。隔離Discover測試名單已核對移除；資料庫Stocks8，財報／清單／股利／股價快取均0，CSV沒有匯入。原App_Data未讀寫；有真實個人財報的結果與官方更新未在本輪重測。
- 保留隔離預覽session57502，網址http://127.0.0.1:5051/Discover；未公開部署、commit或push。

## 2026-10-27 哲學策略填表與金融產業篩選

### Acceptance criteria

- [x] 哲學與策略頁提供可下載並在 Word 自行填寫的個人策略範本。
- [x] 說明外部名單驗證與例外研究各自的起點、用途、填寫欄位及不會做的事，並提供直達入口。
- [x] 金融專區新增銀行研究關聯公司篩選，沿用已收錄銀行與上市公司映射，清楚揭露包含上市母公司。
- [x] 搜尋、殖利率條件、排序、公司詳情與更新行情流程保留產業篩選條件。
- [x] 針對性測試、建置及可用的頁面檢查通過；不觸碰既有使用者資料。

### Checklist

- [x] A 盤點頁面欄位、既有銀行映射與工作目錄差異；確認銀行研究映射包含上市母公司。
- [x] B 加入策略填表、工具用途導引與金融篩選。
- [x] C 執行針對性測試、建置與頁面驗證。
- [x] D 記錄結果與未驗證範圍。

### Risk & Working Notes

- Risk: low；僅增加頁面互動與篩選，不改正式 ROCE 門檻、財報、股利或觀察清單。
- 個人策略答案留在使用者自行下載及保存的 Word 檔案，不寫入伺服器或 App_Data。
- 交易所大類代碼無銀行子產業欄位；銀行篩選限定為既有八大銀行研究資料映射的上市公司，且含金控母公司。
- 保留工作目錄中本任務前已存在的修改；不 stage、commit 或 push。

### Results

- 「哲學與策略」提供七題個人投資策略 Word 範本供下載及自行填寫。另說明八問答案與個人策略範本的保存差異。
- 新增「外部名單驗證／例外研究」用途卡片及入口。前者核對自有名單與本機財報；後者記錄正式 ROCE 篩選外的研究理由、狀態與回顧日期。
- 金融專區新增「銀行研究對應公司（含上市母公司）」篩選。範圍來自現有八大銀行資料中的上市公司映射；相關條件會保留於排序、詳情、返回及更新流程。純銀行法人名單仍未有官方子產業資料支持。
- `dotnet test RoceTool.Tests\RoceTool.Tests.csproj --no-build --no-restore -m:1 -v:minimal`：141 通過、0 失敗、0 略過；新增篩選測試亦單獨通過。最新 Razor 版以 `dotnet build RoceTool.Web\RoceTool.Web.csproj -c Release --no-restore -m:1 -v:minimal` 成功編譯，0 警告、0 錯誤。`node --check RoceTool.Web\wwwroot\js\site.js` 與 `git diff --check` 通過。
- 前版曾以暫存瀏覽器確認草稿跨頁保存與 Markdown 下載；使用者澄清後，該互動於下方修正工作中移除，改為 Word 範本。金融頁的 7 筆銀行研究映射與篩選保留驗證結果。
- Debug 建置曾遇 `RoceTool.Web.dll` 鎖定回報 `MSB3021`；停止暫存站台後，標準 Release Web 建置成功。NuGet 弱點資料來源曾回報 `NU1900`，不影響該次測試或建置。

### 2026-10-27 修正策略表為 Word 下載範本

#### Acceptance criteria

- 「哲學與策略」提供直接下載的 Word 範本，包含原先七個策略題目及可填寫空白處。
- 移除網頁內表單、瀏覽器 `localStorage` 自動保存和 Markdown 下載程式；頁面文案說明使用者在下載檔案中填寫。
- 嘗試使用文件技能的 DOCX 渲染工具；若環境缺少 LibreOffice，記錄限制並改做文件結構檢查；網站 Release 建置成功。

#### Checklist

- [x] A 確認原頁的七題內容，定位表單、JavaScript 與 CSS 的可移除範圍。
- [x] B 製作可直接下載的 Word 範本並接到頁面。
- [x] C 嘗試 DOCX 渲染與隔離 HTTP 下載驗證；檢查發布檔案與文件結構，並記錄環境限制。
- [x] D 記錄結果與限制。

#### Risk & Working Notes

- Risk: low；只替換策略表呈現和下載文件，不改金融資料、評分、名單或例外研究流程。
- 範本留在 `wwwroot/downloads`，由靜態檔案直接下載；填寫內容不經網站處理。
- 沿用工作目錄既有修改，不 stage／commit／push。

#### Results

- 已提供 `RoceTool.Web/wwwroot/downloads/investment-strategy-worksheet.docx`，含七個策略題目、空白書寫區、曝險界線表及回顧欄位；哲學頁提供直接下載連結，說明可在 Word 輸入或列印手寫。
- 移除網頁文字輸入框、`localStorage` 自動保存、Markdown 產生程式及舊 CSS。`node --check RoceTool.Web/wwwroot/js/site.js`、`git diff --check` 通過；Razor Release 建置成功，0 警告、0 錯誤。發布輸出含有該 Word 範本。
- `python-docx` 成功重新開啟範本並確認七題及附加欄位；DOCX 共 30 個段落、9 個表格及 1 個區段。文件技能的渲染器無法執行：環境找不到 `soffice.exe`，因此未產生 PNG，版面未做目視確認。
- 隔離發布伺服器已啟動並使用新建暫存 `App_Data`；Windows sandbox 拒絕本機 HTTP socket (`127.0.0.1:5140`, access denied)，因此未能完成 HTTP 頁面／下載回應檢查。伺服器已停止，暫存目錄已清除，專案原有 `App_Data` 未讀寫。
- 未執行測試套件；本次驗證為網站 Release 建置、JavaScript 語法、文件結構及發布檔案檢查。
