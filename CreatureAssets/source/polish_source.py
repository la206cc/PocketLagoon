from pathlib import Path
import re
p=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\source\creatures.py')
s=p.read_text(encoding='utf-8-sig')
backup=p.with_name('creatures_v1.py')
if not backup.exists(): backup.write_text(s,encoding='utf8')
def rep(a,b):
 global s
 if a not in s:raise AssertionError(a[:100])
 s=s.replace(a,b)
def between(a,b,c):
 global s
 i=s.index(a);j=s.index(b,i);s=s[:i]+c+'\n'+s[j:]
# Improve organic outline and painterly detail from tex reference sheets, while retaining one atlas.
between('def fish_profile(', 'def factory_fish(', '''def fish_profile(L,W,H,shape):
 global prof,X,Y,Z,M,ar,depth,spineSteps
 tpl=roundfish if shape in ('rabbit','bighead','forehead','cheeks','cloud','monk','bigeye','tinyfins','palm','blob','shellfish') else angel if shape in ('tallsail','flounder','disk') else shark if shape in ('eel','ribbon','catfish','sixleg','dragon','leafdragon','flying','hourglass','hammer','oarfish') else bean
 pr=np.array(tpl,dtype='f').copy()
 # Keep the original sample's strong, blunt nose and soft caudal taper.
 pr[:,0]=(pr[:,0]-(pr[0,0]+pr[-1,0])/2)/(pr[0,0]-pr[-1,0])*2*L
 pr[:,1]*=W/pr[:,1].max();pr[:,2]*=H/pr[:,2].max();pr[:,3]*=H
 if shape=='box':
  ts=np.linspace(0,1,17);r=np.sin(pi*ts)**.28*(1-.75*sm(.62,1,ts));r[0]=r[-1]=0
  pr=np.array([L*(1-2*ts),W*r,H*r,np.zeros_like(r)],dtype='f').T
 if shape=='hourglass':
  q=np.linspace(0,1,len(pr));pr[:,1:3]*=(1-.22*np.exp(-((q-.51)/.14)**2))[:,None]
 prof=pr;X,Y,Z,M=prof.T;depth=max(Z)
 ar=np.cumsum([0]+[.55*abs(a[0]-b[0])+.45*np.linalg.norm((a-b)[:3]*[1,.61,.8]) for a,b in zip(prof,prof[1:])]);ar/=ar[-1]
 bones['Body']=(V((.28*L,0,0)),V((-.28*L,0,0)),'Root')
 bones['Head']=(V((.28*L,0,0)),V((.91*L,0,0)),'Body')
 bone('Spine',(-.28*L,0,0),(-.65*L,0,0),'Body')
 bone('Peduncle',(-.65*L,0,0),(-.94*L,0,0),'Spine')
 spineSteps=[('Head','Body',.52*L,.04*L),('Body','Spine',-.08*L,-.55*L),('Spine','Peduncle',-.58*L,-.88*L)]
def surface_eyes(x,z,r):
 for side in (-1,1):
  n='Eye.L' if side>0 else 'Eye.R';center=surface(x,z,side);bone(n,center,center+V((0,0,.18)),'Head')
  start=len(pts);eye(x,z,r,side)
  for i in range(start,len(pts)):weights[i]=one(n)
''')
rep("r=mix(r,'fff3de',.13*glow(u,v,.22,.64,.38,.18))","r=mix(r,'fff3de',.23*glow(u,v,.22,.64,.34,.18));r=mix(r,'F38A97',.39*glow(u,v,.22,.42,.115,.085))")
rep("line*(.43 if pattern!='grid' else .5)","line*(.72 if pattern!='grid' else .72)")
rep("r=tint(r,1-.055*np.exp", "r=tint(r,1-.085*np.exp")
rep("r=tint(r,.96+.095*np.sin(s*pi*(9 if kind.startswith('Caudal') else 6))**2)","r=tint(r,.86+.22*np.sin(s*pi*(9 if kind.startswith('Caudal') else 6))**2);r=mix(r,pal[2],.19*sm(.78,.99,t))")
# Add curved fin edge and stronger ray detail; shared boundaries remain manifold.
rep("p=ra.lerp(ed,t)+axis*(side*thick*sin(pi*t)**.65*sin(pi*s)**.65)","p=ra.lerp(ed,t)+axis*(side*thick*sin(pi*t)**.65*sin(pi*s)**.65);p+=(ed-ra).normalized()*(.025*sin(s*9*pi)*t**2 if name.startswith(('Caudal','Sail','Gown')) else .010*sin(s*6*pi)*t**2)")
# Enlarge eyes of fish, use the first batch's radial iris and eyelid surface.
rep("if shape=='ray':\n  eyex=.56*L;ey=.40*W;ez=.87*H;r=max(.093,.24*H);add_eyes(eyex,ey,ez,r)","if shape=='ray':\n  eyex=.58*L;ey=.44*W;ez=.86*H;r=max(.14,.37*H);add_eyes(eyex,ey,ez,r)")
rep("elif shape=='flounder':\n  add_eyes(.62*L,.33*W,.85*H,.12)\n elif shape=='bigeye':\n  x=.52*L;r=min(W,H)*.46;z=.05*H;y=abs(surface(x,z,1).y);add_eyes(x,y,z,r)","elif shape=='flounder':\n  surface_eyes(.55*L,.20*H,max(.12,min(W,H)*.40))\n elif shape=='bigeye':\n  surface_eyes(.52*L,.12*H,min(W,H)*.51)")
rep("r=max(.085,min(W,H)*(.34 if shape in ('monk','rabbit','cheeks','sleep','shy') else .245))\n  add_eyes(x,y,z,r)","r=max(.105,min(W,H)*(.40 if shape in ('monk','rabbit','cheeks','sleep','shy','bighead','forehead','palm','blob','shellfish','strong') else .36));\n  if shape=='box':add_eyes(x,y,z,r)\n  else:surface_eyes(x,z,r)")
# Correct relative proportions and tail widths on the feature-led shapes.
rep("if shape in ('ray','flounder','rock'):", "if shape in ('ray','rock'):")
rep("if shape in ('ray','flounder'):tailL=.52;tailH=.15","if shape in ('ray','rock','disk'):tailL=.32;tailH=.21\n if shape in ('eel','ribbon','streamer'):tailL=.34;tailH=.14+.17*H")
rep("if shape in ('butterfly','phoenix','veil'):e=[(tx-tailL*.21,0,tailH*.37),(tx-tailL*.64,0,tailH*1.28),(tx-tailL*1.14,0,tailH*.8),(tx-tailL*.70,0,.06),(tx-tailL*1.14,0,-tailH*.8),(tx-tailL*.64,0,-tailH*1.28),(tx-tailL*.21,0,-tailH*.37)]","if shape in ('butterfly','phoenix','veil'):e=[(tx-tailL*.20,0,tailH*.52),(tx-tailL*.55,0,tailH*1.22),(tx-tailL*1.04,0,tailH*1.09),(tx-tailL*1.25,0,tailH*.60),(tx-tailL*.98,0,0),(tx-tailL*1.25,0,-tailH*.60),(tx-tailL*1.04,0,-tailH*1.09),(tx-tailL*.55,0,-tailH*1.22),(tx-tailL*.20,0,-tailH*.52)]")
rep("if shape not in ('tinyfins','eel','rock','monk','flounder'):","if shape not in ('tinyfins','eel','rock','monk','disk','ribbon','streamer','whale'):")
rep("span=.94 if shape=='flying' else .55 if shape in ('leafdragon','dragon') else .23 if shape=='tinyfins' else .40","span=1.35 if shape=='flying' else .55 if shape in ('leafdragon','dragon') else .16 if shape in ('tinyfins','eel','rock','disk','ribbon','streamer','monk') else .40")
# Softer shading than generic plastic. Keep source base-color chart at 512.
rep("mat=atlas()\n mesh=", "mat=atlas();mat.node_tree.nodes.get('Principled BSDF').inputs['Roughness'].default_value=.56\n mesh=")
# Color / proportions updated against the four provided reference boards, no live gameplay changes.
rep("partners=[","overrides={'ButterflyGoldfish':('F78C64','CB4E43','FFF1E3',1.01,.63,.70),'MoonRabbit':('F2C4D8','A98EC9','FFF1F6',.88,.54,.70),'RoundCake':('F1D7A0','BE986D','FFF3D3',.88,.73,.32),'Crooked':('B394D3','735AA1','E8D0EE',.91,.37,.75),'BigHead':('91B1BF','5C788F','E7F1E9',1.02,.69,.72),'GrayRock':('C1A076','78654F','E2C493',.89,.67,.62),'GardenEel':('DCC28D','9B8152','FFF0CC',1.77,.16,.18),'LuoHan':('F7A84F','D36431','FBEAB6',.93,.58,.70),'LittleCloud':('F7B95C','DA8746','FFF0C9',.86,.52,.61),'Nessie':('83BB70','3E8062','EFF1B9',1.03,.48,.48),'Ranyu':('77BA77','377B58','DDF2B0',1.25,.44,.43),'Hiccup':('FFF0DC','F2CBAC','FFE8C8',.84,.68,.78),'Jealous':('EC719E','AE3868','FFD6E5',.81,.35,.69),'Daydream':('7197B0','405D7C','DDE8EF',.98,.57,.61),'BigTimid':('364957','202F40','9FB9C7',1.15,.68,.66),'Hourglass':('E5C98E','89683C','FFF0C7',1.45,.36,.38),'SheerGown':('F1B6AB','80C8CF','FFF2DB',.92,.43,.56)}\npartners=[")
rep("code,name,kind,c0,c1,c2,pattern,layer,gesture,L,W,H,voice=row","code,name,kind,c0,c1,c2,pattern,layer,gesture,L,W,H,voice=row\n  c0,c1,c2,L,W,H=overrides.get(code,(c0,c1,c2,L,W,H))")
rep("if k in done and (P/'GLB'/(k+'.glb')).exists():continue","if k in done and (P/'GLB'/(k+'.glb')).exists() and 'force' not in args:continue\n if k in done:manifest[:]=[x for x in manifest if x['key']!=k]")
rep("B.ops.wm.read_factory_settings(use_empty=True);sc=B.context.scene;","B.ops.wm.read_factory_settings(use_empty=True);B.context.preferences.filepaths.save_version=0;sc=B.context.scene;")
p.write_text(s,encoding='utf8')
print('Polish pass source revised')

