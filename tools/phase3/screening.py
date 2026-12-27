"""Cut the player audio by chapter and mux with the verified, unretimed Rime reel."""
import argparse, array, csv, json, re, subprocess, wave
from validate import BASE, load, sha, require

def folder(value):
    if not re.fullmatch("[a-zA-Z0-9_-]+", value):
        raise argparse.ArgumentTypeError(value)
    return BASE / value

cli=argparse.ArgumentParser(description=__doc__)
for key in ("video","recording","output"):
    cli.add_argument(key,type=folder)
a=cli.parse_args()
proof=load(a.video/"audit.json")
movie=a.video/"Rime.mp4"
film=folder(proof["source"])
sound=a.recording
require(sha(movie)==proof["sha256"],"film changed")
require(proof["metadata"]["avg_frame_rate"]=="30/1","capture rate")
for path,trial in [(film,"film"),(sound,"listen")]:
    start=load(path/"startup.json")
    require(start["build"]==proof["build"] and start["scenario"]==trial,"version or scenario")
    require(all(r.startswith("PASS\t") for r in (path/"checks.tsv").read_text().splitlines()),"failed run")
require(load(film/"scenario.json")["seed"]==load(sound/"scenario.json")["seed"],"seed")
def cues(d):
    with (d/"cue.csv").open() as f:
        return list(csv.DictReader(f))
frames=cues(film)
tap=cues(sound)
with wave.open(str(sound/"live-mix.wav")) as w:
    require(w.getnchannels()==1 and w.getsampwidth()==2,"expected mono signed 16-bit")
    rate=w.getframerate()
    data=array.array("h",w.readframes(w.getnframes()))
total=int(proof["metadata"]["nb_read_frames"])
require(rate%30==0 and int(frames[0]["frame"])==0,"nonintegral cut")
result=array.array("h")
edits=[]
for i,chapter in enumerate(frames):
    label=chapter["chapter"]
    j=next(k for k,c in enumerate(tap) if c["chapter"]==label)
    first=round(float(tap[j]["time"])*rate)
    end=round(float(tap[j+1]["time"])*rate) if j+1<len(tap) else len(data)
    begin=int(chapter["frame"])
    finish=int(frames[i+1]["frame"]) if i+1<len(frames) else total
    count=(finish-begin)*rate//30
    segment=data[first:min(first+count,end)]
    pad=count-len(segment)
    require(pad<=rate*.20,"incomplete recording")
    fade=rate//80
    for n in range(fade):
        segment[n]=round(segment[n]*n/fade)
        segment[-1-n]=round(segment[-1-n]*n/fade)
    result.extend(segment)
    result.extend([0]*pad)
    edits.append(dict(chapter=label,firstFrame=begin,endExclusive=finish,startSample=first,
                      used=len(segment),silenceSamples=pad))
require(len(result)==total*rate//30,"running time")
out=a.output
out.mkdir()
destination=out/"Rime-field-notes.mp4"
subprocess.run(["ffmpeg","-v","error","-n","-i",str(movie),"-f","s16le","-ar",str(rate),"-ac","1","-i","-",
                "-map","0:v","-map","1:a","-c:v","copy","-c:a","aac","-b:a","144k","-movflags","+faststart",
                str(destination)],input=result.tobytes(),check=True)
def streamhash(media):
    return subprocess.check_output(["ffmpeg","-v","error","-i",str(media),"-map","0:v","-c:v","copy",
                                    "-f","hash","-hash","sha256","-"]).decode().strip()
require(streamhash(movie)==streamhash(destination),"video stream changed")
probe=json.loads(subprocess.check_output(["ffprobe","-v","error","-show_entries",
    "stream=codec_name,duration,nb_frames","-of","json",str(destination)]))["streams"]
require(len(probe)==2 and int(probe[0]["nb_frames"])==total and
        all(abs(float(t["duration"])-total/30)<.04 for t in probe),"playback duration")
audit=dict(video=proof["source"],recording=sound.name,sha256=sha(destination),audioSource=sha(sound/"live-mix.wav"),
           sampleRate=rate,fadeSamples=fade,edits=edits,verifiedStream=streamhash(movie),streams=probe)
(out/"edit.json").write_text(json.dumps(audit,indent=2)+"\n",encoding="utf8")
print(probe,audit["sha256"])
