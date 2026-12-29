import bpy as B, numpy as np, math, sys
from mathutils import Vector as V
from pathlib import Path
P=Path(__file__).resolve().parents[1]/'ReferenceCandidates'
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
files=sorted((P/'Blend').glob('*.blend'))
if args:files=[f for f in files if any(a in f.stem for a in args)]
for file in files:
  B.ops.wm.open_mainfile(filepath=str(file),load_ui=False,use_scripts=False)
  s=B.context.scene;s.render.engine='CYCLES';s.cycles.samples=12;s.cycles.use_denoising=True;s.render.resolution_x=360;s.render.resolution_y=300;s.render.resolution_percentage=100;s.render.film_transparent=False
  s.view_settings.view_transform='Khronos PBR Neutral'
  for o in list(s.objects):
    if o.type in ('LIGHT','CAMERA'):B.data.objects.remove(o,do_unlink=True)
  for pos,energy,size in [((3,-5,7),950,5),((2,4,3),630,4),((-5,-3,3),500,4)]:
    d=B.data.lights.new('Review','AREA');d.energy=energy;d.shape='DISK';d.size=size;o=B.data.objects.new('Review',d);s.collection.objects.link(o);o.location=pos;o.rotation_euler=(-V(pos)).to_track_quat('-Z','Y').to_euler()
  w=B.data.worlds.new('Review neutral');w.use_nodes=True;s.world=w;w.node_tree.nodes['Background'].inputs[0].default_value=(.25,.34,.44,1)
  r=next(o for o in s.objects if o.type=='ARMATURE');r.hide_set(False);r.animation_data.action=next((a for a in B.data.actions if a.name in ('Swim','Idle','Move') or a.name.endswith('_Swim')),r.animation_data.action)
  for t in r.animation_data.nla_tracks:t.mute=True
  s.frame_set(1); B.context.view_layer.update()
  ob=next(o for o in s.objects if o.type=='MESH')
  bb=[ob.matrix_world@V(c) for c in ob.bound_box];mn=V([min(v[i] for v in bb) for i in range(3)]);mx=V([max(v[i] for v in bb) for i in range(3)]);center=(mn+mx)/2;dim=mx-mn
  d=B.data.cameras.new('Review');d.type='ORTHO';d.ortho_scale=max(dim.x,dim.y,dim.z)*1.32
  o=B.data.objects.new('Review',d);s.collection.objects.link(o);s.camera=o
  ray='Manta' in file.stem or 'Ray' in file.stem or 'Flounder' in file.stem
  offset=V((3.6,-7,4.2 if ray else 2.25));o.location=center+offset;o.rotation_euler=(-offset).to_track_quat('-Z','Y').to_euler()
  s.render.filepath=str(P/'review'/(file.stem+'.png'));B.ops.render.render(write_still=True)
  print('REVIEW',file.stem,flush=True)


