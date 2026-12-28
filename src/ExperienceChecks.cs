using System;
using System.IO;
using System.Linq;
using System.Windows;

public partial class Pool {
    static void CheckGuide(){
        var g=Garden.Start();var p=new Pool(null,g,"");
        p.guideTestMode=true;
        Assert(p.ShouldShowGuideAtStart() && p.GuideStep==0,"guide starts on an empty tank");
        p.Shot("guide-start");
        Assert(p.Hit(new Point(374,281))=="guideMain","guide primary button");
        p.Action("guideMain");Assert(p.panel==FishShop,"guide opens shop");
        p.Action("buyFish0");p.Action("payOffer");p.BackKey();
        Assert(g.Fish.Count==1 && p.panel==0 && p.GuideStep==1,"guide advances after first fish");
        p.Shot("guide-feed");
        p.Action("guideMain");Assert(g.FeedAt>0 && p.GuideStep==2,"guide feeds once");
        p.Shot("guide-pet");
        p.Action("guideMain");Assert(g.PlayAt>0 && p.GuideStep==3,"guide pets once");
        p.Shot("guide-game");
        p.Action("guideMain");Assert(p.panel==9,"guide opens arcade");
        p.StartGame(0);p.score=6;p.Finish();p.ClosePanel();
        Assert(g.Games==1 && g.Stars==4 && p.GuideStep==4,"guide completes after a game and daily wish");
        p.Shot("guide-done");
        Assert(p.Hit(new Point(374,281))=="guideDesktop","guide desktop button");
        p.Action("guideStay");Assert(g.Guide==4 && !p.GuideActive,"guide can be dismissed");

        var skipped=Garden.Start();var q=new Pool(null,skipped,"");q.guideTestMode=true;
        q.Action("guideSkip");Assert(skipped.Guide==4,"guide skip");
        var legacy=Path.GetFullPath("check/guide-legacy.xml");
        g.Guide=0;g.Save(legacy);
        File.WriteAllText(legacy,File.ReadAllText(legacy).Replace("<GuideVersion>1</GuideVersion>",""));
        Assert(Garden.ReadSnapshot(legacy).Guide==4,"existing saves skip the guide");
    }
    static void CheckMemories(){
        var empty=Garden.Start();empty.Guide=4;
        var p=new Pool(null,empty,"");
        p.Action("memory");Assert(p.panel==MemoryPage,"memory section opens");
        p.Shot("memory-empty");
        p.Action("memoryTab1");p.Shot("memory-letters-empty");
        p.BackKey();Assert(p.panel==0,"memory returns home");

        var g=Garden.Start();g.Guide=4;g.BuyFish(0);g.BuyFish(1);g.Pearls=6;
        g.Fish[0].Growth=1;g.Fish[0].Love=9;g.Fish[1].Love=4;
        g.Mail.Add(new Letter{Name=g.Fish[0].Name,Kind=g.Fish[0].Look,Place=2,Due=g.Clock-10,Read=false});
        g.Mail.Add(new Letter{Name=g.Fish[1].Name,Kind=g.Fish[1].Look,Place=0,Due=g.Clock+600,Read=false});
        p=new Pool(null,g,"");
        p.Action("memory");Assert(p.panel==MemoryPage,"memory opens with fish");
        p.Shot("memory-relations");
        Assert(p.Hit(PanelScreen(new Point(128,117)))=="memoryFish0","memory fish row hit");
        p.Action("memoryFish1");Assert(p.memoryFish==g.Fish[1],"memory selects fish");
        p.Shot("memory-relations-2");
        p.Action("memoryProfile");Assert(p.panel==4 && p.selected==g.Fish[1],"memory opens profile");
        p.BackKey();Assert(p.panel==MemoryPage && p.memoryFish==g.Fish[1],"memory keeps selection after profile");
        p.Action("memoryFish1");p.Action("memoryFishNext");
        p.Action("memoryTab1");p.Shot("memory-letters");
        p.Action("memoryMail0");Assert(p.memoryLetter==0 && g.Mail[0].Read,"memory opens arrived letter");
        p.Shot("memory-letter");
        p.Action("memoryMailBack");Assert(p.memoryLetter==-1,"memory back to letters");
        p.Action("memoryMail1");Assert(p.memoryLetter==1 && !g.Mail[1].Read,"in-transit letter stays unread");
        p.Shot("memory-letter-transit");
        p.Action("memoryMailBack");p.Action("memoryMailNext");
        Assert(p.memoryMailPage==0,"single letter page stays put");
        p.Action("memoryTab0");Assert(p.memoryTab==0 && p.memoryLetter==-1,"memory tabs reset detail");
        p.BackKey();Assert(p.panel==0,"memory closes");
    }
    static void CheckScale(){
        var g=TestPair();g.Level=4;g.Pearls=500;
        var sand=new Ornament{Kind=25,X=260,Y=300};
        var rock=new Ornament{Kind=10,X=260,Y=220,Size=1};
        Assert(g.PlaceDecor(sand) && g.PlaceDecor(rock) && g.OwnedToys==0,"scale fixtures");
        g.OwnedToys=1;g.Floats.Add(0);
        var p=new Pool(null,g,"");
        Assert(Math.Abs(p.ContentScale-Garden.MaxTankContentScale)<1e-9,"max tank content scale");
        double expect=(.36+.72*Math.Pow(g.Fish[0].Growth,1.42))*Math.Max(.54,Math.Min(1,Math.Sqrt(3.55/g.Capacity)))*Garden.MaxTankContentScale;
        Assert(Math.Abs(p.Size(g.Fish[0])-expect)<1e-9,"fish at 70 percent");
        Assert(Math.Abs(ItemFrame(rock,g.ContentScale).Width-ItemFrame(rock,1).Width*Garden.MaxTankContentScale)<1e-9,"decor at 70 percent");
        Assert(Math.Abs(ItemBox(sand,g.ContentScale).Bottom-361)<.01,"sand stays on the floor");
        Assert(p.Hit(p.FloatAt(0))=="splash0","toy remains clickable after scaling");
        GrowTestSchool(g,MatureSchoolSeconds);p.Sync();p.SettleReef();p.Shot("full-scaled-70");
        Assert(g.Full && g.Fish.Count==16,"full tank at 70 percent");

        var s=Garden.Start();s.Level=3;s.Guide=4;
        var sandOnly=new Ornament{Kind=25};sandOnly.Move(260,300,0,1);s.Ornaments.Add(sandOnly);
        double before=ItemBox(sandOnly,1).Bottom;
        s.Level=4;s.RefitDecor();
        Assert(Math.Abs(ItemBox(sandOnly,s.ContentScale).Bottom-before)<.01,"upgrade refits floor anchoring");
    }
    static void CheckPacing(){
        var g=Garden.Start();g.Guide=4;Assert(g.BuyFish(0) && g.BuyFish(1),"pacing pair");g.Pearls=6;
        Assert(g.Feed() && g.LastFeedPearls==2 && g.Pearls==8,"first feed still rewards");
        Assert(!g.Feed(),"feed cooldown");
        for(int i=0;i<3;i++){g.Advance(Garden.FeedCooldown+.01);g.Feed();}
        Assert(g.FeedPearlsToday==3 && g.LastFeedPearls==0 && g.FeedAt>g.Clock,"only three feed rewards a day");
        var h=Garden.Start();h.Guide=4;Assert(h.BuyFish(0) && h.BuyFish(1),"pet pacing pair");h.Pearls=6;
        Assert(h.Play() && h.LastPlayPearls==1 && h.Pearls==7,"first pet still rewards");
        Assert(!h.Play(),"pet cooldown");
        for(int i=0;i<5;i++){h.Advance(Garden.PlayCooldown+.01);h.Play();}
        Assert(h.PlayPearlsToday==5 && h.LastPlayPearls==0 && h.PlayAt>h.Clock,"only five pet rewards a day");
    }
    static void CheckSwimSpread(){
        var g=TestPair();g.Level=4;GrowTestSchool(g,MatureSchoolSeconds);
        Assert(g.Full && g.Fish.Count==16,"spread tank fixture");
        g.BonusAt=g.Clock+100000;
        var p=new Pool(null,g,"");
        double nnSum=0,zoneSum=0,centerSum=0;int samples=0;
        for(int step=0;step<1700;step++){
            p.Tick(.05,false);
            if(step<350 || step%80!=0)continue;
            int zones=0;int[] zoneCounts=new int[8];double nearestSum=0;int center=0;
            foreach(var s in p.school){
                double nearest=double.MaxValue;
                foreach(var o in p.school)if(o!=s){
                    double d=Math.Sqrt((s.X-o.X)*(s.X-o.X)+(s.Y-o.Y)*(s.Y-o.Y));
                    if(d<nearest)nearest=d;
                }
                nearestSum+=nearest;
                int zx=(int)Clamp((s.X-68)/96.0,0,3),zy=s.Y<196?0:1;
                zoneCounts[zy*4+zx]++;
                if(s.X>190 && s.X<330 && s.Y>150 && s.Y<242)center++;
            }
            for(int z=0;z<8;z++)if(zoneCounts[z]>0)zones++;
            nnSum+=nearestSum/p.school.Count;zoneSum+=zones;centerSum+=(double)center/p.school.Count;samples++;
        }
        string report="nearest="+(nnSum/samples).ToString("F1")+" zones="+(zoneSum/samples).ToString("F2")+" center="+(centerSum/samples).ToString("F3");
        File.WriteAllText(Path.GetFullPath("check/spread.txt"),report);
        Assert(nnSum/samples>34,"fish keep more personal space: "+report);
        Assert(zoneSum/samples>=6,"fish explore the whole tank: "+report);
        Assert(centerSum/samples<.45,"fish do not stay in the centre: "+report);
        p.Shot("spread-16");
    }
    static void CheckFeeding(){
        var g=TestPair();g.Level=4;GrowTestSchool(g,MatureSchoolSeconds);g.BonusAt=g.Clock+100000;
        var p=new Pool(null,g,"");
        p.Action("b0");
        for(int i=0;i<90;i++)p.Tick(.05,false);
        int ate=p.school.Count(s=>s.Ate);
        File.WriteAllText(Path.GetFullPath("check/feed.txt"),"ate="+ate+"/"+p.school.Count);
        Assert(ate>=p.school.Count-2,"scattered meal is still eaten: ate "+ate+"/"+p.school.Count);
        p.Shot("feeding-spread");
    }
    static void CheckLightingRigs(){
        // Isolate the 3D model from all 2D backdrops and previews: changing
        // the rig alone must change the shaded fish pixels.
        var probe=new FishRenderer(96,72,1);
        int[] modelPixels=new int[96*72],modelBase=null;
        for(int k=0;k<Garden.LightCount;k++){
            probe.SetLighting(LightingRigs.For(k));probe.Clear();
            probe.Fish(0,48,36,0,.68,1.0,0,0,1,false,false);
            probe.Frame().CopyPixels(modelPixels,96*4,0);
            Assert(modelPixels.Count(px=>px!=0)>300,"lit model pixels "+k);
            if(k==0)modelBase=(int[])modelPixels.Clone();
            else Assert(!modelPixels.SequenceEqual(modelBase),"3D model shading differs "+k);
        }
        var g=TestPair();g.Level=4;g.OwnedResidents=g.Residents=63;g.Pearls=600;GrowTestSchool(g,MatureSchoolSeconds);g.Clean=true;
        g.PlaceDecor(new Ornament{Kind=0,X=76,Y=254,Size=1});
        g.PlaceDecor(new Ornament{Kind=24,X=432,Y=278,Size=1});
        var p=new Pool(null,g,"");
        byte[] warm=null;
        for(int k=0;k<Garden.LightCount;k++){
            var water=p.WaterScene(g.Habitat,k);
            Assert(water.IsFrozen && water==p.WaterScene(g.Habitat,k),"cache lit water "+k);
            for(int j=0;j<k;j++)Assert(water!=p.WaterScene(g.Habitat,j),"distinct water grade "+k);
            g.Light=k;p.t=1.7+k*.3;p.Shot("light-fish-"+k);
            Assert(p.tankMesh!=null && p.tankMesh.lightRig==LightingRigs.For(k),"tank renderer uses light "+k);
            var image=File.ReadAllBytes(Path.GetFullPath("check/light-fish-"+k+".png"));
            if(k==0)warm=image;else Assert(!image.SequenceEqual(warm),"3D lighting visibly changes the scene "+k);
        }
        g.Light=2;g.Clean=false;p.Detail(g.Fish[0]);p.Action("inspect");p.Tick(.1,false);p.Shot("light-inspect-2");
        Assert(p.inspector!=null && p.inspector.lightRig==LightingRigs.For(2),"3D inspect receives light "+g.Light);
    }
}
