from pathlib import Path
import ast
base=Path(__file__).resolve().parents[1]
old=(base/'source/creatures.py').read_text('utf-8-sig')
exec(old[:old.index('def sphere(')])
exec(old[old.index('def finish('):old.index('def run(')].replace('=.56','=.38').replace("if n=='Smile':loc.x=-.18*env","if n=='Smile':loc.x=-.03*env").replace("loc.x=-.18*env","loc.x=-.03*env").replace("loc.x=.22*env","loc.x=.04*env").replace("scale.y+=.35","scale.y+=.19").replace('sg*20*env','sg*10*env').replace('28*sin(2*pi*u)','10*sin(2*pi*u)').replace("if n=='Body':q.z", """if n.startswith('Wing') and kind=='ray':q.x=sg*amp*(24 if 'Tip' in n else 16)*sin(phase-(1.5 if 'Tip' in n else .4))
    if n.startswith(('Hair','FlowerStem','Crown','Tear','Cloud','Star')):q.y=amp*6*sin(t-.4)
    if n=='Body':q.z"""))
candidates=ast.literal_eval(old.split('for j,row in enumerate([[')[1].split(']]):')[0].join(['[[',']]']))
N=1024;TEX=512;pad=8
# Proportions: nose reach, depth, height, eye longitude and height, radius.
spec={
17:'607b9a 2d3e5f ffe3df  .81 .58 .29 .67 .12 .114',
18:'f14f35 b91d25 fff1ce  .83 .62 .682 .59 .166 .145',
19:'ffc4d0 f382a1 fff5ee  .88 .707 .791 .659 .1 .199',
20:'ee9294 c64554 ffe1d9  1.26 .403 .47 1.015 .124 .119',
21:'29437a 11254d 86bef2  1.05 .72 .682 .772 .054 .183',
22:'56d6a1 159571 dfffe9  1.28 .34 .38 1.008 .1 .139',
23:'ff9d24 e75b15 fff0bf  .948 .626 .626 .707 .122 .18',
24:'6858aa 352564 bcdcf9  .81 .57 .295 .67 .125 .117',
25:'f7daab ffefdc e89257  1.13 .925 .613 .892 .238 .127',
26:'b684d8 765295 e5cff1  1.00 .53 .729 .704 .344 .17',
27:'7689a3 354d68 eff6ff  1.048 .759 .822 .807 .169 .227',
28:'c4975c 624949 ffdda1  1.087 .85 .799 .82 .301 .165',
29:'ebc373 ad7a39 fff4bf  1.52 .15 .159 1.29 .05 .064',
31:'78b9ef 4789c8 edfaff  1.245 .401 .416 1 .111 .118',
32:'536352 2a3743 c9c4ac  1.212 .64 .51 .916 .151 .124',
33:'58dda3 2ab081 d0ffed  .82 .646 .666 .631 .135 .17',
34:'ff9194 ea4866 ffe0d2  .968 .676 .678 .704 .133 .21',
35:'a363de 6d48aa e1baf7  .913 .69 .71 .687 .143 .169',
36:'ff9223 e95c16 ffe5b1  .947 .697 .604 .805 .067 .146',
37:'f99a28 bd511c ffd075  .921 .704 .655 .69 .104 .15',
38:'6abede 733ab4 ece4ff  1.23 .443 .482 .961 .111 .144',
39:'ffcab4 e98495 ffe7c9  .86 .536 .58 .675 .092 .089',
40:'524f9d 201445 44ccee  .961 .895 .84 .719 .194 .185',
41:'9fcc42 497523 fbf5b2  .556 .372 .357 .372 .081 .112',
42:'86c65e 3f7027 e3efa1  .91 .521 .544 .673 .076 .163',
43:'ffe29c dea653 fff2c3  .895 .721 .814 .697 .347 .113',
44:'f3be59 b87d33 fff0ac  1.37 .293 .31 1.13 .047 .119',
45:'ff5978 b72854 ffc0ce  .933 .562 .559 .742 .151 .159',
46:'59d9ac 26a487 b1efc6  .932 .688 .689 .801 .148 .235',
48:'627e9d 324969 bbccd1  .963 .699 .71 .739 .18 .306',
49:'182933 101c29 31465a  1.084 .74 .737 .829 .121 .211',
50:'8bcd4c 448a2b edffc2  .644 .485 .496 .511 .092 .12',
51:'f5d18b b77939 fff0c7  1.328 .385 .42 1.086 .107 .131',
53:'f87991 df477a fff1dc  1.028 .613 .63 .845 .12 .135',
101:'633399 281247 b48cde  .792 .51 .522 .608 .098 .145',
102:'fc9187 d65651 ffc8a5  .989 .734 .711 .78 .194 .157',
103:'dfae6e 97603b ffe3ae  1.178 .464 .536 .975 .112 .128',
104:'a989bf 72548c e2cbed  .99 .78 .592 .754 .125 .161',
105:'d8a9b1 965f79 eac5d0  1.034 .728 .685 .789 .159 .183',
106:'d6a25c 936431 f2cf9c  1.03 .648 .617 .877 .101 .148',
107:'76a9d2 385e86 d9edff  1.145 .458 .483 .95 .098 .107',
108:'8199a6 526574 c2d1d7  .933 .363 .859 .731 .175 .136',
109:'9e8470 59403b efd4bd  1.106 .487 .462 .831 .123 .141'}
def hue(a,b):
 return lambda u,v:mix(a,b,sm(.05,.99,u))
