using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Threading;
using System.Linq;
[assembly: System.Reflection.AssemblyFileVersion("3.43.0.0")]
[assembly: System.Reflection.AssemblyTitle("泡泡小缸")]

public partial class Pool {
    [STAThread]
    public static int Main(string[] args) {
        FishRenderer.ConfigureEmbeddedAssets();
        if(args.Length>0 && args[0]=="--asset-motion-test"){FishRenderer.AssetMotionTrial(args[1],args[2]);return 0;}
        if(args.Length>0 && args[0]=="--asset-game-test"){FishRenderer.ConfigureAssetTrial(args[1]);Test();return 0;}
        if(args.Length>0 && args[0]=="--asset-test" ) { FishRenderer.AssetTrial(args[1],args[2]);return 0; }
        if(args.Length>0 && args[0]=="--desktop-test"){DesktopTest();return 0;}
        if(args.Length>0 && args[0]=="--test"){ Test();return 0; }
        if(args.Length>0 && args[0]=="--window-test"){WindowTest();return 0;}
        bool only;
        using(var mutex=new Mutex(true,"LittleLagoon.PocketFish.1",out only)){
            if(!only){
                if(args.Contains("--startup"))return 0;
                EventWaitHandle other;
                if(EventWaitHandle.TryOpenExisting("PocketLagoon.ShowWindow.3",out other)){
                    using(other)other.Set();
                }else MessageBox.Show("小鱼缸已经打开。若运行的是旧版，请先保存退出，再启动新版。","泡泡小缸");
                return 0;
            }
            var app=new Application();
            string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PocketLagoon");
            string file=Path.Combine(folder,"garden2.xml");
            string old=Path.Combine(folder,"garden.xml");
            bool import=!File.Exists(file) && !File.Exists(file+".bak") && (File.Exists(old)||File.Exists(old+".bak"));
            string msg;
            var state=Garden.Load(import?old:file,out msg);
            if(import && msg.Contains("失败")){MessageBox.Show("旧存档无法读取，原文件已保留。请检查存档或备份。");return 1;}
            if(import)msg="欢迎回来！旧鱼缸已搬入，新进度会单独保存";
            if(msg.Contains("失败")){
                try{File.Move(file,file+"."+DateTime.UtcNow.Ticks+".invalid");}catch{MessageBox.Show("无法备份损坏的鱼缸存档，请检查目录权限。");return 1;}
            }
            var canvas=new Canvas{Width=520,Height=400};
            var w=new Window{Title="泡泡小缸 3",WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,Content=canvas,WindowStartupLocation=WindowStartupLocation.Manual};
            var p=new Pool(w,state,file);
            canvas.Children.Add(p);
            // Start every save, including old foreground overlays, without flashing or taking focus.
            w.ShowActivated=false;w.ShowInTaskbar=false;w.Topmost=false;w.Opacity=0;
            RoutedEventHandler firstLoad=null;
            firstLoad=delegate{
                w.Loaded-=firstLoad;p.SetupTray();
                if(!args.Contains("--startup") && p.ShouldShowGuideAtStart())p.StartAtFirstRun();
                else p.StartDesktop(args.Contains("--startup"));
            };
            w.Loaded+=firstLoad;
            if(msg!="")p.Say(msg,4);
            else if(state.Saved==0 && !p.ShouldShowGuideAtStart())p.Say("右键托盘小鱼，去「水族小铺」挑伙伴",5);
            using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,"PocketLagoon.ShowWindow.3")){
                var wake=ThreadPool.RegisterWaitForSingleObject(signal,delegate{
                    w.Dispatcher.BeginInvoke(new Action(p.Restore));
                },null,Timeout.Infinite,false);
                app.Run(w);wake.Unregister(null);
            }
        }
        return 0;
    }
    void BuildIcon(){
        var v=new DrawingVisual();
        using(d=v.RenderOpen()){
            R(6,6,244,244,66,"#A1FFEB/#24C3D8","#EEFFFF",9);
            Bubble(198,48,17);Bubble(47,185,13);Spark(55,52,18,white);
            DrawFish(0,152,138,1.86,1,1,-9,false,false);
        }
        d=null;
        var b=new RenderTargetBitmap(256,256,96,96,PixelFormats.Pbgra32);
        b.Render(v);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
        using(var mem=new MemoryStream()){
            enc.Save(mem);
            using(var wr=new BinaryWriter(File.Create("check/app.ico"))){
                wr.Write(new byte[]{0,0,1,0,1,0,0,0,0,0,1,0,32,0});
                wr.Write((int)mem.Length);wr.Write(22);wr.Write(mem.ToArray());
            }
        }
    }
    void PopupShot(string name){
        var w=win;var popup=shelfWindow;
        w.UpdateLayout();popup.UpdateLayout();
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen()){
            double left=Math.Min(w.Left,popup.Left),top=Math.Min(w.Top,popup.Top);
            dc.DrawRectangle(new VisualBrush(this),null,new Rect(w.Left-left,w.Top-top,w.Width,w.Height));
            dc.DrawRectangle(new VisualBrush(shelfScroll),null,new Rect(popup.Left-left,popup.Top-top,popup.Width,popup.Height));
        }
        var shot=new RenderTargetBitmap((int)Math.Ceiling(Math.Max(w.Width,popup.Width)),(int)Math.Ceiling(w.Height+popup.Height+5),96,96,PixelFormats.Pbgra32);
        shot.Render(visual);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(shot));
        using(var fs=File.Create("check/"+name+".png"))enc.Save(fs);
    }
    static void WindowTest(){
        var app=new Application();
        var canvas=new Canvas{Width=520,Height=400};
        var w=new Window{Title="泡泡小缸 · 运行测试",ShowInTaskbar=false,ShowActivated=false,Opacity=0,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,Content=canvas};
        var state=TestPair();state.Pinned=false;
        var p=new Pool(w,state,Path.GetFullPath("check/window.xml"));
        canvas.Children.Add(p);
        w.ContentRendered+=delegate{
            try{
                w.UpdateLayout();
                p.TestWindowDrag();
                Assert(p.Hit(new Point(176,335))=="games" && p.Hit(new Point(232,335))=="b2" &&
                    p.Hit(new Point(288,335))=="memory" && p.Hit(new Point(344,335))=="studio" &&
                    p.Hit(new Point(146,335))!="b0","tool rail without feed and toys");
                var beforeStudio=new Rect(w.Left,w.Top,w.Width,w.Height);
                var work=SystemParameters.WorkArea;
                foreach(bool above in new[]{false,true}){
                    w.Top=above?work.Bottom-w.Height-4:work.Top+4;
                    w.UpdateLayout();
                    var original=new Rect(w.Left,w.Top,w.Width,w.Height);
                    foreach(string key in new[]{"b2","reef","decor","status","games","settings","records"}){
                        p.Action(key);w.UpdateLayout();p.shelfWindow.UpdateLayout();
                        var card=p.shelfWindow;
                        Assert(above?card.Top+card.Height<=original.Top:card.Top>=original.Bottom,"popup side "+key);
                        Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(445,61))))=="dismiss","popup close "+key);
                        Assert(original==new Rect(w.Left,w.Top,w.Width,w.Height),"tank moved on "+key);
                        if(key=="b2"){
                            Assert(p.shelfView.ControlAt(new Point(30,12))=="outside" &&
                                p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(260,280))))=="","shelf margin vs card body");
                            p.PopupShot(above?"book-above":"book-below");
                        }
                        if(key=="reef"){
                            p.PopupShot(above?"reef-above":"reef-below");
                            Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(128,182))))=="join0","resident popup");
                            p.Action("animal3");p.shelfWindow.UpdateLayout();
                            Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(252,156))))=="orbit","animal rotation");
                            p.BackKey();
                        }
                        p.Action("dismiss");w.UpdateLayout();
                        Assert(p.shelfWindow==null && original==new Rect(w.Left,w.Top,w.Width,w.Height),"tank moved on dismiss "+key);
                    }
                    p.Action("studio");w.UpdateLayout();p.shelfWindow.UpdateLayout();
                    Assert(p.H==366 && p.shelfView.ControlAt(new Point(65,132))=="sample0" && p.Hit(new Point(440,53))=="waterArea","detached studio");
                    Assert(original==new Rect(w.Left,w.Top,w.Width,w.Height),"tank moved on open");
                    var popup=p.shelfWindow;
                    Assert(above?popup.Top+popup.Height<=original.Top:popup.Top>=original.Bottom,"shelf side");
                    p.PopupShot(above?"shelf-above":"shelf-below");
                    var target=new Point(275,185);
                    var local=p.shelfView.PointFromScreen(p.PointToScreen(target));
                    p.downKey="sample0";p.StartItemDrag(p.downKey,new Point());
                    p.EndItemDrag(p.PointFromScreen(p.shelfView.PointToScreen(local)));
                    Assert(Math.Abs(p.trial.X-275)<2 && Math.Abs(p.trial.Y-185)<2,"cross-window drop");
                    w.UpdateLayout();
                    var turn=p.Grip(p.trial,true);
                    p.downKey=p.Hit(turn);
                    Assert(p.downKey=="turnHandle" && p.StartItemDrag(p.downKey,turn),"detached rotation");
                    p.EndItemDrag(turn+new Vector(25,1));
                    p.Action("foreground");p.shelfWindow.UpdateLayout();w.UpdateLayout();
                    Assert(p.trial.Foreground && p.trial.Angle>10 &&
                        p.shelfView.ControlAt(p.shelfView.ToLocal(new Point(249,588)))=="foreground","detached plane switch");
                    p.PopupShot(above?"transform-above":"transform-below");
                    p.Action("cancelItem");p.Action("finishDecor");w.UpdateLayout();
                    Assert(p.shelfWindow==null && original==new Rect(w.Left,w.Top,w.Width,w.Height),"tank moved on close");
                }
                p.Action("studio");w.UpdateLayout();p.shelfWindow.UpdateLayout();
                p.Action("toys");w.UpdateLayout();p.shelfWindow.UpdateLayout();
                Assert(p.panel==ToyPage && p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(128,182))))=="float0","toys inside decor");
                p.PopupShot("toys-under-decor");
                p.BackKey();w.UpdateLayout();p.shelfWindow.UpdateLayout();
                Assert(p.panel==Studio && p.shelfView.ControlAt(new Point(193,26))=="toys","toy back to decor");
                p.Action("decor");p.Action("sea2");p.PopupShot("preview-sea");
                Assert(p.DisplayHabitat==2 && state.Habitat==0,"live background preview");
                p.Action("tank2");p.PopupShot("preview-tank");
                Assert(p.DisplayTank==2 && p.DisplayHabitat==0 && state.Tank==0,"live frame preview");
                p.Action("outside");p.PopupShot("preview-cancel");
                Assert(p.DisplayTank==0 && p.panel==8,"outside cancels preview");
                p.BackKey();w.UpdateLayout();p.shelfWindow.UpdateLayout();
                state.OwnedLights|=1<<4;
                p.Action("group10");p.shelfWindow.UpdateLayout();
                Assert(p.shelf==LightingShelf && p.shelfView.ControlAt(new Point(66,132))=="light0","detached light shelf");
                p.Action("light4");p.shelfWindow.UpdateLayout();
                Assert(state.Light==0 && p.DisplayLight==4,"detached light preview");p.Action("lightBuy");
                Assert(state.Light==4,"detached light selection");
                p.PopupShot("studio-lights");
                p.Action("decorFavorites");w.UpdateLayout();p.shelfWindow.UpdateLayout();
                Assert(p.panel==DecorFavoritesPage && p.shelfView.ControlAt(new Point(169,116))=="envSave0","detached favorites page");
                p.Action("envSave0");p.shelfWindow.UpdateLayout();
                Assert(state.EnvironmentFavorites[0]!=null && p.pendingOverwrite==-1,"detached favorite save");
                p.PopupShot("favorites-real");
                p.Action("envUse0");p.shelfWindow.UpdateLayout();
                Assert(p.panel==DecorFavoritesPage && state.Light==4 && state.Tank==0,"detached favorite use");
                p.BackKey();w.UpdateLayout();p.shelfWindow.UpdateLayout();
                Assert(p.panel==Studio && p.shelf==LightingShelf,"favorites back to light shelf");
                p.Action("finishDecor");w.UpdateLayout();
                w.Top=beforeStudio.Top;w.UpdateLayout();
                Assert(Math.Abs(w.Left-beforeStudio.Left)<2 && Math.Abs(w.Top-beforeStudio.Top)<2 && w.Width==beforeStudio.Width,"restore tank after editing");
                p.Action("b0");Assert(state.Pearls==8,"feed shortcut");
                p.Action("b2");p.Action("breeding");p.PopupShot("breed-window");
                p.Tick(1.0/60,false);p.InvalidateVisual();w.UpdateLayout();
                Assert(p.renderedAt==p.t,"school moves on the next frame with a panel open");
                Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(150,196))))=="parent1","breeding window card");
                p.BackKey();p.Action("row0");p.PopupShot("name-card");p.Action("inspect");p.PopupShot("inspect-card");
                Assert(p.edit==null && p.panel==13 && p.shelfView.ControlAt(p.shelfView.ToLocal(new Point(206,147)))=="orbit","3D panel "+p.panel);
                p.Action("detail");p.edit.Text="锦宝";p.Action("inspect");p.BackKey();
                Assert(p.panel==4 && p.edit.Text=="锦宝","preserve name draft");
                p.Action("rename");Assert(p.panel==4,"stay on profile");
                Assert(state.Fish[0].Name=="锦宝","rename");p.Action("dismiss");
                p.Action("mini");w.UpdateLayout();
                Assert(p.mini && w.ActualWidth==265,"mini window");
                p.TestWindowDrag();
                var small=new Rect(w.Left,w.Top,w.Width,w.Height);
                p.Action("games");p.Action("play2");w.UpdateLayout();
                Assert(p.panel==10 && p.shelfWindow==null && small==new Rect(w.Left,w.Top,w.Width,w.Height),"mini arcade plays inside tank");
                p.Shot("mini-game");
                Assert(p.Hit(new Point(464,75))=="pause","tank arcade pause target");
                p.BackKey();p.Action("leave");p.Action("dismiss");w.UpdateLayout();
                Assert(p.panel==0 && small==new Rect(w.Left,w.Top,w.Width,w.Height),"mini arcade exit");
                p.Action("mini");p.Action("pin");p.Action("pin");
                state.Advance(21600);p.Sync();
                double r=w.Left+w.Width,b=w.Top+w.Width*366/520;
                p.Action("studio");p.Action("decor");p.Action("openUpgrade");p.Action("upgrade");w.UpdateLayout();
                Assert(Math.Abs(r-w.Left-w.Width)<2 && Math.Abs(b-w.Top-w.Width*366/520)<2,"anchor");
                Assert(w.ActualWidth>478 && state.Level==1,"resize upgrade");
                p.Action("mini");w.UpdateLayout();Assert(w.ActualWidth==296,"mini upgrade");p.Action("mini");
                p.Action("b2");p.Action("row1");p.Action("send");p.Action("confirm");
                Assert(p.school.Count==2,"departure");p.Tick(601,false);p.toastEnd=0;
                Assert(state.HasMail,"mail");p.Action("b2");p.Action("mail");w.UpdateLayout();p.PopupShot("letter");
                Assert(!state.HasMail && p.school.Count==state.Fish.Count,"read letter");
                p.ClosePanel();p.TestHost();
                p.Action("settings");p.Action("records");p.Action("writeSlot2");
                if(p.panel==ConfirmPage)p.Action("commitProgress");
                p.BackKey();p.Action("resetProgress");p.Action("commitProgress");w.UpdateLayout();
                Assert(p.g.Level==0 && w.ActualWidth==478 && p.panel==0,"window reset size");
                Assert(p.g.Fish.Count==0 && p.g.OwnedResidents==0 && p.g.Ornaments.Count==0 && p.g.UsedEnvironmentSlots==0,"window reset empty");
                p.g.Guide=0;p.StartAtFirstRun();w.UpdateLayout();
                Assert(w.IsVisible && p.layer==IntPtr.Zero && p.GuideActive,"first run opens the interactive window");
                p.Action("guideSkip");Assert(p.g.Guide==4,"first run guide can be skipped");
                p.Action("mini");p.Action("settings");p.shelfWindow.UpdateLayout();
                Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(125,320))))=="guideOpen","guide settings button");
                p.Action("guideOpen");w.UpdateLayout();
                Assert(p.panel==0 && !p.mini && p.GuideActive && w.ActualWidth==478,"reopen guide from mini mode");
                p.Action("guideSkip");
                p.Action("b0");p.shelfWindow.UpdateLayout();p.PopupShot("new-market");
                Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(128,182))))=="buyFish0","first fish popup");
                p.Action("buyFish0");p.Action("payOffer");p.Action("dismiss");
                Assert(p.g.Fish.Count==1 && p.g.Pearls==4,"first fish from empty window");
                p.Action("studio");p.Action("themeShelf");p.shelfWindow.UpdateLayout();p.PopupShot("new-themes");
                Assert(p.shelfView.ControlAt(new Point(65,132))=="sample25","theme shelf refresh");
                p.Action("sample25");p.Action("placeItem");p.Action("finishDecor");
                Assert(p.g.Ornaments.Single().Floor && p.g.Pearls==2,"first sand purchase");
                p.Action("records");p.Action("readSlot2");p.Action("commitProgress");w.UpdateLayout();
                Assert(p.g.Level==1 && w.ActualWidth==534 && p.g.Fish.Any(f=>f.Name=="锦宝"),"window load size");
                p.Open(12);w.UpdateLayout();p.shelfWindow.UpdateLayout();
                Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(260,114))))=="below","desktop mode button");
                p.failAttachForTest=true;p.Action("below");w.UpdateLayout();
                Assert(p.layer==IntPtr.Zero && p.panel==12 && p.shelfWindow!=null &&
                    w.IsVisible && !p.parked && p.g.Desktop==0 && p.toast.Contains("窗口已保留"),
                    "failed wallpaper switch keeps the interactive window and panel");
                p.failAttachForTest=false;p.BackKey();
                File.WriteAllText("check/window.txt","PASS");
            }catch(Exception ex){File.WriteAllText("check/window.txt",ex.ToString());}
            w.Close();
        };
        app.Run(w);
    }
    void Shot(string name){
        var size=new Size(520,H);
        Height=H;InvalidateVisual();Measure(size);Arrange(new Rect(size));UpdateLayout();
        var b=new RenderTargetBitmap(1040,(int)(H*2),192,192,PixelFormats.Pbgra32);
        b.Render(this);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));
        using(var fs=File.Create(Path.Combine("check",name+".png")))enc.Save(fs);
    }
    static void Assert(bool ok,string name){if(!ok)throw new Exception(name);}
    static void Test(){
        Directory.CreateDirectory("check");
        try{
            Garden g=TestPair(1);
            var p=new Pool(null,g,"");
            p.BuildIcon();new Pool(null,Garden.Start(),"").Shot("initial");
            Assert(g.Fish.Count==2 && g.Capacity==3 && !g.Upgrade(),"start");
            Assert(g.Feed() && !g.Feed(),"feed");
            for(int i=0;i<900;i++)p.Tick(.04,false);
            p.Shot("live");p.Open(1);p.Shot("info");
            for(int i=0;i<6;i++){g.Advance(Garden.FeedCooldown+1);g.Feed();}
            for(int i=0;i<720 && !g.Full;i++)g.Advance(5);
            g.Advance(315);p.Sync();p.Open(2);p.Shot("book");
            Assert(g.Full && g.Born==3,"first baby");
            g.Advance(18000);Assert(g.Fish.Count==3 && g.CanUpgrade,"full");
            p.Open(3);p.Shot("upgrade");
            p.Detail(g.Fish[1]);p.Shot("details");p.Open(5);p.Shot("send");
            Assert(g.Send(g.Fish[2]) && !g.Send(g.Fish[0]),"keep two");
            GrowTestSchool(g,1200);
            while(g.Level<Garden.Prices.Length){Assert(g.Upgrade(),"next");GrowTestSchool(g,28800);Assert(g.Full && g.Fish.Count==g.Capacity,"bounded");}
            Assert(!g.Upgrade() && g.RareCount>=2 && g.Fish.All(f=>g.Available(f.Kind)),"full collection");
            p.Sync();p.ClosePanel();
            for(int i=0;i<475;i++)p.Tick(.04,false);
            p.Shot("full");p.Open(6);p.Shot("album");p.ClosePanel();g.Mini=true;p.Shot("mini");
            var file=Path.GetFullPath("check/test.xml");g.Save(file);g.Save(file);
            string str;
            var loaded=Garden.Load(file,out str);
            Assert(loaded.Fish.Count==16 && loaded.Born==17 && loaded.Mini && loaded.Sent==1,"reload");
            File.WriteAllText(file,"bad");
            Assert(Garden.Load(file,out str).Fish.Count==16 && str.Contains("备份"),"backup");
            CheckThirdFish();CheckSecondFish();CheckGenerations();CheckBreeding();CheckEcology();
            CheckHabits();TestProgress();CheckDecor();CheckDecorExtras();CheckReef();CheckActivities();TestModels();TestSurprises();TestRoutes();MoreTests();CheckGuide();CheckArcadePacing();CheckMemories();CheckScale();CheckPacing();CheckSwimSpread();CheckFeeding();CheckLightingRigs();CheckFramePacing();File.WriteAllText("check/test.txt","PASS");
        }catch(Exception ex){File.WriteAllText("check/test.txt",ex.ToString());Environment.Exit(1);}
    }
}

