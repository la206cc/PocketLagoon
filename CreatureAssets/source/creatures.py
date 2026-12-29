# Original creature assets derived from the project's artist-authored Fish01 construction conventions.
import bpy as B, bmesh, math, sys, os, json, time
from pathlib import Path
from mathutils import Vector as V, Quaternion
from math import sin,cos,sqrt,pi,radians
import numpy as np
P=Path(__file__).resolve().parents[1]
ROOT=P.parent
src=ROOT/'Fish01'/'Game512'/'source'/'school.py'
# Reuse the user's atlas packing, skin-weight helpers, manifold fin and body geometry.
exec(src.read_text(encoding='utf-8-sig').split('B.ops.wm.read_factory_settings(use_empty=True)')[0],globals())
P=Path(__file__).resolve().parents[1];ROOT=P.parent
TEX=512;N=2048;pad=N//128
sys.path.insert(0,str(src.parent))
from glb_roots import promote
defs=json.loads("[[\"Manta\",\"蝠鲼\",\"ray\",\"4B6391\",\"263D65\",\"A8D9E6\",\"rays\",\"bottom\",\"GlideSand\",1.25,0.53,0.39,\"贴着沙子飞\"],[\"ButterflyGoldfish\",\"蝶尾金鱼\",\"butterfly\",\"F89B3C\",\"C95331\",\"FFF3CA\",\"patch\",\"lower\",\"TailBlanket\",1.02,0.63,0.68,\"尾巴借你当被子\"],[\"MoonRabbit\",\"月兔鱼\",\"rabbit\",\"E7E6FC\",\"A2A8D6\",\"FFF1F3\",\"moon\",\"upper\",\"EarWiggle\",0.91,0.53,0.71,\"月亮掉进水里了\"],[\"SakuraDragon\",\"樱花龙\",\"dragon\",\"F1A6BB\",\"A85C95\",\"FFEFE6\",\"stripe\",\"middle\",\"PetalGills\",1.54,0.37,0.43,\"花瓣落在鼻尖啦\"],[\"StarWhale\",\"星灯鲸\",\"whale\",\"608DC2\",\"254C82\",\"C6E6F5\",\"star\",\"middle\",\"StarGlow\",1.36,0.59,0.59,\"摘颗星星送给你\"],[\"MintLeafDragon\",\"薄荷叶龙\",\"leafdragon\",\"82C9A0\",\"2C8177\",\"D8F7CE\",\"vein\",\"lower\",\"LeafWiggle\",1.45,0.35,0.41,\"叶子在挠我痒痒\"],[\"SunPhoenix\",\"日冕凤尾\",\"phoenix\",\"F6B741\",\"AA4A30\",\"FFE2A3\",\"gradient\",\"upper\",\"FanDisplay\",1.13,0.4,0.5,\"太阳藏在尾巴里\"],[\"AuroraRay\",\"极光鳐\",\"ray\",\"625BA7\",\"242A60\",\"AEECD9\",\"aurora\",\"bottom\",\"AuroraSweep\",1.18,0.45,0.34,\"一起去追极光\"],[\"RoundCake\",\"圆饼\",\"disk\",\"E9BFA6\",\"B27B90\",\"FFF0D8\",\"ring\",\"middle\",\"LazyRoll\",0.88,0.35,0.88,\"今天也不想起\"],[\"Crooked\",\"歪歪\",\"flounder\",\"B5C2AB\",\"62847E\",\"F2E7CA\",\"speckle\",\"bottom\",\"SidePeek\",1.08,0.59,0.28,\"…没说你\"],[\"BigHead\",\"胖头\",\"bighead\",\"BCD5AC\",\"689C8D\",\"F5E8C4\",\"gradient\",\"middle\",\"CheekPuff\",1.16,0.72,0.66,\"刚才是不是开饭了\"],[\"GrayRock\",\"灰岩\",\"rock\",\"848A9A\",\"4C586A\",\"C7C7BA\",\"speckle\",\"bottom\",\"RockPeek\",0.98,0.64,0.47,\"…被你发现了\"],[\"GardenEel\",\"面条\",\"eel\",\"E0B983\",\"AD875A\",\"FFF3BD\",\"speckle\",\"bottom\",\"PopOut\",1.55,0.21,0.2,\"我们什么也没看见\"],[\"HalfFace\",\"半个\",\"shy\",\"F5B4D3\",\"9D75AE\",\"FFE3E8\",\"patch\",\"lower\",\"HidePeek\",0.95,0.5,0.66,\"…你好\"],[\"FlyingFish\",\"文鳐鱼\",\"flying\",\"99BCD9\",\"496F9D\",\"E7EFF8\",\"stripe\",\"upper\",\"WingGlide\",1.22,0.36,0.36,\"就飞一小下\"],[\"QuakeCatfish\",\"地震鲶\",\"catfish\",\"A58EBD\",\"584B82\",\"F5D1BB\",\"gradient\",\"lower\",\"WhiskerStartle\",1.3,0.53,0.46,\"啊！\"],[\"Sucker\",\"贴贴\",\"sucker\",\"B8E2C5\",\"78A98B\",\"F5F1CF\",\"ring\",\"glass\",\"Kiss\",0.99,0.59,0.42,\"就贴一下\"],[\"FlowerCarrier\",\"送花\",\"flower\",\"F49F99\",\"C66180\",\"FFE6B7\",\"patch\",\"middle\",\"OfferFlower\",1.01,0.48,0.55,\"今天的花，给你\"],[\"SleepMurmur\",\"呓语\",\"sleep\",\"B1A6DD\",\"7064A7\",\"E8DAF8\",\"gradient\",\"lower\",\"Doze\",1.04,0.48,0.6,\"…再来一碗\"],[\"LuoHan\",\"白头\",\"forehead\",\"D88B9D\",\"933E67\",\"F8E3DA\",\"speckle\",\"middle\",\"HeadProud\",1.21,0.61,0.69,\"你瞅啥\"],[\"LittleCloud\",\"小云\",\"cloud\",\"A9B7C6\",\"566D91\",\"F1E5F2\",\"gradient\",\"upper\",\"CloudBrighten\",0.92,0.53,0.66,\"陪我坐会儿\"],[\"Rainbow\",\"彩虹\",\"rainbow\",\"A4CBE8\",\"736DA9\",\"F3E8E4\",\"rainbow\",\"middle\",\"ColorWave\",1.13,0.49,0.56,\"今天有点灰\"],[\"Mermaid\",\"鲛人\",\"mermaid\",\"ADD7D3\",\"4D96A4\",\"F7D4E8\",\"pearl\",\"middle\",\"GiftTear\",1.08,0.43,0.55,\"这个给你，别嫌丑\"],[\"SeaMonk\",\"海坊主宝宝\",\"monk\",\"34394D\",\"222536\",\"73778F\",\"gradient\",\"night\",\"NightGlow\",0.88,0.7,0.86,\"还醒着吗？\"],[\"Nessie\",\"尼斯\",\"nessie\",\"79B6A4\",\"3B7775\",\"D9E8BD\",\"speckle\",\"upper\",\"NeckPeek\",1.12,0.49,0.44,\"…下次给你看全脸\"],[\"Ranyu\",\"冉遗鱼\",\"sixleg\",\"668981\",\"314E59\",\"D6D6A4\",\"ring\",\"bottom\",\"NightStep\",1.38,0.4,0.36,\"睡吧，我看着\"],[\"Hiccup\",\"嗝嗝\",\"cheeks\",\"FFF0DC\",\"E7B5A0\",\"FFE2C2\",\"gradient\",\"middle\",\"Hiccup\",0.91,0.65,0.81,\"我忍得住…嗝！\"],[\"Tickle\",\"痒痒\",\"ribbon\",\"FFE08A\",\"F09A4C\",\"FFF6DC\",\"gradient\",\"upper\",\"TailTickle\",1.57,0.25,0.3,\"尾巴那里，哈哈哈！\"],[\"Jealous\",\"醋醋\",\"tallsail\",\"D46BAA\",\"8C3A66\",\"FFD9E8\",\"stripe\",\"middle\",\"JealousLook\",0.86,0.35,0.79,\"你刚刚摸了谁？\"],[\"Strong\",\"壮壮\",\"box\",\"A8E6C0\",\"5FBF8C\",\"F2FFF6\",\"grid\",\"bottom\",\"Flex\",0.83,0.69,0.7,\"看我把海举起来\"],[\"Singer\",\"走音\",\"singer\",\"B2B6EE\",\"6C6FD6\",\"E8EAFF\",\"gradient\",\"middle\",\"Sing\",1.08,0.48,0.56,\"独唱！一、二、咕——\"],[\"Daydream\",\"神游\",\"bigeye\",\"A9B7C6\",\"788DAA\",\"E4ECF4\",\"star\",\"middle\",\"BlankStare\",1.07,0.51,0.61,\"我刚游到哪颗星了？\"],[\"BigTimid\",\"大大\",\"tinyfins\",\"2F3E5C\",\"1D2B43\",\"C9D6EE\",\"gradient\",\"lower\",\"TimidHide\",1.28,0.7,0.71,\"我躲好了吗？\"],[\"Twins\",\"双双\",\"twins\",\"8FD9A8\",\"4C987F\",\"E8FFF2\",\"stripe\",\"middle\",\"TwinSwap\",1.04,0.37,0.46,\"一、二，换边！\"],[\"Hourglass\",\"沙漏\",\"hourglass\",\"E4C77B\",\"A8844C\",\"FFF8E6\",\"ring\",\"upper\",\"ClockTick\",1.47,0.35,0.39,\"这一秒，正好\"],[\"Farewell\",\"送行\",\"streamer\",\"6C5A8C\",\"3C315F\",\"E8E0F8\",\"gradient\",\"edge\",\"FarewellWave\",1.01,0.45,0.5,\"再送你一小段\"],[\"SheerGown\",\"薄纱\",\"veil\",\"B8E8DC\",\"70B4AF\",\"FFF0C9\",\"pearl\",\"middle\",\"GownFlutter\",0.98,0.38,0.5,\"裙摆里藏了一句话\"]]")
overrides={'ButterflyGoldfish':('F78C64','CB4E43','FFF1E3',1.01,.63,.70),'MoonRabbit':('F2C4D8','A98EC9','FFF1F6',.88,.54,.70),'RoundCake':('F1D7A0','BE986D','FFF3D3',.88,.73,.32),'Crooked':('B394D3','735AA1','E8D0EE',.91,.37,.75),'BigHead':('91B1BF','5C788F','E7F1E9',1.02,.69,.72),'GrayRock':('C1A076','78654F','E2C493',.89,.67,.62),'GardenEel':('DCC28D','9B8152','FFF0CC',1.77,.16,.18),'LuoHan':('F7A84F','D36431','FBEAB6',.93,.58,.70),'LittleCloud':('F7B95C','DA8746','FFF0C9',.86,.52,.61),'Nessie':('83BB70','3E8062','EFF1B9',1.03,.48,.48),'Ranyu':('77BA77','377B58','DDF2B0',1.25,.44,.43),'Hiccup':('FFF0DC','F2CBAC','FFE8C8',.84,.68,.78),'Jealous':('EC719E','AE3868','FFD6E5',.81,.35,.69),'Daydream':('7197B0','405D7C','DDE8EF',.98,.57,.61),'BigTimid':('364957','202F40','9FB9C7',1.15,.68,.66),'Hourglass':('E5C98E','89683C','FFF0C7',1.45,.36,.38),'SheerGown':('F1B6AB','80C8CF','FFF2DB',.92,.43,.56)}
partners=[
('Jelly','桃心水母','jelly','F1B8DB','8D7AB9','FEE5E8','Pulse','漂浮'),
('Scallop','珍珠扇贝','clam','E9BB94','A96C73','FFF3D9','OpenShell','张开了贝壳'),
('RedCrab','小红蟹','crab','F0816B','B3424D','FFD4B3','WaveClaw','挥了挥钳子'),
('Seahorse','金色海马','seahorse','EABA61','B97C39','FFF0BE','CurlTail','卷起了尾巴'),
('Octopus','小章鱼','octopus','DCA5C9','A066A0','FCE0ED','Reach','伸出小触手'),
('Turtle','绿海龟','turtle','80B99A','427D69','E2E6A7','Paddle','拍了拍前鳍'),
('CleanerShrimp','清洁虾','shrimp','F3A996','CA6261','FFF1CF','CleanWave','下一位'),
('Otter','海獭','otter','AE907C','725A50','F7DEC1','HoldHands','手给我')]
manifest=[]
# Geometry helpers. All sections are closed; intentional joins overlap inside the body.
def start():
 global pts,weights,faces,coords,charts,bones,spineSteps,profile_kind,F
 pts=[];weights=[];faces=[];coords=[];charts=[];bones={};F=4
 bone('Root',(0,0,-.15),(0,0,.15))
 bone('Body',(0,0,0),(-.35,0,0),'Root')
 bone('Head',(.10,0,0),(.65,0,0),'Body')
 spineSteps=[('Head','Body',.38,.05),('Body','Spine',-.08,-.5),('Spine','Peduncle',-.5,-.85)]
