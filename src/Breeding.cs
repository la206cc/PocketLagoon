using System;
using System.Linq;

public partial class Pool {
    const int BreedingPage=23;

    double BreedingProgress(Pet second){
        if(second==null)return 0;
        return second.Adult?Clamp(g.Pair/g.PairTime,0,1):second.Growth;
    }

    void CandidateCard(Pet fish,double x){
        string id=fish==null?(SingleStockKind>=0?"match":"shop"):"parent"+fish.Id;
        Target(id,x,162,187,64);
        R(x,162,187,64,15,hover==id?"#CAF1EC":fish==null?"#EFF6F8":"#E4F9F5",white,1.4);
        if(fish==null){
            Txt(SingleStockKind>=0?"＋  挑选繁育伙伴":"＋  挑一条小鱼",x+93,194,14,mint);
            return;
        }
        DrawFish(fish.Look,x+40,193,.43,1,t*4,0,false,false);
        Txt("›",x+176,194,17,mint);
        Txt(fish.Name,x+71,182,14,ink,true,-1,68);
        Txt(fish.Generation+"代",x+167,182,12,mint,true,1,30);
        Txt(Garden.Styles[fish.Kind]+" · "+g.MoodName(fish),x+71,205,11.5,g.MoodOf(fish)>=Feeling.Low?coral:mint,true,-1,112);
    }

