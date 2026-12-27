using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    static void CheckTurns(){
        var view=new DrawingVisual();
        const int W=204,Ht=168;
        var f=new FishRenderer(W,Ht,2);
        int[] buffer=new int[W*Ht*4];
        using(var dc=view.RenderOpen()){
            dc.DrawRectangle(new SolidColorBrush(Col("#72CAED")),null,new Rect(0,0,W*5,Ht*6));
            for(int i=0;i<6;i++)for(int j=0;j<5;j++){
                double yaw=j==0?0:j==1?1.57:j==2?3.14:j==3?-1.57:facings[i];
                f.Clear();f.Animal(i,W/2,Ht/2,0,2.06,yaw,j==4?-.65:(i==1?-.3:0),0,j*1.1,0);
                var frame=f.Frame();
                frame.CopyPixels(buffer,W*8,0);
                Assert(buffer.Count(p=>p!=0)>2250,"model orbit "+i+" / "+j);
                if(i==0)Assert(buffer.Count(p=>p!=0 && (uint)p<0xff000000u)>1400,"translucent jelly");
                dc.DrawImage(frame.Clone(),new Rect(j*W,i*Ht,W,Ht));
            }
        }
        var proof=new RenderTargetBitmap(5*W,6*Ht,96,96,PixelFormats.Pbgra32);
        proof.Render(view);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(proof));
        using(var file=File.Create("check/companion-angles.png"))png.Save(file);
    }
    static void CheckHabits(){
        CheckTurns();
        var gallery=new DrawingVisual();
        using(var dc=gallery.RenderOpen()){
            var cards=new Pool(null,Garden.Start(),"");cards.d=dc;
            cards.R(0,0,1080,560,26,"#EDFEFF/#B1E4F6");
            for(int i=0;i<6;i++){
                double x=i%3*360+180,y=i/3*280+138;
                cards.R(x-172,y-130,344,265,24,i<3?"#AAFAFB/#69BFF6":"#AAF1FA/#70C7F4",white,2);
                cards.E(x,y+98,110,15,"~#473979AE/#003979AE");
                var f=new FishRenderer(338,260,2);
                f.Clear();
                f.Animal(i,169,132,0,i==2?3.6:i==5?3.85:3.58,facings[i],
                    i==1?-.39:i==5?-.24:-.09,i==5?.16:0,i==1?.24:i==5?-.67:1.04,0);
                dc.DrawImage(f.Frame(),new Rect(x-169,y-128,338,260));
            }
        }
        var proof=new RenderTargetBitmap(1080,560,96,96,PixelFormats.Pbgra32);
        proof.Render(gallery);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(proof));
        using(var file=File.Create("check/companions.png"))png.Save(file);
        var g=TestPair();var path=Path.GetFullPath("check/habits.xml");
        var p=new Pool(null,g,path);
        Assert(g.ToyLimit==1 && g.Floats.Count==0 && g.OwnedToys==0,"empty toy shelf");
        p.Action("studio");p.Action("toys");p.Shot("toys");
        Assert(p.panel==ToyPage && p.path.Count==1 && p.path[0]==Studio,"toy shop lives in decor");
        p.Action("float5");p.Action("toyBuy");Assert(g.Pearls==6 && !g.OwnToy(5),"toy cost");
        p.Action("float1");p.BackKey();Assert(g.Pearls==6 && p.panel==ToyPage,"cancel toy");
        p.Action("float0");p.Action("toyBuy");p.Action("toyBuy");
        Assert(g.Pearls==4 && g.Floats.Single()==0 && !g.LaunchToy(1,true),"toy limit");
        p.Action("float0");p.Action("float0");Assert(g.Pearls==4 && g.Floats.Single()==0,"toy storage");
        for(int i=1;i<5;i++){g.Level=i;Assert(g.ToyLimit==(i<3?2:3),"level toy limit");}
        g.Pearls=80;
        p.Action("float2");p.Action("toyBuy");p.Action("float3");p.Action("toyBuy");
        var restore=Garden.ReadSnapshot(path);
        Assert(restore.Floats.SequenceEqual(new[]{0,2,3}) && restore.Pearls==66 && !restore.LaunchToy(4,true),"persist toys");
        p.ClosePanel();p.Shot("toys-live");
        Assert(p.Hit(new Point(302,32))=="settings" && p.Hit(new Point(176,338))=="games" &&
            p.Hit(new Point(232,338))=="b2" && p.Hit(new Point(288,338))=="memory" &&
            p.Hit(new Point(344,338))=="studio","tool rail");
        for(int i=0;i<3;i++){
            int k=g.Floats[i];string id=p.Hit(p.FloatAt(i));Assert(id=="splash"+k,"float hit");
            p.Action(id);Assert(p.playingUntil[k]>0,"float reaction");
        }
        p.t=.23;p.Shot("toys-play");
        p.t=3;p.fx.Clear();p.layer=(IntPtr)1;g.Clean=true;p.Shot("wallpaper-mode");p.layer=IntPtr.Zero;
        g.Residents=g.OwnedResidents=2;
        p.shellStart=p.start=p.ReefPosition(1);p.DragShell(new Point(362,219));p.SettleReef();p.Save();
        var saved=new Pool(null,Garden.ReadSnapshot(path),"");
        Assert(saved.ReefPosition(1)==new Point(362,219),"shell drag reload");
        saved.Action("reef");saved.Action("join1");saved.Action("join1");saved.ClosePanel();
        Assert(saved.ReefPosition(1)==new Point(362,219),"shell location on rejoin");
        for(int i=0;i<4;i++){g.Tank=i;g.PlaceShell(-100,900);Assert(Geo(tanks[i]).FillContains(p.ReefPosition(1)),"shell clamp");}
        var small=TestPair();small.BuyFish(0);small.Clean=true;
        for(int i=0;i<3;i++){small.Fish[i].Growth=i*.5;small.Fish[i].Costume=0;}
        var stages=new Pool(null,small,"");
        for(int i=0;i<3;i++){
            var s=stages.school[i];s.X=100+i*139;s.Y=186;s.Depth=0;s.Turn=1.3;s.Phase=1;
        }
        stages.Shot("growth");
        Assert(stages.school[2].Size>2.9*stages.school[0].Size && stages.school[1].Size>1.5*stages.school[0].Size,"growth scale");
        stages.nextThought=0;stages.UpdateHabits();stages.t=1;stages.Shot("thought");
        Assert(stages.thinking!=null && stages.nextThought>=125,"rare thought");stages.t=3;stages.UpdateHabits();
        Assert(stages.thinking==null,"short thought");
        var duo=TestPair();var help=new Pool(null,duo,"");
        duo.BonusAt=0;duo.PearlPlaced=true;duo.PearlX=451;duo.PearlY=276;
        help.Tick(13,false);Assert(duo.PearlPlaced && help.collector==null,"young fish wait");
        duo.Fish[0].Growth=1;duo.BonusAt=duo.Clock;
        help.Tick(11,false);Assert(duo.PearlPlaced && help.collector==null,"manual collection window");
        help.Tick(1.1,false);Assert(help.collector==help.school[0],"adult volunteers");
        for(int j=0;j<250 && duo.PearlPlaced;j++)help.Tick(.05,false);
        Assert(!duo.PearlPlaced && duo.Pearls==9 && help.collector==null,"adult fetch");
        help.Action("gift");Assert(duo.Pearls==9,"only one collection");
        duo.BonusAt=duo.Clock-13;duo.PearlPlaced=true;duo.PearlX=90;duo.PearlY=125;
        help.Tick(.03,false);Assert(help.collector!=null,"approaching pearl");
        help.Action("gift");help.Tick(.05,false);
        Assert(duo.Pearls==12 && help.collector==null,"manual collection during fetch");
        var tank=TestPair();tank.Level=4;tank.Pearls=80;
        var view=new Pool(null,tank,"");view.Action("studio");view.Action("toys");
        for(int k=0;k<6;k++){
            view.Action("float"+k);view.Action("toyBuy");view.ClosePanel();
            view.Action("splash"+k);Assert(view.playingUntil[k]>view.t,"toy animation "+k);
            view.Action("studio");view.Action("toys");view.Action("float"+k);
        }
        Assert(tank.OwnedToys==63 && tank.Pearls==38 && tank.Floats.Count==0,"all toys once");
    }
}