def smoothpaint(c0,c1):
 def paint(u,v):
  u,v=np.broadcast_arrays(u,v);r=mix(c1,c0,sm(.04,.96,(np.sin(pi*v)*.72+.28*np.sin(pi*u))))
  r=tint(r,1+.055*np.sin(u*21+v*31)*np.sin(u*37-v*17));return r
 return paint
def sphere(name,center,dimensions,paint,parent='Body',joint=False,nu=16,nv=12,weightfn=None):
 center=V(center);d=V(dimensions)
 if joint:bone(name,center,center+V((0,0,max(.1,d.z))),parent);parent=name
 ch=chart(max(64,int(max(d.x,d.y)*260)),max(48,int(d.z*210)),paint)
 G=[]
 for i in range(nv+1):
  a=pi*i/nv;ring=[];m=nu if i not in (0,nv) else 1
  for j in range(m):
   q=2*pi*j/nu;co=center+V((d.x*sin(a)*cos(q),d.y*sin(a)*sin(q),d.z*cos(a)))
   ring.append(vert(co,weightfn(co) if weightfn else one(parent)))
  G.append([(ring[j%m],j/nu,i/nv) for j in range(nu+1)])
 quadgrid(ch,G)
def tube2(name,path,radii,paint,parent='Body',segments=3,sides=10):
 path=list(map(V,path));radii=[float(q) for q in radii];count=len(path)
 if 3<=count<9:
  t=np.linspace(0,count-1,count*2-1);path=[V(x) for x in spline([tuple(q) for q in path],t)];radii=[float(q) for q in np.interp(t,np.arange(count),radii)];count=len(path);sides=max(sides,12)
 segments=max(1,min(segments,count-2))
 joints=[]
 for i in range(segments):
  a=round(i*(count-1)/segments);b=round((i+1)*(count-1)/segments)
  n=name if i==0 else name+'.'+str(i)
  bone(n,path[a],path[b],parent if i==0 else joints[-1]);joints.append(n)
 c=chart(max(85,int(sum((a-b).length for a,b in zip(path,path[1:]))*160)),80,paint);G=[]
 prev=None
 for i,(p,r) in enumerate(zip(path,radii)):
  axis=(path[min(count-1,i+1)]-path[max(0,i-1)]).normalized()
  if prev is None:prev=axis.orthogonal().normalized()
  side=axis.cross(prev).normalized();prev=side.cross(axis).normalized()
  q=min(segments-1,max(0,(i/(count-1))*segments-.5));a=int(q);b=min(segments-1,a+1)
  wt=blend(one(joints[a]),one(joints[b]),q-a)
  m=sides if r>0 else 1
  ids=[vert(p+r*(prev*cos(2*pi*j/sides)+side*sin(2*pi*j/sides)),wt) for j in range(m)]
  G.append([(ids[j%m],i/(count-1),j/sides if r else .5) for j in range(sides+1)])
 if radii[0]>0:
  cap=vert(path[0],one(joints[0]));G.insert(0,[(cap,.001,j/sides) for j in range(sides+1)])
 if radii[-1]>0:
  cap=vert(path[-1],one(joints[-1]));G.append([(cap,.999,j/sides) for j in range(sides+1)])
 quadgrid(c,G)