    bool choosingParents;
    int chosenA,chosenB;
    void ParentPicker(){
        Pet first=g.Fish.Find(f=>f.Id==chosenA),second=g.Fish.Find(f=>f.Id==chosenB);
        bool valid=first!=null && second!=null;
        Txt("仅下一次 · 保留全缸进度",404,62,13,sub,true,1);
        string preview="选两条成鱼，预览宝宝代数和跨种机会";
        if(valid){
            int gen=Garden.ChildGeneration(first,second);
            preview="预计第 "+gen+" 代 · "+(first.Kind==second.Kind?"同种，稀有小鱼 · 保底不变":
                "跨种限定机会  "+(g.RareChance(gen)*100).ToString("0.#")+"%");
        }
        Txt(preview,260,108,14,valid?mint:sub);
        int index=0;
        foreach(var f in g.Fish.Where(p=>p.Adult)){
            int x=65+index%4*99,y=124+index/4*43;
            index++;
            string id="mate"+f.Id;
            bool pick=f.Id==chosenA || f.Id==chosenB;
            R(x,y,94,39,11,pick?"#BCEFE1":hover==id?"#D5F5F0":"#E9F4F6",pick?mint:white,1.4);
            Target(id,x,y,94,39);
            DrawFish(f.Kind,x+20,y+19,.25,1,t*4,0,false,false);
            Txt(f.Name,x+36,y+12,11,ink,true,-1,54);
            Txt(Garden.Styles[f.Kind]+" "+f.Generation+"代",x+36,y+28,10.5,mint,true,-1,56);
        }
        Btn("mateAuto","恢复自动",66,305,113,38);
        Btn("mateCancel","取消",187,305,85,38);
        Btn("mateApply",valid?"确认指定":"已选 "+((chosenA>0?1:0)+(chosenB>0?1:0))+" / 2",280,305,172,38,true,valid);
    }
    bool PairAction(string id){
        if(panel!=BreedingPage || !id.StartsWith("mate"))return false;
        if(id=="matePick"){
            chosenA=g.ParentOne;chosenB=g.ParentTwo;choosingParents=true;
        }else if(choosingParents){
            if(id=="mateAuto"){g.ClearParents();choosingParents=false;Save();}
            else if(id=="mateCancel")choosingParents=false;
            else if(id=="mateApply"){
                if(g.SelectParents(chosenA,chosenB)){choosingParents=false;Save();}
            }else{
                int n;
                if(int.TryParse(id.Substring(4),out n) && g.Fish.Any(f=>f.Id==n && f.Adult)){
                    if(n==chosenA)chosenA=0;
                    else if(n==chosenB)chosenB=0;
                    else if(chosenA==0)chosenA=n;
                    else chosenB=n;
                }
            }
        }
        RefreshShelf();return true;
    }
    void BreedingView(){
        if(choosingParents){ParentPicker();return;}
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
        string state=g.Full?"满缸暂停":missing?"等待伙伴":poor?"环境不足":upset?"心情低落":ready?"正在孕育":"等待长大";
        string time=g.Full?(g.Pair>0?"已保留 "+Garden.Duration(g.Pair)+" 孕育进度":"腾出一个鱼位后才能繁育"):
            missing?"两条成鱼就能繁育，记得留一个空位":poor?"需要 "+g.Level+" 类布置，现有 "+score+" 类":
            upset?"喂饱并陪伴两条亲本":
            "按当前状态约 "+Garden.Duration(second.Remaining+Math.Max(0,g.PairTime-g.Pair)/rate)+" 后出生";
        Txt(state,73,111,17,g.Full || poor || upset?coral:mint,true,-1);
        Txt(time,447,111,14,ink,true,1,273);
        Bar(73,133,374,g.Full?Clamp(g.Pair/g.PairTime,0,1):BreedingProgress(second));
        CandidateCard(first,67);
        CandidateCard(second,266);
        E(260,194,13,13,white);
        if(missing)Txt("＋",260,194,15,mint);else Heart(260,194,8);
        string environment=g.Level==0?"本缸无需布置":"布置 "+score+" 类";
        string tip=g.Full?g.Next():SingleStockKind>=0?"同种、跨种都能配对。换装不会改变鱼种。":
            missing?"先挑两条喜欢的小鱼，长大后自动配对":
            poor?"底沙、草或珊瑚、其他摆件、水面玩具各计一类":
            upset?"饿了就投喂，孤单时摸摸它或玩完一局小游戏":
            environment+"  ·  "+(ready?"孕育速度 "+Math.Round(rate*100)+"%  ·  "+(Garden.ChildGeneration(first,second)==2?"养大宝宝，有机会迎来第三代":"全缸共用进度"):
                "再过 "+Garden.Duration(second.Remaining)+" 开始孕育");
        Txt(tip,260,244,13,sub,false,0,386);

        R(67,263,386,34,12,"#FFF3DB");
        Spark(85,280,8,"#F2A332");
        int births=Math.Max(1,g.BirthLimit-g.BirthMisses);
        int gen=missing?0:Garden.ChildGeneration(first,second);
        string odds=missing?"同种、跨种都能生出稀有小鱼":"第 "+gen+" 代 · "+(first.Kind==second.Kind?
            "同种 · 稀有小鱼，跨种保底不变":births==1?"本次必出跨种限定":
            "跨种限定 "+(100*g.RareChance(gen)).ToString("0.#")+"% · 最多再跨种 "+births+" 次必出");
        Txt(odds,271,280,13,"#8A6338",true,0,342);
        if(adults>=2)Btn("matePick",g.ParentOne==0?"指定下一对":"更换指定亲本",69,311,169,37);
        else Btn("list","返回鱼册",69,311,169,37);
        if(g.Full && expandable)Btn("studio","去装饰鱼缸",250,311,201,37,true);
        else if(g.Full && adults>2)Btn("list","回鱼册选鱼送行",250,311,201,37,true);
        else if(SingleStockKind>=0)Btn("match","挑选繁育伙伴",250,311,201,37,true);
        else if(!g.Full && missing)Btn("shop",first==null?"挑选第一条鱼":"挑选繁育伙伴",250,311,201,37,true);
        else if(!g.Full && poor)Btn("studio","去布置鱼缸",250,311,201,37,true);
        else if(upset && g.MoodOf(first)!=Feeling.Hungry && g.MoodOf(second)!=Feeling.Hungry &&
            g.MoodOf(first)!=Feeling.Neglected && g.MoodOf(second)!=Feeling.Neglected)
            Btn("games","去乐园陪伴",250,311,201,37,true);
        else if(ready && !upset)Btn("album","查看图鉴",250,311,201,37,true);
        else Txt(g.Clock>=g.FeedAt?"回鱼缸悬停玩具或按空格喂食":Garden.Duration(g.FeedAt-g.Clock)+" 后可再喂",350,330,13,sub,false,0,205);
    }
}
