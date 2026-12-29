import bpy as B, numpy as np, math, json, sys
from pathlib import Path
P=Path(__file__).resolve().parents[1]
out=[]
def sample(r,o,ac,f):
 r.animation_data.action=ac
 if ac.slots:r.animation_data.action_slot=ac.slots[0]
 B.context.scene.frame_set(int(f),subframe=f-int(f))
 dg=B.context.evaluated_depsgraph_get()
 e=o.evaluated_get(dg);m=e.to_mesh()
 pos=np.empty((len(m.vertices),3),np.float32);m.vertices.foreach_get('co',pos.ravel())
 m.calc_loop_triangles()
 tris=np.empty(len(m.loop_triangles)*3,np.int32);m.loop_triangles.foreach_get('vertices',tris);tris=tris.reshape(-1,3)
 q=pos[tris]
 areas=np.linalg.norm(np.cross(q[:,1]-q[:,0],q[:,2]-q[:,0]),axis=1)*.5
 e.to_mesh_clear()
 return pos, int((areas<1e-10).sum())
files=[f for f in sorted((P/'GLB').glob('*.glb')) if not f.stem.startswith('P') and f.stem not in ('30_HalfFace','47_Singer','52_Farewell')]+sorted((P/'ReferenceCandidates'/'GLB').glob('*.glb'))
for f in files:
 try:
  B.ops.wm.read_factory_settings(use_empty=True)
  B.context.scene.render.fps=24
  B.ops.import_scene.gltf(filepath=str(f))
  rig=next(o for o in B.context.scene.objects if o.type=='ARMATURE')
  ob=next(o for o in B.context.scene.objects if o.type=='MESH' and any(m.type=='ARMATURE' for m in o.modifiers))
  for tr in rig.animation_data.nla_tracks:tr.mute=True
  clips=[];issues=[]
  for ac in B.data.actions:
   lo,hi=ac.frame_range[:];frames=[lo,lo+(hi-lo)*.25,lo+(hi-lo)*.5,lo+(hi-lo)*.75,hi]
   values=[sample(rig,ob,ac,fr) for fr in frames]
   base=values[0][0]
   if not all(np.all(np.isfinite(v)) for v,d in values):issues.append(ac.name+' nonfinite positions')
   seam=float(abs(values[-1][0]-base).max());motion=max(float(abs(v-base).max()) for v,d in values)
   deg=max(d for v,d in values)
   if seam>1e-4:issues.append(ac.name+' seam '+str(seam))
   if motion<.001:issues.append(ac.name+' silent deformation')
   if deg>values[0][1]+4:issues.append(ac.name+' new collapsed triangles '+str(deg-values[0][1]))
   ext0=np.maximum(base.max(0)-base.min(0),.002);maxextent=max(float(np.max((v.max(0)-v.min(0))/ext0)) for v,d in values)
   if maxextent>2.3:issues.append(ac.name+' extreme bounds '+str(maxextent))
   clips.append(dict(name=ac.name,samples=len(values),vertexLoopError=seam,peakLocalDeformation=motion,maxCollapsedTriangles=deg,relativeBoundsMax=maxextent))
  item=dict(file=f.name,clips=clips,importedVertices=len(ob.data.vertices),joints=len(rig.data.bones),issues=issues)
 except Exception as e:
  item=dict(file=f.name,issues=[str(e)],clips=[]);print('FAILED',f.name,str(e),flush=True)
 out.append(item);(P/'review'/'approved_blender_roundtrip.json').write_text(json.dumps(out,indent=2,ensure_ascii=False),encoding='utf8')
 print('ROUNDTRIP',f.name,len(item['clips']),len(item['issues']),item['issues'][:2],flush=True)
print('TOTAL',len(out),sum(len(x['clips']) for x in out),sum(len(x['issues']) for x in out),flush=True)


