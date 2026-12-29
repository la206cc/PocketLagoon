from pathlib import Path
d=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\IntegrationTrial\src')
p=d/'ReefChecks.cs';s=p.read_text('utf-8-sig');a='Assert(first.Count(pixel=>pixel!=0)>2800 && !first.SequenceEqual(second),"distinct live poses "+k);';b='File.AppendAllText("check/asset_diagnostics.txt","reef "+k+" pixels="+first.Count(pixel=>pixel!=0)+" different="+!first.SequenceEqual(second)+"\\n");\n            '+a;assert a in s;p.write_text(s.replace(a,b),encoding='utf8')
p=d/'CreatureAssetRenderer.cs';s=p.read_text('utf-8-sig');a='double worldScale=(animal?64.0:k==48?84.0';b='double worldScale=(animal?(k==6?86.0:k==7?82.0:64.0):k==48?84.0';assert a in s;p.write_text(s.replace(a,b),encoding='utf8')


