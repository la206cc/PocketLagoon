using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

public partial class Pool {
    void TestWindowDrag(){
        win.UpdateLayout();
        var original=new Point(win.Left,win.Top);
        var grab=new Point(235,175);
        try{
            BeginWindowDrag(grab);
            QueueWindowDrag(pressScreen+new Vector(1,1));FlushWindowDrag();
            Assert(!dragging,"small movement stays a click");
            foreach(var screen in System.Windows.Forms.Screen.AllScreens){
                var area=screen.WorkingArea;
                var center=new Point(area.Left+area.Width/2,area.Top+area.Height/2);
                QueueWindowDrag(center);FlushWindowDrag();
                win.UpdateLayout();
                Assert((PointToScreen(grab)-center).Length<2,"cross-monitor drag "+screen.DeviceName);
                dragging=false;
                BeginWindowDrag(grab);
                var target=pressScreen+new Vector(101,17);
                for(int i=0;i<30;i++)QueueWindowDrag(target+new Vector(29-i,0));
                Assert(PointToScreen(grab)==pressScreen,"defer native move until frame");
                FlushWindowDrag();
                win.UpdateLayout();
                Assert((PointToScreen(grab)-target).Length<2,"stationary pointer during drag "+screen.DeviceName);
                var dpi=VisualTreeHelper.GetDpi(win);
                var saved=new Point(win.Left*dpi.DpiScaleX,win.Top*dpi.DpiScaleY);
                Assert((saved-PointToScreen(new Point())).Length<2,"drag updates save position");
            }
        }finally{
            dragging=false;win.Left=original.X;win.Top=original.Y;win.UpdateLayout();
        }
    }
    static void DesktopTest(){
        Directory.CreateDirectory("check");
        var app=new Application();
        var canvas=new Canvas{Width=520,Height=400};
        var w=new Window{Title="泡泡小缸 · 图层检查",ShowInTaskbar=false,ShowActivated=false,Opacity=0,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,Content=canvas};
        var state=TestPair();state.OwnedResidents=63;state.Pinned=false;state.Mini=true;
        var p=new Pool(w,state,Path.GetFullPath("check/desktop.xml"));
        p.integrationTest=true;canvas.Children.Add(p);
        var path="check/desktop.txt";
        File.WriteAllText(path,"START\n");
        int step=0;NativeRect first=new NativeRect();bool entered=false;
        var timer=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(440)};
        state.Desktop=2; // emulate an old overlay save
        w.Loaded+=delegate{
            if(entered)return;
            entered=true;
            p.SetupTray();p.Place();
            timer.Start();
        };
        Rect sample=Rect.Empty;
        int[] baseline=null;
        timer.Tick+=delegate{
            try{
                if(step==0){

                    File.AppendAllText(path,"host="+p.shell+" icons="+p.icons+" "+p.ModeName()+" "+p.attachReason+"\n");
                    if(p.layer==IntPtr.Zero){
                        Assert(!w.IsVisible && p.parked && state.Desktop==1,"safe tray fallback");
                        File.AppendAllText(path,"NATIVE UNAVAILABLE; parked safely\n");timer.Stop();w.Close();return;
                    }
                    Assert(p.BelowIcons(),"verify desktop z-order");
                    Assert(!p.CoversTank(GetParent(p.icons)) && !p.CoversTank(p.iconList) &&
                        !p.CoversTank(p.shell),"desktop focus keeps wallpaper animating");
                    File.AppendAllText(path,"NATIVE VERIFIED "+(p.wall!=null?"color key":p.useLayeredUpload?"layered alpha":"DWM alpha")+"\n");
                    first=p.anchor;
                }
                if(step==1){
                    p.ValidateLayer(path);Assert(!w.IsVisible,"control window not hidden");
                    first=p.anchor;p.TemporaryPanel(2);w.UpdateLayout();
                    var bookOrigin=p.PointToScreen(new Point(0,0));
                    Assert(Math.Abs(bookOrigin.X-first.L)<2 && Math.Abs(bookOrigin.Y-first.T)<2 && p.shelfWindow.IsVisible,"tray book position");
                    p.TemporaryPanel(Studio);Assert(w.IsVisible && p.panel==Studio,"tray editor");
                    w.UpdateLayout();
                    var origin=p.PointToScreen(new Point(0,0));var corner=p.PointToScreen(new Point(520,366));
                    Assert(Math.Abs(origin.X-first.L)<2 && Math.Abs(origin.Y-first.T)<2 &&
                        Math.Abs(corner.X-first.R)<2 && Math.Abs(corner.Y-first.B)<2,"desktop tank fixed during studio");
                    p.Action("sample0");p.Action("placeItem");p.Action("decor");Assert(p.panel==8,"scenery");
                    p.BackKey();Assert(p.panel==Studio,"back to editor");
                }
                if(step==2){
                    p.Action("finishDecor");Assert(p.layer!=IntPtr.Zero && state.Ornaments.Count==1 && state.Pearls==3,"redock with ornament");
                    File.AppendAllText(path,"decor purchase and tray return verified\n");
                    Assert(Math.Abs(first.L-p.anchor.L)<3 && Math.Abs(first.T-p.anchor.T)<3,"anchor after editing");
                    p.TemporaryPanel(Studio);p.Action("toys");p.shelfWindow.UpdateLayout();
                    Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(128,182))))=="float0","actual toy shop controls");
                    p.Action("float0");p.Action("toyBuy");p.Action("dismiss");
                    Assert(state.Floats.Count==1 && state.Pearls==1 && p.BelowIcons(),"toy purchase and redock");
                    File.AppendAllText(path,"toy purchase and tray return verified\n");
                    p.TemporaryPanel(ReefPage);p.shelfWindow.UpdateLayout();
                    Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(128,182))))=="join0","tray reef controls");
                    p.Action("join4");p.Action("animal4");p.BackKey();p.Action("dismiss");
                    Assert(state.InReef(4) && p.BelowIcons() && Math.Abs(first.L-p.anchor.L)<3 &&
                        Math.Abs(first.T-p.anchor.T)<3,"reef panel redock");
                    File.AppendAllText(path,"reef toggle, close-up and tray return verified\n");
                }
                if(step==3){
                    p.ValidateLayer(path);
                    state.Advance(3600);p.Sync();p.DockUpgrade();
                    Assert(state.Level==1 && p.anchor.R-p.anchor.L>first.R-first.L,"upgrade");
                    Assert(Math.Abs(first.R-p.anchor.R)<3 && Math.Abs(first.B-p.anchor.B)<3,"upgrade anchor");
                }
                if((step==4 || step==6 || step==7) && (p.iconRects==null || p.refreshPending) && p.t<40)return;
                if(step==4){
                    p.ValidateLayer(path);
                    Assert(p.iconRects!=null,"icon map");
                    File.AppendAllText(path,"icon bounds="+p.iconRects.Length+"\n");
                    foreach(var icon in p.iconRects){
                        int cx=(int)(icon.Left+icon.Width/2),cy=(int)(icon.Top+icon.Height/2);
                        if(icon.Width<30 || icon.Height<35 || WindowFromPoint(new ScreenPoint{X=cx,Y=cy})!=p.iconList)continue;
                        // Compare only an icon that is fully exposed. A foreground app may cover
                        // part of the icon's rectangle even while its center still hits the desktop.
                        bool exposed=true;
                        for(int q=0;q<9 && exposed;q++){
                            int px=(int)(icon.Left+2+(icon.Width-4)*(q%3)/2.0);
                            int py=(int)(icon.Top+2+(icon.Height-4)*(q/3)/2.0);
                            if(WindowFromPoint(new ScreenPoint{X=px,Y=py})!=p.iconList)exposed=false;
                        }
                        if(!exposed)continue;
                        var box=new Rect(cx-148,cy-104,296,209);
                        var work=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(cx,cy)).WorkingArea;
                        if(!new Rect(work.Left,work.Top,work.Width,work.Height).Contains(box) ||
                           box.IntersectsWith(new Rect(p.anchor.L,p.anchor.T,296,209)))continue;
                        sample=icon;
                        if(p.iconRects.Count(a=>a.IntersectsWith(box))<=3)break;
                    }
                    if(!sample.IsEmpty){
                        int x=(int)(sample.Left+sample.Width/2),y=(int)(sample.Top+sample.Height/2);
                        p.anchor=new NativeRect{L=x-148,T=y-104,R=x+148,B=y+105};
                        baseline=SampleDesktop(p.anchor);
                        p.Rebuild();
                        Assert(p.BelowIcons(),"under test icon");
                    }
                }
                if(step==6){
                    p.ValidateLayer(path);
                    Assert(p.surfaceFrames>2,"continuous display");
                    if(baseline!=null){
                        if(p.surface.Clip==null)File.AppendAllText(path,"clip-null: rects="+(p.iconRects==null?-1:p.iconRects.Length)+" refresh="+p.refreshPending+" reading="+p.readingIcons+" surface="+(p.surface==null)+" gen="+p.layerGeneration+" frames="+p.surfaceFrames+"\n");
                        Assert(p.surface.Clip!=null,"mask on real icons");
                        Assert(p.NearIcon(new ScreenPoint{X=p.anchor.L+148,Y=p.anchor.T+104}),"icon excluded");
                    }
                    if(baseline!=null){
                        var after=SampleDesktop(p.anchor);
                        int changed=0,under=0,other=0,hits=0;
                        for(int i=0;i<after.Length;i++){
                            int x=p.anchor.L+i%296,y=p.anchor.T+i/296;
                            if(sample.Contains(x+.5,y+.5)){
                                under++;
                                if(baseline[i]!=after[i])changed++;
                            }else if(baseline[i]!=after[i])other++;
                            if(i%41==0){
                                var target=WindowFromPoint(new ScreenPoint{X=x,Y=y});
                                if(target==p.layer)hits++;
                            }
                        }
                        File.AppendAllText(path,"icon pixels changed="+changed+"/"+under+"; outside changed="+other+"; fish hits="+hits+"\n");
                        Assert(hits==0,"grid hit test");
                        Assert(other>0,"visible pixels outside icon");
                        Assert(changed==0,"desktop icon or background changed during check");
                        p.FindClearSpot();
                    }
                }
                if(step==7){
                    if(baseline!=null && p.surface.Clip==null)File.AppendAllText(path,"free placement verified\n");
                    p.attachReason="simulated loss";
                    p.Park();Assert(!w.IsVisible && p.layer==IntPtr.Zero && p.parked,"parked");
                    p.Restore();w.UpdateLayout();Assert(p.layer==IntPtr.Zero && w.IsVisible && state.Desktop==0,"restore");
                    p.Open(Studio);p.lastActivity=p.t-601;
                    Assert(!p.UpdateIdleMode() && p.panel==Studio && !state.Clean,"editor protected");
                    p.ClosePanel();p.pending=true;p.lastActivity=p.t-601;
                    Assert(!p.UpdateIdleMode() && p.lastActivity==p.t,"drag protected");
                    p.pending=false;p.lastActivity=p.t-119;
                    Assert(!p.UpdateIdleMode() && !state.Clean,"controls before timeout");
                    p.lastActivity=p.t-120;
                    Assert(!p.UpdateIdleMode() && state.Clean && w.IsVisible,"automatic hide");
                    p.RightPress(2);
                    Assert(!state.Clean && p.lastActivity==p.t,"restore buttons restarts timer");
                    p.lastActivity=p.t-599;
                    Assert(!p.UpdateIdleMode() && state.Clean && p.layer==IntPtr.Zero,"wait for wallpaper");
                    p.lastActivity-=1;
                    Assert(p.UpdateIdleMode() && p.BelowIcons() && !w.IsVisible,"automatic wallpaper");
                }
                if(step==8){
                    // Reattaching starts an asynchronous refresh of the desktop icon map.
                    if((p.iconRects==null || p.refreshPending) && p.t<40)return;
                    Assert(p.iconRects!=null && !p.refreshPending,"icon map after idle transition");
                    p.Restore();w.UpdateLayout();
                    Assert(!state.Clean && p.lastActivity==p.t && w.IsVisible,"fresh interactive session");
                    File.AppendAllText(path,"idle hide, reset and wallpaper verified\n");
                    if(!sample.IsEmpty){
                        var dpi=VisualTreeHelper.GetDpi(w);
                        w.Left=sample.Left/dpi.DpiScaleX;w.Top=sample.Top/dpi.DpiScaleY;
                        p.ClipWindow();Assert(canvas.Clip!=null,"window fallback clip");
                        p.KeepWindowClear();
                        Assert(canvas.Clip!=null || p.home.HasValue,"window avoids icon");
                    }
                    p.Action("min");
                    Assert(w.WindowState==WindowState.Minimized && w.IsVisible,"minimize keeps the tank available");
                    p.Restore();w.UpdateLayout();
                    Assert(w.WindowState==WindowState.Normal && w.IsVisible && p.layer==IntPtr.Zero &&
                        state.Desktop==0,"minimize restore stays interactive");
                    File.AppendAllText(path,"minimize and tray restore verified\n");
                    p.Open(12);w.UpdateLayout();p.shelfWindow.UpdateLayout();
                    Assert(p.shelfView.ControlAt(p.shelfView.ToLocal(PanelScreen(new Point(260,114))))=="below","wallpaper button target");
                    p.failAttachForTest=true;p.Action("below");w.UpdateLayout();
                    Assert(p.layer==IntPtr.Zero && w.IsVisible && p.panel==12 && p.shelfWindow!=null &&
                        !p.parked && state.Desktop==0 && p.toast.Contains("窗口已保留"),
                        "failed wallpaper switch does not collapse the visible window");
                    File.AppendAllText(path,"failed wallpaper switch stays interactive\n");
                    p.failAttachForTest=false;p.Action("below");w.UpdateLayout();
                    Assert(p.layer!=IntPtr.Zero && p.BelowIcons() && p.panel==0 && p.shelfWindow==null &&
                        !p.parked && state.Desktop==1 && !w.IsVisible,"wallpaper switch after clearing failure");
                    p.Restore();w.UpdateLayout();
                    Assert(p.layer==IntPtr.Zero && w.IsVisible && state.Desktop==0,"restore after mode switch test");
                    p.lastActivity=p.t-601;state.Clean=true;p.failAttachForTest=true;
                    Assert(!p.UpdateIdleMode(),"failed idle wallpaper switch");
                    Assert(p.layer==IntPtr.Zero && w.IsVisible && !p.parked && !state.Clean &&
                        p.lastActivity==p.t,"idle wallpaper failure keeps controls and window");
                    p.failAttachForTest=false;
                    File.AppendAllText(path,"idle wallpaper failure keeps window\n");
                    File.AppendAllText(path,"PASS\n");timer.Stop();w.Close();return;
                }
                step++;
            }catch(Exception ex){File.AppendAllText(path,ex.ToString());timer.Stop();w.Close();}
        };
        app.Run(w);
    }
    // Integration test only. Compare in memory without saving any desktop image.
    static int[] SampleDesktop(NativeRect bounds){
        using(var b=new System.Drawing.Bitmap(296,209)){
            using(var g=System.Drawing.Graphics.FromImage(b))
                g.CopyFromScreen(bounds.L,bounds.T,0,0,b.Size);
            var pixels=new int[296*209];
            for(int i=0;i<pixels.Length;i++)pixels[i]=b.GetPixel(i%296,i/296).ToArgb();
            return pixels;
        }
    }
    void ValidateLayer(string path){
        Assert(layer!=IntPtr.Zero && IsWindow(layer) && IsWindowVisible(layer),"visible");
        NativeRect r;GetWindowRect(layer,out r);
        int flags=GetWindowLong(layer,-20);
        var hit=WindowFromPoint(new ScreenPoint{X=(r.R+r.L)/2,Y=(r.B+r.T)/2});
        Assert(BelowIcons(),"native order");
        File.AppendAllText(path,"frames="+surfaceFrames+" bounds="+r.L+","+r.T+" "+(r.R-r.L)+"x"+(r.B-r.T)+" flags="+flags.ToString("x")+" pointer passes="+(hit!=layer)+"\n");
        Assert(surfaceFrames>=2 && r.R>r.L && r.B>r.T,"live render");
        Assert((flags&0x8080020)==0x8080020 && hit!=layer,"click through");
        Assert(Math.Abs(r.L-anchor.L)<3 && Math.Abs(r.T-anchor.T)<3,"position");
        Assert(Math.Abs((r.R-r.L)-(anchor.R-anchor.L))<3,"same width");
    }
}