def paint(u,v):
 t=np.interp(sat(u),ar,np.arange(len(ar))).astype('f')
 x,w,h,m=np.moveaxis(spline(prof,t),-1,0)
 q=np.clip((v-.5)*2/np.maximum(.001,(np.maximum(0,h/depth)**.69)),-1,1)
 z=m+h*S(q*pi/2);a=x/L;b=z/H
 r=mix(pal[0],pal[1],sm(-.03,1.05,b)*.86)
 r=mix(r,pal[2],sm(-.124,-.46,b-.041*C(x*6)))
 if I in [17,24]:r=mix(r,pal[2],sm(.04,-.26,b))
 if I in [18,19,21,23,26,27,33,35,37,38,40,41,43,45,46,48,50,53,101,102,103,104,105]:
  if I in (19,35,38):r=mix(r,'ffe0ec',sm(.45,.53,a+.16*b))
  if I==40:r=mix('34c9ef','372574',sm(-.78,.84,b))
  if I==38:
   grad=['e474dc','ff7a70','ffbd3e','b7ea3f','29d5bf','6988f7','a551ef']
   r=col(grad[0])
   for j,co in enumerate(grad[1:]):r=mix(r,co,sm(-.9+j*.259,-.646+j*.259,a-.095*b))
   r=mix(r,'fff0f9',sm(.48,.58,a+.146*b))
  r=mix(r,'ff727c',.73*glow(x,z,ex-er*.81,ez-er*1.17,er*1.17,er*.665))
 if I in [17,18,20,22,24,28,31,32,33,40,41,42,48,102,103,106,108,109]:
  for j in range(25):
   cx=L*(-.88+1.4*(j*.618%1));cz=H*((j*.337%1)*.74+.025)
   size=(.019+.057*(j*.44%1))*(1.57 if I in (17,24,32,42,48) else 1)
   d=((x-cx)/size)**2+((z-cz)/(.75*size))**2
   r=mix(r,'92ffc5' if I==24 else '251c35' if I in (32,33,42) else '3077bd' if I==106 else 'fff6da',(.36 if I!=106 else .74)*sm(1.18,.68,d))
 if I in [18,20,22,23,26,31,42,44,51,103,109]:
  d=scales(x,z,.14,.193)
  r=mix(r,'fff3ce',sm(.14,.018,d)*sm(.65,.1,a)*sm(-.44,.12,b)*(.6 if I in [18,20,22] else .24))
 if I in [22,26,27,32,42,44,103,108,109]:
  arc=x-L*(.362+.17*(b+.03)**2)
  r=tint(r,1+sm(.76,.49,absn(b))*(.15*sm(.024,0,absn(arc-.024))-.35*sm(.023,0,absn(arc))))
 if I==46:
  d=np.minimum(absn(((x+.12*b**2+.135)%.27)-.135),absn(((z+.138)%.276)-.138))
  r=tint(r,1+sm(.58,.46,a)*(.185*sm(.019,0,absn(d-.025))-.23*sm(.023,0,d)))
 if I==51:r=mix(r,'553721',sm(.36,.19,C(26*x-1.1*b*b))*sm(.61,.55,a))
 if I in (27,48,107):r=mix(r,'f6f9ff',.38*glow(a,b,.18,.656,.141,.091))
 if I==53:
  l=(x-.11)/.232;k=(z+.014)/.222
  r=mix(r,'ffeda9',.7*np.exp(-l*l-k*k))
  r=mix(r,'fff4ac',sm(.83,.72,np.hypot(l,k)-.216*C(5*np.arctan2(l,k))))
 return r
bodypaint=paint
def fp(t,s,kind):
 a,b=fincolors
 v=S(pi*s*(9 if kind in ('Caudal','Sail') else 5))
 r=mix(a,b,sm(0,1,t))
 r=tint(r,.86+.185*v*v)
 if I in (18,23,31,45,53,101):r=mix(r,'fff9ee',sm(.17,.035,absn(v))*.59)
 if I in (18,23,53):r=mix(r,'d73733' if I==18 else 'fa8e18' if I==23 else 'ff9abf',sm(.873,.953,t))
 if I==22:r=mix(r,'135941',sm(.026,.008,np.minimum(absn(s-.5),absn(((t-.64*absn(s-.5))%.25)-.125)*2)))
 if I==24:
  r=mix(r,'59e4bf',sm(.31,1,t)*.82)
  r=mix(r,'96ffd2',sm(.031,.011,absn(s-.5-.17*S(t*7)))*.73)
 return r
finpaint=fp
def loft(path,rs,colors,parent='Body',n=9,joint='',stretch=(1,1,1),detail=1):
 # Swept sections, parallel transported frame, two pole caps
 if joint:
  bone(joint,path[0],path[-1],parent);parent=joint
 if detail>1:
  t=np.linspace(0,len(path)-1,(len(path)-1)*detail+1);path=spline(path,t);rs=spline(np.array(rs)[:,None],t).ravel()
 path=list(map(V,path));U=None;grid=[]
 mat=hue(*colors) if isinstance(colors,tuple) else colors if callable(colors) else solid(colors)
 c=chart(min(310,max(60,176*sum((x-y).length for x,y in zip(path,path[1:])))),max(40,min(310,670*max(rs))),mat)
 for i,(p,r) in enumerate(zip(path,rs)):
  A=(path[min(len(path)-1,i+1)]-path[max(0,i-1)]).normalized()
  if i>0 and A.dot(last)<0:A=-A
  last=A
  if U is None:U=A.orthogonal()
  T=A.cross(U).normalized();U=T.cross(A).normalized()
  count=n if 0<i<len(path)-1 else 1
  wt=parent(i/(len(path)-1)) if callable(parent) else one(parent)
  ids=[vert(p+V(tuple(np.array(U*cos(j*2*pi/n)+T*sin(j*2*pi/n))*stretch))*max(.002,r) if count>1 else p,wt) for j in range(count)]
  grid.append([(ids[j%count],i/(len(path)-1),j/n if count>1 else .5) for j in range(n+1)])
 quadgrid(c,grid)
