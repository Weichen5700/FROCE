"""Small-scale validity check of the ROCE scoring model (read-only; works on a COPY of roce.db).

Question 1: ROCE vs operating margin overlap  -> keep one?
Question 2: does company size matter?
Question 3: does the score predict anything (next-year ROCE and next-year total return)?

Timing: FY t statements -> buy on first trading day on/after Apr 1 of t+1 (statements legally due by Mar 31)
-> hold to the same day of t+2. Return = price ratio * ex-rights/dividend factors (cash dividend reinvested on ex-date).
"""
import json, os, sqlite3, sys
from pathlib import Path
import numpy as np, pandas as pd
from scipy import stats

HERE = Path(__file__).parent
DB = sys.argv[1] if len(sys.argv) > 1 else os.environ["TEMP"] + "\\roce_copy.db"
out = []
def P(*a):
    s = " ".join(str(x) for x in a); print(s); out.append(s)

con = sqlite3.connect(DB)
fs = pd.read_sql("select * from FinancialStatements where IsAnnual=1 and SourceKind in (2,3)", con)
st = pd.read_sql("select StockNo,Name,IndustryCode,StatementKind from Stocks", con)
for c in ["OperatingRevenue","OperatingIncome","NetIncome","CurrentAssets","TotalAssets","CurrentLiabilities","TotalLiabilities","TotalEquity"]:
    fs[c] = pd.to_numeric(fs[c])
fs = fs.sort_values(["StockNo","FiscalYear","SourceKind","Id"]).drop_duplicates(["StockNo","FiscalYear"], keep="first")
fs = fs.merge(st, on="StockNo")
fs = fs[(fs.StatementKind == 0) & (fs.IndustryCode != "17")]        # general companies only (same scope as the ROCE score)
fs["cap"] = fs.TotalAssets - fs.CurrentLiabilities
fs = fs[(fs.cap > 0) & (fs.OperatingRevenue > 0) & (fs.TotalEquity > 0)].copy()
fs["roce"] = fs.OperatingIncome / fs.cap * 100
fs["om"] = fs.OperatingIncome / fs.OperatingRevenue * 100
fs["turn"] = fs.OperatingRevenue / fs.cap
fs["roe"] = fs.NetIncome / fs.TotalEquity * 100
fs["debt"] = fs.TotalLiabilities / fs.TotalAssets * 100
fs["cr"] = fs.CurrentAssets / fs.CurrentLiabilities * 100
fs["lcap"] = np.log10(fs.cap)
fs = fs.dropna(subset=["roce","om","roe","debt","cr"])

def interp(v, pts):  # same linear interpolation / clamping as the app
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return np.interp(v, xs, ys) if xs[0] < xs[-1] else np.interp(v, xs[::-1], ys[::-1])
RULES = {"roce":(40,[(0,0),(5,25),(10,50),(15,75),(20,100)]), "om":(20,[(0,0),(5,25),(10,50),(20,75),(30,100)]),
         "roe":(15,[(0,0),(5,25),(10,50),(15,75),(20,100)]), "debt":(15,[(20,100),(35,75),(50,50),(65,25),(80,0)]),
         "cr":(10,[(50,0),(75,25),(100,50),(150,75),(200,100)])}
def score(df, drop=()):
    keys = [k for k in RULES if k not in drop]; w = sum(RULES[k][0] for k in keys)
    return sum(interp(df[k], RULES[k][1]) * RULES[k][0] for k in keys) / w
fs["score"] = score(fs)
fs["score_noom"] = score(fs, drop=("om",))
fs["score_noroce"] = score(fs, drop=("roce",))

# --- future ROCE + forward return -------------------------------------------------
nxt = fs[["StockNo","FiscalYear","roce","om"]].copy(); nxt["FiscalYear"] -= 1
fs = fs.merge(nxt.rename(columns={"roce":"roce_next","om":"om_next"}), on=["StockNo","FiscalYear"], how="left")
px = {y: json.loads((HERE/"cache"/f"px_{y}.json").read_text(encoding="utf-8")) for y in range(2020, 2027)}
ex = {y: pd.DataFrame(json.loads((HERE/"cache"/f"exr_{y}.json").read_text(encoding="utf-8"))) for y in range(2020, 2026)}
def price(y, code):
    p = px[y]; return p["twse"].get(code) or p["tpex"].get(code)
