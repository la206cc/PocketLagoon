using System;
using System.IO;
using System.Linq;
using System.Windows;

public partial class Pool {
    static void CheckBreeding(){
        var g=Garden.Start();
        Assert(!g.Play() && !g.PetFish(null) && g.Pearls==6,"empty tank has no pet rewards");
        Assert(g.BuyFish(0) && g.BuyFish(0) && !g.BuyFish(18),"buy starters only");
        Assert(Math.Abs(g.Fish[0].Remaining-2900)<1e-8,"first fish 2900s");
        Assert(g.Next().Contains("51 分 40 秒"),"second fish countdown");
        Assert(g.PairTime==500 && Garden.Duration(3600)=="1 小时","opening timer and hour display");
        g.Advance(540);
        Assert(g.Adults==0 && g.Born==2 && g.Pearls==3,"nine minutes no longer produces a baby");
        g.Advance(2360);
        Assert(g.Adults==1 && g.Pair==0,"one adult cannot breed");
        g.Advance(200);
        Assert(g.Adults==2 && g.Pair<1e-7,"two adults start at 3100s");
        g.Advance(499.99);
        Assert(g.Born==2,"no premature birth");
        g.Advance(.01);
        Assert(g.Born==3 && g.Pearls==17 && g.Fish[2].Generation==2 && g.Fish[2].Growth<1e-8,"3600s birth and 12 passive pearls");
        Assert(g.Fish[2].ParentA=="泡泡" && g.Fish[2].ParentB=="橘子","tie resolved by descending ID");

        var boost=TestPair();boost.Advance(3097);boost.Feed();
        Assert(boost.Clock==3097 && Math.Abs(boost.Pair-6)<1e-7,"carry feed across maturity");
        boost.Advance(410);boost.PetFish(boost.Fish[0]);
        Assert(boost.Born==3 && Math.Abs(boost.Fish[2].Remaining-(18000-4.0/3))<1e-6,"carry pet across birth");
        int cash=boost.Pearls;
        Assert(!boost.PetFish(boost.Fish[0]) && boost.LastPlayPearls==0 && boost.Pearls==cash && boost.Fish[0].Love==5,"cooldown only adds one love");
        boost.Advance(40);boost.PlayPearlsToday=5;
        var reward=new Pool(null,boost,"");
        reward.touched=reward.school[0];reward.Action("fish");
        Assert(!reward.toast.Contains("珍珠") && boost.LastPlayPearls==0 && boost.Pearls==cash,"daily cap has no false pearl toast");

        var full=TestPair();full.Advance(3125);
        Assert(full.BuyFish(0) && full.Full && full.PairTime==1200,"third purchase changes target");
        full.Advance(10000);
        Assert(full.Adults==3 && Math.Abs(full.Pair-25)<1e-6,"full tank freezes seconds but not maturation");
        Assert(full.Upgrade(),"upgrade to resume");
        full.Fish[1].Love=2;full.Fish[2].Love=2;
        full.Ornaments.Add(new Ornament{Kind=25});
        full.Feed();full.PlayTogether();
        full.Advance(890);
        Assert(full.Born==3 && full.Pair>1180,"cared for pair resumed");
        full.Pair=1199;
        full.PetFish(full.Fish[0]);
        var baby=full.Fish.Last();
        Assert(baby.ParentA=="橘子" && baby.ParentB=="莓莓" && full.Fish[1].Children==0,"pet affection applied before selection");
        full.Fish[0].Name="改名了";
        Assert(full.Send(full.Fish[2]) && baby.ParentB=="莓莓" && !full.CanSend(full.Fish[0]),"departure leaves history and two adults");
        string file=Path.GetFullPath("check/family.xml");full.Save(file);
        var saved=Garden.ReadSnapshot(file);
        Assert(saved.FamilyVersion==3 && saved.Fish[0].Children==1 && saved.Fish.Last().ParentA=="橘子" && saved.Fish.Last().ParentB=="莓莓","family save roundtrip");
        string legacy=Path.GetFullPath("check/family-old.xml");
        File.WriteAllLines(legacy,File.ReadAllLines(file).Where(line=>!line.Contains("<Parent") && !line.Contains("<Children>") && !line.Contains("<FamilyVersion>")));
        var old=Garden.ReadSnapshot(legacy);
        Assert(old!=null && old.FamilyVersion==3 && old.Fish.Last().ParentA==null && old.Fish[0].Children==0,"missing fields keep ancestry unknown");
        var single=TestPair();var split=TestPair();
        single.SurpriseSeed=split.SurpriseSeed=87;
        single.Level=split.Level=4;
        EquipTestHabitat(single);EquipTestHabitat(split);
        single.Advance(28800);
        Assert(single.Born==6 && single.Pearls==114 && Math.Abs(single.Pair-220)<1e-6,"8h offline equivalent with 16 slots");
        for(int i=0;i<115200;i++)split.Advance(.25);
        Assert(single.Born==split.Born && single.Pearls==split.Pearls && single.SurpriseSeed==split.SurpriseSeed &&
            Math.Abs(single.Pair-split.Pair)<1e-6 && single.Fish.Zip(split.Fish,(a,b)=>a.Kind==b.Kind &&
            a.ParentA==b.ParentA && a.ParentB==b.ParentB && a.Children==b.Children && Math.Abs(a.Growth-b.Growth)<1e-7).All(ok=>ok),"large step matches quarter-second steps");

        var late=TestPair();late.Level=1;late.BuyFish(0);
        late.Fish[0].Growth=1;late.Fish[1].Growth=.8;late.Fish[2].Growth=.9;
        Pet a1,a2;late.Candidates(out a1,out a2);
        Assert(a2==late.Fish[1],"time to adult beats growth percent");
        late.Ornaments.Add(new Ornament{Kind=25});late.Fish[2].Love=20;late.Advance(2200);
        Assert(late.Born==4 && late.Fish.Last().ParentA==late.Fish[2].Name,"newly mature adult can enter pair");
        var pity=TestPair(1);pity.BirthMisses=3;
        Assert(pity.BirthLimit==4,"first hidden limit");
        pity.Advance(3600);
        Assert(Garden.RequiresCross(pity.Fish.Last().Kind) && pity.BirthLimit==7 && pity.BirthMisses==0,"birth pity and reset");
        var earlier=TestPair();earlier.FamilyVersion=1;
        earlier.Fish[0].Growth=earlier.Fish[1].Growth=1;
        earlier.Pair=37.5;earlier.Save(legacy);
        var migrated=Garden.ReadSnapshot(legacy);
        Assert(migrated.FamilyVersion==3 && migrated.Pair==250 && migrated.PairTime==500,"migrate halfway through first pair");
        migrated.Save(legacy);migrated=Garden.ReadSnapshot(legacy);
        Assert(migrated.Pair==250,"do not multiply breeding time on reload");
        migrated.Advance(249);Assert(!migrated.Full,"legacy timer not premature");
        migrated.Advance(1);Assert(migrated.Full,"legacy timer finishes at preserved fraction");
        migrated.Born=24;
        Assert(migrated.PairTime==6000 && Garden.GrowTime(new Pet{Id=24,Generation=8})==24000,"late game time caps");
        var away=TestPair();away.Level=4;away.Save(legacy);
        File.WriteAllText(legacy,File.ReadAllText(legacy).Replace("<Saved>"+away.Saved+"</Saved>","<Saved>"+DateTime.UtcNow.AddHours(-10).Ticks+"</Saved>"));
        string note;
        var loaded=Garden.Load(legacy,out note);
        Assert(loaded.Clock==28800 && loaded.Born==2 && loaded.Pearls==102,"normal load caps a ten hour absence at eight");
        CheckBreedingPanels();
    }

