"""Compare raw DepthTrial, TideStudy and WildlifeStudy samples. Requires Pillow."""
import argparse
import csv
import json
import math
import re
from statistics import fmean

from PIL import Image, ImageChops, ImageStat

from analyze import distribution, folder, read


def require(condition, message):
    if not condition:
        raise ValueError(message)


def pair(path, fields, count, methods=("False", "True"), stride=1):
    """Require sequential paired blocks including both endpoints. Canopy has no header."""
    names = fields.split()
    with path.open(encoding="utf-8-sig", newline="") as stream:
        reader = csv.reader(stream, strict=True)
        if names[1] != "frames":
            require(next(reader, None) == names, f"{path.name} incorrect header")
        blocks = []
        for method in methods:
            block = {name: [] for name in names[1:]}
            for i in range(count):
                row = next(reader, [])
                where = f"{path.name} {method} sample {i}"
                require(len(row) == len(names) and row[0] == method, f"{where} missing or malformed")
                for name, value in zip(names[1:], row[1:]):
                    cast = int if name in ("frame", "frames", "step", "marks", "animals", "grazing",
                                           "flight", "calls", "foam", "glints") else float
                    x = cast(value)
                    require(math.isfinite(x) and x >= 0, f"{where} invalid {name}")
                    block[name].append(x)
                index = 240 if names[1] == "frames" else i * stride
                require(block[names[1]][-1] == index, f"{where} incorrect index or frame count")
                if "seconds" in block:
                    elapsed = (index + 1) * (.5 if names[1] == "step" else 1 / 120)
                    require(abs(block["seconds"][-1] - elapsed) <= .000006, f"{where} clock mismatch")
            blocks.append(block)
        require(next(reader, None) is None, f"{path.name} extra samples")
    return blocks


def table(title, columns, rows):
    return [f"### {title}", "", f"| {columns} |", "|" + "---|" * (columns.count("|") + 1),
            *["| " + " | ".join(map(str, row)) + " |" for row in rows], ""]


def timings(name, labels, groups, key, measures, extra):
    rows, means = [], []
    for label, group in zip(labels, groups):
        stats = distribution(group[key])
        means.append(stats["mean"])
        rows.append([label, stats["n"], *(f"{stats[k]:.5f}" for k in ("mean", "p95", "peak")), *extra(group)])
    delta = f"{means[1]-means[0]:+.5f} ms"
    if means[0]:
        delta += f" ({(means[1]/means[0]-1)*100:+.1f}%)"
    return table(name, f"Mode | Samples | Mean ms | p95 | Peak | {measures}", rows) + [
        f"Mean change from {labels[0]} to {labels[1]} was {delta}.", ""]


