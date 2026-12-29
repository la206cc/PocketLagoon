using System;
using System.Collections.Generic;
using System.Windows;

public partial class Pool {
    // One activity profile per look. The values describe preferred water
    // layers and an activity budget; they are soft preferences, not cages.
    class FishProfile {
        public readonly double MinY,MaxY,HomeW,HomeH,Explore,Rest,Patrol,PlantLove,DepthMin,DepthMax,RestMin,RestMax;
        public FishProfile(double minY,double maxY,double homeW,double homeH,double explore,double rest,double patrol,
                double plantLove,double depthMin,double depthMax,double restMin,double restMax){
            MinY=minY;MaxY=maxY;HomeW=homeW;HomeH=homeH;Explore=explore;Rest=rest;Patrol=patrol;
            PlantLove=plantLove;DepthMin=depthMin;DepthMax=depthMax;RestMin=restMin;RestMax=restMax;
        }
    }
    static readonly FishProfile Schooler=new FishProfile(108,276,88,42,.20,.16,.34,.12,-48,42,1.5,4.2);
    static readonly FishProfile Clown=new FishProfile(168,282,72,34,.16,.18,.28,.48,-8,32,1.7,4.4);
    static readonly FishProfile Puffer=new FishProfile(152,284,62,30,.14,.30,.24,.12,-22,32,2.0,5.4);
    static readonly FishProfile Angelfish=new FishProfile(108,194,78,34,.22,.14,.36,.10,-30,30,1.4,3.8);
    static readonly FishProfile Betta=new FishProfile(106,236,68,34,.16,.22,.32,.68,-18,34,1.8,4.8);
    static readonly FishProfile WhaleShark=new FishProfile(110,268,112,52,.32,.08,.44,0,-38,30,1.2,3.0);
    static readonly FishProfile Lantern=new FishProfile(148,286,86,38,.24,.12,.36,.05,-38,20,1.6,4.4);
    static readonly FishProfile Manta=new FishProfile(214,278,122,24,.34,.06,.48,0,-8,34,1.0,2.8);
    static readonly FishProfile Koi=new FishProfile(164,282,96,42,.25,.14,.34,.24,-22,38,1.6,4.2);
    static readonly FishProfile MoonRabbit=new FishProfile(110,238,82,42,.22,.18,.32,.16,-42,40,1.6,4.4);
    static readonly FishProfile SakuraDragon=new FishProfile(114,254,92,44,.25,.14,.36,.34,-35,38,1.5,4.2);
    static readonly FishProfile StarWhale=new FishProfile(126,262,104,48,.28,.10,.42,0,-42,30,1.2,3.2);
    static readonly FishProfile MintLeaf=new FishProfile(138,266,88,42,.24,.16,.34,.52,-32,36,1.6,4.4);
    static readonly FishProfile SunPhoenix=new FishProfile(106,228,86,40,.24,.14,.36,.20,-36,26,1.4,3.8);
    static readonly FishProfile AuroraRay=new FishProfile(214,278,122,24,.34,.06,.48,0,-8,35,1.0,2.8);
    static readonly FishProfile[] fishProfiles={
        Schooler,Schooler,Schooler,Schooler,Schooler,Schooler,Schooler,Schooler,Schooler,Schooler,
        Clown,Puffer,Angelfish,Betta,WhaleShark,Lantern,Manta,Koi,
        MoonRabbit,SakuraDragon,StarWhale,MintLeaf,SunPhoenix,AuroraRay,
        Puffer,Manta,Koi,Manta,Manta,Clown,Angelfish,Lantern,
        MoonRabbit,Clown,Betta,Koi,Angelfish,SunPhoenix,SakuraDragon,Lantern,
        new FishProfile(98,150,70,19,.14,.28,.15,.2,-30,20,2,5),Manta,Puffer,
        new FishProfile(106,172,95,20,.16,.3,.28,.1,-20,24,2,4),Clown,Manta,Clown,Puffer,
        new FishProfile(188,241,78,22,.11,.26,.16,.62,-30,16,2,6),Koi,
        new FishProfile(105,166,80,22,.12,.32,.24,0,-12,22,3,6),Koi,Betta
    };
    static FishProfile ProfileOf(int look){
        return look>=0 && look<fishProfiles.Length?fishProfiles[look]:fishProfiles[0];
    }

