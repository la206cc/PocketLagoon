# Blender, batch of nine based on the secondary plates. Reuse only the production utilities.
from pathlib import Path
core=(Path(__file__).parent/'rebuild_school.py').read_text('utf8')
exec(core[:core.index("if __name__=='__main__':")])
TEX=512;N=1536;pad=12
tau=2*pi
tag=lambda s:'.R' if s<0 else '.L'
def grad(a,b,t):return mix(a,b,sm(.05,.92,t))
def bridge(A,D,c,t,u,seam=0):
 n=max(len(A),len(D))
 def pt(row,j,v):return row[(j+seam)%len(row)],v,j/n if len(row)>1 else .5
 for j in range(n):face(c,pt(A,j,t),pt(A,j+1,t),pt(D,j+1,u),pt(D,j,u))
def chain(nodes,q):
 for (i,a),(j,b) in zip(nodes,nodes[1:]):
  if q<=j:return blend(one(a),one(b),(q-i)/(j-i))
 return one(nodes[-1][1])
def sweep(path,n,wt,paint,dim,guide=(0,1,0),mult=1):
 # Parallel sections with separate sagittal and transverse radii.
 C0=chart(*dim,paint);steps=(len(path)-1)*mult
 ctr=spline(path,np.linspace(0,len(path)-1,steps+1));ps=[V(q[:3]) for q in ctr]
 prev=None
 for i,p in enumerate(ps):
  t=i/steps;dir=(ps[min(i+1,steps)]-ps[max(0,i-1)]).normalized()
  if prev is None:prev=V(guide)
  A=dir.cross(prev).normalized();prev=A.cross(dir).normalized()
  r,w=ctr[i][3:];row=[];weights0=one(wt) if isinstance(wt,str) else wt(i/mult)
  for j in range(n if 0<i<steps else 1):
   a=tau*j/n
   row.append(vert(p+(prev*w*sin(a)+A*r*cos(a) if 0<i<steps else V()),weights0))
  if i:bridge(last,row,C0,(i-1)/steps,t)
  last=row
def eyes(pos,axis,r,s,large=False,base='Head'):
 # Rolled outer lid, inset iris and painted catchlights on one continuous cap.
 p=V(pos);a=V(axis).normalized();b=a.cross(V((0,0,1))).normalized();h=b.cross(a)
 nm='Eye'+tag(s);bone(nm,p,p+V((0,0,r)),base)
 def ink(u,v):
  x=(u-.5)*2;y=(v-.5)*2;d=np.hypot(x,y)
  rgb=mix('110e1f','5d60af' if I in (17,24,34,40,107) else '885337',sm(-.06,-.89,y))
  rgb=mix(rgb,'120c21',sm(.625,.521,np.hypot(x,y-.132)))
  rgb=mix(rgb,'201623',sm(.704,.775,d))
  rgb=mix(rgb,'fff7e7',sm(.75,.805,d))
  rgb=mix(rgb,'503446',sm(.954,.993,d))
  rgb=mix(rgb,'ffffff',sm(.197,.168,np.hypot(x+.248,y-.383)))
  return mix(rgb,'fce5ff',.76*sm(.081,.043,np.hypot(x-.36,y+.425)))
 c=chart(173,179,ink);R=[(0,.361),(.54,.301),(.749,.215),(.828,.15),(.948,.103),(1,-.082),(.87,-.275),(0,-.471)]
 n=16 if large else 14
 for k,(w,d) in enumerate(R):
  row=[vert(p+r*(a*d+w*(h*cos(j*tau/n)+b*sin(j*tau/n))),one(nm)) for j in range(n if w else 1)]
  if k==6:c=chart(51,51,solid('362131'))
  def loop(q,j,l):return q[j%len(q)],.5+.5*l*sin(j*tau/n),.5+.5*l*cos(j*tau/n)
  if k:
   for j in range(n):face(c,loop(last,j,R[k-1][0]),loop(last,j+1,R[k-1][0]),loop(row,j+1,w),loop(row,j,w))
  last=row
def grin(x,z,w,depth,curve,c='452035',par='Head'):
 bone('Smile',(x,0,z),(x,0,z+.113),par)
 sweep([(x-depth*t*t,w*t,z+curve*t*t,.017,.016) for t in np.linspace(-1,1,11)],6,'Smile',solid(c),(82,21),(1,0,0))
