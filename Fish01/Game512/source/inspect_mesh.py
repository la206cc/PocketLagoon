import bpy as B,bmesh,sys
from pathlib import Path
from mathutils.bvhtree import BVHTree
from collections import Counter
sc=B.context.scene
P=Path(B.data.filepath).parent
def inspect(ob,frame):
    ev=ob.evaluated_get(B.context.evaluated_depsgraph_get())
    bm=bmesh.new();bm.from_mesh(ev.data);bm.verts.ensure_lookup_table();bm.faces.ensure_lookup_table()
    isl={};labels={};groups=[]
    for v in bm.verts:
        if v.index in isl:continue
        i=len(groups);ids=[v];vs=set()
        while ids:
            a=ids.pop()
            if a.index in vs:continue
            vs.add(a.index);isl[a.index]=i
            ids.extend(e.other_vert(a) for e in a.link_edges)
        groups.append(vs)
        labels[i]=str(i)+'_'+ob.vertex_groups[max(ob.data.vertices[min(vs)+min(3,len(vs)-1)].groups,key=lambda g:g.weight).group].name
    tree=BVHTree.FromBMesh(bm);bad=Counter();pair=set()
    for i,j in tree.overlap(tree):
        if j<=i:continue
        a,b=bm.faces[i],bm.faces[j]
        c,d=isl[a.verts[0].index],isl[b.verts[0].index]
        if c==d:
            if not set(a.verts)&set(b.verts):bad[labels[c]]+=1
        else:pair.update([c,d])
    loose=[labels[i] for i in range(len(groups)) if i not in pair]
    if bad or loose:print(ob.name[:2],frame,dict(bad),loose)
    bm.free()
for frame in range(1,49):
    sc.frame_set(frame)
    for ob in sc.objects:
        if ob.type=='MESH':inspect(ob,frame)


