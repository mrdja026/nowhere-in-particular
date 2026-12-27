"""Independent diagnostics for AtlasTrial frame traces. Never averages drives together."""
import argparse
from array import array
import csv
from datetime import datetime
import hashlib
import json
import math
from pathlib import Path
import re
import statistics as st


EVIDENCE = Path(__file__).resolve().parents[3] / "evidence"
FIELDS = """frame ms x y z index speed contacts road simTime cpu render gpu mainMs presentMs
frameStart chunkMs chunks loads evictions queued alloc gc allocatedBytes unity rss
environmentMs wildlifeMs physicsMs coatMs waterMs audioMs audioPeakMs tapSec""".split()
OPTIONAL = {"mainMs", "presentMs", "frameStart", "allocatedBytes", "audioMs", "audioPeakMs", "tapSec", "waterMs"}


def parse(path):
    with path.open(encoding="utf-8-sig", newline="") as f:
        reader = csv.reader(f, strict=True)
        header = next(reader)
        missing = set(FIELDS) - OPTIONAL - set(header)
        if missing or len(set(header)) != len(header):
            raise ValueError(f"{path} duplicate or missing columns {missing}")
        c = {name: array("d") for name in FIELDS if name in header}
        columns = [(header.index(k), a.append) for k, a in c.items()]
        for i, row in enumerate(reader):
            if len(row) != len(header):
                raise ValueError(f"{path} incomplete row {i}")
            for j, append in columns:
                append(float(row[j]))
            if c["frame"][-1] != i or c["ms"][-1] <= 0:
                raise ValueError(f"{path} invalid frame {i}")
    if not c["ms"] or any(not all(map(math.isfinite, values)) for values in c.values()):
        raise ValueError(f"{path} empty or nonfinite")
    return c


def describe(values):
    a = sorted(values)
    if not a:
        return None
    return dict(n=len(a), mean=st.fmean(a), median=st.median(a), p95=a[math.ceil(.95*len(a))-1],
                p99=a[math.ceil(.99*len(a))-1], peak=a[-1])