def bulb(p,d,c,parent='Head',n=10,m=6):
 loft([(p[0],p[1],p[2]-d[2]*cos(j*pi/m)) for j in range(m+1)],[d[0]*sin(j*pi/m) for j in range(m+1)],c,parent,n,stretch=(1,d[1]/d[0],1))
def tubelet(p,rs,c,parent='Body',n=7,j='',detail=2):
 loft(p,rs,c,parent,n,j,detail=detail)
def blade(n,root,edge,w=.047,parent='Body',res=(10,4)):
 fin(n,[(x,0,z) for x,z in root],[(x,0,z) for x,z in edge],(0,1,0),w,parent,res=res)
def mark(p,N,r,colr,parent='Head',n=5):
 p=V(p);N=V(N).normalized();u=V((0,0,1));u=(u-u.dot(N)*N).normalized();v=N.cross(u)
 c=chart(113,113,lambda a,b:mix(colr,'fff9c6',.76*glow(a,b,.5,.53,.24,.24)))
 g=[]
 for f,h in [(0,-.12),(.78,-.094),(1,.04),(.84,.24),(.43,.352),(0,.413)]:
  ring=[];vs=[]
  for j in range(2*n):
   a=pi*j/n;k=1 if j%2==0 else .532
   if f or j==0:vs.append(vert(p+r*(N*h+f*k*(u*cos(a)+v*sin(a))),one(parent)))
   ring.append((vs[-1],.5+.5*f*k*cos(a),.5+.5*f*k*sin(a)))
  g.append(ring+[ring[0]])
 quadgrid(c,g)
def basis():
 global bean,F,ex,ez,er,L,W,H,fincolors,pal
 a,b,c,*dims=spec[I].split();L,W,H,ex,ez,er=map(float,dims)
 pal=list(map(col,[a,b,c,b,a,'5083bd' if I in (19,34,40,46,48,107) else '71403c']))
 fincolors={18:('d82820','fff4e4'),19:('ec6991','ffe4ef'),20:('bd3648','ffdfd8'),21:('11254d','335eaa'),22:('27945b','99ffc5'),23:('f47116','fff5ba'),31:('2971ad','b4faff'),38:('ffa313','c855f2'),45:('bc153d','ff97ba'),53:('82c9fe','ffe8ff'),101:('7c3daf','f3b6ff')}.get(I,(b,a))
 F=4
 xs=[1,.977,.91,.792,.629,.427,.203,-.052,-.307,-.54,-.736,-.876,-.969,-1.043,-1.081]
 ys=[0,.224,.437,.633,.798,.917,.986,1,.937,.811,.62,.431,.274,.201,0]
 if I in (18,19,21,23,25,27,28,33,34,35,36,37,40,43,45,48,49,50,53,101,102,104,105,108):
  ys=[0,.247,.468,.661,.822,.938,.998,.983,.911,.77,.593,.416,.257,.174,0]
 if I in (17,24,29,31,38,44,51,107,109):ys=[0,.26,.52,.724,.885,.972,1,.943,.82,.648,.445,.281,.185,.143,0]
 if I in (25,28,40,43,46,104,105,106,108):ys=[0,.31,.55,.741,.86,.955,.996,1,.969,.897,.785,.627,.458,.277,0]
 if I in (46,106):ys=[0,.516,.753,.891,.951,.987,1,1,1,.989,.93,.789,.546,.286,0]
 if I==29:ys=[0,.56,.91,1,.947,.822,.722,.619,.498,.391,.32,.24,.15,.098,0]
 bean=[]
 for j,(x,r) in enumerate(zip(xs,ys)):
  z=.0
  if I in (20,26,32):z=.24*max(x,0)**4
  if I in (21,25,34,36,45,104):z=.31*max(-x,0)**3-.05
  if I==22:z=.111*x
  if I==29:z=.24*sin(2.65*x)
  if I==44:z=.045*sin(x*4)
  if I==51 and j>=9:r*=.71
  bean.append((x*L,r*W,r*H,z*H))
 profile()
 bone('Spine',(-.27*L,0,0),(-.64*L,0,0),'Body')
 bone('Peduncle',(-.64*L,0,0),(-.96*L,0,M[-2]),'Spine')
def faceparts(s):
 pa='Head';tag='.L' if s>0 else '.R'
 p=surface(ex,ez,s);n=normal(ex,ez,s)
 if I==107:
  tubelet([(ex,s*.21,ez),(ex,s*.526,ez),(ex-.042,s*.724,ez),(ex-.04,s*.819,ez)],[0,.149,.166,0],(pal[0],pal[2]),pa,10)
  p=V((ex+.111,s*.741,ez+.043));n=V((.89,s*.44,.13)).normalized()
 if I==35:
  path=[surface(ex+t*.095,ez+.076*t*t,s) for t in np.linspace(-1,1,9)]
  loft(path,[0]+[.029]*7+[0],'502334',pa,7)
  return
 startidx=len(pts);eye(ex,ez,er,s)
 joint='Eye'+tag;bone(joint,p,p+V((0,0,er)),pa)
 for k in range(startidx,len(pts)):
  weights[k]=one(joint)
  if I==107:pts[k]=tuple(V(pts[k])+p-surface(ex,ez,s))
  elif I in [17,24,26,43,48]:pts[k]=tuple(V(pts[k])+n*er*.137)
