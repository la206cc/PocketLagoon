# Character 39 | Editable quad cage, hand-authored loop bridges and sweep profiles.
from pathlib import Path
import sys,math,os,json,bpy as B,bmesh,numpy as np
from mathutils import Vector as V, Quaternion
from math import sin,cos,pi,sqrt,exp,radians
base=Path(__file__).resolve().parents[1]
original=(base/'source/creatures.py').read_text('utf-8-sig')
exec(original[:original.index('defs=json.loads')])
exec(original[original.index('def finish('):original.index('def animate_all(')].replace('=.56','=.35'))
P=base/'Mermaid'
for folder in ('BaseColor','GLB','Blend','Work'):(P/folder).mkdir(exist_ok=True,parents=True)
key='39_Mermaid';name='鲛人 · 捧珠'
N=1024 if 'draft' in args else 2048;TEX=512;pad=N//160;F=4
pts=[];weights=[];faces=[];coords=[];charts=[];bones={}
B.ops.wm.read_factory_settings(use_empty=True);sc=B.context.scene
sc.frame_start=1;sc.frame_end=48;sc.render.fps=24
B.context.preferences.filepaths.save_version=0
tau=pi*2
D=lambda s:'.L' if s==1 else '.R'
def unit(x):return V(x).normalized()
def colour(a,b,axis='v'):
 return lambda u,v:mix(a,b,sat(v if axis=='v' else u))
def link(c,A,B,va,vb,skip=(),seam=0):
 n=max(len(A),len(B))
 def item(row,j,v):
  return row[(j+seam)%len(row)],j/n if len(row)>1 else .5,v
 for j in range(n):
  if (j+seam)%n not in skip:face(c,item(A,j,va),item(A,j+1,va),item(B,j+1,vb),item(B,j,vb))
def patch(c,G):
 for a,b in zip(G,G[1:]):
  for i in range(len(a)-1):face(c,a[i],a[i+1],b[i+1],b[i])
def ringpts(p,A,U,W,n,wt,tw=0,rad=None):
 shape=[]
 for j in range(n):
  a=j*tau/n+tw
  z=1 if rad is None else rad(a)
  shape.append(vert(V(p)+(A*cos(a)+U*sin(a))*z,wt))
 return shape
def sweep(ctrl,n,paint,wh,wt,guide=(0,-1,0),seam=0,ridge=0,offset=0):
 # Each row specifies a centre, width in the tangent plane and relief normal to it.
 ps=[V(v[:3]) for v in ctrl];cc=chart(*wh,paint)
 dist=np.cumsum([0]+[(a-b).length for a,b in zip(ps,ps[1:])]);dist/=dist[-1]
 last=None;rows=[]
 for i,(data,p) in enumerate(zip(ctrl,ps)):
  t=dist[i];w,h=data[3:5]
  a=(p-ps[i-1]).normalized() if i else None;b=(ps[i+1]-p).normalized() if i+1<len(ctrl) else None
  T=(a+b).normalized() if a and b else a or b
  g=V(data[5]) if len(data)>5 else V(guide)
  U=g.cross(T).normalized();A=T.cross(U).normalized()
  if last is not None and U.dot(last)<0:U=-U;A=-A
  last=U
  weight=wt(float(t)) if callable(wt) else one(wt)
  if w==0:row=[vert(p,weight)]
  else:row=ringpts(p,A*h,U*w,None,n,weight,offset,lambda q:1+ridge*cos(3*q+.36*sin(pi*t)))
  if rows:link(cc,rows[-1],row,dist[i-1],t,seam=seam)
  rows.append(row)
 return rows
def cross_section(c,axisA,axisB,n,wt):
 return ringpts(c,V(axisA),V(axisB),None,n,wt)
def hairpaint(u,v):
 # Root shadow, warm reflected light along the edges and a soft double sheen.
 t=sat(v);a=(u-.5)*tau
 r=mix('bc3b80','ff94d5',sm(.025,.37,t))
 r=mix(r,'c43f91',sm(.49,.99,t)*.63)
 r=mix(r,'ff9bd7',.49*sm(.865,1,t))
 r=tint(r,1-.129*S(a*1.5+.29*S(t*6))**2-.11*sm(1.5,2.92,absn(a)))
 r=mix(r,'ffe3f3',.24*np.exp(-((t-.365-.037*C(a*2))/.068)**2)*sm(2.3,.25,absn(a)))
 return mix(r,'ffe6ff',.18*np.exp(-((a-.232*S(6*t))/.213)**2)*sm(.11,.49,t))
def facepaint(u,v):
 a=absn((u-.5)*tau)
 r=mix('f7a696','ffe2c8',sm(.19,.511,v))
 r=mix(r,'ffb49c',sm(.708,.96,v)*.78)
 r=mix(r,'fd707b',.72*glow(a,v,.856,.66,.306,.12))
 r=mix(r,'ee685f',.39*glow(a,v,.0,.616,.166,.045))
 r=mix(r,'bd534c',.38*glow(a,v,.495,.535,.245,.074))
 r=mix(r,'994645',.84*sm(.017,.004,absn(v-.433-.031*(a-.48)**2*11))*sm(.144,.091,absn(a-.48)))
 r=mix(r,'ffe9da',.59*glow(a,v,.802,.634,.033,.014))
 return tint(r,1-.098*sm(1.12,1.68,a))
