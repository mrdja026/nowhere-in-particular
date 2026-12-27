"""Verify Phase 4.1 runtime payloads and named player runs. Writes a single new report."""
import argparse
import csv
import hashlib
import json
import math
import re
import struct
import wave
from datetime import datetime, timezone
from pathlib import Path

from PIL import Image, ImageStat

ROOT = Path(__file__).resolve().parents[2]
BASE = ROOT / "evidence/phase41"
BIN = ROOT / "Builds/Test/Phase41"
EXE = "Nowhere.exe"
DLL = "Nowhere_Data/Managed/NIP.dll"
RUNTIME = (EXE, DLL, "UnityPlayer.dll", "UnityCrashHandler64.exe", "Nowhere_Data/data.unity3d")
LOG_ERROR = re.compile(
    r"(?i)exception:|^.*(?:fatal error|assertion failed|collisionmeshdata|crash!!!|shader error|"
    r"couldn't be created|the referenced script .*missing|stack overflow|out of memory)|"
    r"^\s*(?:\[error\]|error\b|failed to\b|assert\b|unhandled exception|segmentation fault)"
)
VIEWS = {"wheel", "chart", "chart-night", "controls", "gear", "finder", "overlook"}
VIEWS.update(f"{t}{n}" for t in ("rise", "road") for n in range(8))
VIEWS.update(f"mark{n}" for n in range(4, 8))
FIELD = {"panels", "boot", "night", "nightgps", "interior", "reach-scale", "reach-beam", "reach-brake"}
FIELD.update(f"{t}{n}" for t in ("observation", "card") for n in range(4))
FIELD.update(f"{t}{n}" for t in ("seat", "gps") for n in (33, 52, 69))


def text(path):
    data = path.read_bytes()
    return data.decode("utf-16" if data.startswith((b"\xff\xfe", b"\xfe\xff")) else "utf-8-sig")


def load(path):
    def invalid(value):
        raise ValueError(f"non-finite number {value} in {path.name}")
    return json.loads(text(path), parse_constant=invalid)


