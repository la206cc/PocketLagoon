using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    static void ThirdGallery(bool shadow){
        var canvas=new DrawingVisual();
        var cards=new Pool(null,Garden.Start(),"");
        using(var dc=canvas.RenderOpen()){
            cards.d=dc;
            cards.R(0,0,1410,812,24,"#DAF6F1/#A7CFEF");
            for(int i=0;i<15;i++){
                int k=40+i;
                double x=149+i%5*278,y=109+i/5*264;
                cards.R(x-133,y-97,266,258,21,shadow?"#FFFFFF":k==52?"#90CEDF/#C2EBF9":"#F9FFFA/#DAF3FF",white,2);
                if(!shadow)cards.E(x,y+76,96,10,"~#394497B7/#004497B7");
                var mesh=new FishRenderer(264,194,2);
                mesh.Clear();
                double scale=k==51?1.39:k==48?2.14:k==44?1.46:k==41?1.72:1.65;
                double yaw=k==43 || k==50?1.31:k==45?.92:k==40?.82:k==42 || k==46 || k==47?.64:k==48?.91:1.08;
                if(i>=13)mesh.Animal(i-7,135,103,0,2.25,k==53?.77:1.06,0,k==53?0:1,1.4,0);
                else mesh.Fish(k,k==51?174:k==41?151:142,k==40?117:98,0,scale,yaw,-.04,.04,1.3,false,false,.66,0,0,k==40?.86:0);
                BitmapSource image=mesh.Frame();
                if(shadow){
                    int w=image.PixelWidth,h=image.PixelHeight;
                    var pixels=new int[w*h];image.CopyPixels(pixels,w*4,0);
                    for(int j=0;j<pixels.Length;j++)if(pixels[j]!=0)pixels[j]=unchecked((int)0xff000000);
                    image=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,pixels,w*4);
                }
                dc.DrawImage(image,new Rect(x-132,y-97,264,194));
                cards.Txt(i>=13?reefNames[i-7]:Garden.Styles[k],x,y+105,21,ink);
                if(!shadow)cards.Txt("「"+(i>=13?greetings[i-7]:voices[k])+"」",x,y+137,16,sub,false);
            }
        }
        var frame=new RenderTargetBitmap(1410,812,96,96,PixelFormats.Pbgra32);
        frame.Render(canvas);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(frame));
        using(var stream=File.Create("check/third-"+(shadow?"silhouettes":"gallery")+".png"))enc.Save(stream);
    }
    static void CheckVeil(){
        // Deliberately queue the foreground first. Both translucent meshes must
        // sample the resolved school, including when it spans several workers.
        var batch=new FishRenderer(248,156,1,true);
        var serial=new FishRenderer(248,156,1,true);
        batch.Clear();serial.Clear();
        batch.PickId=17;batch.QueueFish(52,122,80,60,1,1.1,0,0,1,false,false);
        batch.PickId=-1;batch.QueueAnimal(0,110,80,15,.9,0,0,0,1,0);
        for(int i=0;i<12;i++){
            batch.PickId=serial.PickId=(sbyte)(i+1);
            serial.Fish(40+i,60+12*i,78,-46,.65,1.12,0,0,1,false,false);
            batch.QueueFish(40+i,60+12*i,78,-46,.65,1.12,0,0,1,false,false);
        }
        serial.PickId=-1;serial.Animal(0,110,80,15,.9,0,0,0,1,0);
        serial.PickId=17;serial.Fish(52,122,80,60,1,1.1,0,0,1,false,false);
        int[] a=new int[248*156],b=new int[a.Length];
        serial.Frame().CopyPixels(a,992,0);batch.Frame().CopyPixels(b,992,0);
        Assert(a.SequenceEqual(b) && batch.OwnerAt(122,80)==17,"bell, veil and opaque depth order");
    }
    static void CheckCardColors(){
        int light=0,dark=0;
        using(var log=new StreamWriter("check/third-colors.txt")){
            for(int k=42;k<=52;k++){
                var mesh=new FishRenderer(300,180,2);
                mesh.Clear();mesh.Fish(k,180,90,0,1.27,1.28,0,0,1,false,false);
                var pixels=new int[600*360];mesh.Frame().CopyPixels(pixels,2400,0);
                int trim=FishRenderer.Accent3(k),total=0,near=0,bright=0;
                foreach(int pixel in pixels){
                    int alpha=(int)((uint)pixel>>24);
                    if(alpha==0)continue;
                    int r=(pixel>>16&255)*255/alpha,g=(pixel>>8&255)*255/alpha,b=(pixel&255)*255/alpha;
                    int dr=r-(trim>>16),dg=g-(trim>>8&255),db=b-(trim&255);
                    if(dr*dr+dg*dg+db*db<28*28)near++;
                    bright+=Math.Max(r,Math.Max(g,b))+Math.Min(r,Math.Min(g,b));total++;
                }
                Assert(total>0 && near*5<=total,"accent coverage "+k);
                double l=bright/(total*5.1);
                if(l>=75)light++;
                if(l<=50)dark++;
                log.WriteLine("{0} L={1:F1} accent proxy={2:P1}",Garden.Styles[k],l,near/(double)total);
            }
            log.WriteLine("light={0} dark={1}",light,dark);
        }
        Assert(light<=6 && dark>=1,"rendered lightness distribution");
    }
    static void CheckThirdFish(){
        ThirdGallery(false);ThirdGallery(true);
        Assert(Garden.Rares.SequenceEqual(Garden.EitherPair.Concat(Garden.CrossOnly).OrderBy(k=>k)),"disjoint breeding pools");
        var g=TestPair();g.SurpriseSeed=341;g.Level=4;EquipTestHabitat(g);g.Guide=4;g.Pearls=100;
        g.Fish[0].Growth=g.Fish[1].Growth=1;
        var p=new Pool(null,g,"");
        p.Action("b2");p.Action("album");p.Action("toggleRare");
        for(int j=0;j<5;j++)p.Action("albumNext");
        p.Shot("third-locked");p.Action("look52");Assert(p.panel==6,"veil stays hidden");
        p.ClosePanel();
        foreach(int k in Garden.Rares.Where(k=>k<40))g.Seen|=1L<<k;
        int[] tiers={5,6,2,2,3,3,4,4,5,5,6,6,6};
        for(int i=0;i<13;i++){
            int tier=tiers[i];
            g.Fish[0].Generation=tier-1;
            g.Fish[1].Kind=i<2?1:0;
            if(i<2)g.BirthMisses=6;
            Assert(!g.BuyFish(i+40) && (i>=2 || !g.Discovered(i+40)),"no early unlock "+i);
            g.SelectParents(1,2);
            g.Care((g.PairTime-g.Pair)/g.PairRate(g.Fish[0],g.Fish[1])+.01);
            var baby=g.Fish.Last();
            Assert(baby.Kind>=40 && tiers[baby.Kind-40]==tier && baby.Generation==tier &&
                Garden.RequiresCross(baby.Kind)==(i<2),"third tier and parents "+i);
        }
        Assert(g.RareCount==35 && (g.NewRares>>40)==8191,"all new discoveries");
        string file=Path.GetFullPath("check/third.xml");
        int balance=g.Pearls;
        Assert(g.BuyPartner(6) && g.BuyPartner(7) && g.Pearls==balance-20 && !g.BuyPartner(6) && g.Fish.Count==15,"partners outside capacity");
        g.Save(file);g=Garden.ReadSnapshot(file);
        Assert(g.InReef(6) && g.InReef(7) && (g.NewRares>>40)==8191 && g.RecordedPair(52).Complete,"53 species and 8 companions on disk");
        p=new Pool(null,g,"");
        p.Action("b2");p.Action("album");
        Assert(p.albumPage==3,"new rare page");
        for(int i=0;i<13;i++){
            int k=i+40;
            if(k==42 || k==48)p.Action("albumNext");
            if(k==42 || k==48)p.Shot("third-album-"+k);
            p.Action("look"+k);p.Action("showMove");p.t+=1.9;
            p.Shot("move-"+k);
            Assert(p.panel==13 && p.Hit(PanelScreen(new Point(120,280)))=="showMove","replay "+k);
            p.BackKey();
        }
        Assert(g.NewRares==0 && p.albumPage==5,"last rare page read");p.ClosePanel();
        p.Action("b2");p.Action("reef");p.Action("partnerNext");
        for(int k=6;k<8;k++){
            p.Action("animal"+k);p.Action("showMove");p.t+=1.8;p.Shot("third-friend-"+k);p.BackKey();
            Assert(p.partnerPage==1 && p.panel==ReefPage,"return to partners");
        }
        p.ClosePanel();
        foreach(var f in g.Fish)f.Growth=1;
        g.Fish.Add(new Pet{Id=++g.Born,Kind=37,Generation=5,Growth=1,Name="彩虹"});
        p=new Pool(null,g,"",new Random(341));p.GreetResident(6);
        for(int j=0;j<130;j++)p.Tick(.033,false);
        Assert(p.firstCustomer!=null && p.nextCustomer!=null && p.firstCustomer!=p.nextCustomer,"shrimp queue");
        p.Shot("third-full");
        p.WaveGoodbye();
        Assert(p.ShowAge(p.school.First(s=>s.F.Look==51))>=0,"send-off");
        var nessie=p.school.Single(s=>s.F.Look==40);
        p.moveTime=p.t-.1;Assert(!p.ThirdCue(nessie,true),"moving pointer hides Nessie");
        p.moveTime=p.t-1;Assert(p.ThirdCue(nessie,true),"still pointer reveals Nessie");
        var guard=p.school.Single(s=>s.F.Look==41);
        p.g.Light=1;Assert(p.ThirdCue(guard,false),"night patrol");
        nessie.RestUntil=p.t+4;nessie.X=guard.X;nessie.Y=guard.Y;
        double x=0,y=0,speed=70;p.ThirdMotion(guard,.4,ref x,ref y,ref speed);
        Assert(speed==0 && x==guard.X && y==guard.Y,"quiet beside a sleeping fish");
        CheckCardColors();
        CheckVeil();
    }
}