def scalepaint(u,v):
 a=sat(v);ang=u*tau
 r=mix('12896c','52d98b',sm(.004,.284,a))
 r=mix(r,'119f97',sm(.44,.961,a))
 r=tint(r,.84+.146*C(ang-.32)+.09*S(a*pi))
 # Alternating scallop rows are periodic around the circumference.
 b=a*9.5
 for j in range(10):
  n=11
  x=(u*n+.5*(j%2))%1-.5
  rim=b-j-.92+1.604*x*x
  r=tint(r,1-.28*np.exp(-(rim/.079)**2)+.182*np.exp(-((rim+.136)/.125)**2))
  r=mix(r,'b5ffbc',.32*glow(x,rim,-.19,-.29,.193,.217))
 return r
def dress(u,v):
 x=absn((u-.5)*tau);z=v
 r=mix('ffc6a9','ffdec0',sm(.004,.355,z))
 r=mix(r,'e78276',sm(.69,.94,z)*.52)
 top=mix('822d85','f491cf',sm(.71,.401,z));top=tint(top,1+.067*S(x*24+2*z))
 r=mix(r,top,sm(.325,.359,z)*sm(.681,.635,z))
 return r
def skin(u,v):
 return mix(mix('ffe0c2','ef9386',.23*S(u*pi)**4),'ffbf9d',sm(.76,1,v)*.49)
def fluke(u,v):
 r=mix('128e86','4ad5c7',sm(.03,.78,v))
 r=mix(r,'6abcf2',sm(.15,1,u)*.88)
 r=mix(r,'b9f3cb',sm(.615,1.036,v)*.69)
 k=pi*(u*4+.08*S(pi*v)*S(4*pi*u))
 return tint(r,1-.165*np.exp(-(S(k)/.235)**2)+.078*S(k)**2)
def iris(u,v):
 a=u*2-1;b=v*2-1;d=np.hypot(a,b)
 r=mix('160f22','4c2437',sm(.046,-.78,b))
 r=mix(r,'100d1e',sm(.734,.602,np.hypot(a+.021,b-.152)))
 r=mix(r,'fff7f4',sm(.902,.959,d))
 r=mix(r,'ffffff',sm(.226,.17,np.hypot(a+.254,b-.343)))
 r=mix(r,'ffc6bf',.76*sm(.109,.066,np.hypot(a-.289,b+.494)))
 return r
bone('Root',(0,0,-.53),(0,0,-.19))
bone('Chest',(0,0,-.296),(0,0,.346),'Root')
bone('Head',(0,0,.42),(0,0,1.332),'Chest')
bone('Tail.A',(0,0,-.31),(.212,0,-.895),'Root')
bone('Tail.B',(.212,0,-.895),(.891,0,-1.12),'Tail.A')
bone('Tail.C',(.891,0,-1.12),(1.453,0,-.858),'Tail.B')
# Cross-section of the full silhouette. Chin, clavicle, shell corsage, waist, caudal peduncle.
sections=[
(-.073,1.986,0,0),(-.065,1.937,.303,.335),(-.057,1.83,.515,.57),(-.044,1.647,.683,.729),
(-.016,1.461,.764,.823),(.004,1.334,.791,.848),(.014,1.187,.809,.861),
(.037,1.028,.796,.839),(.073,.889,.761,.78),(.094,.748,.663,.67),(.111,.635,.527,.541),
(.098,.574,.354,.366),(.04,.544,.173,.165),(.038,.472,.151,.153),
(.025,.416,.17,.186),(.014,.382,.198,.299),(.0,.31,.245,.383),
(.002,.193,.282,.409),(.005,.093,.308,.419),(.012,-.026,.303,.38),(.013,-.101,.287,.358),
(.002,-.154,.267,.345),(-.012,-.232,.283,.354),(-.023,-.277,.307,.382),
(-.024,-.302,.333,.414),(-.024,-.337,.368,.448),(-.022,-.389,.369,.456),
(-.02,-.435,.333,.415,0),(-.014,-.54,.367,.451,2),(.006,-.661,.421,.499,9),
(.072,-.801,.452,.506,20),(.217,-.954,.438,.478,38),(.369,-1.037,.428,.428,59),
(.573,-1.12,.378,.387,75),(.784,-1.151,.316,.342,89),(1.003,-1.134,.249,.282,103),
(1.183,-1.084,.206,.232,116),(1.341,-.972,.155,.18,125),(1.439,-.853,.142,.151,130),
(1.502,-.787,.092,.118,134),(1.554,-.742,0,0,134)]
def wtrow(i):
 if i<=12:return one('Head')
 if i<16:return blend(one('Head'),one('Chest'),(i-12)/4)
 if i<=23:return blend(one('Chest'),one('Root'),(i-19)/4)
 if i<31:return blend(one('Root'),one('Tail.A'),(i-24)/6)
 if i<=34:return blend(one('Tail.A'),one('Tail.B'),(i-30)/4)
 return blend(one('Tail.B'),one('Tail.C'),(i-34)/4)
