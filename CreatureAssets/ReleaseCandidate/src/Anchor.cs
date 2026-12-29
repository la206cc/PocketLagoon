using System;
using System.Windows;
using System.Runtime.InteropServices;
using System.IO;

public partial class Pool {
    [StructLayout(LayoutKind.Sequential)]struct NativeRect {public int L,T,R,B;}
    [DllImport("user32.dll")]static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")]static extern int GetWindowLong(IntPtr h,int index);
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
    [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr h,out NativeRect r);
    int resumeDock;
    NativeRect savedDock;
    double savedLeft,savedTop;
    double duckWait;
    bool duckServed;
    Point servedAt;
    const double HoverSeconds=1.25;
    void UpdateToyHover(double dt,bool overWindow){
        bool over=layer!=IntPtr.Zero?cursorOnDesktop:overWindow;
        bool sensing=over && panel==0 && !pending && !dragging && !g.IgnorePointer;
        int floating=sensing?ToyAt(finger):-1;
        // The ball and boat can jump out from under a stationary pointer.
        if(duckServed && sensing && floating<0 && (finger-servedAt).Length<3)return;
        if(floating!=hoverToy){hoverToy=floating;duckWait=0;duckServed=false;}
        if(hoverToy<0 || duckServed)return;
        if(g.Fish.Count>0 && g.Clock<g.FeedAt){duckWait=0;return;}
        duckWait+=dt;
        if(duckWait<HoverSeconds)return;
        duckWait=0;duckServed=true;servedAt=finger;
        PlayToy(hoverToy);
        if(g.Fish.Count>0)Action("b0");
    }
    void DuckProgress(Point center){
        if(duckWait<=0 || duckServed)return;
        for(int i=0;i<20;i++){
            double a=i*Math.PI/10;
            E(center.X+Sin(a)*29*g.ContentScale,center.Y-Cos(a)*27*g.ContentScale,2.45,2.45,i*HoverSeconds<20*duckWait?"#FFBC42":"#7AFFFFFF",white,.7);
        }
    }
    string attachReason="";
    bool failAttachForTest;
    NativeRect anchor;
    static bool SameDesktopProcess(IntPtr a,IntPtr b){
        uint x,y;GetWindowThreadProcessId(a,out x);GetWindowThreadProcessId(b,out y);return x!=0 && x==y;
    }
    static bool InFrontOf(IntPtr higher,IntPtr lower){
        if(higher==IntPtr.Zero || lower==IntPtr.Zero || higher==lower)return false;
        IntPtr h=GetWindow(lower,3);
        for(int n=0;n<4096 && h!=IntPtr.Zero;n++,h=GetWindow(h,3))
            if(h==higher)return true;
        return false;
    }
    bool BelowIcons(){
        if(layer==IntPtr.Zero || !IsWindow(layer) || !IsWindow(icons) || !IsWindowVisible(backdrop))return false;
        IntPtr fish=layer;
        if(GetParent(fish)!=shell || (GetWindowLong(fish,-20)&0x8080020)!=0x8080020)return false;
        if(sharedHost){
            return GetParent(icons)==shell && GetParent(backdrop)==shell &&
                   InFrontOf(icons,fish) && InFrontOf(fish,backdrop);
        }
        return shell==backdrop && InFrontOf(GetParent(icons),shell);
    }
    bool RepairLayer(){
        if(BelowIcons() && IsWindowVisible(layer))return true;
        if(!IsWindow(icons) || !IsWindow(backdrop) || GetParent(layer)!=shell)return false;
        if(sharedHost && (GetParent(icons)!=shell || GetParent(backdrop)!=shell))return false;
        return SetWindowPos(layer,sharedHost?icons:IntPtr.Zero,0,0,0,0,0x53) &&
            IsWindowVisible(layer) && BelowIcons();
    }
    string ModeName(){
        if(parked)return g.Desktop==0?"已收起到托盘":"已收起 · 等待重试";
        if(layer==IntPtr.Zero)return g.Clean?"观赏窗口":g.Locked?"已锁定位置":"互动窗口";
        return BelowIcons()?"互动壁纸模式":"正在检查桌面图层";
    }
    void RecordDock(string message){
        if(tray!=null)tray.Text="泡泡小缸 · "+ModeName()+" · 双击恢复";
        try{
            string path=Path.Combine(Path.GetDirectoryName(file),"desktop-status.txt");
            File.WriteAllText(path,DateTime.Now.ToString("s")+"  "+ModeName()+Environment.NewLine+message);
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void UpdateTray(){
        if(tray!=null)tray.Text="泡泡小缸 · "+ModeName()+" · 双击恢复";
    }
    void TemporaryPanel(int which){
        int restore=layer==IntPtr.Zero?resumeDock:g.Desktop;
        if(layer!=IntPtr.Zero){savedDock=anchor;savedLeft=win.Left;savedTop=win.Top;}
        RestoreWindow(true);resumeDock=restore;
        if(restore!=0)g.Desktop=restore;
        Open(which);Save();
    }
    void ResizeSavedDock(int oldLevel){
        if(resumeDock==0 || g.Level==oldLevel || testMode)return;
        double ratio=TankWidth(g.Level,g.Mini)/TankWidth(oldLevel,g.Mini);
        var bounds=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(savedDock.R-1,savedDock.B-1)).WorkingArea;
        int w=(int)Math.Round((savedDock.R-savedDock.L)*ratio);
        int h=(int)Math.Round((savedDock.B-savedDock.T)*ratio);
        double fit=Math.Min(1,Math.Min(bounds.Width/(double)w,bounds.Height/(double)h));
        w=(int)Math.Round(w*fit);h=(int)Math.Round(h*fit);
        int left=Math.Max(bounds.Left,savedDock.R-w),top=Math.Max(bounds.Top,savedDock.B-h);
        savedDock=new NativeRect{L=left,T=top,R=left+w,B=top+h};
        var pos=PresentationSource.FromVisual(win).CompositionTarget.TransformFromDevice.Transform(new Point(left,top));
        savedLeft=pos.X;savedTop=pos.Y;
    }
    void FinishTemporaryPanel(){
        resumeDock=0;
        home=null;anchor=savedDock;win.Left=savedLeft;win.Top=savedTop;win.UpdateLayout();
        Rebuild();
    }
    void DockUpgrade(){
        if(!g.CanUpgrade)return;
        if(layer==IntPtr.Zero){Action("upgrade");return;}
        if(!g.Upgrade())return;
        Resize();win.UpdateLayout();
        double scale=TankWidth(g.Level,g.Mini)/TankWidth(g.Level-1,g.Mini);
        int w=(int)Math.Round((anchor.R-anchor.L)*scale),h=(int)Math.Round((anchor.B-anchor.T)*scale);
        var screen=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(anchor.R-1,anchor.B-1)).WorkingArea;
        int x=Math.Max(screen.Left,anchor.R-w),y=Math.Max(screen.Top,anchor.B-h);
        anchor=new NativeRect{L=x,T=y,R=x+w,B=y+h};
        var point=PresentationSource.FromVisual(win).CompositionTarget.TransformFromDevice.Transform(new Point(x,y));
        win.Left=point.X;win.Top=point.Y;
        Rebuild();Burst(260,211,2,24);
    }
    // Keep the visible fish area, excluding the controls, in physical screen coordinates.
    int loginRetries;
    double retryAfter;
    void StartDesktop(bool atLogin){
        loginRetries=atLogin?4:0;
        Place();
    }
    void RetryDesktop(){
        if(loginRetries==0 || !parked || g.Desktop!=1 || t<retryAfter)return;
        loginRetries--;
        Rebuild();
    }
    // Try to create and verify the desktop surface without changing the
    // interactive window's mode yet. A transient Explorer failure must not
    // close the panel or hide an already visible tank.
    bool TryAttachDesktop(){
        int width=anchor.R-anchor.L,height=anchor.B-anchor.T;
        DropSurface();toastEnd=0;
        ((System.Windows.Controls.Canvas)win.Content).Clip=null;
        var pos=new ScreenPoint{X=anchor.L,Y=anchor.T};
        attachReason="";
        if(failAttachForTest){attachReason="simulated desktop failure";return false;}
        try{
            if(!LocateDesktop())throw new InvalidOperationException("desktop host unavailable");
            var local=pos;
            if(!ScreenToClient(shell,ref local))throw new InvalidOperationException("desktop coordinates");
            AttachSurface(local,width,height);
            NativeRect actual;
            if(!GetWindowRect(layer,out actual) || Math.Abs(actual.L-pos.X)>3 || Math.Abs(actual.T-pos.Y)>3 ||
               Math.Abs(actual.R-anchor.R)>3 || Math.Abs(actual.B-anchor.B)>3 || !BelowIcons())
                throw new InvalidOperationException("desktop position or order");
            attachReason=sharedHost?"DefView > aquarium > WorkerW":"icon host > wallpaper host with aquarium";
            return true;
        }catch(Exception ex){
            var error=ex.GetBaseException();
            var native=error as System.ComponentModel.Win32Exception;
            attachReason=native==null?error.GetType().Name+" "+error.Message:"Win32 "+native.NativeErrorCode;
            DropSurface();
            return false;
        }
    }
    void CommitDesktopAttachment(int width,int height){
        // Let the foreground window settle after hiding the interactive tank.
        desktopWarmUntil=t+1;
        loginRetries=0;parked=false;g.Desktop=1;ResetIcons();Save();
        RecordDock("native "+width+" x "+height+" "+attachReason);
    }
    bool Place(bool keepWindowOnFailure=false){
        resumeDock=0;
        if(layer==IntPtr.Zero){
            if(win.WindowState!=WindowState.Normal)win.WindowState=WindowState.Normal;
            if(home.HasValue){win.Left=home.Value.X;win.Top=home.Value.Y;home=null;}
            win.UpdateLayout();
            var a=PointToScreen(new Point(0,0));var b=PointToScreen(new Point(520,366));
            anchor=new NativeRect{L=(int)Math.Round(a.X),T=(int)Math.Round(a.Y),R=(int)Math.Round(b.X),B=(int)Math.Round(b.Y)};
        }
        int width=anchor.R-anchor.L,height=anchor.B-anchor.T;
        if(!TryAttachDesktop()){
            if(!keepWindowOnFailure){Park();return false;}
            parked=false;loginRetries=0;
            bool wasDocked=g.Desktop!=0;
            g.Desktop=0;
            // The player asked to switch from a visible interactive window.
            // Keep that exact place usable instead of parking it in the tray.
            if(g.Clean && panel==0)CleanView(false);
            KeepWindowClear();
            Say("暂时无法进入互动壁纸模式，窗口已保留，请稍后重试",4);
            RecordDock("not attached: "+attachReason);
            UpdateTray();InvalidateVisual();
            if(wasDocked)Save();
            return false;
        }
        CommitDesktopAttachment(width,height);
        // The desktop surface is verified. Only now may the settings panel and
        // interactive window be removed from view.
        ClosePanel(false);
        if(win.IsVisible)win.Hide();
        return true;
    }
    void Rebuild(){
        int width=anchor.R-anchor.L,height=anchor.B-anchor.T;
        if(!TryAttachDesktop()){Park();return;}
        CommitDesktopAttachment(width,height);
        if(win.IsVisible)win.Hide();
    }
    void Park(){
        DropSurface();parked=true;g.Desktop=1;Save();
        win.Hide();
        RecordDock("not attached: "+attachReason);
        if(loginRetries>0){retryAfter=t+3*(5-loginRetries);return;}
        if(tray!=null && !integrationTest)tray.ShowBalloonTip(3500,"鱼缸已收起","无法确认桌面图层。右键托盘小鱼可重试。",System.Windows.Forms.ToolTipIcon.Info);
    }
    bool CheckDesktop(){
        verifyAt=t+.6;
        if(!IsWindow(layer) || !IsWindow(shell) || !IsWindow(icons) ||
           GetParent(layer)!=shell || !RepairLayer()){
            Rebuild();return false;
        }
        if(!IsWindow(iconList) || GetParent(iconList)!=icons)ResetIcons();
        NativeRect actual;
        var hwnd=layer;
        if(GetWindowRect(hwnd,out actual) && (Math.Abs(actual.L-anchor.L)>2||Math.Abs(actual.T-anchor.T)>2)){
            var p=new ScreenPoint{X=anchor.L,Y=anchor.T};
            if(ScreenToClient(shell,ref p))
                SetWindowPos(hwnd,IntPtr.Zero,p.X,p.Y,anchor.R-anchor.L,anchor.B-anchor.T,0x14);
        }
        return true;
    }
}
