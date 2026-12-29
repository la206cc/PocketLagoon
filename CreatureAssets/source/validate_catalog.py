import json,struct,pathlib,math,re,sys
P=pathlib.Path(__file__).resolve().parents[1];ROOT=P.parent
rows=[]
first=json.loads((P/'review'/'first_manifest.json').read_text(encoding='utf-8-sig'))
new=json.loads((P/'review'/'new_manifest.json').read_text(encoding='utf-8-sig'))
source=(ROOT/'src'/'Garden.cs').read_text(encoding='utf-8-sig'); names=re.findall(r'"([^"]+)"',re.search(r'Styles=\{(.*?)\}',source,re.S).group(1))
voice_src=(ROOT/'src'/'FishPersonality.cs').read_text(encoding='utf-8-sig')
voices=re.findall(r'"([^"]+)"',re.search(r'voices=\{(.*?)\}',voice_src,re.S).group(1))
reef=(ROOT/'src'/'Reef.cs').read_text(encoding='utf-8-sig')
partners=re.findall(r'"([^"]+)"',re.search(r'reefNames=\{(.*?)\}',reef,re.S).group(1))
prices=[int(x) for x in re.search(r'PartnerPrices=\{(.*?)\}',reef,re.S).group(1).split(',')]
psrc=(ROOT/'src'/'FishActivities.cs').read_text(encoding='utf-8-sig')
profs={n:[float(i) for i in v.split(',')] for n,v in re.findall(r'FishProfile (\w+)=new FishProfile\(([^)]+)\)',psrc)}
raw=re.search(r'fishProfiles=\{(.*?)\};',psrc,re.S).group(1)
tokens=re.findall(r'new FishProfile\([^)]*\)|\b\w+\b',raw)
fields=['minY','maxY','homeW','homeH','explore','rest','patrol','plantLove','depthMin','depthMax','restMin','restMax']
profiles=[]
for t in tokens:
 v=profs.get(t)
 if v is None:v=[float(x) for x in t[t.index('(')+1:-1].split(',')]
 profiles.append(dict(zip(fields,v)))
