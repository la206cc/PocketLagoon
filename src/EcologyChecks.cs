using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    static void EquipTestHabitat(Garden g){
        g.Ornaments=new List<Ornament>{new Ornament{Kind=25},new Ornament{Kind=0,X=92,Y=284},new Ornament{Kind=10,X=400,Y=299}};
        g.Floats=new List<int>{0};
    }

    // Visual checks need a grown school. Simulate hourly care in a furnished
    // tank, then restore the specific scenery being exercised by the check.
    static void GrowTestSchool(Garden g,int seconds){
        var items=g.Ornaments;var toys=g.Floats;
        EquipTestHabitat(g);
        while(seconds>0){
            int dt=Math.Min(seconds,3600);
            g.Feed();g.PlayTogether();g.Advance(dt);seconds-=dt;
        }
        g.Ornaments=items;g.Floats=toys;
    }

    static byte[] WallpaperBadge(Pool p){
        var size=new Size(520,366);
        p.InvalidateVisual();p.Measure(size);p.Arrange(new Rect(size));p.UpdateLayout();
        var image=new RenderTargetBitmap(520,366,96,96,PixelFormats.Pbgra32);
        image.Render(p);
        var pixel=new byte[4];
        image.CopyPixels(new Int32Rect(467,45,1,1),pixel,4,0);
        return pixel;
    }

    static void CheckWallpaperPearls(){
        var state=TestPair();state.Pearls=0;state.Tank=0;
        var p=new Pool(null,state,""){layer=(IntPtr)1,layerW=520,layerH=366};
        var image=p.layerBitmap=new RenderTargetBitmap(520,366,96,96,PixelFormats.Pbgra32);
        var view=new SeaSurface{Owner=p};
        view.Measure(new Size(520,366));view.Arrange(new Rect(0,0,520,366));
        var area=new Int32Rect(74,47,45,16);
        var empty=new byte[45*16*4];var full=new byte[empty.Length];
        view.UpdateLayout();image.Render(view);
        image.CopyPixels(area,empty,180,0);
        var glass=p.glassLayer;
        state.Pearls=99999;
        view.InvalidateVisual();view.UpdateLayout();image.Clear();image.Render(view);
        image.CopyPixels(area,full,180,0);
        Assert(glass!=null && glass==p.glassLayer && !empty.SequenceEqual(full),"live wallpaper pearl balance");
        var edge=new byte[520*30*4];
        image.CopyPixels(new Int32Rect(0,0,520,30),edge,520*4,0);
        int partialPixels=0;
        for(int i=3;i<edge.Length;i+=4)if(edge[i]>0 && edge[i]<255)partialPixels++;
        Assert(partialPixels>100,"wallpaper retains partial alpha along curved rim");
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
        using(var file=File.Create("check/wallpaper-pearls.png"))png.Save(file);
    }
    static void CheckEcology(){
        var mixed=Garden.Start();mixed.Guide=4;
        mixed.BuyFish(0);mixed.BuyFish(1);
        mixed.BirthMisses=3;mixed.Advance(3300);
        Pet a,b;mixed.Candidates(out a,out b);
        Assert(mixed.Born==2 && mixed.Pair>0 && b!=null && a.Kind!=b.Kind,"mixed pair uses both species");
        var preview=new Pool(null,mixed,"");preview.Action("b2");preview.Action("breeding");preview.Shot("eco-mixed");
        mixed.Advance(1200);
        Assert(Garden.RequiresCross(mixed.Fish[2].Kind) && mixed.NewRares!=0,"mixed pair unlocks rare");
        var same=TestPair();same.BirthMisses=3;same.Advance(4500);
        Assert(Garden.IsRare(same.Fish[2].Kind) && !Garden.RequiresCross(same.Fish[2].Kind) && same.BirthMisses==3 && same.NewRares!=0,"same parents cannot trigger or spend pity");
        same.Fish[2].Growth=1;same.Fish[0].Love=same.Fish[1].Love=50;
        same.Candidates(out a,out b);
        Assert(a.Kind!=b.Kind,"mixed pair preferred among ready adults");

        var home=TestPair();home.Level=1;home.Advance(3600);
        Assert(home.Pair==0 && home.Born==2,"missing habitat pauses breeding");
        var ui=new Pool(null,home,"");ui.Action("b2");ui.Action("breeding");ui.Shot("eco-habitat");
        Assert(ui.Hit(PanelScreen(new Point(350,330)))=="studio","habitat action");
        home.Ornaments.Add(new Ornament{Kind=0,Stored=true});
        Assert(home.EnvironmentScore==0,"stored decor ignored");
        home.Ornaments[0].Stored=false;home.Ornaments.Add(new Ornament{Kind=3});
        Assert(home.EnvironmentScore==1,"same habitat category counts once");
        home.Advance(450);
        Assert(Math.Abs(home.Pair-495)<1e-7 && home.Born==2,"habitat speed");
        home.Advance(5);
        Assert(home.Born==3 && home.HasNews && !home.News[0].Departure && home.News[0].Reward==3,"matching originals can breed");

        var sad=TestPair();sad.Level=1;sad.Advance(5400);
        Assert(sad.MoodOf(sad.Fish[0])==Feeling.Low,"low after 90 minutes");
        sad.Advance(1800);
        Assert(sad.MoodOf(sad.Fish[0])==Feeling.Hungry,"hungry after two hours");
        sad.Advance(3600);EquipTestHabitat(sad);sad.Advance(600);
        Assert(sad.MoodOf(sad.Fish[1])==Feeling.Neglected && sad.Pair==0,"both needs pause breeding");
        var tank=new Pool(null,sad,"");tank.nextThought=0;tank.UpdateHabits();tank.t=1;tank.Shot("eco-sad");
        Assert(tank.thought=="饿了，陪陪我","negative mood bubble");
        tank.Action("b2");tank.Action("breeding");tank.Shot("eco-paused");
        sad.Feed();
        Assert(sad.MoodOf(sad.Fish[0])==Feeling.Lonely && sad.Pair==0,"feeding cannot replace companionship");
        sad.PetFish(sad.Fish[0]);
        Assert(sad.MoodOf(sad.Fish[0])==Feeling.Cheerful && sad.MoodOf(sad.Fish[1])==Feeling.Lonely,"individual moods");
        sad.PlayTogether();sad.Advance(100);
        Assert(Math.Abs(sad.Pair-160)<1e-6,"happy pair with four categories");
        tank.Shot("eco-happy");
        sad.Advance(213);
        Assert(sad.Born==3 && sad.HasNews,"care resumes paused pair");
        tank.Sync();tank.Action("list");tank.Shot("eco-unread");
        Assert(tank.Hit(PanelScreen(new Point(170,60)))=="news","news entry hit");

        var aged=TestPair();aged.Level=1;aged.Pearls=30;
        aged.BuyFish(1);aged.BuyFish(10);
        foreach(var f in aged.Fish)f.Growth=1;
        aged.Care(300000);
        Assert(aged.Sent==0 && aged.Fish[0].AdultSeconds==0,"care cannot age adults");
        aged.Advance(259199);
        Assert(aged.Sent==0,"no premature retirement");
        var p=new Pool(null,aged,"");p.Detail(aged.Fish[0]);p.Tick(1,true);
        Assert(aged.Sent==1 && aged.Adults==3 && aged.Mail.Count==1 && aged.HasNews && aged.News[0].Automatic &&
            aged.News[0].Name=="橘子" && p.panel==2 && p.school.Count==3,"automatic departure closes departed profile");
        aged.Advance(28799);Assert(aged.Sent==1 && aged.HasMail,"auto cooldown and letter");
        aged.Advance(1);aged.Advance(300000);
        Assert(aged.Adults==2 && aged.Sent==2,"protect final two");
        var manual=TestPair();manual.Advance(21600);
        Assert(manual.HasNews && manual.Send(manual.Fish[2]) && manual.News.Count==2 &&
            manual.News[0].Departure && !manual.News[0].Automatic && manual.News[0].Reward==1,"manual send recorded");
        manual.Pearls=100;manual.BuyFish(1);manual.Fish[2].Growth=1;manual.Advance(259200);
        Assert(manual.News.Count==3 && manual.News[0].Automatic,"birth and both departures");
        string path=Path.GetFullPath("check/news.xml");manual.Save(path);
        var restored=Garden.ReadSnapshot(path);
        Assert(restored.HasNews && restored.News.Count==3 && restored.NextDeparture==manual.NextDeparture &&
            restored.Fish[0].AdultSeconds==manual.Fish[0].AdultSeconds,"persist notices and age");
        var reader=new Pool(null,restored,path);
        reader.Action("b2");reader.Action("news");reader.Shot("eco-news");
        Assert(reader.Hit(PanelScreen(new Point(342,61)))=="newsRead","news read hit");
        reader.Action("newsRead");
        Assert(!restored.HasNews && !Garden.ReadSnapshot(path).HasNews && restored.HasMail,"read flag persists independently of mail");
        reader.BackKey();Assert(reader.panel==2,"return to book");

        var probe=TestPair();probe.Clean=true;
        var dock=new Pool(null,probe,"");
        dock.layer=(IntPtr)1;dock.layerW=520;dock.layerH=366;
        dock.layerBitmap=new RenderTargetBitmap(520,366,96,96,PixelFormats.Pbgra32);
        var before=WallpaperBadge(dock);var glass=dock.glassLayer;
        probe.Advance(3600);
        var unread=WallpaperBadge(dock);
        probe.News[0].Read=true;
        probe.NewRares=1<<Garden.Common;
        Assert(unread.SequenceEqual(WallpaperBadge(dock)),"wallpaper keeps discovery badge after news read");
        probe.NewRares=0;
        probe.Mail.Add(new Letter{Due=probe.Clock});
        Assert(unread.SequenceEqual(WallpaperBadge(dock)),"wallpaper includes delivered letters");
        probe.Mail[0].Read=true;
        var clear=WallpaperBadge(dock);
        dock.layer=IntPtr.Zero;
        Assert(glass!=null && glass==dock.glassLayer && unread[2]>unread[1] &&
            !before.SequenceEqual(unread) && !clear.SequenceEqual(unread),"wallpaper badge updates over cached glass");

        var old=TestPair();old.FamilyVersion=2;old.Clock=900000;old.Stash=22.5;old.Pair=100;old.Save(path);
        var migrated=Garden.ReadSnapshot(path);
        Assert(migrated.FamilyVersion==3 && migrated.Stash==150 && migrated.Pair==100 &&
            migrated.MoodOf(migrated.Fish[0])==Feeling.Calm && migrated.Fish[0].AdultSeconds==0,"v2 balances and welcome grace");
        migrated.Save(path);Assert(Garden.ReadSnapshot(path).Stash==150,"one time migration");
        var coins=Garden.Start();coins.Advance(299.99);Assert(coins.Pearls==6,"not early");
        coins.Advance(.01);Assert(coins.Pearls==7 && coins.Stash<1e-6,"five minute income");
        coins.Pearls=99998;Assert(coins.Credit(4)==1 && coins.Credit(2)==0 && coins.Pearls==99999,"uniform balance cap");
        Assert(Garden.FishPrices.Sum()==152 && Garden.Prices.Sum()==406 && Garden.PartnerPrices.Sum()==64 &&
            Garden.ToyPrices.Sum()==42 && Garden.SeaPrices.Sum()==62 && Garden.FramePrices.Sum()==51 &&
            Garden.LightPrices.Sum()==45 && DecorItem.All.Sum(d=>d.Price)==392,"catalogue totals");
        var daily=TestPair();var player=new Pool(null,daily,"");
        for(int i=0;i<5;i++){
            daily.Feed();daily.PetFish(daily.Fish[0]);daily.Advance(40);
        }
        daily.Wish(1);daily.Wish(2);
        for(int i=0;i<4;i++){player.StartGame(0);player.score=18;player.Finish();}
        Assert(daily.Pearls==35 && daily.Stars==12 && daily.GamePrizesToday==3,"29 care pearls and 12 stars daily");
    }
}
