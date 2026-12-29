using System;
using System.IO;
using System.Linq;
using System.Windows;

public partial class Pool {
    static void CheckDesktopPanel(){
        string path=Path.GetFullPath("check/desktop-states.xml");
        var g=Garden.Start();g.Guide=4;g.BuyFish(0);g.Pearls=6;
        var p=new Pool(null,g,path);
        p.Action("desktop");
        Assert(p.panel==12,"desktop mode panel");
        p.Shot("desktop-states");
        Assert(p.Hit(PanelScreen(new Point(150,263)))=="sense","desktop sensing switch target");
        Assert(!g.IgnorePointer,"desktop sensing starts on");
        p.Action("sense");Assert(g.IgnorePointer && Garden.ReadSnapshot(path).IgnorePointer,"desktop sensing off");
        p.Shot("desktop-states-on");
        p.Action("sense");
        Assert(!g.IgnorePointer && !Garden.ReadSnapshot(path).IgnorePointer,"desktop sensing restored and saved");
        p.Shot("desktop-states-off");
        string xml=File.ReadAllText(path);
        Assert(!xml.Contains("Quiet"),"removed soft-light state is no longer saved");
        File.WriteAllText(path,xml.Replace("</Garden>","<Quiet>true</Quiet></Garden>"));
        Assert(Garden.ReadSnapshot(path)!=null,"saves with the removed soft-light field still load");
        p.ClosePanel();p.Action("hideui");
        Assert(g.Clean,"desktop panel hides buttons");
        p.RightPress(2);Assert(!g.Clean,"double right-click shows hidden buttons");
    }
    static int BeatGreenSamples(Pool p,int round){
        p.round=round;p.elapsed=0;p.phaseStart=0;p.center=260;
        int streak=0,longest=0;
        for(int i=0;i<(int)(BeatTimeout*100);i++){
            p.elapsed=i*.01;
            if(Math.Abs(p.Signal-p.center)<=BeatHalf){if(++streak>longest)longest=streak;}
            else streak=0;
        }
        return longest;
    }
    static void CheckArcadePacing(){
        var g=TestPair();var p=new Pool(null,g,"");
        p.StartGame(3);
        Assert(BeatGreenSamples(p,0)>=34,"opening heartbeat timing window");
        Assert(BeatGreenSamples(p,9)>=25,"late heartbeat timing window");
        var c=TestPair();var q=new Pool(null,c,"");
        q.StartGame(1);
        q.Shot("coral-intro");
        Assert(q.arcadeIntro && q.startCountdown==0 && q.elapsed==0 &&
            q.Hit(q.GameScreen(new Point(128,205)))!="pad0","coral starts with instructions");
        q.Tick(.8,false);Assert(q.arcadeIntro && q.elapsed==0,"coral intro waits for the player");
        q.Action("pad0");Assert(q.seq==0,"pads inactive before instructions end");
        q.Action("coralStart");Assert(!q.arcadeIntro && q.startCountdown==3 && q.elapsed==0,"coral countdown starts");
        q.ArcadeTick(1);Assert(Math.Abs(q.startCountdown-2)<1e-9 && q.elapsed==0,"coral countdown waits before play");
        q.Shot("coral-countdown");
        q.paused=true;q.ArcadeTick(1);q.paused=false;Assert(Math.Abs(q.startCountdown-2)<1e-9,"paused coral countdown freezes");
        q.ArcadeTick(1);q.ArcadeTick(1);Assert(q.startCountdown==0 && q.elapsed==0,"coral countdown ends before play");
        q.ArcadeTick(.04);q.Shot("coral-play");
        Assert(q.elapsed>0 && q.Hit(q.GameScreen(new Point(128,205)))=="pad0","coral play starts after countdown");
    }
    static void CheckGuide(){
        CheckDesktopPanel();
        CheckMatchRoute();
        var file=Path.GetFullPath("check/guide-active.xml");
        var g=Garden.Start();var p=new Pool(null,g,file);
        p.guideTestMode=true;
        Assert(p.ShouldShowGuideAtStart() && p.GuideStep==0,"guide starts on an empty tank");
        p.Shot("guide-start");
        Assert(p.Hit(new Point(374,281))=="guideShop","guide primary button");
        p.Action("guideFold");p.Shot("guide-folded");
        Assert(p.Hit(new Point(402,203))=="guideFold" && p.Hit(new Point(374,281))!="guideShop","fold frees the tank");
        p.Action("guideFold");p.Action("guideShop");Assert(p.panel==FishShop,"guide opens shop");
        p.Shot("guide-shop");p.Action("buyFish0");p.Action("outside");
        Assert(g.Pearls==6 && p.offer==-1 && p.panel==FishShop,"outside cancels pending purchase only");
        p.Action("buyFish0");p.Action("payOffer");
        Assert(g.Fish.Count==1 && p.panel==0 && p.GuideStep==1,"guide advances after first fish");
        p.Shot("guide-feed");
        p.finger=p.FloatAt(0);
        Assert(p.TrialDuck && p.Hit(p.finger)=="splash0","guide duck available without a purchase");
        p.UpdateToyHover(.85,true);p.Shot("guide-hover");p.UpdateToyHover(.4,true);
        Assert(g.FeedAt>0 && p.GuideStep==2 && !p.TrialDuck && g.Floats.Count==0 && !g.OwnToy(0),"guide hover feeds once without granting a toy");
        p.Shot("guide-pet");
        for(int i=0;i<180;i++){
            p.finger=new Point(335+i%3*5,270);p.Tick(.05,false);
            Assert(p.SwimY(p.school[0])<170,"first fish stays above the guide");
        }
        var fish=p.school[0];p.Shot("guide-pet-ready");
        Assert(fish.Ate && p.Hit(new Point(fish.X,p.SwimY(fish)))=="fish" && p.GuideStep==2,"direct pet remains available after feeding");
        g.Play(g.Fish[0]);
        Assert(p.GuideStep==2,"passive approach cannot skip manual pet");
        p.Action("guidePet");Assert(g.PlayAt>0 && p.GuideStep==3,"guide pets once");
        p.Shot("guide-game");
        Assert(new Pool(null,Garden.ReadSnapshot(file),"").GuideStep==3,"in-progress guide survives restart");
        Assert(p.Hit(new Point(230,282))=="guideSkipGame","guide game skip target");
        p.Action("guideGames");Assert(p.panel==9,"guide opens arcade");
        p.Shot("guide-park");
        Assert(p.Hit(PanelScreen(new Point(209,61)))=="guideSkipGame","arcade skip target");
        p.StartGame(0);p.BackKey();p.Action("leave");
        Assert(p.GuideStep==3 && g.Games==0,"quitting a round does not finish tutorial");
        p.StartGame(0);p.Tick(.05,false);p.Shot("guide-first-bubble");
        Assert(p.waitingForBubble && p.elapsed==0 && p.orbs.Count==1,"first bubble waits for input");
        p.start=p.GameScreen(new Point(150,155));p.Action("arena");
        Assert(p.waitingForBubble && p.score==0,"missing the bubble does not start timer");
        p.start=p.GameScreen(new Point(260,205));p.Action("arena");p.Tick(.05,false);
        Assert(!p.waitingForBubble && p.elapsed>0 && p.score==1,"first hit starts timer and scores");
        p.score=6;p.Finish();p.Shot("guide-result");
        Assert(p.Hit(new Point(367,296))=="dismiss" && p.Hit(new Point(101,150))=="" && p.Hit(new Point(40,150))=="outside","result respects card bounds");
        p.Action("dismiss");
        Assert(g.Games==1 && g.Stars==4 && p.GuideStep==4,"guide completes after a game and daily wish");
        p.Shot("guide-done");
        Assert(p.Hit(new Point(374,281))=="guideDeskSetup","guide desktop setup button");
        p.Action("guideDeskSetup");
        Assert(p.GuideStep==5 && g.Guide==0 && p.GuideActive,"desktop reminder step");
        var resumedSetup=new Pool(null,Garden.ReadSnapshot(file),"");resumedSetup.guideTestMode=true;
        Assert(resumedSetup.GuideStep==5 && resumedSetup.GuideActive,"desktop reminder survives restart");
        p.Shot("guide-desktop");
        Assert(p.Hit(new Point(100,287))=="guideStay" && p.Hit(new Point(374,287))=="guideDesktop","guide desktop choices");
        p.Action("guideStay");Assert(g.Guide==4 && !p.GuideActive,"guide can be dismissed");
        g.Guide=0;g.GuideTasks=Garden.GuideAll;
        p.Action("guideDesktop");Assert(g.Guide==4 && !p.GuideActive,"guide docks after the desktop reminder");

        var skipped=Garden.Start();var q=new Pool(null,skipped,Path.GetFullPath("check/guide-skipped.xml"));q.guideTestMode=true;
        q.Action("guideSkip");Assert(skipped.Guide==4,"guide skip");
        q.Action("settings");q.Action("guideOpen");Assert(q.GuideStep==0 && q.GuideActive && q.panel==0,"resume skipped tutorial");
        skipped.Pearls=1;q.Shot("guide-short");
        Assert(q.Hit(new Point(374,281))=="guideGames","poor player can earn pearls");
        skipped.GamePrizesToday=Garden.DailyGamePrizes;q.Shot("guide-wait");
        Assert(q.Hit(new Point(374,281))=="guideShop","no reward promise after daily limit");
        int games=g.Games,stars=g.Stars,marks=g.Marks,pearls=g.Pearls;
        p.Action("settings");p.Action("guideOpen");
        Assert(p.GuideStep==1 && g.Games==games && g.Stars==stars && g.Marks==marks && g.Pearls==pearls && g.Fish.Count==1,"replay preserves progress");
        var skipping=Garden.Start();skipping.BuyFish(0);skipping.GuideTasks=Garden.GuideFed|Garden.GuidePetted;
        var r=new Pool(null,skipping,Path.GetFullPath("check/guide-skip-game.xml"));r.guideTestMode=true;
        r.Shot("guide-skip-game-card");
        Assert(r.GuideStep==3 && r.Hit(new Point(230,282))=="guideSkipGame","guide card skip target");
        r.Action("guideGames");r.Shot("guide-skip-game");
        Assert(r.panel==9 && r.Hit(PanelScreen(new Point(209,61)))=="guideSkipGame","arcade skip target");
        int priorGames=skipping.Games,priorStars=skipping.Stars;
        r.Action("guideSkipGame");
        Assert(r.panel==0 && skipping.Guide==0 && r.GuideStep==4 && r.GuideActive &&
            skipping.Games==priorGames && skipping.Stars==priorStars &&
            (Garden.ReadSnapshot(Path.GetFullPath("check/guide-skip-game.xml")).GuideTasks&Garden.GuidePlayed)!=0,
            "skipping the guide game advances without rewards and persists");
        r.Shot("guide-skip-game-done");
        r.Action("guideDeskSetup");Assert(r.GuideStep==5,"guide continues after skipping the game");
        var legacy=Path.GetFullPath("check/guide-legacy.xml");
        g.Guide=0;g.GuideVersion=1;g.Save(legacy);
        Assert(new Pool(null,Garden.ReadSnapshot(legacy),"").GuideStep==4,"previous guide version keeps progress");
        File.WriteAllText(legacy,File.ReadAllText(legacy).Replace("<GuideVersion>1</GuideVersion>",""));
        Assert(Garden.ReadSnapshot(legacy).Guide==4,"existing saves skip the guide");
    }
    static void CheckMatchRoute(){
        var file=Path.GetFullPath("check/guide-match.xml");
        var g=Garden.Start();g.Pearls=90;g.Stars=99;
        var p=new Pool(null,g,file);p.guideTestMode=true;
        p.Action("guideShop");p.Action("stockNext");p.Action("stockNext");
        p.Action("peek15");p.Shot("guide-preview");
        Assert(p.Hit(PanelScreen(new Point(348,60)))=="pickPreview","select from shop preview");
        p.Action("pickPreview");p.Shot("guide-confirm");
        Assert(p.panel==FishShop && p.offer==15 && p.stockPage==2 && g.Pearls==90,"preview locates item without spending");
        p.Action("payOffer");
        int balance=g.Pearls;
        g.GuideTasks=Garden.GuideCore;
        p.Action("guideMatch");p.Shot("guide-cross-kind");
        Assert(g.Guide==4 && p.panel==FishShop && p.offer==0 && p.stockPage==0 && g.Pearls==balance,"suggest affordable mixed partner without charging");
        p.Action("outside");p.Action("outside");
        Assert(p.panel==BreedingPage && g.Fish.Count==1 && g.Pearls==balance,"back cancels preselection");
        p.Shot("guide-breed-one");
        Assert(p.Hit(PanelScreen(new Point(353,197)))=="match","empty parent slot offers partner");
        p.Action("list");p.Action("match");p.Action("cancelOffer");p.Action("stockNext");p.Action("stockNext");p.Action("peek15");p.Action("pickPreview");
        p.Action("payOffer");p.Action("payOffer");p.Shot("guide-pair");
        Assert(p.panel==BreedingPage && g.Fish.Count==2 && g.Fish[1].Kind==15 && !g.Full &&
            g.Pearls==balance-Garden.FishPrices[15] && Garden.ReadSnapshot(file).Fish.Count==2,"confirm exactly once and return to pair");
        p.BackKey();Assert(p.panel==2,"return to book without a shop loop");
        p.Action("album");p.Action("look15");
        Assert(!p.ShopPreview,"album inspection has no purchase action");
        p.ClosePanel();
        var poor=Garden.Start();poor.BuyFish(1);poor.Pearls=1;
        var q=new Pool(null,poor,"");q.Action("b2");q.Action("match");q.Shot("guide-match-poor");
        Assert(q.Hit(PanelScreen(new Point(380,335)))!="payOffer","insufficient funds disable confirmation");
        q.Action("payOffer");Assert(poor.Fish.Count==1 && poor.Pearls==1,"no charge on failed match");
        poor.Pearls=2;q.Action("payOffer");
        Assert(poor.Fish[1].Kind==0 && q.panel==BreedingPage && poor.Pearls==0,"cross partner returns to breeding");
    }
    static void CheckNotifications(){
        string path=Path.GetFullPath("check/notifications.xml");
        var g=TestPair();var p=new Pool(null,g,path);
        for(int i=0;i<6;i++){
            g.News.Add(new LagoonEvent{Kind=0,Name="橘子",Read=i<4});
            g.Mail.Add(new Letter{Kind=1,Name="泡泡",Due=i<4?20:0});
        }
        Assert(g.HasMail && g.HasNews && g.BookBadge && g.HasNotifications,"unread items beyond first page");
        p.reveal=1;p.Shot("notices-home");
        p.Action("b2");p.Shot("notices-book");
        p.Action("news");p.Shot("notices-later");
        Assert(p.newsPage==1 && p.Hit(PanelScreen(new Point(160,121)))=="newsRow0","news locates first unread");
        p.Action("newsRow0");
        Assert(g.News[4].Read && g.HasNews && Garden.ReadSnapshot(path).News[4].Read,"single read persisted");
        p.Action("newsRead");Assert(!g.BookBadge && g.HasMail && g.HasNotifications,"no duplicate mail badge on book");
        p.BackKey();p.Action("mail");p.Shot("notices-mail");
        Assert(p.letter==4 && g.Mail[4].Read && g.HasMail,"book opens first arrived letter");
        p.ClosePanel();p.Action("memory");p.Shot("notices-cards");
        Assert(p.memoryMailPage==1 && !g.Mail[5].Read,"inbox opens first unread page");
        p.Action("memoryMailUnread");
        Assert(p.memoryLetter==5 && !g.HasNotifications && !Garden.ReadSnapshot(path).HasMail,"last read syncs");
        p.Action("memoryMailBack");p.Action("memoryMailPrev");p.Action("memoryMail0");
        p.Tick(19,false);Assert(!g.Mail[0].Read && !g.HasMail,"no early read");
        p.Tick(1.1,false);
        Assert(g.Mail[0].Read && g.HasMail && !g.Mail[1].Read && Garden.ReadSnapshot(path).Mail[0].Read,"open postcard arrives");
        p.ClosePanel();p.Action("b2");p.Action("mail");p.Action("nextUnread");
        Assert(g.Mail[1].Read && g.Mail[2].Read && !g.Mail[3].Read,"jump does not clear other letters");
        p.Action("older");Assert(!g.HasNotifications,"page reads final mail");
        p.BackKey();g.Seen|=1<<18;g.NewRares=1<<18;
        Assert(g.BookBadge && !g.HasMail && !g.HasNews,"discovery only");
        p.Action("album");Assert(!g.HasNotifications && p.recentRares==(1<<18),"locate new discovery");
        g.Seen|=1<<19;g.NewRares=1<<19;p.Tick(.03,false);
        Assert(p.recentRares==((1<<18)|(1<<19)) && !Garden.ReadSnapshot(path).HasNotifications,"discovery arrives in open album");
        p.Action("baseTab");p.Action("toggleRare");
        Assert(p.recentRares==0,"new labels expire on second visit");
    }
    static void CheckMemories(){
        CheckNotifications();
        var empty=Garden.Start();empty.Guide=4;
        var p=new Pool(null,empty,"");
        p.Action("memory");Assert(p.panel==MemoryPage,"memory section opens");
        p.Shot("memory-empty");
        p.Action("memoryTab1");p.Shot("memory-letters-empty");
        p.BackKey();Assert(p.panel==0,"memory returns home");

        var g=Garden.Start();g.Guide=4;g.BuyFish(0);g.BuyFish(1);g.Pearls=6;
        g.Fish[0].Growth=1;g.Fish[0].Love=9;g.Fish[1].Love=4;
        g.Mail.Add(new Letter{Name=g.Fish[0].Name,Kind=g.Fish[0].Kind,Place=2,Due=g.Clock-10,Read=false});
        g.Mail.Add(new Letter{Name=g.Fish[1].Name,Kind=g.Fish[1].Kind,Place=0,Due=g.Clock+600,Read=false});
        p=new Pool(null,g,"");
        p.Action("memory");Assert(p.panel==MemoryPage,"memory opens with fish");
        Assert(p.memoryTab==1 && g.HasMail,"badge goes straight to unread cards without opening");
        p.Action("memoryTab0");p.Shot("memory-relations");
        Assert(p.Hit(PanelScreen(new Point(128,117)))=="memoryFish0","memory fish row hit");
        p.Action("memoryFish1");Assert(p.memoryFish==g.Fish[1],"memory selects fish");
        p.Shot("memory-relations-2");
        p.Action("memoryProfile");Assert(p.panel==4 && p.selected==g.Fish[1],"memory opens profile");
        p.Shot("memory-profile");
        Assert(p.Hit(PanelScreen(new Point(352,61)))!="dress","no wardrobe button in memory profile");
        p.Action("dress");Assert(p.panel==4 && p.selected==g.Fish[1],"removed wardrobe action is ignored");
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

        p=new Pool(null,g,"");
        p.Action("memory");p.Action("memoryTab0");p.Action("memoryFish1");p.Action("memoryProfile");
        p.Action("b2");p.Action("row0");
        p.Shot("book-profile");
        Assert(p.panel==4,"fish book opens profile");
        Assert(p.Hit(PanelScreen(new Point(352,61)))!="dress","no wardrobe button in fish book profile");
        p.Action("original");Assert(p.panel==4 && p.selected==g.Fish[0],"removed restore action is ignored");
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
