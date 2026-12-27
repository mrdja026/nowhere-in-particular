"""Analyze fresh AtlasTrial standalone ride folders without modifying the evidence."""
import argparse
import csv
from collections import Counter, defaultdict
from datetime import datetime
from hashlib import sha256
import itertools
import json
import math
from pathlib import Path, PureWindowsPath
import re
import statistics as stats

BASE = Path(__file__).resolve().parents[2] / "evidence" / "phase41"
BUDGET = 8.33
FRAME = """frame ms cpu render gpu unity rss z speed contacts chunks chunkMs physicsMs x y
surface index offset loads evictions queued alloc gc biome road bridge tunnel weather hour simTime
environmentMs wildlifeMs coatMs marks snow wet mud flow rut animals""".split()
INTEGER = set("frame contacts chunks index loads evictions queued alloc gc road key seed live jobs pending marks animals".split())
TEXT = set("biome weather surface event".split())
BOOL = {"bridge", "tunnel"}


def folder(name):
    if not re.fullmatch(r"[A-Za-z0-9_-]+", name):
        raise argparse.ArgumentTypeError("Supply a run name under evidence/phase41")
    path = BASE / name
    if path.resolve().parent != BASE.resolve():
        raise argparse.ArgumentTypeError("Run outside evidence/phase41")
    return path


def read(path):
    # Windows PowerShell's Tee-Object can emit UTF-16.
    data = path.read_bytes()
    if data.startswith((b"\xff\xfe", b"\xfe\xff")):
        return data.decode("utf-16")
    return data.decode("utf-8-sig")


def digest(path):
    with path.open("rb") as stream:
        return sha256(stream.read()).hexdigest()


def columns(path, required):
    # Convert by column name so additional telemetry never shifts an existing metric.
    with path.open(encoding="utf-8-sig", newline="") as fp:
        reader = csv.reader(fp, strict=True)
        header = next(reader, [])
        if len(header) != len(set(header)) or not set(required).issubset(header):
            raise ValueError(f"{path.name} invalid columns, missing {set(required) - set(header)}")
        cols = {k: [] for k in header if k in required or k in {"waterMs","audioMs","audioPeakMs","mainMs","presentMs"}}
        converters = [(header.index(k), k, int if k in INTEGER else str if k in TEXT | BOOL else float)
                      for k in cols]
        for number, row in enumerate(reader, 2):
            if len(row) != len(header):
                raise ValueError(f"{path.name} truncated line {number}")
            for i, key, cast in converters:
                x = cast(row[i])
                if cast == float and not math.isfinite(x) or x == "":
                    raise ValueError(f"{path.name} invalid {key} on line {number}")
                if key in BOOL:
                    if x.lower() not in {"true", "false"}:
                        raise ValueError(f"{path.name} invalid {key} on line {number}")
                    x = x.lower() == "true"
                cols[key].append(x)
    if not cols["frame"]:
        raise ValueError(f"{path.name} no samples")
    return cols


def distribution(values):
    a = sorted(values)
    if not a:
        return None
    def percentile(q):
        return a[math.ceil(q * len(a)) - 1]
    return dict(n=len(a), mean=stats.fmean(a), median=stats.median(a),
                p95=percentile(.95), p99=percentile(.99), peak=a[-1])


def timing(values):
    times = sorted(values)
    if not times:
        return None
    result = distribution(times)
    result.update(seconds=sum(times)/1000, fps=1000/result["mean"],
                  low1=1000/stats.fmean(times[-math.ceil(.01*len(times)):]),
                  over833=sum(ms > BUDGET for ms in times),
                  over1667=sum(ms > 16.67 for ms in times),
                  over3333=sum(ms > 33.33 for ms in times),
                  over50=sum(ms > 50 for ms in times))
    return result


