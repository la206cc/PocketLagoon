from pathlib import Path
p=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\source\creatures.py');s=p.read_text(encoding='utf8')
def rep(a,b):
 global s
 assert a in s,a[:80];s=s.replace(a,b)
def between(a,b,c):
 global s
 i=s.index(a);j=s.index(b,i);s=s[:i]+c+'\n'+s[j:]
# A monotonic, closed fin fan. Project the reference outline onto its local plane rather
# than lofting an arbitrary spline that can fold through its own root on very thin fins.
between('def fan2(', 'def paintbody(', '''def fan2(name,root,edge,axis,parent='Body',thick=.05,steps=7):
 r0,r1=map(V,root);edge=list(map(V,edge));center=(r0+r1)*.5
 U=(r1-r0).normalized();avg=sum(edge,V())/len(edge)-center
 D=avg-U*avg.dot(U)
 if D.length<.02:D=V(axis).cross(U)
 D.normalize();Nrm=U.cross(D).normalized()
 # Maximal extent and transverse flare from the supplied silhouette.
 length=max(.10,max((v-center).dot(D) for v in edge))
 low=min((v-center).dot(U) for v in edge);high=max((v-center).dot(U) for v in edge)
 half=(r1-r0).length*.5;low=min(low,-half*1.02);high=max(high,half*1.02)
 mid=center+D*length*.50;tip=center+D*length
 bone(name,center,mid,parent);tipname=name+'.Tip';bone(tipname,mid,tip,name)
 rows=steps;cols=max(16,len(edge)*2);shared={};kind=name.split('.')[0];tail=name.startswith(('Caudal','TwinTail','MerFin'))
 for side in (-1,1):
  ch=chart(245,225,lambda u,v:finpaint(u,v,kind));G=[]
  for i in range(rows+1):
   t=i/rows;row=[]
   for j in range(cols+1):
    v=j/cols;a=sin(pi*v);spread=low+(high-low)*v
    # Soft scalloped silhouettes; length always positive, width is monotone.
    stretch=length*(.33+.67*a**.62)
    if tail:stretch*=1-.20*math.exp(-((v-.50)/.16)**2)
    stretch*=1+.035*sin(v*10*pi)*a
    pos=center+U*((v*2-1)*half*(1-t)+spread*t)+D*(t*stretch)+Nrm*(side*thick*sin(pi*t)**.70*a**.70)
    wt=blend(one(parent),one(name),t/.53);wt=blend(wt,one(tipname),(t-.40)/.57)
    ij=(i,j);idx=shared.get(ij)
    if idx is None:
     idx=vert(pos,wt)
     if i in (0,rows) or j in (0,cols):shared[ij]=idx
    row.append((idx,t,v))
   G.append(row)
  quadgrid(ch,G)
''')
# Avoid root-point interpolation ending inside the tail/body and keep visible fins rounded.
rep("p=(.50*L,sg*.25*W,H*.80);path=[p,(p[0]-.06,p[1]+sg*.04,p[2]+.30),(p[0]-.14,p[1]+sg*.08,p[2]+.69),(p[0]-.18,p[1]+sg*.13,p[2]+.95)]","p=(.50*L,sg*.25*W,H*.80);path=[p,(p[0]-.06,p[1]+sg*.04,p[2]+.30),(p[0]-.14,p[1]+sg*.08,p[2]+.69),(p[0]-.17,p[1]+sg*.12,p[2]+.88),(p[0]-.18,p[1]+sg*.13,p[2]+.96)]")
rep("path,[.115,.15,.115,0],colpaint('F2D8E9','B8ACDA')","path,[.115,.15,.14,.075,0],colpaint('F2D8E9','C48FB4')")
rep("if pattern=='patch':\n  r=mix(r,pal[3],.86*sm(.94,.18,np.hypot((u-.56)/.22,(v-.69)/.30)))","if pattern=='patch':\n  r=mix(r,pal[3],.86*sm(.94,.18,np.hypot((u-.56)/.22,(v-.69)/.30)))\n  if key.startswith('18_'):\n   r=mix(r,'FFF1E3',.88*sm(.3,.05,absn(u-.58+.09*S(v*13))));r=mix(r,'F85849',.73*glow(u,v,.24,.65,.18,.20))")
rep("for j in range(16):\n   q=j*2.39996;xx=.46*L*cos(q);yy=W*.73*sin(q);zz=H*.60*cos(q+1.1)+.18\n   if xx>.55*L:continue\n   a=.16+.08*(.5+.5*sin(j*4.7));c=['AE9170','D6B38B','8D775E','C3A382'][j%4]\n   sphere('RockChunk',(xx,yy,zz),(a*1.2,a*.88,a*.80),colpaint(c,'796352'),'Body',nu=12,nv=9)","for j in range(24):\n   t=(j+.5)/24;q=j*2.39996;ax=1-2*t;rr=sqrt(max(0,1-ax*ax));xx=L*.92*ax;yy=W*.91*rr*cos(q);zz=H*.91*rr*sin(q)\n   if xx>.48*L or zz<-.37*H:continue\n   a=.16+.085*(.5+.5*sin(j*4.7));c=['AE9170','D6B38B','8D775E','C3A382'][j%4]\n   sphere('RockChunk',(xx,yy,zz),(a*1.2,a*.88,a*.80),colpaint(c,'796352'),'Body',nu=12,nv=9)")
# Candidate modes for reference-sheet-only designs, never register in Garden.Styles.
rep("def run(row,idx,is_partner=False):","def run(row,idx,is_partner=False,is_candidate=False):")
rep("key=f'{idx+1:02d}_{code}'","key=f'C{idx+1:02d}_{code}' if is_candidate else f'{idx+1:02d}_{code}'")
rep("fishKind=None if is_partner else idx,partnerIndex=idx if is_partner else None,","fishKind=None if is_partner or is_candidate else idx,partnerIndex=idx if is_partner else None,referenceOnly=is_candidate,")
candidates=[
['WaterSleeve','水袖','streamer','855BC6','4C347F','E4C8F5','gradient','middle','RibbonFlow',.82,.47,.56,''],
['Palm','掌掌','palm','E99282','C36050','FFD8C1','gradient','middle','StarWave',.93,.65,.74,''],
['偏偏','偏偏','flatgold','DABB7C','9D8053','F4E3BC','speckle','middle','SideDrift',1.05,.37,.59,''],
['ShellShell','壳壳','shellfish','B6A0D1','8066A8','EDE1F2','gradient','middle','ShellBob',.90,.54,.65,''],
['Blob','坨坨','blob','D9A5B5','A16C90','F4D9DD','gradient','bottom','Droop',.97,.70,.47,''],
['Cowfish','角角','hornbox','DAB77B','A88D68','F0D2A1','grid','middle','HornNod',.89,.61,.63,''],
['Hammer','锤锤','hammer','B5D7E8','597F9B','ECF6F4','gradient','middle','HeadSweep',1.30,.38,.39,''],
['Sunfish','摆摆','sunfish','91B4C2','627F94','D9E6E6','gradient','middle','FinRock',.79,.39,.91,''],
['Paddle','桨桨','paddle','A69D93','615D60','EAD9C8','gradient','middle','PaddleSweep',1.14,.39,.41,'']
]
# replace non-ASCII filename with stable English ASCII
candidates[2][0]='PianPian'
cstr=repr(candidates)
rep("mfile=P/'review'/'new_manifest.json'","if 'candidates' in args:\n P=P/'ReferenceCandidates'; P.mkdir(exist_ok=True)\n for n in ('Blend','GLB','BaseColor','review'): (P/n).mkdir(exist_ok=True)\n manifest=[]\n for j,row in enumerate("+cstr+"):\n  run(row,j,False,True)\n print('REFERENCE CANDIDATES COMPLETE',len(manifest));sys.exit(0)\n"+ "mfile=P/'review'/'new_manifest.json'")
# Candidate specifics. Keep reference-only models at their own names, no runtime IDs.
rep("if shape=='box':\n  # Rounded cubic body", "if shape in ('box','hornbox'):\n  # Rounded cubic body")
rep("if shape=='box':add_eyes(x,y,z,r)","if shape in ('box','hornbox'):add_eyes(x,y,z,r)")
rep("if shape=='ray':\n  eyex", "if shape=='hammer':\n  pass\n elif shape=='ray':\n  eyex")
rep("add_mouth((L*.995,0,-.13*H),max(.072,min(W,H)*(.25 if shape in ('singer','sucker') else .19)))","if shape!='hammer':add_mouth((L*.995,0,-.13*H),max(.072,min(W,H)*(.25 if shape in ('singer','sucker') else .19)))")
rep("if shape=='tinyfins':tailL=.32;tailH=.25","if shape in ('tinyfins','sunfish'):tailL=.28;tailH=.27")
rep("if shape=='rock':\n  for j",'''if shape=='palm':
  for sg in (-1,1):
   center=V((.12,sg*W*.92,-.08))
   for j in range(5):
    a=2*pi*j/5;tip=center+V((.25*cos(a),sg*.04,.25*sin(a)))
    tube2('StarFin'+str(sg)+'_'+str(j),[center,center.lerp(tip,.46),tip],[.12,.085,0],colpaint('F4A789','C66050'),'Body',1,10)
 if shape=='shellfish':
  sphere('SpiralShell',(-.10,0,H*.83),(.65,.52,.58),colpaint('F0E3C5','C9AC82'),'Head',True,28,18)
  for sg in (-1,1):
   path=[(-.10+(.10+.40*t)*cos(t*pi*4.2),sg*.50,H*.83+(.10+.40*t)*sin(t*pi*4.2)) for t in np.linspace(0,1,29)]
   tube2('ShellCurl'+str(sg),path,[.026+.015*t for t in np.linspace(0,1,29)],colpaint('C2A887','F7E4C6'),'SpiralShell',2,8)
 if shape=='blob':
  for sg in (-1,1):sphere('DroopCheek'+str(sg),(.43*L,sg*.51*W,-.17),(.27,.23,.24),colpaint('D6A6AF','AD7991'),'Head',True,18,12)
 if shape=='hornbox':
  for sg in (-1,1):tube2('CowHorn'+str(sg),[(.53*L,sg*.30*W,H*.80),(.68*L,sg*.41*W,H+.16),(.82*L,sg*.48*W,H+.48)],[.13,.08,0],colpaint('D9BA87','B79767'),'Head',2,12)
 if shape=='hammer':
  sphere('HammerHead',(.77*L,0,.05),(.37,W*1.48,.19),colpaint('B8D9E6','749BAF'),'Head',nu=26,nv=16)
  add_eyes(.92*L,W*1.36,.09,.14);add_mouth((1.07*L,0,-.05),.09)
 if shape=='paddle':
  tube2('Paddle',[(.77*L,0,-.09),(1.05*L,0,-.07),(1.43*L,0,-.06)],[.16,.10,.06],colpaint('C0B0A0','887B72'),'Head',3,12)
 if shape=='sunfish':
  fan2('LowerSail',[(.30,0,-.55),(-.35,0,-.53)],[(-.05,0,-1.15),(-.40,0,-1.21),(-.61,0,-.75)],(0,1,0),'Body',.055,8)
 if shape=='flatgold':
  fan2('Skirt',[(.25,0,-.45),(-.55,0,-.29)],[(-.02,0,-.65),(-.44,0,-.56),(-.78,0,-.30)],(0,1,0),'Body',.045,7)
 if shape=='rock':
  for j''')
# Only model the confirmed design batch when force is called with an explicit whitelist.
p.write_text(s,encoding='utf8');print('Closed-fin geometry and 9 reference-only candidates configured')