def raypaint(u,v):
 y=absn(u-.5)*2;x=v
 if I==17:
  r=mix('344965','90b8cf',sm(.046,.989,y)*.72+.24*sm(.57,1,x))
  r=mix(r,'d3eeff',sm(.924,.996,y)*.74)
 else:
  r=mix('372260','7c63cd',sm(.03,.626,y))
  r=mix(r,'6df3cf',sm(.281,1,x)*sm(.021,.91,y))
  for i in range(4):
   d=absn(x-(.27+.142*i+.12*S(5*y+i*.75)))
   r=mix(r,'aaffcc',.76*sm(.022,.006,d)*sm(.115,.42,y)*sm(1,.847,y))
  r=mix(r,'dc9cff',sm(.94,1,y))
 for j in range(14):
  h=.032+.33*((j*.624)%1);k=.155+.49*((j*.342)%1)
  q=np.hypot((y-h)/(.012+.014*(j%3)),(x-k)/(.024+.012*(j%2)))
  r=mix(r,'c8f0fa' if I==17 else 'c8ff9a',.65*sm(1,.647,q))
 return r
def ray():
 # One continuous dorsal and ventral sheet; the wings share the back's loops.
 for s in (-1,1):
  n='Wing'+tag(s);bone(n,(0,s*.277,0),(0,s*1.04,.05),'Body');bone(n+'.Tip',(0,s*1.04,.05),(-.24,s*1.87,.25),n)
 spans=[(0,.962,-1.063,.382,.006),(.142,.934,-1.026,.375,.005),(.285,.889,-.957,.342,.0),(.426,.821,-.857,.278,.002),(.566,.735,-.776,.19,.026),(.748,.594,-.713,.126,.055),(.976,.472,-.681,.095,.088),(1.25,.307,-.602,.077,.136),(1.497,.143,-.522,.063,.188),(1.715,-.02,-.431,.046,.276),(1.89,-.164,-.35,.032,.388),(1.976,-.259,-.308,.021,.437)]
 if I==24:spans=[(y,a-y*.065,b-.05*sin(y*11),h,m-.05*y+.045*sin(6*y)) for y,a,b,h,m in spans]
 spans=[(-y,*vals) for y,*vals in spans[:0:-1]]+spans
 cache={};n=16
 for side in (1,-1):
  c=chart(771,474,raypaint if side==1 else lambda u,v:mix('ffdfd8' if I==17 else 'd3caff','84b0c3',sm(.16,.47,absn(u-.5))))
  grid=[]
  for i,(y,front,rear,height,mid) in enumerate(spans):
   row=[];s=1 if y>0 else -1
   for j in range(n+1):
    q=.5-.5*cos(pi*j/n)
    x=front+(rear-front)*q
    z=mid+height*side*sin(pi*j/n)**.81*(1.172-.43*q)-.092*q**2*(1-abs(y)/2)
    z+=.044*cos(q*pi)*sin(abs(y)*pi*.5)
    if i in (0,len(spans)-1):z=mid-.009*q
    wt=blend(one('Head'),one('Body'),q/.479)
    nm='Wing'+tag(s)
    wt=blend(wt,one(nm),(abs(y)-.245)/.595)
    wt=blend(wt,one(nm+'.Tip'),(abs(y)-.85)/.835)
    idx=cache.get((i,j))
    if idx is None:
     idx=vert((x,y,z),wt)
     if j in [0,n] or i in [0,len(spans)-1]:cache[i,j]=idx
    row.append((idx,.5+y/4,.5+(q-.5)*(1-.754*(abs(y)/2)**1.63)))
   grid.append(row)
  quadgrid(c,grid)
 for s in (-1,1):
  eyes((.709,.334*s,.278),(.766,.334*s,.617),.135,s)
  p=[(.47,.236*s,-.027,0,0),(.586,.334*s,-.133,.117,.112),(.682,.42*s,-.284,.092,.103),(.819,.443*s,-.387,.078,.102),(.959,.375*s,-.369,.074,.091),(1.028,.298*s,-.258,0,0)]
  sweep(p,9,'Head',hue('7484a8','ffb8a9' if I==17 else '66f3d8'),(148,91),mult=2)
 grin(.956,-.053,.17,.038,.032)
 bone('RayTail',(-.779,0,-.05),(-1.565,0,-.135),'Body');bone('RayTail.Tip',(-1.565,0,-.135),(-2.52,.178,-.282),'RayTail')
 path=[(-.667,0,-.046,0,0),(-.928,0,-.069,.121,.16),(-1.204,.012,-.061,.078,.101),(-1.614,-.121,-.053,.057,.067),(-2.051,-.296,-.137,.044,.049),(-2.428,-.543,-.361,.031,.036),(-2.693,-.831,-.684,0,0)]
 sweep(path,10,lambda t:chain([(0,'Body'),(2,'RayTail'),(4.5,'RayTail.Tip')],t),hue('495978','20254a'),(293,78),mult=3)
 blade('Sail',[(-.54,.038),(-.945,-.037)],[(-.672,.244),(-.814,.312),(-.938,.133)],.067,'Body',(8,4))
