using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    static void SecondGallery(){
        var canvas=new DrawingVisual();
        var cards=new Pool(null,Garden.Start(),"");
        using(var dc=canvas.RenderOpen()){
            cards.d=dc;
            cards.R(0,0,1248,628,25,"#E4FAF5/#BDDEFA");
            for(int i=0;i<8;i++){
                int k=32+i;
                double x=165+i%4*306,y=134+i/4*304;
                cards.R(x-146,y-116,292,288,22,"#F7FFFD/#E0F6FF",white,2);
                cards.E(x,y+78,101,12,"~#394497B7/#004497B7");
                var mesh=new FishRenderer(288,222,2);
                mesh.Clear();
                mesh.Fish(k,156,112,0,1.84,k==32?.58:k==39?.39:1,-.04,.04,1.3,false,false,.66,0,0,k==37?1:0);
                dc.DrawImage(mesh.Frame(),new Rect(x-144,y-111,288,222));
                cards.Txt(Garden.Styles[k],x,y+109,23,ink);
                cards.Txt("「"+(k==37?secondIdle[5]:voices[k])+"」",x,y+144,17,sub,false);
            }
        }
        var frame=new RenderTargetBitmap(1248,628,96,96,PixelFormats.Pbgra32);
        frame.Render(canvas);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(frame));
        using(var stream=File.Create("check/second-gallery.png"))enc.Save(stream);
    }
    static void CheckSecondFish(){
        SecondGallery();
        var full=Garden.Start();full.Guide=4;full.Level=4;
        for(int i=0;i<16;i++){
            int look=i<8?32+i:24+i-8;
            full.Fish.Add(new Pet{Kind=look,Name=Garden.Styles[look],Id=++full.Born,Generation=Garden.MinimumGeneration(look),Growth=1});
        }
        var tank=new Pool(null,full,"");
        tank.Action("b2");tank.Action("album");tank.Action("toggleRare");
        tank.Action("albumNext");tank.Action("albumNext");tank.Shot("second-locked");
        tank.ClosePanel();
        for(int i=0;i<130;i++)tank.Tick(.033,false);
        tank.Shot("second-full");
        Assert(tank.school.Count==16 && tank.school.All(s=>s.Scale>0 && s.Scale<.6),"small school at maximum capacity");
        Assert(Garden.Rares.Length==35 && Garden.CrossOnly.Length==12 && Garden.EitherPair.Length==23,"second collection sizes");
        var g=TestPair();g.Level=4;EquipTestHabitat(g);
        foreach(int k in Garden.Rares.Where(k=>k>=40))g.Seen|=1L<<k;
        g.SurpriseSeed=177;g.Pearls=999;g.Stars=999;
        g.Fish[0].Growth=g.Fish[1].Growth=1;
        for(int j=0;j<8;j++){
            g.Fish[0].Generation=j>=3 && j<6?4:3;
            if(j>=6){
                g.Fish[1].Kind=1;
                foreach(int k in Garden.CrossOnly.Take(8))g.Seen|=1L<<k;
                g.BirthMisses=6;
            }
            g.SelectParents(1,2);
            g.Care((g.PairTime-g.Pair)/g.PairRate(g.Fish[0],g.Fish[1])+.01);
            var child=g.Fish.Last();
            Assert(child.Kind>=32 && Garden.MinimumGeneration(child.Kind)==child.Generation &&
                Garden.RequiresCross(child.Kind)==(j>=6) && !g.BuyFish(child.Kind),"fourth and fifth generation "+j);
        }
        Assert((g.NewRares>>32)==255 && (g.Seen&1)==1 && !g.Discovered(2),"no bit collisions");
        int balance=g.Pearls;
        var p=new Pool(null,g,"");
        p.Action("b2");p.Action("album");p.Shot("second-album");
        Assert(p.albumPage==2 && g.NewRares==(15L<<36),"first page of new fish");
        p.Action("albumNext");p.Shot("second-rare");
        Assert(g.NewRares==0,"all new fish read");
        for(int k=32;k<=39;k++){
            p.Action("look"+k);p.Action("showMove");p.t+=k==32?2.6:k==33?1.8:k==38?2.65:2.1;
            p.Shot("move-"+k);
            Assert(p.Hit(PanelScreen(new Point(120,280)))=="showMove","action button above orbit");
            p.BackKey();
        }
        Assert(g.Pearls==balance && !g.Fish.Any(f=>f.FlowerDay!=0 || f.TearGift),"preview is cosmetic");
        p.ClosePanel();
        var flower=p.school.Single(s=>s.F.Kind==33);
        var singer=p.school.Single(s=>s.F.Kind==38);
        var rainbow=p.school.Single(s=>s.F.Kind==37);
        for(int n=0;n<30;n++)p.Tick(.04,false);
        Assert(flower.F.FlowerDay==g.Today && p.ShowAge(flower)>=0,"daily flower");
        p.touched=singer;p.Action("fish");
        Assert(singer.F.TearGift && p.ShowAge(singer)>=0 && g.Pearls<=balance+1,"tear memory without currency");
        g.Clock+=Garden.HungryAfter+1;
        for(int n=0;n<80;n++)p.Tick(.04,false);
        Assert(rainbow.Expression<-.95 && p.FishLine(rainbow.F,"饿啦")=="饿啦","silver rainbow and care priority");
        g.Feed();g.PlayTogether();
        for(int n=0;n<80;n++)p.Tick(.04,false);
        Assert(rainbow.Expression>.95 && p.ShowAge(flower)<0,"bright rainbow and no flower repeat");
        string file=Path.GetFullPath("check/second.xml");g.Save(file);
        var loaded=Garden.ReadSnapshot(file);
        Assert(loaded.Fish.Any(f=>f.TearGift && f.Kind==38) && loaded.Fish.Any(f=>f.Kind==33 && f.FlowerDay==g.Today)
            && ((loaded.Seen>>32)&255)==255 && loaded.RecordedPair(39).Complete,"second fish save");
        var resumed=new Pool(null,loaded,"");
        for(int i=0;i<70;i++)resumed.Tick(.04,false);
        Assert(resumed.school.First(s=>s.F.Kind==33).ShowUntil==0,"daily flower persists across session");
        var monk=resumed.school.First(s=>s.F.Kind==39);
        loaded.Light=3;
        for(int i=0;i<25;i++)resumed.Tick(.04,false);
        Assert(monk.Expression<-.9,"night fins tucked");
        resumed.PetShow(monk);
        Assert(resumed.ShowAge(monk)>=0 && loaded.Light==3,"local glow only");
        loaded.IgnorePointer=true;
        var kiss=resumed.school.First(s=>s.F.Kind==32);
        resumed.PetShow(kiss);
        for(int i=0;i<65;i++)resumed.Tick(.04,false);
        Assert(kiss.Marked,"tap works without pointer sensing");
    }
}
