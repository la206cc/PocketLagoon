from pathlib import Path
p=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\IntegrationTrial\src\CreatureAssetRenderer.cs')
s=p.read_text('utf-8-sig')
a='    bool assetTransparent;';b=a+'\n    static readonly double[] assetDisplayScale={'+','.join(map(str,[1,1,1,1,1,1,1,1,1.02,1.01,1,1,1.33,1.69,1.38,1.1,1.31,1.17,1,1.7,1.34,1.66,1.65,1.43,1.05,1.13,1,1,2.18,1.08,1.46,1.39,1.25,1.47,1.21,1,1,1.31,1,1,1.25,1.45,1,1.89,1,1,1.27,1.07,1,1,1.39,1.7,1.28]))+'};';assert a in s;s=s.replace(a,b)
a='double worldScale=(animal?(k==6?86.0:k==7?82.0:64.0):k==48?84.0:k==14||k==16||k==23?96.0:82.0)/Math.Max(.01,a.Extent);';b='double worldScale=(animal?(k==6?86.0:k==7?82.0:64.0):(k==48?84.0:k==14||k==16||k==23?96.0:82.0)*assetDisplayScale[k])/Math.Max(.01,a.Extent);';assert a in s;p.write_text(s.replace(a,b),encoding='utf8')

