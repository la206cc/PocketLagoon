using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

public partial class Pool {
    // One transform for the card, input rectangles, game coordinates and name editor.
    const double panelScale=.90;
    const double panelX=260*(1-panelScale),panelY=183-199.5*panelScale;
    bool drawingPanel;
    static Point PanelScreen(Point p){return new Point(panelX+p.X*panelScale,panelY+p.Y*panelScale);}
    static Point PanelLocal(Point p){return new Point((p.X-panelX)/panelScale,(p.Y-panelY)/panelScale);}
    readonly List<int> path=new List<int>();
    string nameDraft;
    bool paused;

    void DrawPanel(){
        Target("outside",0,0,520,H);
        T(panelX,panelY);S(panelScale,panelScale);
        drawingPanel=true;
        try{PanelView();}
        finally{drawingPanel=false;Pop(2);}
    }
    // A second click in the same spot can land on a newly revealed action.
    // Only dedicated confirmation presses can spend, replace a save or send a fish.
    static bool IgnoreRepeat(string id,int clicks){
        if(clicks<2)return false;
        switch(id){
            case "commitProgress":case "confirm":case "payOffer":case "toyBuy":
            case "envConfirmOverwrite":case "buyLook":case "lightBuy":case "upgrade":
            case "outside":case "guideMatch":case "guideDesktop":case "guidePet":
            case "guideGames":case "guideSkip":case "guideStay":case "guideFold":
            case "guideSkipGame":case "coralStart":
            case "leave":case "again":case "pause":case "newsRead":case "guideOpen":return true;
            default:return false;
        }
    }
    void ResetRoute(){
        offer=-1;
        viewingAnimal=-1;
        ResetDecor();
        path.Clear();touched=null;selected=null;paused=false;nameDraft=null;hover="";toastEnd=0;ResetMemory();
    }
    void BackOne(){
        if(path.Count==0){ClosePanel();return;}
        int n=path[path.Count-1];
        if(n==4 && selected!=null)Detail(selected);else Open(n);
    }
    void BackKey(){
        if(panel==BreedingPage && choosingParents){choosingParents=false;RefreshShelf();return;}
        if(panel==MemoryPage && memoryLetter>=0){memoryLetter=-1;RefreshShelf();return;}
        if(panel==ToyPage && toyOffer>=0){toyOffer=-1;RefreshShelf();return;}
        if((panel==FishShop || panel==ReefPage) && offer>=0){offer=-1;RefreshShelf();return;}
        if(panel==Studio && lightOffer>=0){lightOffer=-1;RefreshShelf();return;}
        if(panel==Studio && Picked!=null){ResetDecor();InvalidateVisual();return;}
        if(panel==DecorFavoritesPage && pendingOverwrite>=0){pendingOverwrite=-1;RefreshShelf();return;}
        if(panel==8 && lookIndex>=0){lookIndex=-1;RefreshShelf();return;}
        if(panel==10){paused=!paused;RefreshShelf();return;}
        BackOne();
    }
    void Open(int n){
        previewEnd=0;
        choosingParents=false;
        toyOffer=-1;
        offer=-1;
        if(!((panel==FishShop && n==13) || (panel==13 && n==FishShop)))choosingMate=false;
        if(n!=13)viewingAnimal=-1;
        ResetDecor();
        if(panel==4 && edit!=null)nameDraft=edit.Text;
        CloseEdit();
        if(panel==0)path.Clear();
        // Re-entering a previous page unwinds the route. Replays replace results.
        int at=path.LastIndexOf(n);
        if(at>=0)path.RemoveRange(at,path.Count-at);
        else if(panel!=0 && panel!=n && panel!=10 && panel!=11)path.Add(panel);
        if(n==2){
            path.RemoveAll(id=>id==4 || id==5 || id==6 || id==7 || id==13 || id==FamilyPage);
            selected=null;nameDraft=null;page=Math.Min(page,Math.Max(0,(g.Fish.Count-1)/4));
        }
        touched=null;panel=n;paused=false;toastEnd=0;hover="";hit.Clear();
        if(n==SettingsPage)startupEnabled=ReadStartup();
        if(n==SlotsPage)RefreshSlots();
        Resize();InvalidateVisual();
    }
    bool NavigationAction(string k){
        if(panel==0)return false;
        if(k=="outside" || k=="back" || k=="pause"){BackKey();return true;}
        if(k=="dismiss"){
            if(panel==10 && !paused){paused=true;InvalidateVisual();}
            else ClosePanel();
            return true;
        }
        if(panel==10 && paused){
            if(k=="leave")BackOne();
            if(k=="resume")paused=false;
            InvalidateVisual();return true;
        }
        return false;
    }