def catchments(run, trial):
    steps = 43200 if trial == "soak" else 1200
    groups = pair(run/"hydro.csv", "method step seconds ms snow wet mud runoff filling marks rss",
                  steps // 10, stride=10)
    for g in groups:
        require(all(max(g[k]) <= 1 for k in ("snow", "wet", "mud")) and max(g["filling"]) <= 3600,
                "hydro.csv out-of-bounds catchment")
        require(min(g["rss"]) > 0, "hydro.csv missing working set")
    lines = timings(f"[Catchments](../{run.name}/hydro.csv)", ["local", "routed"], groups, "ms",
                    "Peak snow / wet / mud / runoff | Mean / peak filling | Peak marks | RSS start / peak / last MiB",
                    lambda g: [" / ".join(f"{max(g[k]):.4f}" for k in ("snow", "wet", "mud", "runoff")),
                               f"{fmean(g['filling']):.2f} / {max(g['filling']):.2f}", max(g["marks"]),
                               f"{g['rss'][0]:.2f} / {max(g['rss']):.2f} / {g['rss'][-1]:.2f}"])
    delta = fmean(groups[1]["filling"]) - fmean(groups[0]["filling"])
    lines += [f"Mean filling changed by {delta:+.2f} across 3,600 cells. Filling sums normalized water values. "
              "Snow, wetness, mud and outgoing flux sample only the vehicle cell.", "",
              f"Each method ran {steps:,} half-second steps ({steps//600} freeze/thaw cycles). Every tenth step "
              f"was logged through {groups[0]['seconds'][-1]:,.1f} simulated seconds. The timings exclude unsampled steps. "
              "RSS covers the entire process. Both blocks share that process and its trail history.", ""]
    a, b = pair(run/"canopy.csv", "method frames ms", 1)
    first, second = a["ms"][0], b["ms"][0]
    require(min(first, second) > 0, "canopy.csv nonpositive wall time")
    lines += table(f"[Canopy](../{run.name}/canopy.csv)", "Near ms/frame | Layered ms/frame | Change ms | Change %",
                   [[f"{first:.4f}", f"{second:.4f}", f"{second-first:+.4f}", f"{100*(second/first-1):+.1f}%"]])
    return lines + ["Each value averages elapsed wall time over 240 frames after 45 settling frames. "
                    "This includes the full scene. Two aggregate readings cannot establish tail latency.", ""]


def tide(run):
    groups = pair(run/"tide.csv", "detail frame waterMs foam glints", 240)
    for k in ("foam", "glints"):
        require(max(groups[0][k]) == 0 and groups[1][k][-1] > 0, f"tide.csv inconsistent {k}")
    return timings(f"[Estuary](../{run.name}/tide.csv)", ["off", "on"], groups, "waterMs",
                   "Foam range | Glint range",
                   lambda g: [f"{min(g[k])}–{max(g[k])}" for k in ("foam", "glints")]) + [
        "The water timer covers CPU work during two simulated seconds per block after 44 settling frames. "
        "The harness records zero counts while disabled. These timings cannot isolate GPU cost.", ""]


def wildlife(run):
    labels = ("fixed", "full")
    groups = pair(run/"wildlife.csv", "method frame seconds animals grazing flight calls wildlifeMs", 240, labels)
    for g in groups:
        require(all(graze + flight <= pop for graze, flight, pop in zip(g["grazing"], g["flight"], g["animals"])),
                "wildlife.csv inconsistent population")
        require(g["animals"][-1] >= 12 and g["grazing"][-1] >= 1 and g["calls"][-1] > 0
                and g["calls"] == sorted(g["calls"]), "wildlife.csv inconsistent schedule or calls")
    return timings(f"[Wildlife](../{run.name}/wildlife.csv)", labels, groups, "wildlifeMs",
                   "Animals | Grazing | Fleeing | Calls",
                   lambda g: [*(f"{min(g[k])}–{max(g[k])}" for k in ("animals", "grazing", "flight")),
                              g["calls"][-1]]) + [
        "Fixed uses distance-based intervals. Full updates every frame. Counts show ranges and calls show totals "
        "over two simulated seconds per block. Approach and flight checks run separately.", ""]


def capture(run, spec, name):
    meta = json.loads(read(run/f"{name}.json"))
    require(meta["scenario"] == spec["trial"] and all(meta[k] == spec[k] for k in ("seed", "width", "height")),
            f"{name} sidecar differs from scenario")
    with Image.open(run/f"{name}.png") as image:
        require(image.format == "PNG" and image.size == (meta["width"], meta["height"]), f"{name} invalid PNG")
        return meta, image.convert("RGB")


def images(run, spec):
    pairs = [("local", "routed"), ("near", "layered")]
    if spec["trial"] == "ab":
        pairs.append(("estuary-off", "estuary-on"))
    rows = []
    for a, b in pairs:
        left, x = capture(run, spec, a)
        right, y = capture(run, spec, b)
        require(all(left[k] == right[k] for k in ("build", "journey", "preset", "scaling", "weather"))
                and left["frame"] < right["frame"], f"{a}/{b} inconsistent capture metadata")
        distance = math.dist(*[[s["camera"][k] for k in "xyz"] for s in (left, right)])
        angle = max(abs((left["angles"][k] - right["angles"][k] + 180) % 360 - 180) for k in "xyz")
        require(distance <= .01 and angle <= .1 and abs(left["fov"] - right["fov"]) <= .01,
                f"{a}/{b} inconsistent pose or field of view")
        diff = ImageChops.difference(x, y)
        red, green, blue = diff.split()
        hist = ImageChops.lighter(ImageChops.lighter(red, green), blue).histogram()
        rows.append([f"[{a}](../{run.name}/{a}.png) → [{b}](../{run.name}/{b}.png)",
                     f"{left['hour']:.4f} → {right['hour']:.4f}", f"{fmean(ImageStat.Stat(diff).mean):.4f}",
                     f"{100*sum(hist[8:])/sum(hist):.3f}%", f"{100*sum(hist[32:])/sum(hist):.3f}%"])
    return table("Capture differences", "Pair | Game hour | Mean absolute RGB | ≥8 | ≥32", rows) + [
        "Full-frame differences use 8-bit RGB codes. Percentages count pixels with any channel changing by at least "
        "the stated amount. Position agrees within 1 cm, rotation within 0.1° and field of view within 0.01°. "
        "The catchment images follow 47 extra rainy steps. Pairs are sequential, so time, motion, lighting and "
        "temporal rendering can contribute. Pixel changes alone cannot establish realism or isolate the feature.", ""]


def report(run):
    spec = json.loads(read(run/"scenario.json"))
    trial = spec["trial"]
    require(trial in ("ab", "soak", "wild"), f"unsupported trial {trial}")
    checks = read(run/"checks.tsv").splitlines()
    failures = [line for line in checks if not line.startswith("PASS\t")]
    require(not failures, "failed checks " + ", ".join(failures))
    require(re.fullmatch(r"Exit 0 after [\d.,]+ s", read(run/"process.log").strip()), "unsuccessful exit")
    expected = ["no player errors"]
    if trial == "wild":
        expected += ["wildlife scheduling fixed", "wildlife scheduling full", "deer reacts to walker",
                     "distance covered in flight", "deer reacts to driving"]
        lines = wildlife(run)
    else:
        expected += ["bounded catchments False", "bounded catchments True"]
        lines = catchments(run, trial)
        if trial == "ab":
            expected += ["plunge pool and shoreline", "walkable strip", "walking in shallows"]
            lines += tide(run)
        lines += images(run, spec)
    for label in expected:
        require(any(line.startswith("PASS\t"+label) for line in checks), f"missing check {label}")
    return [f"[{spec['build']}](../{run.name}/hashes.json) · {trial} · seed {spec['seed']} · "
            f"{spec['width']} × {spec['height']} · [{len(checks)} checks passed](../{run.name}/checks.tsv)", "",
            *lines, *(f"- {line[5:]}" for line in checks if line.startswith(("PASS\twalking in", "PASS\tdeer reacts"))), ""]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=folder)
    parser.add_argument("runs", nargs="+", type=folder)
    args = parser.parse_args()
    if args.output.exists() or args.output in args.runs or len(set(args.runs)) != len(args.runs):
        parser.error("Provide a fresh output and distinct input run names under evidence/phase3")
    lines = ["# Environmental comparisons", "",
             "Runs are independent. Each comparison has a fixed order and one block per mode. "
             "The p95 column uses nearest rank. Time deltas describe these samples only.", ""]
    failed = False
    for run in args.runs:
        lines.extend([f"## [{run.name}](../{run.name}/scenario.json)", ""])
        try:
            lines.extend(report(run))
            print(run.name, "VALID")
        except (ValueError, KeyError, OSError, TypeError, OverflowError, csv.Error) as exc:
            failed = True
            lines.extend([f"**INVALID** {exc}", ""])
            print(run.name, "INVALID", exc)
    args.output.mkdir()
    (args.output/"table.md").write_text("\n".join(lines), encoding="utf-8")
    return int(failed)


if __name__ == "__main__":
    raise SystemExit(main())
