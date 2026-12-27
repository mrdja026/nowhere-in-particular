"""Write a portable Phase 4.1 test archive and check a fresh extraction, once."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import argparse, json, re
from validate import ROOT, BIN, BASE, payload, sha

def local_name(value):
    if not re.fullmatch("[a-zA-Z0-9_-]+", value):
        raise argparse.ArgumentTypeError(value)
    return value

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("build", type=local_name)
parser.add_argument("archive", type=local_name)
parser.add_argument("extraction", type=local_name)
args = parser.parse_args()
source = BIN / args.build
out = BIN / (args.archive + ".zip")
proof = BASE / args.archive
copy = BIN / args.extraction
for f in (out, proof, source, copy):
    if f.is_symlink() or f.resolve().parent != f.parent.resolve():
        raise RuntimeError(f"Unexpected path {f}")
for f in (out, proof, copy, source / "NOTICES.txt", source / "START.txt"):
    if f.exists():
        raise FileExistsError(f)
inventory = payload(source)
proof.mkdir()
with (source / "START.txt").open("xb") as f:
    f.write(Path(__file__).with_name("START.txt").read_bytes())
inventory["START.txt"] = sha(source / "START.txt")
notes = ["Nowhere in Particular / Phase 4.1 Test / Third-party content",
         "CC0 1.0 dedication https://creativecommons.org/publicdomain/zero/1.0/",
         "Rocky Terrain by Amal Kumar, Poly Haven, CC0 1.0 https://polyhaven.com/a/rocky_terrain"]
here=Path(__file__).parent.parent/'phase4'
for p in [here/"Timber.txt", *(here/k/"NOTICE.txt" for k in ("cutbank","silva","coach","foley","field"))]:
    notes.append(p.read_text(encoding="utf-8-sig").strip())
notes.append("Additional engine recordings by Joseph SARDIN, BigSoundBank, CC0 1.0. Edited idle, pull and lift loops.\nhttps://bigsoundbank.com/truck-engine-s1145.html\nhttps://bigsoundbank.com/truck-engine-small-accelerations-s1146.html")
with (source / "NOTICES.txt").open("x", encoding="utf8") as f:
    f.write("\n\n".join(notes)+"\n")
inventory["NOTICES.txt"]=sha(source/"NOTICES.txt")
with ZipFile(out, "x", compression=ZIP_DEFLATED, compresslevel=5) as z:
    for name in sorted(inventory):
        z.write(source / name, name)
copy.mkdir()
with ZipFile(out) as z:
    if z.namelist() != sorted(inventory) or z.testzip():
        raise RuntimeError("Archive manifest or CRC failed")
    z.extractall(copy)
if inventory != payload(copy) or inventory != payload(source):
    raise RuntimeError("SHA-256 mismatch")
report = dict(zip=out.relative_to(ROOT).as_posix(), build=args.build, extraction=args.extraction,
              sha256=sha(out), bytes=out.stat().st_size, verified_files=len(inventory))
print(report)
with (proof / "archive.json").open("x", encoding="utf8") as f:
    json.dump(dict(report, files=inventory), f, indent=2)
    f.write("\n")