def pout(x,z,r,colr='fd9391',parent='Head',down=False):
 n='Mouth.Open';a=V((0,0,-1)) if down else V((1,0,0))
 p=V((x,0,z));bone(n,p,p+V((0,.15,0)),parent)
 loft([p+t*r*a for t in [-.8,-.13,.18,.31,.29,.14,.035]],[r*v for v in (0,1,.983,.797,.588,.517,0)],lambda u,v:mix(colr,'42132b',sm(.6,.83,u)),n,16,stretch=(1,1,1 if down else .79))
def mouth():
 if I in [23,25,26,33,35,43,49,106]:
  if I==33:pout(.18,-.642,.261,'51d7a3','Body',True)
  else:pout(L,M[0],.117 if I in [26,43,106] else .085,'66203b' if I==35 else 'e8826d' if I!=49 else '2a3847')
  return
 if I in (105,109):return
 bone('Smile',(L,0,M[0]),(L,.118,M[0]),'Head')
 p=[]
 for a in np.linspace(-1,1,13):
  y=a*min(.142,.219*W);z=M[0]+(.067 if I not in [27,28,32,105] else -.084)*(a*a-.39)*min(1,H/.52)
  x=L-(L-X[1])*sqrt((y/Y[1])**2+((z-M[0])/Z[1])**2)
  p.append((x+.007,y,z))
 loft(p,[0]+[min(.017,.042*H)]*11+[0],'522133' if I!=21 else '0e1028','Smile',6)

def tailshape():
 x=-.936*L;z=M[-2];h=H*.17
 if I in [25,28,40,105,108]:return
 if I in [17,24,29,42,44,101]:
  if I==42:
   path=[(x+.21,0,0),(x,0,-.066),(-1.24,0,-.234),(-1.73,0,-.204),(-2.03,0,.063),(-1.99,0,.487),(-1.69,0,.669),(-1.43,0,.558),(-1.473,0,.336),(-1.659,0,.332)]
   rs=[0,.157,.104,.078,.063,.05,.042,.028,.018,0]
  else:
   path=[(x+.21,0,z),(x,0,z),(x-.54,.033,z-.035),(x-1.05,.19,z-.235),(x-1.406,.136,z-.51)]
   rs=[0,.071,.049,.026,0]
   if I==44:path+=[(x-1.81,-.03,-.35),(x-2.36,-.17,.043),(x-2.96,-.12,.02)];rs=[0,.07,.037,.027,.022,.017,.012,0]
   if I==29:path=[(x+.134,0,z),(x,0,z),(x-.389,0,-.09),(x-.711,0,-.233),(x-.958,0,-.473)];rs=[0,.032,.022,.014,0]
  if I==101:
   for j in range(3):
    d=j-1;Pth=[(x+.16,0,z),(x,0,z),(x-.54,.1*d,.34*d-.132),(x-1.076,.16*d,.48*d+.126),(x-1.54,.23*d,.354*d+.18),(x-1.986,.21*d,.32*d-.24),(x-2.386,.224*d,.431*d-.176)]
    tubelet(Pth,[0,.103,.161,.181,.144,.089,0],('7844b1','f5c9ff'),'Peduncle',8,'Ribbon'+str(j),3)
  else:
   bone('Caudal',path[1],path[2],'Peduncle');bone('Caudal.Tip',path[2],path[3],'Caudal')
   loft(path,rs,(pal[0],pal[1]),lambda t:blend(one('Caudal'),one('Caudal.Tip'),(t-.22)/.426),9,detail=3)
  return
 if I==21:
  for s in (-1,1):
   fin('Tail'+str(s),[(x,0,z+.086),(x,0,z-.078)],[(x-.197,.12*s,z+.205),(x-.481,.471*s,z+.42),(x-.58,.563*s,z+.374),(x-.46,.521*s,z+.146),(x-.263,.316*s,z+.01)],(.65,s*.515,-.52),.071,'Peduncle',res=(9,4))
  return
 w=.763*L;k=.772*H
 shape=[(.11,.381),(.415,.807),(.761,1),(.97,.868),(1,.516),(.944,.225),(.878,0)]
 if I in (20,23,31,38,45,53,107,109):
  shape=[(.15,.447),(.438,.852),(.793,1),(1,.961),(.881,.736),(.78,.38),(.611,0)]
 if I in (18,23,53):
  w,k={18:(1.82,1.112),23:(.978,.721),53:(1.08,.71)}[I]
  shape=[(.061,.36),(.209,.684),(.482,.91),(.783,1),(1,.914),(.877,.754),(.826,.614),(.773,.449),(.659,.238),(.571,0)]
 if I in (49,50,51,106):w*=.581;k*=.677
 if I in (20,22,31,38,107,109):w*=.756;k*=1.264
 if I in (27,34,43,45,103,104):w*=.895;k*=.835
 if I==22:shape=[(.173,.51),(.55,.847),(.781,.641),(1,0)]
 edge=shape+[(u,-v) for u,v in shape[-2::-1]]
 blade('Caudal',[(x,z+h),(x,z-h)],[(x-w*u,z+k*v) for u,v in edge],.043 if I!=18 else .075,'Peduncle',(24,7) if I in (18,23,53) else (14,5))
