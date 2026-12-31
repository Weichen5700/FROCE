"""Fetch TWSE/TPEx all-stock close prices on the first trading day on/after Apr 1 of each year.
Cached as JSON under tools/model-check/cache. Prices are raw (not dividend/split adjusted)."""
import json, time, subprocess, datetime as dt, sys
from pathlib import Path

CACHE = Path(__file__).parent / "cache"

def curl(url):
    out = subprocess.run(["curl.exe", "-s", "-m", "60", url], capture_output=True, text=True, encoding="utf-8")
    try:
        return json.loads(out.stdout)
    except Exception:
        return None

def num(s):
    try:
        return float(str(s).replace(",", ""))
    except ValueError:
        return None

def twse(d):
    j = curl(f"https://www.twse.com.tw/rwd/zh/afterTrading/MI_INDEX?date={d:%Y%m%d}&type=ALLBUT0999&response=json")
    if not j:
        return None
    for t in j.get("tables", []):
        f = t.get("fields") or []
        if "證券代號" in f and "收盤價" in f and t.get("data"):
            i, c = f.index("證券代號"), f.index("收盤價")
            return {r[i]: num(r[c]) for r in t["data"] if num(r[c])}
    return None

def tpex(d):
    roc = d.year - 1911
    j = curl(f"https://www.tpex.org.tw/www/zh-tw/afterTrading/otc?date={d.year}/{d:%m/%d}&type=EW&response=json")
    if not j:
        return None
    for t in j.get("tables", []):
        if t.get("data"):
            return {r[0]: num(r[2]) for r in t["data"] if num(r[2])}
    return None

def fetch(year):
    f = CACHE / f"px_{year}.json"
    if f.exists():
        return json.loads(f.read_text(encoding="utf-8"))
    d = dt.date(year, 4, 1)
    for _ in range(10):
        a = twse(d); time.sleep(3)
        if a:
            b = tpex(d) or {}; time.sleep(3)
            res = {"date": d.isoformat(), "twse": a, "tpex": b}
            f.write_text(json.dumps(res, ensure_ascii=False), encoding="utf-8")
            return res
        d += dt.timedelta(days=1)
    return None

if __name__ == "__main__":
    for y in range(2020, 2027):
        r = fetch(y)
        print(y, r and (r["date"], len(r["twse"]), len(r["tpex"])))
