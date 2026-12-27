"""Offline Phase 4 asset audit. Read from repository root. Writes one fresh evidence directory."""
import argparse
from collections import Counter
from datetime import datetime, timezone
from functools import cache
import hashlib
import json
from pathlib import Path
import re
import wave
from zipfile import ZipFile

TOOLS = Path('tools/phase4')
EVIDENCE = Path('evidence/phase4')
RES = Path('Test/Assets/Resources')
BIN = Path('Builds/Test/Phase4')
PH = 'https://polyhaven.com/a/'
NAMES = ('cutbank', 'silva', 'coach', 'foley', 'field')


def run_id(value):
    if not re.fullmatch(r'[-_a-zA-Z0-9]+', value):
        raise argparse.ArgumentTypeError('Expected local run name')
    return value


def read(path):
    return Path(path).read_text(encoding='utf-8-sig')


def load(path):
    return json.loads(read(path))


@cache
def sha(path):
    with Path(path).open('rb') as f:
        return hashlib.file_digest(f, 'sha256').hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('run', type=run_id)
    parser.add_argument('build', type=run_id)
    parser.add_argument('--archive', type=run_id, help='Package evidence run name, without .zip')
    args = parser.parse_args()
    if not re.fullmatch(r'licences[0-9]+', args.run):
        parser.error('Use licences followed by an unused number')
    out = EVIDENCE/args.run
    out.mkdir()
    issues = []
    imports = {}
    sources = {}
    report = dict(utc=datetime.now(timezone.utc).isoformat(), build=args.build, failures=issues,
                  license='CC0-1.0', credit='voluntary', sources=sources, imports=imports,
                  notices='NOT RUN')

    def check(ok, *why):
        if not ok:
            issues.append(' '.join(map(str, why)))

    build = EVIDENCE/args.build
    buildlog = read(build/'build.log')
    check('Build Successful' in buildlog, 'build did not succeed')
    packed = {f'Test/{path}' for path in re.findall(r'%\s+(Assets/Resources/[^\r\n]+)', buildlog)}
    report['fingerprint'] = read(build/'fingerprint.txt').strip()
    report['playerContentSha256'] = sha(BIN/args.build/'Nowhere_Data/data.unity3d')
    notes = [TOOLS/'Timber.txt', *(TOOLS/group/'NOTICE.txt' for group in NAMES)]
    text = '\n'.join(map(read, notes))
    report['noticeInputs'] = {p.as_posix():sha(p) for p in notes}
    report['noticeInputs']['legacy'] = PH+'rocky_terrain'
    expected_legacy = 'Rocky Terrain by Amal Kumar'
    recipe = read(TOOLS/'package.py')
    check(expected_legacy in recipe and PH+'rocky_terrain' in recipe and
          all(name in recipe for name in (*NAMES, 'Timber.txt', 'NOTICE.txt')), 'notice recipe')
    text += '\n'+recipe

    def asset(group, path, expected, colour=None):
        p = Path(path)
        key = p.as_posix()
        digest = sha(p)
        check(digest == expected, 'runtime digest', p)
        meta = read(str(p)+'.meta')
        settings = {name:int(val) for name,val in re.findall(
            r'^\s*(sRGBTexture|textureType|enableMipMap|filterMode|aniso|alphaUsage|compressionFormat|'
            r'sampleRateSetting|loadType|preloadAudioData): (\d+)', meta, re.M)}
        if colour is not None:
            check(settings.get('sRGBTexture') == int(colour == 'sRGB') and
                  settings.get('enableMipMap') == 1, 'colour or mips', p)
            check(settings.get('filterMode')==2 and settings.get('aniso')==8, 'trilinear or anisotropy',p)
            is_normal = p.stem.endswith(('_nor_gl','Bump'))
            check(settings.get('textureType')==int(is_normal), 'tangent mapping',p)
            if p.stem.endswith('_rough'):
                check(settings.get('alphaUsage')==2, 'roughness from grayscale', p)
        if p.suffix == '.wav':
            with wave.open(str(p)) as f:
                check((f.getframerate(),f.getnchannels(),f.getsampwidth())==(48000,1,2),'WAV format',p)
                settings['samples'] = f.getnframes()
            check(all(settings.get(k)==v for k,v in dict(compressionFormat=0,loadType=0,
                  sampleRateSetting=0,preloadAudioData=1).items()),'PCM importer',p)
        check(key in packed, 'not in player size table', key)
        check(key not in imports, 'duplicate runtime entry', key)
        imports[key] = dict(group=group, sha256=digest, bytes=p.stat().st_size,
                            inBuild=key in packed, importer=settings, metaSha256=sha(str(p)+'.meta'))

    def source(path, expected, creator, page, runtime, url=None, member=None, receipt=None):
        key = Path(path).as_posix()
        if member:
            key += '#'+member
            digest = hashlib.sha256(nox.read(member)).hexdigest()
        else:
            digest = sha(path)
        check(digest == expected, 'source digest', key)
        check(creator in text and page in text, 'missing credit', creator, page)
        check(str(runtime).replace('\\','/') in imports, 'missing runtime asset', runtime)
        entry = sources.setdefault(key, dict(sha256=digest, creator=creator, page=page, url=url,
                                             receipt=Path(receipt).as_posix() if receipt else (''), outputs=[]))
        entry['outputs'].append(Path(runtime).as_posix())

    road = TOOLS/'cutbank/maps.json'
    for m in load(road):
        asset('cutbank',m['player'],m['sha256'],m['importer'])
        source(m['source'],m['sha256'],m['author'],m['item'],m['player'],m['url'],receipt=road)
    forest = TOOLS/'silva/register.json'
    trees = load(forest)
    used = {r['runtime'] for r in trees['sources']}
    for item in trees['assets'] + trees['controls']:
        asset('silva' if item['path'] in used else 'authored', item['path'],item['sha256'],item.get('color_space'))
    for r in trees['sources']:
        source(r['path'],r['sha256'],r['creator'],r['item_url'],r['runtime'],r['download'],receipt=forest)
    coach = EVIDENCE/'coach/check02.txt'
    checks = dict(re.findall(r'^(\S+) ([0-9a-f]{64})$', read(coach), re.M))
    for file in ('CoachGlass.mat','CoachLit.mat','Hardware.bytes'):
        asset('authored',RES/'Coach'/file,checks[file])
    for name,kind,channel in [('Hide','brown_leather','albedo'),('Twill','denim_fabric','diff')]:
        for ch,suffix,space in [(channel,'','sRGB'),('nor_gl','Bump','linear')]:
            file = f'{kind}_{ch}_1k.jpg'
            dst = RES/'Coach'/f'{name}{suffix}.png'
            asset('coach',dst,checks[dst.name],space)
            source(EVIDENCE/'coach/src01'/file,checks[file],'Rob Tuytel',PH+kind,dst,
                   f'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/{kind}/{file}',receipt=coach)
    wood = TOOLS/'Timber.txt'
    digest = re.search('SHA-256 ([0-9a-f]{64})',read(wood))[1]
    asset('timber',RES/'AlderPlanks.jpg',digest,'sRGB')
    source(EVIDENCE/'wood01/planks.jpg',digest,'Guillaume Monsergent',PH+'old_wood_floor',
           RES/'AlderPlanks.jpg',read(wood).splitlines()[3],receipt=wood)
    for ch in ('Diffuse','Rough','nor_gl'):
        receipt = Path('evidence/phase2/stone01')/(ch+'.json')
        original = receipt.with_suffix('.jpg')
        old = load(receipt)
        check(hashlib.md5(original.read_bytes(),usedforsecurity=False).hexdigest()==old['md5']
              and original.stat().st_size==old['size'],'legacy receipt',ch)
        runtime = RES/f'Bank{ch}.bytes'
        asset('legacy',runtime,sha(original))
        source(original,sha(original),'Amal Kumar',PH+'rocky_terrain',runtime,old['url'],receipt=receipt)

    foley = EVIDENCE/'foley'
    archive = foley/'nox04/Essentials_Series_NOX_SOUND.zip'
    pack = load(archive.parent/'archive.json')
    check(sha(archive)==pack['sha256'] and 'CC0' in read(archive.parent/'license.txt'),'Nox archive')
    report['noxSha256'] = sha(archive)
    asphalt = load(foley/'road01/source.json')
    check(sha(foley/'metadata01.zip')==asphalt['metadata_sha256'],'FSD metadata')
    with ZipFile(foley/'metadata01.zip') as meta:
        author = json.loads(meta.read('FSD50K.metadata/dev_clips_info_FSD50K.json'))['402801']
        check(author['uploader']=='Lisework' and 'zero/1.0' in author['license'] and
              'asphalt' in author['description'], 'FSD creator or terms')
    with ZipFile(archive) as nox:
        for item in load(TOOLS/'foley/contacts.json'):
            asset('foley',item['output'],item['sha256'])
            if item['author']=='Lisework':
                source(foley/'road01/402801.wav',item['originalSha256'],item['author'],item['url'],
                       item['output'],item['archive'],receipt=foley/'road01/source.json')
            else:
                source(archive,item['originalSha256'],item['author'],item['url'],item['output'],
                       member=item['source'],receipt=archive.parent/'license.txt')
        for name,item in load(TOOLS/'field/register.json').items():
            runtime = item['runtime']
            asset('field',runtime,item['runtime_sha256'])
            check(imports[runtime]['importer']['samples']==item['frame_count'], 'duration',name)
            if 'member' in item:
                check(item['archive_sha256']==pack['sha256'] and Path(item['download'])==archive,
                      'pack mismatch',name)
            else:
                page = read(item['evidence'])
                record = load(Path(item['evidence']).with_suffix('.json'))
                check('CC0 (public domain): Free and royalty-free' in page and 'Joseph SARDIN' in page
                      and 'zero/1.0' in read(item['terms']) and record['page']==item['page']
                      and record['sha256']==item['sha256'], 'BigSoundBank evidence',name)
            source(item['download'],item['sha256'],item['author'],item['page'],runtime,
                   item.get('url'),item.get('member'),item['evidence'])

    # Check all new image and audio files, and reject unregistered stock under Resources.
    media = {p.as_posix() for p in RES.rglob('*') if p.suffix.lower() in
             ('.wav','.mp3','.ogg','.flac','.jpg','.jpeg','.png','.hdr','.exr','.tif','.tga')}
    old_textures = {(RES/f'Grove{suffix}.png').as_posix()
                    for suffix in ('Bough','Current','Heath','Schist','Shingle','Spume')}
    report['originalGrove']={p:sha(p) for p in sorted(old_textures)}
    check(media - imports.keys()==old_textures,'unregistered media',media-imports.keys()-old_textures)
    refs = [EVIDENCE/'coach/ref01'/x for x in ('axle.jpg','dash.jpg')]
    refs.extend(EVIDENCE/'skylight'/x for x in ('virginia.jpg','montorfano_1k.hdr'))
    report['studyOnly'] = {p.as_posix():sha(p) for p in refs}
    for p in refs:
        if p.name in checks:
            check(sha(p)==checks[p.name], 'reference digest',p)
        else:
            check(sha(p).upper() in read('Reports/Phase4/Light.md'),'study digest',p)
    check(not set(report['studyOnly'].values()).intersection(sha(p) for p in media),'study source reused')
    totals = Counter(i['group'] for i in imports.values())
    check(totals==Counter(cutbank=15,silva=5,coach=4,timber=1,legacy=3,field=30,foley=86,authored=18),
          'resource totals',totals)
    report['counts'] = totals
    report['uniqueSources'] = len(sources)
    report['uniqueImports'] = len(imports)
    report['sourcesByCreator'] = Counter(r['creator'] for r in sources.values())
    report['sourceDate'] = '2026-12-27'
    check(len(sources)==138, 'distinct source media', len(sources))
    check(len({r['sha256'] for r in sources.values()})==len(sources),'repeated source media')
    check(len({r['sha256'] for r in imports.values() if r['group']=='foley'})==86,'duplicate steps')
    if args.archive:
        desc = load(EVIDENCE/args.archive/'archive.json')
        check(desc['build']==args.build, 'archive build')
        packed_notes = (BIN/args.build/'NOTICES.txt').read_bytes()
        check(all(read(p).strip() in packed_notes.decode('utf-8').replace('\r\n','\n') for p in notes)
              and expected_legacy.encode() in packed_notes, 'incomplete notices')
        with ZipFile(BIN/(args.archive+'.zip')) as package:
            check(package.read('NOTICES.txt')==packed_notes and
                  (BIN/run_id(desc['extraction'])/'NOTICES.txt').read_bytes()==packed_notes and
                  hashlib.sha256(packed_notes).hexdigest()==desc['files']['NOTICES.txt'], 'notice digests')
        report['notices']=dict(archive=args.archive,sha256=hashlib.sha256(packed_notes).hexdigest())
    report['status']='FAIL' if issues else 'PASS'
    with (out/'audit.json').open('x',encoding='utf-8') as f:
        json.dump(report,f,indent=2)
        f.write('\n')
    print(report['status'],totals,'Unique sources',len(sources),'Imports',len(imports),'Notices',report['notices'])
    if issues:
        print(*issues, sep='\n')
        raise SystemExit(1)


if __name__=='__main__':
    main()

