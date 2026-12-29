import bpy as B,bmesh,json,sys
from mathutils.bvhtree import BVHTree
from collections import Counter,defaultdict
from pathlib import Path
P=Path(__file__).resolve().parents[1]
for key in ['14_Halfmoon','25_RoundCake','28_GrayRock','29_GardenEel','39_Mermaid','52_Farewell','53_SheerGown']:
 B.ops.wm.open_mainfile(filepath=str(P/'Blend'/(key+'.blend')),load_ui=False,use_scripts=False)
 ob=next(o for o in B.context.scene.objects if o.type=='MESH' and o.parent and o.parent.type=='ARMATURE')
 rig=ob.parent
 for tr in rig.animation_data.nla_tracks:tr.mute=True
 for frame in (1,13,25):
  B.context.scene.frame_set(frame);ev=ob.evaluated_get(B.context.evaluated_depsgraph_get());bm=bmesh.new();bm.from_mesh(ev.data);bm.verts.ensure_lookup_table();bm.faces.ensure_lookup_table()
  isl={};groups=[];labels={}
  for v in bm.verts:
   if v.index in isl:continue
   i=len(groups);ids=[v];vs=set()
   while ids:
    a=ids.pop()
    if a.index in vs:continue
    vs.add(a.index);isl[a.index]=i;ids.extend(e.other_vert(a) for e in a.link_edges)
   groups.append(vs)
   pos=[ob.data.vertices[n].co for n in vs];cen=tuple(round(sum(v[k] for v in pos)/len(pos),2) for k in range(3))
   labels[i]=str(i)+'_'+ob.vertex_groups[max(ob.data.vertices[min(vs)+min(3,len(vs)-1)].groups,key=lambda g:g.weight).group].name+'_'+str(len(vs))+'_'+str(cen)
  tree=BVHTree.FromBMesh(bm);bad=Counter()
  for i,j in tree.overlap(tree):
   if j<=i:continue
   a,b=bm.faces[i],bm.faces[j];c,d=isl[a.verts[0].index],isl[b.verts[0].index]
   if c==d and not set(a.verts)&set(b.verts):bad[labels[c]]+=1
  print(key,frame,dict(bad),flush=True);bm.free()

