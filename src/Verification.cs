using System;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Linq;

public partial class Pool {
    // Simulated time for visual fixtures with 16 fully grown fish. This is
    // not the runtime offline allowance, which remains eight hours.
    const int MatureSchoolSeconds=18*3600;
    // Existing breeding and UI tests exercise a stocked tank.
    static Garden TestPair(int secondKind=0){
        var g=Garden.Start();
        Assert(g.BuyFish(0) && g.BuyFish(secondKind),"purchase test pair");
        g.Pearls=6;
        g.Guide=4;g.GuideVersion=1;
        return g;
    }
    static void TestSurprises(){
        var g=TestPair(1);g.BirthMisses=3;g.SurpriseSeed=32;g.Stars=999;
        var p=new Pool(null,g,"");p.Action("b2");p.Action("album");p.Action("toggleRare");p.Shot("mystery");
        Assert(g.RareCount==0 && !g.Available(18),"no star bypass");
        p.Action("look18");Assert(p.panel==6,"rare locked");
        p.ClosePanel();
        g.Advance(3600);Assert(g.Full,"full tank");
        p.Sync();int pop=g.Fish.Count;
        g.ShellMisses=Garden.VisitorPity-1;g.BonusAt=0;p.Action("gift");p.t+=4.2;
        Assert(p.visitor>=0 && p.visitor<Garden.Common && g.Available(p.visitor) && g.Fish.Count==pop && g.RareCount==1,"visitor no slot");
        p.Shot("guest");
        Assert(p.Hit(p.VisitorPoint())=="visitor","guest hit");
        p.Action("visitor");Assert(p.visitHappy>p.t,"visitor reacts");
        p.Action("b2");p.Action("album");Assert(p.hiddenPage && g.NewRares==0,"discovery");
        p.Action("look"+g.Fish[2].Kind);p.Shot("rareInspect");p.Action("detail");
        Assert(p.panel==6 && p.hiddenPage,"preview return");
        p.ClosePanel();
        p.t+=20;
        Assert(!p.VisitorAt(p.VisitorPoint()),"guest hit expires");
        g.Level=4;EquipTestHabitat(g);
        for(int i=g.RareCount;i<6;i++){
            long unread=g.NewRares;int n=0,j;do{j=g.PearlVisitor();n++;}while(j<0 && n<=Garden.VisitorPity);
            Assert(n<=Garden.VisitorPity && j<Garden.Common && g.RareCount==i && g.NewRares==unread,"visitors never unlock hidden fish");
            g.BirthMisses=g.BirthLimit-1;
            Pet dam,sire;g.Candidates(out dam,out sire);
            g.Care((g.PairTime-g.Pair)/g.PairRate(dam,sire)+.01);
            Assert(g.RareCount==i+1,"mixed births prioritize undiscovered rare fish");
        }
        p.Action("b2");p.Action("album");p.Shot("hidden");
        p.ClosePanel();p.Action("b2");p.Action("row0");p.Shot("profile-no-wardrobe");
        Assert(p.Hit(PanelScreen(new Point(352,61)))!="dress","wardrobe removed");
        p.Action("dress");Assert(p.panel==4 && g.Fish[0].Kind==0,"wardrobe cannot alter species");
        p.ClosePanel();
        string path=Path.GetFullPath("check/rare.xml");string note;
        g.ShellMisses=5;g.Save(path);var loaded=Garden.Load(path,out note);
        Assert(loaded.ShellMisses==5 && loaded.RareCount==6 && loaded.SurpriseSeed==g.SurpriseSeed,"rare persistence");
        for(int n=0;n<40;n++){
            var h=TestPair(1);h.SurpriseSeed=n*160001;
            h.Level=4;GrowTestSchool(h,MatureSchoolSeconds);
            Assert(h.Fish.Skip(2).Take(4).Any(x=>Garden.RequiresCross(x.Kind)) && Garden.CrossOnly.Count(h.Discovered)>=2,"birth streak");
            Assert(h.Fish.Skip(2).All(f=>Garden.IsRare(f.Kind) && f.Origin!=null && f.Origin.Complete),"every birth rare with recorded parents");
        }
        var a=TestPair();a.Level=4;GrowTestSchool(a,MatureSchoolSeconds);
        var q=new Pool(null,a,"");
        for(int cue=1;cue<=2;cue++){
            for(int j=0;j<20;j++){
                q.ChooseResponses(cue);
                Assert(q.school.Any(x=>x.Mood==1 || x.Mood==3) && q.school.Any(x=>x.Mood==0 || x.Mood==2),"individual responses");
            }
        }
        var v=TestPair();v.Level=2;GrowTestSchool(v,28800);v.Fish.RemoveRange(6,2);
        var hq=new Pool(null,v,"");hq.g.Clean=true;
        for(int i=0;i<6;i++){
            var fish=hq.school[i];fish.F.Kind=18+i;fish.Size=.95;
            fish.X=113+i%3*146;fish.Y=134+116*(i/3);fish.Turn=i%3==2?-.94:.94;
            fish.Phase=1;fish.Depth=10;fish.Roll=i==5?-.4:.04;
        }
        hq.g.BonusAt=hq.g.Clock+100;hq.Shot("rareFish");
    }
    static void TestPearlsAndSwimming(){
        var g=TestPair();var p=new Pool(null,g,"");
        int cells=0;
        for(int i=0;i<240;i++){
            double x=g.PearlX,y=g.PearlY;
            g.Tank=i%4;g.Clock=g.BonusAt;
            Point v=p.Gift;
            Assert(g.PearlPlaced && p.Hit(v)=="gift" && Geo(tanks[g.Tank]).FillContains(v),"pearl inside");
            if(i>0)Assert(p.Distance(x,y,new Point(g.PearlX,g.PearlY))>=115.99,"successive pearl spread");
            int zone=(int)((g.PearlY-111)/56)*4+(int)((g.PearlX-66)/97);
            cells|=1<<zone;
            p.t+=.85;
            Assert(p.Hit(v)=="gift","hold to collect");
            if(i==89){
                string file=Path.GetFullPath("check/pearl.xml");
                g.Save(file);var restored=Garden.ReadSnapshot(file);
                Assert(restored.PearlPlaced && restored.PearlX==g.PearlX && restored.PearlY==g.PearlY,"pearl save");
            }
            if(i==123)g.ShellMisses=Garden.VisitorPity-1;
            v=p.Gift;p.Action("gift");Assert(!g.PearlPlaced,"consume");
            if(i==123)Assert((p.VisitorPoint()-v).Length<.01,"visitor emerges from collected pearl");
        }
        Assert((cells&15)!=0 && (cells&240)!=0 && (cells&3840)!=0 && (cells&273)!=0 && (cells&2184)!=0,"all depths and sides");
        p.layer=(IntPtr)1;p.anchor=new NativeRect{L=100,T=100,R=620,B=466};
        p.iconRects=new[]{new Rect(100,100,245,366)};
        for(int i=0;i<20;i++){
            p.PickPearlSpot();
            Assert(g.PearlX>280 && !p.CoveredByIcon(g.PearlX,g.PearlY),"icon mask");
        }
        p.layer=IntPtr.Zero;p.iconRects=null;
        var s=p.school[0];s.Turn=1.14;s.Vx=-101;
        double bank=0,start=s.Phase;
        for(int i=0;i<48;i++){
            double turn=s.Turn;p.SwimPose(s,.034,false,false);
            Assert(Math.Abs(s.Turn-turn)<.15 && s.Stroke<=1,"eased turn");
            bank=Math.Max(bank,Math.Abs(s.Bank));
        }
        Assert(s.Turn<-.75 && bank>.4 && s.Phase>start+4,"follow through");
    }
    static void TestModels(){
        TestPearlsAndSwimming();
        var p=new Pool(null,TestPair(),"");
        p.Detail(p.g.Fish[0]);p.Action("inspect");p.Tick(.3,false);
        p.Shot("inspect");
        Assert(p.panel==13 && p.Hit(new Point(262,194))=="orbit","orbit interaction");
        p.Action("front");p.Shot("front");p.Tick(.04,false);
        Assert(!p.spin && p.orbit==0,"front pose");
        p.OrbitDrag(new Vector(75,8));p.Shot("side");
        Assert(p.orbit>1.55 && p.tilt<0,"drag");
        p.Action("spin");p.Tick(.08,false);Assert(p.orbit>1.6,"auto rotate");
        p.Action("detail");Assert(p.panel==4,"return");
        p.ClosePanel();p.finger=new Point(252,171);
        for(int i=0;i<55;i++)p.Tick(.04,false);
        Assert(p.school.Any(s=>s.Depth>48 && Math.Abs(s.Turn)<1.1),"greeting near glass");
        p.Shot("hello");
        var first=p.school[0];var second=p.school[1];
        first.X=second.X;first.Y=second.Y;
        first.Depth=40;second.Depth=-30;
        p.Shot("fish-overlap"); // Refresh the visible pixels after moving both models.
        Assert(p.FishAt(new Point(first.X,first.Y))==first,"pick closest");
        var m=new FishRenderer(196,156,1);
        int[] front=new int[196*156],occlusion=new int[196*156];
        for(int i=0;i<Garden.Styles.Length;i++){
            m.Clear();m.Fish(i,98,78,95,i==48?2.5:1,0,0,0,1,false,false);
            m.Frame().CopyPixels(front,196*4,0);
            // Slender fish and paired bodies can leave the centre clear when seen end-on.
            bool slim=i==28 || i==43 || i==44 || i==49 || i==50;
            if(slim){
                var side=new FishRenderer(196,156,1);side.Clear();side.Fish(i,98,78,0,1,1.57,0,0,1,false,false);
                side.Frame().CopyPixels(occlusion,196*4,0);
                Assert(occlusion.Count(x=>x!=0)>(i==43?1550:1700),"side profile "+i);
            }
            Assert(front.Count(x=>x!=0)>(i==43?380:i==50?620:i==28?400:slim?880:1500) && (i==49 || front[78*196+98]!=0),"solid face "+i);
            m.Fish((i+1)%Garden.Styles.Length,98,78,-95,.55,0,0,0,1,false,false);
            m.Frame().CopyPixels(occlusion,196*4,0);
            for(int j=0;j<front.Length;j++)if(front[j]!=0 && front[j]!=occlusion[j])throw new Exception("depth test "+i);
        }
        TestBatch();
        var sw=new System.Diagnostics.Stopwatch();
        var aquarium=new FishRenderer(520,322,2,true);
        using(var file=new StreamWriter("check/perf.txt")){
            foreach(int count in new int[]{2,16}){
              foreach(int extra in new int[]{0,6,8}){
                sw.Restart();
                for(int j=0;j<32;j++){
                    aquarium.Clear();
                    for(int i=0;i<count;i++)aquarium.QueueFish(extra==8?40+i%13:i,80+i%4*115,54+i/4*70,0,count==2?1:extra==8 && i==8?1.15:.46,1+i*.43,.12,0,j*.2,false,false);
                    for(int k=extra-1;k>=0;k--)
                        aquarium.QueueAnimal(k,extra==8?43+k*62:65+k*77,170,p.ReefDepth(k),animalScale[k]*p.ReefScale(k),facings[k],0,0,j*.24,0);
                    aquarium.Frame();
                }
                sw.Stop();file.WriteLine("{0} fish + {3} residents {1} triangles {2:0.00} ms/frame",count,aquarium.Triangles,sw.Elapsed.TotalMilliseconds/32,extra);
              }
            }
        }
    }
    static void TestBatch(){
        const int width=240,height=156;
        var serial=new FishRenderer(width,height,2,true);
        var batch=new FishRenderer(width,height,2,true);
        int[] a=new int[width*height*4],b=new int[a.Length];
        // Reuse the same buffers while the number of parallel ranges changes.
        foreach(int count in new[]{16,2,8,0,16}){
            serial.Clear();batch.Clear();
            for(int i=0;i<count;i++){
                int k=i%8;
                double x=48+k*19,y=74+18*Math.Sin(k),angle=k*.63;
                serial.PickId=batch.PickId=(sbyte)(i+1);
                // Deliberate exact-depth ties between separate worker ranges.
                serial.Fish(k,x,y,0,.7,angle,.1,0,k,false,false);
                batch.QueueFish(k,x,y,0,.7,angle,.1,0,k,false,false);
            }
            for(int k=count==2?0:5;k>=0;k--){
                serial.PickId=batch.PickId=(sbyte)(-1-k);
                double x=105+14*k,y=82+count;
                serial.Animal(k,x,y,12,.94,facings[k],0,0,k*.54,0);
                batch.QueueAnimal(k,x,y,12,.94,facings[k],0,0,k*.54,0);
            }
            serial.Frame().CopyPixels(a,width*8,0);
            batch.Frame().CopyPixels(b,width*8,0);
            Assert(serial.Triangles==batch.Triangles && a.SequenceEqual(b),"batch colour and depth");
            for(int y=0;y<height*2;y++)for(int x=0;x<width*2;x++)
                Assert(serial.OwnerAt(x*.5,y*.5)==batch.OwnerAt(x*.5,y*.5),"batch picking");
        }
    }
    void TestPlacement(){
        var demo=new Pool(null,TestPair(),"");
        var view=new SeaSurface{Owner=demo};demo.surface=view;
        view.Measure(new Size(520,366));view.Arrange(new Rect(0,0,520,366));view.UpdateLayout();
        Func<byte[]> image=delegate{
            view.InvalidateVisual();view.UpdateLayout();
            var bitmap=new RenderTargetBitmap(520,366,96,96,PixelFormats.Pbgra32);bitmap.Render(view);
            var bytes=new byte[520*366*4];bitmap.CopyPixels(bytes,520*4,0);return bytes;
        };
        var before=image();demo.cursorOnDesktop=true;demo.finger=new Point(246,148);
        Assert(before.Any(v=>v!=0) && before.SequenceEqual(image()),"no cursor halo");
        demo.mouseHeld=true;Assert(before.SequenceEqual(image()),"visible while dragging");
        demo.anchor=new NativeRect{L=-650,T=50,R=130,B=599};
        demo.iconRects=new[]{new Rect(-310,210,90,90)};
        demo.ApplyIconMask();
        var masked=image();
        Func<int,int,int> alpha=(x,y)=>masked[(y*520+x)*4+3];
        Assert(alpha(250,110)==0 && alpha(250,166)==0 && alpha(195,120)>220,"icon and label reveal wallpaper");
        demo.validUntil=10;
        Assert(demo.NearIcon(new ScreenPoint{X=-286,Y=296}) && !demo.NearIcon(new ScreenPoint{X=-123,Y=222}),"caption ignored");
        demo.refreshPending=true;
        Assert(demo.NearIcon(new ScreenPoint{X=-123,Y=222}),"stale layout ignored");
        var area=new Rect(-800,0,800,600);
        var spot=FindSpace(area,new Rect(-420,90,320,220),demo.iconRects);
        Assert(area.Contains(spot) && !spot.IntersectsWith(demo.iconRects[0]) && spot.Width==320,"free space");
        Assert(FindSpace(area,area,demo.iconRects).IsEmpty,"no space");
        Assert(FindSpace(area,spot,demo.iconRects)==spot,"stable placement");
        File.WriteAllText("check/blend.txt","PASS identical during hover and drag");
    }
    void TestHost(){
        IntPtr host=new WindowInteropHelper(win).Handle;
        using(var fakeWallpaper=new HwndSource(new HwndSourceParameters("TestWallpaper"){
            ParentWindow=host,WindowStyle=0x50000000,Width=461,Height=305}))
        using(var fakeIcons=new HwndSource(new HwndSourceParameters("SimulatedDesktopIcons"){
            ParentWindow=host,WindowStyle=0x50000000,Width=461,Height=305})){
            for(int i=1;i<=2;i++){
                sharedHost=true;shell=host;icons=fakeIcons.Handle;backdrop=fakeWallpaper.Handle;
                SetWindowPos(icons,IntPtr.Zero,0,0,0,0,0x13);
                AttachSurface(new ScreenPoint(),i==1?478:534,i==1?336:376);
                surface.Measure(new Size(461,305));surface.Arrange(new Rect(0,0,461,305));surface.UpdateLayout();
                Assert(GetParent(layer)==host && GetWindow(layer,3)==icons,"child and z order");
                Assert(GetWindow(layer,2)==backdrop && BelowIcons(),"above wallpaper");
                // Legacy Windows renders through an HwndSource child. Only
                // redirection-bitmap composition owns a RenderTargetBitmap.
                bool attached=wall!=null
                    ? wall.RootVisual==surface && GetParent(wall.Handle)==layer
                    : layerBitmap!=null && layerBits!=IntPtr.Zero;
                Assert(surface.ActualWidth>0 && surfaceFrames>0 && attached,"scene root");
                SetWindowPos(layer,IntPtr.Zero,0,0,0,0,0x13);
                Assert(!BelowIcons() && RepairLayer() && BelowIcons(),"repair fish over icons");
                SetWindowPos(layer,backdrop,0,0,0,0,0x13);
                Assert(!BelowIcons() && RepairLayer() && BelowIcons(),"repair hidden fish");
                DropSurface();g.Desktop=0;
            }
        }
        TestPlacement();
    }
    static void MoreTests(){
        var g=TestPair();var p=new Pool(null,g,"");
        p.finger=new Point(-40,150);
        for(int i=0;i<50;i++)p.Tick(.04,false);
        Assert(p.nearby && p.school.Any(s=>s.Turn<0 && s.X<325 && s.Depth>45),"approach outside");
        p.finger=new Point(-900,120);p.Tick(.03,false);Assert(!p.nearby,"leave");
        g.Mini=true;p.zoom=265.0/520;p.finger=new Point(655,124);p.Tick(.03,false);
        Assert(p.nearby,"mini approach");
        g.IgnorePointer=true;p.Tick(.04,false);Assert(!p.nearby,"disabled");
        g.Mini=false;p.zoom=1;g.IgnorePointer=false;p.finger=new Point(-500,-300);
        p.Open(12);p.Shot("desktop");p.Action("lock");p.Action("hideui");
        p.Shot("clean");Assert(g.Locked && g.Clean && p.hit.Count==0,"hide UI");
        p.RightPress(1);Assert(g.Clean,"single right click keeps controls hidden");
        p.RightPress(2);Assert(!g.Clean,"double right click restores controls");
        p.Action("games");p.Shot("games");
        var eating=TestPair();eating.OwnedToys=1;eating.Floats.Add(0);
        var demo=new Pool(null,eating,"");demo.finger=demo.FloatAt(0);
        demo.UpdateToyHover(1.1,true);Assert(eating.FeedAt==0,"wait to feed");
        demo.UpdateToyHover(.1,false);demo.UpdateToyHover(1,true);Assert(eating.FeedAt==0,"hover resets");
        demo.UpdateToyHover(.3,true);Assert(eating.FeedAt>0 && eating.Pearls==8,"duck hover feed");
        eating.Advance(16);demo.UpdateToyHover(1.5,true);Assert(eating.Pearls==8,"hover reward only once");
        for(int stage=1;stage<5;stage++){
            Assert(TankWidth(stage,false)>TankWidth(stage-1,false) && TankWidth(stage,true)>TankWidth(stage-1,true),"width growth");
        }
        p.Action("decor");p.Action("sea2");Assert(g.Habitat==0,"locked");
        g.Pearls=120;p.Action("sea1");p.Action("buyLook");p.Action("tank1");p.Action("buyLook");p.Shot("world");p.ClosePanel();
        p.Shot("sakura");p.Daily(1);p.Daily(2);
        for(int i=0;i<4;i++){
            p.StartGame(i);
            if(i==1)p.Shot("coral-intro");
            for(int j=0;j<2100 && p.panel==10;j++){
                if(i==1 && p.arcadeIntro)p.GameInput("coralStart");
                p.ArcadeTick(.04);
                if(j==41)p.Shot(i==1?"coral-countdown":"play"+i);
                if(i==1 && !p.arcadeIntro && p.startCountdown<=0 && j==120)p.Shot("play1");
                if(p.panel!=10)break;
                if(i==0 && p.elapsed>1.75 && p.orbs.Count>0){
                    var o=p.orbs[0];if(o.Good){p.start=p.GameScreen(new Point(o.X,o.Y));p.GameInput("arena");}
                    else p.orbs.RemoveAt(0);
                }
                if(i==1)p.GameInput("pad"+p.pattern[p.seq]);
                if(i==2)p.mouse=p.GameScreen(new Point(144,p.gateY));
                if(i==3 && Math.Abs(p.Signal-p.center)<25)p.GameInput("strike");
            }
            Assert(p.panel==11 && p.got==3 && g.Best[i]>0,"game "+i);
        }
        p.Shot("result");
        Assert(g.Games==4 && g.Stars==12 && g.Marks==7 && !g.Wish(2),"daily reward once and daily game cap");
        p.Action("games");p.Action("decor");p.Action("tank2");p.Action("buyLook");p.Action("sea3");p.Action("buyLook");p.ClosePanel();p.Shot("lotus");
        g.Stars=45;p.Action("decor");p.Action("tank3");p.Action("buyLook");p.Action("sea4");p.Action("buyLook");p.ClosePanel();p.Shot("ship");
        p.Action("b2");p.Action("row0");p.Shot("profile-native");
        Assert(p.Hit(PanelScreen(new Point(352,61)))!="dress","no wardrobe entry in profile");
        p.Action("dress");p.Action("original");p.Action("look17");
        Assert(g.Fish[0].Kind==0 && p.panel==4,"profile stays native");
        p.ClosePanel();g.Habitat=2;g.Level=2;GrowTestSchool(g,28800);p.Sync();
        p.Shot("night");p.Open(6);p.Shot("collection");p.ClosePanel();
        string file=Path.GetFullPath("check/save2.xml");g.Save(file);string msg;
        var restored=Garden.Load(file,out msg);
        Assert(restored.Habitat==2 && restored.Tank==3 && restored.Stars==45 && restored.Best.SequenceEqual(g.Best) && restored.Locked && restored.Fish[0].Kind==0,"v2 persistence");
        var legacy=Path.GetFullPath("check/legacy.xml");
        File.WriteAllText(legacy,"<Garden><Fish><Pet><Id>1</Id><Kind>0</Kind><Name>A</Name><Costume>17</Costume></Pet><Pet><Id>2</Id><Kind>1</Kind><Name>B</Name></Pet></Fish><Born>2</Born><Pearls>46</Pearls><Saved>"+DateTime.UtcNow.Ticks+"</Saved></Garden>");
        var migrated=Garden.Load(legacy,out msg);
        Assert(migrated.Fish[0].Kind==0 && migrated.Fish[1].Kind==1 && migrated.Pearls==46 && migrated.Best.Length==4,"legacy costume ignored");
        migrated.Save(legacy);
        Assert(!File.ReadAllText(legacy).Contains("Costume"),"removed costume is not saved again");
        Assert(migrated.OwnToy(0) && migrated.Floats.Single()==0,"keep legacy duck");
        for(int i=0;i<p.school.Count;i++){
            var s=p.school[i];s.X=new[]{130,251,370,185,294,95,390,261}[i];
            s.Y=new[]{121,95,137,191,176,209,227,233}[i];
            s.Turn=i%2==0?1:-1;s.Size=.67;
        }
        p.fx.Clear();g.BonusAt=g.Clock+30;
        foreach(var s in p.school){s.Happy=0;s.Dance=0;}
        var view=new SeaSurface{Owner=p};
        view.Measure(new Size(1040,732));view.Arrange(new Rect(0,0,1040,732));view.UpdateLayout();
        var b=new RenderTargetBitmap(1040,732,96,96,PixelFormats.Pbgra32);b.Render(view);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
        using(var fs=File.Create("check/aquarium.png"))enc.Save(fs);
    }
}
