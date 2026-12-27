"""Reconcile player samples and nearest OS observations on seed 4819.
The external timebase is approximate. Read counterDeltaSec before using a pair.
"""
import argparse, bisect, csv, hashlib, json, re
from pathlib import Path
from datetime import datetime

base = Path(__file__).resolve().parents[3] / 'evidence' / 'phase41'
names = ('native4819', 'scaled4819', 'diagNative', 'diagScaled', 'countNative', 'countScaled')
fields = 'frame index simTime rss unity chunks queued loads evictions gc biome weather'.split()
memory = 'working_set private_bytes dedicated_bytes shared_bytes'.split()

def samples(folder, expected):
    trace = folder / 'frames.csv'
    with trace.open('rb') as f:
        if hashlib.file_digest(f, 'sha256').hexdigest() != expected:
            raise ValueError(f'changed trace {trace}')
    start = (folder / 'initial.json').stat().st_mtime
    counters = folder / 'process-memory.csv'
    readings = []
    if counters.is_file():
        with counters.open(encoding='utf-8-sig', newline='') as f:
            for r in csv.DictReader(f):
                t = datetime.fromisoformat(r['utc']).timestamp() - start
                readings.append((t, *[round(int(r[k]) / 1048576, 3) for k in memory]))
        readings.sort()
    with trace.open(encoding='utf-8-sig', newline='') as f:
        rows = csv.reader(f)
        head = next(rows)
        cols = [head.index(key) for key in fields]
        ms = head.index('ms')
        elapsed = 0
        prev = None
        for i, row in enumerate(rows):
            elapsed += float(row[ms]) / 1000
            if i % 120:
                continue
            rss = float(row[cols[3]])
            if readings:
                j = bisect.bisect_left(readings, (elapsed,))
                t, *extra = min(readings[max(0, j-1):j+1], key=lambda r: abs(r[0] - elapsed))
                external = [round(t-elapsed, 4), *extra]
            else:
                external = [''] * (len(memory) + 1)
            yield [folder.name, *[row[c] for c in cols], round(elapsed, 5),
                   round(rss-prev, 2) if prev is not None else '', *external]
            prev = rss

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('audit', help='completed trace.py report name')
    p.add_argument('output', help='fresh folder name in evidence/phase41/qa')
    a = p.parse_args()
    if not all(re.fullmatch('[a-zA-Z0-9_-]+', s) for s in (a.audit, a.output)):
        p.error('unsafe name')
    runs = json.loads((base/'qa'/a.audit/'summary.json').read_bytes())['runs']
    out = base/'qa'/a.output
    out.mkdir()
    with (out / 'samples.csv').open('x', newline='') as f:
        writer = csv.writer(f)
        writer.writerow(['run', *fields, 'elapsedSec', 'deltaRSS', 'counterDeltaSec',
                         *[k+'MiB' for k in memory]])
        for name in names:
            writer.writerows(samples(base / name, runs[name]['sha256']))
