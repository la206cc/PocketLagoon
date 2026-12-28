using System;

public partial class Pool {
    const int BreedingPage=23;

    double BreedingProgress(Pet second){
        if(second==null)return 0;
        return second.Adult?Clamp(g.Pair/g.PairTime,0,1):second.Growth;
    }

    void CandidateCard(Pet fish,double x){
        string id=fish==null?"shop":"parent"+fish.Id;
        Target(id,x,162,187,64);
        R(x,162,187,64,15,hover==id?"#CAF1EC":fish==null?"#EFF6F8":"#E4F9F5",white,1.4);
        if(fish==null){
            Txt("＋  挑一条小鱼",x+93,194,14,mint);
            return;
        }
        DrawFish(fish.Look,x+40,193,.43,1,t*4,0,false,false);
        Txt("›",x+176,194,17,mint);
        Txt(fish.Name,x+77,182,15,ink,true,-1,103);
        Txt(Garden.Styles[fish.Kind]+" · "+g.MoodName(fish),x+71,205,11.5,g.MoodOf(fish)>=Feeling.Low?coral:mint,true,-1,112);
    }

    void BreedingView(){
        Pet first,second;
        g.Candidates(out first,out second);
        int adults=g.Adults;
        bool ready=second!=null && second.Adult;
        bool expandable=g.Level<Garden.Prices.Length;
        Txt("成鱼 "+adults+" 条   ·   鱼位 "+g.Fish.Count+" / "+g.Capacity,404,62,14,sub,true,1,200);

        int score=g.EnvironmentScore;
        double rate=g.PairRate(first,second);
        bool missing=second==null,poor=score<g.Level;
        bool upset=!missing && !poor && rate<=0 && !g.Full;
        string state=g.Full?"满缸暂停":missing?"等待同类":poor?"环境不足":upset?"心情低落":ready?"正在孕育":"等待长大";
        string time=g.Full?(g.Pair>0?"已保留 "+Garden.Duration(g.Pair)+" 孕育进度":"腾出一个鱼位后才能繁育"):
            missing?"两条原生同种的小鱼才能繁育":poor?"需要 "+g.Level+" 类布置，现有 "+score+" 类":
            upset?"喂饱并陪伴两条亲本":
            "按当前状态约 "+Garden.Duration(second.Remaining+Math.Max(0,g.PairTime-g.Pair)/rate)+" 后出生";
        Txt(state,73,111,17,g.Full || poor || upset?coral:mint,true,-1);
        Txt(time,447,111,14,ink,true,1,273);
        Bar(73,133,374,g.Full?Clamp(g.Pair/g.PairTime,0,1):BreedingProgress(second));
        CandidateCard(first,67);
        CandidateCard(second,266);
        E(260,194,13,13,white);
        if(missing)Txt("＋",260,194,15,mint);else Heart(260,194,8);
        string tip=g.Full?g.Next():missing?"换装不改变原生鱼种 · 选择同种小鱼并留一个空位":
            poor?"底沙、草或珊瑚、其他摆件、水面玩具各计一类":
            upset?"饿了就投喂，孤单时摸摸它或玩完一局小游戏":
            "环境 "+score+"/4  ·  孕育速度 "+Math.Round(rate*100)+"%  ·  "+(ready?"按同种成鱼亲密度配对":"成长还需 "+Garden.Duration(second.Remaining));
        Txt(tip,260,244,13,sub,false,0,386);

        R(67,263,386,34,12,"#FFF3DB");
        Spark(85,280,8,"#F2A332");
        int births=Math.Max(1,g.BirthLimit-g.BirthMisses);
        int pearls=Math.Max(1,Garden.VisitorPity-g.ShellMisses);
        Txt("当前隐藏保底   ·   最多再出生 "+births+" 次   /   捡泡泡 "+pearls+" 次",271,280,13,"#8A6338",true,0,342);

        Btn("list",g.Full && adults>2?"回鱼册选鱼送行":"返回鱼册",69,311,169,37);
        if(g.Full && expandable)Btn("openUpgrade","查看扩容",250,311,201,37,true);
        else if(g.Full && adults>2)Btn("album","查看图鉴",250,311,201,37,true);
        else if(!g.Full && missing)Btn("shop","挑选同种鱼",250,311,201,37,true);
        else if(!g.Full && poor)Btn("studio","去布置鱼缸",250,311,201,37,true);
        else if(upset && g.MoodOf(first)!=Feeling.Hungry && g.MoodOf(second)!=Feeling.Hungry &&
            g.MoodOf(first)!=Feeling.Neglected && g.MoodOf(second)!=Feeling.Neglected)
            Btn("games","去乐园陪伴",250,311,201,37,true);
        else{
            bool canFeed=g.Clock>=g.FeedAt;
            Btn("b0",canFeed?"投喂加速 "+Garden.FeedCare+" 秒":Garden.Duration(g.FeedAt-g.Clock)+" 后可投喂",250,311,201,37,true,canFeed);
        }
    }
}
