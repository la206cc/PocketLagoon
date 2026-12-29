from pathlib import Path
from PIL import Image,ImageDraw,ImageFilter
import json,struct,io
P=Path(__file__).resolve().parents[1]
for key in ('53_SheerGown','P01_Jelly'):
 tex=P/'BaseColor'/(key+'_BC.png');im=Image.open(tex).convert('RGBA');alpha=Image.new('L',im.size,255);d=ImageDraw.Draw(alpha)
 for f in json.loads((P/'review'/(key+'_alpha_uv.json')).read_text('utf8')):
  d.polygon([(x*(im.width-1),(1-y)*(im.height-1)) for x,y in f['uv']],fill=f['alpha'])
 alpha=alpha.filter(ImageFilter.MinFilter(3));im.putalpha(alpha)
 buf=io.BytesIO();im.save(buf,format='PNG',compress_level=6);png=buf.getvalue();tex.write_bytes(png)
 path=P/'GLB'/(key+'.glb');old=path.read_bytes();jl=struct.unpack_from('<I',old,12)[0];j=json.loads(old[20:20+jl]);bstart=28+jl;blen=struct.unpack_from('<I',old,20+jl)[0];blob=old[bstart:bstart+blen];viewid=j['images'][0]['bufferView'];v=j['bufferViews'][viewid];offset=v.get('byteOffset',0);oldend=offset+v['byteLength'];padded=(oldend+3)//4*4
 newimg=png+b'\0'*((-len(png))%4);delta=len(newimg)-(padded-offset)
 blob=blob[:offset]+newimg+blob[padded:]
 for i,w in enumerate(j['bufferViews']):
  if i!=viewid and w.get('byteOffset',0)>=padded:w['byteOffset']=w.get('byteOffset',0)+delta
 v['byteLength']=len(png);j['buffers'][0]['byteLength']=len(blob);j['materials'][0]['alphaMode']='BLEND'
 js=json.dumps(j,ensure_ascii=False,separators=(',',':')).encode();js+=b' '*((-len(js))%4)
 blob+=b'\0'*((-len(blob))%4)
 path.write_bytes(struct.pack('<4sII',b'glTF',2,12+8+len(js)+8+len(blob))+struct.pack('<I4s',len(js),b'JSON')+js+struct.pack('<I4s',len(blob),b'BIN\0')+blob)
 print(key,im.mode,'alpha range',alpha.getextrema(),'updated single atlas')