def sidefin(s):
 tag='.R' if s<0 else '.L'
 if I in (17,24):
  root=[(.584,s*.232,.104),(-.705,s*.191,-.014)]
  e=[(.578,.518,.13),(.536,.82,.119),(.339,1.206,.17),(.051,1.616,.29),(-.106,1.907,.406),(-.226,1.853,.313),(-.412,1.432,.071),(-.523,1.179,-.02),(-.616,.98,-.078),(-.653,.678,-.103),(-.722,.388,-.094)]
  if I==24:e=[(x-.103*y,y,z+.061*sin(y*6)) for x,y,z in e]
  fin('Wing'+tag,root,[(x,s*y,z) for x,y,z in e],(0,0,1),.096,'Body',(0,0,.083),(18,7))
  tubelet([(.534,s*.239,-.019),(.623,s*.343,-.183),(.665,s*.348,-.326),(.84,s*.283,-.353),(.938,s*.263,-.261)],[0,.101,.075,.051,0],('5d7995','ffc9c2'),'Head',8,'Gill'+tag)
  return
 if I in (22,53):return
 if I==31:
  fin('Wing'+tag,[(.479,s*.296,.046),(-.219,s*.32,-.084)],[(.227,s*.777,-.083),(-.13,s*1.236,-.21),(-.722,s*1.759,-.262),(-1.493,s*2.147,-.252),(-1.221,s*1.717,-.291),(-.975,s*1.195,-.318),(-.595,s*.671,-.21)],(.07,.113*s,1),.049,'Body',(.01,0,-.08),(14,6))
  return
 x=.07*L;z=-.113*H;y=abs(surface(x,z,s).y)
 if I==102:mark((x,y*s,z),(0,s,0),.4,'ff805b','Body');return
 w=L*(.56 if I in (21,34) else .436);h=min(.216,H*.29)
 if I==29:w,h=.267,.081
 if I==49:w,h=.255,.154
 edge=[(.162,.58),(.47,.94),(.823,.819),(.992,.362),(.944,-.417),(.664,-.897),(.284,-.718)]
 fin('Wing'+tag,[(x,s*(y-.056),z+.34*h),(x,s*(y-.056),z-.38*h)],[(x-u*w,s*(y+.037+u*.13),z+v*h-u*(.132 if I==21 else .019)) for u,v in edge],(.228,s,0),.073 if H>.52 else .042,'Body',(.0,.048*s,0),(10,4))
def back():
 if I in (17,19,21,24,25,28,29,35,36,37,40,43,53,101,104,105):return
 def top(x,sg=1):
  _,y,h,m=ring(x);return m+sg*h
 if I==22:
  for d in (1,-1):
   for j in range(4):
    x=L*(.47-j*.31);h=(.387-.046*j)*d;z=top(x,d)-.059*d
    blade('Sail'+str(j)+str(d),[(x,z),(x-.226,z-.049*d)],[(x-.01,z+h*.51),(x-.147,z+h*.924),(x-.37,z+h*1.1),(x-.594,z+h),(x-.498,z+h*.566),(x-.381,z+h*.178)],.043,'Body' if j<2 else 'Spine',(8,4))
  return
 for d in ([1,-1] if I in (26,49,103,108) else [1]):
  x1=(.53 if I in [26,45,103] else .253)*L;x2=(-.855 if I in [26,45,103] else -.562)*L
  r=[(x1,top(x1,d)-d*.091),(x2,top(x2,d)-d*.118)]
  pts2=[]
  for j in range(15):
   t=j/14;x=x1*(1-t)+x2*t
   k=.246 if I not in [31,44,51,109] else .132
   if I==45:k=.717
   if I==42:k=.521
   if I in (26,103):k=.166
   pts2.append((x-.095*sin(pi*t),top(x,d)+d*(k*(sin(pi*t)**.541)+.021*(j%2))))
  if I in [42,107,108]:
   pts2=[(x1-.073,top(x1,d)+.094*d),(x1-.22,top(x1,d)+.282*d),(x2-.123,top(x2,d)+.44*d),(x2-.038,top(x2,d)+.174*d),(x2-.035,top(x2,d)+.042*d)]
  blade('Sail' if d==1 else 'Skirt',r,pts2,.055,'Body',(16,5) if I in (26,45,103) else (10,4))
