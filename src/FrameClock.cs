using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;

public partial class Pool {
    // One outstanding wake-up, including when the UI thread is busy. A private
    // high-resolution timer avoids changing the system-wide timer resolution.
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]
    static extern SafeWaitHandle CreateWaitableTimerEx(IntPtr attributes,string name,uint flags,uint access);
    [DllImport("kernel32.dll")]
    static extern bool SetWaitableTimer(SafeWaitHandle timer,ref long due,int period,IntPtr callback,IntPtr arg,bool resume);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd,out NativeRect rect);
    // Throttle painting whenever the foreground app's client area covers the
    // entire tank, not just when that window is maximized. Keep the simulation,
    // saves, icon scans and wake checks live.
    double coveredRefreshAt;
    bool frameCovered;
    bool DesktopFrameDue(){
        var top=GetForegroundWindow();
        NativeRect client;
        var origin=new ScreenPoint{X=anchor.L,Y=anchor.T};
        if(top==IntPtr.Zero || !IsWindowVisible(top) ||
            top==shell || top==GetShellWindow() || (GetWindowLong(top,-20)&0x80020)!=0 ||
            !GetClientRect(top,out client) || !ScreenToClient(top,ref origin) ||
            origin.X<0 || origin.Y<0 || origin.X+anchor.R-anchor.L>client.R ||
            origin.Y+anchor.B-anchor.T>client.B){
            coveredRefreshAt=0;
            return true;
        }
        frameCovered=true;
        if(t<coveredRefreshAt)return false;
        coveredRefreshAt=t+.5;
        return true;
    }
    void StartFrames(){
        var watch=Stopwatch.StartNew();
        double prev=0,next=.03;
        bool stopped=false;
        var fallback=new DispatcherTimer(DispatcherPriority.Background);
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
            bool idle=parked || (layer==IntPtr.Zero && win.WindowState==WindowState.Minimized);
            Tick(dt,idle);
            if(shelfView!=null && !idle)shelfView.InvalidateVisual();
            frameCovered=false;
            if(layer!=IntPtr.Zero && surface!=null){
                if(DesktopFrameDue()){
                    if(wall!=null)surface.InvalidateVisual();else PaintDesktopFrame();
                }
            }else if(!idle)InvalidateVisual();
            // Budget from the start of the frame, not from the end of painting.
            // Drop missed deadlines instead of queuing catch-up frames.
            bool background=panel==0 && (g.Quiet || mini || layer!=IntPtr.Zero);
            // While completely covered, keep simulation timers and saves live
            // at a lower tick rate; the next visible frame is at most 100ms away.
            double period=idle?.9:frameCovered?.1:background?1.0/30:1.0/60;
            next=Math.Max(next+period,now+period*.85);
            if(!stopped)schedule();
        };
        fallback.Tick+=delegate{fallback.Stop();frame();};
        if(!clock.IsInvalid){
            signal=new EventWaitHandle(false,EventResetMode.AutoReset);
            signal.SafeWaitHandle=clock;
            registration=ThreadPool.RegisterWaitForSingleObject(signal,delegate{
                Dispatcher.BeginInvoke(DispatcherPriority.Background,frame);
            },null,Timeout.Infinite,false);
        }
        win.Closed+=delegate{
            stopped=true;fallback.Stop();
            if(registration!=null)registration.Unregister(null);
            if(signal!=null)signal.Dispose();else clock.Dispose();
        };
        schedule();
    }
}
