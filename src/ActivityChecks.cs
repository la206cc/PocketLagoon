using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

public partial class Pool {
    static void CheckActivities(){
        CheckSubstrateAndCrab();
        CheckCreatureHabits();
        CheckFishActivities();
    }

    static void CheckSubstrateAndCrab(){
        var g=TestPair();g.Guide=4;g.Pearls=1000;g.BonusAt=g.Clock+1000000;
        g.Residents=63;g.OwnedResidents=63;
        var sand=new Ornament{Kind=25,Size=1};
        Assert(g.PlaceDecor(sand),"activity sand purchase");
        var p=new Pool(null,g,"");
        double flat=p.SandSurfaceY(sand,260);
        Assert(Math.Abs(p.CrabStandY(260)-(flat-9.5))<.01,"crab stands on the sand surface");
        Assert(p.BareBottomY()-p.CrabStandY(260)>30,"thick sand lifts the crab");
        double flatSpeed=p.CrabSpeedScale();
        sand.Stored=true;double bareSpeed=p.CrabSpeedScale();sand.Stored=false;
        sand.Angle=12;g.RefitDecor();
        Assert(p.SandSlope(sand)>.18 && p.SandSurfaceY(sand,400)>p.SandSurfaceY(sand,130)+25,"sloped bed surface");
        Assert(p.CrabSpeedScale()<flatSpeed && flatSpeed<bareSpeed,"sand and slope slow the crab");
        sand.Angle=0;g.RefitDecor();p.SettleReef();

        double minX=999,maxX=-999,minY=999,maxY=-999;
        for(int i=0;i<2500;i++){
            p.Tick(.06,false);
            var c=p.ReefPosition(2);
            double on=p.CrabStandY(p.critters[2].X);
            Assert(Math.Abs(p.critters[2].Y-on)<4,"crab follows flat sand");
            minX=Math.Min(minX,c.X);maxX=Math.Max(maxX,c.X);
            minY=Math.Min(minY,c.Y);maxY=Math.Max(maxY,c.Y);
        }
        Assert(maxX-minX>100 && maxY-minY<5,"crab patrols horizontally on flat sand");
        Assert(maxY<p.BareBottomY()-35,"flat thick sand range is above bare glass");
        g.Clean=true;p.Shot("activity-sand");

        sand.Angle=10;g.RefitDecor();p.SettleReef();
        double slopedMin=999,slopedMax=-999,slopedXMin=999,slopedXMax=-999;
        for(int i=0;i<1800;i++){
            p.Tick(.06,false);
            var c=p.ReefPosition(2);
            slopedMin=Math.Min(slopedMin,c.Y);slopedMax=Math.Max(slopedMax,c.Y);
            slopedXMin=Math.Min(slopedXMin,c.X);slopedXMax=Math.Max(slopedXMax,c.X);
        }
        Assert(slopedMax-slopedMin>12 && slopedXMax-slopedXMin>70,"crab climbs and descends the sloped bed");
        p.Shot("activity-slope");

        g.Ornaments.Remove(sand);p.SettleReef();
        double bareMin=999,bareMax=-999,bareXMin=999,bareXMax=-999;
        for(int i=0;i<1600;i++){
            p.Tick(.06,false);
            var c=p.ReefPosition(2);
            bareMin=Math.Min(bareMin,c.Y);bareMax=Math.Max(bareMax,c.Y);
            bareXMin=Math.Min(bareXMin,c.X);bareXMax=Math.Max(bareXMax,c.X);
        }
        Assert(bareMin>p.BareBottomY()-3 && bareMax<p.BareBottomY()+2,"without sand the crab walks at the tank bottom");
        Assert(bareXMax-bareXMin>90,"bare-bottom crab keeps patrolling");
        g.Clean=false;p.Shot("activity-bare");
        File.WriteAllText(Path.GetFullPath("check/substrate.txt"),
            "flat x="+(maxX-minX).ToString("F1")+" sloped y="+(slopedMax-slopedMin).ToString("F1")+
            " bare y="+(bareMax-bareMin).ToString("F2")+" bare x="+(bareXMax-bareXMin).ToString("F1"));
    }

