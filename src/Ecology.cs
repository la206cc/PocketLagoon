using System;
using System.Collections.Generic;
using System.Linq;

public enum Feeling { Calm, Cheerful, Low, Hungry, Lonely, Neglected }

public class LagoonEvent {
    public int Kind, Reward, Generation;
    public string ParentA,ParentB;
    public string Name;
    public double At;
    public bool Departure, Automatic, Read;
}

public partial class Garden {
    public const int PearlInterval=300, BubbleReward=1, BirthReward=3, TravelReward=1, WishReward=6;
    public const int PearlLimit=99999, NewsLimit=40;
    public const double CheerTime=900, LowAfter=5400, HungryAfter=7200, LonelyAfter=10800;
    public const double ResidenceLimit=72*3600, DepartureGap=8*3600;
    const double TimeTolerance=1e-7;
    public double NextDeparture;
    public List<LagoonEvent> News=new List<LagoonEvent>();
    public bool HasNews {get{return News.Exists(n=>!n.Read);}}
    [System.Xml.Serialization.XmlIgnore] public int LastWishPearls;

    public int Credit(int amount){
        int earned=Math.Min(Math.Max(0,amount),Math.Max(0,PearlLimit-Pearls));
        Pearls+=earned;
        return earned;
    }

    void RestoreEcology(){
        bool old=FamilyVersion<3;
        if(old)Stash*=PearlInterval/45.0;
        if(!(Stash>=0 && Stash<PearlInterval))Stash=0;
        Pearls=Math.Max(0,Math.Min(PearlLimit,Pearls));
        if(!(NextDeparture>=0 && NextDeparture<=Clock+DepartureGap))NextDeparture=0;
        foreach(var f in Fish){
            if(old || !(f.LastMeal>=0 && f.LastMeal<=Clock))f.LastMeal=Clock;
            if(old || !(f.LastContact>=0 && f.LastContact<=Clock))f.LastContact=Clock;
            if(old || !(f.CheerUntil>=0 && f.CheerUntil<=Clock+CheerTime))f.CheerUntil=0;
            if(old || !f.Adult || !(f.AdultSeconds>=0 && f.AdultSeconds<=ResidenceLimit))f.AdultSeconds=0;
        }
        if(News==null)News=new List<LagoonEvent>();
        News.RemoveAll(n=>n==null || n.Kind<0 || n.Kind>=Styles.Length || !(n.At>=0 && n.At<=Clock));
        if(News.Count>NewsLimit)News.RemoveRange(NewsLimit,News.Count-NewsLimit);
        FamilyVersion=CurrentFamilyVersion;
    }

    void Record(Pet fish,bool departure,bool automatic){
        int reward=Credit(departure?TravelReward:BirthReward);
        News.Insert(0,new LagoonEvent{Generation=fish.Generation,ParentA=fish.ParentA,ParentB=fish.ParentB,Kind=fish.Kind,Name=fish.Name,At=Clock,Reward=reward,Departure=departure,Automatic=automatic});
        if(News.Count>NewsLimit)News.RemoveAt(NewsLimit);
    }
    void Depart(Pet fish,bool automatic){
        Mail.Insert(0,new Letter{Name=fish.Name,Kind=fish.Look,Place=Sent%6,Due=Clock+600});
        if(fish.Id==ParentOne || fish.Id==ParentTwo)ClearParents();
        Fish.Remove(fish);Sent++;
        if(automatic)NextDeparture=Clock+DepartureGap;
        Record(fish,true,automatic);
    }

