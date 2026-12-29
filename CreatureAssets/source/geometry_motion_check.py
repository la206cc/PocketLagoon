import bpy as B, json, numpy as np
from pathlib import Path
from mathutils.bvhtree import BVHTree
from collections import defaultdict,Counter
P=Path(__file__).resolve().parents[1];rows=[]
for file in sorted((P/'Blend').glob('*.blend')):
 B.ops.wm.open_mainfile(filepath=str(file),load_ui=False,use_scripts=False)
 ob=next(o for o in B.context.scene.objects if o.type=='MESH' and o.parent and o.parent.type=='ARMATURE')
 rig=ob.parent
 for tr in rig.animation_data.nla_tracks:tr.mute=True
 # Original topology, so seams in glTF do not split adjacent geometry.
 par=list(range(len(ob.data.vertices)))
 def find(x):
  while par[x]!=x:par[x]=par[par[x]];x=par[x]
  return x
 for e in ob.data.edges:
  a,b=e.vertices;par[find(a)]=find(b)
 groups={i:find(i) for i in range(len(par))}
 labels={}
 for v in ob.data.vertices:
  if groups[v.index] not in labels and v.groups:labels[groups[v.index]]=ob.vertex_groups[max(v.groups,key=lambda g:g.weight).group].name
 ob.data.calc_loop_triangles();faces=[tuple(t.vertices) for t in ob.data.loop_triangles]
 face_sets=[set(f) for f in faces];face_groups=[groups[f[0]] for f in faces]
 checked=0;bad=[]
 tracks=[(t.name,t.strips[0].action) for t in rig.animation_data.nla_tracks if t.strips]
 for name,act in tracks:
  rig.animation_data.action=act
  if act.slots:rig.animation_data.action_slot=act.slots[0]
  lo,hi=act.frame_range[:]
  # All stored swim frames plus first/quarter/half/three-quarter/last of each other motion.
  samples=list(range(int(lo),int(hi)+1)) if name in ('Swim','Move') else [lo,(3*lo+hi)/4,(lo+hi)/2,(lo+3*hi)/4,hi]
  for fr in samples:
   B.context.scene.frame_set(int(fr),subframe=fr-int(fr))
   ev=ob.evaluated_get(B.context.evaluated_depsgraph_get());m=ev.to_mesh()
   coords=[v.co.copy() for v in m.vertices];ev.to_mesh_clear()
   tree=BVHTree.FromPolygons(coords,faces,all_triangles=True,epsilon=0)
   c=Counter()
   for i,j in tree.overlap(tree):
    if j<=i or face_groups[i]!=face_groups[j] or face_sets[i]&face_sets[j]:continue
    c[labels.get(face_groups[i],str(face_groups[i]))]+=1
   if c:bad.append({'clip':name,'frame':fr,'islands':dict(c)})
   checked+=1
 rows.append({'key':file.stem,'samples':checked,'nonAdjacentSameIslandIntersectionFrames':len(bad),'details':bad})
 (P/'review'/'geometry_motion_check.json').write_text(json.dumps(rows,indent=2,ensure_ascii=False),encoding='utf8')
 print('GEOMETRY',file.stem,checked,'samples',len(bad),'intersection flags',flush=True)
print('TOTAL',len(rows),sum(x['samples'] for x in rows),sum(x['nonAdjacentSameIslandIntersectionFrames'] for x in rows))

