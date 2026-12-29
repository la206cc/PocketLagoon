# Prepare compact local runtime assets from the verified glTF files, never modify originals.
import numpy as np, json, math, pathlib, struct
P=pathlib.Path(__file__).resolve().parents[1]/'Rework';D=P/'Runtime';D.mkdir(exist_ok=True)
def convert(path):
 data=path.read_bytes();nl=struct.unpack_from('<I',data,12)[0];j=json.loads(data[20:20+nl]);raw=data[28+nl:];acc=j['accessors'];views=j['bufferViews']
 def arr(i):
  a=acc[i];v=views[a['bufferView']];dt=np.dtype({5126:'<f4',5123:'<u2',5121:'u1',5125:'<u4'}[a['componentType']]);n={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']]
  off=v.get('byteOffset',0)+a.get('byteOffset',0);stride=v.get('byteStride',dt.itemsize*n);return np.ndarray((a['count'],n),dtype=dt,buffer=raw,offset=off,strides=(stride,dt.itemsize)).copy()
 nodes=j['nodes'];skin=j['skins'][0];joints=skin['joints'];inv=arr(skin['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1)
 parents=[-1]*len(nodes)
 for i,n in enumerate(nodes):
  for k in n.get('children',[]):parents[k]=i
 def trs(t,r,s):
  x,y,z,w=r;R=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]],dtype=np.float32)
  M=np.eye(4,dtype=np.float32);M[:3,:3]=R*np.asarray(s)[None,:];M[:3,3]=t;return M
 base=[(np.array(n.get('translation',[0,0,0]),dtype=np.float32),np.array(n.get('rotation',[0,0,0,1]),dtype=np.float32),np.array(n.get('scale',[1,1,1]),dtype=np.float32)) for n in nodes]
 def anim_frames(a):
  tracks={};dur=0
  for c in a['channels']:
   n=c['target']['node'];typ=c['target']['path'];sa=a['samplers'][c['sampler']]
   tm=arr(sa['input']).ravel();vs=arr(sa['output']);dur=max(dur,float(tm[-1]));tracks[(n,typ)]=(tm,vs)
  count=max(2,round(dur*24)+1);out=np.empty((count,len(joints),3,4),dtype='<f4')
  def curve(n,typ,t,default):
   if (n,typ) not in tracks:return default
   tm,vs=tracks[n,typ];q=np.searchsorted(tm,t,side='right');q=max(1,min(len(tm)-1,q)) if len(tm)>1 else 0
   if q==0:return vs[0]
   a,b=vs[q-1],vs[q];h=float(np.clip((t-tm[q-1])/max(1e-8,tm[q]-tm[q-1]),0,1))
   if typ=='rotation':
    if np.dot(a,b)<0:b=-b
    v=(1-h)*a+h*b;return v/max(np.linalg.norm(v),1e-8)
   return a+(b-a)*h
  for frame,t in enumerate(np.linspace(0,dur,count)):
   glob={}
   def world(n):
    if n in glob:return glob[n]
    o=nodes[n]
    if 'matrix' in o and not any((n,k) in tracks for k in ('translation','rotation','scale')):m=np.asarray(o['matrix'],dtype=np.float32).reshape(4,4).T
    else:m=trs(*[curve(n,k,t,v) for k,v in zip(('translation','rotation','scale'),base[n])])
    if parents[n]>=0:m=world(parents[n])@m
    glob[n]=m;return m
   for i,n in enumerate(joints):out[frame,i]=(world(n)@inv[i])[:3]
  return dur,out
 prim=j['meshes'][0]['primitives'][0];a=prim['attributes']
 pos=arr(a['POSITION']);norm=arr(a['NORMAL']);uv=arr(a['TEXCOORD_0']);wt=arr(a['WEIGHTS_0']);ji=arr(a['JOINTS_0']).astype('<u2');idx=arr(prim['indices']).ravel().astype('<i4')
 # Center only the body around existing model origin; preserve authored relative proportions.
 maxextent=float(np.max(pos.max(0)-pos.min(0)))
 with (D/(path.stem+'.pgl')).open('wb') as f:
  f.write(struct.pack('<4siifi',b'PGL1',len(pos),len(idx),maxextent,len(joints)))
  f.write(pos.astype('<f4').tobytes());f.write(norm.astype('<f4').tobytes());f.write(uv.astype('<f4').tobytes());f.write(wt.astype('<f4').tobytes());f.write(ji.tobytes());f.write(idx.tobytes())
  f.write(struct.pack('<i',len(j['animations'])))
  for a in j['animations']:
   dur,m=anim_frames(a);name=a['name'].encode('utf8');f.write(struct.pack('<i',len(name)));f.write(name);f.write(struct.pack('<fi',dur,len(m)));f.write(m.tobytes())
 print('RUNTIME',path.stem,flush=True)
for p in sorted((P/'GLB').glob('*.glb')):
 if not p.stem.startswith('P') and p.stem not in ('30_HalfFace','47_Singer','52_Farewell'):convert(p)
print('RUNTIME COMPLETE')


