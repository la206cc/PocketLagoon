import bpy as B,math
from pathlib import Path
from mathutils import Vector as V,Quaternion
p=Path(__file__).resolve().parents[1]/'Priority'
B.ops.wm.read_factory_settings(use_empty=True)
s=B.context.scene
s.render.engine='BLENDER_WORKBENCH';s.display.shading.light='STUDIO';s.display.shading.studio_light='paint.sl';s.display.shading.color_type='TEXTURE'
s.display.render_aa='8';s.view_settings.view_transform='Khronos PBR Neutral';s.view_settings.exposure=.24
s.world=B.data.worlds.new('Sky');s.world.color=(.83,.885,.955)
s.frame_end=48;s.render.fps=24;s.render.resolution_percentage=100
s.render.resolution_x=1560;s.render.resolution_y=1224
files=sorted((p/'Blend').glob('*.blend'))+sorted((p/'ReferenceCandidates/Blend').glob('*.blend'))
for k,f in enumerate(files):
 i=int(f.name[:2]) if f.name[0]!='C' else int(f.name[1:3])+100
 with B.data.libraries.load(str(f)) as (a,b):b.objects=a.objects
 group=B.data.collections.new(f.stem);s.collection.children.link(group)
 for o in b.objects:group.objects.link(o)
 r=next(o for o in b.objects if o.type=='ARMATURE');m=next(o for o in b.objects if o.type=='MESH')
 for a in r.animation_data.nla_tracks:
  for st in a.strips:st.action.name=f.stem+'_'+a.name
 r.hide_set(True)
 angle=-35 if i in (18,19,25,27,28,34,35,39,40,43,48,105,107) else -23
 if i in (17,24):angle=-57
 if i in (18,19,23,27,28,34,37,43,48,49,50):angle=-31
 if i==31:angle=-30
 if i==34:angle=-26
 if i==41:angle=-24
 if i==107:angle=-56
 rot=Quaternion((1,0,0),math.radians(29 if i in (17,24) else 27 if i==31 else 16 if i==32 else -17 if i==33 else 19 if i==107 else 7))@Quaternion((0,0,1),math.radians(angle))
 if i==29:rot=Quaternion((0,1,0),-1.55)@rot
 r.rotation_mode='QUATERNION';r.rotation_quaternion=rot
 vs=[rot@v.co for v in m.data.vertices]
 lo=V([min(v[t] for v in vs) for t in range(3)]);hi=V([max(v[t] for v in vs) for t in range(3)])
 scale=min(3.23/(hi.x-lo.x),2.778/(hi.z-lo.z))
 r.scale=(scale,)*3
 r.location=V(((k%3-1)*4,0,(1-k//3)*3.09))-(lo+hi)*scale/2
cam=B.data.cameras.new('School');cam.type='ORTHO';cam.ortho_scale=12.12
o=B.data.objects.new('School',cam);s.collection.objects.link(o);s.camera=o;o.location=(0,-50,0);o.rotation_euler=(math.pi/2,0,0)
o.hide_set(True)
for screen in B.data.screens:
 for a in screen.areas:
  if a.type=='VIEW_3D':
   sp=a.spaces.active;sp.shading.type='SOLID';sp.shading.light='STUDIO';sp.shading.color_type='TEXTURE'
   try:sp.shading.studio_light='paint.sl'
   except:pass
   sp.overlay.show_floor=False;sp.overlay.show_cursor=False;sp.overlay.show_axis_x=False;sp.overlay.show_axis_y=False;sp.overlay.show_relationship_lines=False
   sp.region_3d.view_perspective='ORTHO';sp.region_3d.view_rotation=o.rotation_euler.to_quaternion();sp.region_3d.view_location=(0,0,0);sp.region_3d.view_distance=10.5
s.frame_set(12);s.render.filepath=str(p/'Sculpt09.png');B.context.preferences.filepaths.save_version=0
B.ops.wm.save_as_mainfile(filepath=str(p/'Sculpt09.blend'),compress=True)
B.ops.render.render(write_still=True)