def memory(values):
    # Working set is held for 120 frames between samples.
    a = [v for v in values if v > 0]
    if not a:
        return None
    n = max(1, len(a)//10)
    return dict(n=len(a), first=a[0], last=a[-1], peak=max(a), delta=a[-1]-a[0],
                decileMedians=[stats.median(a[len(a)*i//10:len(a)*(i+1)//10]) for i in range(10)] if len(a)>=10 else None,
                medianGrowth=stats.median(a[-n:])-stats.median(a[:n]))


def intervals(flags):
    start = None
    for k, flag in enumerate(itertools.chain(flags, (False,))):
        if flag and start is None:
            start = k
        if not flag and start is not None:
            yield start, k
            start = None


def travel(c):
    """Use sampled world coordinates rather than path index to measure the actual drive."""
    point = list(zip(c["x"], c["y"], c["z"]))
    step = [0.] + [math.dist(a, b) for a, b in itertools.pairwise(point)]
    clock = [0.] + list(itertools.accumulate(ms/1000 for ms in c["ms"]))
    coverage = {}
    for key in ("biome", "surface", "weather", "road"):
        types = defaultdict(lambda: dict(samples=0, seconds=0., metres=0.))
        for name, ms, ds in zip(c[key], c["ms"], step):
            item = types[str(name)]
            item["samples"] += 1
            item["seconds"] += ms/1000
            item["metres"] += ds
        coverage[key] = types
    events = []
    for key in ("bridge", "tunnel"):
        for i, j in intervals(c[key]):
            events.append(dict(kind=key, startFrame=i, lastFrame=j-1, startSeconds=clock[i],
                               endSeconds=clock[j], entry=point[i], exit=point[j-1],
                               roads=sorted(set(c["road"][i:j])), sampledMetres=sum(step[i:j]),
                               clipped=i == 0 or j == len(step),
                               minContacts=min(c["contacts"][i:j]),
                               loads=c["loads"][j-1]-c["loads"][max(i-1, 0)],
                               timing=timing(c["ms"][i:j])))
    contacts = Counter(c["contacts"])
    lift = list(intervals(n == 0 for n in c["contacts"]))
    routeChanges = [dict(frame=i, second=clock[i], roads=[a, b], position=point[i])
                    for i, (a, b) in enumerate(itertools.pairwise(c["road"]), 1) if a != b]
    return dict(start=point[0], end=point[-1], metres=sum(step), maxStep=max(step),
                roadChanges=routeChanges,
                maxSpeed=max(map(abs, c["speed"])), maxOffset=max(c["offset"]),
                contacts=dict(contacts), framesBelowFour=len(step)-contacts[4],
                zeroContactFrames=contacts[0], flightCount=len(lift),
                maxAirborneSeconds=max((clock[j]-clock[i] for i, j in lift), default=0),
                coverage=coverage, crossings=sorted(events, key=lambda e: e["startFrame"]))


def tile_summary(t, start, end):
    events = range(start, end)
    loads = [i for i in events if t["event"][i] == "load"]
    return dict(loads=len(loads), evictions=len(events)-len(loads),
                maxLive=max((t["live"][i] for i in events), default=None),
                maxJobs=max((t["jobs"][i] for i in events), default=None),
                maxWaiting=max((t["pending"][i] for i in events), default=None),
                publishMs=distribution(t["ms"][i] for i in loads),
                generateMs=distribution(t["worker"][i] for i in loads),
                latencyMs=distribution(t["latency"][i] for i in loads))


def streaming(c, path, seed, issues):
    """Partition using cumulative counts, including runs without an engine-frame column."""
    loads, evictions = c["loads"], c["evictions"]
    result = dict(loads=loads[-1]-loads[0], evictions=evictions[-1]-evictions[0],
                  peakLive=max(c["chunks"]), maxQueue=max(c["queued"]),
                  streamMs=distribution(c["chunkMs"]),
                  atLeast4ms=sum(x >= 4 for x in c["chunkMs"]))
    if any(a-b != live for a, b, live in zip(loads, evictions, c["chunks"])):
        issues.append("Residency disagrees with load and eviction counters")
    first = loads[0]+evictions[0]
    last = loads[-1]+evictions[-1]
    try:
        t = columns(path/"tiles.csv", "frame time seed event key ms worker latency live jobs pending".split())
        if len(t["event"]) < last or set(t["event"]) - {"load", "evict"} or set(t["seed"]) != {seed}:
            raise ValueError("Tile trace is incomplete or combines different journeys")
        live = set()
        repeats = 0
        seen = set()
        for k, (action, key) in enumerate(zip(t["event"], t["key"])):
            if (action == "load") == (key in live):
                raise ValueError(f"Tile {key} unexpected {action} at event {k}")
            if action == "load":
                repeats += key in seen and first <= k < last
                seen.add(key)
                live.add(key)
            else:
                live.remove(key)
            if len(live) != t["live"][k]:
                raise ValueError(f"Tile count mismatch at event {k}")
        warm = tile_summary(t, 0, first)
        ride = tile_summary(t, first, last)
        if warm["loads"] != loads[0] or ride["loads"] != result["loads"]:
            raise ValueError("Tile counts do not match recorded loads")
        result.update(beforeRide=warm, duringRide=ride, reloads=repeats,
                      firstDetailedTileSeconds=t["time"][0])
    except (OSError, ValueError, csv.Error) as error:
        issues.append(str(error))
    return result


def audit(folder, record, c, issues):
    def meta(name):
        return json.loads(read(folder/(name+".json")))

    spec = meta("scenario")
    start, initial, end = (meta(x) for x in ("startup", "initial", "arrival"))
    if any(s["seed"] != spec["seed"] or s["scenario"] != spec["trial"] or
           s["journey"] != start["journey"] or s["build"] != initial["build"]
           for s in (start, initial, end)):
        issues.append("Sidecars disagree on seed, journey, build or scenario")
    if end["frame"]-initial["frame"] < len(c["ms"]):
        issues.append("More samples than rendered frames")
    if end["crashed"] or end["fault"] or not end["collision"]:
        issues.append("Crash, collision override or fault active at arrival")
    width, height = initial["width"], initial["height"]
    if (width, height) != (spec["width"], spec["height"]):
        issues.append("Requested and measured output resolution differ")
    if spec["scaled"] != (initial["scaling"] == "upscaled"):
        issues.append("Requested and measured render scale differ")
    if any(initial[k] != end[k] for k in ["width", "height", "scaling", "preset", "candidates"]):
        issues.append("Settings changed during the run")
    scaled = initial["scaling"] == "upscaled"
    record.update(seed=spec["seed"], trial=spec["trial"], startUTC=spec["startUTC"],
                  timeScale=1 if spec["trial"] in {"cross", "sound", "alder"} else 3,
                  streamingMode="synchronous" if spec["sync"] else "worker", dryMix=spec.get("dry"),
                  replay=spec.get("replay") or None, oldMix=spec.get("oldMix",False),
                  tilePublication="single" if spec["sync"] or spec.get("atomic",True) else "staged",
                  skipProcessSampling=spec.get("noCounters",False),
                  build=spec["build"], source=initial["build"], generator=initial["generator"],
                  journey=start["journey"], preset=initial["preset"], cockpit=initial["cockpit"],
                  output=[width, height], internal=[width*2//3, height*2//3] if scaled else [width, height],
                  scaling="bilinear" if scaled else "native", damage=end["damage"],
                  settleFrames=initial["frame"]-start["frame"], vramMiB=None)
    hashes = {PureWindowsPath(row["Path"]).name: row["Hash"].lower() for row in meta("hashes")}
    if not all(re.fullmatch("[0-9a-f]{64}", hashes.get(k, "")) for k in ("Nowhere.exe", "NIP.dll")):
        issues.append("Missing player or managed assembly digest")
    record["binarySha256"] = hashes
    log = read(folder/"player.log")
    def hardware(pattern):
        match = re.search(pattern, log, re.MULTILINE)
        return match.group(1).strip() if match else None
    record["hardware"] = dict(api=hardware(r"^\s+Version:\s*(.*)"),
                              gpu=hardware(r"^\s*Renderer:\s*(.*)"),
                              driver=hardware(r"^\s*Driver:\s*(.*)"),
                              editorVersion=hardware(r"Initialize engine version: (.*)"))
    failures = [line[:180] for line in log.splitlines() if re.search(
        r"(?i)^[\w.]+Exception:|^Fatal error|^Crash!!!|^Error\b|^Assertion failed|"
        r"couldn't be created|^Failed to |^Shader error|^MissingMethodException", line)]
    if failures:
        issues.append(f"Player log has {len(failures)} error indications including {failures[0]}")
    if (folder/"runner-errors.txt").exists():
        issues.append("Scenario runner reported errors")
    checks = read(folder/"checks.tsv").splitlines()
    if not checks or any(not line.startswith("PASS\t") for line in checks):
        issues.append("One or more player assertions missing or failed")
    if not any("arrived without rescue or crash" in line for line in checks):
        issues.append("No arrival assertion")
    else:
        result = next(line for line in checks if "arrived without rescue or crash" in line)
        progress = re.search(r"(\d+)/(\d+)", result)
        if progress and abs(int(progress[1])-c["index"][-1]) > 6:
            issues.append("Path index at last sample disagrees with arrival")
    if spec["trial"] == "cross":
        if not any(not x["clipped"] and x["kind"] == "bridge" for x in record["ride"]["crossings"]):
            issues.append("Expected full bridge traversal was absent")
        if not any(not x["clipped"] and x["kind"] == "tunnel" for x in record["ride"]["crossings"]):
            issues.append("Expected full tunnel traversal was absent")
    record["checks"] = checks
    p = re.fullmatch(r"Exit (-?\d+) after ([\d.,]+) s", read(folder/"process.log").strip())
    if not p or p[1] != "0":
        issues.append("No successful process exit")
    if p:
        record["processSeconds"] = float(p[2].replace(",", "."))
        if record["timing"]["seconds"] > record["processSeconds"] + 1:
            issues.append("Frame count spans longer than the player process")
        epoch = datetime.fromisoformat(spec["startUTC"]).timestamp()
        launch = (folder/"startup.json").stat().st_mtime-epoch
        predrive = (folder/"initial.json").stat().st_mtime-epoch
        if not 0 <= launch <= predrive <= record["processSeconds"] + 1:
            issues.append("Startup sidecar timestamps outside process")
        else:
            record.update(launchToStartupFileSeconds=launch, launchToInitialFileSeconds=predrive)
    record["stream"] = streaming(c, folder, spec["seed"], issues)
    counters=folder/"process-memory.csv"
    if counters.exists():
        rows=list(csv.DictReader(read(counters).splitlines()))
        if rows and len({i["pid"] for i in rows})==1:
            record["processSamples"]=len(rows)
            record["processCounterSha256"]=digest(counters)
            for label,field in (("vramMiB","dedicated_bytes"),("sharedGpuMiB","shared_bytes"),
                                ("privateMiB","private_bytes"),("workingSetMiB","working_set")):
                record[label]=memory([float(i[field])/1048576 for i in rows])
            record["processCpuSeconds"]=float(rows[-1]["cpu_seconds"])-float(rows[0]["cpu_seconds"])


def analyze(folder):
    issues = []
    r = dict(run=folder.name, issues=issues, validity="INVALID", stable1440p120="NOT RUN")
    try:
        c = columns(folder/"frames.csv", FRAME)
        n = len(c["frame"])
        if any(k != index for index, k in enumerate(c["frame"])) or min(c["ms"]) <= 0:
            raise ValueError("Non-consecutive frame ids or invalid frame durations")
        for key in ("loads", "evictions", "gc"):
            if any(a > b for a, b in itertools.pairwise(c[key])):
                issues.append(f"{key} counter decreased")
        if min(c["contacts"]) < 0 or max(c["contacts"]) > 4:
            issues.append("Wheel contact count outside [0,4]")
        if "simTime" in c:
            r["recordedSimSeconds"] = c["simTime"][-1]-c["simTime"][0]
            if any(a > b for a, b in itertools.pairwise(c["simTime"])):
                issues.append("Simulation clock moved backwards")
        r["timing"] = timing(c["ms"])
        for metric in ("cpu", "render", "gpu", "physicsMs","mainMs","presentMs"):
            r[metric] = distribution(x for x in c[metric] if x > 0)
        # Retain zeros. A very short on-thread update can round to 0.0000 ms.
        # The environment stopwatch contains wildlife. Never sum these counters.
        r["environment"] = {}
        for metric in ("environmentMs", "wildlifeMs", "coatMs", "waterMs", "audioMs", "audioPeakMs",
                       "marks", "animals", "snow", "wet", "mud", "flow", "rut"):
            a = c.get(metric, [])
            if a and (min(a)<0 or (metric in {"snow","wet","mud","rut"} and max(a)>1)):
                issues.append(f"Out-of-range samples in {metric}")
            r["environment"][metric] = distribution(a)
        r["animalFrames"] = sum(x>0 for x in c["animals"])
        r["marksEnd"] = c["marks"][-1]
        r["fixedStepFrames"] = sum(abs(a-b-.06)<.0015 for b,a in itertools.pairwise(c["simTime"]))
        r["gc0"] = c["gc"][-1]-c["gc"][0]
        r["gcAllocBytes"] = distribution(x for x in c["alloc"] if x >= 0)
        r["unityMiB"] = memory(c["unity"])
        r["rssMiB"] = memory(c["rss"][::120])
        r["ride"] = travel(c)
        windows = defaultdict(list)
        r["hitches"] = []
        r["streamMisses"] = []
        for i, ms in enumerate(c["ms"]):
            # unscaledDeltaTime is the previous frame. Count the next sample after stream work.
            busy = i >= 2 and (c["loads"][i-1] != c["loads"][i-2] or
                               c["evictions"][i-1] != c["evictions"][i-2])
            windows["afterTileChange" if busy else "outsideTileChange"].append(ms)
            if c["chunkMs"][i]>=4 or ms>BUDGET:
                j=max(0,i-1)
                k=max(0,i-2)
                def change(name):
                    return c[name][j]-c[name][k] if i>=2 else None
                event=dict(frame=i, ms=ms, x=c["x"][i], y=c["y"][i], z=c["z"][i],
                           road=c["road"][i],speed=c["speed"][i],
                           previousStreamMs=c["chunkMs"][j] if i else None,
                           previousLoads=change("loads"), previousEvictions=change("evictions"),
                           pending=c["queued"][j] if i else None, previousGC=change("gc"),
                           currentGC=c["gc"][i]-c["gc"][j] if i else None,
                           currentStreamMs=c["chunkMs"][i],
                           followingMs=c["ms"][i+1] if i+1<n else None,
                           gpuPlus2=c["gpu"][i+2] if i+2<n and c["gpu"][i+2]>0 else None,
                           nearbyGpuPeak=max((x for x in c["gpu"][j:i+5] if x>0),default=None),
                           nearbyCpuPeak=max((x for x in c["cpu"][j:i+5] if x>0),default=None))
                for key in ("environmentMs","coatMs","wildlifeMs","waterMs"):
                    event["previous"+key[0].upper()+key[1:]]=c[key][j] if i and key in c else None
                if ms>BUDGET:
                    r["hitches"].append(event)
                if c["chunkMs"][i]>=4:
                    r["streamMisses"].append(event)
            if not (c["bridge"][i] or c["tunnel"][i] or busy):
                windows["openRoad"].append(ms)
            if i and c["chunkMs"][i-1]>=.1:
                windows["afterStreamWork"].append(ms)
        r["windows"] = {k: timing(v) for k, v in windows.items()}
        r["slowest"] = [{k: c[k][i] for k in ("frame", "ms", "x", "y", "z", "road", "queued")}
                        for i in sorted(range(n), key=c["ms"].__getitem__, reverse=True)[:10]]
        audit(folder, r, c, issues)
        r["traceSha256"] = {k: digest(folder/k) for k in
                            ("frames.csv", "tiles.csv", "checks.tsv", "scenario.json", "player.log")
                            if (folder/k).is_file()}
        if not issues:
            r["validity"] = "VALID"
            r["streamBudget"] = "FAIL" if r["stream"]["atLeast4ms"] else "PASS"
            r["rssInvestigation"] = (r["rssMiB"]["medianGrowth"]>100 if r["rssMiB"] else None)
            if r["output"] == [2560, 1440] and r["trial"] == "cross":
                t = r["timing"]
                r["stable1440p120"] = "PASS" if t["fps"] >= 120 and not t["over833"] else "FAIL"
    except (OSError, ValueError, TypeError, KeyError, csv.Error) as error:
        issues.append(str(error))
    return r


def table(rows):
    yield "# Fell · Windows player"
    yield ""
    yield "Use the [measurement notes](../../../Reports/Phase4/Metrics.md) and [complete results](metrics.json) with this table. Only valid 1440p cross runs score the 120 FPS gate. The run links point to raw traces."
    yield ""
    yield "| Run | Trace | Seed | Mode | Frames | Seconds | FPS | Low 1% | Median / p95 / p99 ms | >8.33 ms | 120 FPS |"
    yield "|---|---|---:|---|---:|---:|---:|---:|---|---:|---|"
    for r in rows:
        if "stream" not in r:
            continue
        t = r["timing"]
        yield (f"| [{r['run']}](../{r['run']}/frames.csv) | {r['validity']} | {r['seed']} | "
               f"{r['scaling']} | {t['n']} | {t['seconds']:.2f} | {t['fps']:.1f} | {t['low1']:.1f} | "
               f"{t['median']:.2f} / {t['p95']:.2f} / {t['p99']:.2f} | {t['over833']} | {r['stable1440p120']} |")
    yield ""
    yield "| Run | Route m | Zero contact frames | Peak tiles / queue | Loads / evictions | Stream peak ms | Tile latency p95 ms | CPU / GPU ms | GPU samples | RSS peak / growth MiB | GC0 |"
    yield "|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|"
    for r in rows:
        if "stream" not in r:
            continue
        s = r["stream"]
        def fmt(data, key):
            return f"{data[key]:.2f}" if data else "—"
        latency = s.get("duringRide", {}).get("latencyMs")
        yield (f"| {r['run']} | {r['ride']['metres']:.0f} | {r['ride']['zeroContactFrames']} | "
               f"{s['peakLive']} / {s['maxQueue']} | {s['loads']} / {s['evictions']} | "
               f"{s['streamMs']['peak']:.2f} | {fmt(latency,'p95')} | "
               f"{fmt(r['cpu'],'mean')} / {fmt(r['gpu'],'mean')} | {(r['gpu'] or {}).get('n',0)} | "
               f"{fmt(r['rssMiB'],'peak')} / {fmt(r['rssMiB'],'medianGrowth')} | {r['gc0']} |")
    yield ""
    yield "| Run | Regional mean / p99 ms | Wildlife mean / p99 | Vehicle mean / p99 | Water mean / p99 | Animals peak | Marks peak | Stream <4 ms |"
    yield "|---|---:|---:|---:|---:|---:|---:|---|"
    for r in rows:
        if "environment" not in r:
            continue
        e = r["environment"]
        def pair(key):
            return f"{e[key]['mean']:.4f} / {e[key]['p99']:.4f}" if e[key] else "—"
        yield (f"| {r['run']} | {pair('environmentMs')} | {pair('wildlifeMs')} | {pair('coatMs')} | "
               f"{pair('waterMs')} | {e['animals']['peak']} | {e['marks']['peak']} | {r.get('streamBudget','NOT RUN')} |")
    yield ""
    for r in rows:
        for issue in r["issues"]:
            yield f"- **{r['run']}** {issue}"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=folder)
    parser.add_argument("runs", type=folder, nargs="+")
    args = parser.parse_args()
    if args.output.exists() or args.output in args.runs or len(set(args.runs)) != len(args.runs):
        parser.error("Choose a fresh output and distinct, existing input runs")
    rows = [analyze(path) for path in args.runs]
    args.output.mkdir()
    (args.output/"metrics.json").write_text(json.dumps(rows, indent=2, allow_nan=False)+"\n", encoding="utf-8")
    (args.output/"table.md").write_text("\n".join(table(rows))+"\n", encoding="utf-8")
    for row in rows:
        print(row["run"], row["validity"], row["stable1440p120"], *row["issues"])
    return int(any(row["issues"] for row in rows))


if __name__ == "__main__":
    raise SystemExit(main())
