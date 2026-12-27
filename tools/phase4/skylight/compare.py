"""Read saved player sidecars. These snapshots do not replace a frame trace."""
import csv
import json
import statistics
import sys
from pathlib import Path

data = Path(__file__).resolve().parents[3] / "evidence" / "phase4"
for name in sys.argv[1:]:
    directory = data / name
    plates = [json.loads(p.read_text(encoding="utf-8-sig")) for p in directory.glob("*.json")
              if p.with_suffix(".png").is_file()]
    print(name, len(plates), "plates")
    for field in ("frameMs", "cpuMs", "gpuMs"):
        valid = [p[field] for p in plates if p.get(field, 0) > 0]
        if valid:
            print(field, len(valid), "median", round(statistics.median(valid), 4))
    tide = directory / "tide.csv"
    if tide.exists():
        with tide.open(encoding="utf-8-sig") as stream:
            rows = list(csv.DictReader(stream))
        for enabled in ("False", "True"):
            times = [float(r["waterMs"]) for r in rows if r["detail"] == enabled]
            print("detail", enabled, len(times), "mean", round(statistics.mean(times), 5),
                  "median", round(statistics.median(times), 5), "peak", max(times))
