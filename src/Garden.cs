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
    public double Growth, Love;
    public bool Adult { get {return Growth>=1;} }
}
public class Letter {
    public int Kind, Place;
    public string Name;
    public double Due;
    public bool Read;
}
public partial class Garden {
    public List<Letter> Mail=new List<Letter>();
    public bool HasMail {get{return Mail.Any(x=>!x.Read && x.Due<=Clock);}}
    public static readonly int[] Caps={3,5,8,12,16}, Prices={18,55,120,240};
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
    public int Guide, GuideVersion;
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
    int BabyKind(Pet[] parents){
        int limit=RareCount==0?4:7;
        if(++BirthMisses>=limit || Roll()<.12+.025*(BirthMisses-1)){
            BirthMisses=0;return DrawRare();
        }
        foreach(int species in Order)if((Seen&(1<<species))==0)return species;
        return (parents[0].Kind*3+parents[1].Kind+Born*7)%Common;
    }
    public int PearlVisitor(){
        if(++ShellMisses<VisitorPity && Roll()>=VisitorChance)return -1;
        ShellMisses=0;
        int kind=DrawRare();
        if(!Available(kind))NewRares|=1<<kind;
        Seen|=1<<kind;
        return kind;
    }
    public void Day(){
        int date=(int)(DateTime.Today.Ticks/TimeSpan.TicksPerDay);
        if(Today!=date){Today=date;Marks=0;FeedPearlsToday=PlayPearlsToday=GamePrizesToday=0;}
    }
    public bool Wish(int bit){
        Day();
        if((Marks&bit)!=0)return false;
        Marks|=bit;
        if(Marks==7){Stars+=3;Pearls+=10;return true;}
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
    public bool Pinned=true, Mini, Quiet;
    public double Left=-1e6, Top;
    public long Saved;
    public int Capacity { get { return Caps[Level]; } }
    // The largest tank holds more fish and decorations in the same 520x366
    // playfield. Shrink everything inside it to 70% of its normal drawn size.
    public const double MaxTankContentScale=.70;
    public double ContentScale { get { return Level==Caps.Length-1?MaxTankContentScale:1; } }
    public bool Full { get {return Fish.Count>=Capacity;} }
    public int Adults { get {return Fish.Count(x=>x.Adult);} }
    public double PairTime {get {return Born==2?75:Math.Min(900,180+(Born-3)*35.0);} }
    public static double GrowTime(Pet p){return 5*(p.Id<=2?150:420+Math.Min(p.Generation,5)*60);}
    public static Garden Start(){
        var g=new Garden{MarketStart=true,ToyShelf=true,SandLayer=true,Guide=0,GuideVersion=1};g.SchedulePearl();
        return g;
    }
    public bool MarketStart;
    public static readonly int[] FishPrices={2,2,4,5,5,6,7,7,8,8,3,4,6,8,10,10,12,12};
    public bool BuyFish(int kind){
        if(kind<0 || kind>=Common || !Available(kind) || Full || Pearls<FishPrices[kind])return false;
        Pearls-=FishPrices[kind];
        Add(kind,1,Born==0?.42:.38);
        return true;
    }
    void Add(int kind,int gen,double growth) {
        string name=Names[Born%Names.Length];
        if(Fish.Any(p=>p.Name==name)) name+=(Born+1).ToString();
        Fish.Add(new Pet{Id=++Born,Kind=kind,Generation=gen,Name=name,Growth=growth});
        if(kind>=Common && !Available(kind))NewRares|=1<<kind;
        Seen|=1<<kind;
    }
    public void Advance(double seconds){
        if(seconds<=0)return;
        Clock+=seconds;
        Stash+=seconds;
        int coins=(int)(Stash/45);
        Stash-=45*coins;
        Pearls=Math.Min(99999,Pearls+coins);
        // Small steps allow a pair to mature and several generations to hatch offline.
        while(seconds>0.00001){
            double dt=Math.Min(seconds,10);
            Care(dt);
            seconds-=dt;
        }
    }
    public void Care(double seconds) {
        bool ready=!Full && Adults>=2;
        foreach(var f in Fish) f.Growth=Math.Min(1,f.Growth+seconds/GrowTime(f));
        if(!ready)return;
        Pair+=seconds;
        if(Pair>=PairTime) {
            Pair=0;
            var parents=Fish.Where(f=>f.Adult).OrderByDescending(f=>f.Love).ThenByDescending(f=>f.Id).Take(2).ToArray();
            int kind=BabyKind(parents);
            Add(kind,1+parents.Max(f=>f.Generation),0);
            Pearls+=4;
        }
    }
    public bool Feed(){
        Day();
        if(Fish.Count==0 || Clock<FeedAt)return false;
        FeedAt=Clock+FeedCooldown;
        LastFeedPearls=0;
        if(FeedPearlsToday<DailyFeedPearls){Pearls+=FeedPearl;FeedPearlsToday++;LastFeedPearls=FeedPearl;}
        foreach(var f in Fish)f.Love+=1;
        Care(FeedCare);
        return true;
    }
    public bool Play(){
        Day();
        if(Clock<PlayAt)return false;
        PlayAt=Clock+PlayCooldown;
        LastPlayPearls=0;
        if(PlayPearlsToday<DailyPlayPearls){Pearls+=PlayPearl;PlayPearlsToday++;LastPlayPearls=PlayPearl;}
        Care(PlayCare);return true;
    }
    public bool PetFish(Pet f) {
        if(f==null || !Fish.Contains(f))return false;
        f.Love+=1;
        if(!Play())return false;
        f.Love+=2;return true;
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
        Mail.Insert(0,new Letter{Name=p.Name,Kind=p.Look,Place=Sent%6,Due=Clock+600});
        Fish.Remove(p);Sent++;Pearls+=8;return true;
    }
    public string Next(){
        if(Fish.Count==0)return "去水族小铺挑选第一条小鱼";
        if(Fish.Count==1)return "再养一条小鱼，长大后就有机会繁殖";
        if(Full) {
            if(Level==Prices.Length)return "大海来信  ·  在鱼册送成鱼去旅行，腾出新位置";
            if(CanUpgrade)return "小家住满啦，去换个大鱼缸吧";
            return "小家住满啦  ·  再攒 "+(Prices[Level]-Pearls)+" 颗珍珠就能换缸";
        }
        if(Adults<2)return "养大两条小鱼，就会迎来鱼宝宝";
        return "鱼宝宝诞生还需 "+Duration(PairTime-Pair)+"  ·  投喂可以加速";
    }
    public static string Duration(double sec){
        int n=(int)Math.Ceiling(Math.Max(0,sec));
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
            if(g.GuideVersion==0){g.Guide=4;g.GuideVersion=1;}
            if(g.Guide<0 || g.Guide>4)g.Guide=4;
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
                g.Born=Math.Max(g.Born,f.Id);
                if(String.IsNullOrEmpty(f.Name))f.Name=Styles[f.Kind];
                g.Seen|=1<<f.Kind;
                if(f.Costume<0 || f.Costume>=Styles.Length)f.Costume=-1;
            }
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
                int before=g.Pearls,n=g.Born;
                int rareBefore=g.RareCount;g.Advance(away);
                if(away>=45)msg="欢迎回来！珍珠 +"+(g.Pearls-before)+(g.Born>n?"，新宝宝 +"+(g.Born-n):"");
                if(g.RareCount>rareBefore)msg="离线时诞生了隐藏款「"+Styles[g.Fish.Last(f=>f.Kind>=Common).Kind]+"」";
                if(file!=path)msg="已从上一次备份恢复小鱼";
                return g;
            }catch(Exception){}
        }
        if(File.Exists(file))msg="存档读取失败，原文件已保留";
        return Start();
    }
}
