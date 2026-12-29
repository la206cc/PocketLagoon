from pathlib import Path
d=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\IntegrationTrial\src')
p=d/'CreatureAssetRenderer.cs';s=p.read_text('utf-8-sig')
a='var full=new FishRenderer(520,322,2,true);'
b='''var front=new FishRenderer(196,156,1);
        using(var log=new StreamWriter(Path.Combine(output,"front_metrics.txt"))){
            for(int k=0;k<53;k++){
                front.Clear();front.Fish(k,98,78,95,k==48?2.5:1,0,0,0,1,false,false);
                var im=front.Frame();int[] stats=new int[196*156];im.CopyPixels(stats,196*4,0);
                int countFront=stats.Count(v=>v!=0);bool center=stats[78*196+98]!=0;
                front.Clear();front.Fish(k,98,78,0,1,1.57,0,0,1,false,false);im=front.Frame();im.CopyPixels(stats,196*4,0);
                log.WriteLine(k+" front="+countFront+" center="+center+" side="+stats.Count(v=>v!=0));
            }
        }
        '''+a
assert a in s;p.write_text(s.replace(a,b),encoding='utf8')

