import bpy as B,bmesh,json
from pathlib import Path
from mathutils.bvhtree import BVHTree
from collections import Counter
P=Path(__file__).resolve().parents[1]
skip={'30_HalfFace','47_Singer','52_Farewell'}
files=[f for f in sorted((P/'Blend').glob('*.blend')) if not f.stem.startswith('P') and f.stem not in skip]+sorted((P/'ReferenceCandidates'/'Blend').glob('*.blend'))
rows=[]
for file in files:
 B.ops.wm.open_mainfile(filepath=str(file),load_ui=False,use_scripts=False)
 ob=next(o for o in B.context.scene.objects if o.type=='MESH' and o.parent and o.parent.type=='ARMATURE');rig=ob.parent
 for tr in rig.animation_data.nla_tracks:tr.mute=True
 tracks=[(t.name,t.strips[0].action) for t in rig.animation_data.nla_tracks if t.strips]
 checked=0;bad=[]
 for name,ac in tracks:
  rig.animation_data.action=ac
  if ac.slots:rig.animation_data.action_slot=ac.slots[0]
  lo,hi=ac.frame_range[:]
  samples=list(range(int(lo),int(hi)+1)) if name=='Swim' else [lo,(3*lo+hi)/4,(lo+hi)/2,(lo+3*hi)/4,hi]
  for fr in samples:
   B.context.scene.frame_set(int(fr),subframe=fr-int(fr));ev=ob.evaluated_get(B.context.evaluated_depsgraph_get())
   bm=bmesh.new();bm.from_mesh(ev.data);bm.verts.ensure_lookup_table();bm.faces.ensure_lookup_table()
   # Use source face topology, same rule as original Fish01 (separate attached parts may overlap).
   if checked==0:
    isl={};groups=[];labels={}
    for v in bm.verts:
     if v.index in isl:continue
     i=len(groups);todo=[v];vs=set()
     while todo:
      a=todo.pop()
      if a.index in vs:continue
      vs.add(a.index);isl[a.index]=i;todo.extend(e.other_vert(a) for e in a.link_edges)
     groups.append(vs);labels[i]=ob.vertex_groups[max(ob.data.vertices[min(vs)].groups,key=lambda g:g.weight).group].name+'_'+str(len(vs))
   tr=BVHTree.FromBMesh(bm);c=Counter()
   for i,j in tr.overlap(tr):
    if j<=i:continue
    a,b=bm.faces[i],bm.faces[j];ga,gb=isl[a.verts[0].index],isl[b.verts[0].index]
    if ga==gb and not set(a.verts)&set(b.verts):c[labels[ga]]+=1
   if c:bad.append({'clip':name,'frame':fr,'islands':dict(c)})
   bm.free();checked+=1
 row=dict(key=file.stem,samples=checked,flagFrames=len(bad),details=bad)
 rows.append(row);(P/'review'/'approved_geometry_check.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf8')
 print('GEOMETRY',row['key'],checked,'flagFrames',row['flagFrames'],flush=True)
print('TOTAL',len(rows),sum(x['samples'] for x in rows),sum(x['flagFrames'] for x in rows))