def features():
 if I==18:
  for s in (-1,1):bulb((.549,s*.396,-.201),(.244,.215,.244),('ffe9d6','ff7157'),'Head',12,7)
 if I==19:
  for s in (-1,1):
   n='Ear'+str(s);pa=[(.003,s*.184,.422),(-.021,s*.254,.779),(-.103,s*.371,1.23),(-.126,s*.41,1.513),(-.118,s*.427,1.572)]
   loft(pa,[0,.142,.192,.108,0],('ffafbc','ffede7'),'Head',12,n,(.674,1,1),3)
   tubelet([(.062,s*.25,.732),(.084,s*.318,1.024),(.026,s*.379,1.236),(-.031,s*.409,1.436)],[0,.087,.092,0],('fc7196','ffbfba'),n,9)
 if I==20:
  for s in (-1,1):
   n='Gill'+str(s);o=V((.452,s*.381,.19));bone(n,o,o+V((0,.17*s,.12)),'Head')
   for j in range(8):
    t=j*2*pi/8;v=V((cos(t),.141*s,sin(t)))
    loft([o+v*a for a in (0,.148,.326,.425,.536)],[0,.094,.147,.093,0],('cb294c','fff5e7'),n,7,stretch=(1,.335,1))
   bulb(o+V((0,.079*s,0)),(.147,.087,.147),('c11632','ff6e87'),n)
   for j in range(7):bulb(o+V((cos(.897*j)*.084,s*.144,sin(.897*j)*.084)),(.023,)*3,'fff9bc',n,5,4)
 if I==21:
  bone('Star',(.093,0,.65),(.093,0,1.01),'Head');mark((.09,0,.987),(.47,-.88,0),.296,'ffb412','Star')
 if I==23:
  bone('Crown',(.14,0,.52),(.14,0,.989),'Head')
  loft([(.14,0,z) for z in (.542,.616,.704,.767,.701)],[0,.275,.324,.347,0],('cc650f','ffed68'),'Crown',16)
  for j in range(5):
   v=V((cos(j*1.257),sin(j*1.257),0));o=V((.14,0,.717))
   tubelet([o+.216*v,o+v*.27,o+v*.348+V((0,0,.124)),o+v*.411+V((0,0,.256))],[0,.163,.084,0],('d2750e','ffed78'),'Crown',7,detail=1)
   bulb(o+v*.411+V((0,0,.244)),(.056,)*3,('c26915','fff06b'),'Crown',7,4)
 if I==28:
  for j in range(8):
   x=.691-j*.214
   for k in range(9):
    a=(k+.49*(j%2))*pi/6.53-.48
    p=point(x,a-pi/2);v=V((x*.798,sin(a-pi/2),cos(a-pi/2))).normalized()
    if j<2 and p.z<.466:continue
    w=.16+.027*sin(12*j+k*3.47);c=['d4a066','ad794d','797070','c4b7a3','896039'][(j*7+3*k)%5]
    loft([p+v*d for d in (-.101,-.025,.053,.111)],[0,w,w*.817,0],('704f41',c),('Head' if x>.3 else 'Body' if x>-.27 else 'Spine'),7)
 if I==32:
  for s in (-1,1):
   tubelet([(1.02,s*.123,.02),(1.128,s*.316,.01),(1.004,s*.6,-.049),(.617,s*.953,-.174),(.317,s*1.386,-.198),(.225,s*1.75,.119),(.356,s*1.897,.52),(.632,s*1.888,.557),(.712,s*1.819,.411)],[0,.039,.034,.031,.024,.021,.016,.014,0],('282527','423e3a'),'Head',6,'Whisker'+str(s),3)
 if I in (34,40):
  for j in range(9):
   a=j*2.399;v=V((cos(a),sin(a),0));o=V((-.102,0,H*.73));k=.51+.114*cos(j*3)
   p=[o,o+v*.134+V((0,0,.279)),o+v*.337+V((0,0,k)),o+v*.54+V((0,0,k-.056)),o+v*.642+V((0,0,k-.23))]
   n=('FlowerStem' if I==34 else 'Tentacle')+str(j)
   tubelet(p,[0,.105,.109,.093,0],('ca2358','ff90aa') if I==34 else ('573a8c','9e96f0'),'Body',7,n,2)
   if I==34:bulb(p[-1],(.104,)*3,('ef4669','ffabb9'),n,7,5)
  if I==40:
   for j in range(7):
    v=V((cos(.898*j),sin(.898*j),0));o=V((0,0,-.5))
    tubelet([o+.27*v,o+.42*v+V((0,0,-.212)),o+.524*v+V((0,0,-.43)),o+.671*v+V((0,0,-.494))],[0,.164,.174,0],('2b4598','ee89d5'),'Body',8,'Foot'+str(j))
 if I==36:bulb((.232,0,.481),(.731,.665,.699),('ff7016','ffcc3a'),'Head',20,11)
 if I==37:
  bone('Cloud',(.023,0,.882),(.023,0,1.188),'Head')
  for x,r in ((-.348,.205),(-.009,.325),(.293,.216),(.485,.122)):bulb((x,0,.838+r*.51),(r*1.14,r,r),('c3c0df','fffdfa'),'Cloud',10,6)
 if I==42:
  for s in (-1,1):
   for j in range(3):
    x=.512-.462*j;n='Leg'+str(j)+str(s)
    tubelet([(x,s*.154,-.156),(x,s*.29,-.316),(x-.076,.354*s,-.503),(x-.041,.414*s,-.697)],[0,.116,.074,0],('589336','a7cf58'),'Body',7,n)
    bulb((x-.042,s*.426,-.641),(.156,.115,.061),'70aa48',n,8,4)
 if I==43:
  for s in (-1,1):bulb((.531,s*.453,-.099),(.372,.344,.405),('ffe9ba','f7be99'),'Head',14,8)
 if I==53:
  for s in (-1,1):
   fin('Gown'+str(s),[(.64,s*.186,-.286),(-.691,s*.182,-.279)],[(.563,s*.529,-.466),(.35,s*.73,-.651),(.116,s*.799,-.518),(-.245,s*.87,-.73),(-.538,s*.816,-.566),(-.895,s*.787,-.681),(-1.363,s*.579,-.318),(-.97,s*.333,-.282)],(0,.25*s,-1),.029,'Body',(.01,0,-.12),(21,5))
 if I==104:
  bulb((-.186,0,.609),(.788,.689,.756),('c58960','ffe7ca'),'Body',16,10)
  for s in (-1,1):
   path=[]
   for a in np.linspace(.36,pi*4.39,41):
    r=.035+.051*a;path.append((-.186+r*cos(a),s*.666*sqrt(max(.073,1-(r/.801)**2)),.606+r*sin(a)))
   loft(path,[0]+[.037+.002*j for j in range(39)]+[0],('9d5d42','ffe4b9'),'Body',7)
 if I==105:
  loft([(.359,0,.467),(.74,0,.356),(1.031,0,.126),(1.138,0,-.077),(1.061,0,-.278)],[0,.178,.217,.151,0],('d5abb7','d4898a'),'Head',12,detail=2)
  loft([(1.03-.09*t*t,.416*t,-.224-.187*t*t) for t in np.linspace(-1,1,13)],[0]+[.032]*11+[0],'8f3547','Head',7)
 if I==106:
  for s in (-1,1):tubelet([(.461,s*.38,.202),(.511,s*.416,.391),(.632,s*.481,.657),(.837,s*.561,.884)],[0,.137,.091,0],('a96229','f5cb85'),'Head',9)
 if I==109:
  loft([(.91,0,0),(1.111,0,.015),(1.571,0,.047),(1.919,0,.109),(1.991,0,.133)],[0,.152,.134,.184,0],('785242','d2ad8c'),'Head',11,stretch=(1,1,.367),detail=2)

