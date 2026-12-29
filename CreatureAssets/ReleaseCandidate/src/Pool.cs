using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool : FrameworkElement {
    class Swimmer {
        public Pet F;
        public double X,Y,Tx,Ty,Vx,Vy,Turn=1,Until,Happy,Mouth,HomeX,HomeY;
        public double Depth,DepthGoal,Vz,Pitch,Roll,Phase;
        public double Stroke=.55,Bank,YawRate,Glide,GlideAt,BlinkStart;
        public double Scale {get{return Size*(1+.0026*Depth);}}
        public bool Ate;
        public double ShowUntil,NextShow,MarkX,MarkY,Expression;
        public bool Marked;
        public int ShowLook;
        public Feeling LastFeeling;
        public double Figure,Ripple,HideX,HideY,HideUntil;
        public double Size,Greet,BubbleAt,Dance;
        public double Interest,Angle,Drive,Radius,SnackAt,RestUntil,BlinkAt,BlinkEnd;
        public int Mood;
        public bool NewGreeting;
        public int Bout,LastBout;
        public double RestAfter,LastExplore;
        public bool PlantStop;
    }
    class Mote {
        public double X,Y,Life,Max,Vx,Vy,Size;
        public int Type;
    }
    readonly List<Swimmer> school=new List<Swimmer>();
    readonly List<Mote> fx=new List<Mote>();
    readonly Random rand;
    Garden g;
    readonly Window win;
    readonly string file;
    double t, saveAt=12, toastEnd, feedEnd, tapEnd, hoverAt;
    Point tap, mouse=new Point(-300,-300), start;
    bool dragging, dragOK, pending, testMode, integrationTest;
    string toast="", hover="", downKey="";
    Point dragOrigin,pressScreen;
    Point? dragPointer;
    int panel=0, page=0, letter=0;
    bool tankGameOpen;
    Pet selected;
    TextBox edit;
    Swimmer touched;
    double zoom=1;
    bool mini {get{return g.Mini;}}
    double H {get{return testMode && panel==Studio?628:366;}}
    static double TankWidth(int stage,bool compact){return compact?265+stage*31:478+stage*56;}
    double Rnd(double lo,double hi){return lo+rand.NextDouble()*(hi-lo);}
    double Distance(double x,double y,Point p){return Math.Sqrt(Math.Pow(p.X-x,2)+Math.Pow(p.Y-y,2));}
    public Pool(Window w,Garden garden,string path):this(w,garden,path,new Random()){}
    Pool(Window w,Garden garden,string path,Random random) {
        rand=random;
        win=w;g=garden;file=path;testMode=w==null;
        Width=520;Height=H;
        RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.LowQuality);
        g.Day();g.RefitDecor();Sync();SettleReef();ResetCritters();ResetHabits();
        if(!testMode){
            MouseEnter+=delegate{NoteActivity();foldAt=t+.65;InvalidateVisual();};
            PreviewMouseDown+=delegate{NoteActivity();};
            MouseWheel+=delegate{NoteActivity();};
            win.StateChanged+=delegate{NoteActivity();};
            MouseMove+=MoveMouse;
            MouseLeftButtonDown+=Down;
            MouseLeftButtonUp+=Up;
            LostMouseCapture+=delegate{if(pending)pending=dragging=movingItem=shellMoving=false;};
            MouseWheel+=delegate(object sender,MouseWheelEventArgs e){
                if(panel==Studio && Picked!=null && !movingItem){
                    EditorAction(e.Delta>0?"bigger":"smaller");e.Handled=true;
                }
            };
            MouseRightButtonDown+=delegate(object sender,MouseButtonEventArgs e){RightPress(e.ClickCount);};
            MouseRightButtonUp+=delegate{if(panel!=0)BackKey();};
            MouseLeave+=delegate{if(!pending){hover="";mouse=new Point(-300,-300);}};
            win.KeyDown+=KeyPress;
            win.Closing+=delegate{CloseShelf();Save();DisposeDesktop();};
            win.LocationChanged+=delegate{if(shelfWindow!=null)PositionShelf();};
            win.Topmost=g.Pinned;
            Application.Current.Deactivated+=delegate{if(panel==10 && !integrationTest)paused=true;};
            win.Deactivated+=delegate{if(pending){pending=dragging=movingItem=false;ReleaseMouseCapture();}};
            Resize(true);
            StartFrames();
        }
    }
    void Resize(bool initial=false){
        if(testMode)return;
        // Arcade rounds belong to the tank itself: no shelf window, no resize.
        if(panel==10 || panel==11){
            if(shelfWindow!=null)CloseShelf();
            ((Canvas)win.Content).Clip=null;
            tankGameOpen=true;
            return;
        }
        if(tankGameOpen){tankGameOpen=false;ClipWindow();}
        if(panel!=0){
            if(panel==Studio)((Canvas)win.Content).Clip=null;
            else ClipWindow();
            OpenShelf();return;
        }
        if(shelfWindow!=null){
            CloseShelf();ClipWindow();
            // Only an explicit upgrade or a save change can resize the tank on return.
            if(shelfLevel==g.Level)return;
        }
        var area=SystemParameters.WorkArea;
        if(g.Left>-10000 || !initial){
            var dpi=VisualTreeHelper.GetDpi(win);
            var point=new System.Drawing.Point((int)Math.Round((initial?g.Left+35:win.Left+win.Width/2)*dpi.DpiScaleX),
                (int)Math.Round((initial?g.Top+35:win.Top+win.Height/2)*dpi.DpiScaleY));
            var screen=System.Windows.Forms.Screen.FromPoint(point);
            // A docked tank may extend into the taskbar strip. Only the
            // detached controls must stay inside the working area.
            var bounds=initial && g.Desktop==1 && !testMode?screen.Bounds:screen.WorkingArea;
            area=new Rect(bounds.Left/dpi.DpiScaleX,bounds.Top/dpi.DpiScaleY,bounds.Width/dpi.DpiScaleX,bounds.Height/dpi.DpiScaleY);
        }
        double width=TankWidth(g.Level,mini);
        width=Math.Min(width,Math.Min(area.Width,area.Height*520/H));
        if(!initial && Math.Abs(win.Width-width)<.01 && Height==H)return;
        double right=initial?(g.Left<-10000?area.Right-22:g.Left+width):win.Left+win.Width;
        double bottom=initial?(g.Left<-10000?area.Bottom-18:g.Top+width*H/520):win.Top+win.Height;
        zoom=width/520;
        win.Width=width;win.Height=H*zoom;
        win.Left=Clamp(right-width,area.Left,area.Right-width);
        win.Top=Clamp(bottom-win.Height,area.Top,area.Bottom-win.Height);
        ((Canvas)win.Content).LayoutTransform=new ScaleTransform(zoom,zoom);
        ((Canvas)win.Content).Height=Height=H;
        if(!initial && win.IsVisible && layer==IntPtr.Zero)KeepWindowClear();
    }
    void SaveSoon(){saveAt=Math.Min(saveAt,t+.4);}
    bool Save(){
        if(testMode && string.IsNullOrEmpty(file))return false;
        try {
            if(!testMode && win.WindowState==WindowState.Normal){
                var location=resumeDock!=0?new Point(savedLeft,savedTop):home??new Point(win.Left,win.Top);
                g.Left=location.X;g.Top=location.Y;
            }
            g.Save(file);return true;
        } catch(Exception){Say("暂时无法保存，请检查存档目录权限",5);return false;}
    }
    public void Say(string s,double sec=3.2){
        toast=s;toastEnd=t+sec;
    }
    double Size(Pet f){return (.36+.72*Math.Pow(f.Growth,1.42))*Math.Max(.54,Math.Min(1,Math.Sqrt(3.55/g.Capacity)))*g.ContentScale;}
    void Sync(){
        schoolFrame=null;
        school.RemoveAll(v=>!g.Fish.Contains(v.F));
        foreach(var f in g.Fish){
            if(school.All(v=>v.F!=f)){
                bool first=f.Id==1,second=f.Id==2;
                var s=new Swimmer{F=f,Turn=second?-1:1,Until=t+Rnd(1.3,3.6),Size=Size(f)};
                s.LastExplore=t;
                if(first || second){s.X=first?168:345;s.Y=first?147:208;s.HomeX=s.X;s.HomeY=s.Y;}
                else{ChooseHome(s);s.X=s.HomeX;s.Y=s.HomeY;}
                s.GlideAt=t+Rnd(.7,4.2);s.BlinkAt=t+Rnd(1,7);s.Drive=Rnd(.76,1.19);s.Phase=4*f.Id;s.Depth=first?20:second?-6:Rnd(-44,42);
                s.DepthGoal=Rnd(-55,46);
                if(first || second){s.Tx=s.X+(second?-46:46);s.Ty=s.Y+Rnd(-24,24);s.Bout=0;}
                else ChooseFishBout(s);
                school.Add(s);
            }
        }
    }
    static void FishYLimits(Pet f,out double minY,out double maxY){
        var p=ProfileOf(f.Kind);
        minY=p.MinY;maxY=p.MaxY;
    }
    // A home spot is a soft territory, not a cage: it keeps new fish from all
    // spawning in the centre and gives ordinary wandering a place to return to.
    double HomeClearance(double x,double y,Swimmer self){
        double nearest=double.MaxValue;
        foreach(var o in school){
            if(o==self)continue;
            double d=Distance(x,y,new Point(o.HomeX,o.HomeY));
            d=Math.Min(d,Distance(x,y,new Point(o.X,o.Y)));
            d=Math.Min(d,Distance(x,y,new Point(o.Tx,o.Ty)));
            if(d<nearest)nearest=d;
        }
        return nearest==double.MaxValue?999:nearest;
    }
    void ChooseHome(Swimmer s){
        double minY,maxY;FishYLimits(s.F,out minY,out maxY);
        double bx=260,by=(minY+maxY)/2,best=-1;
        for(int n=0;n<36;n++){
            double x,y;
            if(n<20){
                int row=n/5,col=n%5;
                x=100+col*82+(row%2==0?-12:12)+Rnd(-4,4);
                y=122+row*51+Rnd(-4,4);
            }else{x=Rnd(84,436);y=Rnd(minY,maxY);}
            if(y<minY || y>maxY)continue;
            x=Clamp(x,86,434);
            double score=HomeClearance(x,y,s);
            if(score>best){best=score;bx=x;by=y;}
        }
        s.HomeX=bx;s.HomeY=by;
    }
    void Burst(double x,double y,int type=0,int count=5){
        for(int i=0;i<count && fx.Count<110;i++){
            double life=Rnd(.72,1.65);
            fx.Add(new Mote{X=x+Rnd(-15,15),Y=y+Rnd(-9,8),Vx=Rnd(-19,19),Vy=Rnd(-60,-28),Life=life,Max=life,Size=Rnd(5,11),Type=type});
        }
    }
    void CheckGrowth(int born,int adults){
        if(born!=g.Born){
            Sync();var s=school.Last();
            Burst(s.X,s.Y,0,12);
            string amount="  珍珠 +"+g.News.First(n=>!n.Departure).Reward;
            if(Garden.IsRare(s.F.Kind)){
                Burst(s.X,s.Y,2,15);Say("稀有小鱼 · "+Garden.Styles[s.F.Kind]+" · 第 "+s.F.Generation+" 代"+amount,5);
            }else Say(Garden.Styles[s.F.Kind]+"出生啦 · 第 "+s.F.Generation+" 代"+amount,4.5);
            Save();
        } else if(adults<g.Adults) {
            Say(g.Full?"小鱼长大啦！满缸时暂停繁育":"小鱼长大啦 · "+g.Next(),4);
            foreach(var v in school.Where(s=>s.F.Adult))Burst(v.X,v.Y,2,4);
        }
    }
    void Tick(double dt,bool idle){
        int born=g.Born,adults=g.Adults;
        int sent=g.Sent;bool wasChosen=g.ParentOne!=0;
        g.Advance(Math.Min(dt,28800));t+=dt;
        // Time can advance while a profile, send confirmation or letter is open.
        if(sent!=g.Sent){
            Sync();WaveGoodbye();page=Math.Min(page,Math.Max(0,(g.Fish.Count-1)/4));
            if(panel==7)letter+=g.Sent-sent;
            if(memoryLetter>=0){
                memoryLetter+=g.Sent-sent;
                memoryMailPage=memoryLetter/4;
            }
            if(selected!=null && !g.Fish.Contains(selected))Open(2);
            if(touched!=null && !school.Contains(touched))touched=null;
            if(choosingParents){chosenA=chosenB=0;}
            Say(wasChosen && g.ParentOne==0?"指定亲本已出海 · 已恢复自动配对":"有小鱼出海啦 · 去鱼册看动态",4);Save();
        }
        CheckGrowth(born,adults);
        born=g.Born;adults=g.Adults;
        if(t>=saveAt){g.Day();Save();saveAt=t+30;}
        if(idle){NoteActivity();RetryDesktop();return;}
        // An open travel card can become a readable letter while it is on screen.
        if(ReadVisibleLetter())Save();
        if(panel==6 && hiddenPage && g.NewRares!=0){
            if(ReadRarePage())Save();
        }
        if(!testMode && UpdateIdleMode())return;
        dt=Math.Min(dt,.08);UpdateTools(dt);
        for(int i=fx.Count-1;i>=0;i--){
            var b=fx[i];b.Life-=dt;b.X+=b.Vx*dt;b.Y+=b.Vy*dt;
            if(b.Life<=0)fx.RemoveAt(i);
        }
        if(layer==IntPtr.Zero && iconList!=IntPtr.Zero)RefreshDesktopInput();
        Sense();ArcadeTick(dt);
        if(g.Clock>=g.BonusAt && !g.PearlPlaced)PickPearlSpot();
        if(panel==13 && spin)orbit+=dt*.82;
        UpdateToyHover(dt,IsMouseOver);
        if(cursorOnDesktop && g.Clock>=g.BonusAt && Distance(finger.X,finger.Y,Gift)<25){
            pearlWait+=dt;
            if(pearlWait>=.85){pearlWait=0;Action("gift");}
        }else pearlWait=0;
        born=g.Born;adults=g.Adults;
        UpdateHabits();
        UpdateCritters(dt);
        int cue=t<tapEnd?2:nearby?1:0;
        if(cue!=lastCue || (cue!=0 && t>=rethinkAt))ChooseResponses(cue);
        for(int i=0;i<school.Count;i++){
            var s=school[i];
            if(t>=s.BlinkAt){s.BlinkStart=t;s.BlinkEnd=t+Rnd(.17,.27);s.BlinkAt=t+Rnd(3.2,9.4);}
            s.Size+=(Size(s.F)-s.Size)*dt*3;
            bool food=t<feedEnd && !s.Ate && t>=s.SnackAt;
            double pace=38*Tempo(s.F.Kind)*s.Drive, tx=s.Tx,ty=s.Ty;
            s.Figure=0;
            bool greeting=false,chasing=false;
            if(food){
                Point p=Pellet(i);
                tx=p.X;ty=p.Y;pace=149+24*s.Drive;
                if(Distance(s.X,s.Y,p)<38*s.Size+5){
                    if(s.F.Kind==42)BeginShow(s);
                    s.Ate=true;s.Mouth=t+.56;s.Happy=t+1.2;Burst(s.X,s.Y-18,0,2);
                }
            }else if(s==collector){
                Point goal=Gift;tx=goal.X;ty=goal.Y;pace=96;chasing=true;
            }else if(i==0 && GuideFocusFish){
                // Stay in the water between the toolbar and card. Slow down for a first touch.
                bool petting=GuideStep==2;
                tx=220+(petting?12:94)*Sin(t*(petting?.53:.37));
                ty=145+4*Sin(t*.84);
                pace=petting?86:51;
            }else if(Approach(s,cue,ref tx,ref ty,ref pace)){
                greeting=cue==1 && s.Mood!=2;
                chasing=cue!=1 && s.Mood!=2;
            }else{
                bool arrived=Distance(s.X,s.Y,new Point(tx,ty))<10;
                if(s.RestUntil>t){
                    tx=s.Tx;ty=s.Ty;pace=6;
                }else if(s.RestAfter>0 && (arrived || t>=s.Until)){
                    // Arrive at the chosen spot first, then rest there.
                    s.RestUntil=t+s.RestAfter;s.RestAfter=0;s.Bout=3;
                    s.Tx=s.X;s.Ty=s.Y;tx=s.Tx;ty=s.Ty;pace=6;
                }else if(t>s.Until || arrived){
                    ChooseFishBout(s);
                    pace=38*Tempo(s.F.Kind)*s.Drive*(s.Bout==2?1.07:1);
                    tx=s.Tx;ty=s.Ty;
                }
            }
            if(!food && !chasing && !greeting && s.RestUntil<=t){
                // One stronger kick, then coast. Slight lateral drift keeps paths curved.
                pace*=t<s.Glide?.51:1.08+.16*Sin(s.Phase-.42);
                double arc=Clamp((tx-s.X)*.15,-18,18);
                ty+=arc*Sin(s.Phase*.32+s.F.Id);
            }
            if(!food && !chasing && !greeting && cue==0)FamilyMotion(s,ref tx,ref ty,ref pace);
            if(!food && !chasing && !greeting)LineUp(s,ref tx,ref ty,ref pace);
            SecondMotion(s,food || chasing,dt,ref tx,ref ty,ref pace);
            double vx=tx-s.X,vy=ty-s.Y;
            double len=Math.Max(46,Math.Sqrt(vx*vx+vy*vy));
            vx*=pace/len;vy*=pace/len;
            foreach(var other in school)if(s!=other && s!=collector){
                double a=s.X-other.X,b=(s.Y-other.Y)*1.35;
                double gap=Math.Max(1,Math.Sqrt(a*a+b*b));
                double need=58*(s.Size+other.Size)/Math.Max(.35,g.ContentScale)*(food?.80:1);
                if(gap<need){
                    double force=(need-gap)*2.9/gap;
                    vx+=a*force;vy+=b*force;
                }
            }
            if(!food && !chasing && !greeting){
                for(int k=0;k<reefNames.Length;k++)if(g.InReef(k)){
                    Point c=ReefPosition(k);
                    double ax=s.X-c.X,ay=(s.Y-c.Y)*1.18;
                    // Allow a pass above/below the silhouette when separated in Z.
                    double az=(s.Depth-ReefDepth(k))*1.24;
                    double gap=Math.Max(1,Math.Sqrt(ax*ax+ay*ay+az*az));
                    double need=47*s.Scale+hitWidth[k]*ReefScale(k)*g.ContentScale+5;
                    if(gap<need){
                        double push=(need-gap)*1.65/gap;
                        vx+=ax*push;vy+=ay*push;
                    }
                }
            }
            s.Vx+=(vx-s.Vx)*dt*3.1;s.Vy+=(vy-s.Vy)*dt*2.8;
            s.X=Clamp(s.X+s.Vx*dt,32+54*s.Size,488-54*s.Size);
            s.Y=Clamp(s.Y+s.Vy*dt,88+12*s.Size,290-10*s.Size);
            if(s.F.Kind==48){
                double margin=140*s.Scale;
                s.X=Clamp(s.X,32+margin,488-margin);
                s.Y=Clamp(s.Y,78+margin*.5,313-margin*.5);
            }
            SwimPose(s,dt,greeting,food || chasing);
        }
        CheckGrowth(born,adults);
        if(!pending && layer==IntPtr.Zero && (shelfView==null || !shelfView.IsMouseOver))Hover();
    }
    Point Pellet(int i){
        // Golden-ratio scatter spreads the whole meal across the tank instead
        // of dropping every pellet in a centre ribbon.
        double x=92+((i*0.61803398875+0.17)%1)*336;
        double y=100+Math.Min(158,(t-feedEnd+4)*42)+((i*0.38196601125+0.13)%1)*18;
        if(i==0 && GuideFocusFish)return new Point(208,Math.Min(144,y));
        return new Point(x,y);
    }
    bool Inside(Point p){return p.X>18 && p.X<502 && p.Y>68 && p.Y<332;}
    Swimmer FishAt(Point p){
        if(TopDecorAt(p,true)!=null)return null;
        int owner=VisibleAt(p);
        if(owner>0 && owner<=school.Count)return school[owner-1];
        if(owner!=0)return null;
        if(GuideVisible && GuideStep==2 && school.Count>0){
            var first=school[0];
            double dx=(p.X-first.X)/(39*first.Scale+10),dy=(p.Y-SwimY(first))/(27*first.Scale+10);
            if(dx*dx+dy*dy<=1)return first;
        }
        Swimmer best=null;
        foreach(var s in school){
            double u=(p.X-s.X)/((37+14*Math.Abs(Sin(s.Turn)))*s.Scale);
            double v=(p.Y-SwimY(s))/(39*s.Scale);
            if(u*u+v*v<1 && (best==null || s.Depth>best.Depth))best=s;
        }
        return best;
    }
    void Hover(){
        string k=Hit(mouse);
        if(k!=hover){hoverAt=t;hover=k;}
        Cursor next;
        if(k=="greet1")next=Cursors.SizeAll;
        else if(k=="sizeHandle")next=GripCursor(NearestCorner(mouse));
        else if(k=="waterArea")next=InSelection(mouse) || ItemAt(mouse)!=null?Cursors.SizeAll:Cursors.Arrow;
        else next=k=="drag"||k==""||k=="outside"||k=="guideCard"?Cursors.Arrow:Cursors.Hand;
        if(Cursor!=next)Cursor=next;
    }
    // Captured MouseMove can fire again when the window itself moves. Use a
    // fixed screen-space anchor and move both axes in one native operation.
    void BeginWindowDrag(Point pt){
        dragPointer=null;
        dragOrigin=PointToScreen(new Point());
        pressScreen=PointToScreen(pt);
    }
    void QueueWindowDrag(Point pointer){
        if(!dragging && (pointer-pressScreen).Length<=4*VisualTreeHelper.GetDpi(win).DpiScaleX)return;
        dragging=true;
        dragPointer=pointer;
    }
    void FlushWindowDrag(){
        if(!dragPointer.HasValue)return;
        var target=dragOrigin+(dragPointer.Value-pressScreen);
        dragPointer=null;
        if(!dragging)return;
        int x=(int)Math.Round(target.X),y=(int)Math.Round(target.Y);
        var handle=new System.Windows.Interop.WindowInteropHelper(win).Handle;
        NativeRect current;
        if(!GetWindowRect(handle,out current) || (current.L==x && current.T==y))return;
        // SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE
        if(SetWindowPos(handle,IntPtr.Zero,x,y,0,0,0x15))ClipWindow();
    }
    void MoveMouse(object sender,MouseEventArgs e){
        Point next=e.GetPosition(this);
        if(mouse!=next)NoteActivity();
        mouse=next;
        if(pending && downKey=="greet1" && e.LeftButton==MouseButtonState.Pressed){DragShell(mouse);return;}
        if(pending && movingItem && e.LeftButton==MouseButtonState.Pressed){MoveItem(mouse);return;}
        if(pending && dragOK && e.LeftButton==MouseButtonState.Pressed){
            ScreenPoint pt;
            if(GetCursorPos(out pt))QueueWindowDrag(new Point(pt.X,pt.Y));
            if(dragging){Cursor=Cursors.SizeAll;return;}
        }
        Hover();
    }
    void Down(object sender,MouseButtonEventArgs e){
        mouse=start=e.GetPosition(this);
        pending=true;dragging=false;
        downKey=Hit(mouse);shellMoving=false;
        // A moving bubble is judged where it was pressed, before it drifts on release.
        if(panel==10 && !paused && game==0 && downKey=="arena"){
            pending=false;e.Handled=true;GameInput("arena");return;
        }
        if(IgnoreRepeat(downKey,e.ClickCount)){pending=false;e.Handled=true;return;}
        if(downKey=="greet1"){shellStart=ReefPosition(1);touched=null;dragOK=false;CaptureMouse();return;}
        if(panel==Studio && IgnoreStudioPress(downKey,e.ClickCount)){
            pending=false;return;
        }
        if(panel==Studio && StartItemDrag(downKey,mouse)){dragOK=false;CaptureMouse();return;}
        // Keep the first fish even if its greeting animation moves it between clicks.
        if(e.ClickCount==2 && (downKey=="fish" || downKey=="water") && panel==0 && !g.Clean && touched!=null && school.Contains(touched)){
            var pet=touched.F;touched=null;pending=false;
            page=g.Fish.IndexOf(pet)/4;Detail(pet);return;
        }
        touched=downKey=="fish"?FishAt(mouse):null;
        dragOK=!g.Locked && panel==0&&(downKey=="drag" || downKey=="water" || downKey=="fish" || downKey=="visitor" || downKey.StartsWith("greet") || downKey=="");
        if(dragOK)BeginWindowDrag(start);
        CaptureMouse();
    }
    void Up(object sender,MouseButtonEventArgs e){
        if(!pending)return;
        FlushWindowDrag();
        pending=false;ReleaseMouseCapture();
        mouse=e.GetPosition(this);
        if(downKey=="greet1" && shellMoving){DragShell(mouse);shellMoving=false;SettleReef();Save();Hover();return;}
        if(movingItem){EndItemDrag(mouse);Hover();return;}
        if(!dragging && (downKey==Hit(mouse) || downKey=="fish" || downKey=="visitor" || downKey.StartsWith("greet")))Action(downKey);
        if(dragging){home=null;KeepWindowClear();Save();}
        dragging=false;Hover();
    }
    void RightPress(int clicks){
        if(panel==0 && g.Clean && clicks==2)CleanView(false);
    }
    void KeyPress(object sender,KeyEventArgs e){
        NoteActivity();
        if(panel==Studio && !movingItem && StudioKey(e.Key)){e.Handled=true;return;}
        if(e.Key==Key.Escape){e.Handled=true;if(e.IsRepeat)return;if(panel!=0)BackKey();else if(g.Clean)CleanView(false);else Place(true);return;}
        if(edit==null && Keyboard.Modifiers==ModifierKeys.Control && !e.IsRepeat){
            if(e.Key==Key.S){e.Handled=true;QuickSave();return;}
            if(e.Key==Key.O && panel==0){e.Handled=true;Action("records");return;}
        }
        if(panel==10 && e.Key==Key.Space && game==3){if(!e.IsRepeat)Action("strike");e.Handled=true;return;}
        if(edit!=null){if(e.Key==Key.Enter)Action("rename");return;}
        if(panel!=0 || e.IsRepeat)return;
        if(e.Key==Key.H)CleanView(!g.Clean);
        if(e.Key==Key.L){g.Locked=!g.Locked;Say(g.Locked?"位置已锁定":"可以拖动了");Save();}
        if(e.Key==Key.D)Open(12);
        if(e.Key==Key.Space)Action("b0");
        if(e.Key==Key.M)ToggleMini();
        if(e.Key==Key.P)Action("pin");
    }
    void ToggleMini(){
        home=null;g.Mini=!g.Mini;toastEnd=0;Resize();Save();
    }
    void CloseEdit(){
        if(edit!=null){((Canvas)edit.Parent).Children.Remove(edit);edit=null;}
    }
    void ClosePanel(bool save=true){
        NoteActivity();
        SettleReef();
        CloseEdit();panel=0;ResetRoute();hit.Clear();Resize();InvalidateVisual();
        if(save)Save();
        if(resumeDock!=0)FinishTemporaryPanel();
    }
    void Action(string k){
        if(k=="" || NavigationAction(k))return;
        if(GuideAction(k) || PairAction(k) || FamilyAction(k))return;
        if(MemoryAction(k))return;
        if(panel==BreedingPage && k.StartsWith("parent")){
            int id;
            if(int.TryParse(k.Substring(6),out id)){
                var parent=g.Fish.Find(f=>f.Id==id);
                if(parent!=null)Detail(parent);
            }
            return;
        }
        if(ToyAction(k) || ReefAction(k))return;
        if(EditorAction(k) || LookAction(k))return;
        int born=g.Born,adults=g.Adults,priorTasks=g.GuideTasks;
        if(k=="inspect" && selected!=null){orbit=.83;tilt=.075;spin=true;Open(13);return;}
        if(panel==13){
            if(k=="showMove"){previewEnd=t+ShowTime;return;}
            if(k=="spin")spin=!spin;
            if(k=="front"){orbit=tilt=0;spin=false;}
            if(k=="detail"){if(selected==null)BackOne();else Detail(selected);}
            if(k!="back")return;
        }
        if(panel==10 && (k=="strike" || k.StartsWith("pad") || k=="arena" || k=="coralStart")){GameInput(k);return;}
        if(ProgressAction(k) || DesktopAction(k))return;
        if(ExtraAction(k)){Save();return;}
        switch(k){
            case "close":if(g.CloseToTray && tray!=null)StowWindow();else win.Close();return;
            case "min":win.WindowState=WindowState.Minimized;return;
            case "mini":ToggleMini();return;
            case "pin":win.Topmost=g.Pinned=!g.Pinned;Say(g.Pinned?"已置顶":"已取消置顶",1.5);break;
            case "status":Open(1);break;
            case "house":
                tap=mouse;Burst(tap.X,tap.Y,1,10);
                tapEnd=t+3.2;lastCue=0;
                Say(new[]{"到家啦，今天也辛苦了",scenes[g.Habitat]+"集合啦，一起打个招呼吧","偷偷藏了一点阳光，送给你"}[rand.Next(3)]);break;
            case "gift":
                if(g.Clock<g.BonusAt)return;
                collector=null;pearlWait=0;Point pearl=Gift;int picked=g.Credit(Garden.BubbleReward);g.SchedulePearl();Burst(pearl.X,pearl.Y,2);InviteVisitor(pearl,picked);break;
            case "water":
                tap=mouse;tapEnd=t+2.6;lastCue=0;Burst(tap.X,tap.Y,1,7);break;
            case "visitor":
                if(visitor<0)return;
                Point guest=VisitorPoint();
                visitHappy=t+1.1;Burst(guest.X,guest.Y-19,0,4);
                Say(Garden.Styles[visitor]+"送你一颗心，去图鉴还能再见哦",2.5);
                break;
            case "fish":
                var s=touched??FishAt(start)??FishAt(mouse);if(s==null)return;
                s.Happy=t+1.6;s.Dance=t+1.1;Burst(s.X,s.Y-16);
                bool boosted=g.PetFish(s.F);PetShow(s);
                string reward=boosted && g.LastPlayPearls>0?"  +"+g.LastPlayPearls+" 珍珠":boosted?"  加速 "+Garden.PlayCare+" 秒":"  亲密 +1";
                if(g.MoodOf(s.F)<Feeling.Low && (s.F.Kind>=32 || rand.Next(3)==0))Say(s.F.Name+"「"+PersonalLine(s.F,true)+"」"+reward,2.1);
                else Say(s.F.Name+new[]{"蹭了蹭你的手指","朝你摇了摇尾巴","送你一颗小爱心","在和你打招呼"}[rand.Next(4)]+reward,2.1);
                Daily(2);
                break;
            case "b0":
                if(g.Fish.Count==0){if(layer==IntPtr.Zero)Open(FishShop);return;}
                if(!g.Feed()){Say("还在嚼呢，"+Garden.Duration(g.FeedAt-g.Clock)+" 后再喂吧",1.8);return;}
                foreach(var a in school){a.Ate=false;a.SnackAt=t+(a.F.Kind==26?1.22:Rnd(.02,Temper(a.F)==1?1.18:.68));}
                nextThought=t+4.5;
                feedEnd=t+4;Say(g.LastFeedPearls>0?"开饭啦！  珍珠 +"+g.LastFeedPearls:g.Pearls>=Garden.PearlLimit?"开饭啦！珍珠已满":"开饭啦！今天的投喂珍珠已领完",2.6);Daily(1);break;
            case "b2":if(panel!=4)page=0;Open(2);break;
            case "news":newsPage=Math.Max(0,g.News.FindIndex(n=>!n.Read))/4;Open(NewsPage);break;
            case "newsOlder":if((newsPage+1)*4<g.News.Count)newsPage++;break;
            case "newsNewer":newsPage=Math.Max(0,newsPage-1);break;
            case "newsRead":if(panel==NewsPage)foreach(var n in g.News)n.Read=true;break;
            case "newsRow0":case "newsRow1":case "newsRow2":case "newsRow3":
                int rowIndex=newsPage*4+k[7]-'0';
                if(panel==NewsPage && rowIndex<g.News.Count)g.News[rowIndex].Read=true;
                break;
            case "breeding":Open(BreedingPage);break;
            case "openUpgrade":Open(3);break;

            case "prev":page=Math.Max(0,page-1);break;
            case "next":if((page+1)*4<g.Fish.Count)page++;break;
            case "list":Open(2);break;
            case "album":selected=null;ShowCollection(g.NewRares!=0?1:0);Open(6);break;
            case "mail":
                letter=Math.Max(0,g.FirstUnreadLetter);
                Open(7);ReadVisibleLetter();break;
            case "nextUnread":if(panel==7 && g.HasMail){letter=g.FirstUnreadLetter;ReadVisibleLetter();}break;
            case "older":if(letter<g.Mail.Count-1)letter++;ReadVisibleLetter();break;
            case "newer":if(letter>0)letter--;ReadVisibleLetter();break;
            case "rename":
                if(edit==null)return;
                string name=edit.Text.Trim();
                if(name.Length==0){Say("给我起个名字吧",1.6);return;}
                selected.Name=name;nameDraft=name;edit.Text=name;edit.SelectAll();Say("名字已保存",1.3);break;
            case "send":if(g.CanSend(selected))Open(5);else Say(selected.Adult?"家里要留下两条成鱼哦":"等我长大才能去旅行哦");break;
            case "cancel":Detail(selected);break;
            case "confirm":
                bool releasing=selected.Id==g.ParentOne || selected.Id==g.ParentTwo;
                if(g.Send(selected)){Sync();WaveGoodbye();if(path.Contains(2))Open(2);else ClosePanel();Say(releasing?"指定亲本出海 · 已恢复自动配对":"旅行出发！花色已保留 · 珍珠 +"+g.News[0].Reward);}break;
            case "upgrade":
                if(g.Upgrade()){home=null;ClosePanel();Burst(260,211,2,26);Say("搬进「"+Garden.Homes[g.Level]+"」啦！");}
                else Say(g.Next());break;
            default:
                if(k.StartsWith("row")){int n=page*4+int.Parse(k.Substring(3));if(n<g.Fish.Count)Detail(g.Fish[n]);}break;
        }
        CheckGrowth(born,adults);
        if(k=="fish" && priorTasks==g.GuideTasks)SaveSoon();
        else if(k!="water" && k!="drag")Save();
    }
    void Detail(Pet f){
        if(selected!=f)nameDraft=null;
        selected=f;Open(4);if(testMode)return;
        edit=new TextBox{Text=nameDraft??f.Name,MaxLength=6,FontSize=17,FontWeight=FontWeights.Bold,Foreground=B(ink),Background=B("#F0FBFB"),BorderThickness=new Thickness(0),Width=143,Height=30,VerticalContentAlignment=VerticalAlignment.Center,FontFamily=new FontFamily("Microsoft YaHei UI")};
        edit.LayoutTransform=new ScaleTransform(panelScale,panelScale);
        var origin=shelfView.ToLocal(PanelScreen(new Point(219,113)));
        Canvas.SetLeft(edit,origin.X);Canvas.SetTop(edit,origin.Y);shelfView.Children.Add(edit);
        edit.GotKeyboardFocus+=delegate(object sender,KeyboardFocusChangedEventArgs args){((TextBox)sender).SelectAll();};
    }
}
