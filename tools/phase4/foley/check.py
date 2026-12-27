from pathlib import Path
import json, hashlib, wave, array, collections
root=Path('tools/phase4/foley')
bank=json.loads((root/'contacts.json').read_bytes())
assert len(bank)==len(set(item['sha256'] for item in bank))==86
assert len(list(Path('Test/Assets/Resources/FieldSteps').glob('*.wav')))==len(bank)
for item in bank:
    path=Path(item['output'])
    assert hashlib.sha256(path.read_bytes()).hexdigest()==item['sha256']
    assert 'compressionFormat: 0' in Path(str(path)+'.meta').read_text()
    with wave.open(str(path)) as f:
        assert (f.getframerate(),f.getsampwidth(),f.getnchannels())==(48000,2,1)
        x=array.array('h',f.readframes(f.getnframes()))
        assert max(x)<32767 and min(x)>-32768
print(collections.Counter(item['surface'] for item in bank))
for key in ('milliseconds','peakDBFS','equivalentDB','attackMs'):
    print(key,min(item[key] for item in bank),max(item[key] for item in bank))
print('bytes',sum(Path(item['output']).stat().st_size for item in bank))