def bodypoint(i,a):
 x,z,r,w,*rest=sections[i];phi=radians(rest[0] if rest else 0)
 fr=max(0,cos(a))
 if 4<=i<=9:
  # Project the cheek pads, flatten frontal plane and tuck the sockets.
  r+=.054*fr*(1-fr)*2+.046*exp(-((i-7.8)/1.2)**2)*sin(a)**2
  r-=.033*exp(-((i-6)/1.245)**2-((abs(a)-.524)/.273)**2)
  r+=.026*exp(-((i-7)/.87)**2-(a/.174)**2)
 if 15<=i<=21:
  z+=.026*fr*.5*(1-cos(6*a))*(i==17)
  if i==17:z-=.065*fr**16
  if i in (18,19):r+=.042*fr*sin(3*a)**2
 if 22<=i<=28:z-=(.092*fr**9-.019*cos(2*a))*min(1,(i-21)/3,(29-i)/2)
 if i in (5,7):
  z+=(.033 if i==5 else -.068)*exp(-((abs(a)-.524)/.343)**2)
 if 15<=i<=22:
  w*=[.97,.865,.754,.748,.79,.816,.867,.943][i-15]
  if 15<=i<=17:
   z+=[.025,.001,-.045][i-15]*abs(sin(a))**3
 return V((x+r*cos(phi)*cos(a),w*sin(a),z+r*sin(phi)*cos(a)))
K=24
rows=[]
for i in range(len(sections)):
 row=[]
 for j in range(K if sections[i][2] else 1):
  a=((j+12)%24-12)*tau/K
  if (i==6 and j in (2,22)) or (i==16 and j in (5,6,7,17,18,19)):
   row.append(None);continue
  row.append(vert(bodypoint(i,a),wtrow(i)))
 rows.append(row)
faceUV=chart(576,348,facepaint);torso=chart(309,162,dress)
sash=chart(313,47,lambda u,v:mix('126451','69eea5',sm(.0,.49,1-absn(v-.39)*.979)*(.72+.27*C((v-.34)*5))))
tailUV=chart(398,383,scalepaint)
faceV=[0,.098,.193,.285,.37,.46,.555,.638,.707,.774,.832,.89,.953,.983,1.]
for i in range(len(rows)-1):
 if i<14:c,va,vb=faceUV,faceV[i],faceV[i+1]
 elif i<23:c,va,vb=torso,(i-14)/9,(i-13)/9
 elif i<27:c,va,vb=sash,(i-23)/4,(i-22)/4
 else:c,va,vb=tailUV,(i-27)/13,(i-26)/13
 omit=([1,2,21,22] if i in (5,6) else [4,5,6,7,16,17,18,19] if i in (15,16) else [])
 link(c,rows[i],rows[i+1],va,vb,omit,12)
def circlepatch(c,A,B,ra,rb,phase):
 n=max(len(A),len(B))
 def el(row,j,r):return row[j%len(row)],.5+r*.5*sin(phase+j*tau/n),.5+r*.5*cos(phase+j*tau/n)
 for j in range(n):face(c,el(A,j,ra),el(A,j+1,ra),el(B,j+1,rb),el(B,j,rb))
def eyes(s):
 j=(s*2)%24
 A=[rows[i][j+d] for i,d in [(5,0),(5,1),(6,1),(7,1),(7,0),(7,-1),(6,-1),(5,-1)]]
 p=V((.725,.416*s,1.153))
 out=unit((.889,.456*s,.021));lat=unit((-out.y,out.x,0));up=unit((-.02,0,1))
 n='Eye'+D(s);bone(n,p,p+V((0,0,.176)),'Head')
 ra=1
 for k,(size,depth) in enumerate([(1.151,-.004),(1.064,.008),(.964,.001)]):
  B1=ringpts(p+out*depth,up*(.149*size),lat*(.138*size),None,8,blend(one('Head'),one(n),[.02,.46,1.][k]))
  def fuv(row,i,fac):
   i=i%8
   if fac==0:
    du=[0,1,1,1,0,-1,-1,-1][i]/24
    vv=[.46,.46,.555,.638,.638,.638,.555,.46][i]
   else:
    du=fac*.0282*sin(i*pi/4);vv=.555-fac*.062*cos(i*pi/4)
   return row[i],.5+s/12+du,vv
  for m in range(8):
   f=[0,1.135,1.053,.96]
   face(faceUV,fuv(A,m,f[k]),fuv(A,m+1,f[k]),fuv(B1,m+1,f[k+1]),fuv(B1,m,f[k+1]))
  A=B1
 c=chart(102,112,iris);ra=1
 for size,d in [(.907,.032),(.63,.054),(0,.063)]:
  B1=ringpts(p+out*d,up*(.151*size),lat*(.138*size),None,8,one(n)) if size else [vert(p+out*d,one(n))]
  circlepatch(c,A,B1,ra,size,0);A=B1;ra=size
def ears(s):
 p=V((.133,.795*s,.989));N=unit((.265,s,.012))
 T=unit((1,-.265*s,0));up=V((0,0,1))
 c=chart(106,104,lambda u,v:mix('ef8977','ffe5c5',sm(.21,.411,np.hypot(u-.5,v-.5))))
 A=[vert(p+N*.073,one('Head'))];r=0
 for k,(size,h) in enumerate([(.39,.067),(.59,.131),(.872,.128),(1,.057),(.84,-.077),(0,-.132)]):
  if k==4:c=chart(42,42,colour('d58474','f7b798'))
  B1=ringpts(p+N*h,up*size*.188,T*size*.197,None,10,one('Head')) if size else [vert(p+N*h,one('Head'))]
  circlepatch(c,A,B1,r,size,0);r=size;A=B1