def growth(samples):
    valid = [x for x in samples if x > 0]
    n = len(valid)
    if n < 10:
        return None
    tenth = n // 10
    # Reproduce Phase 3's equal-size end windows. The display deciles use all samples.
    return dict(n=n, delta=st.median(valid[-tenth:])-st.median(valid[:tenth]),
                deciles=[st.median(valid[n*k//10:n*(k+1)//10]) for k in range(10)],
                peak=max(valid), endToEnd=valid[-1]-valid[0])


def external(path, seconds):
    source = path/"process-memory.csv"
    if not source.exists():
        return None
    epoch = (path/"initial.json").stat().st_mtime
    with source.open(encoding="utf-8-sig") as f:
        rows = list(csv.DictReader(f))
    if len({r["pid"] for r in rows}) != 1:
        raise ValueError(f"{path} missing or mixed PID")
    records = [r for r in rows if 0 <= datetime.fromisoformat(r["utc"]).timestamp()-epoch <= seconds]
    return {name: growth(float(row[key])/1048576 for row in records)
            for name, key in (("rss","working_set"), ("private","private_bytes"),
                              ("gpu","dedicated_bytes"), ("shared","shared_bytes"))}


def change(c, key, i):
    if i < 1 or key not in c or c[key][i-1] < 0 or c[key][i] < 0:
        return None
    return c[key][i] - c[key][i-1]


def near(c, i):
    return {**{k: a[i] for k, a in c.items()},
            **{k+"Delta": change(c,k,i) for k in ("loads","evictions","gc","allocatedBytes","tapSec")}}


def events(c):
    n = len(c["ms"])
    for i, ms in enumerate(c["ms"]):
        if ms > 8.33 or c["chunkMs"][i] >= 4:
            window = [dict(offset=j-i, **near(c,j)) for j in range(max(0,i-4),min(n,i+7))]
            yield dict(frame=i, slow=ms > 8.33, streamLimit=c["chunkMs"][i] >= 4, samples=window)


def laps(c):
    # Match each return by physical proximity independently of the path cursor.
    # The double circuit has a 60 m tail, accounted for in the full trace only.
    origin = c["x"][0], c["z"][0]
    crossings = [0]
    departed = False
    for i, point in enumerate(zip(c["x"], c["z"])):
        distance = math.dist(origin, point)
        if distance > 1000:
            departed = True
        elif departed and distance < 10:
            crossings.append(i)
            departed = False
        elif not departed and distance < math.dist(origin,(c["x"][crossings[-1]],c["z"][crossings[-1]])):
            crossings[-1] = i
    for a,b in zip(crossings,crossings[1:]):
        ms = c["ms"][a:b]
        yield dict(first=a, endExclusive=b, seconds=math.fsum(ms)/1000,
                   simSeconds=c["simTime"][b]-c["simTime"][a],
                   misses=sum(x>8.33 for x in ms), worst=max(ms), streamPeak=max(c["chunkMs"][a:b]),
                   rss=growth(c["rss"][a+(-a)%120:b:120]), unity=growth(c["unity"][a:b]),
                   loads=c["loads"][b]-c["loads"][a], evictions=c["evictions"][b]-c["evictions"][a],
                   gc=c["gc"][b]-c["gc"][a])


def inspect(path):
    def meta(name):
        return json.loads((path/name).read_text(encoding="utf-8-sig"))
    spec = meta("scenario.json")
    trace = path/"frames.csv"
    with trace.open("rb") as f:
        digest = hashlib.file_digest(f, "sha256").hexdigest()
    c = parse(trace)
    n = len(c["ms"])
    seconds = math.fsum(c["ms"])/1000
    ordered = sorted(c["ms"])
    costs = {}
    for k in ("cpu","render","gpu","mainMs","presentMs","chunkMs","alloc","audioMs","audioPeakMs"):
        if k not in c:
            costs[k] = None
            continue
        keep_zero = k in ("alloc","chunkMs","presentMs")
        costs[k] = describe(v for v in c[k] if v > 0 or (keep_zero and v == 0))
    if "allocatedBytes" in c:
        diffs = [x for i in range(1,n) if (x := change(c,"allocatedBytes",i)) is not None]
        costs["allocatedBytesDelta"] = describe(diffs)
        costs["allocatedBytesCounterDrops"] = sum(d < 0 for d in diffs)
    starts = [t for t in c.get("frameStart", ()) if t > 0]
    if "frameStart" in c:
        costs["positiveFrameStarts"] = len(starts)
        costs["distinctFrameStarts"] = len(set(starts))
    if "tapSec" in c:
        costs["tapRange"] = [c["tapSec"][0],c["tapSec"][-1]]
        costs["lastTapAdvanceFrame"] = max((i for i in range(1,n) if c["tapSec"][i] > c["tapSec"][i-1]),default=None)
    windows = list(events(c))
    step = [math.dist(a,b) for a,b in zip(zip(c["x"],c["y"],c["z"]),
                                           zip(c["x"][1:],c["y"][1:],c["z"][1:]))]
    counts = dict(loads=c["loads"][-1]-c["loads"][0], evictions=c["evictions"][-1]-c["evictions"][0],
                  queuePeak=max(c["queued"]), livePeak=max(c["chunks"]), gen0=c["gc"][-1]-c["gc"][0])
    return dict(run=path.name, spec=spec, build=meta("initial.json")["build"], sha256=digest,
                duration=seconds, simulated=c["simTime"][-1]-c["simTime"][0], metres=math.fsum(step),
                maxStep=max(step, default=None), fps=n/seconds, low1=1000/st.fmean(ordered[-math.ceil(n/100):]),
                timing=describe(ordered), misses=sum(e["slow"] for e in windows),
                streamBreaches=sum(e["streamLimit"] for e in windows),
                costs=costs, rss=growth(c["rss"][::120]), unity=growth(c["unity"]),
                counters=external(path,seconds), counts=counts, windows=windows,
                returns=list(laps(c)) if spec["trial"] in {"loop","repeat"} else [])


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--baseline", action="store_true", help="read only from evidence/phase3")
    p.add_argument("out")
    p.add_argument("runs", nargs="+")
    args = p.parse_args()
    if not re.fullmatch("qa[a-zA-Z0-9_-]+",args.out) or len(set(args.runs)) != len(args.runs):
        p.error("Choose a fresh qa* directory and distinct inputs")
    if any(not re.fullmatch("[a-zA-Z0-9_-]+",v) for v in args.runs):
        p.error("Use direct run names")
    out = EVIDENCE/"phase4"/args.out
    out.mkdir()
    base = EVIDENCE/("phase3" if args.baseline else "phase4")
    results = []
    with (out/"windows.csv").open("x",newline="",encoding="utf8") as f:
        writer = csv.DictWriter(f,fieldnames=["run","trigger","slow","streamLimit","offset",*FIELDS,
                                              "loadsDelta","evictionsDelta","gcDelta","allocatedBytesDelta","tapSecDelta"])
        writer.writeheader()
        for name in args.runs:
            r = inspect(base/name)
            for item in r.pop("windows"):
                for row in item["samples"]:
                    writer.writerow(dict(run=name,trigger=item["frame"],slow=item["slow"],
                                         streamLimit=item["streamLimit"],**row))
            print(name, r["timing"]["n"], round(r["fps"],1), r["misses"], r["streamBreaches"],
                  "RSS", round(r["rss"]["delta"],2) if r["rss"] else None)
            results.append(r)
    (out/"summary.json").write_text(json.dumps(results,indent=2,allow_nan=False)+"\n",encoding="utf8")


if __name__ == "__main__":
    main()
