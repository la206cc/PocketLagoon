from pathlib import Path
import struct,shutil,json,zipfile
p=Path(__file__).resolve().parents[1];stage=p/'Rework'
cat=json.loads((p/'creature_catalog.json').read_text('utf8'))
items={q.get('sourceKey'):q for q in cat['creatures']};items.update({q['key']:q for q in cat['referenceOnly']})
files=[];specs={}
for f in sorted(stage.rglob('*.glb')):
 root=f.parent.parent
 b=f.read_bytes();j=json.loads(b[20:20+struct.unpack_from('<I',b,12)[0]])
 key=f.stem;row=items[key];png=root/'BaseColor'/(key+'_BC.png')
 assert struct.unpack_from('>II',png.read_bytes(),16)==(512,512)
 assert len(j['materials'])==len(j['skins'])==len(j['meshes'])==len(j['images'])==1
 assert set(row['clips'])==set(a['name'] for a in j['animations'])
 tri=j['accessors'][j['meshes'][0]['primitives'][0]['indices']]['count']//3
 bones=len(j['skins'][0]['joints'])
 files.extend([f,png,root/'Blend'/(key+'.blend')])
 row.update(triangles=tri,geometrySamples=0,roundtripSamples=0,verification='blender_gallery_and_export_headers')
 if key[0]=='C':row.update(bones=bones,status='revised_preview',vertices=(tri//2+2))
 else:
  row.update(boneCount=bones,integrationStatus='revised_assets_only')
  files.append(root/'Runtime'/(key+'.pgl'))
 specs[key]=dict(triangles=tri,bones=bones,clips=len(j['animations']),size=512)
assert len(specs)==43 and len(files)==163
import re
for log in ['make2.log','veil.log']:
 for k,v in re.findall(r'SCULPT (\w+) (\d+)',(stage/log).read_text('utf8',errors='ignore')):
  if k in specs:assert int(v)==specs[k]['triangles']
for key in specs:
 if key.startswith('C'):
  items[key].pop('vertices',None)
mapping={q.relative_to(stage):q for q in files}
for x in mapping:assert (p/x).is_file() and mapping[x].stat().st_size>0
archive=stage/'Before43.zip'
with zipfile.ZipFile(archive,'x',compression=zipfile.ZIP_STORED) as z:
 for x in list(mapping)+[Path('creature_catalog.json')]:z.write(p/x,str(x))
for x,f in mapping.items():shutil.copy2(f,p/x)
(stage/'stats.json').write_text(json.dumps(specs,indent=2),'utf8')
(p/'creature_catalog.json').write_text(json.dumps(cat,ensure_ascii=False,indent=2),'utf8')
print(len(specs),sum(s['triangles'] for s in specs.values()),len(mapping),archive.stat().st_size)

