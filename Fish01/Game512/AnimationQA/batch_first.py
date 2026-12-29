import bpy as B, math, sys, json
from pathlib import Path
from collections import defaultdict
from mathutils import Vector, Quaternion
OUT=Path(__file__).parent/'Batch16'
ORIG=Path(__file__).parent.parent/'Fish01_Game512.blend'
sys.path.insert(0,str(ORIG.parent/'source'))
from glb_roots import promote
OUT.mkdir(exist_ok=True); (OUT/'GLB').mkdir(exist_ok=True); (OUT/'Blend').mkdir(exist_ok=True)
keys="Tangerine SeaSalt Berry Lemon Grape Taro Koi Peach Starlight Toffee Clownfish Puffer Angelfish Halfmoon WhaleShark Lantern".split()
manifest=[]
def process(idx):
 SC=B.context.scene
 KEY=f'{idx+1:02d}_{keys[idx]}'
 obj=next(o for o in SC.objects if o.type=='MESH' and o.name.startswith(KEY))
 rig=obj.parent
 for o in list(SC.objects):
    if o not in (obj,rig):B.data.objects.remove(o,do_unlink=True)
 rig.hide_set(False);obj.hide_set(False)
 rig.location=(0,0,0);rig.rotation_euler=(0,0,0);rig.scale=(1,1,1)
 original=rig.animation_data.action
 parents=list(range(len(obj.data.vertices)))
 def find(i):
    while parents[i]!=i:parents[i]=parents[parents[i]];i=parents[i]
    return i
 for e in obj.data.edges:
    a,b=e.vertices;parents[find(a)]=find(b)
 cs=defaultdict(list)
 for v in obj.data.vertices:cs[find(v.index)].append(v)
 h=obj.vertex_groups['Head'].index
 head=[s for s in cs.values() if all(any(g.group==h and g.weight>.999 for g in v.groups) for v in s)]
 eyes=[];smiles=[]
 for vs in head:
    p=sum((v.co for v in vs),Vector())/len(vs)
    if len(vs) in (50,66,82) and p.x>.4 and abs(p.y)>.14:eyes.append(('Eye.L' if p.y>0 else 'Eye.R',p,vs))
    elif len(vs)==47 and p.x>.78 and abs(p.y)<.06:smiles.extend(vs)
 assert {n for n,p,vs in eyes}=={'Eye.L','Eye.R'},(KEY,[(n,len(s)) for n,p,s in eyes])
 if smiles:mouth=sum((v.co for v in smiles),Vector())/len(smiles)
 else:
    # Existing lantern rig has independently deformable lower jaw.
    mouth=Vector((1.068,0,-.12))
 rig.animation_data.action=None
 B.ops.object.select_all(action='DESELECT');rig.select_set(True);B.context.view_layer.objects.active=rig
 B.ops.object.mode_set(mode='EDIT')
 parts=list(eyes)
 if smiles:parts.append(('Smile',mouth,smiles))
 for n,p,vs in parts:
    b=rig.data.edit_bones.new(n);b.head=p;b.tail=p+Vector((0,0,.18));b.parent=rig.data.edit_bones['Head']
 if smiles:
    b=rig.data.edit_bones.new('Mouth.Open');b.head=mouth;b.tail=mouth+Vector((0,0,.18));b.parent=rig.data.edit_bones['Head']
 B.ops.object.mode_set(mode='OBJECT')
 for n,p,vs in parts:
    ids=[v.index for v in vs];obj.vertex_groups['Head'].remove(ids);obj.vertex_groups.new(name=n).add(ids,1,'REPLACE')
 # Add a closed, dark mouth insert using the already-painted smile atlas chart.
 if smiles:
    sm=set(v.index for v in smiles)
    uv=[obj.data.uv_layers.active.data[l].uv.copy() for polygon in obj.data.polygons if all(v in sm for v in polygon.vertices) for l in polygon.loop_indices]
    lo=Vector((min(v.x for v in uv),min(v.y for v in uv)));hi=Vector((max(v.x for v in uv),max(v.y for v in uv)));mid=(lo+hi)/2
    uvspan=(hi-lo)*.22
    width=max(v.co.y for v in smiles)-min(v.co.y for v in smiles)
    wy=max(.065,width*.33);hz=max(.062,wy*.67)
    v=[];uvs=[];f=[]
    # A convex flattened sphere, fully inside the head at rest.
    for a in range(9):
        th=math.pi*a/8; ct=math.cos(th);st=math.sin(th)
        for j in range(16) if a not in (0,8) else range(1):
            t=2*math.pi*j/16
            v.append(tuple(mouth+Vector((-.21+.014*ct-.045*st*st,wy*st*math.cos(t),hz*st*math.sin(t)))))
            uvs.append(tuple(mid+Vector((uvspan.x*.5*st*math.cos(t),uvspan.y*.5*st*math.sin(t)))))
    for j in range(16):f.append((0,1+j,1+(j+1)%16))
    for a in range(6):
        r=1+a*16;s=r+16
        for j in range(16):f.append((r+j,s+j,s+(j+1)%16,r+(j+1)%16))
    for j in range(16):f.append((113,97+(j+1)%16,97+j))
    mesh=B.data.meshes.new('Open mouth insert');mesh.from_pydata(v,[],f);mesh.update()
    import bmesh
    bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free()
    uvlay=mesh.uv_layers.new(name=obj.data.uv_layers.active.name)
    for p in mesh.polygons:
        p.use_smooth=True
        for l in p.loop_indices:uvlay.data[l].uv=uvs[mesh.loops[l].vertex_index]
    ob=B.data.objects.new('Open mouth insert',mesh);obj.users_collection[0].objects.link(ob);ob.data.materials.append(obj.data.materials[0]);ob.vertex_groups.new(name='Mouth.Open').add(list(range(len(v))),1,'REPLACE')
    B.ops.object.select_all(action='DESELECT');obj.select_set(True);ob.select_set(True);B.context.view_layer.objects.active=obj;B.ops.object.join()
    obj=B.context.object
 # Neutral original loop sampled without altering original animation action.
 def capture(a,frame):
    rig.animation_data.action=a;SC.frame_set(frame)
    return {p.name:(p.location.copy(),p.rotation_quaternion.copy(),p.scale.copy()) for p in rig.pose.bones}
 base=[capture(original,f) for f in range(1,50,2)]
 N=Quaternion((1,0,0,0));tracks=[('Swim',original,1,49)];original.use_fake_user=True
 def neutral(n,u,a,q,k,amp=1):
    return a*amp,N.slerp(q,min(1,amp)),Vector((1,1,1))
 def local(n,v):return rig.pose.bones[n].bone.matrix_local.to_3x3().inverted()@Vector(v)
 def overlay(n,u,a,q,k,mode):
    loc,q,sc=neutral(n,u,a,q,k,.33 if mode in ('Idle','Glide','Blink','Eat','Yawn') else .75)
    env=math.sin(math.pi*u)**2
    if mode in ('Blink','Happy') and n.startswith('Eye.'):sc.y=1-(.94 if mode=='Blink' else .85)*env
    if mode in ('Eat','Yawn') and n=='Smile':loc+=local(n,(-.23*env,0,0))
    if mode in ('Eat','Yawn') and n=='Mouth.Open':
        loc+=local(n,(.26*env,0,0));sc.y=1+.3*env
    if mode in ('Eat','Yawn') and n=='Jaw':q=q@Quaternion(local(n,(0,1,0)).normalized(),math.radians(13)*env)
    if mode in ('Greet','Happy') and n=='Root':q=q@Quaternion(local(n,(1,0,0)).normalized(),math.radians(8)*env)
    if mode.startswith('Turn') and n in ('Body','Spine','Peduncle','Caudal'):
        sign=1 if mode.endswith('Left') else -1
        q=q@Quaternion(local(n,(0,0,1)).normalized(),math.radians(sign*{'Body':3,'Spine':5,'Peduncle':8,'Caudal':6}[n])*env)
    if mode=='Inflate' and n=='Body':sc*=1+.16*env
    if mode=='DisplayFins' and n in ('Caudal','Sail','Skirt'):sc.y=1+.12*env;sc.x=1+.09*env
    if mode=='LureGreet' and n.startswith('Lure'):q=q@Quaternion(local(n,(0,1,0)).normalized(),math.radians(9)*math.sin(u*math.pi*2))
    return loc,q,sc
 def action(name,dur,fn):
    ac=B.data.actions.new(KEY+'_'+name);rig.animation_data.action=ac
    end=1+round(dur*24)
    for f in sorted(set(range(1,end+1,2))|{end}):
        u=(f-1)/(end-1);s=base[min(24,round(24*u))]
        for p in rig.pose.bones:
            a,q,k=s[p.name];p.location,p.rotation_quaternion,p.scale=fn(p.name,u,a,q,k)
            for prop in ('location','rotation_quaternion','scale'):p.keyframe_insert(prop,frame=f)
    ac.use_fake_user=True;tracks.append((name,ac,1,end))
 for name,dur,amp in [('Idle',3,.15),('Glide',2,.28),('SwimFast',1,1)]:
    action(name,dur,lambda n,u,a,q,k,amp=amp:neutral(n,u,a,q,k,amp))
 modes=[('Greet',1.2),('Happy',1.2),('Eat',.8),('Blink',.35),('TurnLeft',.8),('TurnRight',.8)]
 if idx==11:modes.append(('Inflate',1.4))
 if idx==13:modes.append(('DisplayFins',1.4))
 if idx==14:modes.append(('Yawn',1.6))
 if idx==15:modes.append(('LureGreet',1.8))
 for mode,dur in modes:action(mode,dur,lambda n,u,a,q,k,mode=mode:overlay(n,u,a,q,k,mode))
 rig.animation_data.action=None
 for name,ac,start,end in tracks:
    tr=rig.animation_data.nla_tracks.new();tr.name=name;st=tr.strips.new(name,start,ac);st.name=name;tr.mute=True
 rig.animation_data.action=original;SC.frame_start=1;SC.frame_end=73;SC.render.fps=24;SC.frame_set(1)
 B.ops.object.select_all(action='DESELECT');rig.select_set(True);obj.select_set(True);B.context.view_layer.objects.active=rig
 B.ops.wm.save_as_mainfile(filepath=str(OUT/'Blend'/(KEY+'.blend')),compress=True)
 rig.animation_data.action=None
 for tr in rig.animation_data.nla_tracks:tr.mute=False
 dest=OUT/'GLB'/(KEY+'.glb')
 B.ops.export_scene.gltf(filepath=str(dest),use_selection=True,export_animation_mode='NLA_TRACKS',export_frame_range=False,export_anim_slide_to_zero=True)
 promote(dest)
 manifest.append({'file':dest.name,'speciesIndex':idx,'clips':[x[0] for x in tracks],'rigBones':len(rig.data.bones),'vertices':len(obj.data.vertices)})
 print('BATCH',KEY, len(tracks),'clips',flush=True)
for idx in range(16):
 B.ops.wm.open_mainfile(filepath=str(ORIG),load_ui=False,use_scripts=False)
 process(idx)
 (OUT/'manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf8')
print('COMPLETE',len(manifest))

