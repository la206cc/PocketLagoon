using System;
using System.Collections.Generic;
using System.Windows;

public partial class Pool {
    // A companion remembers where it is, what it is doing and when to decide
    // again. Positions are integrated every frame instead of sampled from a
    // fixed sine wave, so arriving and resting are real states.
    class Critter {
        public double X,Y,Z,GoalX,GoalY,GoalZ,Vx,Vy;
        public double Until,NextSearch,Phase;
        public int State,Zone;
        public Ornament Perch,LastPerch,Den;
        public double PerchX,PerchY,DenX,DenY,DenZ;
        public bool Ready;
    }
    class Spot {
        public Ornament O;
        public double X,Y,Z,LX,LY;
    }
    readonly Critter[] critters={new Critter(),new Critter(),new Critter(),new Critter(),new Critter(),new Critter(),new Critter(),new Critter()};
    bool crittersStarted;

    static bool IsPlantKind(int k){return (k>=0 && k<=4) || k==41 || k==43 || k==44;}
    static bool IsDenKind(int k){
        return (k>=10 && k<=19) || k==23 || k==24 || k==26 || k==34 || k==35 ||
            k==37 || k==38 || k==39 || k==46;
    }
    bool InTank(double x,double y){
        if(x<10 || x>510 || y<48 || y>358)return false;
        return Geo(tanks[g.Tank]).FillContains(new Point(x,y));
    }
    Ornament ActiveSand(){
        for(int i=0;i<g.Ornaments.Count;i++){
            var o=g.Ornaments[i];
            if(o!=null && o.Floor && !o.Stored)return o;
        }
        return null;
    }
    double SandSlope(Ornament o){
        if(o==null || o.Angle==0)return 0;
        return Clamp(Math.Tan(o.Radians),-1.25,1.25);
    }
    // The sand sprite fades in over its top fifth. Use the start of the solid
    // sand as the walking surface; a tilted bed is followed along its ridge.
    double SandSurfaceY(Ornament o,double x){
        double h=o.Scale*DecorItem.All[o.Kind].Height*g.ContentScale;
        double top=o.Y-h/2;
        double fade=.16*h;
        if(o.Angle==0)return top+fade;
        double c=Cos(o.Radians),s=Sin(o.Radians);
        if(Math.Abs(c)<.18)return top+fade;
        double u=(x-o.X+fade*s)/c;
        return top+u*s+fade*c;
    }
    double BareBottomY(){
        // The lowest band that remains visible and clickable above the bottom
        // control rail (and above the curved glass lip).
        return g.Tank==2?305:311;
    }
    double CrabStandY(double x){
        var sand=ActiveSand();
        double leg=9.5*g.ContentScale;
        double y=sand==null?BareBottomY():SandSurfaceY(sand,x)-leg;
        // A very thick or steep bed can reach high into the tank; keep the
        // crab inside the glass and never sink below the bare tank bottom.
        return Clamp(y,104,BareBottomY()-2*g.ContentScale);
    }
    double CrabSlopeAt(double x){
        return SandSlope(ActiveSand());
    }
    double CrabSpeedScale(){
        var sand=ActiveSand();
        if(sand==null)return 1;
        // Sand gives less grip than bare glass, and a slope costs more still.
        return .76/(1+1.65*Math.Abs(SandSlope(sand)));
    }
    void CollectPlantSpots(List<Spot> spots,double minBodyY,double maxBodyY){
        foreach(var o in g.Ornaments){
            if(o==null || o.Stored || o.Floor || !IsPlantKind(o.Kind))continue;
            var item=DecorItem.All[o.Kind];
            double w=item.Width*o.Scale*g.ContentScale,h=item.Height*o.Scale*g.ContentScale;
            double[] xs={-.14,0,.14},ys={-.30,-.14,.02};
            foreach(double fx in xs)foreach(double fy in ys){
                double lx=fx*w,ly=fy*h;
                Point p=TurnPoint(o,o.Flipped?-lx:lx,ly,g.ContentScale);
                if(!InTank(p.X,p.Y))continue;
                double bodyY=p.Y-21*animalScale[3]*g.ContentScale;
                if(bodyY<minBodyY || bodyY>maxBodyY || !InTank(p.X,bodyY))continue;
                spots.Add(new Spot{O=o,X=p.X,Y=bodyY,Z=o.Foreground?32:10,LX=lx,LY=ly});
            }
        }
    }
    void CollectDenSpots(List<Spot> spots){
        double content=g.ContentScale;
        foreach(var o in g.Ornaments){
            if(o==null || o.Stored || o.Floor || !IsDenKind(o.Kind))continue;
            var b=ItemBox(o,content);
            double side=o.Foreground?30:12;
            foreach(double sxd in new[]{-1.0,1.0}){
                double x=b.Left-11*content,y=b.Bottom-12*content;
                if(sxd>0){x=b.Right+11*content;}
                // Prefer a spot a little off the floor, beside the shelter.
                if(x<74 || x>446 || y<174 || y>284 || !InTank(x,y))continue;
                spots.Add(new Spot{O=o,X=x,Y=y,Z=side});
            }
            if(b.Top+24*content>=176 && b.Top+24*content<=284){
                double x=Clamp(o.X,84,436),y=b.Top+24*content;
                if(InTank(x,y))spots.Add(new Spot{O=o,X=x,Y=y,Z=side});
            }
        }
    }
    void MoveCritter(Critter c,double dt,double tx,double ty,double tz,double speed,double response){
        double dx=tx-c.X,dy=ty-c.Y;
        double len=Math.Sqrt(dx*dx+dy*dy);
        double wantX=0,wantY=0;
        if(len>.01){
            double ease=Math.Min(1,len/16);
            wantX=speed*ease*dx/len;wantY=speed*ease*dy/len;
        }
        double blend=1-Math.Exp(-dt*response);
        c.Vx+=(wantX-c.Vx)*blend;c.Vy+=(wantY-c.Vy)*blend;
        c.X+=c.Vx*dt;c.Y+=c.Vy*dt;
        c.Z+=(tz-c.Z)*(1-Math.Exp(-dt*1.3));
    }
    void GlideCritter(Critter c,double dt,double tx,double ty,double tz,double response){
        double blend=1-Math.Exp(-dt*response);
        c.Vx+=(0-c.Vx)*blend;c.Vy+=(0-c.Vy)*blend;
        c.X+=(tx-c.X)*blend;c.Y+=(ty-c.Y)*blend;c.Z+=(tz-c.Z)*blend;
    }