def fan2(name,root,edge,axis,parent='Body',thick=.05,steps=7):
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
    if profile_kind=='flying' and name.startswith('Wing'):wt=one(name)
    ij=(i,j);idx=shared.get(ij)
    if idx is None:
     idx=vert(pos,wt)
     if i in (0,rows) or j in (0,cols):shared[ij]=idx
    row.append((idx,t,v))
   G.append(row)
  quadgrid(ch,G)

def paintbody(u,v):
 u,v=np.broadcast_arrays(u,v);wave=(v-.5)*2;top=np.clip(wave,0,1);bot=np.clip(-wave,0,1)
 r=mix(pal[0],pal[1],sm(.0,.95,top)*.9);r=mix(r,pal[2],sm(.04,.92,bot))
 r=mix(r,'fff3de',.23*glow(u,v,.22,.64,.34,.18));r=mix(r,'F38A97',.39*glow(u,v,.22,.42,.115,.085))
 if pattern in ('stripe','ring','grid'):
  line=np.exp(-((np.sin(pi*(u*(4 if pattern=='ring' else 5)+.15*C(v*8))))/.25)**2)
  r=mix(r,pal[3],line*(.72 if pattern!='grid' else .72))
  if pattern=='grid':r=mix(r,pal[4],.53*np.exp(-((np.sin(pi*v*7))/.22)**2))
 if pattern in ('speckle','pearl','star'):
  for a in range(21):
   x=.13+.76*((a*.618+.17)%1);y=.24+.51*((a*.371+.42)%1)
   p=np.exp(-((u-x)/(.018 if pattern=='star' else .026))**2-((v-y)/.029)**2)
   r=mix(r,pal[4],.83*p)
 if pattern=='patch':
  r=mix(r,pal[3],.86*sm(.94,.18,np.hypot((u-.56)/.22,(v-.69)/.30)))
  if key.startswith('18_'):
   r=mix(r,'FFF1E3',.88*sm(.3,.05,absn(u-.58+.09*S(v*13))));r=mix(r,'F85849',.73*glow(u,v,.24,.65,.18,.20))
 if pattern in ('rainbow','aurora'):
  colors=['ef9189','f1d385','98d3b1','8cbede','b4a0e0','e5a6d6']
  bands=np.clip((u+.20*S(v*8))*5.8,0,4.99)
  for i in range(6):r=mix(r,colors[i],.63*np.exp(-((bands-i)/.65)**2))
 if pattern=='vein':r=mix(r,pal[4],.55*np.exp(-((np.sin((u+absn(v-.5)*.6)*pi*8))/.19)**2))
 # soft tiny hand-painted scale arcs, not noise texture. Silhouette and body colors remain primary.
 r=tint(r,1-.085*np.exp(-(np.sin(45*u+3*S(v*28))/.21)**2)*sm(.15,.78,u))
 return r
def paintfin(t,s,kind='Wing'):
 t,s=np.broadcast_arrays(t,s);r=mix(pal[3],pal[4],sm(.12,.98,t))
 r=tint(r,.86+.22*np.sin(s*pi*(9 if kind.startswith('Caudal') else 6))**2);r=mix(r,pal[2],.19*sm(.78,.99,t))
 r=mix(r,pal[2],.29*np.exp(-((np.sin(s*pi*8))/.18)**2)*sm(.04,.65,t))
 return r
bodypaint=paintbody;finpaint=paintfin
def add_eyes(x,y,z,r,parent='Head'):
 for side in (-1,1):
  n='Eye.L' if side>0 else 'Eye.R';center=V((x,side*y,z));bone(n,center,center+V((0,0,.18)),parent)
  axis=V((.48,side*.72,.55 if profile_kind=='ray' else .18)).normalized()
  u=axis.cross(V((0,0,1))).normalized();v=u.cross(axis).normalized()
  if v.z<0:v=-v
  pr=[(0,.23),(.46,.29),(.71,.20),(.84,.11),(.97,.015),(1,-.10),(0,-.27)]
  rings=[];nseg=20
  for a,h in pr:
   rings.append([vert(center+r*(axis*h+a*(u*cos(j*2*pi/nseg)+v*sin(j*2*pi/nseg))),one(n)) for j in range(nseg if a else 1)])
  for a,b,size in ((0,5,190),(5,6,36)):
   ch=chart(size,size,eye_paint if a==0 else lambda u,v:col('322036'))
   quadgrid(ch,[[(rings[i][j%len(rings[i])],.5+.5*pr[i][0]*cos(j*2*pi/nseg),.5+.5*pr[i][0]*sin(j*2*pi/nseg)) for j in range(nseg+1)] for i in range(a,b+1)])

def add_mouth(p,wy=.11,parent='Head'):
 p=V(p);n='Smile';bone(n,p,p+V((0,0,.13)),parent)
 # Mouth is placed against the face; both independent smile and hidden dark mouth.
 path=[tuple(p+V((-.044*(j/5)**2,wy*j/5,.045*(j/5)**2))) for j in range(-5,6)]
 # Use the existing atlas paint and closed tube, with a non-deforming smile driver.
 tube2('SmileLine',path,[0]+[.022]*9+[0],smoothpaint('411f32','281827'),n,1,7)
 o=p+V((-.17,0,0));bone('Mouth.Open',o,o+V((0,0,.15)),parent)
 sphere('Mouth',o,(.017,wy*.70,wy*.68),smoothpaint('441f32','160f20'),'Mouth.Open',nu=14,nv=10)
def fish_profile(L,W,H,shape):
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

