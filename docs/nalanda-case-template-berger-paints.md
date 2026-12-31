# ROCE 研究範本頁：Nalanda 案例（Berger Paints India）

建立日期：2026-12-31  
定位：只做你要的「上半段」——商業品質與 ROCE 研究；不含八問模板、不含進出/退出清單。

> 這是一份「研究工作底稿」，不是投資建議。  
> 目標是把國外標的也做成你能穩定複製的 ROCE 研究流程。

---

## 1) 為什麼用 Berger Paints 當範本

1. 屬於長期需求產業（塗料），且可比公司明確（Asian Paints、Kansai Nerolac）。
2. 公開資料可取得度高（BSE/NSE 文件、年報、季報、法說）。
3. Nalanda 曾長期持有，適合用來練習「先看品質，再看估值」的研究節奏。

---

## 2) 先確認：Nalanda 持股軌跡（只當研究線索）

以下為公開揭露彙整的重點節點（請每季覆核）：

| 季度 | 持股比率 |
|---|---|
| 2016-03 | 5.23% |
| 2017-12 | 5.23% |
| 2018-03 | 4.81% |
| 2023-09 | 4.02% |
| 2024-09 | 3.67% |
| 2025-03 | 2.93% |
| 2026-09 | 2.59% |

解讀原則：
- 這只代表「曾經持有與調整」，不代表現在該買或該賣。
- 你要學的是「它為何曾經符合高品質框架」，不是跟單。

---

## 3) ROCE 歷史快照（先用同一口徑）

來源口徑：Consolidated，年度（Mar 結束年度）。

| 年度 | ROCE |
|---|---|
| 2015 | 25% |
| 2016 | 30% |
| 2017 | 31% |
| 2018 | 29% |
| 2019 | 27% |
| 2020 | 28% |
| 2021 | 27% |
| 2022 | 26% |
| 2023 | 24% |
| 2024 | 28% |
| 2025 | 25% |
| 2026 | 22% |

先看三個事實（不下結論）：
- 12 年平均約 26.8%，中位數約 27%。  
- 最近 3 年（2024–2026）均值約 25%，有下滑但仍在高位帶。  
- 低點 22%、高點 31%，波動區間 9 個百分點。

---

## 4) 你的 ROCE 主框架（可直接套到任何標的）

### 4.1 固定公式（先不要換）

- `ROCE = EBIT / (Total Assets - Current Liabilities)`
- 同一家公司做長期比較時，公式與口徑固定最重要。
- 本頁目前先用公開彙整的 `Operating Profit` 當 EBIT 代理值；最終版請回填年報口徑。

### 4.2 拆解兩個驅動（避免只看一個百分比）

- `EBIT Margin = EBIT / Revenue`
- `Capital Turnover = Revenue / Capital Employed`
- `ROCE = EBIT Margin × Capital Turnover`

你每年都要回答：
1. ROCE 變化主要來自利潤率？還是資本週轉？
2. 這個變化是一次性，還是結構性？

### 4.3 現金流支持檢查（ROCE 必做）

- `CFO / EBIT`（營運現金流對獲利轉換）
- `Capex / Revenue`（資本投入強度）

原則：ROCE 再漂亮，也要看現金流是否長期支持。

---

## 5) 實作表：慢慢查、慢慢填（國外資料難找版）

> 規則：缺值就寫 `Unknown`，不要補 0。

| FY | Revenue (₹ Cr) | Operating Profit (₹ Cr, EBIT proxy) | OPM | Total Assets (₹ Cr) | Current Liabilities (₹ Cr) | Capital Employed (₹ Cr) | ROCE | CFO (₹ Cr) | FCF (₹ Cr) | Capex (₹ Cr) | CFO/EBIT proxy |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 2026 | 11,880 | 1,833 | 15% | 10,035 | Unknown | Unknown | 22% | 1,540 | 1,037 | Unknown | Unknown |
| 2025 | 11,545 | 1,856 | 16% | 9,125 | Unknown | Unknown | 25% | 1,269 | 845 | Unknown | Unknown |
| 2024 | 11,199 | 1,861 | 17% | 8,368 | Unknown | Unknown | 28% | 1,591 | 1,321 | Unknown | Unknown |
| 2023 | 10,568 | 1,478 | 14% | 7,966 | Unknown | Unknown | 24% | 976 | 232 | Unknown | Unknown |
| 2022 | 8,762 | 1,331 | 15% | 7,211 | Unknown | Unknown | 26% | 566 | -193 | Unknown | Unknown |
| 2021 | 6,818 | 1,182 | 17% | 5,918 | Unknown | Unknown | 27% | 796 | 611 | Unknown | Unknown |
| 2020 | 6,366 | 1,053 | 17% | 4,900 | Unknown | Unknown | 28% | 725 | 294 | Unknown | Unknown |
| 2019 | 6,062 | 935 | 15% | 4,557 | Unknown | Unknown | 27% | 611 | 320 | Unknown | Unknown |
| 2018 | 5,166 | 807 | 16% | 3,943 | Unknown | Unknown | 29% | 422 | 132 | Unknown | Unknown |
| 2017 | 4,552 | 719 | 16% | 3,440 | Unknown | Unknown | 31% | 394 | 130 | Unknown | Unknown |
| 2016 | 4,223 | 645 | 15% | 2,877 | Unknown | Unknown | 30% | 595 | 477 | Unknown | Unknown |
| 2015 | 4,170 | 511 | 12% | 2,716 | Unknown | Unknown | 25% | 414 | 254 | Unknown | Unknown |

下一步補值重點（先補 2022–2026）：
1. `Current Liabilities`（用年報資產負債表同口徑欄位）
2. `Capital Employed = Total Assets - Current Liabilities`
3. `Capex`（從現金流量表拆固定資產/投資支出）
4. `CFO/EBIT proxy`（把每年轉現效率量化）

---

## 6) 研究節奏（一次做到位的做法）

### 第一步：先把 2022–2026 填完整（5 年）

先完成 5 年，就能看出：
- ROCE 是回升、盤整，還是結構性下滑。
- 利潤率與週轉率誰在拖累。
- 現金流是否跟上。

### 第二步：再補到 10–12 年

用途是判斷「品質是否跨景氣循環」，而不只看最近兩年。

### 第三步：做同業對照（同口徑）

先只比 2 檔：
1. Asian Paints
2. Kansai Nerolac

只比三項：ROCE、EBIT Margin、Capital Turnover。  
先完成再擴充，不一次開太多欄位。

---

## 7) 資料來源（本頁已用）

1. Berger Paints 公司頁（含歷年 ROCE 與年報/公告連結）  
   https://www.screener.in/company/BERGEPAINT/consolidated/
2. Nalanda 持股歷史彙整（季度）  
   https://trendlyne.com/equity/holding-lookup/178/53966/berger-paints-india-ltd/nalanda-india-fund-limited/

> 後續你要做最終版時，建議把關鍵年度數字回填到公司年報/BSE 原始文件，再把「Unknown」逐項消掉。