    void ResetCritters(){
        Array.Clear(critters,0,critters.Length);
        for(int k=0;k<critters.Length;k++)critters[k]=new Critter();
        crittersStarted=true;
        for(int k=0;k<critters.Length;k++)if(g.InReef(k))InitCritter(k);
        UpdateCritters(0);
    }
    void SyncCritter(int k){
        if(k<0 || k>=critters.Length)return;
        critters[k]=new Critter();
        if(crittersStarted && g.InReef(k))InitCritter(k);
    }
    void InitCritter(int k){
        var c=critters[k];c.Phase=Rnd(0,Math.PI*2);c.Ready=true;
        switch(k){
            case 0:
                c.X=365;c.Y=158;c.Z=-8;c.Zone=2;
                PickJellyGoal(c,true);
                break;
            case 1:
                c.X=g.ShellX>0?g.ShellX:shellX;c.Y=g.ShellX>0?g.ShellY:299;c.Z=-18;
                break;
            case 2:
                c.X=300;c.Y=CrabStandY(300);c.Z=6;c.State=0;c.Until=t+Rnd(.8,2.4);
                PickCrabGoal(c);c.State=1;
                break;
            case 3:
                c.X=142;c.Y=190;c.Z=0;c.State=0;
                if(!PickSeaPerch(c))PickSeaRoam(c);
                else{
                    Point bridge=SeaAnchorBridge(c);
                    c.X=bridge.X;c.Y=bridge.Y;c.Z=c.GoalZ;c.State=2;c.Until=t+Rnd(20,36);
                }
                break;
            case 4:
                c.X=230;c.Y=250;c.Z=0;c.State=0;c.Until=t+Rnd(9,18);
                if(!PickDen(c)){c.GoalX=c.X;c.GoalY=c.Y;c.GoalZ=c.Z;}
                break;
            case 6:c.X=100;c.Y=244;c.Z=0;break;
            case 7:c.X=312;c.Y=100;c.Z=4;break;
            default:
                c.X=246;c.Y=140;c.Z=-4;c.State=0;c.Zone=-1;
                PickTurtleGoal(c);
                break;
        }
    }