rows = []
for r in fs.itertuples():
    y = r.FiscalYear + 1
    if y < 2020 or y > 2025: rows.append(np.nan); continue
    p0, p1 = price(y, r.StockNo), price(y + 1, r.StockNo)
    if not p0 or not p1: rows.append(np.nan); continue
    e = ex[y]; e = e[(e.stock == r.StockNo) & (e.date > px[y]["date"]) & (e.date <= px[y+1]["date"])]
    rows.append(p1 / p0 / float(np.prod(e.factor)) - 1 if len(e) else p1 / p0 - 1)
fs["ret"] = rows
fs["ret"] = fs.groupby("FiscalYear").ret.transform(lambda s: s.clip(s.quantile(.01), s.quantile(.99)))  # winsorise 1/99

P("# ROCE 模型有效性：小範圍檢查\n")
P("## 0. 樣本")
cnt = fs.groupby("FiscalYear").agg(公司數=("StockNo","count"), 有報酬=("ret","count"), 有次年ROCE=("roce_next","count"))
P(cnt.to_string()); P()

# --- 1. ROCE vs OM overlap --------------------------------------------------------
P("## 1. ROCE 與營業利益率是否重疊")
P(f"合併樣本 n={len(fs)}；Pearson r(ROCE, OM)={fs.roce.corr(fs.om):.3f}，Spearman={fs.roce.corr(fs.om, method='spearman'):.3f}")
P(f"恆等式：ROCE = OM × 資本週轉；Spearman r(ROCE, 週轉)={fs.roce.corr(fs.turn, method='spearman'):.3f}")
per = fs.groupby("FiscalYear").apply(lambda d: d.roce.corr(d.om, method="spearman"))
P("逐年 Spearman r(ROCE,OM):", ", ".join(f"{k}:{v:.2f}" for k, v in per.items()))
P("五項指標 Spearman 相關矩陣："); P(fs[["roce","om","roe","debt","cr"]].corr(method="spearman").round(2).to_string())
# incremental information: does OM add anything once ROCE is known?
d = fs.dropna(subset=["roce_next"]); d = d[(d.roce.between(-50, 100)) & (d.roce_next.between(-50, 100))]
def r2(cols):
    X = np.column_stack([np.ones(len(d))] + [d[c] for c in cols]); b = np.linalg.lstsq(X, d.roce_next, rcond=None)[0]
    res = d.roce_next - X @ b; return 1 - res.var() / d.roce_next.var()
P(f"\n預測「次年 ROCE」的 R2（排除 |ROCE|>100%）：僅 ROCE={r2(['roce']):.3f}；僅 OM={r2(['om']):.3f}；ROCE+OM={r2(['roce','om']):.3f}；ROCE+OM+log資本={r2(['roce','om','lcap']):.3f}")
P(f"同年 ROCE 本身自相關（次年 Spearman）={d.roce.corr(d.roce_next, method='spearman'):.3f}；OM={d.om.corr(d.om_next, method='spearman'):.3f}")

# --- 2. IC / quintiles ------------------------------------------------------------
def ic(col, target="ret", data=None):
    data = fs if data is None else data
    v = data.dropna(subset=[col, target]).groupby("FiscalYear").apply(lambda g: g[col].corr(g[target], method="spearman") if len(g) > 30 else np.nan).dropna()
    return v
def line(name, v):
    return f"{name:<28} 平均IC={v.mean():+.3f}  為正年數={int((v>0).sum())}/{len(v)}  逐年: " + ", ".join(f"{k+1}:{x:+.2f}" for k, x in v.items())
P("\n## 2. 預測力（Spearman IC，指標在第 t 年財報，對應買入後 12 個月報酬 / 次年 ROCE）")
P("報酬期間：", ", ".join(f"FY{y}→{y+1}/4~{y+2}/4" for y in range(2019, 2025)))
for c in ["roce","om","roe","score","score_noom","score_noroce"]:
    P(line(c + " → 報酬", ic(c)))
for c in ["roce","om","score"]:
    P(line(c + " → 次年ROCE", ic(c, "roce_next")))

