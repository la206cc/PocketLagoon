import bpy as B, math
from mathutils import Vector
from pathlib import Path
P=Path(B.data.filepath).parent
s=B.context.scene
r=next(o for o in s.objects if o.type=='ARMATURE')
for t in r.animation_data.nla_tracks:t.mute=True
s.render.engine='CYCLES';s.cycles.samples=8;s.cycles.use_denoising=True;s.render.resolution_x=480;s.render.resolution_y=360;s.render.resolution_percentage=100
s.render.film_transparent=False;s.view_settings.view_transform='Khronos PBR Neutral'
w=B.data.worlds.new('QA soft light');w.use_nodes=True;s.world=w;w.node_tree.nodes['Background'].inputs[0].default_value=(.24,.32,.42,1)
for pos,energy,size in [((3,-5,7),950,5),((2,4,3),700,4),((-5,-3,3),600,4)]:
 d=B.data.lights.new('QA','AREA');d.energy=energy;d.shape='DISK';d.size=size;o=B.data.objects.new('QA',d);s.collection.objects.link(o);o.location=pos;o.rotation_euler=(-Vector(pos)).to_track_quat('-Z','Y').to_euler()
c=B.data.cameras.new('QA');c.type='ORTHO';c.ortho_scale=4.35;o=B.data.objects.new('QA Camera',c);s.collection.objects.link(o);s.camera=o;o.location=(3.8,-7.3,2.0);o.rotation_euler=(-o.location).to_track_quat('-Z','Y').to_euler()
for name,frame in [('Swim',1),('Blink',5),('Eat',10),('Happy',15)]:
 r.animation_data.action=B.data.actions['01_Tangerine_'+name];s.frame_set(frame)
 s.render.filepath=str(P/('pilot_'+name+'.png'));B.ops.render.render(write_still=True)
print('QA: 4 frames rendered')