def fantasy():
 if I==41:
  bone('Neck',(.061,0,-.814),(-.356,0,-.361),'Body');bones['Head']=(V((.016,0,-.016)),V((.537,0,.0)),'Neck')
  loft([(.056,0,-.034),(-.354,0,.055),(-.733,0,-.086),(-.924,0,-.562),(-.746,0,-1.097),(-.403,0,-1.324),(.09,0,-1.438),(.655,0,-1.549),(1.052,0,-1.559),(1.293,0,-1.49)],[0,.249,.228,.254,.367,.532,.54,.379,.166,0],lambda u,v:mix('90bd39','fff7bf',sm(.205,.06,absn(v-.5))),lambda t:blend(one('Neck'),one('Body'),(t-.292)/.235),16,detail=2)
  for s in [-1,1]:
   tubelet([(-.077,s*.173,.122),(-.143,s*.218,.277),(-.171,s*.237,.426),(-.236,s*.226,.503)],[0,.089,.072,0],('87b539','518032'),'Head',7)
   for j in range(2):
    x=-.632+j*1.035
    tubelet([(x,s*.224,-1.219),(x,s*.423,-1.427),(x+.179,s*.621,-1.613),(x+.34,s*.689,-1.66)],[0,.146,.134,0],('649b36','b1d959'),'Body',8,'Foot'+str(j)+str(s))
  for x,z in [(-.371,-.71),(-.091,-.824),(.196,-.873),(.507,-1.049),(.755,-1.186)]:bulb((x,0,z),(.129,.103,.158),('487317','7fc534'),'Body',8,4)
  for i in [-1,0,1]:tubelet([(.951,0,-1.57),(1.19,.088*i,-1.501+i*.074),(1.397,.161*i,-1.434+i*.186),(1.585,.253*i,-1.352+i*.294)],[0,.151,.138,0],('487320','75ae38'),'Body',8,'Tail'+str(i))
 else:
  # Bob, swept fringe, cascading locks, clasped pearl, curved scaled tail
  bulb((-.202,0,.182),(.87,.633,.655),('ae3569','f38bc5'),'Head',16,9)
  for s in (-1,1):
   bulb((.156,s*.506,-.083),(.132,.087,.144),('e48a85','ffcfb7'),'Head',9,5)
   tubelet([(.025,0,.663),(.35,s*.228,.678),(.545,s*.428,.49),(.401,s*.547,.24),(-.054,s*.574,.017),(-.322,s*.521,-.139)],[0,.178,.189,.141,.089,0],('ff99d4','bd397d'),'Head',9,'Hair'+str(s))
   tubelet([(-.379,s*.163,.316),(-.677,s*.302,-.127),(-.777,s*.351,-.72),(-1.046,s*.296,-1.211),(-1.014,s*.218,-1.623),(-.632,s*.279,-1.724),(-.446,s*.347,-1.441),(-.624,s*.406,-1.369)],[0,.382,.31,.327,.262,.194,.135,0],('ff8cc8','b32473'),'Head',10,'HairBack'+str(s))
   tubelet([(.051,s*.214,-.644),(.127,s*.388,-.917),(.343,s*.365,-1.016),(.684,s*.193,-.828),(.731,s*.141,-.78)],[0,.129,.112,.106,0],('ffacaa','ffe0c8'),'Body',8,'Arm'+str(s))
  bulb((.071,0,-.755),(.386,.358,.507),('b6326f','ffbfaa'),'Body',12,7)
  bone('Tear',(.533,0,-.81),(.774,0,-.74),'Body')
  bulb((.748,0,-.757),(.239,)*3,('eb376e','ffccf6'),'Tear',12,8)
  bulb((.874,-.16,-.659),(.056,)*3,'fffdfa','Tear',7,4)
  bone('MerTail',(.072,0,-1.023),(.881,0,-1.679),'Body')
  loft([(.025,0,-.85),(.014,0,-1.188),(.217,0,-1.556),(.629,0,-1.791),(1.14,0,-1.803),(1.419,0,-1.582)],[0,.364,.403,.294,.161,0],lambda u,v:tint(mix('35c994','139b92',u),.883+.187*C(6.28*(u*11+.231*C(v*62.8)))),'MerTail',14,detail=3)
  for j in range(2):
   tubelet([(1.106,0,-1.813),(1.397,0,-1.588),(1.532+.32*j,0,-1.225-.248*j),(1.49+.744*j,0,-.681-.335*j)],[0,.141,.229,0],('178e8e','77e8d9'),'MerTail',9,'MerFin'+str(j),3)
