from pathlib import Path
import json, csv, shutil, struct, math, re
P=Path(__file__).resolve().parents[1];ROOT=P.parent
catalog_path=P/'creature_catalog.json';cat=json.loads(catalog_path.read_text('utf8'));rows=cat['creatures']
missing={29:'未见新版造型图',46:'未见新版造型图',51:'水袖与送行名称不一致，等待确认对应关系'}
approved=[];drafts=[]
for c in rows:
 k=c['sourceKey'];i=c.get('fishKind');p=c.get('partnerIndex')
 if p is not None:reason='伙伴未提供新版造型图'
 elif i in missing:reason=missing[i]
 else:reason=None
 if reason:
  c['designStatus']='pending_reference_or_name';c['reason']=reason;c['releaseModel']=None;c['integrationStatus']='keep_original_game_model';drafts.append(c)
 else:
  c['designStatus']='reference_matched';c['releaseModel']='GLB/'+k+'.glb';c['integrationStatus']='selective_candidate';c['runtime']='Runtime/'+k+'.pgl';approved.append(c)
assert len(approved)==50 and len(drafts)==11
geo=json.loads((P/'review'/'approved_geometry_check.json').read_text('utf8'))
rt=json.loads((P/'review'/'approved_blender_roundtrip.json').read_text('utf8'))
geom={x['key']:x for x in geo};roundtrip={Path(x['file']).stem:x for x in rt}
assert len(geo)==len(rt)==59
assert not any(x['flagFrames'] for x in geo)
assert not any(x['issues'] for x in rt)
for c in approved:
 k=c['sourceKey'];c['geometrySamples']=geom[k]['samples'];c['roundtripSamples']=sum(a['samples'] for a in roundtrip[k]['clips'])
 c['resourcePolicy']='independent_mesh_skin_animation_texture'
 c['referenceSheet']=1 if c['fishKind']<16 else 2 if c['fishKind']<32 else 3 if c['fishKind']<48 else 4
# Re-use the structural checker for reference-only assets.
code=(P/'source'/'validate_catalog.py').read_text(encoding='utf-8-sig');fn=code[code.index('def readasset('):code.index('stats={')]
scope=P/'ReferenceCandidates'
context=dict(json=json,struct=struct,math=math,P=scope)
exec(fn,context)
rs=[context['readasset'](p) for p in sorted((scope/'GLB').glob('*.glb'))]
assert len(rs)==9 and not any(x['errors'] for x in rs),[(x['file'],x['errors']) for x in rs if x['errors']]
(scope/'review'/'structural_validation.json').write_text(json.dumps(rs,ensure_ascii=False,indent=2),encoding='utf8')
references=json.loads((scope/'review'/'new_manifest.json').read_text('utf8'))
aliases={}
for c in references:
 k=c['key'];c['designStatus']='reference_only_not_in_game';c['geometrySamples']=geom[k]['samples'];c['roundtripSamples']=sum(a['samples'] for a in roundtrip[k]['clips']);c['resourcePolicy']='independent_mesh_skin_animation_texture'
 if c['name']=='水袖':c['possibleExistingName']='送行';c['mappingConfirmed']=False
cat['state']='59 referenced asset models; 50 map to existing fish, 9 reference-only; 11 existing keep original'
cat['resourcePolicy']='all models remain independent; no mesh or clip deduplication'
cat['referenceOnly']=references
cat['approvedCount']=len(approved);cat['pendingCount']=len(drafts)
cat['referenceOnlyCount']=len(references)
# Keep provisional models in a separate folder; never include them in the candidate build.
D=P/'DraftOnly';D.mkdir(exist_ok=True)
for folder in ('GLB','Blend','BaseColor','Runtime','review'):(D/folder).mkdir(exist_ok=True)
for c in drafts:
 k=c['sourceKey']
 for folder,filename in [('GLB',k+'.glb'),('Blend',k+'.blend'),('BaseColor',k+'_BC.png'),('Runtime',k+'.pgl'),('review',k+'.png')]:
  a=P/folder/filename;b=D/folder/filename
  assert a.resolve().is_relative_to(P.resolve()) and b.resolve().is_relative_to(D.resolve())
  if a.is_file() and not b.exists():shutil.move(str(a),str(b))
  elif not b.is_file():raise FileNotFoundError(a)
 c['model']='DraftOnly/GLB/'+k+'.glb';c['blend']='DraftOnly/Blend/'+k+'.blend';c['baseColor']='DraftOnly/BaseColor/'+k+'_BC.png'
for pattern in ('图鉴总览_*.png','动作预览_*.gif'):
 for a in (P/'review').glob(pattern):
  b=D/'review'/a.name
  if not b.exists():shutil.move(str(a),str(b))
cat['creatures']=sorted(rows,key=lambda x:(x.get('partnerIndex') is not None,x.get('fishKind',x.get('partnerIndex'))))
catalog_path.write_text(json.dumps(cat,ensure_ascii=False,indent=2),encoding='utf8')
sort=lambda x:(x.get('partnerIndex') is not None,x.get('fishKind',x.get('partnerIndex')))
with (P/'设计覆盖清单.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.writer(f);w.writerow(['类型','游戏ID','名称','状态','原因/已确认设计图','模型路径','发布策略'])
 for c in sorted(rows,key=sort):
  w.writerow(['伙伴' if c.get('partnerIndex') is not None else '小鱼',c['id'],c['displayName'],c['designStatus'],c.get('reason','tex/'+str(c.get('referenceSheet'))+'.png'),c['model'],c['integrationStatus']])
 for c in references:w.writerow(['参考新增','无',c['name'],c['designStatus'],'tex/4.png','ReferenceCandidates/GLB/'+c['key']+'.glb','不加入当前游戏'])
missing_fish=[c['displayName'] for c in drafts if c.get('fishKind') in (29,46)]
pending_partners=[c['displayName'] for c in drafts if c.get('partnerIndex') is not None]
doc=['# 未有明确新版造型的生物清单','','对照当前游戏的 Garden.Styles / Reef.reefNames 与项目 tex/1.png—4.png。','',
'## 待设计（明确 10 个）','- 小鱼：'+'、'.join(missing_fish)+'。','- 伙伴（8 种）：'+'、'.join(pending_partners)+'。','',
'## 待确认（1 个）','- 送行：新版图有水袖，名称不同。水袖已经作为独立参考模型制作，未擅自映射。','',
'目前共 11 个游戏内生物保留旧模型。此前为技术试验生成的临时稿已放入 DraftOnly，不算新设计验收通过，也不进入候选 EXE。','',
'## 另列：新版参考图有设计、当前游戏无明确 ID（9 个）','- '+'、'.join(c['name'] for c in references)+'。','已建立独立 ReferenceCandidates 资源，仅供后续选择及配置，不增加当前游戏的品种、价格、繁育或其他系统。','',
'## 本批','- 现有游戏鱼：50 款独立模型，均有对应新版造型。','- 新版图参考新增：9 款独立模型。','- 游戏仍有 53 鱼 + 8 伙伴，共 61 种；未修改现有规则或把草稿加入游戏。']
(P/'待新版造型清单.md').write_text('\n'.join(doc),encoding='utf8')
print('approved',len(approved),'draft only',len(drafts),'reference only',len(references),'geometry',sum(x['samples'] for x in geo),'roundtrip clips',sum(len(x['clips']) for x in rt))