def factory_fish(shape,L,W,H):
 fish_profile(L,W,H,shape)
 if shape in ('box','hornbox'):
  # Rounded cubic body with a distinct flat-sided silhouette.
  sphere('BoxBody',(0,0,0),(L*.88,W,H),paintbody,'Body',nu=28,nv=18,weightfn=lambda p:spine(p.x))
  for i in range(len(pts)):
   x,y,z=pts[i];pts[i]=(math.copysign(abs(x/L)**.60*L,x),math.copysign(abs(y/W)**.60*W,y),math.copysign(abs(z/H)**.60*H,z))
 elif shape in ('ray','rock'):
  sphere('FlatBody',(0,0,0),(L,W*(1.14 if shape=='ray' else 1),H),paintbody,weightfn=lambda p:spine(p.x),nu=26,nv=16)
 else:body()
 # Eyes remain separate even on the most asymmetric fish.
 if shape=='hammer':
  pass
 elif shape=='ray':
  eyex=.58*L;ey=.44*W;ez=.86*H;r=max(.14,.37*H);add_eyes(eyex,ey,ez,r)
 elif shape=='flounder':
  surface_eyes(.55*L,.20*H,max(.12,min(W,H)*.40))
 elif shape=='bigeye':
  surface_eyes(.52*L,.12*H,min(W,H)*.51)
 else:
  x=.63*L;z=.16*H;y=abs(surface(x,z,1).y) if shape not in ('box','hornbox') else W*.87
  r=max(.105,min(W,H)*(.40 if shape in ('monk','rabbit','cheeks','sleep','shy','bighead','forehead','palm','blob','shellfish','strong') else .36));
  if shape in ('box','hornbox'):add_eyes(x,y,z,r)
  else:surface_eyes(x,z,r)
 if shape!='hammer':add_mouth((L*.995,0,-.13*H),max(.072,min(W,H)*(.25 if shape in ('singer','sucker') else .19)))
 # Fin silhouette per shape; layered rigged fins, not paper billboards.
 tailL=.74;tailH=.60*H+.18
 if shape in ('butterfly','phoenix','streamer','veil'):tailL=1.05;tailH=.82*H+.38
 if shape in ('eel','ribbon','catfish','sixleg'):tailL=.46;tailH=.16+.23*H
 if shape in ('tinyfins','sunfish'):tailL=.28;tailH=.27
 if shape in ('ray','rock','disk'):tailL=.32;tailH=.21
 if shape in ('eel','ribbon','streamer'):tailL=.34;tailH=.14+.17*H
 tx=-.89*L
 if shape=='ray':
  for sg in (-1,1):
   e=[(.54*L,sg*W,.02),(.13*L,sg*W*2.55,-.06),(-.42*L,sg*W*2.85,-.07),(-.65*L,sg*W*1.84,-.14),(-.72*L,sg*W*.65,-.04)]
   fan2('Wing'+('.L' if sg>0 else '.R'),[(.34*L,sg*.38*W,0),(-.64*L,sg*.30*W,-.04)],e,(0,0,1),'Body',.075,9)
  p=[(tx-i*.12,0,.025*sin(i*.55)) for i in range(11)]
  tube2('RayTail',p,[.085*(1-i/11) if i<10 else 0 for i in range(11)],paintfin_solid(),'Peduncle',3,8)
 else:
  root=[(tx,0,max(.07,.13*H)),(tx,0,-max(.07,.13*H))]
  e=[(tx-tailL*.22,0,tailH*.38),(tx-tailL*.57,0,tailH),(tx-tailL,0,tailH*.8),(tx-tailL*.76,0,0),(tx-tailL,0,-tailH*.8),(tx-tailL*.57,0,-tailH),(tx-tailL*.22,0,-tailH*.38)]
  if shape in ('butterfly','phoenix','veil'):e=[(tx-tailL*.20,0,tailH*.52),(tx-tailL*.55,0,tailH*1.22),(tx-tailL*1.04,0,tailH*1.09),(tx-tailL*1.25,0,tailH*.60),(tx-tailL*.98,0,0),(tx-tailL*1.25,0,-tailH*.60),(tx-tailL*1.04,0,-tailH*1.09),(tx-tailL*.55,0,-tailH*1.22),(tx-tailL*.20,0,-tailH*.52)]
  fan2('Caudal',root,e,(0,1,0),'Peduncle',.05 if shape in ('butterfly','phoenix','veil','ribbon') else .075,8)
  if shape not in ('tinyfins','eel','rock','monk','disk','ribbon','streamer','whale'):
   sh=H*(1.4 if shape=='tallsail' else .56 if shape in ('dragon','leafdragon','phoenix','flying') else .35)+.10
   fan2('Sail',[(.12*L,0,H*.81),(-.61*L,0,H*.37)],[(-.08*L,0,H+sh*.58),(-.33*L,0,H*.79+sh),(-.65*L,0,H*.58+sh*.54),(-.72*L,0,H*.38)],(0,1,0),'Body',.052,7)
  for sg in (-1,1):
   sy=sg*W*.69;sz=-.14*H
   span=1.35 if shape=='flying' else .55 if shape in ('leafdragon','dragon') else .16 if shape in ('tinyfins','eel','rock','disk','ribbon','streamer','monk') else .40
   e=[(.1*L,sg*(W+span*.65),sz+.18),(-.16*L,sg*(W+span),sz+.22),(-.49*L,sg*(W+span*.72),sz-.12),(-.45*L,sg*(W+span*.34),sz-.31)]
   fan2('Wing'+('.L' if sg>0 else '.R'),[(.2*L,sy,sz+.10),(.03*L,sy,sz-.14)],e,(0,.22*sg,1),'Body',.055,7)
 def colpaint(a,b=None):return smoothpaint(a,b if b is not None else a)
 if shape=='palm':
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
  for j in range(24):
   t=(j+.5)/24;q=j*2.39996;ax=1-2*t;rr=sqrt(max(0,1-ax*ax));xx=L*.92*ax;yy=W*.91*rr*cos(q);zz=H*.91*rr*sin(q)
   if xx>.48*L or zz<-.37*H:continue
   a=.16+.085*(.5+.5*sin(j*4.7));c=['AE9170','D6B38B','8D775E','C3A382'][j%4]
   sphere('RockChunk',(xx,yy,zz),(a*1.2,a*.88,a*.80),colpaint(c,'796352'),'Body',nu=12,nv=9)
 if shape=='disk':
  # Distinct flattened pancake edges rather than a vertical round fish.
  sphere('PancakeRim',(-.02,0,-.09),(L*.79,W*.92,H*.29),colpaint('D8AD78','B28B64'),'Body',nu=26,nv=12)
 if shape=='rabbit':
  for sg in (-1,1):
   p=(.50*L,sg*.25*W,H*.80);path=[p,(p[0]-.06,p[1]+sg*.04,p[2]+.30),(p[0]-.14,p[1]+sg*.08,p[2]+.69),(p[0]-.17,p[1]+sg*.12,p[2]+.88),(p[0]-.18,p[1]+sg*.13,p[2]+.96)]
   tube2('Ear'+str(sg),path,[.115,.15,.14,.075,0],colpaint('F2D8E9','C48FB4'),'Head',2,12)
 if shape in ('dragon','leafdragon'):
  if shape=='leafdragon':
   for a in range(5):
    x=.44*L-a*.28*L; z=H*(.91-a*.095)
    fan2('LeafSail'+str(a),[(x+.10,0,z),(x-.10,0,z-.03)],[(x-.08,0,z+.22),(x-.34,0,z+.33),(x-.39,0,z+.13)],(0,1,0),'Body',.035,6)
  else:
   for sg in (-1,1):
    c=V((.53*L,sg*W*.82,H*.20))
    for j in range(6):
     a=2*pi*j/6;p=c+V((.115*cos(a),sg*.035,.115*sin(a)))
     sphere('Blossom',p,(.10,.047,.10),colpaint('FFD9E0','EC889E'),'Head',nu=12,nv=8)
    sphere('BlossomCore',c+V((0,sg*.068,0)),(.065,.042,.065),colpaint('FFE4AB','DA8C8D'),'Head',nu=10,nv=8)
  for sg in (-1,1):
   for j in range(3):
    p=(.47*L-.23*j,sg*(W*.80),H*.17-j*.09)
    e=[(p[0]+.10,sg*(W+.21),p[2]+.27),(p[0]-.11,sg*(W+.46),p[2]+.16),(p[0]-.25,sg*(W+.26),p[2]-.05)]
    fan2('Gill'+str(sg)+'_'+str(j),[(p[0],p[1],p[2]+.065),(p[0]-.10,p[1],p[2]-.06)],e,(0,0,1),'Head',.038,5)
   tube2('Horn'+str(sg),[(.66*L,sg*.17,H*.68),(.57*L,sg*.22,H*.93),(.37*L,sg*.28,H+ .33)], [.07,.06,0],colpaint(pal[4]),'Head',2,9)
 if shape in ('whale','phoenix'):
  if key.startswith('21_'):
   for j in range(5):
    a=2*pi*j/5;root=(.35*L,0,H+.09);tip=(.35*L+.28*cos(a),.08,H+.09+.28*sin(a))
    tube2('Star'+str(j),[root,tuple(V(root).lerp(V(tip),.45)),tip],[.09,.125,0],colpaint('FFF0A3','FBD34F'),'Head',1,8)
  else:
   for j in range(3):
    x=.55*L+.20*(j-1);h=.32 if j==1 else .22
    tube2('Crown'+str(j),[(x,0,H*.79),(x,0,H+.10),(x+.03,0,H+h)],[.07,.09,0],colpaint('FFD866','FFF0A1'),'Head',1,8)
 if shape in ('catfish','sucker'):
  if shape=='catfish':
   for sg in (-1,1):
    path=[(.79*L+ .16*sin(t*6),sg*(.16+t*.70),-.11+ .15*sin(t*pi)) for t in np.linspace(0,1,13)]
    tube2('Whisker'+str(sg),path,[.047*(1-i/14) if i<12 else 0 for i in range(13)],colpaint('E5C0AB','A87C9A'),'Head',3,8)
  else:sphere('SuctionCup',(L*.99,0,-.11),( .071,.18,.15),colpaint('DDA6AA','BD7380'),'Head',nu=20,nv=10)
 if shape in ('bighead','forehead','cheeks'):
  if shape=='forehead':sphere('Forehead',(.46*L,0,H*.75),(.43,W*.76,.39),colpaint('F6E9E4','D59CA7'),'Head',nu=20,nv=14)
  else:
   for sg in (-1,1):
    p=(.42*L,sg*W*.78,-.12*H);sphere('Cheek'+str(sg),p,(.28*L,.19,.29*H),colpaint('F58AA5' if shape=='cheeks' else pal[2],pal[0]),'Head',True,18,12)
 if shape=='flower':
  p=(L+.07,.02,-.19*H)
  tube2('FlowerStem',[p,(p[0]+.17,p[1],p[2]+.13),(p[0]+.31,p[1],p[2]+.23)],[.025,.035,0],colpaint('84B38A'),'Head',2,8)
  p=V((L+.36,.02,.10))
  for j in range(6):
   a=2*pi*j/6;sphere('Petal',p+V((.105*cos(a),0,.105*sin(a))),(.09,.05,.09),colpaint('F5A8CF','DF6E9B'),'FlowerStem',nu=12,nv=8)
  sphere('FlowerHeart',p,(.07,.05,.07),colpaint('FFE3A0','EAB86C'),'FlowerStem',nu=12,nv=8)
 if shape=='cloud':
  for j in range(3):
   p=(.37*L+(j-1)*.22,0,H+.23+(j==1)*.10);sphere('Cloud'+str(j),p,(.23,.20,.19),colpaint('BCD0E1','879BB4'),'Head',True,16,10)
 if shape=='mermaid':
  for sg in (-1,1):
   fan2('TwinTail'+str(sg),[(tx,sg*.10,0),(tx,sg*.10,-.1)],[(tx-.42,sg*.35,.22),(tx-.85,sg*.50,.51),(tx-.77,sg*.49,-.23),(tx-.48,sg*.26,-.34)],(0,1,0),'Peduncle',.06,7)
  sphere('Tear',(.75*L,.50*W,-.05),(.065,.045,.13),colpaint('D7F5FF','81C8D7'),'Head',True,12,9)
 if shape=='nessie':
  path=[(.28*L,0,H*.43),(.60*L,0,H*.83),(.64*L,0,H+ .36),(.88*L,0,H+.63),(1.12*L,0,H+.50)]
  tube2('Neck',path,[.22,.24,.18,.18,.08],colpaint(pal[0],pal[1]),'Body',3,12)
  sphere('NessieHead',(1.17*L,0,H+.55),(.27,.23,.23),colpaint(pal[0],pal[1]),'Neck.2',nu=18,nv=12)
 if shape=='sixleg':
  for sg in (-1,1):
   for j in range(3):
    x=.52*L-j*.45*L;p=[(x,sg*W*.66,-.23*H),(x-.07,sg*(W+.13),-.55*H),(x+.06,sg*(W+.25),-.86*H)]
    tube2('Leg'+str(sg)+'_'+str(j),p,[.095,.079,0],colpaint(pal[2],pal[1]),'Body',2,8)
 if shape in ('ribbon','streamer','phoenix','veil'):
  length=1.25 if shape in ('ribbon','streamer') else .78
  for sg in (-1,1):
   for j in range(2 if shape in ('streamer','veil') else 1):
    p=[(tx-t*length,sg*(.08+.11*t+.06*j),(-.21+.18*sin(t*pi*2+sg+j))*(.4+.6*t)-.13*j) for t in np.linspace(0,1,15)]
    tube2('Ribbon'+str(sg)+'_'+str(j),p,[.055*(1-i/16) if i<14 else 0 for i in range(15)],colpaint(pal[4],pal[3]),'Peduncle',4,8)
 if shape=='veil':
  for sg in (-1,1):
   fan2('Gown'+str(sg),[(.1,sg*.24,-.31),(-.47,sg*.18,-.31)],[(-.2,sg*.51,-.60),(-.58,sg*.65,-.95),(-1.02,sg*.44,-.80),(-1.21,sg*.24,-.55)],(0,1,0),'Body',.038,9)
 if shape=='twins':
  # The two fish occupy separate spaces and can move relative to each other.

  # Separate conjoined mate shown beside the first, each a distinct jaw/eye silhouette.
  p=(.10,1.12,0);sphere('TwinBody',p,(.75,.36,.44),colpaint('96D7B2','70AD9D'),'Body',True,24,14)
  for side in (-1,1):sphere('TwinEye',(.53,1.12+side*.31,.15),(.10,.075,.11),colpaint('181528','47395F'),'TwinBody',nu=12,nv=9)
  fan2('TwinTail',[(-.53,1.12,.12),(-.53,1.12,-.12)],[(-.85,1.12,.38),(-1.11,1.12,.24),(-.97,1.12,0),(-1.11,1.12,-.24),(-.85,1.12,-.38)],(0,1,0),'TwinBody',.055,6)
