import bpy as B
from pathlib import Path
import math,sys
from mathutils import Vector as V
root=Path(B.data.filepath).parents[1]
s=B.context.scene
ob=next(o for o in s.objects if o.type=='MESH')
rig=ob.parent
s.world.color=(.826,.87,.952)
def frame(label):
 s.render.filepath=str(root/(label+'.png'));B.ops.render.render(write_still=True)
def camera(deg,scale,height=.088):
 a=math.radians(deg);s.camera.data.ortho_scale=scale
 q=V((math.cos(a),-math.sin(a),height))
 s.camera.location=V((.214,0,.239))+q*10;s.camera.rotation_euler=(-q).to_track_quat('-Z','Y').to_euler()
if 'hero' in sys.argv:
 rig.data.pose_position='REST'
 camera(46,4.74,.093)
 s.cycles.samples=16
 frame('Portrait')
else:
 s.render.engine='BLENDER_WORKBENCH';s.render.film_transparent=False;s.render.image_settings.color_mode='RGB'
 s.display.shading.color_type='TEXTURE';s.display.shading.light='STUDIO';s.display.shading.studio_light='paint.sl'
 s.display.render_aa='8';s.view_settings.exposure=.29
 if 'wire' in sys.argv:
  rig.data.pose_position='REST';ob.modifiers[-1].show_render=False
  s.render.resolution_x=s.render.resolution_y=2048
  s.display.shading.color_type='OBJECT';ob.color=(.493,.653,.743,1)
  cv=B.data.curves.new('Cage','CURVE')
  cv.dimensions='3D';cv.bevel_depth=.00252;cv.bevel_resolution=1
  edge=B.data.objects.new('Edges',cv);s.collection.objects.link(edge);edge.color=(.008,.026,.043,1)
  for e in ob.data.edges:
   a,b=e.vertices;poly=cv.splines.new('POLY');poly.points.add(1)
   poly.points[0].co=(*ob.data.vertices[a].co,1);poly.points[1].co=(*ob.data.vertices[b].co,1)
  camera(51,4.88,.06);frame('Cage')
 else:
  s.render.resolution_x=s.render.resolution_y=896
  s.display.render_aa='8'
  for i in range(192):
   if i<144:
    f=i%48+1;u=i/144;a=47+360*(u-math.sin(u*math.tau)/math.tau)
    camera(a,4.98+.79*math.sin(2*math.pi*u)**2)
   else:
    if i==144:rig.animation_data.action=B.data.actions['GiftTear']
    f=i-143;camera(47,4.98)
   s.frame_set(f)
   frame('Work/frames/f%03d'%i)

