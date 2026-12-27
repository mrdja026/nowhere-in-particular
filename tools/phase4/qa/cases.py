"""Cross-check completed Unity Test Runner XML against the Phase 3 player source."""
from collections import Counter
import json
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET


ROOT = Path(__file__).resolve().parents[3]/"evidence"


def results(path):
    root = ET.parse(path).getroot()
    cases = list(root.iter("test-case"))
    if not cases or len(cases) != int(root.get("total", "-1")):
        raise ValueError(f"{path} incomplete")
    names = Counter(case.attrib["fullname"] for case in cases)
    if max(names.values()) > 1:
        raise ValueError(f"{path} duplicate test names")
    return {case.attrib["fullname"]: case.attrib["result"] for case in cases}


def compare(name, mode):
    phase3 = results(ROOT/"phase3"/"Headland"/f"{mode}.xml")
    actual = results(ROOT/"phase4"/name/f"{mode}.xml")
    missing = sorted(phase3.keys() - actual.keys())
    failed = [k for k,v in actual.items() if v != "Passed"]
    added = sorted(actual.keys() - phase3.keys())
    return dict(mode=mode, priorCount=len(phase3), missing=missing,
                added=added, failed=failed, cases=actual)


if __name__ == "__main__":
    _, build, destination = sys.argv
    if not re.fullmatch("[a-zA-Z0-9_-]+",build) or not re.fullmatch("qa[a-zA-Z0-9_-]+",destination):
        raise ValueError("Supply a test folder and a fresh qa* folder")
    verdicts = [compare(build, mode) for mode in ("EditMode","PlayMode")]
    folder = ROOT/"phase4"/destination
    folder.mkdir()
    with (folder/"cases.json").open("x",encoding="utf-8") as f:
        json.dump(dict(build=build, reports=verdicts), f, indent=2)
    for v in verdicts:
        print(v["mode"],len(v["cases"]), "added",len(v["added"]),"missing",v["missing"],"failed",v["failed"])
    sys.exit(int(any(v["missing"] or v["failed"] for v in verdicts)))
