using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using Forms=System.Windows.Forms;

public partial class Pool {
    // A separate child surface keeps the WPF window and its taskbar entry restorable.
    sealed class SeaSurface:FrameworkElement {
        public Pool Owner;
        protected override void OnRender(DrawingContext ctx){
            if(Owner==null)return;
            Owner.surfaceFrames++;
            ctx.DrawRectangle(Brushes.Transparent,null,new Rect(RenderSize));

            ctx.PushTransform(new ScaleTransform(RenderSize.Width/520,RenderSize.Height/366));
            Owner.d=ctx;
            try{Owner.Scene();}finally{Owner.d=null;ctx.Pop();}
        }
    }
    SeaSurface surface;
    // Windows 11 24H2+ composites the alpha channel of a layered child's
    // redirection bitmap when DWMWA_REDIRECTIONBITMAP_ALPHA is set.
    sealed class LayerWindow:Forms.NativeWindow{
        public Pool Owner;
        protected override void WndProc(ref Forms.Message m){
            if(m.Msg==0x000F){
                if(Owner!=null && Owner.layer!=IntPtr.Zero){
                    NativePaint ps;
                    IntPtr hdc=BeginPaint(m.HWnd,out ps);
                    try{Owner.BlitLayer(hdc);}finally{EndPaint(m.HWnd,ref ps);}
                }
                return;
            }
            if(m.Msg==0x0014){m.Result=(IntPtr)1;return;}
            base.WndProc(ref m);
        }
    }
    Forms.NotifyIcon tray;
    IntPtr shell,icons,backdrop;
    bool sharedHost;
    bool cursorOnDesktop,parked;
    int surfaceFrames;
    double verifyAt;
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr FindWindow(string cls,string name);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string name);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr wnd,uint msg,IntPtr w,IntPtr l,uint flags,uint millis,out IntPtr value);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr wnd);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr wnd);
    [DllImport("user32.dll",SetLastError=true)] static extern bool SetWindowPos(IntPtr wnd,IntPtr after,int x,int y,int cx,int cy,uint flags);
    [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr wnd,ref ScreenPoint pt);
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(ScreenPoint pt);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern IntPtr GetParent(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h,uint cmd);
    delegate bool Visit(IntPtr h, IntPtr arg);
    [DllImport("user32.dll")] static extern bool EnumWindows(Visit v,IntPtr arg);
    // A raised desktop puts the icon view and wallpaper on sibling layers.
    // The older layout uses two top-level hosts, both owned by Explorer.
    bool LocateDesktop(){
        var zero=IntPtr.Zero;
        var prog=GetShellWindow();
        if(prog==zero)prog=FindWindow("Progman",null);
        icons=shell=backdrop=zero;sharedHost=false;
        if(prog==zero)return false;
        for(int pass=0;pass<3;pass++){
            if(pass!=0 && prog==FindWindow("Progman",null)){
                IntPtr result;
                SendMessageTimeout(prog,0x052C,pass==1?(IntPtr)13:zero,pass==1?(IntPtr)1:zero,2,650,out result);
            }
            IntPtr view=FindWindowEx(prog,zero,"SHELLDLL_DefView",null);
            if(view!=zero && SameDesktopProcess(prog,view) && (GetWindowLong(view,-20)&0x80000)!=0){
                IntPtr worker=FindWindowEx(prog,view,"WorkerW",null);
                while(worker!=zero){
                    if(IsWindowVisible(worker) && SameDesktopProcess(worker,view)){
                        shell=prog;icons=view;backdrop=worker;sharedHost=true;
                        return true;
                    }
                    worker=FindWindowEx(prog,worker,"WorkerW",null);
                }
            }
            EnumWindows(delegate(IntPtr h,IntPtr unused){
                if(!IsWindowVisible(h) || !SameDesktopProcess(prog,h))return true;
                IntPtr def=FindWindowEx(h,zero,"SHELLDLL_DefView",null);
                if(def==zero || !SameDesktopProcess(prog,def))return true;
                var next=FindWindowEx(zero,h,"WorkerW",null);
                while(next!=zero){
                    NativeRect bounds;
                    if(SameDesktopProcess(next,def) && IsWindowVisible(next) &&
                        FindWindowEx(next,zero,"SHELLDLL_DefView",null)==zero && GetWindowRect(next,out bounds) &&
                        bounds.L<=anchor.L && bounds.T<=anchor.T && bounds.R>=anchor.R && bounds.B>=anchor.B){
                        shell=next;icons=def;backdrop=next;
                        return false;
                    }
                    next=FindWindowEx(zero,next,"WorkerW",null);
                }
                return true;
            },zero);
            if(shell!=zero)return true;
        }
        return false;
    }
    void SetupTray(){
        if(tray!=null)return;
        tray=new Forms.NotifyIcon();
        tray.Icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location)??System.Drawing.SystemIcons.Application;
        tray.Text="泡泡小缸 · 双击恢复窗口";
        var menu=new Forms.ContextMenuStrip();
        var status=menu.Items.Add("普通窗口");status.Enabled=false;
        menu.Items.Add("打开互动窗口",null,delegate{Restore();});
        var feed=menu.Items.Add("投喂小鱼",null,delegate{Action("b0");});
        menu.Items.Add("装饰鱼缸",null,delegate{TemporaryPanel(Studio);});
        menu.Items.Add("更换背景与鱼缸",null,delegate{TemporaryPanel(8);});
        menu.Items.Add("打开小游戏",null,delegate{TemporaryPanel(9);});
        menu.Items.Add("存档与设置",null,delegate{TemporaryPanel(SettingsPage);});
        var book=menu.Items.Add("我的小鱼",null,delegate{page=0;TemporaryPanel(2);});
        menu.Items.Add("水族小铺",null,delegate{TemporaryPanel(FishShop);});
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("互动壁纸模式 / 重试",null,delegate{Place(win.IsVisible && !parked);});
        var space=menu.Items.Add("找空位",null,delegate{FindClearSpot();});
        var sense=new Forms.ToolStripMenuItem("鼠标靠近互动");
        sense.Click+=delegate{g.IgnorePointer=!g.IgnorePointer;Save();};
        menu.Items.Add(sense);
        menu.Opening+=delegate{
            NoteActivity();
            status.Text=ModeName();
            book.Text=g.HasNotifications?"● 我的小鱼 · "+(g.HasNews?"新动态":g.NewRares!=0?"新稀有小鱼":"新来信"):"我的小鱼";
            feed.Text=g.Fish.Count==0?"投喂小鱼（空缸）":g.Clock<g.FeedAt?"投喂小鱼 · "+Garden.Duration(g.FeedAt-g.Clock)+"后可喂":"投喂小鱼";
            feed.Enabled=g.Fish.Count>0 && g.Clock>=g.FeedAt;
            sense.Checked=!g.IgnorePointer;
            space.Text=g.Locked?"找空位（位置已锁定）":"找空位";
            space.Enabled=layer!=IntPtr.Zero && !g.Locked && iconRects!=null && !refreshPending && t<validUntil;

        };
        menu.Items.Add("退出泡泡小缸",null,delegate{win.Close();});
        tray.ContextMenuStrip=menu;
        tray.DoubleClick+=delegate{Restore();};
        tray.Visible=true;
    }
    void DisposeDesktop(){
        DropSurface();
        if(tray!=null){
            tray.Visible=false;tray.ContextMenuStrip.Dispose();tray.Icon.Dispose();tray.Dispose();tray=null;
        }
    }
    void DropSurface(){
        layerGeneration++;
        cursorOnDesktop=false;hover="";duckWait=pearlWait=nearUntil=0;
        nearby=false;iconList=IntPtr.Zero;
        var oldWall=wall;wall=null;
        if(surface!=null){surface.Owner=null;surface=null;}
        if(oldWall!=null && !oldWall.IsDisposed)oldWall.Dispose();
        var oldLayer=layer;layer=IntPtr.Zero;
        if(layerWindow!=null){try{layerWindow.ReleaseHandle();}catch{}layerWindow=null;}
        FreeLayerSurface();
        if(oldLayer!=IntPtr.Zero && IsWindow(oldLayer))DestroyWindow(oldLayer);
    }
    void Restore(){RestoreWindow(false);}
    void RestoreWindow(bool keepTank){
        NoteActivity();
        bool docked=layer!=IntPtr.Zero;
        resumeDock=0;DropSurface();g.Desktop=0;g.Clean=false;panel=0;CloseEdit();ResetRoute();
        loginRetries=0;parked=false;
        iconList=icons==IntPtr.Zero?IntPtr.Zero:FindWindowEx(icons,IntPtr.Zero,"SysListView32",null);
        mouseHeld=false;refreshPending=false;scanAt=t;
        if(!keepTank){Resize();KeepWindowClear();}
        else if(docked){
            var pos=PresentationSource.FromVisual(win).CompositionTarget.TransformFromDevice.Transform(new Point(anchor.L,anchor.T));
            win.Left=pos.X;win.Top=pos.Y;
        }
        if(!integrationTest){win.ShowInTaskbar=true;win.Opacity=1;win.ShowActivated=true;}
        win.Show();win.WindowState=WindowState.Normal;win.Topmost=g.Pinned;
        if(!integrationTest)win.Activate();
        Save();UpdateTray();InvalidateVisual();
    }
    // A raised desktop child is composited by DWM. On Windows 11 24H2+ the
    // DWMWA_REDIRECTIONBITMAP_ALPHA attribute makes DWM honour the alpha
    // channel of the redirection bitmap, keeping the glass edge smooth.
    IntPtr layer;
    HwndSource wall;
    const uint WaterKey=0xF5E1AB;
    LayerWindow layerWindow;
    bool useLayeredUpload;
    [StructLayout(LayoutKind.Sequential)]
    struct AlphaBlend {public byte Operation,Flags,Opacity,Format;}
    [DllImport("user32.dll",SetLastError=true)]
    static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr dst,IntPtr position,ref ScreenPoint size,
        IntPtr src,ref ScreenPoint origin,uint key,ref AlphaBlend blend,uint flags);
    IntPtr layerDib,layerDC,layerBits;
    RenderTargetBitmap layerBitmap;
    // Native wallpaper is rebuilt after editing the tank. Keep static layers
    // at its exact pixel size, independent of the live Explorer icon clip.
    DrawingGroup waterLayer,glassLayer;
    void DrawLayer(ref DrawingGroup cache,Action paint){
        if(layerBitmap==null){paint();return;}
        if(cache==null){
            var visual=new DrawingVisual();
            var outer=d;
            try{
                using(d=visual.RenderOpen()){
                    S(layerW/520.0,layerH/366.0);
                    paint();Pop();
                }
            }finally{d=outer;}
            var image=new RenderTargetBitmap(layerW,layerH,96,96,PixelFormats.Pbgra32);
            image.Render(visual);image.Freeze();
            var group=new DrawingGroup();
            // Already pixel matched. Leave moving fish and sprites bilinear.
            RenderOptions.SetBitmapScalingMode(group,BitmapScalingMode.NearestNeighbor);
            using(var context=group.Open())context.DrawImage(image,new Rect(0,0,520,366));
            group.Freeze();cache=group;
        }
        d.DrawDrawing(cache);
    }
    int layerW,layerH;
    [StructLayout(LayoutKind.Sequential)] struct NativePaint{
        public IntPtr hdc;public int fErase;public NativeRect rcPaint;public int fRestore,fIncUpdate;
        [MarshalAs(UnmanagedType.ByValArray,SizeConst=32)] public byte[] rgbReserved;
    }
    [StructLayout(LayoutKind.Sequential)] struct BitmapInfoHeader{
        public uint biSize;public int biWidth,biHeight;public ushort biPlanes,biBitCount;
        public uint biCompression,biSizeImage;public int biXPelsPerMeter,biYPelsPerMeter;
        public uint biClrUsed,biClrImportant;
    }
    [DllImport("user32.dll",SetLastError=true)] static extern bool SetLayeredWindowAttributes(IntPtr h,uint key,byte alpha,int flags);
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd,int attribute,ref int value,int size);
    [DllImport("user32.dll")] static extern bool InvalidateRect(IntPtr hwnd,IntPtr rect,bool erase);
    [DllImport("user32.dll")] static extern bool UpdateWindow(IntPtr hwnd);
    [DllImport("user32.dll")] static extern IntPtr BeginPaint(IntPtr hwnd,out NativePaint ps);
    [DllImport("user32.dll")] static extern bool EndPaint(IntPtr hwnd,ref NativePaint ps);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    [DllImport("gdi32.dll",SetLastError=true)] static extern IntPtr CreateDIBSection(IntPtr hdc,ref BitmapInfoHeader bmi,uint usage,out IntPtr bits,IntPtr section,uint offset);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr hdc,IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr hdc);
    [DllImport("gdi32.dll",SetLastError=true)] static extern bool BitBlt(IntPtr dst,int x,int y,int w,int h,IntPtr src,int sx,int sy,uint rop);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern IntPtr CreateWindowEx(int ex,string cls,string title,int style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
    [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr h);
    void FreeLayerSurface(){
        if(layerDC!=IntPtr.Zero){DeleteDC(layerDC);layerDC=IntPtr.Zero;}
        if(layerDib!=IntPtr.Zero){DeleteObject(layerDib);layerDib=IntPtr.Zero;}
        useLayeredUpload=false;
        layerBits=IntPtr.Zero;layerBitmap=null;layerW=layerH=0;
        waterLayer=glassLayer=null;
    }
    void BlitLayer(IntPtr hdc){
        if(layerDC!=IntPtr.Zero && layerW>0 && layerH>0)BitBlt(hdc,0,0,layerW,layerH,layerDC,0,0,0x00CC0020);
    }
    bool PaintDesktopFrame(){
        if(layer==IntPtr.Zero || surface==null || layerBitmap==null)return false;
        surface.InvalidateVisual();
        if(surface.RenderSize.Width!=layerW || surface.RenderSize.Height!=layerH){
            surface.Measure(new Size(layerW,layerH));surface.Arrange(new Rect(0,0,layerW,layerH));
        }
        surface.UpdateLayout();
        layerBitmap.Clear();layerBitmap.Render(surface);
        layerBitmap.CopyPixels(Int32Rect.Empty,layerBits,layerW*layerH*4,layerW*4);
        if(useLayeredUpload){
            var size=new ScreenPoint{X=layerW,Y=layerH};
            var origin=new ScreenPoint();
            var blend=new AlphaBlend{Opacity=255,Format=1}; // AC_SRC_ALPHA, premultiplied BGRA
            // A transient failure (e.g. shell restart) can retry on the next frame.
            return UpdateLayeredWindow(layer,IntPtr.Zero,IntPtr.Zero,ref size,layerDC,ref origin,0,ref blend,2);
        }
        InvalidateRect(layer,IntPtr.Zero,false);UpdateWindow(layer);
        return true;
    }
    void AttachSurface(ScreenPoint pos,int width,int height){
        layerGeneration++;
        surfaceFrames=0;
        layer=CreateWindowEx(0x080800A0,"STATIC","",0x46000000,pos.X,pos.Y,width,height,shell,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
        if(layer==IntPtr.Zero)
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        int alpha=1;
        // SetLayeredWindowAttributes blocks UpdateLayeredWindow on the same HWND.
        useLayeredUpload=DwmSetWindowAttribute(layer,39,ref alpha,4)!=0 ||
            !SetLayeredWindowAttributes(layer,0,255,2);
        var bmi=new BitmapInfoHeader{biSize=(uint)Marshal.SizeOf(typeof(BitmapInfoHeader)),biWidth=width,biHeight=-height,biPlanes=1,biBitCount=32,biCompression=0};
        layerDC=CreateCompatibleDC(IntPtr.Zero);
        layerDib=CreateDIBSection(layerDC,ref bmi,0,out layerBits,IntPtr.Zero,0);
        if(layerDC==IntPtr.Zero || layerDib==IntPtr.Zero || layerBits==IntPtr.Zero)
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        SelectObject(layerDC,layerDib);
        layerW=width;layerH=height;
        layerBitmap=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        surface=new SeaSurface{Owner=this};
        if(!useLayeredUpload){
            layerWindow=new LayerWindow{Owner=this};layerWindow.AssignHandle(layer);
        }
        if(!PaintDesktopFrame()){
            FreeLayerSurface();
            AttachLegacySurface(pos,width,height);
            return;
        }
        // Only show the first frame once the real z-order has been established.
        IntPtr after=sharedHost?icons:IntPtr.Zero;
        if(!SetWindowPos(layer,after,pos.X,pos.Y,width,height,0x10))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        if(!BelowIcons())throw new InvalidOperationException("incorrect desktop z-order "+GetWindowLong(layer,-20).ToString("X"));
        if(!SetWindowPos(layer,IntPtr.Zero,0,0,0,0,0x57))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        if(!BelowIcons())throw new InvalidOperationException("order changed on show");
        PaintDesktopFrame();
        NativeRect native;
        if(!IsWindowVisible(layer)||!GetWindowRect(layer,out native)||native.R<=native.L||native.B<=native.T||surfaceFrames==0)
            throw new InvalidOperationException("surface not visible");
        verifyAt=t+.6;hover="";nearby=false;lastVisualActivity=t;
    }
    // Last resort for hosts that reject both per-pixel alpha paths.
    void AttachLegacySurface(ScreenPoint pos,int width,int height){
        // Keep the tank opaque. Only the keyed background should disappear.
        if(!SetLayeredWindowAttributes(layer,WaterKey,255,3))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        var args=new HwndSourceParameters("PocketLagoon.Desktop");
        args.ParentWindow=layer;
        args.WindowStyle=0x56000000;
        args.ExtendedWindowStyle=0x08000020;
        args.SetPosition(0,0);args.SetSize(width,height);
        wall=new HwndSource(args);
        wall.CompositionTarget.BackgroundColor=Color.FromRgb(0xAB,0xE1,0xF5);
        wall.SizeToContent=SizeToContent.Manual;
        surface=new SeaSurface{Owner=this};
        wall.RootVisual=surface;
        IntPtr after=sharedHost?icons:IntPtr.Zero;
        if(!SetWindowPos(layer,after,pos.X,pos.Y,width,height,0x10))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        if(!BelowIcons())throw new InvalidOperationException("incorrect desktop z-order "+GetWindowLong(layer,-20).ToString("X"));
        if(!SetWindowPos(layer,IntPtr.Zero,0,0,0,0,0x57))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        if(!BelowIcons())throw new InvalidOperationException("order changed on show");
        var scale=wall.CompositionTarget.TransformFromDevice.Transform(new Point(width,height));
        surface.Measure(new Size(scale.X,scale.Y));surface.Arrange(new Rect(0,0,scale.X,scale.Y));surface.UpdateLayout();
        NativeRect native;
        if(!IsWindowVisible(layer)||!GetWindowRect(layer,out native)||native.R<=native.L||native.B<=native.T||surfaceFrames==0)
            throw new InvalidOperationException("surface not visible");
        verifyAt=t+.6;hover="";nearby=false;lastVisualActivity=t;
    }
    static bool DesktopBusy(){
        // No hook, capture, replay, or interpretation of desktop clicks.
        return GetAsyncKeyState(1)<0 || GetAsyncKeyState(2)<0 || GetAsyncKeyState(4)<0 ||
               GetAsyncKeyState(5)<0 || GetAsyncKeyState(6)<0;
    }
    bool DesktopPointer(){
        cursorOnDesktop=false;
        if(t>=verifyAt && !CheckDesktop())return false;
        if(layer==IntPtr.Zero || !IsWindow(layer) || surface==null || surface.ActualWidth<1 || surface.ActualHeight<1)return false;
        if(!RefreshDesktopInput())return false;
        ScreenPoint p;
        if(iconList==IntPtr.Zero || g.IgnorePointer || t<quietUntil || !GetCursorPos(out p) ||
           p.X<anchor.L || p.X>=anchor.R || p.Y<anchor.T || p.Y>=anchor.B ||
           WindowFromPoint(p)!=iconList || NearIcon(p))return false;
        finger=new Point((p.X-anchor.L)*520.0/(anchor.R-anchor.L),(p.Y-anchor.T)*366.0/(anchor.B-anchor.T));
        cursorOnDesktop=Geo(tank).FillContains(finger);
        return cursorOnDesktop;
    }
    bool RefreshDesktopInput(){
        bool busy=DesktopBusy();
        if(busy){
            ScreenPoint held;
            if(!mouseHeld && GetCursorPos(out held) && WindowFromPoint(held)==iconList)mouseHeld=true;
            quietUntil=t+.4;
            return false;
        }
        if(mouseHeld){
            mouseHeld=false;refreshPending=true;scanAt=t+.12;
        }
        if(t>=scanAt)ScanIcons();
        return true;
    }
    const int HideAfterMinutes=2,WallpaperAfterMinutes=10;
    double lastActivity;
    void NoteActivity(){lastActivity=t;}
    bool UpdateIdleMode(){
        if(layer!=IntPtr.Zero || parked)return false;
        if(panel!=0 || pending || movingItem || resumeDock!=0 ||
           (tray!=null && tray.ContextMenuStrip.Visible)){
            NoteActivity();return false;
        }
        // Do not hide or dock the window while someone is still on the first-run guide.
        if(g.Guide==0){NoteActivity();return false;}
        double elapsed=t-lastActivity;
        if(elapsed>=WallpaperAfterMinutes*60){
            if(Place(true))return true;
            // Explorer may be restarted or busy. Keep the interactive window and
            // wait for a fresh idle period instead of hiding or retrying every frame.
            lastActivity=t;
            return false;
        }
        if(!g.Clean && elapsed>=HideAfterMinutes*60){
            // Keep the original inactivity deadline and the current window position.
            g.Clean=true;hover="";touched=null;hit.Clear();
            UpdateTray();InvalidateVisual();
        }
        return false;
    }
    void CleanView(bool on){
        g.Clean=on;ClosePanel();toastEnd=0;hover="";Save();UpdateTray();
    }
    bool DesktopAction(string id){
        switch(id){
            case "desktop":Open(12);break;
            case "lock":g.Locked=!g.Locked;Save();break;
            case "hideui":CleanView(true);break;
            case "below":Place(true);break;

            default:return false;
        }
        return true;
    }
    void DesktopPanel(){
        Btn("settings","存档与设置",272,45,137,32);
        Btn("below","互动壁纸模式",72,94,376,40,true);
        R(72,146,376,62,15,"#FFF8E8/#FFFDF5","#FFE1AE",1.2);
        Txt("1  收起按钮后：在鱼缸上双击鼠标右键显示按钮",84,165,12.5,ink,true,-1,352);
        Txt("2  互动壁纸模式：双击 Windows 右下角托盘小鱼恢复窗口",84,186,12.5,"#7B5420",true,-1,352);
        Txt("首页闲置 "+HideAfterMinutes+" 分钟收起按钮，"+WallpaperAfterMinutes+" 分钟进入互动壁纸模式。",74,226,12.5,sub,false,-1,378);
        DesktopSwitch("sense","靠近互动",g.IgnorePointer?"安静观赏，仍可从托盘投喂":"悬停玩具投喂，停留珍珠泡泡收集",!g.IgnorePointer,244);
        Btn("lock",g.Locked?"解锁位置  L":"锁定位置  L",72,298,180,38,g.Locked);
        Btn("hideui","收起按钮  H",268,298,180,38);
    }
    void DesktopSwitch(string id,string title,string detail,bool on,double y){
        bool over=hover==id;
        Target(id,67,y,386,40);
        Txt(title+"  ·  "+(on?"已开启":"已关闭"),77,y+13,15,over?mint:ink,true,-1,292);
        Txt(detail,77,y+29,11.5,sub,false,-1,292);
        R(384,y+7,54,26,13,on?(over?"#129D93":"#18B6A4"):(over?"#9ABBC3":"#AAC8CD"));
        E(on?425:397,y+20,10,10,white);
    }
}
