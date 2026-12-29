from pathlib import Path
import json,shutil
P=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets');d=P/'ReleaseCandidate';f=d/'src'/'CreatureAssetRenderer.cs';s=f.read_text('utf-8-sig')
s=s.replace('if(!assetPreviewOnly)return null;','if(!assetPreviewOnly||animal||k==29||k==46||k==51)return null; // no approved new design for these current IDs')
s=s.replace('"visible_assets="+successes+"\\nfull_tank_frames="','"visible_assets="+successes+"\\nnew_assets="+loadedAssets.Count+"\\nlegacy_fallback="+(61-loadedAssets.Count)+"\\nfull_tank_frames="')
f.write_text(s,encoding='utf8')
excluded={'30_HalfFace','47_Singer','52_Farewell'}
rsp=[]
for x in sorted((P/'Runtime').glob('*.pgl')):
 if x.stem.startswith('P') or x.stem in excluded:continue
 rsp.append('/resource:"..\\Runtime\\'+x.name+'",creature.'+x.name)
for x in sorted((P/'BaseColor').glob('*_BC.png')):
 k=x.stem[:-3]
 if k.startswith('P') or k in excluded:continue
 rsp.append('/resource:"..\\BaseColor\\'+x.name+'",creature.'+x.name)
assert len(rsp)==100,len(rsp)
(d/'creature_resources.rsp').write_text('\n'.join(rsp)+'\n',encoding='utf8')
print('Selective candidate: 50 independent fish + 11 original fallbacks; 9 reference-only assets excluded.')