def dragonpaint(u,v):
 # Angular seam on the dorsal centre. Pale throat runs into the belly.
 y=C(tau*v);g=I==41
 r=mix('a5d143' if g else '7bc052','43752a' if g else '326634',sm(-.37,-.996,y))
 r=mix(r,'fff5b6' if g else 'daf398',sm(.482,.703,y*(1-2*sm(.378,.73,u)) if g else y))
 for j in range(24):
  x=.073+.862*((j*.618)%1);a=.073+.226*((j*.449)%1)
  r=mix(r,'365920',.29*sm(1,.652,np.hypot((u-x)/.013,(absn(v-.5)-a)/(.02+.013*(j%3)))))
 r=mix(r,'ff8080',.88*glow(u,absn(v-.5),.112 if g else .167,.252,.043,.058))
 return r
def nessie():
 # Nose, skull, nape, neck, chest and sacrum run through one chain.
 path=[(.761,0,.853,0,0),(.734,0,.86,.107,.119),(.663,0,.885,.206,.21),(.532,0,.892,.304,.309),(.321,0,.908,.375,.373),(.103,0,.917,.381,.401),(-.077,0,.929,.327,.352),(-.211,0,.948,.254,.279),(-.362,0,.977,.227,.238),(-.539,0,.945,.225,.229),(-.726,0,.825,.209,.219),(-.876,0,.629,.213,.227),(-.968,0,.381,.254,.257),(-.964,0,.079,.319,.312),(-.896,0,-.239,.404,.376),(-.747,0,-.517,.54,.483),(-.473,0,-.696,.635,.584),(-.086,0,-.795,.653,.604),(.289,0,-.864,.579,.542),(.568,0,-.969,.439,.426),(.823,0,-1.091,.272,.311),(1.079,0,-1.114,.175,.215),(1.267,0,-1.081,0,0)]
 bone('Neck',(-.626,0,-.436),(-.944,0,.374),'Body');bone('Neck.Upper',(-.944,0,.374),(-.381,0,.945),'Neck')
 bones['Head']=(V((-.357,0,.925)),V((.701,0,.865)),'Neck.Upper')
 bone('Tail',(.385,0,-.872),(1.202,0,-1.107),'Body')
 sweep(path,22,lambda t:chain([(6,'Head'),(10.2,'Neck.Upper'),(13,'Neck'),(16,'Body'),(18,'Body'),(21,'Tail')],t),dragonpaint,(792,528))
 for s in [-1,1]:
  eyes((.471,s*.279,1.003),(.506,s*.839,.267),.124,s)
  bulb((.735,s*.061,.923),(.02,.018,.025),'36451d','Head',6,4)
  tubelet([(.153,s*.136,1.077),(.133,s*.184,1.236),(.11,s*.213,1.358),(.043,s*.236,1.43)],[0,.092,.072,0],('85c239','45701b'),'Head',8)
  for j in [0,1]:
   x=-.493+j*.826;z=-.647-.333*j
   n='Foot'+str(j)+tag(s)
   sweep([(x,.265*s,z,0,0),(x,.476*s,z,.138,.12),(x+.03,.586*s,z-.123,.193,.157),(x+.192,s*.677,z-.295,.155,.124),(x+.359,s*.714,z-.373,0,0)],10,'Body',hue('529423','a2da4f'),(161,105),(1,0,0),2)
 for j,(x,z) in enumerate([(-.498,-.071),(-.159,-.113),(.156,-.177),(.441,-.336),(.717,-.642)]):
  tubelet([(x,0,z-.247),(x,0,z-.043),(x+.03,0,z+.09),(x+.115,0,z+.156)],[0,.14,.091,0],('94bf2e','397916'),'Body',8)
 for j in [-1,0,1]:
  tubelet([(.887,0,-1.131),(1.114,.085*j,-1.103+j*.076),(1.327,.165*j,-1.064+j*.196),(1.526,.224*j,-1.039+j*.285)],[0,.136,.133,0],('568423','8ad943'),'Tail',9)
 grin(.762,.837,.139,.048,.031)
