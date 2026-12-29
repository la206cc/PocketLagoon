import bpy as B, json
from pathlib import Path
P=Path(__file__).resolve().parents[1]
for key,prefixes in [('53_SheerGown',('Gown','Caudal','Ribbon','Wing')),('P01_Jelly',('Bell','Tentacle'))]:
 B.ops.wm.open_mainfile(filepath=str(P/'Blend'/(key+'.blend')),load_ui=False,use_scripts=False)
 ob=next(o for o in B.context.scene.objects if o.type=='MESH' and o.parent and o.parent.type=='ARMATURE')
 names={g.index:g.name for g in ob.vertex_groups}
 uv=ob.data.uv_layers.active.data
 out=[]
 for poly in ob.data.polygons:
  if not all(any(names[g.group].startswith(prefixes) and g.weight>.07 for g in ob.data.vertices[v].groups) for v in poly.vertices):continue
  name=next((names[g.group] for v in poly.vertices for g in ob.data.vertices[v].groups if names[g.group].startswith(prefixes)),None)
  alpha=158 if name and name.startswith(('Bell','Gown')) else 191
  out.append({'alpha':alpha,'uv':[[float(uv[l].uv.x),float(uv[l].uv.y)] for l in poly.loop_indices]})
 (P/'review'/(key+'_alpha_uv.json')).write_text(json.dumps(out),encoding='utf8')
 print(key,len(out),flush=True)