    static void TestRoutes(){
        var g=TestPair();var p=new Pool(null,g,"");
        p.reveal=0;p.Shot("folded-window");
        Assert(tools.Length==4 && tools.SequenceEqual(new[]{"games","b2","memory","studio"}) &&
            !tools.Contains("b0") && !tools.Contains("toys") && !tools.Contains("b3"),"retired tool shortcuts");
        for(int j=0;j<tools.Length;j++)Assert(p.Hit(new Point(176+j*56,338))==tools[j],"folded hit "+j);
        var settings=new Point(302,58);
        Assert(p.Hit(settings)!="settings" && p.Hit(new Point(337,57))!="desktop","hidden buttons");
        p.reveal=1;p.Shot("toolbar");
        Assert(p.Hit(new Point(337,57))=="desktop","expanded bar");
        Assert(p.Hit(settings)=="settings","settings beside desktop");
        for(int i=0;i<Garden.ToyPrices.Length;i++){
            var home=TestPair();home.OwnedToys=1<<i;home.Floats.Add(i);
            var q=new Pool(null,home,"");q.reveal=1;q.finger=q.FloatAt(0);
            q.Shot("toy-ready-"+i);
            Assert(q.Hit(q.finger)=="splash"+i,"upper rail leaves toy clickable");
            q.UpdateToyHover(1,true);q.UpdateToyHover(.2,false);
            q.UpdateToyHover(.5,true);q.pending=true;q.UpdateToyHover(2,true);q.pending=false;
            q.Open(2);q.UpdateToyHover(2,true);q.ClosePanel();
            home.IgnorePointer=true;q.UpdateToyHover(2,true);home.IgnorePointer=false;
            Assert(home.FeedAt==0 && q.duckWait==0,"leaving, pressing, panels and disabled sensing reset hover");
            if(i==1)home.Clean=true;
            if(i==2)home.Mini=true;
            if(i==3){q.layer=(IntPtr)1;q.cursorOnDesktop=true;}
            q.UpdateToyHover(1.2,i!=3);Assert(home.FeedAt==0,"wait for ring");
            q.UpdateToyHover(.06,i!=3);Assert(home.FeedAt==40,"all toys feed including desktop");
            q.t=.3;q.UpdateToyHover(.05,i!=3);
            q.t=2;home.Advance(41);q.UpdateToyHover(2,i!=3);
            Assert(home.FeedAt==40,"staying on toy never repeats automatically");
            q.layer=IntPtr.Zero;q.cursorOnDesktop=false;q.UpdateToyHover(.1,false);q.UpdateToyHover(1.3,true);
            Assert(home.FeedAt==81,"return after cooldown feeds again");
        }
        Assert(IgnoreRepeat("commitProgress",2) && IgnoreRepeat("confirm",2) && IgnoreRepeat("payOffer",2) &&
            !IgnoreRepeat("confirm",1) && !IgnoreRepeat("fish",2) && !IgnoreRepeat("arena",2),"repeat click protection");
        p.Action(p.Hit(settings));Assert(p.panel==SettingsPage,"home settings");
        p.BackKey();Assert(p.panel==0,"settings returns home");
        p.Action("toys");Assert(p.panel==0,"toys live inside decor only");
        p.Action("status");p.Action("decor");p.Action("games");p.Action("decor");p.BackKey();
        Assert(p.panel==1,"no decor arcade cycle");
        p.Action("dismiss");p.Action("games");p.Action("play0");p.Tick(.04,false);
        p.Action("pause");double seconds=p.elapsed;p.Tick(.05,false);p.Shot("pause");
        Assert(p.paused && p.elapsed==seconds && p.Hit(p.GameScreen(new Point(330,250)))=="resume","pause freezes game");
        p.Action("resume");p.Tick(.04,false);Assert(p.elapsed>seconds,"resume");
        p.Finish();p.Action("again");p.Finish();p.BackKey();
        Assert(p.panel==9 && p.path.Count==0,"replay returns to menu");
        p.BackKey();Assert(p.panel==0,"arcade exit");
        p.Detail(g.Fish[0]);p.Action("b2");p.BackKey();
        Assert(p.panel==0,"direct profile to book");
        for(int i=0;i<2;i++){GrowTestSchool(g,28800);g.Upgrade();}
        GrowTestSchool(g,28800);p.Sync();
        p.Action("b2");p.Action("next");p.Action("row0");var pet=p.selected;
        Assert(pet!=null && p.page==1,"second page");
        p.Action("dress");p.BackKey();Assert(p.panel==4 && p.selected==pet,"wardrobe return");
        p.Action("inspect");p.Action("outside");p.Shot("profile");
        Assert(p.panel==4 && p.selected==pet && p.Hit(PanelScreen(new Point(73,61)))=="back","3d return");
        p.BackKey();Assert(p.panel==2 && p.page==1,"book keeps page");
        p.Action("album");p.Action("dismiss");Assert(p.panel==0 && p.path.Count==0,"dismiss all");

        var arcade=TestPair();var tank=new Pool(null,arcade,"");
        tank.Action("games");tank.Action("play0");tank.Tick(.1,false);tank.Shot("tank-game");
        Assert(tank.panel==10 && tank.Hit(new Point(464,75))=="pause" &&
            tank.Hit(tank.GameScreen(new Point(260,202)))=="arena","game rendered inside tank");
        tank.BackKey();tank.Shot("tank-pause");
        Assert(tank.Hit(tank.GameScreen(new Point(330,250)))=="resume" &&
            tank.Hit(tank.GameScreen(new Point(178,254)))=="leave","tank pause controls");
        Assert(tank.Hit(new Point(42,162))=="outside" && tank.Hit(tank.GameScreen(new Point(214,180)))=="","pause bounds");
        tank.Action("outside");Assert(!tank.paused && tank.panel==10 && arcade.Games==0,"outside resumes without scoring");
        tank.BackKey();tank.Action("leave");Assert(tank.panel==9 && tank.path.Count==0,"tank exit returns to park");
        tank.Action("play1");tank.Shot("tank-coral-intro");
        Assert(tank.arcadeIntro && tank.Hit(tank.GameScreen(new Point(260,249)))=="coralStart" &&
            tank.Hit(tank.GameScreen(new Point(128,205)))!="pad0","coral instructions before play");
        tank.Action("coralStart");tank.Tick(.05,false);tank.Shot("tank-coral-countdown");
        Assert(tank.startCountdown>0 && tank.Hit(tank.GameScreen(new Point(128,205)))!="pad0","coral countdown blocks pads");
        tank.ArcadeTick(3.1);tank.ArcadeTick(.05);tank.Shot("tank-pads");
        Assert(tank.startCountdown==0 && tank.Hit(tank.GameScreen(new Point(128,205)))=="pad0","tank pad hit after countdown");
        tank.ClosePanel();
    }
}