    void AdaptCrittersToScene(){
        if(!crittersStarted)return;
        if(g.InReef(2)){
            var crab=critters[2];
            crab.X=Clamp(crab.X,72,448);
            crab.Y=CrabStandY(crab.X);
        }
        if(g.InReef(3)){
            var sea=critters[3];
            Point bridge;
            if(sea.State==2 && !SeaAnchorBridge(sea,out bridge))ReleaseSeaHorse(sea);
            else if(sea.State==1 && (sea.Perch==null || sea.Perch.Stored || !g.Ornaments.Contains(sea.Perch))){
                sea.State=0;sea.Perch=null;PickSeaRoam(sea);
                sea.NextSearch=t+Rnd(2.5,6);
            }
        }
        if(g.InReef(4)){
            var oct=critters[4];
            if(oct.Den!=null && (oct.Den.Stored || !g.Ornaments.Contains(oct.Den) || !IsDenKind(oct.Den.Kind))){
                oct.Den=null;oct.State=1;oct.Zone=0;
                PickOctopusGoal(oct);
                oct.Until=t+Rnd(8,13);
            }
        }
    }

    // ---- Jellyfish -------------------------------------------------------
    void PickJellyGoal(Critter c,bool first=false){
        if(first)c.Zone=2;
        else c.Zone=(c.Zone+1)%3;
        double[] lo={116,164,222},hi={158,218,280};
        double[] zl={16,-2,-24};
        c.GoalY=Rnd(lo[c.Zone],hi[c.Zone]);
        c.GoalX=Rnd(96,424);
        if(first && c.Zone==2)c.GoalX=Rnd(330,420);
        c.GoalZ=zl[c.Zone];
        c.Until=t+Rnd(24,38);
    }
    void UpdateJelly(Critter c,double dt){
        if(t>=c.Until)PickJellyGoal(c);
        if(dt<=0)return;
        // Slow ambient drift plus a weak tendency towards the new layer.
        double want=Clamp((c.GoalX-c.X)*.055,-11,11)+6.5*Sin(t*.31+c.Phase)+2.8*Sin(t*.73+c.Phase*.4);
        if(c.X<86)want=Math.Abs(want)+6;
        if(c.X>434)want=-Math.Abs(want)-6;
        c.Vx+=(want-c.Vx)*(1-Math.Exp(-dt*.72));
        c.X=Clamp(c.X+c.Vx*dt,76,444);
        // Bell contractions alternate with passive sinking. More pulses are
        // spent when the current layer is below the chosen destination.
        if(t>=c.NextSearch){
            bool below=c.Y>c.GoalY+8,above=c.Y<c.GoalY-8;
            c.NextSearch=t+(below?Rnd(2.6,3.8):above?Rnd(4.2,5.6):Rnd(3.6,4.8));
            double pulse=below?Rnd(23,31):above?Rnd(2,5):Rnd(8,13);
            c.Vy-=pulse;
        }
        c.Vy+=(2.5-c.Vy)*(1-Math.Exp(-dt*1.35));
        c.Y=Clamp(c.Y+c.Vy*dt,116,282);
        c.Z+=(c.GoalZ-c.Z)*(1-Math.Exp(-dt*.24));
    }