for s in (-1,1):eyes(s);ears(s)
bone('Smile',(.844,0,1.017),(.844,0,1.107),'Head')
sweep([(.849-.006*t*t,.069*t,1.006+.038*t*t,.016 if abs(t)<1 else 0,.014) for t in np.linspace(-1,1,9)],5,colour('b13946','b5434d'),(46,24),'Smile',guide=(1,0,0))

pearl=V((.829,0,.309));pr=.298
def arms(s):
 tag=D(s);upper='Arm'+tag;lower='Forearm'+tag;hand='Hand'+tag
 bone(upper,(.005,s*.31,.285),(.203,s*.465,-.014),'Chest')
 bone(lower,(.203,s*.465,-.014),(.61,s*.298,.103),upper)
 bone(hand,(.61,s*.298,.103),(.89,s*.229,.189),lower)
 at=lambda i,d:rows[i][((6+d)*s)%24]
 row=[at(15,0),at(15,-1),at(15,-2),at(16,-2),at(17,-2),at(17,-1),at(17,0),at(17,1),at(17,2),at(16,2),at(15,2),at(15,1)]
 for idx in row:weights[idx]=blend(one('Chest'),one(upper),.32)
 # sweep transport with explicit biceps, elbow crease, ulna and palm supports
 centers=[(.014,.357,.292),(.014,.4,.286),(.055,.473,.207),(.093,.501,.103),(.147,.514,.001),(.214,.499,-.056),(.304,.459,-.061),(.412,.421,-.02),(.538,.359,.043),(.613,.328,.079),(.67,.304,.114),(.727,.292,.135),(.789,.282,.166),(.842,.274,.191)]
 ps=[V((x,s*y,z)) for x,y,z in centers]
 radii=[(.135,.136),(.12,.132),(.131,.144),(.135,.14),(.126,.131),(.131,.137),(.144,.15),(.15,.149),(.133,.124),(.114,.111),(.122,.099),(.143,.093),(.148,.084),(.142,.071)]
 c=chart(164,252,skin);v0=0
 for i in range(1,len(ps)):
  p=ps[i];T=(ps[min(i+1,len(ps)-1)]-ps[i-1]).normalized()
  if i==1:
   A=unit((0,.401*s,1));U=V((1,0,0))
  elif i==2:
   A=unit((.23,.85*s,.54));U=unit((1,-.33*s,.175))
  elif i==3:
   A=unit((.606,.721*s,.41));U=unit((.728,-.633*s,.226))
  elif i==4:
   A=unit((.645,.321*s,.703));U=unit((.336,-.941*s,.082))
  elif i<4:
   U=unit(V((1,0,0))-T*T.x);A=unit(U.cross(T)*s)
  else:
   A=unit(V((0,0,1))-T*T.z);U=unit(T.cross(A)*s)
  wt=blend(one(upper),one(lower),(i-3)/4) if i<8 else blend(one(lower),one(hand),(i-8)/3)
  h,w=radii[i]
  nxt=ringpts(p,A*h,U*w,None,12,wt)
  link(c,row,nxt,v0,i/13,seam=3)
  row=nxt;v0=i/13
 # Three stylised fingers share the palm's last edge loop and two internal web edges.
 for k,(ids,length) in enumerate([([0,1,2,10,11],.125),([2,3,4,8,9,10],.129),([4,5,6,7,8],.103)]):
  arr=[row[i] for i in ids];o=sum([V(pts[i]) for i in arr],V())/len(arr)
  cc=chart(43,62,colour('ffccad','ffaf99'));v0=0
  for t,scale in [( .193,.89),(.59,.98),(.88,.744),(1,0)]:
   p=o+V((length*t,-s*(.013*t+.044*t*t),(.065+k*.007)*t-.004*t*t))
   normal=(p-pearl).normalized()
   p=pearl+normal*((p-pearl).length*(1-t)+(.317+.011*scale)*t)
   new=[]
   if scale:
    for j in ids:
     initial=V(pts[row[j]])-o;vec=(initial*.245+initial.normalized()*.039)*scale
     new.append(vert(p+vec,one(hand)))
   else:new=[vert(p,one(hand))]
   link(cc,arr,new,v0,t);arr=new;v0=t
 sweep([(.636,s*.279,.136,0,0),(.649,s*.285,.202,.071,.058),(.675,s*.272,.264,.059,.056),
        (.708,s*.268,.308,.058,.049),(.737,s*.272,.331,.04,.042),(.765,s*.273,.346,0,0)],7,colour('f5ae94','ffcfac'),(49,58),hand,(0,s,0))
for s in (-1,1):arms(s)
# Interior gradient, refracted crescent and reflected softbox, all on the same albedo.
def nacre(u,v):
 a=(u-.5)*tau
 x=S(a)*S(v*pi);y=C(pi*v)
 r=mix('e24588','ffd6df',sm(-.038,.971,y));r=mix(r,'ff98bb',sm(-.107,-.84,y))
 r=mix(r,'ffecff',.82*glow(x,y,.36,-.462,.43,.252))
 r=mix(r,'fff3ff',.65*sm(.834,.991,np.hypot(x,y)))
 r=mix(r,'ffffff',sm(1.19,.71,((x+.362)/.233)**2+((y-.438)/.225)**2))
 return mix(r,'fffafd',sm(1.3,.44,((x-.62)/.078)**2+((y-.31)/.092)**2))
