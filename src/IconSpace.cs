using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using Accessibility;

public partial class Pool {
    // All Explorer coordinates and hit tests stay in physical screen pixels.
    [DllImport("oleacc.dll")]
    static extern int AccessibleObjectFromWindow(IntPtr hwnd,uint id,ref Guid iid,
        [MarshalAs(UnmanagedType.Interface)] out IAccessible client);

    static int IconCount(IntPtr list){
        IntPtr count;
        return SendMessageTimeout(list,0x1004,IntPtr.Zero,IntPtr.Zero,2,200,out count)==IntPtr.Zero
            ? -1 : count.ToInt32(); // LVM_GETITEMCOUNT, excluding extra accessibility children
    }
    static Rect[] ReadIcons(IntPtr list){
        IAccessible client=null;
        try{
            int count=IconCount(list);
            var id=typeof(IAccessible).GUID;
            if(count<0 || AccessibleObjectFromWindow(list,0xfffffffc,ref id,out client)!=0 || client==null)return null;
            var result=new Rect[count];
            for(int i=0;i<count;i++){
                int x,y,w,h;
                client.accLocation(out x,out y,out w,out h,i+1);
                if(w<=0 || h<=0)return null;
                result[i]=new Rect(x,y,w,h);
            }
            return count==IconCount(list)?result:null;
        }catch(Exception){return null;}
        finally{if(client!=null && Marshal.IsComObject(client))Marshal.ReleaseComObject(client);}
    }