    // ---- Crab -----------------------------------------------------------
    double CrabAllowedX(double x){
        double y=Clamp(CrabStandY(x),50,350);
        double edge=GlassInset(g.Tank,y)+25*g.ContentScale;
        return Clamp(x,edge,520-edge);
    }
    void PickCrabGoal(Critter c){
        double best=-1e9;double bx=c.X;
        for(int n=0;n<10;n++){
            double travel=Rnd(90,275)*(rand.Next(2)==0?-1:1);
            double x=CrabAllowedX(c.X+travel);
            if(Math.Abs(x-c.X)<55){x=CrabAllowedX(c.X-travel);}
            double y=CrabStandY(x);
            double clear=999;
            if(g.InReef(1) && g.ShellX>0)clear=Math.Min(clear,Math.Sqrt((x-g.ShellX)*(x-g.ShellX)+(y-g.ShellY)*(y-g.ShellY)));
            foreach(var o in g.Ornaments){
                if(o==null || o.Stored || o.Floor || o.Foreground)continue;
                var box=ItemBox(o,g.ContentScale);
                box.Intersect(new Rect(x-19,y-15,38,30));
                if(!box.IsEmpty)clear=Math.Min(clear,Math.Max(0,box.Width));
            }
            double score=Math.Min(80,Math.Abs(x-c.X))*.035+Math.Min(70,clear)*.08+rand.NextDouble()*1.6;
            if(score>best){best=score;bx=x;}
        }
        c.GoalX=bx;c.GoalY=CrabStandY(bx);
        c.Until=t+Rnd(9,17);
    }
    void UpdateCrab(Critter c,double dt){
        if(dt<=0)return;
        if(c.State==0){
            c.Vx+=(0-c.Vx)*(1-Math.Exp(-dt*5));
            if(t>=c.Until){PickCrabGoal(c);c.State=1;}
        }else{
            double dir=c.GoalX>=c.X?1:-1;
            double speed=33*CrabSpeedScale();
            double want=dir*speed;
            c.Vx+=(want-c.Vx)*(1-Math.Exp(-dt*3.4));
            c.X+=c.Vx*dt;
            if((dir>0 && c.X>=c.GoalX) || (dir<0 && c.X<=c.GoalX) || t>c.Until){
                c.X=Clamp(c.GoalX,70,450);c.Vx=0;c.State=0;c.Until=t+Rnd(1.4,4.3);
            }
        }
        c.X=Clamp(c.X,70,450);
        double bob=c.State==1?.55*Sin(t*7.2+c.Phase):.35*Sin(t*1.3+c.Phase);
        double targetY=CrabStandY(c.X)+bob;
        c.Y+=(targetY-c.Y)*(1-Math.Exp(-dt*6.5));
        c.Z+=(5.5-c.Z)*(1-Math.Exp(-dt*.8));
    }

    // ---- Seahorse -------------------------------------------------------
    Point SeaAnchorBridge(Critter c){
        Point p;
        if(!SeaAnchorBridge(c,out p))return new Point(c.X,c.Y);
        c.GoalX=p.X;c.GoalY=p.Y;c.GoalZ=c.Perch!=null && c.Perch.Foreground?32:10;
        return p;
    }
    bool SeaAnchorBridge(Critter c,out Point body){
        body=new Point();
        var o=c.Perch;
        if(o==null || o.Stored || !g.Ornaments.Contains(o) || !IsPlantKind(o.Kind))return false;
        Point p=TurnPoint(o,o.Flipped?-c.PerchX:c.PerchX,c.PerchY,g.ContentScale);
        double y=p.Y-21*animalScale[3]*g.ContentScale;
        if(y<108 || y>280 || !InTank(p.X,y))return false;
        body=new Point(p.X,y);
        return true;
    }
    bool PickSeaPerch(Critter c){
        var spots=new List<Spot>();
        CollectPlantSpots(spots,108,280);
        if(spots.Count==0)return false;
        double best=-1e9;Spot pick=null;
        foreach(var s in spots){
            double dist=Math.Sqrt((s.X-c.X)*(s.X-c.X)+(s.Y-c.Y)*(s.Y-c.Y));
            double score=rand.NextDouble()*1.15+Math.Min(170,dist)*.0055;
            if(s.O==c.LastPerch)score-=2.8;
            if(s.Z>20)score-=.35;
            if(score>best){best=score;pick=s;}
        }
        c.Perch=pick.O;c.PerchX=pick.LX;c.PerchY=pick.LY;
        c.GoalX=pick.X;c.GoalY=pick.Y;c.GoalZ=pick.Z;
        return true;
    }
    void PickSeaRoam(Critter c){
        // No plant is required: alternate vertical thirds and cross the tank.
        int zone;int guard=0;
        do{zone=rand.Next(3);}while(zone==c.Zone && ++guard<6);
        c.Zone=zone;
        double y=122+zone*48+Rnd(-13,13);
        double x=c.X<260?Rnd(282,432):Rnd(88,238);
        if(rand.Next(5)==0)x=Rnd(96,424);
        c.GoalX=x;c.GoalY=Clamp(y,116,280);c.GoalZ=Rnd(-24,22);
        c.Until=t+Rnd(5,11);
    }
    void ReleaseSeaHorse(Critter c){
        c.LastPerch=c.Perch;c.Perch=null;c.State=0;
        PickSeaRoam(c);c.NextSearch=t+Rnd(3,7);
    }
    void UpdateSeaHorse(Critter c,double dt){
        if(dt<=0)return;
        if(c.State==2){
            Point bridge;
            if(!SeaAnchorBridge(c,out bridge)){ReleaseSeaHorse(c);return;}
            double sx=bridge.X+2.1*Sin(t*.82+c.Phase),sy=bridge.Y+1.5*Sin(t*.61+c.Phase*.7);
            GlideCritter(c,dt,sx,sy,c.Perch!=null && c.Perch.Foreground?32:10,3.2);
            if(t>=c.Until)ReleaseSeaHorse(c);
        }else if(c.State==1){
            Point bridge;
            if(!SeaAnchorBridge(c,out bridge)){ReleaseSeaHorse(c);return;}
            MoveCritter(c,dt,bridge.X,bridge.Y,c.GoalZ,29,3.0);
            double gap=Math.Sqrt((c.X-bridge.X)*(c.X-bridge.X)+(c.Y-bridge.Y)*(c.Y-bridge.Y));
            if(gap<7 || (t>=c.Until && gap<28)){
                c.State=2;c.Until=t+Rnd(20,36);
            }else if(t>=c.Until){
                c.Perch=null;c.State=0;PickSeaRoam(c);c.NextSearch=t+Rnd(2.5,6);
            }
        }else{
            MoveCritter(c,dt,c.GoalX,c.GoalY,c.GoalZ,28,2.8);
            double gap=Math.Sqrt((c.X-c.GoalX)*(c.X-c.GoalX)+(c.Y-c.GoalY)*(c.Y-c.GoalY));
            if(gap<9 || t>=c.Until){
                if(t>=c.NextSearch && rand.NextDouble()<.87 && PickSeaPerch(c)){
                    c.State=1;c.Until=t+Rnd(10,18);
                }else{
                    PickSeaRoam(c);
                }
            }
        }
    }

