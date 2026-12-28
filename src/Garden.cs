using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

public class Pet {
    public int Id, Kind, Generation;
    public int Costume=-1;
    public int Look {get{return Costume<0?Kind:Costume;}}
    public string Name;
    // Birth-time snapshots survive renaming and departure. Never infer kinship by name.
    public string ParentA, ParentB;
    public int Children;
    public double Growth, Love, LastMeal, LastContact, CheerUntil, AdultSeconds;
    public bool Adult { get {return Growth>=1;} }
    public double Remaining { get {return Math.Max(0,1-Growth)*Garden.GrowTime(this);} }
}
public class Letter {
    public int Kind, Place;
    public string Name;
    public double Due;
    public bool Read;
}
public partial class Garden {
    public int FamilyVersion;
    public List<Letter> Mail=new List<Letter>();
    public bool UnreadLetter(Letter m){return !m.Read && m.Due<=Clock;}
    public int FirstUnreadLetter {get{return Mail.FindIndex(UnreadLetter);}}
    public bool HasMail {get{return FirstUnreadLetter>=0;}}
    public bool BookBadge {get{return HasNews || NewRares!=0;}}
    public bool HasNotifications {get{return BookBadge || HasMail;}}
    public static readonly int[] Caps={3,5,8,12,16}, Prices={16,50,120,220};
    // 3.22: care is deliberately slower. Feeding and petting are mostly about
    // growth, affection and the moment; only the first few each day pay pearls.
    public const double FeedCooldown=40, FeedCare=8, PlayCooldown=40, PlayCare=3;
    public const int FeedPearl=2, DailyFeedPearls=3, PlayPearl=1, DailyPlayPearls=5, DailyGamePrizes=3;
    public const double VisitorChance=.02;
    public const int VisitorPity=24;
    public static readonly string[] Homes={"贝壳小屋","薄荷浅湾","珊瑚花园","星砂海岸","月光环礁"};
    public static readonly string[] Styles={"蜜橘","海盐","莓果","柠檬","青提","香芋","锦鲤","桃桃","星夜","奶糖","小丑鱼","刺河豚","神仙鱼","半月斗鱼","小鲸鲨","灯笼鱼","蝠鲼","蝶尾金鱼",
        "月兔鱼","樱花龙","星灯鲸","薄荷叶龙","日冕凤尾","极光鳐"};
    static readonly int[] Order={0,1,10,2,11,3,12,4,13,5,14,6,15,7,16,8,17,9};
    public static readonly int[] Need={0,0,3,6,10,15,21,28,36,45,0,1,4,8,13,19,26,34};
    public int Tank, Habitat, Stars, Games, Today, Marks;
    // 0 = the first-run guide is still active; 4 = finished or skipped.
    public int Guide, GuideVersion, GuideTasks;
    public const int GuideFed=1, GuidePetted=2, GuidePlayed=4, GuideDesktop=8;
    public const int GuideCore=GuideFed|GuidePetted|GuidePlayed;
    public const int GuideAll=GuideCore|GuideDesktop;
    public int[] Best=new int[4];
    public bool IgnorePointer;
    public bool Locked, Clean;
    public int Desktop;
    public const int Common=18;
    public static readonly int[] Favorite={0,1,2,3,4,2};
    public int BirthMisses,ShellMisses,NewRares;
    public int FeedPearlsToday,PlayPearlsToday,GamePrizesToday;
    [XmlIgnore] public int LastFeedPearls,LastPlayPearls;
    public int SurpriseSeed=Guid.NewGuid().GetHashCode();
    public bool Available(int i){return (Seen&(1<<i))!=0 || (i<Common && Stars>=Need[i]);}
    public int RareCount {get{return Enumerable.Range(Common,Styles.Length-Common).Count(Available);}}
    // Save the sequence and both counters so closing the window doesn't reset a streak.
    double Roll(){
        SurpriseSeed=unchecked(SurpriseSeed*1664525+1013904223);
        return (uint)SurpriseSeed/4294967296.0;
    }
    int DrawRare(){
        bool missing=RareCount<Styles.Length-Common;
        int total=0,chosen=Common;
        for(int i=Common;i<Styles.Length;i++){
            if(missing && Available(i))continue;
            int weight=Favorite[i-Common]==Habitat?3:1;
            total+=weight;
            if(Roll()*total<weight)chosen=i;
        }
        return chosen;
    }
    public int BirthLimit { get { return RareCount==0?4:7; } }
    int BabyKind(Pet first,Pet second){
        if(first.Kind!=second.Kind && (++BirthMisses>=BirthLimit || Roll()<.12+.025*(BirthMisses-1))){
            BirthMisses=0;return DrawRare();
        }
        foreach(int species in Order)if((Seen&(1<<species))==0)return species;
        return (first.Kind*3+second.Kind+Born*7)%Common;
    }
    public int PearlVisitor(){
        if(++ShellMisses<VisitorPity && Roll()>=VisitorChance)return -1;
        ShellMisses=0;
        var known=Enumerable.Range(0,Common).Where(Available).ToArray();
        return known[(int)(Roll()*known.Length)];
    }
    public void Day(){
        int date=(int)(DateTime.Today.Ticks/TimeSpan.TicksPerDay);
        if(Today!=date){Today=date;Marks=0;FeedPearlsToday=PlayPearlsToday=GamePrizesToday=0;}
    }
    public bool Wish(int bit){
        Day();
        if((Marks&bit)!=0)return false;
        Marks|=bit;
        if(Marks==7){Stars+=3;LastWishPearls=Credit(WishReward);return true;}
        return false;
    }
    static readonly string[] Names={"橘子","泡泡","莓莓","布丁","小芽","芋圆","锦锦","桃酥","星星","奶盖","可可","小满","糯米","团子","豆包","圆圆","啵啵","阿福","卷卷","小葵"};
    public List<Pet> Fish=new List<Pet>();
    public int Level, Pearls=6, Born, Sent, Seen;
    public double Clock, Pair, Stash, FeedAt, PlayAt, BonusAt=32;
    public bool RandomPearl,CloseToTray;
    public double PearlX,PearlY;
    public bool PearlPlaced;
    public void SchedulePearl(){
        PearlPlaced=false;
        BonusAt=Clock+180+420*Roll();
        RandomPearl=true;
    }
    public bool Pinned=true, Mini;
    public double Left=-1e6, Top;
    public long Saved;
    public int Capacity { get { return Caps[Level]; } }
    // The largest tank holds more fish and decorations in the same 520x366
    // playfield. Shrink everything inside it to 70% of its normal drawn size.
    public const double MaxTankContentScale=.70;
    public double ContentScale { get { return Level==Caps.Length-1?MaxTankContentScale:1; } }
    public bool Full { get {return Fish.Count>=Capacity;} }
    public int Adults { get {return Fish.Count(x=>x.Adult);} }
    // Preserve the growth/breeding split of the old 465 + 75 second opening.
    // Only these durations scale. Clock, cooldowns, rewards and mail use real seconds.
    const double LifeTimeScale=3600.0/540;
    const int CurrentFamilyVersion=3;
    public double PairTime {get {return LifeTimeScale*(Born==2?75:Math.Min(900,180+(Born-3)*35.0));} }
    public static double GrowTime(Pet p){return LifeTimeScale*(p.Id<=2?750:2100+Math.Min(p.Generation,5)*300);}
    public static Garden Start(){
        var g=new Garden{MarketStart=true,ToyShelf=true,SandLayer=true,Guide=0,GuideVersion=2,FamilyVersion=CurrentFamilyVersion};g.SchedulePearl();
        return g;
    }
    public bool MarketStart;
    public double PurchaseGrowth { get { return Born==0?.42:.38; } }
    public static readonly int[] FishPrices={2,2,4,5,6,8,10,12,14,16,3,4,6,8,10,12,14,16};
    public bool BuyFish(int kind){
        if(kind<0 || kind>=Common || !Available(kind) || Full || Pearls<FishPrices[kind])return false;
        Pearls-=FishPrices[kind];
        Add(kind,1,PurchaseGrowth);
        return true;
    }
    Pet Add(int kind,int gen,double growth) {
        string name=Names[Born%Names.Length];
        if(Fish.Any(p=>p.Name==name)) name+=(Born+1).ToString();
        var fish=new Pet{Id=++Born,Kind=kind,Generation=gen,Name=name,Growth=growth,LastMeal=Clock,LastContact=Clock};
        Fish.Add(fish);
        if(kind>=Common && !Available(kind))NewRares|=1<<kind;
        Seen|=1<<kind;
        return fish;
    }
    public bool Feed(){
        Day();
        LastFeedPearls=0;
        if(Fish.Count==0 || Clock<FeedAt)return false;
        if(Guide==0)GuideTasks|=GuideFed;
        FeedAt=Clock+FeedCooldown;
        if(FeedPearlsToday<DailyFeedPearls){FeedPearlsToday++;LastFeedPearls=Credit(FeedPearl);}
        foreach(var f in Fish){f.Love+=1;f.LastMeal=Clock;f.CheerUntil=Clock+CheerTime;}
        Care(FeedCare);
        return true;
    }
    public bool Play(Pet target=null){return TryPlay(target,1);}
    bool TryPlay(Pet target,int love){
        Day();
        LastPlayPearls=0;
        if(Fish.Count==0 || Clock<PlayAt || (target!=null && !Fish.Contains(target)))return false;
        PlayAt=Clock+PlayCooldown;
        if(PlayPearlsToday<DailyPlayPearls){PlayPearlsToday++;LastPlayPearls=Credit(PlayPearl);}
        // Credit all affection before a boost can trigger parent selection.
        if(target!=null){target.Love+=love;Comfort(target);}
        Care(PlayCare);return true;
    }
    public bool PetFish(Pet f) {
        if(f==null || !Fish.Contains(f))return false;
        if(Guide==0)GuideTasks|=GuidePetted;
        f.Love+=1;Comfort(f);
        return TryPlay(f,2);
    }
    public bool CanUpgrade { get {return Level<Prices.Length && Full && Pearls>=Prices[Level];} }
    public bool Upgrade(){
        if(!CanUpgrade)return false;
        Pearls-=Prices[Level++];
        RefitDecor();
        return true;
    }
    public bool CanSend(Pet p){return p!=null && Fish.Contains(p) && p.Adult && Adults>2;}
    public bool Send(Pet p){
        if(!CanSend(p))return false;
        Depart(p,false);return true;
    }
    public string Next(){
        if(Fish.Count==0)return "去水族小铺挑选第一条小鱼";
        if(Fish.Count==1)return "再养一条鱼，跨种繁育有机会出隐藏款";
        if(Full) {
            if(Level==Prices.Length)return Adults>2?"满缸暂停繁育 · 可从档案送成鱼旅行":"满缸暂停繁育 · 有 3 条成鱼后可送行";
            if(CanUpgrade)return "小家住满啦 · 去「装饰 → 鱼缸」搬家扩容";
            return "小家住满啦  ·  再攒 "+(Prices[Level]-Pearls)+" 颗珍珠就能搬家";
        }
        Pet first,second;
        Candidates(out first,out second);
        if(second==null)return "缺少伙伴 · 去小铺再挑一条鱼";
        if(EnvironmentScore<Level)return "环境不足 · 去装饰里增加布置种类";
        if(!second.Adult)return "约 "+Duration(second.Remaining)+" 后有两条成鱼";
        double speed=PairRate(first,second);
        return speed>0?"约 "+Duration((PairTime-Pair)/speed)+" 后宝宝出生":"心情低落 · 请喂食或陪伴小鱼";
    }
    public static string Duration(double sec){
        int n=(int)Math.Ceiling(Math.Max(0,sec-TimeTolerance));
        if(n>=3600)return n/3600+" 小时"+(n%3600==0?"":" "+n%3600/60+" 分"+(n%60==0?"":" "+n%60+" 秒"));
        return n<60?n+" 秒":n/60+" 分 "+(n%60)+" 秒";
    }
    static XmlSerializer xml=new XmlSerializer(typeof(Garden));
    public void Save(string file){
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        long previous=Saved;
        Saved=DateTime.UtcNow.Ticks;
        try {
            using(var s=File.Create(file+".tmp"))xml.Serialize(s,this);
            if(File.Exists(file)) File.Replace(file+".tmp",file,file+".bak");
            else File.Move(file+".tmp",file);
        }catch{Saved=previous;throw;}
    }
    public void Snapshot(string file){
        long before=Saved;
        try{Save(file);}finally{Saved=before;}
    }
    public static Garden ReadSnapshot(string file){
        try{
            Garden g;
            using(var s=File.OpenRead(file))g=(Garden)xml.Deserialize(s);
            if(g.Level<0 || g.Level>=Caps.Length || g.Fish==null || (!g.MarketStart && g.Fish.Count<2) || g.Fish.Count>g.Capacity ||
                g.Fish.Any(f=>f==null || f.Kind<0 || f.Kind>=Styles.Length || !(f.Growth>=0 && f.Growth<=1)) ||
                !(g.Clock>=0 && g.Clock<double.MaxValue) || g.Saved<0 || g.Saved>DateTime.MaxValue.Ticks)return null;
            if(g.Best==null || g.Best.Length!=4)g.Best=new int[4];
            // Growth is already fractional. Pair stores elapsed seconds, even
            // while a full tank is paused, so migrate it once before offline care.
            if(g.FamilyVersion<2)g.Pair*=LifeTimeScale;
            g.RestoreEcology();
            if(g.GuideVersion==0 || g.Guide!=0)g.Guide=4;
            if(g.GuideVersion<2){
                g.GuideTasks=(g.FeedAt>0?GuideFed:0)|(g.PlayAt>0?GuidePetted:0)|(g.Games>0?GuidePlayed:0);
                g.GuideVersion=2;
            }
            g.GuideTasks&=GuideAll;
            if(g.Tank<0 || g.Tank>3)g.Tank=0;
            if(g.Habitat<0 || g.Habitat>=SeaPrices.Length)g.Habitat=0;
            if(g.Mail==null)g.Mail=new List<Letter>();
            g.Mail.RemoveAll(m=>m==null || m.Kind<0 || m.Kind>=Styles.Length || m.Place<0 || m.Place>=6);
            g.RestoreDecor();g.RestoreToys();g.RestoreFavorites();
            g.OwnedLights=(g.OwnedLights|1|(1<<g.Light))&((1<<LightCount)-1);
            g.Residents&=63;g.OwnedResidents=(g.OwnedResidents|g.Residents)&63;
            for(int i=0;i<g.Fish.Count;i++){
                var f=g.Fish[i];
                if(f.Id<=0)f.Id=i+1;
                if(f.Generation<1)f.Generation=1;
                if(f.Children<0)f.Children=0;
                if(!(f.Love>=0 && f.Love<double.MaxValue))f.Love=0;
                g.Born=Math.Max(g.Born,f.Id);
                if(String.IsNullOrEmpty(f.Name))f.Name=Styles[f.Kind];
                g.Seen|=1<<f.Kind;
                if(f.Costume<0 || f.Costume>=Styles.Length)f.Costume=-1;
            }
            if(!(g.Pair>=0 && g.Pair<=g.PairTime))g.Pair=0;
            // Migrate a pending short timer once. An already visible pearl stays put.
            if((!g.RandomPearl && g.BonusAt>g.Clock) || !(g.BonusAt<=g.Clock+600))g.SchedulePearl();
            g.RandomPearl=true;
            if(!(g.PearlX>=66 && g.PearlX<=454 && g.PearlY>=111 && g.PearlY<=279))g.PearlPlaced=false;
            return g;
        }catch(Exception){return null;}
    }
    public static Garden Load(string file,out string msg){
        msg="";
        foreach(string path in new[]{file,file+".bak"}){
            if(!File.Exists(path)) continue;
            try {
                Garden g=ReadSnapshot(path);
                if(g==null)continue;
                g.Day();
                double away=Math.Min(28800,Math.Max(0,(DateTime.UtcNow.Ticks-g.Saved)/10000000.0));
                int before=g.Pearls,n=g.Born,sent=g.Sent;
                int rareBefore=g.RareCount;g.Advance(away);
                if(away>=45)msg="欢迎回来！珍珠 +"+(g.Pearls-before)+(g.Born>n?"，新宝宝 +"+(g.Born-n):"");
                if(g.RareCount>rareBefore)msg="离线时诞生了隐藏款「"+Styles[g.Fish.Last(f=>f.Kind>=Common).Kind]+"」";
                if(g.Sent>sent)msg+=" · 出海 "+(g.Sent-sent)+" 条";
                if(file!=path)msg="已从上一次备份恢复小鱼";
                return g;
            }catch(Exception){}
        }
        if(File.Exists(file))msg="存档读取失败，原文件已保留";
        return Start();
    }
}
