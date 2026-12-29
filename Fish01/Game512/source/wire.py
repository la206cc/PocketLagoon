import bpy as B
from pathlib import Path
P=Path(B.data.filepath).parent
sc=B.context.scene
for ob in sc.objects:
    if ob.type=='MESH':
        ob.show_wire=True
        ob.show_all_edges=True
        ob.color=(.355,.632,.758,1)
for screen in B.data.screens:
    for area in screen.areas:
        if area.type=='VIEW_3D':
            sp=area.spaces.active
            sp.shading.color_type='OBJECT'
            sp.overlay.show_stats=True
            sp.overlay.show_overlays=True
            sp.overlay.show_wireframes=True
            sp.overlay.wireframe_opacity=.65
B.ops.wm.save_as_mainfile(filepath=str(P/'Fish01_Wire.blend'),compress=True)
