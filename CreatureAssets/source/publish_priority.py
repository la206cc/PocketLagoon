from pathlib import Path
import json,zipfile,shutil,struct
p=Path(__file__).resolve().parents[1];stage=p/'Priority'
ns={'__file__':str(p/'source/bake_school.py')}
exec((p/'source/bake_school.py').read_text('utf8').replace("/'Rework'","/'Priority'"),ns)
cat=json.loads((p/'creature_catalog.json').read_text('utf8'))
rows={r.get('sourceKey'):r for r in cat['creatures']}
rows.update({r['key']:r for r in cat['referenceOnly']})
files=[];report={}
for f in sorted(stage.rglob('*.glb')):
 b=f.read_bytes();j=json.loads(b[20:20+struct.unpack_from('<I',b,12)[0]])
 r=rows[f.stem];prim=j['meshes'][0]['primitives'][0]
 assert len(j['images'])==len(j['materials'])==len(j['skins'])==len(j['meshes'])==1
 assert set(r['clips'])=={clip['name'] for clip in j['animations']}
 assert 'WEIGHTS_1' not in prim['attributes']
 root=f.parent.parent
 tex=root/'BaseColor'/(f.stem+'_BC.png')
 assert struct.unpack_from('>II',tex.read_bytes(),16)==(512,512)
 files.extend([f,tex,root/'Blend'/f.with_suffix('.blend').name])
 tri=j['accessors'][prim['indices']]['count']//3;nv=j['accessors'][prim['attributes']['POSITION']]['count'];nb=len(j['skins'][0]['joints'])
 r.update(triangles=tri,geometrySamples=0,roundtripSamples=0,verification='blender_gallery_and_asset_headers')
 if f.stem.startswith('C'):r.update(bones=nb,vertices=nv,status='revised_preview')
 else:
  r.update(boneCount=nb,integrationStatus='revised_assets_only')
  files.append(root/'Runtime'/f.with_suffix('.pgl').name)
 report[f.stem]=dict(triangles=tri,glbVertices=nv,joints=nb,actions=len(j['animations']))
assert len(files)==35 and all(f.is_file() and (p/f.relative_to(stage)).is_file() for f in files)
with zipfile.ZipFile(stage/'Previous09.zip','x') as z:
 for f in files:
  rel=f.relative_to(stage);z.write(p/rel,str(rel))
 z.write(p/'creature_catalog.json','creature_catalog.json')
for f in files:shutil.copy2(f,p/f.relative_to(stage))
(stage/'stats.json').write_text(json.dumps(report,indent=2),'utf8')
(p/'creature_catalog.json').write_text(json.dumps(cat,ensure_ascii=False,indent=2),'utf8')
print('Synced',len(files),'files')