    // ---- Octopus --------------------------------------------------------
    bool PickDen(Critter c){
        var spots=new List<Spot>();
        CollectDenSpots(spots);
        if(spots.Count==0)return false;
        double best=-1e9;Spot pick=null;
        foreach(var s in spots){
            double dist=Math.Abs(s.X-c.X);
            double score=rand.NextDouble()*1.3+Math.Min(150,dist)*.003;
            if(s.O==c.Den)score-=.15;
            if(s.Z>20)score-=.5;
            if(score>best){best=score;pick=s;}
        }
        c.Den=pick.O;c.DenX=pick.X;c.DenY=pick.Y;c.DenZ=pick.Z;
        c.GoalX=pick.X;c.GoalY=pick.Y;c.GoalZ=pick.Z;
        return true;
    }
    void PickOctopusGoal(Critter c){
        double best=-1e9,bx=c.X,by=245;
        for(int n=0;n<8;n++){
            double x=Rnd(84,436),y=Rnd(188,280);
            double travel=Math.Sqrt((x-c.X)*(x-c.X)+(y-c.Y)*(y-c.Y));
            double away=c.Den==null?0:Math.Min(180,Math.Abs(x-c.DenX)+Math.Abs(y-c.DenY)*.5);
            double score=Math.Min(120,travel)*.05+away*.012+rand.NextDouble()*1.5;
            if(score>best){best=score;bx=x;by=y;}
        }
        c.GoalX=bx;c.GoalY=by;c.GoalZ=Rnd(-4,22);
    }
    void UpdateOctopus(Critter c,double dt){
        if(dt<=0)return;
        if(c.Den!=null && (c.Den.Stored || !g.Ornaments.Contains(c.Den) || !IsDenKind(c.Den.Kind))){
            c.Den=null;
            if(c.State!=1){c.State=1;PickOctopusGoal(c);c.Until=t+Rnd(8,13);}
        }
        if(c.State==0){
            if(c.Den!=null){
                double sx=c.DenX+1.8*Sin(t*.64+c.Phase),sy=c.DenY+1.3*Sin(t*.47+c.Phase);
                GlideCritter(c,dt,sx,sy,c.DenZ,2.6);
            }else{
                GlideCritter(c,dt,c.X+1.2*Sin(t*.62+c.Phase),c.Y+1.2*Sin(t*.45+c.Phase),c.Z,2.2);
            }
            if(t>=c.Until){c.State=1;PickOctopusGoal(c);c.Until=t+Rnd(8,14);}
        }else if(c.State==1){
            MoveCritter(c,dt,c.GoalX,c.GoalY,c.GoalZ,38,3.0);
            double gap=Math.Sqrt((c.X-c.GoalX)*(c.X-c.GoalX)+(c.Y-c.GoalY)*(c.Y-c.GoalY));
            if(gap<10 || t>=c.Until){
                if(c.Den!=null){
                    c.State=2;c.GoalX=c.DenX;c.GoalY=c.DenY;c.GoalZ=c.DenZ;c.Until=t+Rnd(8,15);
                }else{c.State=0;c.Until=t+Rnd(9,18);}
            }
        }else{
            MoveCritter(c,dt,c.GoalX,c.GoalY,c.GoalZ,43,3.6);
            double gap=Math.Sqrt((c.X-c.GoalX)*(c.X-c.GoalX)+(c.Y-c.GoalY)*(c.Y-c.GoalY));
            if(gap<8 || t>=c.Until){c.State=0;c.Until=t+Rnd(13,26);}
        }
    }