    public Feeling MoodOf(Pet f){
        double hunger=Clock-f.LastMeal+TimeTolerance,alone=Clock-f.LastContact+TimeTolerance;
        if(hunger>=HungryAfter)return alone>=LonelyAfter?Feeling.Neglected:Feeling.Hungry;
        if(alone>=LonelyAfter)return Feeling.Lonely;
        if(Math.Max(hunger,alone)>=LowAfter)return Feeling.Low;
        return Clock+TimeTolerance<f.CheerUntil?Feeling.Cheerful:Feeling.Calm;
    }
    static readonly string[] MoodNames={"自在","开心","失落","饿了","孤单","又饿又孤单"};
    public string MoodName(Pet f){return MoodNames[(int)MoodOf(f)];}
    void Comfort(Pet f){f.LastContact=Clock;f.CheerUntil=Clock+CheerTime;}
    public void PlayTogether(){foreach(var f in Fish)Comfort(f);}
    public int EnvironmentMask {
        get{
            int mask=Floats.Count>0?8:0;
            foreach(var o in Ornaments){
                if(o.Stored)continue;
                if(o.Floor)mask|=1;
                else if(o.Kind<10 || o.Kind==27 || o.Kind==28 || o.Kind==29 ||
                        o.Kind==31 || o.Kind==32 || o.Kind==34 || o.Kind==38 ||
                        (o.Kind>=41 && o.Kind<=44))mask|=2;
                else mask|=4;
                if(mask==15)break;
            }
            return mask;
        }
    }
    public int EnvironmentScore {
        get{int m=EnvironmentMask;return (m&1)+((m>>1)&1)+((m>>2)&1)+(m>>3);}
    }
    double Affinity(Pet f){
        var mood=MoodOf(f);
        return mood==Feeling.Cheerful?.1:mood==Feeling.Low?-.2:mood==Feeling.Calm?0:-1;
    }
    public double PairRate(Pet first,Pet second){
        if(first==null || second==null || first==second || Full)return 0;
        int score=EnvironmentScore;
        double a=Affinity(first),b=Affinity(second);
        if(score<Level || a<=-1 || b<=-1)return 0;
        return 1+.1*score+a+b;
    }
    // A ready pair outranks an unhappy pair, which outranks a future pair.
    // Prefer mixed original species among equally ready pairs. Ignore costumes.
    public void Candidates(out Pet first,out Pet second){
        first=second=null;
        if(ChosenParents(out first,out second))return;
        int bestGen=0;
        double bestWait=double.MaxValue,bestLove=-1;
        int bestRank=3;
        for(int i=0;i<Fish.Count;i++)for(int j=i+1;j<Fish.Count;j++){
            Pet a=Fish[i],b=Fish[j];
            double wait=Math.Max(a.Remaining,b.Remaining);
            int rank=wait>0?2:Affinity(a)<=-1 || Affinity(b)<=-1?1:0;
            double love=a.Love+b.Love;
            if(a.Remaining>b.Remaining || (a.Remaining==b.Remaining &&
                (a.Love<b.Love || (a.Love==b.Love && a.Id<b.Id)))){var swap=a;a=b;b=swap;}
            if(rank>bestRank)continue;
            if(rank==bestRank){
                if(wait>bestWait)continue;
                if(wait==bestWait){
                    bool mixed=a.Kind!=b.Kind,lastMixed=first.Kind!=second.Kind;
                    if(!mixed && lastMixed)continue;
                    if(mixed==lastMixed){
                        int gen=ChildGeneration(a,b);
                        if(gen<bestGen)continue;
                        if(gen==bestGen && love<bestLove)continue;
                        if(gen==bestGen && love==bestLove && (a.Id<first.Id || (a.Id==first.Id && b.Id<=second.Id)))continue;
                    }
                }
            }
            first=a;second=b;bestGen=ChildGeneration(a,b);bestRank=rank;bestWait=wait;bestLove=love;
        }
        if(first==null && Fish.Count>0)first=Fish[0];
    }

    public void Advance(double seconds){Simulate(seconds,true);}
    public void Care(double seconds){Simulate(seconds,false);}

    double Until(double at,double dt){
        double left=at-Clock;
        return left>TimeTolerance?Math.Min(left,dt):dt;
    }
    void AdvanceClock(double dt){
        Clock+=dt;Stash+=dt;
        int coins=(int)((Stash+TimeTolerance)/PearlInterval);
        Stash=Math.Max(0,Stash-PearlInterval*coins);
        Credit(coins);
    }
    void Hatch(Pet first,Pet second){
        Pair=0;
        int kind=BabyKind(first,second);
        ClearParents();
        var child=Add(kind,ChildGeneration(first,second),0);
        child.ParentA=first.Name;child.ParentB=second.Name;
        RememberBirth(child,first,second);
        first.Children++;second.Children++;
        Record(child,false,false);
    }
    // Sweep exact boundaries, including offline. Care boosts never age an adult,
    // generate passive pearls, expire a mood or trigger a scheduled departure.
    void Simulate(double seconds,bool real){
        if(!(seconds>0) || double.IsInfinity(seconds))return;
        while(seconds>0){
            double dt=seconds;
            Pet oldest=null,first=null,second=null;
            int adults=0;
            foreach(var f in Fish){
                if(f.Adult){
                    adults++;
                    if(oldest==null || f.AdultSeconds>oldest.AdultSeconds)oldest=f;
                }else dt=Math.Min(dt,f.Remaining);
                if(!real || Full)continue;
                dt=Until(f.CheerUntil,dt);
                dt=Until(f.LastMeal+LowAfter,dt);
                dt=Until(f.LastContact+LowAfter,dt);
                dt=Until(f.LastMeal+HungryAfter,dt);
                dt=Until(f.LastContact+LonelyAfter,dt);
            }
            double departure=double.PositiveInfinity;
            if(real && adults>2){
                departure=Math.Max(NextDeparture-Clock,ResidenceLimit-oldest.AdultSeconds);
                if(departure<=TimeTolerance){Depart(oldest,true);continue;}
                dt=Math.Min(dt,departure);
            }
            double rate=0;
            if(!Full && adults>=2){
                Candidates(out first,out second);
                if(second!=null && second.Adult)rate=PairRate(first,second);
                if(rate>0)dt=Math.Min(dt,Math.Max(0,PairTime-Pair)/rate);
            }
            foreach(var f in Fish){
                if(!f.Adult)f.Growth=f.Remaining<=dt+TimeTolerance?1:f.Growth+dt/GrowTime(f);
                else if(real)f.AdultSeconds=Math.Min(ResidenceLimit,f.AdultSeconds+dt);
            }
            if(real)AdvanceClock(dt);
            seconds-=dt;
            Pair+=dt*rate;
            if(rate>0 && Pair+TimeTolerance>=PairTime)Hatch(first,second);
            if(departure<=dt+TimeTolerance)Depart(oldest,true);
        }
    }
}