    static void CheckCreatureHabits(){
        var g=TestPair();g.Guide=4;g.Pearls=1000;g.BonusAt=g.Clock+1000000;
        g.Residents=63;g.OwnedResidents=63;
        var sand=new Ornament{Kind=25,Size=1};Assert(g.PlaceDecor(sand),"habit sand");
        var plants=new List<Ornament>{
            new Ornament{Kind=0,X=96,Y=250,Size=1},
            new Ornament{Kind=2,X=166,Y=226,Size=1},
            new Ornament{Kind=3,X=354,Y=236,Size=1},
            new Ornament{Kind=41,X=430,Y=236,Size=1},
            new Ornament{Kind=44,X=262,Y=246,Size=1}
        };
        foreach(var plant in plants)Assert(g.PlaceDecor(plant),"habit plant");
        Assert(g.PlaceDecor(new Ornament{Kind=12,X=300,Y=270,Size=1}),"octopus den rock");
        var p=new Pool(null,g,"");g.Clean=true;
        var perches=new HashSet<Ornament>();
        double[] minX=new double[6],maxX=new double[6],minY=new double[6],maxY=new double[6];
        for(int k=0;k<6;k++){minX[k]=minY[k]=999;maxX[k]=maxY[k]=-999;}
        int steps=0,seaAttached=0,octDen=0,octOut=0,turtleTop=0,turtleBottom=0;
        bool habitatShot=false;
        int[,] zones=new int[6,12];
        for(int i=0;i<10000;i++){
            p.Tick(.06,false);steps++;
            for(int k=0;k<6;k++){
                Point q=p.ReefPosition(k);
                Assert(Geo(tanks[g.Tank]).FillContains(q),"habit inside tank "+k);
                minX[k]=Math.Min(minX[k],q.X);maxX[k]=Math.Max(maxX[k],q.X);
                minY[k]=Math.Min(minY[k],q.Y);maxY[k]=Math.Max(maxY[k],q.Y);
                if(q.X<40 || q.X>490 || q.Y<70 || q.Y>330)
                    throw new Exception("activity point out of range "+k+"="+q+" raw="+p.critters[k].Y+
                        " goal="+p.critters[k].GoalY+" den="+p.critters[k].DenY+" state="+p.critters[k].State);
                zones[k,(int)Clamp((q.X-70)/127.0,0,3)+Math.Max(0,Math.Min(2,(int)((q.Y-105)/62)))*4]++;
            }
            var sea=p.critters[3];
            if(sea.State==2 && sea.Perch!=null){seaAttached++;perches.Add(sea.Perch);}
            if(!habitatShot && i>900 && sea.State==2){p.Shot("activity-reef");habitatShot=true;}
            var oct=p.critters[4];
            if(oct.Den!=null && oct.State==0)octDen++;
            if(oct.Den!=null && oct.State==1)octOut++;
            var turtle=p.critters[5];
            if(turtle.State==1){
                if(turtle.Y<160)turtleTop++;
                if(turtle.Y>212)turtleBottom++;
            }
        }
        double seaRatio=seaAttached/(double)steps;
        string report="sea attached="+seaRatio.ToString("F2")+" perches="+perches.Count+
            " jelly x="+(maxX[0]-minX[0]).ToString("F0")+" y="+(maxY[0]-minY[0]).ToString("F0")+
            " crab x="+(maxX[2]-minX[2]).ToString("F0")+
            " octopus den/out="+octDen+"/"+octOut+" x="+(maxX[4]-minX[4]).ToString("F0")+
            " turtle x="+(maxX[5]-minX[5]).ToString("F0")+" top/bottom rest="+turtleTop+"/"+turtleBottom;
        File.WriteAllText(Path.GetFullPath("check/activities.txt"),report);
        Assert(seaRatio>.50,"seahorse often rests on plants: "+report);
        Assert(perches.Count>=2,"seahorse changes plants: "+report);
        Assert(maxX[0]-minX[0]>220 && maxY[0]-minY[0]>85,"jellyfish crosses the tank: "+report);
        Assert(zones[0,0]+zones[0,4]+zones[0,8]>0 && zones[0,2]+zones[0,6]+zones[0,10]>0 &&
            zones[0,8]+zones[0,9]+zones[0,10]+zones[0,11]>0 && zones[0,0]+zones[0,1]+zones[0,2]+zones[0,3]>0,
            "jellyfish uses left/right and shallow/deep water: "+report);
        Assert(maxX[2]-minX[2]>100,"crab long sandy walk: "+report);
        Assert(octDen>steps/10 && octOut>steps/20,"octopus guards its den and makes excursions: "+report);
        Assert(maxX[4]-minX[4]>150,"octopus explores beyond its den: "+report);
        Assert(maxX[5]-minX[5]>200 && turtleTop>steps/50 && turtleBottom>steps/30,"turtle roams and rests at both layers: "+report);
        Point anchored=p.ReefPosition(1);
        for(int i=0;i<300;i++)p.Tick(.06,false);
        Assert((p.ReefPosition(1)-anchored).Length<.01,"scallop stays anchored");

        foreach(var plant in plants)plant.Stored=true;
        p.SettleReef();
        Assert(p.critters[3].Perch==null && p.critters[3].State!=2,"seahorse lets go when plants are put away");
        for(int i=0;i<400;i++)p.Tick(.06,false);
        Assert(p.critters[3].State!=2,"no phantom plant to hold after removal");

        var bare=TestPair();bare.Guide=4;bare.BonusAt=bare.Clock+1000000;
        bare.Residents=1<<3;bare.OwnedResidents=1<<3;
        var bp=new Pool(null,bare,"");
        double sx0=999,sx1=-999,sy0=999,sy1=-999;
        for(int i=0;i<8000;i++){
            bp.Tick(.06,false);
            var q=bp.ReefPosition(3);
            sx0=Math.Min(sx0,q.X);sx1=Math.Max(sx1,q.X);sy0=Math.Min(sy0,q.Y);sy1=Math.Max(sy1,q.Y);
            Assert(bp.critters[3].State!=2,"no plants means no attachment");
        }
        Assert(sx1-sx0>140 && sy1-sy0>65,"plantless seahorse still roams widely");
        File.AppendAllText(Path.GetFullPath("check/activities.txt"),
            "\nplantless seahorse x="+(sx1-sx0).ToString("F0")+" y="+(sy1-sy0).ToString("F0"));
    }