def ranyu():
 path=[(.963,0,.011,0,0),(.941,0,.014,.152,.142),(.857,0,.019,.301,.283),(.669,0,.028,.469,.421),(.421,0,.043,.554,.508),(.124,0,.033,.583,.529),(-.188,0,.005,.531,.485),(-.448,0,-.056,.429,.391),(-.682,0,-.168,.288,.286),(-.932,0,-.274,.178,.18),(-1.302,0,-.344,.131,.13),(-1.634,0,-.293,.098,.103),(-1.911,0,-.089,.079,.086),(-2.019,0,.204,.072,.074),(-1.959,0,.468,.062,.064),(-1.766,0,.655,.052,.055),(-1.524,0,.664,.042,.046),(-1.374,0,.511,.032,.036),(-1.409,0,.354,.024,.023),(-1.572,0,.336,0,0)]
 bone('Curl',(-.777,0,-.2),(-1.677,0,-.291),'Peduncle');bone('Curl.Tip',(-1.677,0,-.291),(-1.714,0,.644),'Curl')
 sweep(path,18,lambda t:chain([(3,'Head'),(5,'Body'),(7,'Spine'),(9,'Peduncle'),(11,'Curl'),(15,'Curl.Tip')],t),dragonpaint,(894,475),mult=2)
 for s in [-1,1]:
  eyes((.684,.353*s,.142),(.61,s*.768,.218),.174,s,True)
  sidefin(s)
  for j in range(3):
   x=.517-.48*j;nm='Leg'+str(j)+tag(s)
   bone(nm,(x,s*.216,-.246),(x-.029,s*.479,-.783),'Body')
   sweep([(x,s*.191,-.142,0,0),(x,s*.292,-.33,.125,.119),(x-.068,s*.384,-.492,.093,.092),(x-.048,s*.446,-.634,.069,.076),(x,s*.485,-.707,.088,.082),(x+.108,s*.5,-.733,.066,.111),(x+.197,s*.5,-.749,0,0)],8,nm,hue('4c8533','a7da65'),(104,75))
   for k in [-1,1]:tubelet([(x+.023,s*.49,-.701),(x+.082,s*.49+k*.083,-.739),(x+.197,s*.491+k*.136,-.749)],[0,.052,0],'8acc53',nm,5,detail=1)
 blade('Sail',[(.292,.468),(-.742,-.063)],[(.174,.759),(-.137,1.077),(-.532,1.179),(-.98,1.166),(-.896,.962),(-1.053,.908),(-1.004,.677),(-1.124,.575),(-1.062,.368),(-1.152,.196),(-.89,.051)],.059,'Body',(19,6))
 pout(.964,.023,.086)

