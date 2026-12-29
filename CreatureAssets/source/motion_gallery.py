from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json
P=Path(__file__).resolve().parents[1];C=json.loads((P/'creature_catalog.json').read_text('utf8'))['creatures']
C.sort(key=lambda x:(x.get('partnerIndex') is not None,x.get('fishKind',x.get('partnerIndex'))))
font=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',13)
for page in range(4):
 d=P/'review'/'motion_frames'/f'page{page+1}'
 imgs=[]
 for f in sorted(d.glob('*.png')):
  im=Image.open(f).convert('RGBA');im=im.resize((800,600),Image.Resampling.LANCZOS)
  bg=Image.new('RGBA',im.size,'#dcecef');bg.alpha_composite(im);draw=ImageDraw.Draw(bg)
  for i,c in enumerate(C[page*16:page*16+16]):
   x=i%4*200+8;y=i//4*150+131
   draw.text((x,y),c['displayName'],font=font,fill='#334b57')
  imgs.append(bg.convert('RGB'))
 assert len(imgs)==48,(page,len(imgs))
 imgs[0].save(P/'review'/f'动作预览_{page+1:02d}.gif',save_all=True,append_images=imgs[1:],duration=42,loop=0,optimize=True)
 print('ANIMATION PREVIEW',page+1)