bone('Pearl',(.203,0,-.014),pearl,'Chest')
c=chart(197,132,nacre);A=[vert(pearl+V((0,0,pr)),one('Pearl'))]
for i in range(1,11):
 a=pi*i/10
 b=[vert(pearl+pr*V((sin(a)*cos(tau*j/16-.76-pi),sin(a)*sin(tau*j/16-.76-pi),cos(a))),one('Pearl')) for j in range(16)] if i<10 else [vert(pearl-V((0,0,pr)),one('Pearl'))]
 link(c,A,b,(i-1)/10,i/10);A=b
# Broad flukes turn forward to frame the pearl. Rails follow the leading and trailing edges.
def fluke_mesh(index,rails,shift):
 n='Fluke'+str(index)
 bone(n,(1.435,0,-.86),rails[3][0],'Tail.C')
 bone(n+'.Tip',rails[3][0],rails[-1][0],n)
 shared={};cols=12
 for side in (-1,1):
  c=chart(157,226,fluke);G=[]
  for j,(a,b,thick) in enumerate(rails):
   t=j/(len(rails)-1);row=[]
   for k in range(cols+1):
    u=k/cols
    p=V(a).lerp(V(b),u);edge=min(u,1-u)
    w=sin(pi*u)**.48
    p.y+=shift*sin(pi*t)*sin(pi*u)+side*thick*w*(1-.154*cos(8*pi*u))
    p.z+=.045*sin(pi*u)*sin(t*pi)
    wt=blend(one('Tail.C'),one(n),t/.31)
    wt=blend(wt,one(n+'.Tip'),(t-.364)/.598)
    idx=shared.get((j,k))
    if idx is None:
     idx=vert(p,wt)
     if j in (0,len(rails)-1) or k in (0,cols):shared[j,k]=idx
    row.append((idx,.5+(u-.5)*(.26+.74*sin(pi*t)**.68),t))
   G.append(row)
  patch(c,G)
fluke_mesh(0,[
 ((1.308,.048,-.945),(1.515,.032,-.808),0),
 ((1.273,.11,-.818),(1.662,.085,-.677),.068),
 ((1.169,.149,-.602),(1.858,.116,-.487),.12),
 ((1.076,.211,-.317),(1.936,.179,-.213),.142),
 ((1.127,.235,-.03),(1.928,.206,.055),.135),
 ((1.258,.208,.163),(1.814,.152,.277),.11),
 ((1.413,.122,.317),(1.698,.087,.469),.058),
 ((1.552,.078,.476),(1.635,.075,.502),0)],-.112)
fluke_mesh(1,[
 ((1.34,-.014,-.899),(1.394,-.021,-1.017),0),
 ((1.541,-.098,-.693),(1.734,-.109,-1.068),.078),
 ((1.722,-.119,-.473),(2.082,-.16,-1.056),.139),
 ((1.83,-.151,-.186),(2.448,-.138,-.904),.172),
 ((1.981,-.145,.022),(2.673,-.086,-.631),.158),
 ((2.183,-.103,.146),(2.828,-.019,-.342),.121),
 ((2.47,-.006,.236),(2.925,.058,-.056),.076),
 ((2.721,.061,.294),(2.989,.103,.174),.043),
 ((2.89,.106,.304),(2.985,.118,.269),0)],-.121)

bone('Hair',(-.577,0,.894),(-.9,0,-.43),'Head')
bone('Hair.End',(-.9,0,-.43),(-1.302,0,-1.218),'Hair')
def tresswt(t):
 if t<.45:return blend(one('Head'),one('Hair'),(t-.219)/.225)
 return blend(one('Hair'),one('Hair.End'),(t-.465)/.341)
# One sculpted bell from crown to lower curl. Offset each lobe along the flow.
def hairbase(u,v):
 r=hairpaint(u,v)
 r=tint(r,1-.38*sm(.203,.029,absn(u-.5))*sm(.367,.59,v))
 r=mix(r,'96256d',.136*sm(.412,.81,v))
 return r
c=chart(592,482,hairbase)
cap=[(-.173,2.178,.0,.0,.0),(-.169,2.149,.274,.312,.0),(-.157,2.067,.502,.543,.025),(-.148,1.917,.671,.74,.046),
 (-.144,1.734,.803,.88,.076),(-.144,1.528,.885,.97,.111),(-.159,1.308,.891,.994,.142),(-.238,1.152,.824,.968,.187),
 (-.337,.966,.714,.927,.174),(-.446,.793,.608,.901,.138),(-.539,.56,.534,.872,.096),(-.611,.276,.544,.862,.042),
 (-.722,-.053,.577,.876,.042),(-.916,-.369,.67,.856,.061),(-1.089,-.717,.749,.807,.047),
 (-1.141,-1.026,.707,.74,-.031),(-1.086,-1.274,.584,.613,-.068),(-1.061,-1.427,.392,.442,-.039),
 (-1.063,-1.51,.19,.242,-.017),(-1.104,-1.531,0,0,0)]