def stone():
 # Inset each irregular flank patch, retaining shared valley edges.
 n=18;rings=[]
 for i,(x,r) in enumerate([(1.09,0),(1.05,.336),(.92,.588),(.713,.786),(.483,.914),(.194,.993),(-.124,1),(-.412,.952),(-.676,.827),(-.916,.596),(-1.04,.374),(-1.104,0)]):
  row=[]
  for j in range(n if r else 1):
   a=(j+.27*sin(i*2.86)+.102*sin(j*8+i*2))*tau/n
   row.append(vert((x+.056*sin(j*2.91+i*4)*r,r*.836*sin(a),r*.798*cos(a)),spine(x)))
  rings.append(row)
 shades=['c6a178','906d54','84756a','eca753','d8b483','ac835d','a9a398']
 plain=chart(422,381,lambda u,v:mix('b08356','f8d18b',sm(.15,.483,v)*sm(.86,.506,v)))
 for i,(a,b) in enumerate(zip(rings,rings[1:])):
  if len(a)==1 or len(b)==1:bridge(a,b,plain,i/11,(i+1)/11);continue
  for j in range(n):
   k=(j+1)%n;original=[a[j],a[k],b[k],b[j]]
   pos=[V(pts[t]) for t in original];cen=sum(pos,V())/4
   dark=cen.z>-.468 and not (cen.x>.57 and cen.z<.43)
   if not dark:
    face(plain,(a[j],i/11,j/n),(a[k],i/11,(j+1)/n),(b[k],(i+1)/11,(j+1)/n),(b[j],(i+1)/11,j/n));continue
   normal=V((cen.x*.74,cen.y,cen.z)).normalized()
   shade=shades[(i*13+j*17+i*j)%7]
   c=chart(86,86,lambda u,v,h=shade:mix('795339',h,sm(.54,.303,np.maximum(absn(u-.5),absn(v-.5)))))
   prev=original;d=1
   def box(row,j,r):return (row[j%4],.5+[-1,-1,1,1][j%4]*r*.5,.5+[-1,1,1,-1][j%4]*r*.5)
   for ratio,height in [(.879,.057),(.603,.113+.029*sin(i*12+j))]:
    new=[vert(cen.lerp(x,ratio)+normal*height,spine(cen.x)) for x in pos]
    for l in range(4):face(c,box(prev,l,d),box(prev,l+1,d),box(new,l+1,ratio),box(new,l,ratio))
    d=ratio;prev=new
   face(c,*[box(prev,l,d) for l in range(4)])
 for s in (-1,1):
  eyes((.852,s*.362,.317),(.721,s*.53,.49),.182,s,True)
  sidefin(s)
 grin(1.079,-.085,.468,.176,-.127)
def jelly():
 # Floor perimeter split into eight lobes sharing the mantle edge.
 n=40
 def paint(u,v):
  r=mix('251350','4e55b3',sm(.02,.64,u));r=mix(r,'38d8ed',sm(.53,.928,u))
  for j in range(27):
   d=np.hypot((u-(.313+.51*((j*.311)%1)))/.022,(v-(.059+.892*((j*.615)%1)))/.007)
   r=mix(r,'e2ffff',sm(.791,.346,d)*.67)
  return mix(r,'ff8fb1',.874*glow(u,absn(v-.5),.589,.162,.041,.033))
 c=chart(553,783,paint)
 rings=[(.875,0),(.851,.279),(.783,.493),(.657,.687),(.456,.841),(.203,.958),(-.079,1.013),(-.316,.979),(-.522,.866),(-.609,.745),(-.628,.498)]
 for i,(z,w) in enumerate(rings):
  row=[]
  for j in range(n if w else 1):
   a=tau*j/n-pi
   row.append(vert((w*cos(a),w*.953*sin(a),z+.034*cos(8*a)*sm(6,10,i)),blend(one('Head'),one('Body'),(i-4)/3)))
  if 0<i<10:bridge(prev,row,c,(i-1)/10,i/10)
  if i==9:outer=row
  prev=row
 inner=prev
 center=vert((0,0,-.614),one('Body'))
 bridge(inner,[center],chart(68,194,solid('2b70ac')),0,1)
 for k in range(8):
  nm='Foot'+str(k);a=(5*k+2.5)*tau/n-pi;V1=V((cos(a),sin(a),0));V2=V((-sin(a),cos(a),0))
  o=.626*V1+V((0,0,-.615));bone(nm,o,o+.159*V1+V((0,0,-.33)),'Body')
  row=[outer[(5*k+j)%n] for j in range(6)]+[inner[(5*k+j)%n] for j in range(5,-1,-1)]
  uv=chart(128,148,hue('2866a2','ff96d4'))
  for i,(dist,z,r) in enumerate([(.637,-.667,.139),(.654,-.799,.159),(.712,-.901,.156),(.782,-.951,.104),(.837,-.937,0)]):
   dest=V1*dist+V((0,0,z))
   nxt=[vert(dest+r*(V1*cos((j-2.5)*tau/12)+V2*sin((j-2.5)*tau/12)),blend(one('Body'),one(nm),.387+i*.504)) for j in range(12 if r else 1)]
   bridge(row,nxt,uv,i/5,(i+1)/5);row=nxt
 for s in (-1,1):eyes((.834,s*.462,.242),(.751,s*.517,.381),.191,s,True)
 grin(1.012,.008,.12,.008,.064,'ed6699')
