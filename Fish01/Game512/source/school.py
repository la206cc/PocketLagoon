# Blender 5.2 · run from the project root with -b --factory-startup --python school.py
import bpy as B, bmesh, math, sys, os, json, time
from pathlib import Path
from math import sin,cos,sqrt,pi,exp,radians
from mathutils import Vector as V, Quaternion
import numpy as np
import OpenImageIO as oiio
P=Path(__file__).resolve().parents[1]
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
test='test' in args
TEX=512
N=TEX*(2 if test else 4)
names="蜜橙 海盐 莓果 柠檬 青提 香芋 锦鲤 桃桃 星夜 奶糖 小丑鱼 刺河豚 神仙鱼 半月斗鱼 小鲸鲨 灯笼鱼".split()
codes="Tangerine SeaSalt Berry Lemon Grape Taro Koi Peach Starlight Toffee Clownfish Puffer Angelfish Halfmoon WhaleShark Lantern".split()
# side light / crown / underside / fin root / fin edge / iris
palette="""ff9d15 f67816 ffe1c8 ff822f ffdb94 773827
75d8a2 52bb93 eff8d9 54c999 d6ffe6 59493a
fa355d c71242 ffb7cb f11c4a ff99bc 90243c
ffdc27 f4ac0e fff0bf fabe19 fff59c 86411c
d9df4c b1bd2c fff3c8 b0ba30 eeee73 918332
c68aef 9c56cf ffd9e7 8746c2 ffaede 96515c
fff2da ffc487 ffede4 e92d1a fff9f6 954537
ff9796 ed686b ffdbd4 f0616c ffb9ab 8b434a
353771 141f4a bfa1ff 20266c 69baff 476dcc
fff3df f5dbc8 fff0d5 f6cdae fffffb 4e72cf
f96223 cf351d d73e1b c73820 842123 387de3
ffca41 e69820 fff0b9 f6a52a ffe478 994120
dcddeb 818698 c8c6d3 373444 f2f3fa 714c39
292a58 181839 534574 251437 337de0 72523f
607494 3a5072 eff1f3 374b6c 627d9a 58403c
23253d 11172c 586d93 111629 3f4b70 695363""".splitlines()
def col(c):
    if isinstance(c,str): return np.array(list(bytes.fromhex(c)),dtype='f')
    return c
def sat(x):return np.clip(x,0,1)
def sm(a,b,x):
    q=sat((x-a)/(b-a));return q*q*(3-2*q)
def mix(a,b,t):
    t=np.asarray(t)[...,None]
    return (1-t)*col(a)+t*col(b)
def glow(x,y,x0,y0,w,h):return np.exp(-((x-x0)/w)**2-((y-y0)/h)**2)
def tint(rgb,k):return rgb*np.asarray(k)[...,None]
S=np.sin; C=np.cos; absn=np.abs
def chart(w,h,paint):
    charts.append((w,h,paint));return len(charts)-1
def pack(scale):
    free=[(0,0,N,N)]; out={}
    for i in sorted(range(len(charts)),key=lambda k:-max(charts[k][:2])):
        w,h=charts[i][:2]
        w,h=round(w*scale)+2*pad,round(h*scale)+2*pad
        can=[(min(a-u,b-v),max(a-u,b-v),y,x,u,v,r) for x,y,a,b in free for u,v,r in [(w,h,0),(h,w,1)] if u<=a and v<=b]
        if not can:return None
        _,_,y,x,w,h,r=min(can)
        out[i]=(x+pad,y+pad,w-2*pad,h-2*pad,r)
        new=[]
        for l,b,a,d in free:
            if l>=x+w or b>=y+h or l+a<=x or b+d<=y:new.append((l,b,a,d));continue
            if l<x:new.append((l,b,x-l,d))
            if b<y:new.append((l,b,a,y-b))
            if x+w<l+a:new.append((x+w,b,l+a-x-w,d))
            if y+h<b+d:new.append((l,y+h,a,b+d-y-h))
        free=[j for j in set(new) if not any(k!=j and k[0]<=j[0] and k[1]<=j[1] and k[0]+k[2]>=j[0]+j[2] and k[1]+k[3]>=j[1]+j[3] for k in new)]
    return out
pad=N//128
def atlas():
    global atlaspos
    scale=N/(sum(w*h for w,h,f in charts)**.5)
    while True:
        atlaspos=pack(scale)
        if atlaspos:break
        scale*=.975
    file=str(P/'BaseColor'/(key+'_BC.png'))
    img=np.zeros((N,N,3),dtype=np.uint8)
    for i,(x,y,w,h,r) in atlaspos.items():
        paint=charts[i][2]
        for a in range(-pad,h+pad,128):
            b=min(a+128,h+pad)
            v=(np.arange(a,b,dtype='f')[:,None]+.5)/h
            u=(np.arange(-pad,w+pad,dtype='f')[None,:]+.5)/w
            rgb=paint(*((v,1-u) if r else (u,v)))
            img[y+a:y+b,x-pad:x+w+pad]=np.clip(rgb+.5,0,255)
    output=oiio.ImageOutput.create(file)
    # Repaint each UV chart at high resolution and box filter down to the final map.
    k=N//TEX
    img=np.rint(img.reshape(TEX,k,TEX,k,3).mean(axis=(1,3),dtype=np.float32)).astype('uint8')
    spec=oiio.ImageSpec(TEX,TEX,3,oiio.UINT8)
    spec.attribute('png:compressionLevel',4)
    output.open(file,spec);output.write_image(np.ascontiguousarray(img[::-1]));output.close()
    image=B.data.images.load(file);image.pack()
    mat=B.data.materials.new(key+' · Base Color')
    mat.use_nodes=True;mat.use_backface_culling=True
    nt=mat.node_tree; bs=nt.nodes.get('Principled BSDF')
    tex=nt.nodes.new('ShaderNodeTexImage');tex.image=image;tex.location=(-340,250)
    nt.links.new(tex.outputs[0],bs.inputs['Base Color'])
    bs.inputs['Roughness'].default_value=.32 if F<4 else .39
    return mat
def uv(c,u,v):
    x,y,w,h,r=atlaspos[c]
    if r:u,v=1-v,u
    return ((x+w*u)/N,(y+h*v)/N)
def vert(p,wt):
    idx=len(pts);pts.append(tuple(p));weights.append(wt);return idx
def face(c,*items):
    ids=[];st=[]
    for i,u,v in items:
        if i not in ids:ids.append(i);st.append((c,u,v))
    if len(ids)>2:faces.append(ids);coords.extend(st)