prev=None
for i,(x,z,r,w,d) in enumerate(cap):
 t=i/(len(cap)-1);row=[]
 for j in range(24 if r else 1):
  a=j*tau/24-pi;aa=a+.16*sin(t*7)*max(0,t-.296)
  f=max(0.,cos(aa))
  volume=1+.086*cos(6*aa+1.59*sin(6*t))*min(1,max(0,(t-.237)*5))
  p=(x+r*cos(aa)*volume,w*sin(aa)*volume,z+d*f**1.7)
  row.append(vert(p,tresswt(t)))
 if prev:link(c,prev,row,(i-1)/(len(cap)-1),t)
 prev=row
# Section guides map scalp normal and lock direction independently.
for s in [-1,1]:
 guide=(0,s,0)
 sweep([(.154,s*.591,1.631,0,0),(.269,s*.728,1.453,.107,.082),(.337,s*.781,1.263,.136,.107),(.32,s*.804,1.088,.103,.075),(.354,s*.823,.98,.054,.039),(.384,s*.831,.949,0,0)],8,hairpaint,(94,123),'Head',guide,4)
 sweep([(-.454,s*.609,1.71,0,0),(-.509,s*.62,1.186,.19,.119),(-.479,s*.72,.735,.27,.154),
  (-.463,s*.778,.273,.279,.174),(-.546,s*.826,-.195,.316,.199),(-.873,s*.855,-.406,.324,.211),
  (-1.086,s*.806,-.609,.254,.175),(-1.163,s*.771,-.779,.189,.103),(-1.127,s*.719,-.994,.095,.073),(-.96,s*.695,-1.115,0,0)],10,hairpaint,(187,412),tresswt,guide,5,.049)
 # Rolled lock follows a decreasing radius all the way to the tip.
 sweep([(-.554,s*.371,1.627,0,0),(-.705,s*.421,1.142,.179,.115),(-.874,s*.602,.738,.285,.221),(-.926,s*.624,.334,.274,.26),
 (-1.136,s*.611,.008,.313,.291),(-1.497,s*.604,-.244,.337,.296),(-1.815,s*.54,-.621,.351,.307),
 (-1.872,s*.531,-1.011,.324,.304),(-1.651,s*.592,-1.338,.282,.28),(-1.364,s*.652,-1.464,.232,.223),
 (-1.061,s*.774,-1.39,.196,.178),(-.918,s*.826,-1.193,.153,.151),(-.961,s*.864,-.981,.143,.141),
 (-1.131,s*.891,-.907,.111,.117),(-1.269,s*.893,-.988,.086,.09),(-1.261,s*.906,-1.12,.061,.064),(-1.143,s*.918,-1.169,0,0)],12,hairpaint,(251,534),tresswt,guide,6,.034)
# Side part sculpted in 3 dimensions and wrapped into the temple.
sweep([(.487,.412,1.899,0,0,(.71,.39,.49)),(.59,.34,1.891,.139,.124,(.7,.35,.516)),(.694,.224,1.829,.236,.158,(.85,.26,.49)),
 (.803,.021,1.694,.248,.144,(.91,.026,.411)),(.777,-.242,1.595,.221,.142,(.88,-.316,.32)),(.661,-.508,1.474,.201,.128,(.799,-.568,.271)),
 (.464,-.731,1.388,.15,.108,(.55,-.785,.248)),(.231,-.874,1.41,.089,.082,(.335,-.925,.169)),(.092,-.918,1.49,0,0,(0,-1,0))],
 12,hairpaint,(219,316),'Head',seam=6,ridge=.03)
sweep([(.321,.104,1.964,0,0,(.46,.14,.71)),(.521,.332,1.86,.134,.119,(.61,.425,.56)),(.624,.551,1.677,.194,.132,(.71,.56,.43)),(.576,.754,1.504,.177,.136,(.54,.79,.28)),(.406,.861,1.377,.144,.116,(.41,.814,.21)),(.22,.887,1.29,.067,.059,(.39,.91,.22)),(.08,.873,1.326,0,0,(0,1,0))],10,hairpaint,(143,198),'Head',seam=5)
# Tiny mother-of-pearl trim aligned to the V of the bodice.
def brooch():
 p=V((.294,0,.124));n=unit((1,0,.31))
 c=chart(65,63,lambda u,v:mix('fdb850','fffac9',sm(.441,.102,np.hypot(u-.5,v-.5))))
 A=[vert(p-n*.03,one('Chest'))];r=0
 for f,h in [(.88,.004),(1,.023),(.58,.051),(0,.067)]:
  row=[]
  for j in range(10 if f else 1):
   b=j*pi/5;w=f*(.09 if j%2==0 else .047)
   row.append(vert(p+n*h+V((-.024*cos(b)*f,w*sin(b),w*cos(b))),one('Chest')))
  circlepatch(c,A,row,r,f,0);r=f;A=row
