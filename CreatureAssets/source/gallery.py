from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json
P=Path(__file__).resolve().parents[1];C=json.loads((P/'creature_catalog.json').read_text('utf8'))['creatures']
C.sort(key=lambda c:(c.get('partnerIndex') is not None,c.get('fishKind',c.get('partnerIndex'))))
font_path=Path('C:/Windows/Fonts/msyh.ttc')
font=ImageFont.truetype(str(font_path),20) if font_path.exists() else ImageFont.load_default()
title=ImageFont.truetype(str(font_path),32) if font_path.exists() else font
for pi in range(4):
 cs=C[pi*16:(pi+1)*16]
 page=Image.new('RGB',(1440,1300),'#E8EEF2');d=ImageDraw.Draw(page)
 d.text((24,14),f'泡泡小缸 · 生物资产验收图 {pi+1}/4',font=title,fill='#253649')
 for i,c in enumerate(cs):
  x=i%4*360;y=i//4*308+65
  im=Image.open(P/'review'/(c['sourceKey']+'.png')).convert('RGB')
  im.thumbnail((350,262));page.paste(im,(x+(360-im.width)//2,y))
  d.text((x+12,y+263),f"{c['displayName']}  ·  {len(c['clips'])} 动作",font=font,fill='#253649')
  d.text((x+12,y+287),f"{c['sourceKey']}  |  {c['triangles']} tris",font=ImageFont.truetype(str(font_path),14) if font_path.exists() else font,fill='#536878')
 page.save(P/'review'/f'图鉴总览_{pi+1:02d}.png',compress_level=6)
print('gallery pages 4')