assert len(names)==len(voices)==len(profiles)==53,(len(names),len(voices),len(profiles))
assert len(partners)==len(prices)==8
firstSpecial={11:('Inflate','happy'),13:('DisplayFins','visitorNearby'),14:('Yawn','longIdle'),15:('LureGreet','nightCursor')}
runtimeEffects={6:'DailyHeartBubble',15:'LureLight',16:'SandParticles',20:'StarLight',23:'AuroraTint',26:'Bubble',27:'HideAsRock',28:'EelBodyRise',29:'OcclusionByPlant',30:'SurfaceFlight',31:'Ripple',32:'GlassKissMark',33:'DailyFlowerAndPetals',34:'DreamBubble',35:'ReflectionPose',36:'CloudLight',37:'MoodColorWave',38:'TearPearl',39:'NightEyeLight',40:'PeekAboveWater',41:'SixFootLights',42:'HiccupBubble',43:'TailTickle',44:'JealousReaction',45:'FlexPose',46:'SingBubble',47:'DaydreamPause',48:'HideLargeFish',49:'TwinSwap',50:'ClockTick',51:'FarewellWave',52:'TranslucentSkirt'}
def readasset(path):
 b=path.read_bytes();assert b[:4]==b'glTF'
 ln,tag=struct.unpack_from('<II',b,12);j=json.loads(b[20:20+ln]);raw=b[28+ln:];views=j['bufferViews'];acc=j['accessors']
 def val(i):
  a=acc[i];v=views[a['bufferView']];n={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']];fmt={5126:'f',5123:'H',5121:'B',5125:'I'}[a['componentType']];sz=struct.calcsize(fmt)*n;ofs=v.get('byteOffset',0)+a.get('byteOffset',0);strd=v.get('byteStride',sz);return [struct.unpack_from('<'+fmt*n,raw,ofs+q*strd) for q in range(a['count'])]
 primitive=j['meshes'][0]['primitives'][0]
 ww=val(primitive['attributes']['WEIGHTS_0']);jj=val(primitive['attributes']['JOINTS_0']);uv=val(primitive['attributes']['TEXCOORD_0']);ix=[x[0] for x in val(primitive['indices'])]
 bnd=val(primitive['attributes']['POSITION']);errors=[];notes=[]
 if not all(len(j.get(k,[]))==1 for k in ['meshes','materials','skins','textures','images']):errors.append('asset not single mesh/material/skin/image')
 if len(j['meshes'][0]['primitives'])!=1:errors.append('multiple primitives')
 maxw=max(abs(sum(w)-1) for w in ww)
 if maxw>1e-4 or 'WEIGHTS_1' in primitive['attributes'] or max(max(w) for w in jj)>=len(j['skins'][0]['joints']):errors.append('invalid skin weight')
 if not all(math.isfinite(x) for a in bnd for x in a):errors.append('nonfinite vertex')
 if any(x<0 or x>1 for w in uv for x in w):errors.append('UV outside atlas')
 deg=0
 for i in range(0,len(ix),3):
  a,b,c=(uv[ix[i+k]] for k in range(3)); ar=abs((b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0]))
  if ar<1e-10:deg+=1
 if deg:notes.append(f'{deg} tiny/degenerate UV triangles; manual/repair check')
 im=j['images'][0];v=views[im['bufferView']];buf=raw[v.get('byteOffset',0):v.get('byteOffset',0)+v['byteLength']]
 if buf[:8]!=b'\x89PNG\r\n\x1a\n' or struct.unpack_from('>II',buf,16)!=(512,512):errors.append('invalid 512 PNG')
 tex=P/'BaseColor'/(path.stem+'_BC.png')
 if not tex.is_file():errors.append('missing external texture')
 elif buf!=tex.read_bytes():notes.append('embedded PNG differs in bytes from external PNG; check dimensions/encoding')
 clips={};worst=0
 for a in j['animations']:
  mm=0;moving=0;duration=0
  for c in a['channels']:
   sa=a['samplers'][c['sampler']];vs=val(sa['output']);tim=val(sa['input']);duration=max(duration,tim[-1][0]);a0,a1=vs[0],vs[-1]
   d=max(abs(x-y) for x,y in zip(a0,a1))
   if c['target']['path']=='rotation':d=min(d,max(abs(x+y) for x,y in zip(a0,a1)))
   mm=max(mm,d)
   if any(max(abs(x-y) for x,y in zip(a0,m))>1e-4 for m in vs):moving+=1
  if mm>1e-4:errors.append('clip discontinuity '+a['name'])
  if moving==0:errors.append('no moving channels '+a['name'])
  worst=max(worst,mm);clips[a['name']]=dict(duration=round(duration,5),endpointError=round(mm,7),movingChannels=moving)
 return dict(file=path.name,bytes=path.stat().st_size,triangles=len(ix)//3,engineVertices=len(bnd),joints=len(j['skins'][0]['joints']),maxWeightError=maxw,uvDegenerateTriangles=deg,clips=clips,endpointError=worst,errors=errors,notes=notes)
stats={p.stem:readasset(p) for p in sorted((P/'GLB').glob('*.glb'))}
bykey={x['key']:x for x in new}; configs=[]
for a in first:
 k=pathlib.Path(a['file']).stem;i=a['speciesIndex'];sig,trigger=firstSpecial.get(i,('Greet','cursor_or_interaction'))
 configs.append(dict(id=f'fish:{i}',fishKind=i,displayName=names[i],sourceKey=k,voice=voices[i],gameplayProfile=profiles[i],signatureClip=sig,signatureTrigger=trigger,runtimeEffect=runtimeEffects.get(i),oldRenderer='FishRenderer.Fish',stateMap={'normal':'Swim','rest':'Idle','glide':'Glide','fast':'SwimFast','greet':'Greet','happy':'Happy','eating':'Eat','blink':'Blink','turnLeft':'TurnLeft','turnRight':'TurnRight','signature':sig}))
for a in new:
 k=a['key'];i=a['fishKind'];p=a['partnerIndex'];sig=a['signature']
 if i is not None:
  configs.append(dict(id=f'fish:{i}',fishKind=i,displayName=names[i],sourceKey=k,voice=voices[i],layer=a['layer'],gameplayProfile=profiles[i],signatureClip=sig,signatureTrigger='existing species behavior cue',runtimeEffect=runtimeEffects.get(i),oldRenderer='FishRenderer.Fish',stateMap={'normal':'Swim','rest':'Idle','glide':'Glide','fast':'SwimFast','greet':'Greet','happy':'Happy','eating':'Eat','blink':'Blink','turnLeft':'TurnLeft','turnRight':'TurnRight','signature':sig}))
 else:
  configs.append(dict(id=f'partner:{p}',partnerIndex=p,displayName=partners[p],sourceKey=k,voice=a['voice'],layer=a['layer'],pricePearls=prices[p],signatureClip=sig,signatureTrigger='existing reef interaction or routine',oldRenderer='FishRenderer.Reef',stateMap={'normal':'Idle','move':'Move','greet':'Greet','happy':'Happy','blink':'Blink','signature':sig}))
for cfg in configs:
 k=cfg['sourceKey'];v=stats[k];cfg.update(model='GLB/'+k+'.glb',blend='Blend/'+k+'.blend',baseColor='BaseColor/'+k+'_BC.png',clips=list(v['clips']),triangles=v['triangles'],boneCount=v['joints'],verification='structure_pass' if not v['errors'] else 'structure_fail')
 missing=set(cfg['stateMap'].values())-set(v['clips'])
 if missing:v['errors'].append('missing mapped clip '+str(missing));cfg['verification']='structure_fail'
 cfg['integrationStatus']='not_connected_to_live_renderer'
assert len(configs)==61 and len(stats)==61 and len(set(x['id'] for x in configs))==61,(len(configs),len(stats))
(P/'creature_catalog.json').write_text(json.dumps({'schemaVersion':1,'units':'local +X forward; glTF Y up; path motion controlled by game','state':'asset staging, not loaded by production renderer','creatures':configs},ensure_ascii=False,indent=2),encoding='utf8')
(P/'review'/'structural_validation.json').write_text(json.dumps(list(stats.values()),ensure_ascii=False,indent=2),encoding='utf8')
bad=[(x['file'],x['errors']) for x in stats.values() if x['errors']]
uv=[(x['file'],x['uvDegenerateTriangles']) for x in stats.values() if x['uvDegenerateTriangles']]
print('models',len(stats),'clips',sum(len(x['clips']) for x in stats.values()),'triangles',sum(x['triangles'] for x in stats.values()),'errors',bad,'uv',uv)