brooch()
rig,ob,tri=finish()
print('CAGE',len(pts),'TRIS',tri,'QUADS',sum(len(f)==4 for f in faces),'OPEN',sum(1 for i in ob.data.vertices if not i.groups),flush=True)
mod=ob.modifiers.new('Silhouette · Catmull-Clark','SUBSURF');mod.levels=2;mod.render_levels=2
def stage():
 sc.render.engine='CYCLES';sc.cycles.samples=5 if 'draft' in args else 16;sc.cycles.use_denoising=True
 sc.render.resolution_x=sc.render.resolution_y=820 if 'draft' in args else 1600
 sc.render.resolution_percentage=100;sc.render.film_transparent=True
 sc.view_settings.view_transform='Khronos PBR Neutral'
 sc.world=B.data.worlds.new('Porcelain');sc.world.use_nodes=True
 sc.world.node_tree.nodes['Background'].inputs[0].default_value=(.448,.412,.52,1)
 for j,(p,en,size,hue) in enumerate([((3.5,-4,6),512,4,(1,.882,.826)),((5,3,1),362,4,(.86,.901,1)),((-3,2,5),800,3,(1,.621,.817)),((1,-3,-3),145,4,(.91,.93,1)),((-4,-2,2),328,3,(1,.81,1))]):
  d=B.data.lights.new('Atelier '+str(j+1),'AREA');d.energy=en;d.shape='DISK';d.size=size;d.color=hue
  o=B.data.objects.new(d.name,d);sc.collection.objects.link(o);o.location=p;o.rotation_euler=(-V(p)).to_track_quat('-Z','Y').to_euler()
 cam=B.data.cameras.new('Portrait');cam.type='ORTHO';cam.ortho_scale=4.65
 o=B.data.objects.new('Portrait',cam);sc.collection.objects.link(o);sc.camera=o
 aim(48)
def aim(a):
 p=V((.24,0,.22));q=V((cos(radians(a)), -sin(radians(a)),.102))
 sc.camera.location=p+q*10;sc.camera.rotation_euler=(-q).to_track_quat('-Z','Y').to_euler()
def render(name):
 sc.render.filepath=str(P/'Work'/(name+'.png'));B.ops.render.render(write_still=True)
stage()
if 'draft' in args:
 B.ops.wm.save_as_mainfile(filepath=str(P/'Work'/'study.blend'),compress=True)
 render('study')

def animate():
 modes=[('Idle',72),('Swim',48),('Glide',48),('SwimFast',24),('Greet',29),('Happy',29),('Eat',19),('Blink',9),('TurnLeft',19),('TurnRight',19),('GiftTear',48)]
 tracks=[]
 rig.animation_data_create()
 for mode,dur in modes:
  action=B.data.actions.new(mode);action.use_fake_user=True;rig.animation_data.action=action
  for f in sorted(set(range(0,dur+1,2))|{dur}):
   u=f/dur;t=tau*u;env=sin(pi*u)**2
   phase=t*(2 if mode in ('Swim','Happy') else 1)
   amp={'Idle':.19,'Glide':.38,'Swim':.83,'SwimFast':1.13,'Happy':.75}.get(mode,.34)
   turn=env*(1 if mode=='TurnLeft' else -1 if mode=='TurnRight' else 0)
   present=sm(.0,.41,u)*sm(1.,.613,u) if mode=='GiftTear' else 0.
   wink=env if mode=='Blink' else (.85*exp(-((u-.431)/.127)**2)*env if mode=='Happy' else 0)
   nod=sin(t)*env if mode=='Greet' else 0
   for pb in rig.pose.bones:
    n=pb.name;rx=ry=rz=0.;delta=V();scale=V((1,1,1))
    if n=='Root':
     delta.z=.083*sin(t)*(.7+amp*.3)+.1*present+(.09*env*sin(t*2) if mode=='Happy' else 0)
     delta.y=.026*sin(phase)*amp
     rx=amp*2.9*sin(t);ry=1.87*cos(t)*amp;rz=turn*37
    elif n=='Chest':
     ry=2.72*sin(t+.21)*amp-5.4*present;rz=2.67*amp*cos(phase)+5*turn
    elif n=='Head':
     rx=6*nod;ry=-2.9*sin(t-.68)*amp+5.4*nod-3*present+(4*env if mode=='Eat' else 0);rz=-2*amp*cos(t)+7*turn
    elif n=='Tail.A':ry=3.8*amp*sin(phase-.63);rx=5*amp*sin(phase-.54)+5*turn
    elif n=='Tail.B':ry=6.9*amp*sin(phase-1.28);rz=5*amp*sin(phase-1.23)-9*turn
    elif n=='Tail.C':ry=8.8*amp*sin(phase-2.15);rz=5.7*amp*sin(phase-2.06)-11*turn
    elif n.startswith('Fluke'):
     w=1 if '0' in n else -1
     lag=3.53 if 'Tip' in n else 2.92
     rx=amp*6*sin(phase-lag);ry=amp*(7+.9*w)*sin(phase-lag+.23)+w*3.7*env
     rz=amp*3.4*cos(phase-lag)
    elif n.startswith('Hair'):
     lag=1.31 if n=='Hair' else 2.39
     ry=amp*5.7*sin(phase-lag)+3*present;rx=amp*4*cos(phase-lag)
    elif n.startswith('Forearm') or n=='Pearl':
     # Identical XZ elbow pivots keep the pearl fixed relative to both palms.
     ry=amp*1.9*sin(t-.22)-9*present-3.7*nod-(4*env if mode=='Eat' else 0)
    elif n.startswith('Eye'):scale.y=1-.914*wink
    elif n=='Smile':
     scale.y=1+(.55*env if mode=='Happy' else .23*env if mode=='Eat' else 0)
    q=pb.bone.matrix_local.to_quaternion()
    pb.rotation_quaternion=q.inverted()@Quaternion((1,0,0),radians(rx))@Quaternion((0,1,0),radians(ry))@Quaternion((0,0,1),radians(rz))@q
    pb.scale=scale;pb.location=q.inverted()@delta
    for prop in ('rotation_quaternion','location','scale'):pb.keyframe_insert(prop,frame=f+1)
  tracks.append(action)
 rig.animation_data.action=None
 for a in tracks:
  tr=rig.animation_data.nla_tracks.new();tr.name=a.name
  st=tr.strips.new(a.name,1,a);st.name=a.name;tr.mute=True
 rig.animation_data.action=tracks[1];sc.frame_set(1)