    static void CheckFishActivities(){
        var g=TestPair();g.Level=4;g.Pearls=1000;g.Guide=4;GrowTestSchool(g,MatureSchoolSeconds);
        g.BonusAt=g.Clock+1000000;
        foreach(var plant in new[]{
            new Ornament{Kind=0,X=92,Y=250,Size=1},
            new Ornament{Kind=2,X=174,Y=228,Size=1},
            new Ornament{Kind=3,X=356,Y=236,Size=1},
            new Ornament{Kind=41,X=432,Y=238,Size=1}
        })Assert(g.PlaceDecor(plant),"fish plant");
        var p=new Pool(null,g,"");g.Clean=true;
        bool plantRest=false;int restSamples=0,exploreSamples=0;
        bool plantShot=false;
        int[] explored=new int[p.school.Count];
        for(int i=0;i<3000;i++){
            p.Tick(.06,false);
            for(int n=0;n<p.school.Count;n++){
                var s=p.school[n];
                if(s.RestUntil>p.t && s.PlantStop){plantRest=true;restSamples++;}
                if(!plantShot && s.RestUntil>p.t && s.PlantStop){p.Shot("activity-fish-rest");plantShot=true;}
                if(s.Bout==2)exploreSamples++;
                if(s.Bout==2 && s.LastExplore>0)explored[n]=1;
            }
        }
        Assert(plantRest,"some fish rest beside real plants");
        Assert(explored.Sum()>=2,"multiple fish make distant excursions");
        // Every look can choose targets only inside its own water layer.
        var probe=p.school[0];int saved=probe.F.Costume;
        for(int look=0;look<Garden.Styles.Length;look++){
            probe.F.Costume=look;
            var profile=ProfileOf(look);
            for(int n=0;n<80;n++){
                probe.X=p.Rnd(90,430);probe.Y=p.Rnd(profile.MinY,profile.MaxY);
                probe.HomeY=Clamp(probe.HomeY,profile.MinY,profile.MaxY);
                p.ChooseFishBout(probe);
                Assert(probe.Bout>=0 && probe.Bout<=3 && probe.RestAfter>=0,"fish bout state "+look);
                Assert(probe.Tx>=75 && probe.Tx<=445 && probe.Ty>=profile.MinY-1 && probe.Ty<=profile.MaxY+1,
                    "fish target layer "+Garden.Styles[look]);
            }
        }
        probe.F.Costume=saved;
        File.AppendAllText(Path.GetFullPath("check/activities.txt"),
            "\nfish plant-rest samples="+restSamples+" explore samples="+exploreSamples+
            " fish-exploring="+explored.Sum());
    }
}