def bone(n,a,b,parent=None):
    bones[n]=(V(a),V(b),parent);return n
def one(n):return {n:1.}
def blend(a,b,t):
    t=max(0.,min(1.,t));t=t*t*(3-2*t)
    return {k:w for k in a.keys()|b.keys() if (w:=a.get(k,0.)*(1-t)+b.get(k,0.)*t)>1.e-6}
def spine(x):
    for n,m,u,v in spineSteps:
        if x>=v:return blend(one(n),one(m),(u-x)/(u-v))
    return one('Peduncle')
def spline(arr,t):
    a=np.asarray(arr,dtype='f')
    t=np.clip(t,0,len(a)-1)
    i=np.minimum(np.floor(t).astype(int),len(a)-2)
    p,q,r,s=a[np.maximum(i-1,0)],a[i],a[i+1],a[np.minimum(i+2,len(a)-1)]
    d=(t-i)[...,None]
    return q+.5*d*((r-p)+d*((2*p-5*q+4*r-s)+d*(3*q-p-3*r+s)))
# x, half-width, half-height, centre height. Nose to caudal joint.
roundfish=[(1.03,0,0,.017),(1.005,.22,.226,.018),(.92,.414,.43,.02),(.77,.604,.633,.023),(.56,.76,.797,.019),(.30,.858,.913,.012),(.03,.892,.957,.004),(-.24,.862,.927,-.004),(-.50,.776,.832,-.012),(-.72,.65,.69,-.025),(-.91,.477,.51,-.037),(-1.06,.32,.349,-.042),(-1.15,.236,.257,-.048),(-1.215,.168,.194,-.05),(-1.255,0,0,-.05)]
bean=[(1.20,0,0,0),(1.168,.21,.22,.01),(1.068,.409,.438,.019),(.93,.538,.604,.030),(.72,.66,.750,.034),(.48,.73,.845,.032),(.20,.758,.892,.019),(-.06,.75,.892,0),(-.34,.684,.822,-.017),(-.60,.554,.69,-.024),(-.82,.412,.512,-.025),(-1.015,.256,.32,-.017),(-1.14,.166,.214,-.012),(-1.24,.135,.177,-.009),(-1.30,0,0,-.009)]
angel=[(.91,0,0,.036),(.896,.072,.065,.036),(.836,.124,.108,.031),(.78,.146,.171,.026),(.67,.221,.333,.02),(.51,.286,.498,.012),(.30,.341,.632,.00),(.084,.352,.678,-.025),(-.15,.32,.638,-.04),(-.36,.26,.54,-.05),(-.515,.189,.398,-.052),(-.65,.115,.229,-.046),(-.737,.081,.155,-.043),(-.868,.079,.139,-.043),(-.91,0,0,-.043)]
betta=[(1.17,0,0,.067),(1.14,.087,.067,.065),(1.04,.19,.156,.05),(.92,.277,.248,.028),(.76,.334,.332,.014),(.55,.363,.394,.005),(.34,.355,.422,.00),(.08,.32,.426,.027),(-.19,.27,.406,.063),(-.45,.219,.344,.092),(-.71,.169,.269,.098),(-.90,.126,.215,.085),(-1.068,.11,.195,.072),(-1.14,0,0,.072)]
shark=[(1.52,0,0,.077),(1.496,.163,.106,.077),(1.417,.306,.206,.069),(1.27,.45,.319,.05),(1.05,.534,.422,.024),(.81,.565,.491,.008),(.52,.556,.53,-.005),(.22,.522,.53,-.016),(-.065,.456,.498,-.024),(-.35,.382,.425,-.024),(-.63,.29,.331,-.019),(-.92,.204,.238,-.008),(-1.175,.135,.157,.0),(-1.37,.091,.109,.006),(-1.47,.087,.108,.018),(-1.52,0,0,.021)]
lantern=[(1.067,0,0,-.055),(1.061,.204,.101,-.055),(1.026,.382,.154,-.055),(.957,.544,.247,-.046),(.837,.674,.424,-.018),(.676,.749,.611,.006),(.468,.79,.748,.019),(.212,.801,.815,.01),(-.055,.769,.816,-.006),(-.324,.677,.738,-.018),(-.568,.54,.596,-.028),(-.79,.377,.41,-.026),(-.98,.233,.258,-.021),(-1.125,.153,.179,-.013),(-1.235,.119,.143,-.01),(-1.284,0,0,-.01)]
def profile():
    global prof,X,Y,Z,M,ar,depth
    pr=[roundfish]*4+[bean]*7+[roundfish,angel,betta,shark,lantern]
    prof=np.array(pr[F],dtype='f').copy()
    if F in (8,9,10):
        prof[:,2]*=[.94,.968,.97][F-8]
        prof[9:14,1:3]*=[.9,1,.89][F-8]
    if F==11:prof[:,1:3]*=1.05
    X,Y,Z,M=prof.T
    depth=Z.max()
    ar=np.cumsum([0]+[.55*abs(a[0]-b[0])+.45*np.linalg.norm((a-b)[:3]*[1,.61,.8]) for a,b in zip(prof,prof[1:])])
    ar/=ar[-1]
def ring(x):
    return spline(prof,np.interp(x,X[::-1],np.arange(len(X))[::-1]))
def surface(x,z,side):
    _,y,h,m=ring(x)
    return V((x,side*y*sqrt(max(0,1-((z-m)/h)**2)),z))
def normal(x,z,side):
    u=surface(x+.002,z,side)-surface(x-.002,z,side)
    v=surface(x,z+.002,side)-surface(x,z-.002,side)
    return (v.cross(u)*side).normalized()
def point(x,t):
    _,y,h,m=ring(x);return V((x,y*sin(t),m+h*cos(t)))
def scales(x,z,dx,dz):
    a=x/dx;b=z/dz
    i=np.floor(a)
    def arc(j):
        k=(b+j*.5+.5)%1-.5
        return a-j-.38-1.69*k*k
    return np.minimum(absn(arc(i)),np.minimum(absn(arc(i+1)),absn(arc(i-1))))