def view():
 sc.render.filepath='//../Portrait.png'
 rig.hide_set(True)
 B.ops.object.select_all(action='DESELECT')
 for o in sc.objects:
  if o.type in ('LIGHT','CAMERA'):o.hide_set(True)
 B.context.view_layer.objects.active=ob
 for screen in B.data.screens:
  for area in screen.areas:
   if area.type!='VIEW_3D':continue
   sp=area.spaces.active;sp.shading.type='SOLID';sp.shading.light='STUDIO';sp.shading.color_type='TEXTURE'
   try:sp.shading.studio_light='paint.sl'
   except:pass
   sp.overlay.show_cursor=False;sp.overlay.show_floor=False;sp.overlay.show_relationship_lines=False
   sp.overlay.show_axis_x=False;sp.overlay.show_axis_y=False;sp.overlay.show_extras=False
   sp.shading.background_type='VIEWPORT';sp.shading.background_color=(.195,.205,.277)
   sp.region_3d.view_perspective='ORTHO';sp.region_3d.view_rotation=sc.camera.rotation_euler.to_quaternion()
   sp.region_3d.view_location=(.2,0,.21);sp.region_3d.view_distance=5.02
def export():
 from glb_roots import promote
 rig.hide_set(False);rig.animation_data.action=None
 for tr in rig.animation_data.nla_tracks:tr.mute=False
 ob.modifiers.remove(mod)
 def write(f):
  ob.select_set(True);rig.select_set(True);B.context.view_layer.objects.active=rig
  B.ops.export_scene.gltf(filepath=str(f),use_selection=True,export_animation_mode='NLA_TRACKS',export_frame_range=False,export_anim_slide_to_zero=True,export_apply=False)
  promote(f)
 write(P/'GLB'/'Mermaid_Detail.glb')
 # Keep eyelid and knuckle contours during the screen-size reduction.
 rig.data.pose_position='REST'
 B.context.view_layer.objects.active=ob;rig.select_set(False)
 arm=ob.modifiers[0];arm.show_viewport=False
 sub=ob.modifiers.new('Surface','SUBSURF');sub.levels=1
 B.ops.object.modifier_move_up(modifier=sub.name);B.ops.object.modifier_apply(modifier=sub.name)
 mask=ob.vertex_groups.new(name='LOD Budget')
 seamset={idx for e in ob.data.edges if e.use_seam for idx in e.vertices}
 for v in ob.data.vertices:
  nm=ob.vertex_groups[max(v.groups,key=lambda g:g.weight).group].name
  w=.958 if nm=='Smile' else .59 if nm.startswith(('Eye','Hand')) else .19 if nm.startswith(('Arm','Chest','Forearm')) else .035
  if v.index in seamset:w=max(w,.574)
  mask.add([v.index],w,'REPLACE')
 arm=ob.modifiers[0];arm.show_viewport=False
 dec=ob.modifiers.new('Aquarium LOD','DECIMATE');dec.ratio=.143;dec.vertex_group=mask.name;dec.vertex_group_factor=4.0;dec.invert_vertex_group=True
 B.ops.object.modifier_move_up(modifier=dec.name);B.ops.object.modifier_apply(modifier=dec.name)
 ob.vertex_groups.remove(ob.vertex_groups['LOD Budget']);ob.modifiers[0].show_viewport=True
 rig.data.pose_position='POSE'
 # Normalise with a hard limit of four influences per exported vertex.
 for v in ob.data.vertices:
  groups=sorted([(g.weight,g.group) for g in v.groups],reverse=True)
  total=sum(x[0] for x in groups[:4])
  for w,j in groups[4:]:ob.vertex_groups[j].remove([v.index])
  for w,j in groups[:4]:ob.vertex_groups[j].add([v.index],w/total,'REPLACE')
 bm=bmesh.new();bm.from_mesh(ob.data);print('NON MANIFOLD',sum(not e.is_manifold for e in bm.edges));bm.free()
 print('SMILE',sum(any(g.group==ob.vertex_groups['Smile'].index for g in v.groups) for v in ob.data.vertices))
 print('GAME',len(ob.data.vertices),len(ob.data.loop_triangles))
 write(P/'GLB'/(key+'.glb'))
if 'draft' not in args:
 animate();view()
 for im in B.data.images:
  if im.packed_file:im.filepath='//../BaseColor/'+im.name
 B.ops.wm.save_as_mainfile(filepath=str(P/'Blend'/(key+'.blend')),compress=True,relative_remap=False)
 export()