    Rect[] iconRects;
    IntPtr iconList;
    bool readingIcons,refreshPending,mouseHeld;
    int layerGeneration;
    double scanAt,quietUntil,validUntil,pearlWait;
    void ScanIcons(){
        if(readingIcons || iconList==IntPtr.Zero)return;
        var source=layerGeneration;var list=iconList;
        refreshPending=false;readingIcons=true;
        ThreadPool.QueueUserWorkItem(delegate{
            var next=ReadIcons(list);
            Dispatcher.BeginInvoke(new Action(delegate{
                readingIcons=false;
                if(source!=layerGeneration || list!=iconList || refreshPending || mouseHeld)return;
                scanAt=t+(next==null?1:4);
                validUntil=next==null?0:t+6;
                if(next!=null && iconRects!=null && next.SequenceEqual(iconRects))return;
                if(layer==IntPtr.Zero){
                    if(next!=null){iconRects=next;ClipWindow();}
                }else{
                    iconRects=next;
                    if(next!=null && g.Clock>=g.BonusAt && g.PearlPlaced && CoveredByIcon(g.PearlX,g.PearlY))PickPearlSpot();
                    ApplyIconMask();
                }
            }));
        });
    }
    void ResetIcons(){
        iconList=FindWindowEx(icons,IntPtr.Zero,"SysListView32",null);
        iconRects=null;refreshPending=true;mouseHeld=false;validUntil=0;scanAt=t;
        quietUntil=t+.3;pearlWait=0;
        if(iconList==IntPtr.Zero)ApplyIconMask();
        else ScanIcons();
    }
    // Exclude the union, even if expanded labels overlap adjacent rows.
    static Geometry IconClip(NativeRect bounds,Size size,Rect[] rects){
        double w=bounds.R-bounds.L,h=bounds.B-bounds.T;
        if(w<=0 || h<=0 || size.Width<=0 || size.Height<=0)return null;
        var holes=new GeometryGroup{FillRule=FillRule.Nonzero};
        var viewport=new Rect(size);
        var scale=new ScaleTransform(size.Width/w,size.Height/h);
        foreach(Rect icon in rects){
            var box=icon;box.Inflate(7,8);box.Offset(-bounds.L,-bounds.T);
            if(!box.IntersectsWith(new Rect(0,0,w,h)))continue;
            holes.Children.Add(new RectangleGeometry(box,11,11));
        }
        if(holes.Children.Count==0)return null;
        holes.Transform=scale;
        var clip=new CombinedGeometry(GeometryCombineMode.Exclude,new RectangleGeometry(viewport),holes);
        clip.Freeze();return clip;
    }
    void ApplyIconMask(){
        if(surface==null)return;
        surface.Clip=iconRects==null?null:IconClip(anchor,surface.RenderSize,iconRects);
        if(layer!=IntPtr.Zero){if(wall!=null)surface.InvalidateVisual();else PaintDesktopFrame();}
    }
    bool NearIcon(ScreenPoint p){
        if(iconRects==null || refreshPending || t>=validUntil)return true;
        var cursor=new Rect(p.X-8,p.Y-9,16,18);
        return iconRects.Any(box=>box.IntersectsWith(cursor));
    }
    // At each possible left edge, merge the blocked vertical intervals.
    // The nearest free rectangle must align to an edge or the desired position.
    static Rect FindSpace(Rect area,Rect desired,Rect[] rects){
        double w=desired.Width,h=desired.Height;
        if(w>area.Width || h>area.Height)return Rect.Empty;
        var xs=new HashSet<double>{area.Left,area.Right-w,Clamp(desired.X,area.Left,area.Right-w)};
        var obstacles=new List<Rect>();
        foreach(var icon in rects){
            Rect r=icon;r.Inflate(12,12);
            if(!area.IntersectsWith(r))continue;
            obstacles.Add(r);xs.Add(r.Left-w);xs.Add(r.Right);
        }
        obstacles.Sort((a,b)=>a.Top.CompareTo(b.Top));
        Rect best=Rect.Empty;double distance=double.MaxValue;
        foreach(double x in xs){
            if(x<area.Left || x+w>area.Right || (x-desired.X)*(x-desired.X)>distance)continue;
            double top=area.Top;
            for(int i=0;i<=obstacles.Count;i++){
                var r=i==obstacles.Count?new Rect(area.Left,area.Bottom,area.Width,0):obstacles[i];
                if(r.Right<=x || r.Left>=x+w)continue;
                if(top+h<=r.Top){
                    double y=Clamp(desired.Y,top,r.Top-h);
                    double score=(new Point(x,y)-desired.Location).LengthSquared;
                    if(score<distance){distance=score;best=new Rect(x,y,w,h);}
                }
                top=Math.Max(top,r.Bottom);
                if(top+h>area.Bottom)break;
            }
        }
        return best;
    }
    // The game window may need more room than its wallpaper position. Remember
    // that position until the player explicitly drags or resizes the tank.
    Point? home;
    void ClipWindow(){
        if(iconRects==null || layer!=IntPtr.Zero || win==null || panel==Studio || tankGameOpen)return;
        var dpi=VisualTreeHelper.GetDpi(win);
        int x=(int)Math.Round(win.Left*dpi.DpiScaleX),y=(int)Math.Round(win.Top*dpi.DpiScaleY);
        var bounds=new NativeRect{L=x,T=y,R=x+(int)Math.Ceiling(win.Width*dpi.DpiScaleX),B=y+(int)Math.Ceiling(win.Height*dpi.DpiScaleY)};
        // A transparent pixel in the interactive layered window passes input to Explorer.
        ((System.Windows.Controls.Canvas)win.Content).Clip=IconClip(bounds,new Size(520,H),iconRects);
    }
    void KeepWindowClear(){
        if(iconRects==null || layer!=IntPtr.Zero || win==null)return;
        var dpi=VisualTreeHelper.GetDpi(win);
        int x=(int)Math.Round(win.Left*dpi.DpiScaleX),y=(int)Math.Round(win.Top*dpi.DpiScaleY);
        int w=(int)Math.Ceiling(win.Width*dpi.DpiScaleX),h=(int)Math.Ceiling(win.Height*dpi.DpiScaleY);
        var work=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(x+w/2,y+h/2)).WorkingArea;
        var spot=FindSpace(new Rect(work.X,work.Y,work.Width,work.Height),new Rect(x,y,w,h),iconRects);
        if(spot.IsEmpty){ClipWindow();return;}
        ((System.Windows.Controls.Canvas)win.Content).Clip=null;
        if(spot.X==x && spot.Y==y)return;
        if(!home.HasValue)home=new Point(win.Left,win.Top);
        win.Left=spot.X/dpi.DpiScaleX;win.Top=spot.Y/dpi.DpiScaleY;
    }
    void FindClearSpot(){
        if(layer==IntPtr.Zero || iconRects==null || g.Locked)return;
        var desired=new Rect(anchor.L,anchor.T,anchor.R-anchor.L,anchor.B-anchor.T);
        var screen=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((anchor.L+anchor.R)/2,(anchor.T+anchor.B)/2)).WorkingArea;
        var spot=FindSpace(new Rect(screen.X,screen.Y,screen.Width,screen.Height),desired,iconRects);
        if(spot.IsEmpty || spot==desired){
            if(tray!=null && !integrationTest)tray.ShowBalloonTip(2400,"泡泡小缸",spot.IsEmpty?"没有足够的空位，已保留原位。":"这里已经是空位了。",System.Windows.Forms.ToolTipIcon.Info);
            return;
        }
        anchor=new NativeRect{L=(int)spot.Left,T=(int)spot.Top,R=(int)spot.Right,B=(int)spot.Bottom};
        var point=PresentationSource.FromVisual(win).CompositionTarget.TransformFromDevice.Transform(spot.Location);
        win.Left=point.X;win.Top=point.Y;
        Rebuild();
    }
}
