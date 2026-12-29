using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

public partial class Pool {
    Window shelfWindow;
    int shelfLevel;
    ShelfSurface shelfView;
    ScrollViewer shelfScroll;
    const double ShelfTop=358,ShelfHeight=270;

    // Measure the shelf separately. The tank never participates in its layout.
    static Rect ShelfBounds(Rect fish,Rect work,bool regular=false){
        const double gap=5;
        double below=work.Bottom-fish.Bottom-gap,above=fish.Top-work.Top-gap;
        Rect frame=regular?CardFrame:StudioFrame;
        double width=Math.Min(work.Width,regular?Clamp(fish.Width,400,490):Clamp(fish.Width,464,620));
        double height=width*frame.Height/frame.Width;
        bool up=below<height && above>below;
        double room=Math.Max(0,up?above:below);
        if(room<50){
            // A nearly full-height tank can leave no usable strip above or below.
            double leftRoom=fish.Left-work.Left-gap,rightRoom=work.Right-fish.Right-gap;
            if(Math.Max(leftRoom,rightRoom)>=260){
                width=Math.Min(width,Math.Max(leftRoom,rightRoom));
                height=Math.Min(work.Height,width*frame.Height/frame.Width);
                return new Rect(rightRoom>=leftRoom?fish.Right+gap:fish.Left-gap-width,
                    Clamp(fish.Top,work.Top,work.Bottom-height),width,height);
            }
        }
        if(room<height && room>=(regular?270:200)){
            height=room;width=height*frame.Width/frame.Height;
        }
        // Short displays scroll the controls instead of shrinking their hit targets.
        height=Math.Min(height,room);
        double left=Clamp(fish.Left+(fish.Width-width)/2,work.Left,work.Right-width);
        double top=up?fish.Top-gap-height:fish.Bottom+gap;
        return new Rect(left,Clamp(top,work.Top,work.Bottom-height),width,height);
    }
    void PositionShelf(){
        var dpi=VisualTreeHelper.GetDpi(win);
        var fish=new Rect(win.Left,win.Top,win.Width,win.Height);
        var screen=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(
            (int)((fish.Left+fish.Width/2)*dpi.DpiScaleX),(int)((fish.Top+fish.Height/2)*dpi.DpiScaleY)));
        var a=screen.WorkingArea;
        var rect=ShelfBounds(fish,new Rect(a.X/dpi.DpiScaleX,a.Y/dpi.DpiScaleY,a.Width/dpi.DpiScaleX,a.Height/dpi.DpiScaleY),panel!=Studio);
        bool scroll=rect.Height+.01<rect.Width*shelfView.Height/shelfView.Width;
        shelfScroll.VerticalScrollBarVisibility=scroll?ScrollBarVisibility.Visible:ScrollBarVisibility.Disabled;
        double s=(rect.Width-(scroll?SystemParameters.VerticalScrollBarWidth:0))/shelfView.Width;
        shelfView.LayoutTransform=new ScaleTransform(s,s);
        shelfWindow.Left=rect.Left;shelfWindow.Top=rect.Top;
        shelfWindow.Width=rect.Width;shelfWindow.Height=rect.Height;
    }
    void OpenShelf(){
        if(shelfWindow!=null){
            shelfView.SetPage();PositionShelf();shelfScroll.ScrollToTop();return;
        }
        shelfLevel=g.Level;
        shelfView=new ShelfSurface(this);
        shelfScroll=new ScrollViewer{Content=shelfView,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
            Focusable=false,BorderThickness=new Thickness(0),Padding=new Thickness(0)};
        shelfWindow=new Window{Owner=win,Content=shelfScroll,WindowStyle=WindowStyle.None,
            ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,
            ShowInTaskbar=false,ShowActivated=false,Opacity=win.Opacity,WindowStartupLocation=WindowStartupLocation.Manual};
        shelfWindow.PreviewKeyDown+=KeyPress;
        shelfWindow.Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e){
            if(sender==shelfWindow){e.Cancel=true;Dispatcher.BeginInvoke(new Action(delegate{if(panel!=0)ClosePanel();}));}
        };
        PositionShelf();shelfWindow.Show();
    }
    void CloseShelf(){
        if(shelfWindow==null)return;
        var popup=shelfWindow;shelfWindow=null;
        if(shelfView.IsMouseCaptured)shelfView.ReleaseMouseCapture();
        shelfView=null;shelfScroll=null;popup.Close();
    }
    static readonly Rect StudioFrame=new Rect(0,ShelfTop,520,ShelfHeight);
    static readonly Rect CardFrame=new Rect(60,0,400,343);
    sealed class ShelfSurface:Canvas {
        readonly Pool pool;
        readonly List<HitBox> controls=new List<HitBox>();
        string pressed;
        int pressedBorn,pressedSent;
        Rect frame;
        public Point Pointer {get;private set;}
        public ShelfSurface(Pool p){pool=p;SetPage();}
        public void SetPage(){
            if(IsMouseCaptured)ReleaseMouseCapture();
            pressed=null;controls.Clear();Pointer=new Point();
            frame=pool.panel==Studio?StudioFrame:CardFrame;
            Width=frame.Width;Height=frame.Height;InvalidateVisual();
        }
        public Point ToLocal(Point pt){return new Point(pt.X-frame.X,pt.Y-frame.Y);}
        Point Logical(Point pt){return new Point(pt.X+frame.X,pt.Y+frame.Y);}
        protected override void OnRender(DrawingContext context){
            var old=pool.d;var hits=pool.hit;
            pool.d=context;pool.hit=controls;controls.Clear();
            context.PushTransform(new TranslateTransform(-frame.X,-frame.Y));
            try{
                if(pool.panel==Studio)pool.DrawStudio();
                else {
                    // Give the transparent margin a hit surface in the layered window.
                    context.DrawRectangle(B("#01000000"),null,frame);
                    pool.DrawPanel();pool.Notices();
                }
            }
            finally{context.Pop();pool.d=old;pool.hit=hits;}
        }
        public string ControlAt(Point pt){
            pt=Logical(pt);
            for(int i=controls.Count-1;i>=0;i--)if(controls[i].Rect.Contains(pt))return controls[i].Id;
            return "";
        }
        Point TankPoint(MouseEventArgs e){return pool.PointFromScreen(PointToScreen(e.GetPosition(this)));}
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e){
            if(pool.edit!=null && pool.edit.IsMouseOver)return;
            string id=ControlAt(e.GetPosition(this));
            if(id=="" || IgnoreRepeat(id,e.ClickCount) || (pool.panel==Studio && pool.IgnoreStudioPress(id,e.ClickCount))){
                e.Handled=true;return;
            }
            pressedBorn=pool.g.Born;pressedSent=pool.g.Sent;
            pressed=id;CaptureMouse();e.Handled=true;
            if(pool.panel!=Studio)pool.start=Pointer=Logical(e.GetPosition(this));
            if(id=="orbit"){pool.orbitStart=pool.orbit;pool.tiltStart=pool.tilt;pool.spin=false;}
            if(id.StartsWith("sample")){
                pool.downKey=id;pool.StartItemDrag(id,TankPoint(e));
            }
        }
        protected override void OnMouseMove(MouseEventArgs e){
            if(pressed!=null && pool.movingItem){pool.MoveItem(TankPoint(e));return;}
            Pointer=Logical(e.GetPosition(this));
            if(pressed=="orbit")pool.OrbitDrag((Pointer-pool.start)/panelScale);
            pool.hover=ControlAt(e.GetPosition(this));
            Cursor=pool.hover=="" || pool.hover=="outside"?Cursors.Arrow:Cursors.Hand;
            // The frame clock draws the latest pointer and orbit once per frame.
        }
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e){
            if(pressed==null)return;
            string id=pressed;pressed=null;
            if(pool.movingItem)pool.EndItemDrag(TankPoint(e));
            ReleaseMouseCapture();e.Handled=true;
            // Birth and travel can change row indices between mouse down and up.
            if((pressedBorn!=pool.g.Born || pressedSent!=pool.g.Sent) &&
                (id.StartsWith("row") || id.StartsWith("memory") || id.StartsWith("news")))return;
            if(!id.StartsWith("sample") && id==ControlAt(e.GetPosition(this)))pool.Action(id);
        }
        protected override void OnLostMouseCapture(MouseEventArgs e){
            if(pressed!=null){pressed=null;pool.movingItem=false;}
        }
        protected override void OnMouseRightButtonUp(MouseButtonEventArgs e){pool.BackKey();}
        protected override void OnMouseWheel(MouseWheelEventArgs e){
            if(pool.panel!=Studio || pool.shelfScroll.ScrollableHeight>0 || pool.Picked==null || pool.movingItem)return;
            pool.EditorAction(e.Delta>0?"bigger":"smaller");e.Handled=true;
        }
    }
}
