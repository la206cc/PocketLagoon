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
            Cursor=o.Floor?Cursors.SizeNS:Cursors.SizeNWSE;
        }
        o.Move(gripOrigin.X,gripOrigin.Y,g.Tank,ContentScale);
        InvalidateVisual();
        if(shelfView!=null)shelfView.InvalidateVisual();
    }
    // Tuck the handles inside the viewport if a corner is outside the glass.
    Point Grip(Ornament o,bool turn){
        Rect f=ItemFrame(o,ContentScale);
        if(o.Floor){
            // Pivot on the top edge so changing the slope keeps the thickness
            // control exactly on the ridge, even at very steep angles.
            if(!turn)return Pivot(o,ContentScale);
            var ridge=TurnPoint(o,105,0,ContentScale);
            if(ridge.Y>340 || ridge.Y<36)ridge=TurnPoint(o,-105,0,ContentScale);
            return ridge;
        }
        double x=Math.Max(18,f.Width/2+4),y=Math.Max(18,f.Height/2+4);
        Point size=turn?Grip(o,false):new Point();
        Point best=new Point();
        double least=double.PositiveInfinity;
        // A tiny ornament at the very corner can crowd all four edge
        // positions. Extend the rotation stem into the tank in that case.
        for(int i=0;i<(turn?8:4);i++){
            if(i==4 && !double.IsInfinity(least))break;
            double a=i*Math.PI/2,stem=i<4?19:62;
            Point p=turn?TurnPoint(o,(x+stem)*Sin(a),-(y+stem)*Cos(a),ContentScale):
                TurnPoint(o,i==0 || i==3?x:-x,i<2?y:-y,ContentScale);
            var bounded=new Point(Clamp(p.X,21,499),Clamp(p.Y,36,340));
            if(turn && (bounded-size).Length<36)continue;
            double distance=(bounded-p).LengthSquared;
            if(distance<least){best=bounded;least=distance;}
            if(distance==0)break;
        }
        return best;
    }
    void Handle(Point p,bool turn,string color){
        string id=turn?"turnHandle":"sizeHandle";
        double radius=mini?13:10.3;
        Target(id,p.X-radius-3,p.Y-radius-3,2*radius+6,2*radius+6);
        E(p.X,p.Y+1.5,radius+1.3,radius+1.3,"#4A17425F");
        E(p.X,p.Y,radius,radius,hover==id?"#165A76":color,white,1.8);
        T(p.X,p.Y);S(radius/10,radius/10);
        if(turn)G("M4.6,-1.7 A5,5 0 1 0 4.3,2.4 M4.7,-5.7 L4.7,-1.4 L.6,-1.4",null,white,1.65);
        else if(Picked.Floor)G("M0,-6 V6 M-3,-3 L0,-6 3,-3 M-3,3 L0,6 3,3",null,white,1.65);
        else G("M-4.2,-4.2 L4.2,4.2 M-4.5,-.4 V-4.5 H-.4 M.4,4.5 H4.5 V.4",null,white,1.65);
        Pop(2);
    }
    void DrawSelection(){
        var o=Picked;if(o==null)return;
        var f=ItemFrame(o,ContentScale);
        string c=trial==null?"#0B9A8B":"#DB7619";
        var pivot=Pivot(o,ContentScale);
        Point size=Grip(o,false),turn=Grip(o,true);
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
            f.Inflate(4,4);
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
        Handle(size,false,c);Handle(turn,true,c);
        if(movingItem && IsHandle(downKey)){
            bool rotating=downKey=="turnHandle";
            var grip=rotating?turn:size;
            double x=Clamp(grip.X,62,458),y=grip.Y<70?grip.Y+31:grip.Y-31;
            R(x-30,y-11,60,22,10,"#E6235366");
            Txt(rotating?Math.Round(o.Angle)+"°":Math.Round(o.Scale*100)+"%",x,y,13,white);
        }
    }
}
