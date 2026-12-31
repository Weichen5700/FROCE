"""Fetch TWSE/TPEx ex-rights/dividend tables (reference/before-close ratio) for Apr 1 -> Mar 31 windows."""
import json, time, subprocess
from pathlib import Path
CACHE = Path(__file__).parent / "cache"

def curl(url):
    out = subprocess.run(["curl.exe", "-s", "-m", "90", url], capture_output=True, text=True, encoding="utf-8")
    try: return json.loads(out.stdout)
    except Exception: return None

def num(s):
    try: return float(str(s).replace(",", ""))
    except ValueError: return None

def roc_to_iso(s):
    y, m, d = s.split("/") if "/" in s else (s[:3], s[3:5], s[5:7])
    return f"{int(y)+1911}-{int(m):02d}-{int(d):02d}"

def fetch(year):
    f = CACHE / f"exr_{year}.json"
    if f.exists(): return json.loads(f.read_text(encoding="utf-8"))
    s, e = f"{year}0401", f"{year+1}0331"
    out = []
    a = curl(f"https://www.twse.com.tw/rwd/zh/exRight/TWT49U?startDate={s}&endDate={e}&response=json"); time.sleep(4)
    for r in (a or {}).get("data", []):
        b, ref = num(r[3]), num(r[4])
        if b and ref: out.append({"stock": r[1], "date": roc_to_iso(r[0].replace("年","/").replace("月","/").replace("日","")), "factor": ref/b})
    b = curl(f"https://www.tpex.org.tw/www/zh-tw/bulletin/exDailyQ?startDate={year}/04/01&endDate={year+1}/03/31&response=json"); time.sleep(4)
    for t in (b or {}).get("tables", []):
        for r in t.get("data", []):
            bb, ref = num(r[3]), num(r[4])
            if bb and ref: out.append({"stock": r[1], "date": roc_to_iso(r[0]), "factor": ref/bb})
    f.write_text(json.dumps(out, ensure_ascii=False), encoding="utf-8")
    return out

if __name__ == "__main__":
    for y in range(2020, 2026):
        r = fetch(y); print(y, len(r), r[:1])