# --- 3. size ----------------------------------------------------------------------
P("\n## 3. 規模")
P(f"Spearman r(ROCE, 投入資本)={fs.roce.corr(fs.cap, method='spearman'):.3f}；r(OM, 投入資本)={fs.om.corr(fs.cap, method='spearman'):.3f}；r(報酬, 投入資本)={fs.ret.corr(fs.cap, method='spearman'):.3f}")
fs["size_t"] = fs.groupby("FiscalYear").cap.transform(lambda s: pd.qcut(s.rank(method="first"), 3, labels=["小","中","大"]))
fs["ind_size_t"] = fs.groupby(["FiscalYear","IndustryCode"]).cap.transform(lambda s: pd.qcut(s.rank(method="first"), 3, labels=["小","中","大"]) if len(s) >= 9 else np.nan)
t = fs.groupby("size_t", observed=True).agg(n=("roce","size"), ROCE中位=("roce","median"), OM中位=("om","median"), 次年ROCE中位=("roce_next","median"), 報酬均=("ret","mean"), 報酬中位=("ret","median"))
P("全市場投入資本三等分："); P(t.round(2).to_string())
P("\n各規模組內，ROCE 對報酬的 IC（組內逐年）：")
for s in ["小","中","大"]:
    P(line(f"規模{s} ROCE→報酬", ic("roce", data=fs[fs.size_t == s])))
for s in ["小","中","大"]:
    P(line(f"規模{s} ROCE→次年ROCE", ic("roce", "roce_next", data=fs[fs.size_t == s])))
fs["roce_in_size"] = fs.groupby(["FiscalYear","size_t"], observed=True).roce.rank(pct=True)
fs["roce_in_ind"] = fs.groupby(["FiscalYear","IndustryCode"]).roce.rank(pct=True)
P(line("全市場 ROCE→報酬", ic("roce")))
P(line("規模內百分位→報酬", ic("roce_in_size")))
P(line("產業內百分位→報酬", ic("roce_in_ind")))
P(line("全市場 ROCE→次年ROCE", ic("roce","roce_next")))
P(line("規模內百分位→次年ROCE", ic("roce_in_size","roce_next")))
P(line("產業內百分位→次年ROCE", ic("roce_in_ind","roce_next")))

# --- 4. quintile / screen ---------------------------------------------------------
P("\n## 4. 分組與篩選（等權；報酬為還原除權息、1/99 縮尾）")
def qt(col):
    g = fs.dropna(subset=[col, "ret"]).copy(); g["q"] = g.groupby("FiscalYear")[col].transform(lambda s: pd.qcut(s.rank(method="first"), 5, labels=False) + 1)
    return g.groupby(["FiscalYear","q"]).ret.mean().unstack()
for c in ["roce","om","score"]:
    q = qt(c); P(f"\n{c} 五分位（1=最低）平均報酬，逐年："); P((q * 100).round(1).to_string())
    P("跨年平均：", ", ".join(f"Q{k}:{v*100:.1f}%" for k, v in q.mean().items()), f"；Q5−Q1={(q[5]-q[1]).mean()*100:+.1f}%，Q5>Q1 年數={(q[5]>q[1]).sum()}/{len(q)}")
g = fs.dropna(subset=["ret"])
for name, cond in [("全體", g.roce > -1e9), ("ROCE≥20%", g.roce >= 20), ("分數≥80", g.score >= 80), ("ROCE≥20% 且分數≥80", (g.roce >= 20) & (g.score >= 80)),
                   ("分數≥80（去OM重算）", g.score_noom >= 80), ("ROCE≥20% 且 OM<10%（高週轉低毛利）", (g.roce >= 20) & (g.om < 10))]:
    s = g[cond]; by = s.groupby("FiscalYear").ret.mean(); ub = g.groupby("FiscalYear").ret.mean()
    P(f"{name:<34} 檔次={len(s):>5} 平均報酬={s.ret.mean()*100:5.1f}% 中位={s.ret.median()*100:5.1f}% 勝過全體年數={(by>ub.reindex(by.index)).sum()}/{len(by)}")
fs.to_csv(HERE / "model_check_data.csv", index=False, encoding="utf-8-sig")
(HERE / "model_check_output.txt").write_text("\n".join(out), encoding="utf-8")
