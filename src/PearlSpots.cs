using System;
using System.Windows;

public partial class Pool {
    bool CoveredByIcon(double x,double y){
        if(layer==IntPtr.Zero || iconRects==null)return false;
        double sx=(anchor.R-anchor.L)/520.0,sy=(anchor.B-anchor.T)/366.0;
        var bubble=new Rect(anchor.L+(x-31)*sx,anchor.T+(y-31)*sy,62*sx,62*sy);
        bubble.Inflate(8,8);
        foreach(var icon in iconRects)if(icon.IntersectsWith(bubble))return true;
        return false;
    }
    // Jittered samples keep both shallow and deep water in the running.
    // Only the pearl can move around icon masks. Never move the tank or the icons.
    void PickPearlSpot(){
        double best=double.MinValue;
        Point pick=new Point(260,180);
        bool blocked=false;
        for(int i=0;i<48;i++){
            double x=66+97*(i%4)+Rnd(0,97),y=111+56*((i/4)%3)+Rnd(0,56);
            if(x<GlassInset(g.Tank,y)+35 || x>485-GlassInset(g.Tank,y))continue;
            bool covered=CoveredByIcon(x,y);
            double score=rand.NextDouble()-(covered?100:0);
            for(int k=0;k<reefNames.Length;k++)
                if(g.InReef(k) && Distance(x,y,ReefPosition(k))<54)score-=1.5;
            if(g.PearlX>0 && Distance(x,y,new Point(g.PearlX,g.PearlY))<116)score-=8;
            foreach(var o in g.Ornaments){
                if(o.Stored || o.Floor)continue;
                Rect box=ItemBox(o,g.ContentScale);box.Inflate(21,21);
                if(box.Contains(x,y)){score-=2;break;}
            }
            foreach(var s in school){
                double dist=Distance(s.X,s.Y,new Point(x,y));
                if(dist<26+45*s.Scale)score-=.85;
            }
            if(score>best){best=score;pick=new Point(x,y);blocked=covered;}
        }
        if(blocked && g.PearlPlaced)return;
        g.PearlX=pick.X;g.PearlY=pick.Y;g.PearlPlaced=true;
        pearlWait=0;
    }
    Point Gift {
        get{
            if(!g.PearlPlaced && g.Clock>=g.BonusAt)PickPearlSpot();
            double phase=t*.86+g.PearlX*.047;
            return new Point(g.PearlX+5*Sin(phase),g.PearlY+6*Cos(phase*1.48));
        }
    }
}