def crown():
 for j in range(9):
  a=j*tau/9;v=V((cos(a),sin(a),0));o=V((-.069,0,H*.676))
  nm=('Tentacle' if I==40 else 'FlowerStem')+str(j)
  bone(nm,o,o+v*.413+V((0,0,.47)),'Body')
  k=.531+.155*cos(j*2.81);l=.721+.126*sin(j*5.72)
  if I==40:k*=.761
  pts2=[(.049,0,0),(.192,.164,.135),(.25,k-.109,.111),(.334,k,.099),(.437,k-.039,.103),(l-.138,k-.137,.083),(l-.066,k-.185,.061),(l-.022,k-.192,.101),(l+.052,k-.224,.082),(l+.103,k-.239,0)]
  if I==40:pts2=[(.038,0,0),(.081,.19,.16),(.194,k-.053,.149),(.343,k,.154),(.491,k-.049,.138),(.614,k-.203,.116),(.673,k-.308,0)]
  path=[(*tuple(o+v*d+V((0,0,z))),r,r*(.789 if I==40 else 1)) for d,z,r in pts2]
  sweep(path,9,nm,hue('413789','c783e6') if I==40 else hue('bd1745','ff93ae'),(104,143),(-sin(a),cos(a),0),2)
def hammer():
 # Cephalofoil grows from horizontal rings of the head, with the sockets at each end.
 xs=[1.24,1.21,1.143,1.061,.952,.849,.741,.666,.592,.452,.233,-.091,-.387,-.637,-.824,-1.002,-1.167,-1.243]
 widths=[0,.326,.714,.929,1.032,1.022,.887,.605,.482,.475,.453,.386,.313,.242,.176,.107,.09,0]
 heights=[0,.123,.197,.241,.281,.313,.364,.381,.423,.481,.476,.396,.328,.248,.175,.13,.114,0]
 c=chart(656,494,lambda u,v:mix(mix('396699','93c9ed',sm(.0,.314,v)*sm(1,.686,v)),'f0faff',sm(.23,.349,v)*sm(.77,.651,v)))
 for i,x in enumerate(xs):
  row=[]
  for j in range(28 if widths[i] else 1):
   a=tau*j/28;z=-heights[i]*cos(a)
   if i<=7:z*=1.-.12*abs(sin(a))**2
   row.append(vert((x-.017*sin(a)**2,widths[i]*sin(a),.039-z),spine(x)))
  if i:bridge(prev,row,c,(i-1)/17,i/17)
  prev=row
 for s in [-1,1]:
  eyes((1.003,s*.901,.097),(.541,s*.726,.363),.129,s)
  fin('Wing'+tag(s),[(.396,s*.279,-.04),(-.123,s*.31,-.142)],[(.23,s*.54,-.168),(.005,s*.771,-.276),(-.433,s*1.005,-.361),(-.342,s*.771,-.218),(-.336,s*.477,-.133)],(0,s*.196,1),.066,'Body',res=(10,5))
  for j in range(3):tubelet([(.485+.058*j,s*.414,.119),(.419+.058*j,s*.47,-.038),(.528+.058*j,s*.422,-.165)],[0,.014,0],'4e667b','Head',5,detail=3)
 blade('Sail',[(.194,.391),(-.528,.21)],[(.092,.59),(-.418,.956),(-.496,.922),(-.43,.562),(-.564,.312)],.092,'Body')
 blade('Caudal',[(-1.081,.124),(-1.082,-.087)],[(-1.391,.307),(-1.777,.739),(-1.894,.708),(-1.603,.144),(-1.566,-.054),(-1.656,-.426),(-1.484,-.372),(-1.243,-.12)],.065,'Peduncle',(14,6))
 grin(1.238,.012,.161,.011,.042,'b54e61')