def sculpt():
 basis()
 body()
 for s in (-1,1):faceparts(s)
 mouth()
 if I in [39,41]:fantasy();return
 tailshape();back()
 for s in (-1,1):sidefin(s)
 features()
 if I==50:
  oldbones=dict(bones)
  for n,(a,b,parent) in oldbones.items():
   if n=='Root':continue
   bone('Twin'+n,a+V((-1.249,.306,.287)),b+V((-1.249,.306,.287)),'Root' if parent=='Root' else 'Twin'+parent)
  k=len(pts)
  for i in range(k):vert(V(pts[i])+V((-1.249,.306,.287)),{'Twin'+n:v for n,v in weights[i].items()})
  faces.extend([[i+k for i in f] for f in faces]);coords.extend(coords[:])
def make(i,row):
 global sc,P,key,name,I,profile_kind
 I=i;code,name,profile_kind=row[:3]
 P=base/'Rework' if i<100 else base/'Rework/ReferenceCandidates'
 for d in ('GLB','BaseColor','Blend','review'):(P/d).mkdir(exist_ok=True,parents=True)
 key=(f'{i:02}' if i<100 else f'C{i-100:02}')+'_'+code
 B.ops.wm.read_factory_settings(use_empty=True);B.context.preferences.filepaths.save_version=0
 sc=B.context.scene;sc.render.fps=24;sc.frame_start=1;sc.frame_end=48
 start();sculpt()
 rig,ob,tri=finish()
 if i==53:
  tex=P/'BaseColor'/(key+'_BC.png')
  srcimg=oiio.ImageInput.open(str(tex));rgb=srcimg.read_image(oiio.UINT8);srcimg.close()
  rgba=np.full((512,512,4),255,dtype=np.uint8);rgba[:,:,:3]=rgb
  for j,(w,h,paint_fn) in enumerate(charts):
   if getattr(paint_fn,'__name__','')!='paint':continue
   if 'kind' not in paint_fn.__code__.co_freevars:continue
   x,y,w,h,rot=atlaspos[j];a=512/N
   rgba[512-round((y+h+pad)*a):512-round((y-pad)*a),round((x-pad)*a):round((x+w+pad)*a),3]=182
  out=oiio.ImageOutput.create(str(tex));out.open(str(tex),oiio.ImageSpec(512,512,4,oiio.UINT8));out.write_image(rgba);out.close()
  mat=ob.active_material;nt=mat.node_tree;tn=nt.nodes.get('Image Texture');tn.image=B.data.images.load(str(tex),check_existing=False);tn.image.pack()
  nt.links.new(tn.outputs['Alpha'],nt.nodes.get('Principled BSDF').inputs['Alpha']);mat.surface_render_method='BLENDED'
 tracks=animate_all(rig,profile_kind,row[8],False)
 sc.frame_set(1)
 print('SCULPT',key,tri,flush=True)
 B.ops.object.select_all(action='DESELECT');ob.select_set(True);rig.select_set(True);B.context.view_layer.objects.active=rig
 rig.hide_set(True)
 for screen in B.data.screens:
  for area in screen.areas:
   if area.type!='VIEW_3D':continue
   sp=area.spaces.active;sp.shading.type='SOLID';sp.shading.light='STUDIO';sp.shading.color_type='TEXTURE'
   try:sp.shading.studio_light='paint.sl'
   except:pass
   sp.overlay.show_floor=False;sp.overlay.show_cursor=False;sp.overlay.show_axis_x=False;sp.overlay.show_axis_y=False
   sp.overlay.show_relationship_lines=False;sp.region_3d.view_perspective='ORTHO'
   sp.region_3d.view_location=sum(map(V,ob.bound_box),V())/8;sp.region_3d.view_distance=max(ob.dimensions)*1.57
   sp.region_3d.view_rotation=V((-.53,1,-(.854 if I in (17,24) else .129))).to_track_quat('-Z','Y')
 for im in B.data.images:
  if im.packed_file:im.filepath='//../BaseColor/'+im.name
 B.context.view_layer.objects.active=ob;ob.select_set(False)
 B.ops.wm.save_as_mainfile(filepath=str(P/'Blend'/(key+'.blend')),compress=True,relative_remap=False)
 rig.hide_set(False);B.context.view_layer.objects.active=rig;ob.select_set(True);rig.select_set(True)
 rig.animation_data.action=None
 for tr in rig.animation_data.nla_tracks:tr.mute=False
 dest=P/'GLB'/(key+'.glb')
 B.ops.export_scene.gltf(filepath=str(dest),use_selection=True,export_animation_mode='NLA_TRACKS',export_frame_range=False,export_anim_slide_to_zero=True)
 promote(dest)
if __name__=='__main__':
 for i,row in list(enumerate(defs,17))+list(enumerate(candidates,101)):
  if i not in spec or (args and str(i) not in args):continue
  try:make(i,row)
  except Exception as ex:
   import traceback;traceback.print_exc();print('FAILED',i,ex,flush=True)

