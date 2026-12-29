from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
import json
P=Path(__file__).resolve().parents[1];cat=json.loads((P/'creature_catalog.json').read_text('utf8'));current=[c for c in cat['creatures'] if c['designStatus']=='reference_matched']
current.sort(key=lambda c:c['fishKind'])
refs=cat['referenceOnly']
font=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',20);title=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',32);small=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',14)
for page in (1,2,3,4):
 cards=[(c['displayName'],c['sourceKey'],c['triangles'],len(c['clips']),P/'review',False) for c in current if c['referenceSheet']==page]
 if page==4:cards.extend((c['name'],c['key'],c['triangles'],len(c['clips']),P/'ReferenceCandidates'/'review',True) for c in refs)
 im=Image.new('RGB',(1440,1300),'#E8EEF2');d=ImageDraw.Draw(im)
 d.text((24,14),f'泡泡小缸 · 新版造型图鉴 {page}/4（{len(cards)} 款）',font=title,fill='#253649')
 for i,(name,key,tri,clips,folder,ref) in enumerate(cards):
  x=i%4*360;y=i//4*308+65;a=Image.open(folder/(key+'.png')).convert('RGB');a.thumbnail((350,262));im.paste(a,(x+(360-a.width)//2,y))
  d.text((x+12,y+263),name+(' · 参考新增' if ref else ' · 游戏鱼'),font=font,fill='#253649')
  d.text((x+12,y+287),f'{key} | {tri} tris | {clips} clips',font=small,fill='#536878')
 im.save(P/'review'/f'新版造型总览_{page:02d}.png',compress_level=6)
print('new reference gallery 4 pages; count',len(current)+len(refs))

