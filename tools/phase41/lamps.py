"""Remove six obsolete rear lens guards from the team's original rigid part."""
from pathlib import Path
import struct,subprocess
p=Path('Test/Assets/Resources/Coach/Hardware.bytes')
old=subprocess.check_output(['git','show','16d7b28:'+p.as_posix()])
i=removed=0
new=bytearray()
while i<len(old):
 part,x,y,z,count=struct.unpack_from('<16s3fi',old,i)
 new+=old[i:i+32]
 i+=32
 for _ in range(count):
  tag,n=struct.unpack_from('<7si',old,i)
  i+=11
  block=bytearray()
  for j in range(n//3):
   tri=old[i:i+96]
   i+=96
   if part.rstrip(b'\0')==b'Underside' and all(659<abs(x)<798 and 901<y<989 and -2115<z<-2107 for x,y,z in struct.iter_unpack('<3f20x',tri)):
    removed+=1
   else:block+=tri
  new+=struct.pack('<7si',tag,len(block)//32)+block
assert i==len(old) and removed>0 and len(new)+96*removed==len(old)
assert p.read_bytes() in (old,new)
p.write_bytes(new)
print('Lens guards removed',removed,'triangles')
