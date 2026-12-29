using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;

public partial class Pool {
    // One outstanding wake-up, including when the UI thread is busy. A private
    // high-resolution timer avoids changing the system-wide timer resolution.
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]
    static extern SafeWaitHandle CreateWaitableTimerEx(IntPtr attributes,string name,uint flags,uint access);
    [DllImport("kernel32.dll")]
    static extern bool SetWaitableTimer(SafeWaitHandle timer,ref long due,int period,IntPtr callback,IntPtr arg,bool resume);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr hwnd,uint flags);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd,out NativeRect rect);
    // Keep the same art and full resolution. Only the cadence changes while the
    // tank is not being looked at or used; interaction immediately restores it.
    const double IdleAfter=3.0,CoveredTick=1.0/4.0;
    double desktopWarmUntil,lastVisualActivity;
    bool frameCovered;
    static double FramePeriodFor(bool idle,bool covered,bool foreground,bool slowActive,double idleFor){
        if(idle)return 1.0;
        if(covered)return CoveredTick;
        return slowActive || (!foreground && idleFor>=IdleAfter)?1.0/30:1.0/60;
    }
    // A maximized window on a second monitor need not have focus. Check
    // what actually sits over the tank, then require full client coverage.
    static IntPtr WindowOver(NativeRect bounds){
        var center=new ScreenPoint{X=(bounds.L+bounds.R)/2,Y=(bounds.T+bounds.B)/2};
        return GetAncestor(WindowFromPoint(center),2); // GA_ROOT
    }
    bool CoversBounds(IntPtr top,NativeRect bounds){
        // On a split desktop, clicking empty space activates the WorkerW
        // containing DefView. It is neither Progman nor the wallpaper host.
        if(top==IntPtr.Zero || top==shell || top==backdrop || top==icons || top==iconList ||
           top==GetShellWindow() || (icons!=IntPtr.Zero && top==GetParent(icons)))return false;
        NativeRect client;
        var origin=new ScreenPoint{X=bounds.L,Y=bounds.T};
        return IsWindowVisible(top) && (GetWindowLong(top,-20)&0x80020)==0 &&
            GetClientRect(top,out client) && ScreenToClient(top,ref origin) &&
            origin.X>=0 && origin.Y>=0 && origin.X+bounds.R-bounds.L<=client.R &&
            origin.Y+bounds.B-bounds.T<=client.B;
    }
    bool CoversTank(IntPtr top){
        return CoversBounds(top,anchor);
    }
    // A normal topmost window cannot be hidden by a non-topmost foreground app.
    // Popup panels are interactive surfaces, so they keep their own full cadence.
    bool MainFrameCovered(){
        if(win==null || layer!=IntPtr.Zero || parked || !win.IsVisible ||
           win.WindowState!=WindowState.Normal || panel!=0 || shelfWindow!=null)return false;
        var hwnd=new WindowInteropHelper(win).Handle;
        NativeRect bounds;
        if(!GetWindowRect(hwnd,out bounds))return false;
        var top=WindowOver(bounds);
        if(top==IntPtr.Zero || top==hwnd)return false;
        if(win.Topmost && (GetWindowLong(top,-20)&0x8)==0)return false;
        return CoversBounds(top,bounds);
    }
    bool DesktopFrameDue(){
        if(t<desktopWarmUntil || !CoversTank(WindowOver(anchor)))return true;
        frameCovered=true;
        // Do not repaint a frame nobody can see. The next visible frame is
        // scheduled as soon as this check detects that the cover is gone.
        return false;
    }
    [DllImport("user32.dll")] static extern IntPtr RegisterPowerSettingNotification(IntPtr hwnd,ref Guid id,uint flags);
    [DllImport("user32.dll")] static extern bool UnregisterPowerSettingNotification(IntPtr handle);
    [DllImport("wtsapi32.dll")] static extern bool WTSRegisterSessionNotification(IntPtr hwnd,uint flags);
    [DllImport("wtsapi32.dll")] static extern bool WTSUnRegisterSessionNotification(IntPtr hwnd);
    static readonly Guid SessionDisplayStatus=new Guid("2B84C20E-AD23-4DDF-93DB-05FFBD7EFCA5");
    bool displayOff,sessionLocked;
    void WatchDisplay(){
        win.SourceInitialized+=delegate{
            var hwnd=new WindowInteropHelper(win).Handle;
            HwndSource.FromHwnd(hwnd).AddHook(DisplayMessage);
            var setting=SessionDisplayStatus;
            var power=RegisterPowerSettingNotification(hwnd,ref setting,0);
            bool session=WTSRegisterSessionNotification(hwnd,0);
            win.Closed+=delegate{
                if(power!=IntPtr.Zero)UnregisterPowerSettingNotification(power);
                if(session)WTSUnRegisterSessionNotification(hwnd);
            };
        };
    }
    IntPtr DisplayMessage(IntPtr hwnd,int message,IntPtr code,IntPtr data,ref bool handled){
        if(message==0x02B1){ // WM_WTSSESSION_CHANGE
            if(code==(IntPtr)7)sessionLocked=true;
            if(code==(IntPtr)8)sessionLocked=false;
        }
        // POWERBROADCAST_SETTING contains the GUID, byte count and a DWORD.
        if(message==0x0218 && code==(IntPtr)0x8013 && data!=IntPtr.Zero &&
           (Guid)Marshal.PtrToStructure(data,typeof(Guid))==SessionDisplayStatus &&
           Marshal.ReadInt32(data,16)>=4)displayOff=Marshal.ReadInt32(data,20)==0;
        return IntPtr.Zero;
    }
    void StartFrames(){
        WatchDisplay();
        var process=Process.GetCurrentProcess();
        bool reduced=false,managePriority=true;
        var watch=Stopwatch.StartNew();
        double prev=0,next=.03;
        bool stopped=false;
        // Give the single pending frame a turn even under continuous pointer input.
        var fallback=new DispatcherTimer(DispatcherPriority.Input);
        var clock=CreateWaitableTimerEx(IntPtr.Zero,null,2,0x100002);
        EventWaitHandle signal=null;
        RegisteredWaitHandle registration=null;
        Action schedule=delegate{
            double wait=Math.Max(.001,next-watch.Elapsed.TotalSeconds);
            long due=-(long)(wait*10000000);
            if(signal!=null && SetWaitableTimer(clock,ref due,0,IntPtr.Zero,IntPtr.Zero,false))return;
            fallback.Interval=TimeSpan.FromMilliseconds(wait*1000);
            fallback.Start();
        };
        Action frame=delegate{
            if(stopped)return;
            double now=watch.Elapsed.TotalSeconds;
            double dt=now-prev;prev=now;
            bool idle=displayOff || sessionLocked || parked ||
                (layer==IntPtr.Zero && win.WindowState==WindowState.Minimized);
            FlushWindowDrag();
            Tick(dt,idle);
            if(shelfView!=null && !idle)shelfView.InvalidateVisual();
            frameCovered=false;
            if(!idle && layer!=IntPtr.Zero && surface!=null){
                if(DesktopFrameDue()){
                    if(wall!=null)surface.InvalidateVisual();else PaintDesktopFrame();
                }
            }else if(!idle){
                if(MainFrameCovered())frameCovered=true;else InvalidateVisual();
            }
            // Budget from the start of the frame, not from the end of painting.
            // Drop missed deadlines instead of queuing catch-up frames.
            bool foreground=layer==IntPtr.Zero && !idle && win.IsVisible &&
                (win.IsActive || (shelfWindow!=null && shelfWindow.IsActive));
            bool hovering=layer==IntPtr.Zero && !idle && win.IsVisible && IsMouseOver &&
                t-lastActivity<IdleAfter;
            bool interacting=nearby || pending || dragging || movingItem || t<feedEnd || t<tapEnd ||
                pearlWait>0 || duckWait>0 || hovering;
            if(foreground || interacting)lastVisualActivity=t;
            bool background=panel==0 && !interacting && (mini || layer!=IntPtr.Zero);
            // Yield CPU time to other programs under contention. Only change
            // the normal default and respect manual priority overrides.
            bool yieldCpu=idle || frameCovered || (!foreground && !interacting);
            if(managePriority && yieldCpu!=reduced){
                try{
                    process.Refresh();
                    var normal=ProcessPriorityClass.Normal;
                    var low=ProcessPriorityClass.BelowNormal;
                    if(process.PriorityClass==(yieldCpu?normal:low))
                        process.PriorityClass=yieldCpu?low:normal;
                    else managePriority=false;
                }catch(System.ComponentModel.Win32Exception){managePriority=false;}
                reduced=yieldCpu;
            }
            double period=FramePeriodFor(idle,frameCovered,foreground,background,t-lastVisualActivity);
            next=Math.Max(next+period,now+period*.85);
            if(!stopped)schedule();
        };
        fallback.Tick+=delegate{fallback.Stop();frame();};
        if(!clock.IsInvalid){
            signal=new EventWaitHandle(false,EventResetMode.AutoReset);
            signal.SafeWaitHandle=clock;
            registration=ThreadPool.RegisterWaitForSingleObject(signal,delegate{
                Dispatcher.BeginInvoke(DispatcherPriority.Input,frame);
            },null,Timeout.Infinite,false);
        }
        win.Closed+=delegate{
            stopped=true;fallback.Stop();process.Dispose();
            if(registration!=null)registration.Unregister(null);
            if(signal!=null)signal.Dispose();else clock.Dispose();
        };
        schedule();
    }
}