def bodypaint(u,v):
    t=np.interp(sat(u),ar,np.arange(len(ar))).astype('f')
    x,y,h,m=np.moveaxis(spline(prof,t),-1,0)
    f=(np.maximum(0,h/depth)**.69)
    q=np.clip((v-.5)*2/np.maximum(.001,f),-1,1)
    z=m+h*S(q*pi/2)
    belly=z/depth
    a,b,c=pal[:3]
    r=mix(a,b,sm(.08,1,belly)*.87)
    r=mix(r,c,sm(-.09,-.46,belly+.038*C(x*4)))
    if F<8:
        r=mix(r,'ff666b',.58*glow(x,z,.54 if F<4 else .505,-.075,.205,.169)*sm(.88,.38,absn(q)))
    if F==6:
        d=scales(x+.022*S(6*z),z,.215,.31)
        red=sm(.005,-.012,(x+.045*S(z*10)-.05))*.96
        red=np.maximum(red,sm(.018,-.02,.364-x))
        red=np.maximum(red,sm(.48,.56,z+.154*S(9*x)))
        red*=sm(-.26,.01,z-.13*S(5*x)-.05*S(11*x))
        r=mix(r,mix('ff4933','ce1727',sm(.1,.85,z)),red)
        k=sm(.24,.05,x)*sm(-.65,-.24,z)*sm(.95,.6,absn(q))
        r=tint(r,1-.19*k*np.exp(-(d/.058)**2))
        r=mix(r,'fff5df',k*sm(.11,.033,d)*.82)
        r=mix(r,'ff8491',.61*glow(x,z,.505,-.094,.181,.131))
    if 4<=F<8:
        for j in range(14):
            xx=-1.00+(j%5)*.23+.12*(j//5)
            zz=.14+.146*(j//5)+.095*S(j*12.9)
            r=mix(r,'fff5d8' if F!=5 else 'a057bd',.23*sm(1,.59,((x-xx-.35*(z-zz))/.031)**2+((z-zz)/.046)**2))
    if F==8:
        r=mix(r,'8869d8',.26*glow(x,z,-.12,.07,.81,.425))
        for j in range(43):
            xx=-1.14+1.75*((j*.618+.32)%1);vv=1.41*((j*.43753+.17)%1)-.6
            size=.007+.012*((j*.787)%1)**4
            d=((x-xx)/size)**2+((q-vv)*1.06/size)**2
            r=mix(r,'96ecff',.38*np.exp(-d*.036)+.61*sm(1.44,.6,d))
        for xx,zz,size in [(-.09,.475,.167),(-.62,.29,.09),(-.355,.048,.058),(.116,-.275,.049),(-.88,.06,.043)]:
            l=absn((x-xx)/size);k=absn((z-zz)/size)
            r=mix(r,'43b7ff',.8*np.exp(-(l*l+k*k)*.95)*sm(.96,.5,absn(q)))
            r=mix(r,'edffff',sm(1.06,.94,(l**.57+k**.57))*sm(.95,.68,absn(q)))
    if F==9:r=mix(r,'ffca85',.3*glow(x,z,.036,-.36,.67,.27))
    if F==10:
        for cen,width,amp in [(.438,.117,.164),(-.473,.124,.079),(-1.03,.061,.02)]:
            k=absn(x-cen-amp*belly**2+.04*belly)-width
            r=mix(r,'983128',sm(.034,.019,k))
            r=mix(r,mix('fff6de','ffdbd2',sm(0,-.86,z)),sm(.008,-.003,k))
    if F==11:
        for j in range(14):
            xx=-.87+1.44*((j*.38)%1);zz=.44*S(j*7.01)
            r=mix(r,'e69529',.28*glow(x,z,xx,zz,.036,.038))
    if F==12:
        for cen,width,amp in [(.493,.069,.07),(.019,.085,.03),(-.44,.082,.066),(-.771,.02,.02)]:
            k=absn(x-cen+amp*belly-.067*belly**2)-width
            r=mix(r,'454051',sm(.019,-.002,k))
        r=tint(r,1+.024*C(122*x)*S(145*z))
    if F==13:
        d=scales(x+.024*S(15*z),z,.079,.103)
        k=sm(.78,.35,x)*sm(.83,.41,absn(q))
        r=tint(r,1+k*(.165*C(6.283*d)-.27*np.exp(-(d/.087)**2)))
        r=mix(r,'a49efa',.28*k*np.exp(-((d-.105)/.103)**2))
    if F==14:
        r=mix(mix('657da0','334869',sm(.04,.56,z)),'eeeef6',sm(-.115,-.19,q+.032*C(x*6)))
        for j in range(4):
            vv=.041+j*.228
            for i in range(9):
                xx=-1.21+.269*i+.116*(j%2)
                if xx>.74 and j<2:continue
                size=.043*(.87+.15*C(i*12.6+j)+.125*xx)
                d=((x-xx)/size)**2+((q-vv-.027*C(xx*7+j))*(.53+.26*C(xx*1.9))/size)**2
                r=mix(r,'fafaff' if j%2==0 else 'bbd5eb',.94*sm(1.19,.79,d))
    if F==15:
        r=mix(r,'57658a',sm(-.07,-.29,q))
        r=mix(r,mix('3a0816','c32737',sm(0,3.35,t)),sm(5,3.6,t))
        r=mix(r,'17101e',.92*sm(4.8,5.4,t)*sm(6.75,5.65,t))
    # At aquarium scale the operculum reads as a line. Paint the two edges
    # into each flank instead of skinning multiple thin overlapping shells.
    if F in (4,5,6,7,12,13,14):
        for j in range(3 if F==14 else 1):
            gx=.411+j*.091 if F==14 else .196 if F<8 else .275 if F==12 else .474
            gz=-.029 if F==14 else .036
            gh=.163-j*.013 if F==14 else .314 if F<8 else .198
            ty=(z-gz)/gh
            dx=x-(gx+.072*ty*ty-.038*ty)
            strength=sm(1.03,.62,absn(ty))
            r=mix(r,'fef1dd',.55*strength*sm(.026,.004,absn(dx-.021)))
            r=mix(r,'25213a' if F>=12 else '78273a' if F==6 else tint(pal[1],.58),.79*strength*sm(.024,.004,absn(dx)))
    return r
def body():
    global prof,ar
    start=0
    if F==15:
        prof=np.array([(.48,0,0,-.04),(.56,.243,.086,-.048),(.75,.405,.154,-.046),(.936,.46,.184,-.044),(1.035,.482,.19,-.04),(1.082,.501,.202,-.043),(1.086,.535,.244,-.046),(1.043,.567,.287,-.044),(.955,.62,.34,-.036)]+list(map(tuple,prof[4:])),dtype='f')
        ar=np.cumsum([0]+[np.linalg.norm(a-b) for a,b in zip(prof,prof[1:])]);ar/=ar[-1]
    L=len(prof)-1
    # Dorsal and ventral seams. Shared geometry at both meridians.
    n=12 if F in (0,1,2,3,11,15) else 11 if F<12 else 10
    # Full density across the mouth and extra supports at the tail bend.
    tt=np.arange(L+1,dtype=float)
    if F!=15:tt=np.sort(np.append(tt,[.5,1.5,3.5,L-3.5]))
    else:tt=np.sort(np.append(tt,[4.5,6.5,8.5,L-3.5]))
    rings=[]
    for i,t in enumerate(tt):
        x,y,h,m=spline(prof,t)
        row=[]
        for j in range(n*2 if i not in (0,len(tt)-1) else 1):
            a=pi*j/n
            p=[x,y*sin(a),m-h*cos(a)]
            wt=spine(x)
            if F==15 and t<11:
                p[0]-=.397*sin(a)**2*min(1,t/3)*min(1,(11-t)/3)
                p[2]=m-h*cos(a)*(1+.35*sin(a)**2)+.029*max(0,1-t/9)*cos(a)**2
                wt=blend(one('Head'),one('Jaw'),min(1,(11-t)*.4)*min(1,max(0,cos(a)*3+.04)))
            row.append(vert(p,wt))
        rings.append(row)
    for side in [1,-1]:
        c=chart(655,530 if F<12 else [489,299,271,471][F-12],bodypaint)
        def item(i,j):
            u=np.interp(tt[i],np.arange(L+1),ar)
            h=max(0,spline(prof,tt[i])[2])
            return (rings[i][(side*j)%len(rings[i])],u,.5+(h/depth)**.69*(j/n-.5)*.995)
        grid=[[item(i,j) for j in range(n+1)] for i in range(len(tt))]
        quadgrid(c,grid)
    if F==15:profile()
def quadgrid(c,g):
    for a,b in zip(g,g[1:]):
        for j in range(len(a)-1):face(c,a[j],a[j+1],b[j+1],b[j])
def eye_paint(u,v):
    x=(u-.5)*2;y=(v-.5)*2;d=np.hypot(x,y)
    r=mix('130e20',pal[5],sm(.04,-.81,y))
    r=mix(r,'0f0b19',sm(.6,.557,np.hypot(x-.042,y-.091))*.935)
    r=mix(r,'171020',sm(.731,.773,d))
    if F>=4:
        r=mix(r,mix('fffbf2','e8c6c2',sm(-.45,-1,y)),sm(.783,.808,d))
        r=mix(r,'56333a' if F<13 else '14142b',sm(.952,.992,d))
    r=mix(r,'848dc5',.39*glow(x,y,-.543,.104,.08,.202))
    r=mix(r,'ffffff',sm(.181,.151,np.hypot(x-.272,y-.34)))
    r=mix(r,'fefbff',.86*sm(.07,.048,np.hypot(x+.416,y+.451)))
    return r
def eye(x,z,rad,side):
    axis=normal(x,z,side)
    cen=surface(x,z,side)
    U=V((-abs(axis.y),axis.x*side,0)).normalized()
    T=axis.cross(U).normalized()
    if T.z<0:T=-T
    # Inset iris, rounded limbus and a thin eyelid surround
    pr=[(0,.32),(.32,.298),(.56,.24),(.71,.185),(.768,.146),(.80,.118),(.864,.132),(.953,.069),(1,-.096)] if F>=4 else [(0,.37),(.4,.328),(.67,.22),(.87,.094),(.97,-.063),(1,-.148)]
    pr=[pr[i] for i in ([0,2,5,7,8] if F>=4 else [0,2,3,5])]+[(0,-.41)]
    if F==15:pr.insert(-1,(.86,-.33))
    split=len(pr)-(3 if F==15 else 2)
    rings=[];n=20 if 4<=F<=11 else 16
    for i,(r,h) in enumerate(pr):
        rings.append([vert(cen+rad*(axis*(h+.034)+r*(U*cos(j*2*pi/n)+T*sin(j*2*pi/n))),one('Head')) for j in range(n if r else 1)])
    for a,b,size in [(0,split,191 if F>=4 else 149),(split,len(pr)-1,34)]:
        c=chart(size,size,eye_paint if a==0 else lambda u,v:col('312136'))
        quadgrid(c,[[(rings[i][j%len(rings[i])],.5+.5*pr[i][0]*cos(j*2*pi/n),.5+.5*pr[i][0]*sin(j*2*pi/n)) for j in range(n+1)] for i in range(a,b+1)])
def tube(path,radii,wt,paint,size=(99,28),n=8):
    if len(path)==19: keep=[0,1,3,5,7,9,11,13,15,17,18];n=5
    elif len(path)==29:keep=list(range(0,29,2));n=6
    elif len(path)==15 and n==24:keep=[0,2,4,5,7,9,10,12,14];n=12
    elif len(path)==15:keep=[0,1,3,5,7,9,11,13,14];n=4
    elif len(path)==7 and F==11:keep=[0,2,4,6];n=6
    else:keep=[0,1,2,4,6];n=10
    path,radii,wt=([values[i] for i in keep] for values in (path,radii,wt))
    path=list(map(V,path));G=[]
    c=chart(*size,paint)
    length=np.cumsum([0]+[(a-b).length for a,b in zip(path,path[1:])]); length/=length[-1]
    for i,(p,r) in enumerate(zip(path,radii)):
        A=(path[min(i+1,len(path)-1)]-path[max(i-1,0)]).normalized()
        if i==0:U=A.orthogonal().normalized()
        T=A.cross(U).normalized();U=T.cross(A).normalized()
        ids=[vert(p+r*(U*cos(2*pi*j/n)+T*sin(2*pi*j/n)),wt[i]) for j in range(n if r else 1)]
        G.append([(ids[j%len(ids)],length[i],j/n if r else .5) for j in range(n+1)])
    quadgrid(c,G)
def solid(h):
    return lambda u,v:col(h)
def smile():
    halfwidth=[.197,.198,.198,.198,.193,.193,.193,.193,.142,.14,.148,.15,.071,.123,.378][F]
    path=[];rr=[]
    for j in range(19):
        a=(j-9)/9
        z0=[-.009]*4+[-.013]*4+[-.044,-.048,-.071,-.06,.018,.012,.035]
        z=z0[F]+(.082 if F<8 else .034 if F<12 else .016)*a*a
        if F==14:z+=.018*cos(a*pi*1.54)
        y=a*halfwidth
        lo=X[4];hi=X[0]
        for i in range(17):
            x=(hi+lo)*.5;_,w,h,m=ring(x)
            if (y/w)**2+((z-m)/h)**2>1:hi=x
            else:lo=x
        path.append((x+.001,y,z))
        rr.append((0 if abs(a)==1 else .79 if j in (1,17) else 1)*(.024 if F<8 else .014 if F<12 else .012))
    tube(path,rr,[one('Head')]*19,solid(['6a2525','393526','5f0d1b','84351a','462119','591c37','651720','7c2223','180f2b','be886e','941f12','913f18','312334','100e1c','1b0f1b'][F]))
    if F>=12:
        for d in [-1,1]:
            tube([V(p)+V((-.002,0,d*.019)) for p in path],[r*1.19 for r in rr],[one('Head')]*19,solid(['ada7bf','34315c','858398'][F-12]))
def finpaint(t,s,kind):
    a,b=pal[3:5]
    rays=10 if kind=='Caudal' else 7 if kind in ['Sail','Skirt'] else 4
    frill=F==13 and rays>=7
    wave=(s+.048*sin(2.9)*S(5*t+4*s))*pi*rays
    r=mix(a,b,sm(.125,1,t)*(.58+.24*S(wave)**2))
    if F==6:
        r=mix('f72314','fff5f1',sm(.31,.74,t+.079*C(wave*2)))
    if F==10 and kind=='Caudal':
        r=mix('e73b13','fff8f3',sm(.38,.415,t+.05*C(s*6.28)))
        r=mix(r,'3d2630',sm(.819,.853,t))
        r=mix(r,'ffdfdb',sm(.91,.941,t))
    if F==12:
        r=mix('e6e4ef','454156',sm(.4,.458,t-.095*S(5*s))*sm(.718,.66,t-.095*S(5*s)))
    if F==13:
        r=mix('181331','664392',sm(.08,.69,t))
        r=mix(r,'2399f8',sm(.56,1,t+.17*S(wave*2)+.08*S(7*s)))
        r=mix(r,'323379',.54*S(wave)**2)
    if F==14:r=mix('4e6484','506789',t)
    k=.033 if F in [14,9] else .066 if F<4 else .13
    if frill:k=.21
    r=tint(r,1.-k*C(wave*2)-.14*sm(.28,0,t))
    r=mix(r,'fff2d9' if F!=13 else '84eaff',(.57 if F==6 or F==12 else .12)*np.exp(-((S(wave))/.172)**2)*sm(.045,.57,t))
    return mix(r,'fff4ea' if F!=13 else '65cfff',sm(.943,1,t)*(.42 if F!=15 else .18))
def fin(name,root,edge,axis,thick,parent,bow=(0,0,0),res=None):
    kind=name.split('.')[0];isTail=kind=='Caudal'
    broad=kind in ['Sail','Skirt','Caudal']
    shag=F==13 and broad
    ns,nt=res or ((24,7) if shag else (18,5) if isTail and F<10 else (14,6) if isTail else (12,5) if broad and F==12 else (10,5) if broad else (10,4) if kind=='Wing' and F!=14 else (8,5) if kind=='Wing' else (6,4))
    A=V(axis).normalized();R0,R1=map(V,root)
    center=(R0+R1)*.5
    tip=V(spline(edge,(len(edge)-1)*.5))
    # Splayed lobes and forked tails have the driver at the fan centre
    mid=center.lerp(tip,.51)
    bone(name,center,mid,parent)
    if broad:bone(name+'.Tip',mid,tip,name)
    W=sum((V(b)-V(a)).length for a,b in zip(edge,edge[1:]))
    D=max((V(a)-center).length for a in edge)
    f0=max(.29,min(.91,(R0-R1).length/W))
    nx=max(58,D*222); ny=max(62,W*167)
    def paint(u,v):
        s=sat(.5+(v-.5)/(f0+(1-f0)*sat(u)**.78))
        return finpaint(u,s,kind)
    # Relax the fan in its rest plane. Keep the outline fixed while evening out edge flow.
    ts=np.linspace(0,1,nt+1);ts=.69*ts+.31*(.5-.5*np.cos(pi*ts))
    ss=np.linspace(0,1,ns+1)
    src=np.array(R0)[None,:]*(1-ss[:,None])+np.array(R1)[None,:]*ss[:,None]
    dst=spline(edge,ss*(len(edge)-1))
    G=src[None,:,:]*(1-ts[:,None,None])+dst[None,:,:]*ts[:,None,None]+np.array(bow)*np.sin(ts[:,None,None]*pi)
    for _ in range(110):
        G[1:-1,1:-1]=.25*(G[1:-1,2:]+G[1:-1,:-2]+G[2:,1:-1]+G[:-2,1:-1])
    shared={}
    for side in [-1,1]:
        c=chart(nx,ny,paint);grid=[]
        for j in range(nt+1):
            t=ts[j]
            row=[]
            for i in range(ns+1):
                s=ss[i]
                r=R0.lerp(R1,s)
                e=V(spline(edge,s*(len(edge)-1)))
                p=V(G[j,i])
                wave=pi*s*(10 if isTail else 7 if broad else 4)
                if shag:
                    p+=(e-r).normalized()*t**3*(.017*sin(wave*1.4+.6)+.008*sin(wave*2))
                    p+=A*(.059*t**1.7*sin(wave+.65*t)+.026*t*sin(wave*.49))
                if i not in (0,ns) and j not in (0,nt):
                    p+=A*side*thick*((sin(pi*t)*sin(pi*s))**.51)*(1.2-.43*t)*(1.-(.063 if F!=14 else .012)*cos(wave*2))
                wt=spine(r.x) if kind not in ['Wing','Ventral'] else one(parent)
                amt=(center.x-p.x)/D if isTail else t
                wt=blend(wt,one(name),amt/.46)
                if broad:wt=blend(wt,one(name+'.Tip'),(amt-.35)/.59)
                idx=shared.get((j,i))
                if idx is None:
                    idx=vert(p,wt)
                    if i in (0,ns) or j in (0,nt):shared[j,i]=idx
                row.append((idx,t,.5+(s-.5)*(f0+(1-f0)*t**.78)))
            grid.append(row)
        quadgrid(c,grid)
def medial(n,root,edge,w,parent='Body',bow=(0,0)):
    def plane(p):return [(x,0,z) for x,z in p]
    fin(n,plane(root),plane(edge),(0,1,0),w,parent,(bow[0],0,bow[1]))
def tail():
    x=X[-2]+.128;z=M[-2]
    h=.14
    if F<10:
        l=.738 if F<4 else .804
        a=.66 if F<4 else .627 if F!=5 else .7
        e=[(.184,.38),(.39,.81),(.656,1),(.936,.908),(1,.562),(.892,.252),(.699,0)]
        if F in [4,5,7,8]:e=[(.18,.37),(.51,.81),(.88,1),(1,.834),(.977,.56),(.892,.246),(.832,0)]
        if F==9:e=[(.25,.48),(.53,.98),(.82,1),(1,.751),(.96,.368),(1,0)]
        E=[(l*u,a*v) for u,v in e]
    elif F in [10,11,15]:
        E=[(.17,.226),(.39,.439),(.564,.504),(.69,.39),(.743,.166),(.753,0)]
        if F==11:E=[(x*.87,y*.89) for x,y in E]
        if F==15:E=[(x*.83,y*.736) for x,y in E]
    elif F==12:E=[(.163,.155),(.41,.334),(.686,.446),(.593,.269),(.534,.106),(.523,0)]
    elif F==13:E=[(.122,.29),(.269,.68),(.452,.817),(.72,.723),(.991,.51),(1.095,.245),(1.14,0)]
    else:
        h=.084;E=[(.178,.141),(.457,.568),(.689,.724),(.679,.58),(.512,.28),(.384,.021),(.419,-.403),(.288,-.38),(.067,-.106)]
    if F!=14:E=E+[(u,-v) for u,v in E[-2::-1]]
    medial('Caudal',[(x,z+h),(x,z-h)],[(x-u,z+v) for u,v in E],.044 if F in [12,13] else .074 if F>=4 else .114,'Peduncle')
def fins():
    tail()
    if F<4 or F==11:
        medial('Sail',[(-.05,.84),(-.57,.61)],[(-.21,1.037),(-.37,1.197),(-.57,1.22),(-.743,1.112),(-.782,.952),(-.668,.752)],.095)
    elif F<=10:
        medial('Sail',[(.234,.753),(-.799,.43)],[(.066,.998),(-.163,1.157),(-.341,1.191),(-.549,1.08),(-.787,.959),(-.953,.786),(-.962,.667),(-.827,.553)],.067)
        medial('Skirt',[(-.506,-.612),(-.946,-.245)],[(-.73,-.678),(-.885,-.631),(-.985,-.517),(-.976,-.372)],.053,'Spine')
    elif F==12:
        medial('Sail',[(.264,.543),(-.575,.243)],[(.041,.786),(-.269,1.027),(-.694,1.202),(-1.122,1.283),(-.939,1.1),(-.792,.88),(-.786,.686),(-.827,.449),(-.709,.308)],.039)
        medial('Skirt',[(.215,-.565),(-.62,-.225)],[(-.074,-.85),(-.477,-1.124),(-1.023,-1.271),(-.865,-1.054),(-.801,-.838),(-.814,-.546),(-.771,-.352)],.041)
    elif F==13:
        medial('Sail',[(.103,.341),(-.86,.253)],[(-.034,.683),(-.214,.948),(-.512,.955),(-.891,.942),(-1.14,.988),(-1.039,.824),(-1.029,.615),(-.942,.441)],.036)
        medial('Skirt',[(.486,-.296),(-.819,-.134)],[(.337,-.601),(.088,-.811),(-.344,-.914),(-.754,-.93),(-1.076,-.88),(-1.057,-.721),(-.991,-.54),(-.915,-.321)],.032)
    elif F==14:
        medial('Sail',[(.032,.428),(-.593,.242)],[(-.184,.683),(-.524,.865),(-.617,.821),(-.592,.561),(-.642,.364)],.062,bow=(.045,0))
        medial('Finlet',[(-.81,.166),(-1.165,.05)],[(-.989,.315),(-1.108,.366),(-1.133,.237),(-1.169,.145)],.042,'Spine')
        medial('Skirt',[(-.772,-.181),(-1.153,-.074)],[(-.981,-.328),(-1.098,-.343),(-1.104,-.26),(-1.164,-.148)],.046,'Spine')
    else:
        medial('Sail',[(.096,.683),(-.638,.374)],[(-.117,.812),(-.396,.933),(-.643,.893),(-.766,.716),(-.731,.567)],.061)
        medial('Finlet',[(-.68,.351),(-.931,.154)],[(-.824,.487),(-1.036,.441),(-1.02,.328)],.053,'Spine')
        medial('Skirt',[(-.362,-.563),(-.898,-.233)],[(-.604,-.852),(-.905,-.927),(-1.16,-.795),(-1.108,-.648),(-.959,-.419)],.059,'Spine')
    for s,side in [(-1,'.R'),(1,'.L')]:
        if F==14:
            fin('Wing'+side,[(.311,s*.403,-.103),(-.066,s*.342,-.216)],[(.272,s*.678,-.185),(.144,s*1.026,-.347),(-.182,s*1.238,-.446),(-.292,s*1.257,-.438),(-.334,s*1.09,-.39),(-.186,s*.735,-.297)],(0,s*.31,1),.056,'Body',(.049,s*.024,0))
        else:
            x,z,w,h=([(.039,-.102,.542,.253)]*4+[(.073,-.163,.534,.258)]*4+[(.048,-.162,.586,.248),(.05,-.156,.564,.242),(.054,-.162,.536,.25),(.056,-.105,.46,.215),(.118,-.109,.353,.174),(.414,-.055,.41,.183),(.02,0,0,0),(.017,-.094,.482,.262)])[F]
            y=abs(surface(x,z,s).y)-.057
            if F==15:x=-.014
            root=[(x,s*y,z+h*.416),(x-.013,s*y,z-h*.468)]
            E=[(.246,.711),(.59,1),(.882,.766),(1,.152),(.966,-.382),(.717,-.948),(.421,-.86),(.126,-.567)]
            if F==12:E=[(.39,.516),(.984,.836),(.89,.164),(.693,-.741),(.398,-.768)]
            if F==13:E=[(.271,.626),(.616,.962),(.91,.927),(.969,.675),(1,.294),(.987,-.086),(.953,-.473),(.817,-.851),(.512,-1),(.214,-.736)]
            edge=[(x-w*u,s*(y+.095+u*(.126 if F!=12 else .093)),z+h*v+.031*u) for u,v in E]
            fin('Wing'+side,root,edge,(.31,s,0),.091 if F<12 else .055,'Body',(-.012,s*.065,0))
        if F==12:
            for j in range(2):
                path=[(.393-.387*t*t-.136*j,s*(.098+t*.089),-.496-t*(.816-.198*j)) for t in np.linspace(0,1,15)]
                n='Ribbon'+str(j)+side;bone(n,path[0],path[8],'Body');bone(n+'.End',path[8],path[-1],n)
                tube(path,[0]+[.026-.0014*i for i in range(13)]+[0],[blend(one(n),one(n+'.End'),(i-4)/7) for i in range(15)],lambda u,v:mix('676277','f3edfb',u),(199,22))
        elif F!=11:
            if F==13:
                R=[(.718,-.196),(.392,-.286)];E=[(.641,-.481),(.504,-.711),(.165 if s<0 else .363,-.919),(.263,-.743),(.297,-.627),(.385,-.408)]
            elif F==14:R=[(-.198,-.323),(-.527,-.248)];E=[(-.381,-.512),(-.629,-.563),(-.614,-.443),(-.589,-.327)]
            elif F==15:R=[(.369,-.609),(.022,-.589)];E=[(.265,-.791),(.019,-.904),(-.169,-.826),(-.154,-.753)]
            else:
                R=[(.063,-.735),(-.38,-.662)];E=[(-.119,-.913),(-.367,-1.062),(-.554,-1.042),(-.62,-.932),(-.524,-.821)]
            y=.177 if F>=12 else .279
            fin('Ventral'+side,[(x,s*y,z) for x,z in R],[(x,s*(y+.119),z) for x,z in E],(.25,s,-.4),.057,'Body')
def extras():
    if F==11:
        for i,(x,count) in enumerate([(.693,9),(.401,12),(.048,14),(-.303,13),(-.629,11),(-.887,8)]):
            for j in range(count):
                a=(j+(i%2)*.5)*2*pi/count
                if -.66<x<.19 and abs(cos(a))<.38:continue
                if x>.65 and abs(cos(a))<.60:continue
                if .19<x<.6 and -.36<cos(a)<.43:continue
                if -.68<x<0 and cos(a)>.936:continue
                p=point(x,a)
                axis=(point(x+.01,a)-point(x-.01,a)).cross(point(x,a+.01)-point(x,a-.01)).normalized()
                d=.118+.043*cos(a*4+i)
                tube([p+axis*v*d for v in (-.34,-.1,.033,.21,.77,.965,1.03)],[0,.074,.067,.056,.024,.012,0],[spine(x)]*7,lambda u,v:mix('e49723','fff096',u),(51,48),10)
    if F==15:
        path=[(1.49,0,.688),(1.423,0,.993),(1.283,0,1.218),(1.034,0,1.366),(.778,0,1.358),(.535,0,1.167),(.394,0,.884),(.32,0,.658)]
        path=[V(spline(path,t)) for t in np.linspace(7,0,29)]
        bone('Lure',path[0],path[12],'Head');bone('Lure.End',path[12],path[-1],'Lure')
        tube(path,[0]+[.052-.024*i/26 for i in range(27)]+[0],[blend(one('Lure'),one('Lure.End'),(i-8)/10) for i in range(29)],lambda u,v:mix('191b35','ebb254',sm(.81,.99,u)),(255,38),10)
        tube([(1.49,0,.669-.215*cos(j*pi/14)) for j in range(15)],[0]+[.21*sin(j*pi/14) for j in range(1,14)]+[0],[one('Lure.End')]*15,lambda u,v:mix('fffed9','ffb414',sm(.098,.49,absn(u-.426))),(148,221),24)
        tube([(.961,0,-.274+.113*j) for j in [0,.18,.4,.62,.8,.93,1]],[0,.134,.163,.144,.119,.071,0],[one('Jaw')]*7,solid('dc3845'),(52,121),20)
def model():
    global pts,weights,faces,coords,charts,bones,spineSteps
    pts=[];weights=[];faces=[];coords=[];charts=[];bones={}
    profile()
    k=-X[-2]
    bone('Root',(0,0,-.12),(0,0,.19))
    bone('Body',(.284,0,0),(-.29*k,0,0),'Root')
    bone('Head',(.284,0,0),(X[0],0,.015),'Body')
    bone('Spine',(-.29*k,0,0),(-.694*k,0,M[-2]),'Body')
    bone('Peduncle',(-.694*k,0,M[-2]),(-k+.128,0,M[-2]),'Spine')
    if F==15:bone('Jaw',(.456,0,-.197),(1.136,0,-.308),'Head')
    spineSteps=[('Head','Body',.48,.08),('Body','Spine',-.055*k,-.565*k),('Spine','Peduncle',-.57*k,-.882*k)]
    body()
    for s in [-1,1]:
        eye(*([(.784,.201,.17)]*4+[(.815,.202,.296)]*4+[(.809,.149,.264),(.779,.162,.284),(.822,.114,.272),(.724,.152,.288),(.566,.131,.126),(.822,.136,.125),(1.064,.128,.126),(.624,.344,.175)])[F],s)

    if F!=15:smile()
    fins();extras()
    mat=atlas()
    mesh=B.data.meshes.new(key+' · Surface');mesh.from_pydata(pts,[],faces);mesh.update()
    assert sum(len(f) for f in faces)==len(mesh.loops)
    uvmap=mesh.uv_layers.new(name='BaseColor')
    uvmap.uv.foreach_set('vector',np.array([uv(*q) for q in coords],dtype='f').ravel())
    bm=bmesh.new();bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces[:])
    uvlay=bm.loops.layers.uv.active
    for e in bm.edges:
        if not e.is_manifold:raise Exception('Open edge')
        l,m=e.link_loops
        e.seam=(l[uvlay].uv-m.link_loop_next[uvlay].uv).length>1e-5 or (m[uvlay].uv-l.link_loop_next[uvlay].uv).length>1e-5
    bm.to_mesh(mesh);bm.free();mesh.update()
    for p in mesh.polygons:p.use_smooth=True
    ob=B.data.objects.new(key+' · '+names[F],mesh);group.objects.link(ob);ob.data.materials.append(mat)
    arm=B.data.armatures.new(key+' · Rig');rig=B.data.objects.new(key+'_Rig',arm);group.objects.link(rig)
    B.context.view_layer.objects.active=rig;rig.select_set(True)
    B.ops.object.mode_set(mode='EDIT')
    for n,(a,b,parent) in bones.items():
        h=arm.edit_bones.new(n);h.head=a;h.tail=b
        if parent:h.parent=arm.edit_bones[parent]
    B.ops.object.mode_set(mode='OBJECT')
    arm.display_type='OCTAHEDRAL';rig.show_in_front=True;rig.hide_render=True
    ob.parent=rig;mod=ob.modifiers.new('Swim','ARMATURE');mod.object=rig
    for n in bones:
        g=ob.vertex_groups.new(name=n)
        for i,wt in enumerate(weights):
            if n in wt:g.add([i],wt[n],'REPLACE')
    assert all(abs(sum(w.values())-1)<1e-5 and len(w)<=4 for w in weights)
    print(key,len(pts),'verts',sum(len(f)-2 for f in faces),'tris',len(bones),'bones',flush=True)
    return rig,ob
def animate(rig):
    for f in range(1,50,2):
        t=2*pi*(f-1)/48
        w=(1 if F in (12,14,15) else 2)*t+(6.62 if F==15 else 3.52)
        swing=[.83,.89,.91,.86,1,1,.94,.96,1.05,.97,1.08,.75,.83,.91,1.18,.86][F]
        for p in rig.pose.bones:
            n=p.name;s=-1 if '.R' in n else 1
            q=V((0,0,0))
            if n=='Root':
                p.location=p.bone.matrix_local.to_3x3().inverted()@V((0,.027*sin(w+.6),.039*sin(t)))
                p.keyframe_insert('location',frame=f)
                q.x=2.6*sin(t+.23);q.y=-2.7*cos(t)
            elif n=='Body':q.z=3*sin(w)
            elif n=='Head':q.z=-1.65*sin(w-.28)
            elif n=='Spine':q.z=6*sin(w-.9)
            elif n=='Peduncle':q.z=swing*11*sin(w-1.85)
            elif n=='Caudal':q.z=swing*17*sin(w-2.76)
            elif n=='Caudal.Tip':q.z=swing*13*sin(w-3.72)
            elif n.startswith('Wing'):
                beat=w if F==14 else 2*t+2.35
                q.x=s*(6 if F==14 else 15)*sin(beat+.79);q.z=-s*(4 if F==14 else 16)*(.51+.65*cos(beat+.42));q.y=6*sin(beat)
            elif n.startswith(('Sail','Skirt','Finlet')):
                q.x=(4 if F!=13 else 9)*sin(w-(2.3 if 'Tip' in n else 1.04))
            elif n.startswith(('Ventral','Ribbon')):
                q.x=s*6*cos(w-.52);q.y=9*sin(w-(2 if 'End' in n else .48))
            elif n=='Jaw':q.y=5*sin(t-.65)
            elif n.startswith('Lure'):q.y=6*sin(t-(1.3 if 'End' in n else .38))
            mat=p.bone.matrix_local.to_quaternion()
            p.rotation_quaternion=mat.inverted()@Quaternion((1,0,0),radians(q.x))@Quaternion((0,1,0),radians(q.y))@Quaternion((0,0,1),radians(q.z))@mat
            p.keyframe_insert('rotation_quaternion',frame=f)
    rig.animation_data.action.name=key+'_Swim'
def studio():
    sc.render.engine='CYCLES';sc.cycles.samples=3 if test else 8;sc.cycles.use_denoising=True;sc.cycles.max_bounces=4
    sc.render.film_transparent=True;sc.render.resolution_percentage=100
    sc.render.resolution_x=sc.render.resolution_y=1536 if test else 2560
    sc.view_settings.view_transform='Khronos PBR Neutral'
    world=B.data.worlds.new('Softbox');world.use_nodes=True;sc.world=world
    world.node_tree.nodes['Background'].inputs[0].default_value=(.317,.354,.456,1)
    for i,(p,en,size) in enumerate([((-6,-7,10),1140,4),((8,-6,2),370,6),((-4,5,7),1550,5),((0,-3,-8),215,6)]):
        data=B.data.lights.new('Studio '+str(i),'AREA');data.energy=en;data.shape='DISK';data.size=size
        obj=B.data.objects.new(data.name,data);stage.objects.link(obj);obj.location=p;obj.rotation_euler=(-V(p)).to_track_quat('-Z','Y').to_euler()
    d=B.data.cameras.new('Orthographic');d.type='ORTHO'; d.ortho_scale=14.95
    cam=B.data.objects.new('Portraits',d);stage.objects.link(cam);sc.camera=cam
    cam.location=(0,-32,4);cam.rotation_euler=(-V(cam.location)).to_track_quat('-Z','Y').to_euler()
B.ops.wm.read_factory_settings(use_empty=True)
sc=B.context.scene;sc.frame_start=1;sc.frame_end=48;sc.render.fps=24
stage=B.data.collections.new('Studio');sc.collection.children.link(stage)
studio()
fishes=[]
for F in range(16):
    if 'one' in args and F!=0:continue
    key='%02d_%s'%(F+1,codes[F]);pal=list(map(col,palette[F].split()))
    group=B.data.collections.new(key+' · '+names[F]);sc.collection.children.link(group)
    rig,ob=model();animate(rig)
    sc.frame_set(1);B.ops.object.select_all(action='DESELECT');rig.select_set(True);ob.select_set(True)
    if not test or 'one' in args:
        sc.frame_end=49
        B.ops.export_scene.gltf(filepath=str(P/'GLB'/(key+'.glb')),use_selection=True,export_animation_mode='ACTIONS',export_frame_range=True,export_anim_single_armature=False,export_anim_slide_to_zero=True)
        sys.path.insert(0,str(P/'source'))
        from glb_roots import promote
        promote(P/'GLB'/(key+'.glb'))
        sc.frame_end=48
    rig.hide_set(True)
    rig.rotation_euler.z=radians(-38 if F<4 else -35 if F<12 else [-18,-19,-29,-145][F-12])
    rig.location=((F%4-1.5)*3.74+([.215]*4+[.311]*4+[.243,.26,.231,.213,.121,.437,.311,-.023])[F],0,(1.5-F//4)*3.67-.063)
    fishes.append((rig,ob))
B.ops.object.select_all(action='DESELECT')
sc.frame_set(1)
for obj in stage.objects:obj.hide_set(True)
for screen in B.data.screens:
    for area in screen.areas:
        if area.type=='VIEW_3D':
            sp=area.spaces.active;sp.overlay.show_overlays=True;sp.overlay.show_floor=False;sp.overlay.show_axis_x=False;sp.overlay.show_axis_y=False;sp.overlay.show_cursor=False;sp.overlay.show_relationship_lines=False
            sp.shading.type='SOLID';sp.shading.color_type='TEXTURE';sp.shading.light='STUDIO'
            sp.shading.show_specular_highlight=True
            sp.region_3d.view_perspective='ORTHO';sp.region_3d.view_rotation=sc.camera.rotation_euler.to_quaternion()
            sp.region_3d.view_location=(0,0,0);sp.region_3d.view_distance=16.8
sc.render.filepath=str(P/'review'/('test.png' if test else 'school.png'))
B.ops.wm.save_as_mainfile(filepath=str(P/('test.blend' if test else 'Fish01_Game512.blend')),compress=True)
if 'skip_render' not in args:B.ops.render.render(write_still=True)