def paintfin_solid():return smoothpaint(pal[4],pal[3])
def partner_model(kind):
 # Companion silhouettes and joint topology are purpose-specific.
 if kind=='jelly':
  sphere('Bell',(0,0,.22),(.79,.79,.56),lambda u,v:mix(pal[2],pal[1],.4+.2*S(u*8*pi)**2+.25*sm(.65,.92,v)),'Body',True,28,18)
  for j in range(8):
   q=2*pi*j/8;path=[(.48*cos(q)+.09*sin(3*t+j),.48*sin(q)+.09*cos(3*t+j),-.04-1.16*t) for t in np.linspace(0,1,12)]
   tube2('Tentacle'+str(j),path,[.085*(1-i/12) if i<11 else 0 for i in range(12)],paintfin_solid(),'Bell',3,8)
  add_eyes(.41,.34,.29,.13,'Bell')
 elif kind=='clam':
  sphere('LowerShell',(0,0,-.20),(.90,.70,.20),lambda u,v:mix(pal[0],pal[1],.26+.32*S(u*16*pi)**2),'Root',False,32,16)
  bone('ShellTop',(-.72,0,-.06),(-.12,0,.18),'Root')
  sphere('UpperShell',(0,0,.10),(.88,.68,.25),lambda u,v:mix(pal[2],pal[1],.22+.42*S(u*16*pi)**2),'ShellTop',False,32,16)
  sphere('Pearl',(.05,0,-.02),(.25,.25,.25),smoothpaint('FFF8E5','D8B8CB'),'Root',True,20,16)
  add_eyes(.53,.32,-.11,.075,'Root')
 elif kind in ('crab','shrimp'):
  sphere('Carapace',(0,0,0),(.65,.58,.37) if kind=='crab' else (.78,.31,.37),smoothpaint(pal[0],pal[1]),'Body',False,24,16)
  add_eyes(.43,.30 if kind=='crab' else .23,.26,.12)
  for sg in (-1,1):
   for j in range(4 if kind=='crab' else 5):
    p=(.29-.22*j,sg*(.39 if kind=='crab' else .24),-.12);path=[p,(p[0]-.09,sg*.71,-.19),(p[0]+.10,sg*(.96 if kind=='crab' else .65),-.38)]
    tube2('Leg'+str(sg)+'_'+str(j),path,[.09,.075,0],paintfin_solid(),'Body',2,8)
   if kind=='crab':
    p=(.35,sg*.44,.03);tube2('Arm'+str(sg),[p,(.65,sg*.72,.09),(.88,sg*.82,.2)],[.12,.14,.08],paintfin_solid(),'Body',2,10)
    for k in (-1,1):sphere('Claw'+str(sg)+'_'+str(k),(1.01,sg*.82+.11*k,.20),(.24,.12,.13),smoothpaint(pal[0],pal[1]),'Arm'+str(sg),True,16,10)
   else:
    tube2('Antenna'+str(sg),[(.54,sg*.14,.31),(.90,sg*.29,.47),(1.25,sg*.56,.56),(1.44,sg*.69,.46)],[.045,.035,.022,0],paintfin_solid(),'Head',3,7)
  if kind=='shrimp':
   p=[(-.48-i*.10,0,-.05-.36*sin(i*.22)) for i in range(9)];tube2('ShrimpTail',p,[.23*(1-i/9) if i<8 else 0 for i in range(9)],paintfin_solid(),'Body',3,10)
 elif kind=='seahorse':
  sphere('Belly',(0,0,.05),(.40,.30,.56),smoothpaint(pal[0],pal[1]),'Body',True,24,18)
  sphere('Head',(0.23,0,.65),(.38,.26,.33),smoothpaint(pal[0],pal[1]),'Head',nu=22,nv=14)
  tube2('Snout',[(.40,0,.65),(.69,0,.65),(.78,0,.64)],[.13,.11,0],paintfin_solid(),'Head',1,12)
  add_eyes(.27,.235,.73,.10)
  path=[(-.05+.38*sin(t*2*pi),0,-.32-.84*t+.14*sin(t*2*pi)) for t in np.linspace(0,1,17)]
  tube2('Curl',path,[.23*(1-i/17) if i<16 else 0 for i in range(17)],paintfin_solid(),'Belly',4,12)
  fan2('Sail',[(-.28,0,.37),(-.31,0,-.16)],[(-.66,0,.31),(-.73,0,.03),(-.59,0,-.14)],(0,1,0),'Belly',.052,6)
 elif kind=='octopus':
  sphere('Mantle',(0,0,.25),(.58,.62,.65),smoothpaint(pal[0],pal[1]),'Body',True,28,18)
  add_eyes(.38,.38,.32,.14,'Mantle')
  for j in range(8):
   q=2*pi*j/8;path=[((.39+.80*t)*cos(q+.16*sin(t*3)),(.39+.80*t)*sin(q+.16*sin(t*3)),-.19-.28*sin(t*pi)+.12*t) for t in np.linspace(0,1,13)]
   tube2('Arm'+str(j),path,[.18*(1-i/13) if i<12 else 0 for i in range(13)],paintfin_solid(),'Mantle',3,10)
   for k in (3,6,9):
    p=V(path[k])+V((0,0,-.04));sphere('Sucker',p,(.075,.075,.033),smoothpaint('FBE0ED','BC779E'),'Arm'+str(j)+('.'+str(min(2,k//4)) if k//4>0 else ''),nu=8,nv=6)
 elif kind=='turtle':
  sphere('Shell',(0,0,.13),(.83,.57,.38),lambda u,v:mix(pal[1],pal[0],.80-.55*np.exp(-((S(u*6*pi+S(v*6*pi)*.5))/.22)**2)),'Body',False,28,18)
  sphere('Belly',(0,0,-.09),(.78,.53,.23),smoothpaint(pal[2],pal[0]),'Body',False,24,14)
  sphere('TurtleHead',(.78,0,.02),(.35,.25,.24),smoothpaint(pal[0],pal[1]),'Head',nu=20,nv=14)
  add_eyes(.90,.22,.10,.09)
  for sg in (-1,1):
   for j in range(2):
    x=.42-j*.83;y=sg*.40
    fan2('Wing'+str(sg)+'_'+str(j),[(x+.13,y,-.04),(x-.13,y,-.10)],[(x+.08,sg*.85,-.08),(x-.21,sg*1.10,-.16),(x-.39,sg*.74,-.14)],(0,0,1),'Body',.10,8)
  tube2('Tail',[(-.69,0,-.08),(-.94,0,-.18),(-1.08,0,-.13)],[.13,.085,0],paintfin_solid(),'Body',2,8)
 elif kind=='otter':
  sphere('OtterBody',(0,0,0),(.85,.46,.39),smoothpaint(pal[0],pal[1]),'Body',True,28,18)
  sphere('OtterBelly',(0,0,.25),(.57,.32,.17),smoothpaint(pal[2],pal[0]),'OtterBody',nu=22,nv=12)
  sphere('OtterHead',(.73,0,.17),(.41,.38,.36),smoothpaint(pal[0],pal[1]),'Head',nu=24,nv=16)
  sphere('Muzzle',(1.02,0,.18),(.18,.24,.16),smoothpaint(pal[2],pal[0]),'Head',nu=18,nv=10)
  add_eyes(.88,.28,.35,.105)
  for sg in (-1,1):
   sphere('Ear',(.69,sg*.32,.43),(.13,.13,.14),smoothpaint(pal[0],pal[1]),'Head',nu=16,nv=10)
   p=(.17,sg*.33,.11);tube2('Paw'+str(sg),[p,(.31,sg*.27,.36),(.49,sg*.11,.42)],[.14,.15,0],paintfin_solid(),'OtterBody',2,12)
   sphere('Foot',(-.62,sg*.24,-.10),(.27,.19,.13),smoothpaint(pal[0],pal[1]),'OtterBody',True,16,10)
  tube2('OtterTail',[(-.74,0,0),(-1.04,0,-.11),(-1.32,.10,-.15),(-1.49,.16,-.14)],[.22,.18,.10,0],paintfin_solid(),'OtterBody',3,12)
def fantasy_creature(kind):
 def cp(a,b=None):return smoothpaint(a,b if b is not None else a)
 if kind=='mermaid':
  # Chibi mermaid: head, matched arms, pink hair and a curled green tail.
  bones['Head']=(V((.25,0,.66)),V((.55,0,.82)),'Body')
  sphere('MermaidTorso',(.14,0,.19),(.31,.30,.41),cp('F9C7B0','D98F89'),'Body',nu=22,nv=16)
  sphere('MermaidHead',(.38,0,.79),(.48,.42,.46),cp('F9D0BB','E6A3A7'),'Head',nu=24,nv=18)
  sphere('HairCrown',(.13,0,.91),(.47,.45,.44),cp('E68DCB','9F5098'),'Head',nu=26,nv=18)
  for sg in (-1,1):
   path=[(.14,sg*.33,1.12),(-.13,sg*.40,.91),(-.33,sg*.44,.45),(-.42,sg*.48,.08),(-.64,sg*.43,-.12)]
   tube2('Hair'+str(sg),path,[.16,.20,.18,.14,0],cp('DE82C3','A94B97'),'Head',3,12)
   a=[(.27,sg*.25,.35),(.47,sg*.38,.22),(.62,sg*.16,.32)]
   tube2('Arm'+str(sg),a,[.12,.10,.03],cp('F9C7B0','E0A18C'),'Body',2,12)
  add_eyes(.71,.23,.86,.125);add_mouth((.82,0,.65),.075)
  p=[(.05,0,-.10),(-.12,0,-.40),(-.47,0,-.69),(-.84,0,-.68),(-1.12,0,-.43)]
  tube2('MerTail',p,[.32,.28,.23,.16,.09],cp('8CCFC1','4C9D99'),'Body',3,16)
  for sg in (-1,1):
   fan2('MerFin'+str(sg),[(-1.10,0,-.43),(-1.12,0,-.55)],[(-1.36,sg*.19,-.39),(-1.53,sg*.48,-.18),(-1.39,sg*.47,-.49),(-1.23,sg*.22,-.65)],(0,0,1),'MerTail.2',.065,8)
  sphere('Tear',(.78,.23,.64),(.055,.045,.10),cp('C9F5F7','77BBDB'),'Head',True,14,10)
 else:
  # Cuddly long-neck aquatic reptile with a single face, four flippers and tapered tail.
  sphere('NessieBody',(-.10,0,-.23),(.91,.48,.46),cp('87C583','4F9961'),'Body',nu=26,nv=18)
  neck=[(.31,0,-.05),(.55,0,.22),(.60,0,.63),(.71,0,.94),(.91,0,1.04)]
  tube2('Neck',neck,[.26,.25,.21,.19,.12],cp('9DD39A','4E9B67'),'Body',3,14)
  bones['Head']=(V((.82,0,1.01)),V((1.13,0,1.04)),'Neck.2')
  sphere('NessieHead',(1.05,0,1.06),(.37,.29,.27),cp('9FD39A','62AC70'),'Head',nu=24,nv=16)
  sphere('CreamChin',(1.20,0,.94),(.24,.21,.13),cp('E5EFBB','B6D69C'),'Head',nu=20,nv=12)
  add_eyes(1.19,.23,1.16,.12);add_mouth((1.39,0,1.01),.08)
  tail=[(-.78,0,-.20),(-1.14,0,-.25),(-1.48,.05,-.08),(-1.60,.08,.22)]
  tube2('Caudal',tail,[.24,.18,.10,0],cp('7BBF77','4E9560'),'Body',3,14)
  for sg in (-1,1):
   for j in range(2):
    x=.25-j*.69;y=sg*.32;z=-.35
    fan2('Wing'+str(sg)+'_'+str(j),[(x+.13,y,z),(x-.15,y,z)],[ (x+.03,sg*.81,z-.13),(x-.24,sg*.90,z-.24),(x-.42,sg*.57,z-.12)],(0,0,1),'Body',.11,8)
  for j in range(3):
   x=-.55+j*.25;sphere('BackSpot',(x,0,.11),(.11,.16,.055),cp('5EAD70','78B77B'),'Body',nu=12,nv=8)

def finish():
 mat=atlas();mat.node_tree.nodes.get('Principled BSDF').inputs['Roughness'].default_value=.56
 mesh=B.data.meshes.new(key+' Surface');mesh.from_pydata(pts,[],faces);mesh.update()
 assert sum(len(f) for f in faces)==len(mesh.loops),(key,'UV count')
 uvl=mesh.uv_layers.new(name='BaseColor');uvl.uv.foreach_set('vector',np.array([uv(*q) for q in coords],dtype='f').ravel())
 bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
 bad=sum(not e.is_manifold for e in bm.edges);assert bad==0,(key,'open edges',bad)
 uvlay=bm.loops.layers.uv.active
 for e in bm.edges:
  l,m=e.link_loops;e.seam=(l[uvlay].uv-m.link_loop_next[uvlay].uv).length>1e-5 or (m[uvlay].uv-l.link_loop_next[uvlay].uv).length>1e-5
 bm.to_mesh(mesh);bm.free();mesh.update()
 for poly in mesh.polygons:poly.use_smooth=True
 ob=B.data.objects.new(key+' · '+name,mesh);sc.collection.objects.link(ob);ob.data.materials.append(mat)
 arm=B.data.armatures.new(key+' Rig');rig=B.data.objects.new(key+'_Rig',arm);sc.collection.objects.link(rig)
 B.context.view_layer.objects.active=rig;rig.select_set(True);B.ops.object.mode_set(mode='EDIT')
 for n,(a,b,parent) in bones.items():
  h=arm.edit_bones.new(n);h.head=a;h.tail=b if (b-a).length>.01 else a+V((0,0,.1))
 for n,(a,b,parent) in bones.items():
  if parent:arm.edit_bones[n].parent=arm.edit_bones[parent]
 B.ops.object.mode_set(mode='OBJECT');rig.show_in_front=True;ob.parent=rig;mod=ob.modifiers.new('Skin','ARMATURE');mod.object=rig
 for n in bones:
  gr=ob.vertex_groups.new(name=n)
  for idx,w in enumerate(weights):
   if n in w:gr.add([idx],w[n],'REPLACE')
 assert all(abs(sum(w.values())-1)<1e-5 and len(w)<=4 for w in weights)
 mesh.calc_loop_triangles()
 return rig,ob,len(mesh.loop_triangles)
def animate_all(rig,kind,gesture,is_partner):
 tracks=[]
 modes=[('Idle',3),('Swim' if not is_partner else 'Move',2),('Glide',2),('SwimFast',1),('Greet',1.2),('Happy',1.2),('Eat',.8),('Blink',.35),('TurnLeft',.8),('TurnRight',.8),(gesture,2)]
 if is_partner:modes=[('Idle',3),('Move',2),('Greet',1.2),('Happy',1.2),('Blink',.35),(gesture,2)]
 for mode,dur in modes:
  ac=B.data.actions.new(mode);rig.animation_data_create();rig.animation_data.action=ac;end=1+round(dur*24)
  for f in sorted(set(range(1,end+1,2))|{end}):
   u=(f-1)/(end-1);t=u*2*pi;env=sin(pi*u)**2
   amp=.22 if mode=='Idle' else .36 if mode=='Glide' else 1 if mode in ('Swim','Move') else 1.2 if mode=='SwimFast' else .48
   phase=t*(1 if kind in ('ray','whale','otter','turtle','clam','monk') else 2)
   for p in rig.pose.bones:
    n=p.name;sg=-1 if '.R' in n or '-1' in n else 1;q=V((0,0,0));loc=V((0,0,0));scale=V((1,1,1))
    if n=='Root':loc.z=.033*sin(t)*amp;q.x=amp*3*sin(t)
    if n=='Body':q.z=amp*3*sin(phase)
    if n=='Head':q.z=amp*-2*sin(phase-.2)
    if n=='Spine':q.z=amp*6*sin(phase-.9)
    if n=='Peduncle':q.z=amp*11*sin(phase-1.85)
    if n.startswith(('Caudal','RayTail','ShrimpTail','Curl','OtterTail','Tail','TwinTail','MerTail','MerFin')):q.z=amp*(13 if 'Tip' in n or '.1' in n else 17)*sin(phase-2.8)
    if n.startswith(('Wing','Sail','Skirt','Gown','Gill','Ear','Ribbon','Horn','Antenna','Whisker','Tentacle','Arm','Leg','Paw','Foot','Claw','Neck')):q.x=amp*sg*9*sin(phase-(1.2 if 'Tip' in n else .4));q.z=amp*5*sin(phase-.9)
    if n.startswith('Wing'):q.y=amp*sg*(13 if kind in ('ray','flying','turtle') else 6)*cos(phase)
    if mode in ('Blink','Happy','Doze') and n.startswith('Eye.'):scale.y=1-(.92 if mode=='Blink' else .85)*env
    if mode in ('Eat','Sing','Kiss','Hiccup') and n=='Smile':loc.x=-.18*env
    if mode in ('Eat','Sing','Kiss','Hiccup') and n=='Mouth.Open':loc.x=.22*env;scale.y+=.35*env
    if mode in ('Greet','Happy') and n=='Root':q.y+=7*env
    if mode.startswith('Turn') and n in ('Body','Spine','Peduncle','Caudal'):
     q.z+=(1 if mode[-4:]=='Left' else -1)*env*({'Body':4,'Spine':6,'Peduncle':8,'Caudal':8}[n])
    if mode==gesture:
     if gesture=='NeckPeek' and n.startswith('Neck'):q.y+=8*env
     if gesture=='GiftTear' and n.startswith('Arm'):q.y+=15*env
     if gesture in ('LazyRoll','SidePeek') and n=='Root':q.x+=65*env
     if gesture in ('CheekPuff','Hiccup','Flex') and (n.startswith('Cheek') or n=='Body'):scale*=1+.16*env
     if gesture in ('RockPeek','HidePeek','PopOut','TimidHide','NeckPeek') and n=='Root':loc.z-=.16*env
     if gesture in ('WingGlide','FanDisplay','AuroraSweep','TailBlanket','Paddle','GlideSand') and n.startswith(('Wing','Sail','Caudal')):q.x+=sg*20*env
     if gesture in ('EarWiggle','PetalGills','LeafWiggle','TailTickle','WhiskerStartle','GownFlutter','FarewellWave') and n.startswith(('Ear','Gill','Horn','Ribbon','Whisker','Gown','Caudal')):q.z+=16*sin(4*pi*u)*env
     if gesture in ('StarGlow','NightGlow','CloudBrighten','ColorWave','HeadProud','BlankStare','JealousLook','ClockTick') and n=='Head':q.y+=13*sin(2*pi*u)*env
     if gesture in ('OfferFlower','GiftTear') and n.startswith(('FlowerStem','Tear')):q.y+=18*env;scale*=1+.12*env
     if gesture=='TwinSwap' and n=='TwinBody':q.z+=28*sin(2*pi*u);loc.z=.16*sin(2*pi*u)
     if gesture=='NightStep' and n.startswith('Leg'):q.x+=sg*23*sin(4*pi*u)*env
     if gesture=='Pulse' and n=='Bell':scale.x=scale.y=1+.13*env;scale.z=1-.17*env
     if gesture=='OpenShell' and n=='ShellTop':q.y-=43*env
     if gesture in ('WaveClaw','Reach','CleanWave','HoldHands') and n.startswith(('Arm','Claw','Paw','Antenna')):q.y+=sg*25*env
     if gesture=='CurlTail' and n.startswith('Curl'):q.y+=22*env
    mat=p.bone.matrix_local.to_quaternion()
    p.location=p.bone.matrix_local.to_3x3().inverted()@loc
    p.rotation_quaternion=mat.inverted()@Quaternion((1,0,0),radians(q.x))@Quaternion((0,1,0),radians(q.y))@Quaternion((0,0,1),radians(q.z))@mat
    p.scale=scale
    for prop in ('location','rotation_quaternion','scale'):p.keyframe_insert(prop,frame=f)
  ac.use_fake_user=True;tracks.append((mode,ac,end))
 rig.animation_data.action=None
 for mode,ac,end in tracks:
  tr=rig.animation_data.nla_tracks.new();tr.name=mode;st=tr.strips.new(mode,1,ac);st.name=mode;tr.mute=True
 rig.animation_data.action=tracks[1][1]
 return tracks
def run(row,idx,is_partner=False,is_candidate=False):
 global sc,key,name,pattern,pal,F,profile_kind
 B.ops.wm.read_factory_settings(use_empty=True);B.context.preferences.filepaths.save_version=0;sc=B.context.scene;sc.render.fps=24;sc.frame_start=1;sc.frame_end=73
 if not is_partner:
  code,name,kind,c0,c1,c2,pattern,layer,gesture,L,W,H,voice=row
  c0,c1,c2,L,W,H=overrides.get(code,(c0,c1,c2,L,W,H))
  key=f'C{idx+1:02d}_{code}' if is_candidate else f'{idx+1:02d}_{code}'
 else:
  code,name,kind,c0,c1,c2,gesture,voice=row;pattern='gradient';layer='bottom' if kind in ('clam','crab','shrimp','octopus') else 'surface' if kind=='otter' else 'middle';key=f'P{idx+1:02d}_{code}'
 def lighten(h,f=.5):
  a=np.array(list(bytes.fromhex(h)),dtype='f');return bytes(np.clip(a+(255-a)*f,0,255).astype('uint8')).hex()
 pal=[col(c0),col(c1),col(c2),col(c1),col(lighten(c0,.45)),col(c1)]
 start();profile_kind=kind
 if is_partner:partner_model(kind)
 elif kind in ('mermaid','nessie'):fantasy_creature(kind)
 else:factory_fish(kind,L,W,H)
 rig,ob,tri=finish();tracks=animate_all(rig,kind,gesture,is_partner)
 sc.frame_set(1)
 B.ops.object.select_all(action='DESELECT');ob.select_set(True);rig.select_set(True);B.context.view_layer.objects.active=rig
 # Studio stage is not embedded in GLB; each editable blend is centered/oriented consistently.
 B.ops.wm.save_as_mainfile(filepath=str(P/'Blend'/(key+'.blend')),compress=True)
 rig.animation_data.action=None
 for tr in rig.animation_data.nla_tracks:tr.mute=False
 dest=P/'GLB'/(key+'.glb')
 B.ops.export_scene.gltf(filepath=str(dest),use_selection=True,export_animation_mode='NLA_TRACKS',export_frame_range=False,export_anim_slide_to_zero=True)
 promote(dest)
 item=dict(key=key,name=name,kind=kind,fishKind=None if is_partner or is_candidate else idx,partnerIndex=idx if is_partner else None,referenceOnly=is_candidate,layer=layer,voice=voice,signature=gesture,clips=[x[0] for x in tracks],triangles=tri,vertices=len(ob.data.vertices),bones=len(rig.data.bones),texture=key+'_BC.png',asset='GLB/'+key+'.glb',source='Blend/'+key+'.blend',status='generated_pending_visual_and_game_validation')
 manifest.append(item)
 (P/'review'/'new_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
 print('CREATURE',key,tri,len(rig.data.bones),len(tracks),'clips',flush=True)
# Resume after a partial run; create only missing outputs, and record any errors.
if 'candidates' in args:
 P=P/'ReferenceCandidates'; P.mkdir(exist_ok=True)
 for n in ('Blend','GLB','BaseColor','review'): (P/n).mkdir(exist_ok=True)
 manifest=[]
 for j,row in enumerate([['WaterSleeve', '水袖', 'streamer', '855BC6', '4C347F', 'E4C8F5', 'gradient', 'middle', 'RibbonFlow', 0.82, 0.47, 0.56, ''], ['Palm', '掌掌', 'palm', 'E99282', 'C36050', 'FFD8C1', 'gradient', 'middle', 'StarWave', 0.93, 0.65, 0.74, ''], ['PianPian', '偏偏', 'flatgold', 'DABB7C', '9D8053', 'F4E3BC', 'speckle', 'middle', 'SideDrift', 1.05, 0.37, 0.59, ''], ['ShellShell', '壳壳', 'shellfish', 'B6A0D1', '8066A8', 'EDE1F2', 'gradient', 'middle', 'ShellBob', 0.9, 0.54, 0.65, ''], ['Blob', '坨坨', 'blob', 'D9A5B5', 'A16C90', 'F4D9DD', 'gradient', 'bottom', 'Droop', 0.97, 0.7, 0.47, ''], ['Cowfish', '角角', 'hornbox', 'DAB77B', 'A88D68', 'F0D2A1', 'grid', 'middle', 'HornNod', 0.89, 0.61, 0.63, ''], ['Hammer', '锤锤', 'hammer', 'B5D7E8', '597F9B', 'ECF6F4', 'gradient', 'middle', 'HeadSweep', 1.3, 0.38, 0.39, ''], ['Sunfish', '摆摆', 'sunfish', '91B4C2', '627F94', 'D9E6E6', 'gradient', 'middle', 'FinRock', 0.79, 0.39, 0.91, ''], ['Paddle', '桨桨', 'paddle', 'A69D93', '615D60', 'EAD9C8', 'gradient', 'middle', 'PaddleSweep', 1.14, 0.39, 0.41, '']]):
  run(row,j,False,True)
 print('REFERENCE CANDIDATES COMPLETE',len(manifest));sys.exit(0)
mfile=P/'review'/'new_manifest.json'
if mfile.exists() and 'test' not in args:manifest=json.loads(mfile.read_text(encoding='utf8'))
done={x['key'] for x in manifest};errors=[]
for j,row in enumerate(defs):
 if 'partners' in args:break
 if 'test' in args and j!=0:continue
 if any(a.startswith('only=') for a in args) and row[0] not in next(a[5:] for a in args if a.startswith('only=')).split(','):continue
 k=f'{j+17:02d}_{row[0]}'
 if k in done and (P/'GLB'/(k+'.glb')).exists() and 'force' not in args:continue
 if k in done:manifest[:]=[x for x in manifest if x['key']!=k]
 try:run(row,j+16)
 except Exception as exc:
  import traceback;traceback.print_exc();errors.append((k,str(exc)));print('ERROR',k,str(exc),flush=True)
for j,row in enumerate(partners):
 if 'test' in args or any(a.startswith('only=') for a in args):break
 k=f'P{j+1:02d}_{row[0]}'
 if k in done and (P/'GLB'/(k+'.glb')).exists() and 'force' not in args:continue
 if k in done:manifest[:]=[x for x in manifest if x['key']!=k]
 try:run(row,j,True)
 except Exception as exc:
  import traceback;traceback.print_exc();errors.append((k,str(exc)));print('ERROR',k,str(exc),flush=True)
(P/'review'/'generation_errors.json').write_text(json.dumps(errors,ensure_ascii=False,indent=2),encoding='utf8')
print('CREATURES COMPLETE',len(manifest),'ERRORS',errors,flush=True)