    // ---- Sea turtle -----------------------------------------------------
    void PickTurtleGoal(Critter c){
        int zone=(c.Zone+1+rand.Next(2))%3;
        c.Zone=zone;
        double[] lo={112,166,216},hi={156,220,270};
        double targetX=c.X<260?Rnd(286,432):Rnd(88,234);
        if(rand.Next(4)==0)targetX=Rnd(92,428);
        c.GoalX=targetX;c.GoalY=Rnd(lo[zone],hi[zone]);
        c.GoalZ=zone==0?Rnd(-30,-8):zone==1?Rnd(-8,12):Rnd(6,30);
        c.Until=t+Rnd(10,17);
    }
    void UpdateTurtle(Critter c,double dt){
        if(dt<=0)return;
        if(c.State==0){
            MoveCritter(c,dt,c.GoalX,c.GoalY,c.GoalZ,34,2.0);
            double gap=Math.Sqrt((c.X-c.GoalX)*(c.X-c.GoalX)+(c.Y-c.GoalY)*(c.Y-c.GoalY));
            if(gap<11 || t>=c.Until){c.State=1;c.Until=t+Rnd(3,7.5);}
        }else{
            double sx=c.X+1.6*Sin(t*.72+c.Phase),sy=c.Y+2.1*Sin(t*.5+c.Phase);
            GlideCritter(c,dt,sx,sy,c.GoalZ,2.0);
            if(t>=c.Until){c.State=0;PickTurtleGoal(c);}
        }
    }
    void UpdateCritters(double dt){
        if(!crittersStarted)return;
        for(int k=0;k<critters.Length;k++)if(g.InReef(k) && !critters[k].Ready)InitCritter(k);
        if(g.InReef(0))UpdateJelly(critters[0],dt);
        if(g.InReef(2))UpdateCrab(critters[2],dt);
        if(g.InReef(3))UpdateSeaHorse(critters[3],dt);
        if(g.InReef(4))UpdateOctopus(critters[4],dt);
        if(g.InReef(5))UpdateTurtle(critters[5],dt);
        if(g.InReef(6)){
            var c=critters[6];
            double x=100,y=244;
            foreach(var o in g.Ornaments){
                if(o.Stored || o.Kind<5 || o.Kind>9)continue;
                Rect box=ItemBox(o,g.ContentScale);
                x=Clamp(box.X+box.Width*.5,85,435);y=Clamp(box.Top-6,142,266);break;
            }
            GlideCritter(c,dt,x+7*Sin(t*.64),y+5*Cos(t*.91),8+15*Sin(t*.35),1.6);
            if(t>=c.Until && panel==0){
                if(t>2)cleanUntil=t+12;
                c.Until=t+32;
            }
        }
        if(g.InReef(7))GlideCritter(critters[7],dt,272+128*Sin(t*.13),103+6*Sin(t*.91),3+26*Cos(t*.24),1.3);
    }
}