def sha(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def epoch(value):
    stamp = datetime.fromisoformat(value)
    if not stamp.tzinfo:
        raise ValueError("timestamp has no UTC offset")
    return stamp.timestamp()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def check(result, topic, test):
    try:
        return test()
    except (OSError, ValueError, KeyError, TypeError, IndexError, AttributeError, EOFError,
            struct.error, wave.Error, csv.Error, SyntaxError, OverflowError, Image.DecompressionBombError) as exc:
        result["errors"].append(f"{topic}: {exc}")
        return None


def payload(folder):
    hashes = {}
    for path in sorted(folder.rglob("*")):
        rel = path.relative_to(folder)
        if not path.is_file() or rel.parts[0].endswith("_DoNotShip") or path.suffix.lower() == ".zip":
            continue
        require(path.resolve().is_relative_to(folder.resolve()), f"external file {rel}")
        hashes[rel.as_posix()] = sha(path)
    for item in RUNTIME:
        require(item in hashes, f"missing {item} in {folder.name}")
    with (folder / EXE).open("rb") as f:
        require(f.read(2) == b"MZ", "invalid Windows image")
        f.seek(60)
        f.seek(struct.unpack("<I", f.read(4))[0])
        require(f.read(6) == b"PE\0\0\x64\x86", "executable is not x64")
    return hashes


def previous(report):
    baseline = load(BASE / "start/protected.json")
    expected = {f"Builds/{phase}{part}" for phase in ("Latest/", "Test/", "Test/Phase1/", "Test/Phase2/Breakwater/","Test/Phase3/Headland/","Test/Phase4/Watershed/") for part in (EXE, DLL)}
    expected.update(["Builds/Test/Phase4/Alder-Test-x64.zip","Builds/Test/Phase3/Rime-Test-x64.zip", "Builds/Test/Nowhere-Phase0-Windows-x64.zip", "Builds/Test/Phase1/Silver-Inlet-Windows-x64.zip",
                     "Builds/Test/Phase2/Soundings-Windows-x64.zip", "Builds/Latest/Soundings-Windows-x64.zip"])
    prior = report["protected"] = {}
    for item in sorted(expected):
        digest = check(report, item, lambda: sha(ROOT / item))
        prior[item] = dict(before=baseline[item], current=digest)
        require(digest == baseline[item], "Changed protected artifact " + item)
    require(prior.keys() == expected, "baseline missing " + str(expected - prior.keys()))


def logs(folder, record, spec):
    runner = text(folder / "runner.log").strip()
    match = re.fullmatch(r"(\S+) Complete\s+(.+)", runner)
    require(match and Path(match[2]) == folder, "incomplete scenario or wrong output directory")
    record["completeUTC"] = match[1]
    duration = re.fullmatch(r"Exit 0 after ([\d.,]+) s", text(folder / "process.log").strip())
    require(duration, "missing clean process exit")
    record["seconds"] = float(duration[1].replace(",", "."))
    require(0 <= epoch(match[1]) - epoch(spec["startUTC"]) <= record["seconds"] + 1, "invalid completion timestamp")
    require(not (folder / "runner-errors.txt").exists(), "runner-errors.txt present")


def player_log(folder, record, spec):
    log = text(folder / "player.log")
    errors = [line[:180] for line in log.splitlines() if LOG_ERROR.search(line)]
    if errors:
        record["logErrors"] = dict(count=len(errors), first=errors[0], last=errors[-1])
    require(not errors, f"{len(errors)} errors, first {errors[:1]}")
    require("Input System module state changed to: Shutdown." in log, "missing shutdown record")
    require((BIN / spec["build"] / "Nowhere_Data").as_posix().lower() in log.replace("\\", "/").lower(),
            "player log from another runtime")


def assertions(folder, record, trial):
    rows = text(folder / "checks.tsv").splitlines()
    record["assertions"] = len(rows)
    invalid = [line for line in rows if not re.fullmatch(r"PASS\t\S.*", line)]
    require(not invalid, f"invalid or failed checks {invalid[:5]}")
    labels = {r.split("\t", 1)[1] for r in rows}
    need = {"journey starts ready with full tank", "shoulder contact", "no player errors"}
    if trial in ("survey", "views"):
        need.update(f"road {i} contact" for i in range(8))
        need.add("export from shore")
    elif trial == "field":
        need.update(("no hidden sites displayed", "all four survive eviction", "journey photo metadata",
                     "new journey resets discoveries, condition and identity", "export reopened in new journey"))
        keys = "door lights wipers lock manual ignition radio gear brake locker beam horn scale north places"
        need.update(f"aimed timed contact {key} {seat}" for seat in (33, 52, 69) for key in keys.split())
    elif trial == "restart":
        need.update(("print restored on restart", "metadata across restart", "locations hidden in new journey"))
    require(rows and rows[-1] == "PASS\tno player errors", "missing terminal assertion")
    require(need <= labels, f"missing assertions {sorted(need - labels)}")
    return labels


def meta(m, fingerprint, spec, start=None):
    require(m["build"] == fingerprint and m["scene"] == 10, "build or scene mismatch")
    require(m["seed"] == spec["seed"] and m["scenario"] == spec["trial"], "seed or scenario mismatch")
    require((m["width"], m["height"]) == (spec["width"], spec["height"]), "wrong display resolution")
    require(re.fullmatch(r"[0-9a-f]{32}", m["journey"]), "missing journey identity")
    if start:
        require(m["generator"] == start["generator"] and m["journey"] == start["journey"], "journey or generator changed")
        require(m["frame"] > start["frame"], "stale frame")
    for field in ("generator", "region", "biome", "weather", "surface", "preset", "scaling", "mode"):
        require(m[field], f"empty {field}")
    for vector in ("camera", "angles", "player", "car"):
        require(all(math.isfinite(m[vector][k]) for k in "xyz"), f"invalid {vector}")
    require(0 <= m["hour"] <= 24 and 0 < m["fov"] < 180 and math.isfinite(m["temp"]), "invalid clock, FOV or temperature")


def capture(p, result, fingerprint, spec, start, seen, copied):
    side = p.with_suffix(".json")
    m = load(side)
    result.update(sha256=sha(p), metadataSha256=sha(side), journey=m["journey"], frame=m["frame"],
                  seed=m["seed"], build=m["build"], scenario=m["scenario"])
    if copied:
        require(m["journey"] != start["journey"], "old print has new journey ID")
        meta(m, fingerprint, dict(seed=m["seed"], trial=m["scenario"], width=m["width"], height=m["height"]))
    else:
        meta(m, fingerprint, spec, start)
        for f in (p, side):
            require(epoch(spec["startUTC"]) <= f.stat().st_mtime <= epoch(result["completeUTC"]) + .1,
                    f"timestamp outside launch interval {f.name}")
        require(m["frame"] not in seen, f"reused frame {m['frame']}")
        seen.add(m["frame"])
    if p.parent.name == "prints":
        require(m["tool"] == "camera" and p.stem.endswith("-" + m["journey"][:8]), "wrong print identity")
        require(m["focusMetres"] > 0 and math.isfinite(m["exposureEV"]), "missing camera settings")
    with Image.open(p) as image:
        require(image.format == "PNG" and image.size == (m["width"], m["height"]), "PNG size or format mismatch")
        image.verify()
    with Image.open(p) as image:
        rgb = image.convert("RGB")
        result.update(width=rgb.width, height=rgb.height, pixels=hashlib.sha256(rgb.tobytes()).hexdigest())
        stats = ImageStat.Stat(rgb.convert("L"))
        low, high = stats.extrema[0]
        result.update(luma=[low, high], deviation=round(stats.stddev[0], 3))
        require(high >= 4 and high - low >= 3 and stats.stddev[0] >= 1, "black or near-uniform image")


def drive(folder, info, fingerprint, spec, start, checks):
    a, b = (load(folder / f"{label}.json") for label in ("initial", "arrival"))
    for m in (a, b):
        meta(m, fingerprint, spec, start)
        require(m["scaling"] == ("upscaled" if spec["scaled"] else "native"), "scale mismatch")
        require(m["collision"] and not m["crashed"] and not m["fault"], "unexpected player state")
    require(any(c.startswith("arrived without rescue or crash") for c in checks), "missing arrival check")
    n = 0
    with (folder / "frames.csv").open(encoding="utf-8-sig", newline="") as f:
        reader = csv.DictReader(f, strict=True)
        for row in reader:
            require(None not in row and None not in row.values(), f"incomplete data at sample {n}")
            require(int(row["frame"]) == n and 0 < float(row["ms"]) < math.inf, f"bad sample {n}")
            require(0 <= int(row["contacts"]) <= 4 and 0 < int(row["chunks"]) <= 100, f"contacts or tiles at {n}")
            n += 1
    info["frames"] = n
    require(0 < n <= b["frame"] - a["frame"], "frame count disagrees with player")
    require((folder / "tiles.csv").stat().st_size > 128, "missing streaming trace")


def run(folder, record, fingerprint, hashes, selected):
    spec = load(folder / "scenario.json")
    trial = spec["trial"]
    require(trial in "garage winter alder nostalgia footing ramble squall listenbank wear repeat stride passage contact survey4 repair park survey views fault video brake restart field cross sound upload passes backroads loop reverse depth body glass ab soak sky wild listen film".split(),
            "unknown trial")
    record.update(trial=trial, seed=spec["seed"], player=spec["build"], startUTC=spec["startUTC"])
    require(spec["build"] in selected, "scenario names a different player")
    runtime = BIN / spec["build"]
    def binaries():
        rows = load(folder / "hashes.json")
        measured = {Path(row["Path"]).relative_to(runtime).as_posix(): row["Hash"].lower() for row in rows}
        require(len(rows) == 2 and measured == {k: hashes[k] for k in (EXE, DLL)}, "player SHA256 mismatch")

    check(record, "binary", binaries)
    check(record, "player", lambda: player_log(folder, record, spec))
    check(record, "runner", lambda: logs(folder, record, spec))
    passed = check(record, "checks", lambda: assertions(folder, record, trial)) or set()
    start = load(folder / "startup.json")
    record["journey"] = start["journey"]
    check(record, "startup", lambda: meta(start, fingerprint, spec))
    require("completeUTC" in record and "seconds" in record, "missing run interval")
    for name in ("checks.tsv", "startup.json", "player.log", "runner.log", "process.log", "tiles.csv", "live-mix.wav"):
        p = folder / name
        require(epoch(spec["startUTC"]) <= p.stat().st_mtime <= epoch(spec["startUTC"]) + record["seconds"] + 1,
                "timestamp outside launch interval " + name)
    with wave.open(str(folder / "live-mix.wav"), "rb") as audio:
        require(audio.getnframes() > 0 and audio.getsampwidth() == 2 and audio.getnchannels()==2, "empty or invalid audio")
        record["audioSeconds"] = audio.getnframes() / audio.getframerate()

    expected = set()
    if trial in ("survey", "views"):
        expected = VIEWS
        if trial == "survey":
            for name in ("roads.csv", "civil.csv"):
                require((folder / name).stat().st_size > 128, "missing " + name)
        if (folder / "precision.csv").exists() or selected[0] != selected[1]:
            with (folder / "precision.csv").open(encoding="utf-8-sig") as f:
                origins = list(csv.DictReader(f))
                require(len(origins) == 5 and all(int(row["seed"]) == spec["seed"] and
                        float(row["localMaxMetres"]) < .001 for row in origins), "region precision evidence")
        with (folder / f"network-{spec['seed']}.csv").open(encoding="utf-8-sig") as f:
            roads = {(int(r["seed"]), int(r["road"])) for r in csv.DictReader(f)}
            require(roads == {(spec["seed"], i) for i in range(8)}, "wrong network seed or roads")
    elif trial == "field":
        expected = FIELD
        if "lodge switch visible from inside" in passed or selected[0] != selected[1]:
            expected = FIELD | {"lamp"}
            require("lodge lighting retained after unload" in passed, "missing lodge assertion")
    elif trial == "brake":
        expected = {"straight", "reversal"}
        for label in ("high speed across sector boundary", "abrupt reverse and return"):
            require(any(t.startswith(label) for t in passed), "missing " + label)
    elif trial in ("fault", "video"):
        expected = {"fault", "restored", "clear"}
        require({"isolated deck interruption detected", "deck restored", "corrected crossing under power",
                 "open water interruption has no support", "open water support restored"} <= passed and
                any(c.startswith("support beneath disabled road ") for c in passed),
                "missing fault/recovery check")
        sequence = [load(folder / f"{label}.json") for label in ("fault", "restored", "clear")]
        require([m["fault"] for m in sequence] == [True, False, False], "invalid fault flag sequence")
        require(sequence[0]["frame"] < sequence[1]["frame"] < sequence[2]["frame"], "invalid fault frame order")
    elif trial == "park":
        expected = {"verge"}
        require(start["handbrake"] and "parking grip released" in passed and "move off" in passed and
                any(c.startswith("rest on verge ") for c in passed), "parked departure checks")
    elif trial in ("depth", "body"):
        expected = set("boots stride prints return ruts".split())
        if trial=='body':expected.update(('camera','can','wrench'))
        require({"both feet visible", "surface dries and impressions weather away",
                 "unloaded water and boot state retained"} <= passed, "missing trail evidence")
        require(any(c.startswith("deformed bank republished ") for c in passed), "missing vertex displacement")
    elif trial == "glass":
        expected = set("coarse-ice fine-ice coarse-clear fine-clear snowcoat shed wash beads".split())
        require("warm rinse" in passed and any(c.startswith("cold shedding at ") for c in passed), "missing shedding evidence")
    elif trial == "sky":
        expected = set("aurora meteor rainbow halo lenticular forecast".split())
        require("optics recorded on exported print" in passed, "missing automatic forecast")
    elif trial == "wild":
        expected = set("herd deer hare gull drive-away walk-away".split())
        require("grazing at rest" in passed and (folder / "wildlife.csv").is_file(), "missing behaviour comparison")
    elif trial in ("soak", "ab"):
        expected = set("local routed near layered".split())
        if trial == "ab":
            expected.update(("estuary-off", "estuary-on", "source", "wade", "ford"))
            require("recovery from deep water" in passed and (folder / "tide.csv").is_file(), "missing water checks")
        require((folder / "hydro.csv").is_file() and (folder / "canopy.csv").is_file(), "missing model checks")
    elif trial in ("listen", "film"):
        with (folder / "cue.csv").open(encoding="utf-8-sig") as f:
            cues = list(csv.DictReader(f))
        require([c["chapter"] for c in cues] == ["walk","snow","ice","rain","roe","bridge","falls"] +
                (["sand","surf"] if trial=="listen" else []) + ["lights"], "wrong chapters")
        require(any(c.startswith("completed chapters ") for c in passed), "missing reel end")
        if trial == "film":
            require(len(list((folder / "motion").glob("*.jpg"))) == 780, "missing frames")
    elif trial=="garage":
        expected=set("wheel fascia chase nose tail profile frontaxle rack detail open boot step low low-rear rain rain-rear night night-rear snow snow-rear".split())
        require({"hinge bonnet","hinge door","hinge passenger","hinge boot","parked environment probe","pressed shell present","tied load present","automotive material maps"}<=passed,"garage")
        require((folder/"vehicle.tsv").stat().st_size>1024,"no materials")
    elif trial=="winter":
        expected={"dry","basin","mountain","return","edge"}
        require({"same population after eviction","same population in snowfall basin","no cactus slots basin","no cactus slots mountain","no cactus slots return"}<=passed,"succulent regression")
        observations=list(csv.DictReader((folder/"boundary.csv").open()))
        require(len(observations)==333 and all(x['expected']==x['material'] for x in observations),"crossing mismatch")
    elif trial == "survey4":
        expected={w+'-'+v for w in ('day','low','rain','fog','snow','night') for v in ('cab','chase','eye','ground')}
        require("scanned material set" in passed, "missing maps")
    elif trial=='wear':
        expected=set("untouched first repeat wet snow thaw dried".split())
        require(len(list(csv.DictReader((folder/'wear.csv').open())))==580,"missing soil trace")
    elif trial in ("passage","stride","contact","repair","listenbank","ramble","squall","footing","nostalgia"):
        if trial=='footing':expected={'incline'}
        if trial=='repair':
            expected={'probe'}
            require("supporting road visible" in passed,"deck invisible")
        if trial not in ('passage','listenbank','squall','nostalgia'):
            contacts=list(csv.DictReader((folder/'contacts.csv').open()))
            require(contacts and all(r["status"]=="ok" for r in contacts),"bad contact log")
            if trial=='contact':
                require(len(contacts)==66 and len(set(r['surface'] for r in contacts))==11,"contact library")
            if trial=='stride':
                require({'timber','mud','gravel'}<={r['surface'] for r in contacts},"cross-surface walk")
        if trial in ('passage','stride','listenbank','ramble','squall','footing','nostalgia'):
            sync=list(csv.DictReader((folder/'sync.csv').open()))
            require(len(sync)==len(list((folder/'motion').glob("*.jpg")))>18*{'stride':42,'nostalgia':42,'footing':22,'ramble':72,'squall':72,'listenbank':17,'passage':32}[trial],"real-time frame series")
    elif trial != "restart":
        expected = {"arrival"}
        check(record, "drive", lambda: drive(folder, record, fingerprint, spec, start, passed))

    seen = set()
    pngs = sorted(folder.glob("*.png"))
    prints = sorted((folder / "prints").glob("*.png"))
    if trial in ("field", "survey", "views", "restart", "sky", "loop") and not prints:
        record["errors"].append("missing print")
    if missing := expected - {p.stem for p in pngs}:
        record["errors"].append("missing captures " + str(sorted(missing)))
    images = record["captures"] = {}
    for p in pngs + prints:
        copied = trial == "restart" and p in prints
        label = p.relative_to(folder).as_posix()
        entry = images[label] = dict(completeUTC=record["completeUTC"], copied=copied)
        check(record, label, lambda: capture(p, entry, fingerprint, spec, start, seen, copied))
        entry.pop("completeUTC")
    for metadata in (folder / "prints").glob("*.json"):
        require(metadata.with_suffix(".png").is_file(), "orphan print metadata " + metadata.name)
    record["hashes"] = {p.name: sha(p) for p in sorted(folder.iterdir())
                        if p.suffix in (".json", ".log", ".csv", ".tsv", ".wav", ".ndjson")}


def compare(runs):
    prints = {}
    copies = []
    unique = {}
    journeys = {}
    for name, result in runs.items():
        def error(message):
            result["errors"].append(message)
        if "journey" in result:
            token = result["journey"]
            if token in journeys:
                error("journey reused from " + journeys[token])
            journeys[token] = name
        for label, shot in result.get("captures", {}).items():
            if "pixels" not in shot:
                continue
            if label.startswith("prints/"):
                ident = (label, shot["sha256"], shot["metadataSha256"])
                if shot["copied"]:
                    copies.append((result, ident))
                    continue
                prints[ident] = name
            if shot["pixels"] in unique:
                error(label + " duplicates RGB pixels of " + unique[shot["pixels"]])
            unique[shot["pixels"]] = name + "/" + label
    for result, ident in copies:
        if ident in prints and epoch(runs[prints[ident]]["completeUTC"]) < epoch(result["startUTC"]):
            result.setdefault("restoredFrom", []).append(prints[ident])
        else:
            result["errors"].append("No matching earlier PNG and JSON among supplied runs for " + ident[0])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output")
    parser.add_argument("build")
    parser.add_argument("extracted")
    parser.add_argument("runs", nargs="+")
    args = parser.parse_args()
    selected = (args.build, args.extracted)
    for base, names in ((BASE, (args.output, args.build, *args.runs)), (BIN, selected)):
        for name in names:
            if not re.fullmatch(r"[A-Za-z0-9_-]+", name) or (base / name).resolve().parent != base.resolve():
                parser.error("Use folder names inside the requested Phase 4.1 roots")
    output = BASE / args.output
    if (output.exists() or len(set(args.runs)) != len(args.runs) or args.output in (*selected, *args.runs)):
        parser.error("Choose a fresh output and distinct input runs")
    output.mkdir()
    report = dict(utc=datetime.now(timezone.utc).isoformat(), build=args.build, extracted=args.extracted,
                  distinctExtraction=args.build != args.extracted, errors=[], runs={})
    check(report, "older deliveries", lambda: previous(report))
    hashes = check(report, "source", lambda: payload(BIN / args.build)) or {}
    tested = check(report, "extraction", lambda: payload(BIN / args.extracted)) or {}
    report["sha256"] = hashes
    mismatch = [k for k in hashes.keys() | tested.keys() if hashes.get(k) != tested.get(k)]
    if mismatch:
        report["errors"].append("runtime differences " + str(sorted(mismatch)))
    fingerprint = check(report, "source fingerprint", lambda: text(BASE / args.build / "fingerprint.txt").strip())
    if not re.fullmatch(r"[0-9a-f]{64}", fingerprint or ""):
        report["errors"].append("invalid source fingerprint")
    report["fingerprint"] = fingerprint
    for name in args.runs:
        record = report["runs"][name] = dict(errors=[])
        check(record, name, lambda: run(BASE / name, record, fingerprint, hashes, selected))
    check(report, "cross-run", lambda: compare(report["runs"]))
    if report["distinctExtraction"]:
        if not any(r.get("player") == args.build for r in report["runs"].values()):
            report["errors"].append("no execution of source build")
        if "NOTICES.txt" not in hashes:report["errors"].append("missing notices")
        if "START.txt" not in hashes:
            report["errors"].append("missing START.txt")
        if not any(r.get("player") == args.extracted for r in report["runs"].values()):
            report["errors"].append("no execution of the extracted player")
    report["result"] = "FAIL" if report["errors"] or any(r["errors"] for r in report["runs"].values()) else "PASS"
    (output / "validation.json").write_text(json.dumps(report, indent=2, allow_nan=False) + "\n", encoding="utf-8")
    for name, runResult in report["runs"].items():
        print(name, runResult.get("assertions", 0), "checks,", len(runResult.get("captures", {})), "images", *runResult["errors"])
    print(report["result"], len(hashes), "runtime files,", len(report.get("protected", {})), "protected artifacts", *report["errors"])
    return int(report["result"] != "PASS")


if __name__ == "__main__":
    raise SystemExit(main())
