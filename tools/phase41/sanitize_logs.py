"""Remove ephemeral Unity CLI launch credentials from lab diagnostics only."""
from pathlib import Path
import re,sys
root=Path(__file__).resolve().parents[2]/'evidence'/('phase41' if 'phase41' in sys.argv else 'phase2' if 'phase2' in sys.argv else 'phase1' if 'phase1' in sys.argv else 'phase0')
for p in root.rglob("*.log"):
 if root.name not in ('phase2','phase41') and p.name not in ('build.log','prime.log','import.log','build1.log','build2.log'):continue
 if len(sys.argv)>1 and p.parent.name!=sys.argv[1]:continue
 src=p.read_bytes()
 dest=re.sub(rb'(?im)^(-(?:accessToken|refreshToken|hubSessionId|serial|password|username|authToken)\s*?\r?\n)[^\r\n]+',rb'\1[redacted]',src)
 dest=re.sub(rb'(?im)^((?:\[Licensing[^\r\n]+?\]\s*)?(?:access token|session id|correlation id|machine id|external correlation id|serial number|user id|license id)\s*[:=]\s*)[^\r\n]+',rb'\1[redacted]',dest)
 if root.name in ('phase2','phase41'):
  dest=re.sub(rb'(?im)^(\[Licensing[^\r\n]+?\]\s*Successfully updated the access token)[ \t]+[^\r\n]+',rb'\1 [redacted]',dest)
  dest=re.sub(rb'(?im)^(\[Licensing[^\r\n]+?\]\s*License group:[ \t]*\r?\n[ \t]+Id:[ \t]+)[^\r\n]+',rb'\1[redacted]',dest)
 if dest!=src:
  p.write_bytes(dest)
  print('Sanitized',p.relative_to(root))
