from pathlib import Path
d=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\IntegrationTrial\src')
p=d/'CreatureAssetRenderer.cs';s=p.read_text('utf-8-sig')
i=s.index('    public static void AssetTrial(')
s=s[:i]+'''    public static void AssetMotionTrial(string folder,string output){
        ConfigureAssetTrial(folder);Directory.CreateDirectory(output);
        var r=new FishRenderer(640,480,1.5,true);
        for(int page=0;page<4;page++){
            string section=Path.Combine(output,String.Format("page{0}",page+1));Directory.CreateDirectory(section);
            for(int frame=0;frame<48;frame++){
                r.Clear();double t=frame/24.0;
                for(int tile=0;tile<16;tile++){
                    int id=page*16+tile;if(id>=61)continue;bool animal=id>=53;int k=animal?id-53:id;
                    double x=80+(tile%4)*160,y=60+(tile/4)*120,age=frame>=24?(frame-24)/23.0:-1;
                    double yaw=1.25+.12*Math.Sin(t*2+tile*.3);
                    r.PickId=(sbyte)(tile+1);
                    if(animal)r.QueueAnimal(k,x,y,20,.85,yaw,.05,0,t*4,frame>=24?Math.Sin(Math.PI*age):0,0);
                    else r.QueueFish(k,x,y,20,k==48?.65:.75,yaw,.04,0,t*4+tile*.5,frame>=24&&k<16,false,.65,.04,frame==19?.95:0,frame>=24?.75:0,age);
                }
                var pic=r.Frame();var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(pic));
                using(var f=File.Create(Path.Combine(section,String.Format("{0:00}.png",frame))))enc.Save(f);
            }
        }
    }
'''+s[i:];p.write_text(s,encoding='utf8')
p=d/'Launch.cs';s=p.read_text('utf-8-sig');a='if(args.Length>0 && args[0]=="--asset-game-test")';b='if(args.Length>0 && args[0]=="--asset-motion-test"){FishRenderer.AssetMotionTrial(args[1],args[2]);return 0;}\n        '+a;assert a in s;p.write_text(s.replace(a,b),encoding='utf8')
print('Motion preview test ready')

