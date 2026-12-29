from pathlib import Path
p=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\source\creatures.py');s=p.read_text(encoding='utf-8-sig')
def rep(a,b):
 global s
 assert a in s,a[:70];s=s.replace(a,b)
def between(a,b,c):
 global s
 i=s.index(a);j=s.index(b,i);s=s[:i]+c+'\n'+s[j:]
rep("path=list(map(V,path));count=len(path);segments=max(1,min(segments,count-2))","path=list(map(V,path));count=len(path)\n if 3<=count<9:\n  t=np.linspace(0,count-1,count*2-1);path=[V(x) for x in spline([tuple(q) for q in path],t)];radii=list(np.interp(t,np.arange(count),radii));count=len(path);sides=max(sides,12)\n segments=max(1,min(segments,count-2))")
between('def add_eyes(', 'def add_mouth(', '''def add_eyes(x,y,z,r,parent='Head'):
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
''')
rep("global sc,key,name,pattern,pal,F,profile_kind","global sc,key,name,pattern,pal,F,profile_kind")
rep("start()\n if is_partner:partner_model(kind)","start();profile_kind=kind\n if is_partner:partner_model(kind)")
# Avoid stretching the entire head when animating independent expressions; curve special fins/tails smoothly.
rep("'Neck','Tentacle','Arm'","'Neck','Tentacle','Arm'") if "'Neck','Tentacle','Arm'" in s else None
rep("('Caudal','RayTail','ShrimpTail','Curl','OtterTail','Tail','TwinTail')","('Caudal','RayTail','ShrimpTail','Curl','OtterTail','Tail','TwinTail','MerTail','MerFin')")
rep("if mode==gesture:\n     if gesture","if mode==gesture:\n     if gesture=='NeckPeek' and n.startswith('Neck'):q.y+=8*env\n     if gesture=='GiftTear' and n.startswith('Arm'):q.y+=15*env\n     if gesture")
p.write_text(s,encoding='utf8');print('Final common art refinements applied')