    void PickFishBoutTarget(Swimmer s,int mode,FishProfile p){
        double minY=p.MinY,maxY=p.MaxY;
        if(mode==3){
            double px,py;
            if(rand.NextDouble()<p.PlantLove && PickPlantRest(s,p,out px,out py)){
                s.Tx=px;s.Ty=py;s.PlantStop=true;return;
            }
            // Rest near the current spot, choosing a slightly separated and
            // less crowded place instead of stopping on top of other fish.
            double rx=Clamp(s.X,76,444),ry=Clamp(s.Y,minY,maxY),bestRest=-1e9;
            for(int n=0;n<6;n++){
                double x=Clamp(s.X+Rnd(-48,48),76,444),y=Clamp(s.Y+Rnd(-24,24),minY,maxY);
                double score=HomeClearance(x,y,s)+rand.NextDouble()*9;
                score-=Math.Max(0,24-Distance(x,y,new Point(s.Tx,s.Ty)))*.42;
                if(score>bestRest){bestRest=score;rx=x;ry=y;}
            }
            s.Tx=rx;s.Ty=ry;return;
        }
        int trials=mode==2?12:8;
        double bx=Clamp(s.HomeX,76,444),by=Clamp(s.HomeY,minY,maxY),best=-1e9;
        for(int n=0;n<trials;n++){
            double x,y;
            if(mode==2){
                x=Rnd(76,444);y=Rnd(minY,maxY);
            }else{
                double angle=Rnd(0,Math.PI*2),reach=Math.Sqrt(rand.NextDouble())*Rnd(.34,1);
                double scale=mode==1?1.42:1;
                x=s.HomeX+Cos(angle)*reach*p.HomeW*scale;
                y=s.HomeY+Sin(angle)*reach*p.HomeH*scale;
            }
            x=Clamp(x,76,444);y=Clamp(y,minY,maxY);
            double travel=Distance(x,y,new Point(s.X,s.Y));
            if(mode==2 && n<trials-1 && travel<78)continue;
            if(n<trials-1 && mode!=2 && travel<12)continue;
            double score=HomeClearance(x,y,s);
            if(mode==0)score+=Math.Max(0,65-Math.Abs(travel-55))*.16;
            else if(mode==1)score+=Math.Min(120,travel)*.10;
            else score+=Math.Min(180,travel)*.15+Math.Min(220,Distance(x,y,new Point(s.HomeX,s.HomeY)))*.045;
            // Do not send a fish straight back to the target it just left.
            score-=Math.Max(0,36-Distance(x,y,new Point(s.Tx,s.Ty)))*.34;
            // Keep a gentle pull to its own preferred layer even on long trips.
            score-=Math.Abs(y-s.HomeY)*.018;
            if(score>best){best=score;bx=x;by=y;}
        }
        s.Tx=bx;s.Ty=by;
    }

    bool PickPlantRest(Swimmer s,FishProfile p,out double bx,out double by){
        bx=s.X;by=s.Y;
        var spots=new List<Spot>();
        CollectPlantSpots(spots,108,280);
        if(spots.Count==0)return false;
        double best=-1e9;Spot pick=null;
        foreach(var spot in spots){
            if(spot.Y<p.MinY+4 || spot.Y>p.MaxY-4)continue;
            double fromHome=Distance(spot.X,spot.Y,new Point(s.HomeX,s.HomeY));
            double fromFish=Distance(spot.X,spot.Y,new Point(s.X,s.Y));
            double score=HomeClearance(spot.X,spot.Y,s)+rand.NextDouble()*13;
            score-=fromHome*.025;
            score+=Math.Min(90,fromFish)*.025;
            if(score>best){best=score;pick=spot;}
        }
        if(pick==null)return false;
        bx=Clamp(pick.X,80,440);by=Clamp(pick.Y,p.MinY+2,p.MaxY-2);
        return true;
    }

    void ChooseFishBout(Swimmer s){
        var p=ProfileOf(s.F.Look);
        int previous=s.Bout;
        s.LastBout=previous;s.PlantStop=false;s.RestAfter=0;
        double explore=p.Explore;
        if(school.Count<3)explore+=.12;
        double since=s.LastExplore==0?999:t-s.LastExplore;
        if(since>52)explore+=.16;
        else if(since<13)explore*=.45;
        if(previous==2)explore*=.45;
        double rest=p.Rest*(previous==3?.20:1);
        double roll=rand.NextDouble();
        int mode;
        if(roll<rest)mode=3;
        else if(roll<rest+explore)mode=2;
        else mode=rand.NextDouble()<p.Patrol?1:0;
        s.Bout=mode;
        if(mode==2)s.LastExplore=t;
        if(mode==3)s.RestAfter=Rnd(p.RestMin,p.RestMax);
        else s.Drive=mode==2?Rnd(.95,1.22):Rnd(.70,1.25);
        PickFishBoutTarget(s,mode,p);
        double travel=Distance(s.X,s.Y,new Point(s.Tx,s.Ty));
        double speed=38*Tempo(s.F.Look)*Math.Max(.68,s.Drive)*1.15;
        double timeout;
        if(mode==3)timeout=Clamp(travel/34,1.5,5.5)+Rnd(.8,1.9);
        else timeout=Clamp(travel/speed,2.4,11.5)+Rnd(1.1,2.9);
        if(mode==3 && s.PlantStop)timeout=Math.Max(timeout,Clamp(travel/40,2.2,7.5)+Rnd(1.2,2.3));
        s.Until=t+timeout;
        s.DepthGoal=Rnd(p.DepthMin,p.DepthMax);
        if(mode!=3){
            if(rand.Next(13)==0){
                s.Drive=Rnd(1.65,2.05);s.Until=t+Rnd(.6,1.2);Burst(s.X,s.Y,1,3);
            }
            if(rand.Next(8)==0){s.Dance=t+1.1;Burst(s.X,s.Y-12,1,2);}
        }
    }
}