def flying():
 body();mouth();tailshape();back()
 for s in [-1,1]:
  eyes(surface(ex,ez,s),normal(ex,ez,s),er,s)
  fin('Wing'+tag(s),[(.519,s*.294,.014),(-.299,s*.294,-.076)],[(.339,s*.642,-.108),(-.032,s*1.466,-.22),(-.816,s*2.076,-.305),(-1.521,s*2.385,-.272),(-1.448,s*2.211,-.374),(-1.449,s*1.9,-.442),(-1.362,s*1.687,-.437),(-1.218,s*1.326,-.406),(-.852,s*.793,-.303),(-.5,s*.47,-.195)],(.09,.17*s,1),.044,'Body',(.04,0,-.158),(21,7))
  fin('Ventral'+tag(s),[(-.36,s*.133,-.207),(-.622,s*.134,-.144)],[(-.477,s*.379,-.364),(-.732,s*.685,-.419),(-.986,s*.81,-.393),(-.866,s*.479,-.302),(-.782,s*.249,-.276)],(0,.33*s,1),.043,'Body',res=(8,4))
def sculpt():
 basis()
 if I in [17,24]:ray()
 elif I==41:nessie()
 elif I==42:ranyu()
 elif I==28:stone()
 elif I==40:jelly();crown()
 elif I==34:
  body();mouth();tailshape();crown()
  for s in (-1,1):
   eyes(surface(ex,ez,s),normal(ex,ez,s),er,s,True)
   sidefin(s)
   fin('Ventral'+tag(s),[(.163,s*.169,-.52),(-.242,s*.16,-.456)],[(.011,s*.32,-.687),(-.312,s*.429,-.806),(-.479,s*.412,-.783),(-.56,s*.278,-.553)],(.34,s,-.542),.066,'Body',res=(8,4))
 elif I==107:hammer()
 elif I==31:flying()
# Leave the subdivision stack on the authoring file. Evaluate a copy at LOD0 for glTF.
def reduce_mesh(rig,ob):
 rig.data.pose_position='REST'
 B.context.view_layer.objects.active=ob;rig.select_set(False);ob.select_set(True)
 ob.modifiers[0].show_viewport=False
 sub=ob.modifiers[-1];sub.levels=1
 B.ops.object.modifier_move_up(modifier=sub.name);B.ops.object.modifier_apply(modifier=sub.name)
 seamset={i for e in ob.data.edges if e.use_seam for i in e.vertices}
 g=ob.vertex_groups.new(name='Protection')
 for v in ob.data.vertices:
  n=ob.vertex_groups[max(v.groups,key=lambda a:a.weight).group].name
  w=.98 if n=='Smile' else .709 if n.startswith('Eye') else .405 if v.index in seamset else .054
  g.add([v.index],w,'REPLACE')
 dec=ob.modifiers.new('Game','DECIMATE');dec.ratio=min(.965,{17:3220,24:3250,31:3390,28:3850,40:3760,34:3580,41:3540,42:3850,107:3340}[I]/len(ob.data.loop_triangles))
 dec.vertex_group=g.name;dec.vertex_group_factor=3;dec.invert_vertex_group=True
 B.ops.object.modifier_move_up(modifier=dec.name);B.ops.object.modifier_apply(modifier=dec.name)
 ob.vertex_groups.remove(ob.vertex_groups['Protection']);ob.modifiers[0].show_viewport=True
 for v in ob.data.vertices:
  links=sorted([(el.weight,el.group) for el in v.groups],reverse=True)
  total=sum(a for a,b in links[:4])
  for w,j in links[4:]:ob.vertex_groups[j].remove([v.index])
  for w,j in links[:4]:ob.vertex_groups[j].add([v.index],w/total,'REPLACE')
 rig.data.pose_position='POSE';ob.select_set(True);rig.select_set(True);B.context.view_layer.objects.active=rig
makecode=core[core.index('def make(i,row):'):core.index("if __name__=='__main__':")]
exec(makecode.replace('Rework','Priority').replace('rig.hide_set(True)',"""sub=ob.modifiers.new('Surface','SUBSURF');sub.levels=2;sub.render_levels=2
 rig.hide_set(True)""").replace(' dest=P/'," reduce_mesh(rig,ob)\n dest=P/"))
for idx in (17,24,41,42,28,40,34,107,31):
 if args and str(idx) not in args:continue
 try:make(idx,defs[idx-17] if idx<100 else candidates[idx-101])
 except Exception as exc:
  import traceback;traceback.print_exc();print('FAIL',idx,exc)

