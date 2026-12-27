"""Encode the actual 30 Hz development capture without duplicating frames."""
from pathlib import Path
import argparse, json, re, subprocess
from datetime import datetime
from PIL import Image, ImageStat
from validate import BASE, sha, load

cli=argparse.ArgumentParser(description=__doc__)
cli.add_argument('run')
cli.add_argument('output')
cli.add_argument('--flip', action='store_true')
args=cli.parse_args()
for n in (args.run,args.output):
    if not re.fullmatch('[A-Za-z0-9_-]+',n):raise ValueError(n)
source=BASE/args.run
out=BASE/args.output
spec=load(source/'scenario.json')
if spec['trial'] not in ('video','film') or 'FAIL' in (source/'checks.tsv').read_text():
    raise ValueError('Need successful video run')
start=datetime.fromisoformat(spec['startUTC']).timestamp()
end=(source/'process.log').stat().st_mtime
frames=sorted((source/'motion').glob('*.jpg'))
if not frames:raise ValueError('No frames')
digests=[]
for n,f in enumerate(frames):
    if f.stem!=f'{n:05}' or not start<=f.stat().st_mtime<=end:raise ValueError(f)
    with Image.open(f) as im:
        if im.size!=(960,540) or ImageStat.Stat(im.convert('L')).stddev[0]<1:raise ValueError(f)
    digests.append(sha(f))
out.mkdir()
mp4=out/('Rime.mp4' if spec['trial']=='film' else 'Crossing.mp4')
subprocess.run(['ffmpeg','-v','error','-n','-framerate','30','-i',str(source/'motion/%05d.jpg'),
                *(['-vf','vflip'] if args.flip else []),'-c:v','libx264','-pix_fmt','yuv420p','-threads','4',
                '-crf','17','-an','-movflags','+faststart',str(mp4)],check=True)
probe=json.loads(subprocess.check_output(['ffprobe','-v','error','-select_streams','v:0','-count_frames',
    '-show_entries','stream=width,height,nb_read_frames,avg_frame_rate,duration','-of','json',str(mp4)]))['streams'][0]
if int(probe['nb_read_frames'])!=len(frames) or probe['avg_frame_rate']!='30/1':raise ValueError(probe)
proof=dict(source=args.run,build=load(source/'startup.json')['build'],metadata=probe,verticalFlip=args.flip,
           sha256=sha(mp4),unique=len(set(digests)),bytes=mp4.stat().st_size)
print(proof)
(out/'audit.json').write_text(json.dumps(dict(proof,frames=digests),indent=2)+'\n')
