import bpy as B, math, sys, json
from pathlib import Path
from collections import defaultdict
from mathutils import Vector, Quaternion
OUT=Path(__file__).parent
SC=B.context.scene
KEY='01_Tangerine'
obj=next(o for o in SC.objects if o.type=='MESH' and o.name.startswith(KEY))
rig=obj.parent
# Work in this in-memory copy only. Keep original files unchanged.
for o in list(SC.objects):
    if o not in (obj,rig):
        B.data.objects.remove(o,do_unlink=True)
rig.hide_set(False);obj.hide_set(False)
rig.location=(0,0,0);rig.rotation_euler=(0,0,0);rig.scale=(1,1,1)
original=rig.animation_data.action
# Identify head-only connected eye and smile islands, not generic skin regions.
parents=list(range(len(obj.data.vertices)))
def find(i):
    while parents[i]!=i:
        parents[i]=parents[parents[i]];i=parents[i]
    return i
for edge in obj.data.edges:
    a,b=edge.vertices;parents[find(a)]=find(b)
components=defaultdict(list)
for v in obj.data.vertices:components[find(v.index)].append(v)
head_idx=obj.vertex_groups['Head'].index
head_islands=[vs for vs in components.values() if all(any(g.group==head_idx and g.weight>.999 for g in v.groups) for v in vs)]
parts=[]
for vs in head_islands:
    center=sum((v.co for v in vs),Vector())/len(vs)
    if 40<=len(vs)<=90 and center.x>.60 and abs(center.y)>.35:
        parts.append(('Eye.L' if center.y>0 else 'Eye.R',center,vs))
    elif len(vs)==47 and center.x>.95 and abs(center.y)<.06:
        parts.append(('Smile',center,vs))
assert set(n for n,_,_ in parts)=={'Eye.L','Eye.R','Smile'},[(n,len(s)) for n,c,s in parts]
# Attach the eyes and smile to independent controls while preserving rest positions.
rig.animation_data.action=None
B.ops.object.select_all(action='DESELECT');rig.select_set(True);B.context.view_layer.objects.active=rig
B.ops.object.mode_set(mode='EDIT')
for name,p,vs in parts:
    b=rig.data.edit_bones.new(name);b.head=p;b.tail=p+Vector((0,0,.18));b.parent=rig.data.edit_bones['Head']
B.ops.object.mode_set(mode='OBJECT')
for name,p,vs in parts:
    ids=[v.index for v in vs];obj.vertex_groups['Head'].remove(ids)
    obj.vertex_groups.new(name=name).add(ids,1,'REPLACE')
# Use the source model's original phase relationship as the basis for variations.
def capture(a,frame):
    rig.animation_data.action=a
    SC.frame_set(frame)
    return {p.name:(p.location.copy(),p.rotation_quaternion.copy(),p.scale.copy()) for p in rig.pose.bones}
base=[capture(original,f) for f in range(1,50,2)]
N=Quaternion((1,0,0,0))
tracks=[]
def action(name,duration,fn):
    ac=B.data.actions.new(KEY+'_'+name);rig.animation_data.action=ac
    end=1+round(duration*24)
    for f in sorted(set(range(1,end+1,2))|{end}):
        u=(f-1)/(end-1); s=base[min(24,round(24*u))]
        for p in rig.pose.bones:
            a,q,k=s[p.name]
            loc,rot,scale=fn(p.name,u,a,q,k)
            p.location=loc;p.rotation_quaternion=rot;p.scale=scale
            p.keyframe_insert('location',frame=f);p.keyframe_insert('rotation_quaternion',frame=f);p.keyframe_insert('scale',frame=f)
    ac.use_fake_user=True;tracks.append((name,ac,1,end));return ac
def neutral(n,u,a,q,k,amp=1):
    return a*amp,N.slerp(q,min(1,amp)),Vector((1,1,1))
def overlay(n,u,a,q,k,mode):
    loc,q,sc=neutral(n,u,a,q,k,.33 if mode in ('Idle','Glide','Blink','Eat') else .72)
    env=math.sin(math.pi*u)**2
    if mode=='Blink' and n.startswith('Eye.'):
        sc.y=1-.94*env
    if mode=='Eat' and n=='Smile':
        sc.y=1+1.8*env
    if mode=='Happy' and n.startswith('Eye.'):
        sc.y=1-.86*env
    if mode in ('Happy','Greet') and n=='Root':
        q=q@Quaternion((1,0,0),math.radians(8)*env)
    if mode.startswith('Turn') and n in ('Body','Spine','Peduncle','Caudal'):
        sgn=1 if mode.endswith('Left') else -1
        p=rig.pose.bones[n]; worldAxis=p.bone.matrix_local.to_quaternion().inverted()@Vector((0,0,1))
        amt={'Body':3,'Spine':5,'Peduncle':8,'Caudal':6}[n]
        q=q@Quaternion(worldAxis,math.radians(sgn*amt)*env)
    return loc,q,sc
original.use_fake_user=True;tracks.append(('Swim',original,1,49))
action('Idle',3,lambda n,u,a,q,k:neutral(n,u,a,q,k,.15))
action('Glide',2,lambda n,u,a,q,k:neutral(n,u,a,q,k,.28))
action('SwimFast',1,lambda n,u,a,q,k:neutral(n,u,a,q,k,1.12))
for mode,dur in [('Greet',1.2),('Happy',1.2),('Eat',.8),('Blink',.35),('TurnLeft',.8),('TurnRight',.8)]:
    action(mode,dur,lambda n,u,a,q,k,mode=mode:overlay(n,u,a,q,k,mode))
rig.animation_data.action=None
# Put each separate action on a named NLA track; export one selected armature and mesh.
for name,ac,start,end in tracks:
    tr=rig.animation_data.nla_tracks.new();tr.name=name
    st=tr.strips.new(name,start,ac);st.name=name
    tr.mute=True
rig.animation_data.action=original
SC.frame_start=1;SC.frame_end=73;SC.render.fps=24;SC.frame_set(1)
B.ops.object.select_all(action='DESELECT');rig.select_set(True);obj.select_set(True);B.context.view_layer.objects.active=rig
# Save an editable pilot, and export action library with all clips on the same skeleton.
B.ops.wm.save_as_mainfile(filepath=str(OUT/'Tangerine_ActionPilot.blend'),compress=True)
rig.animation_data.action=None
for tr in rig.animation_data.nla_tracks: tr.mute=False
B.ops.export_scene.gltf(filepath=str(OUT/'Tangerine_ActionPilot.glb'),use_selection=True,export_animation_mode='NLA_TRACKS',export_frame_range=False,export_anim_slide_to_zero=True)
print('PILOT_CLIPS',[(a,b.name,c,d) for a,b,c,d in tracks])


