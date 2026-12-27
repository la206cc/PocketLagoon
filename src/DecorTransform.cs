using System;
using System.Windows;
using System.Windows.Input;

public partial class Pool {
    double ContentScale { get { return g==null?1:g.ContentScale; } }
    // All editing happens in tank coordinates, including when the shelf is in
    // another window. Keep the rotated corners separate from the bounds used
    // for coarse rejection and the shadow on the ground.
    static Rect ItemFrame(Ornament o,double content=1){
        var info=DecorItem.All[o.Kind];
        double w=o.Floor?520:o.Scale*info.Width*content,h=o.Scale*info.Height*content;
        return new Rect(o.X-w/2,o.Y-h/2,w,h);
    }
    static Point Pivot(Ornament o,double content=1){
        return new Point(o.X,o.Floor?ItemFrame(o,content).Top:o.Y);
    }
    static Point TurnPoint(Ornament o,double x,double y,double content=1){
        double c=Cos(o.Radians),s=Sin(o.Radians);
        return Pivot(o,content)+new Vector(c*x-s*y,s*x+c*y);
    }
    static Rect ItemBox(Ornament o,double content=1){
        Rect frame=ItemFrame(o,content);
        double c=Math.Abs(Cos(o.Radians)),s=Math.Abs(Sin(o.Radians));
        double w=c*frame.Width+s*frame.Height,h=s*frame.Width+c*frame.Height;
        if(o.Floor && o.Angle!=0)return new Rect(0,0,520,366);
        return new Rect(o.X-w/2,o.Y-h/2,w,h);
    }
    static bool InFrame(Ornament o,Point pt,double pad=0,double content=1){
        Rect frame=ItemFrame(o,content);
        double c=Cos(o.Radians),s=Sin(o.Radians),x=pt.X-o.X,y=pt.Y-o.Y;
        return Math.Abs(c*x+s*y)<=frame.Width/2+pad && Math.Abs(-s*x+c*y)<=frame.Height/2+pad;
    }
    static bool IsHandle(string key){return key=="turnHandle" || key=="sizeHandle";}
    Point gripOrigin;
    double gripAngle,gripScale;
    static double Bearing(Point p,Point pivot){
        return Math.Atan2(p.Y-pivot.Y,p.X-pivot.X)*180/Math.PI;
    }
    void AdjustGrip(Point p){
        var o=Picked;
        if(downKey=="turnHandle"){
            if((p-gripOrigin).Length<6)return;
            double a=Ornament.Normalize(gripAngle+Bearing(p,gripOrigin)-Bearing(grabStart,gripOrigin));
            double snap=Math.Round(a/90)*90;
            if(Math.Abs(a-snap)<2.5)a=snap;
            if((Keyboard.Modifiers & ModifierKeys.Shift)!=0)a=Math.Round(a/15)*15;
            o.Angle=Math.Round(a,1);
            Cursor=Cursors.Hand;
        }else{
            // A sand strip is anchored along the glass base. Its upper edge
            // sets thickness. Other sprites scale uniformly about their centre.
            double ratio=o.Floor ? gripScale-(p.Y-grabStart.Y)/(DecorItem.All[o.Kind].Height*ContentScale) :
                gripScale*(p-gripOrigin).Length/Math.Max(1,(grabStart-gripOrigin).Length);
            o.Size=Clamp(Math.Round((ratio-1)*100)/20,Ornament.MinSize,Ornament.MaxSize);
            Cursor=GripCursor(dragCorner);
        }
        o.Move(gripOrigin.X,gripOrigin.Y,g.Tank,ContentScale);
        InvalidateVisual();
        if(shelfView!=null)shelfView.InvalidateVisual();
    }
    readonly Point[] corners=new Point[4];
    int dragCorner;
    static Point BoundGrip(Point p){
        return new Point(Clamp(p.X,21,499),Clamp(p.Y,36,340));
    }
    bool ClearOfCorners(Point p,int count,double gap){
        for(int i=0;i<count;i++)if((p-corners[i]).LengthSquared<gap*gap)return false;
        return true;
    }
    Rect SelectionFrame(Ornament o){
        Rect f=ItemFrame(o,ContentScale);
        if(!o.Floor)f.Inflate(Math.Max(4,15-f.Width/2),Math.Max(4,15-f.Height/2));
        return f;
    }
    // Project off-screen corners back onto the glass. Keep each one reachable
    // even when two corners project onto the same edge.
    void LayoutCorners(Ornament o,Rect f){
        for(int i=0;i<4;i++){
            Point raw=TurnPoint(o,i==0 || i==3?f.Width/2:-f.Width/2,i<2?f.Height/2:-f.Height/2,ContentScale);
            Point p=BoundGrip(raw);
            if(!ClearOfCorners(p,i,20) || (p-Pivot(o,ContentScale)).LengthSquared<225){
                double best=double.PositiveInfinity;
                for(int j=1;j<=4;j++)for(int k=0;k<8;k++){
                    int cell=k<4?k:k+1; // skip the centre of this 3x3 grid
                    Point q=BoundGrip(raw)+new Vector((cell%3-1)*21*j,(cell/3-1)*21*j);
                    q=BoundGrip(q);
                    double dist=(q-raw).LengthSquared;
                    if(dist>=best || (q-Pivot(o,ContentScale)).LengthSquared<225 || !ClearOfCorners(q,i,20))continue;
                    best=dist;p=q;
                }
            }
            corners[i]=p;
        }
    }
    int NearestCorner(Point p){
        int n=0;
        for(int i=1;i<4;i++)if((p-corners[i]).LengthSquared<(p-corners[n]).LengthSquared)n=i;
        return n;
    }
    Cursor GripCursor(int i){
        if(Picked==null || Picked.Floor)return Cursors.SizeNS;
        double a=Picked.Angle+(i%2==0?45:-45);
        int axis=((int)Math.Round(a/45)+8)%4;
        return axis==0?Cursors.SizeWE:axis==1?Cursors.SizeNWSE:axis==2?Cursors.SizeNS:Cursors.SizeNESW;
    }
    Point Grip(Ornament o,bool turn){
        if(o.Floor){
            if(!turn)return Pivot(o,ContentScale);
            var ridge=TurnPoint(o,105,0,ContentScale);
            if(ridge.Y>340 || ridge.Y<36)ridge=TurnPoint(o,-105,0,ContentScale);
            return ridge;
        }
        Rect f=SelectionFrame(o);
        LayoutCorners(o,f);
        if(!turn)return corners[0];
        Point best=new Point();
        double least=double.PositiveInfinity;
        for(int i=0;i<16;i++){
            double halfEdge=(i%2==0?f.Width:f.Height)/2;
            double stem=Math.Sqrt(Math.Max(17*17,37*37-halfEdge*halfEdge))+32*(i/4);
            double a=i*Math.PI/2;
            Point raw=TurnPoint(o,(f.Width/2+stem)*Sin(a),-(f.Height/2+stem)*Cos(a),ContentScale);
            Point p=BoundGrip(raw);
            if(!ClearOfCorners(p,4,36) || (p-Pivot(o,ContentScale)).LengthSquared<625)continue;
            double cost=(p-raw).LengthSquared+stem*stem;
            if(cost<least){best=p;least=cost;}
            if(i<4 && p==raw)break;
        }
        return best;
    }
    void Handle(Point p,bool turn,string color,int index=0){
        string id=turn?"turnHandle":"sizeHandle";
        double radius=(turn?7.4:6.3)*(mini?1.28:1);
        bool active=movingItem?downKey==id && (turn || Picked.Floor || dragCorner==index):
                hover==id && (turn || Picked.Floor || NearestCorner(mouse)==index);
        Target(id,p.X-radius-3,p.Y-radius-3,2*radius+6,2*radius+6);
        E(p.X,p.Y+1.5,radius+.8,radius+.8,"#4A17425F");
        E(p.X,p.Y,radius,radius,active?"#165A76":color,white,1.25);
        T(p.X,p.Y);S(radius/10,radius/10);
        if(turn)G("M4.6,-1.7 A5,5 0 1 0 4.3,2.4 M4.7,-5.7 L4.7,-1.4 L.6,-1.4",null,white,1.65);
        else if(Picked.Floor)G("M0,-6 V6 M-3,-3 L0,-6 3,-3 M-3,3 L0,6 3,3",null,white,1.65);
        else {A(Picked.Angle+(index%2)*90);G("M-4.2,-4.2 L4.2,4.2 M-4.5,-.4 V-4.5 H-.4 M.4,4.5 H4.5 V.4",null,white,2.1);Pop();}
        Pop(2);
    }
    void DrawSelection(){
        var o=Picked;if(o==null)return;
        var f=SelectionFrame(o);
        string c=trial==null?"#0B9A8B":"#DB7619";
        var pivot=Pivot(o,ContentScale);
        Point turn=Grip(o,true),size=o.Floor?pivot:corners[dragCorner];
        // Keep the grabbed end under the cursor until release. Switching to
        // another visible edge mid-turn would make the knob jump across the item.
        if(movingItem && dragStarted && downKey=="turnHandle"){
            double a=(o.Angle-gripAngle)*Math.PI/180;
            Vector v=grabStart-gripOrigin;
            turn=new Point(Clamp(pivot.X+v.X*Cos(a)-v.Y*Sin(a),21,499),
                Clamp(pivot.Y+v.X*Sin(a)+v.Y*Cos(a),36,340));
        }
        d.PushClip(Geo(tank));
        A(o.Angle,pivot.X,pivot.Y);
        if(o.Floor){
            L(-150,f.Top,670,f.Top,white,3);
            L(-150,f.Top,670,f.Top,c,1.4);
        }else{
            R(f.X,f.Y,f.Width,f.Height,6,null,white,3);
            R(f.X,f.Y,f.Width,f.Height,6,null,c,1.35);
        }
        Pop();
        if(!o.Floor){
            Vector delta=turn-pivot;
            if(delta.Length>22){
                delta.Normalize();
                double dx=delta.X*Cos(o.Radians)+delta.Y*Sin(o.Radians);
                double dy=delta.Y*Cos(o.Radians)-delta.X*Sin(o.Radians);
                Point edge=pivot+delta*(.5/Math.Max(Math.Abs(dx)/f.Width,Math.Abs(dy)/f.Height));
                L(turn.X,turn.Y,edge.X,edge.Y,white,2.6);
                L(turn.X,turn.Y,edge.X,edge.Y,c,1.15);
            }
        }
        Pop();
        if(o.Floor)Handle(size,false,c);
        else for(int i=0;i<4;i++)Handle(corners[i],false,c,i);
        Handle(turn,true,c);
        if(movingItem && IsHandle(downKey)){
            bool rotating=downKey=="turnHandle";
            var grip=rotating?turn:size;
            double x=Clamp(grip.X,62,458),y=grip.Y<70?grip.Y+31:grip.Y-31;
            R(x-30,y-11,60,22,10,"#E6235366");
            Txt(rotating?Math.Round(o.Angle)+"°":Math.Round(o.Scale*100)+"%",x,y,13,white);
        }
    }
}