    static void CheckBreedingPanels(){
        var g=Garden.Start();g.Guide=4;
        var p=new Pool(null,g,"");
        p.Action("b2");p.Action("breeding");p.Shot("breed-empty");
        Assert(p.Hit(PanelScreen(new Point(320,330)))=="shop","empty breeding panel to shop");
        p.Action("shop");p.Action("buyFish0");p.Action("payOffer");p.Action("buyFish0");p.Action("payOffer");
        p.Action("buyFish0");p.Shot("breed-last-slot");p.BackKey();p.BackKey();
        Assert(p.panel==BreedingPage,"shop returns to breeding panel");
        g.Fish[0].Name="小小的月亮鱼";g.Fish[1].Name="一条红色锦鲤";
        p.Shot("breed-growing");
        Assert(p.Hit(PanelScreen(new Point(320,330)))!="b0","no separate feed button");
        p.Action("b0");p.Shot("breed-fed");
        Assert(g.FeedAt==40 && p.Hit(PanelScreen(new Point(320,330)))!="b0","space shortcut cooldown");
        g.Advance(3555);p.Sync();
        int seed=g.SurpriseSeed;
        p.Shot("breed-ready");
        Assert(seed==g.SurpriseSeed && p.Hit(PanelScreen(new Point(150,196)))=="parent2","view does not draw random numbers");
        p.Action("parent2");Assert(p.panel==4 && p.selected==g.Fish[1],"candidate card opens profile");
        p.BackKey();Assert(p.panel==BreedingPage,"profile back to breeding");
        p.Action("shop");p.Action("buyFish0");g.Advance(37);p.Sync();p.Shot("breed-sold-out");
        int balance=g.Pearls;p.Action("payOffer");
        Assert(g.Full && g.Pearls==balance && g.Fish.Count==3,"birth during purchase never charges");
        p.BackKey();p.BackKey();p.Shot("breed-full");
        Assert(p.Hit(PanelScreen(new Point(320,330)))=="studio","full panel points to decor");
        p.Action("list");p.Action("row2");p.Shot("breed-child");
        p.BackKey();p.Action("breeding");p.Action("studio");p.Action("decor");
        p.Shot("decor-upgrade");p.Action("openUpgrade");p.Action("upgrade");
        Assert(g.Level==1 && p.panel==0,"upgrade route");
        GrowTestSchool(g,7200);p.Sync();p.Action("b2");p.Action("next");p.Shot("breed-pages");
        Assert(p.Hit(PanelScreen(new Point(288,329)))=="breeding","paged book entry");
        p.Action("breeding");p.BackKey();
        Assert(p.page==1 && p.panel==2,"keep book page");
        g.Level=4;GrowTestSchool(g,MatureSchoolSeconds);p.Sync();p.Action("breeding");p.Shot("breed-max");
        Assert(g.Full && p.Hit(PanelScreen(new Point(320,330)))=="list","maximum tank suggests travel instead of upgrade");
    }
}
