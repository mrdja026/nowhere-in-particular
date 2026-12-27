"""Daylight check of control readability, unmodified saved mesh."""
from pathlib import Path
import bpy
here=Path(__file__).resolve().parent
source=(here/'camera.py').read_text()
setup=source[source.index('sc=bpy.context.scene'):source.index("sc.render.filepath=")]
exec(setup.replace('(.67,.47,-.52)','(-.65,.34,-.18)').replace('(.28,1,.52)','(-.28,1,.52)'))
sc.render.filepath=str(here/'camera-day.png')
bpy.ops.render.render(write_still=True)
