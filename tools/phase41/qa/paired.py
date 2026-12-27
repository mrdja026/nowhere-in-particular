"""Compare fixed route-index windows in the wet stress run and packaged replay."""
import argparse, csv, hashlib, json, re
from pathlib import Path

base = Path(__file__).resolve().parents[3] / 'evidence' / 'phase41'

def collect(name, report, output):
    run = json.loads((base/'qa'/report/'summary.json').read_bytes())['runs'][name]
    path = base/name/'frames.csv'
    with path.open('rb') as f:
        if hashlib.file_digest(f, 'sha256').hexdigest() != run['sha256']:
            raise ValueError(f'changed trace {path}')
    with path.open(encoding='utf-8-sig', newline='') as f:
        for row in csv.DictReader(f):
            index = int(row['index'])
            if 4019 <= index <= 4055:
                region = 'coast'
            elif 5960 <= index <= 6220:
                region = 'bend'
            else:
                continue
            output.writerow(dict(run=name, region=region, **row))

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('original')
    p.add_argument('replay')
    p.add_argument('output')
    args = p.parse_args()
    if not all(re.fullmatch('[a-zA-Z0-9_-]+', n) for n in vars(args).values()):
        p.error('unsafe name')
    folder = base/'qa'/args.output
    folder.mkdir()
    fields = 'run region frame index ms gpu chunkMs speed contacts offset biome weather surface wet snow'
    with (folder/'samples.csv').open('x', newline='') as f:
        output = csv.DictWriter(f, fieldnames=fields.split(), extrasaction='ignore')
        output.writeheader()
        collect('double09', args.original, output)
        collect('reDouble', args.replay, output)
