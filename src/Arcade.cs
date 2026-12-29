using System;
using System.Windows;
using System.Windows.Media;
using System.Collections.Generic;

public partial class Pool {
    static string[] games={"珍珠泡泡","珊瑚回声","穿越光环","心跳合拍"};
    static string[] tips={"戳金泡，避开紫泡","记住闪光顺序","上下移动带鱼钻圈","指针入绿区时点击"};
    static string[] pads={"#FF8575","#56C36F","#4D9FF1","#AC73EC"};
    static int[,] levels={{5,11,18},{3,12,25},{2,5,8},{3,6,9}};
    const double BeatHalf=40,BeatTimeout=4.0,BeatBaseSpeed=1.35,BeatRoundSpeed=.075;
    // The arcade keeps its compact design coordinates, but paints them directly
    // inside the tank glass. One uniform scale preserves every hit shape.
    const double GameScale=1.04,GameCenterX=260,GameCenterY=214;
    Point GameScreen(Point p){
        return new Point(GameCenterX+(p.X-260)*GameScale,GameCenterY+(p.Y-202)*GameScale);
    }
    Point GameLocal(Point p){
        return new Point(260+(p.X-GameCenterX)/GameScale,202+(p.Y-GameCenterY)/GameScale);
    }
    void GameTarget(string id,double x,double y,double w,double h){
        Point p=GameScreen(new Point(x,y));
        Target(id,p.X,p.Y,w*GameScale,h*GameScale);
    }
    void PushGame(){
        d.PushTransform(new MatrixTransform(GameScale,0,0,GameScale,
            GameCenterX-260*GameScale,GameCenterY-202*GameScale));
    }
    List<int> pattern=new List<int>();
    class Orb {public double X,Y,V;public bool Good;}
    List<Orb> orbs=new List<Orb>();
    int game,score,got,seq,tries,round,lit,mark;
    double elapsed,phaseStart,spawn,lastHit,gateX,gateY,hero,center,startCountdown;
    bool newRecord,dailyPrize,gameRewarded,waitingForBubble,arcadeIntro;
    int gameRewardStars,gameRewardPearls;
    double gameRewardCare;
    double beatPhase;
    double BeatSpeed {get{return BeatBaseSpeed+round*BeatRoundSpeed;}}
    double Signal {get{return 260+158*Sin((elapsed-phaseStart)*BeatSpeed+beatPhase);}}
    void StartBeat(){
        phaseStart=elapsed;
        // Keep the first green crossing beyond the input lockout.
        do {
            beatPhase=Rnd(0,2*Math.PI);
        } while(Math.Abs(Signal-center)<BeatHalf+.32*158*BeatSpeed);
    }
    void StartGame(int index){
        Open(10);game=index;score=seq=round=0;tries=2;lit=-1;elapsed=0;spawn=0;phaseStart=0;lastHit=-2;
        arcadeIntro=index==1;startCountdown=0;
        gameRewarded=false;gameRewardStars=gameRewardPearls=0;gameRewardCare=0;
        orbs.Clear();pattern.Clear();hero=205;mark=0;
        waitingForBubble=index==0 && GuideActive && g.Games==0;
        if(waitingForBubble)orbs.Add(new Orb{X=260,Y=205,Good=true});
        for(int i=0;i<3;i++)pattern.Add(rand.Next(4));
        gateX=455;gateY=Rnd(149,269);center=Rnd(145,380);
        if(game==3)StartBeat();
    }
    void Finish(){
        if(panel!=10 || paused || waitingForBubble)return;
        g.Day();
        got=score>=levels[game,2]?3:score>=levels[game,1]?2:score>=levels[game,0]?1:0;
        newRecord=score>g.Best[game];g.Best[game]=Math.Max(score,g.Best[game]);
        g.Games++;
        if(g.Guide==0)g.GuideTasks|=Garden.GuidePlayed;
        gameRewarded=g.GamePrizesToday<Garden.DailyGamePrizes;
        gameRewardStars=gameRewarded?got:0;
        gameRewardPearls=gameRewarded && score>0?1+got:0;
        gameRewardCare=gameRewarded?12*got:0;
        g.PlayTogether();
        if(gameRewarded){g.GamePrizesToday++;g.Stars+=got;gameRewardPearls=g.Credit(gameRewardPearls);}
        dailyPrize=g.Wish(4);
        if(gameRewardCare>0){
            int before=g.Born,adults=g.Adults;
            g.Care(gameRewardCare);CheckGrowth(before,adults);
            foreach(var s in school)s.Happy=t+2;
        }
        Open(11);Save();
    }
    void Pulse(bool success){
        mark=success?1:-1;lastHit=elapsed;
    }
    void ArcadeTick(double dt){
        if(panel!=10 || paused || waitingForBubble)return;
        if(arcadeIntro)return;
        if(startCountdown>0){startCountdown=Math.Max(0,startCountdown-dt);return;}
        elapsed+=dt;
        if(game==0){
            if(elapsed>=18){Finish();return;}
            for(int i=orbs.Count-1;i>=0;i--){
                var o=orbs[i];o.Y-=dt*o.V;
                if(o.Y<100)orbs.RemoveAt(i);
            }
            if(elapsed>=spawn){
                double x=Rnd(100,420);
                for(int i=0;i<12 && orbs.Exists(b=>b.Y>227 && Math.Abs(b.X-x)<55);i++)x=Rnd(100,420);
                orbs.Add(new Orb{X=x,Y=290,V=Rnd(49,77)+elapsed*1.7,Good=elapsed<1 || (round++%4!=3)});
                spawn=elapsed+Math.Max(.34,.66-elapsed*.016);
            }
        }
        if(game==2){
            Point local=GameLocal(mouse);
            if(local.X>=60 && local.X<460 && local.Y>=75 && local.Y<=355)
                hero+=(Clamp(local.Y,117,292)-hero)*Math.Min(1,dt*10);
            gateX-=dt*(162+round*14);
            if(gateX<=140){
                bool pass=Math.Abs(hero-gateY)<=32;Pulse(pass);if(pass)score++;
                gateX=455;gateY=Rnd(140,272);
                if(++round==10)Finish();
            }
        }
        if(game==3 && elapsed-phaseStart>BeatTimeout)Beat(false);
    }
    void Beat(bool success){
        if(success)score++;
        Pulse(success);
        if(++round>=10)Finish();
        else {center=Rnd(149,372);StartBeat();}
    }
    void GameInput(string id){
        if(game==1 && id=="coralStart" && arcadeIntro){
            arcadeIntro=false;startCountdown=3.0;elapsed=0;phaseStart=0;lastHit=-2;return;
        }
        if(game==0 && id=="arena"){
            for(int i=orbs.Count-1;i>=0;i--){
                var b=orbs[i];
                if(Distance(b.X,b.Y,GameLocal(start))>25)continue;
                if(waitingForBubble){
                    waitingForBubble=false;
                    // Replace the opening bubble, keeping the ordinary spawn cadence.
                    spawn=.66;
                }
                Pulse(b.Good);score=Math.Max(0,score+(b.Good?1:-1));orbs.RemoveAt(i);break;
            }
        }
        if(game==1 && id.StartsWith("pad") && elapsed-phaseStart>=pattern.Count*.66+.55 && elapsed-lastHit>.14){
            lit=int.Parse(id.Substring(3));bool ok=lit==pattern[seq];Pulse(ok);
            if(!ok){tries--;seq=0;phaseStart=elapsed+.4;if(tries==0)Finish();}
            else if(++seq==pattern.Count){
                score+=seq;seq=0;phaseStart=elapsed+.55;
                if(pattern.Count==7){Finish();return;}
                pattern.Add(rand.Next(4));
            }
        }
        if(game==3 && id=="strike" && elapsed-phaseStart>.27)Beat(Math.Abs(Signal-center)<BeatHalf);
    }
    void GamesPanel(){
        Btn("decor","造景  ·  "+g.Pearls+" 珍珠",267,44,140,34,true);
        if(GuideActive && GuideStep==3)Btn("guideSkipGame","跳过游戏",157,45,104,33);
        for(int i=0;i<4;i++){
            int x=66+(i%2)*197,y=94+(i/2)*84;string id="play"+i;
            Target(id,x,y,189,77);
            bool first=i==0 && GuideActive && GuideStep==3;
            R(x,y,189,77,15,hover==id?"#D5F6E9":new[]{"#FFF2D7","#ECF0FF","#DCF7FC","#FFEAF1"}[i],first?mint:white,first?2.2:1.4);
            if(i==0){Bubble(x+30,y+36,20);Pearl(x+30,y+36,13);}
            if(i==1)for(int j=0;j<4;j++)E(x+21+j%2*18,y+28+j/2*18,8,8,pads[j],white,1.2);
            if(i==2){E(x+31,y+38,11,24,null,"#FFB355",4);DrawFish(10,x+34,y+38,.4,1,t*4,0,false,false);}
            if(i==3)Heart(x+30,y+36,19+2*Sin(t*5));
            Txt(games[i],x+57,y+18,16,ink,true,-1);
            Txt(tips[i],x+57,y+40,13,sub,false,-1);
            Txt(first?"推荐先玩 · 18 秒":"最佳  "+g.Best[i],x+57,y+60,12,mint,true,-1);
        }
        Txt("今日游戏奖励  "+Math.Min(g.GamePrizesToday,Garden.DailyGamePrizes)+" / "+Garden.DailyGamePrizes+" 局",260,263,12,mint,true,0);
        Txt("今日心愿",72,282,16,ink,true,-1);
        Txt(g.Marks==7?"今日心愿奖励已结算":"集齐奖励  3 星 + 6 珍珠",444,282,13,coral,true,1);
        string[] tasks={"喂一次鱼","摸摸小鱼","玩完一局"};
        for(int i=0;i<3;i++){
            int x=70+i*128;bool done=(g.Marks&(1<<i))!=0;
            R(x,302,119,39,17,done?"#D4F5EB":"#EBF1F5");
            E(x+20,322,8,8,done?mint:white,done?mint:"#95ABB3");
            if(done){L(x+16,322,x+19,325,white,2);L(x+19,325,x+24,318,white,2);}
            Txt(tasks[i],x+69,322,14,done?mint:sub);
        }
    }
    string GameHintText(){
        if(waitingForBubble)return "点金泡加分，躲开紫泡  ·  准备好再开始";
        if(arcadeIntro)return "先看说明，准备好再开始";
        if(startCountdown>0)return "准备开始  ·  倒计时 "+Math.Ceiling(startCountdown);
        if(game==0)return "剩余 "+Math.Ceiling(Math.Max(0,18-elapsed))+" 秒   ·   金色 +1    紫色 −1";
        if(game==1){
            double since=elapsed-phaseStart-.45;
            bool show=since<pattern.Count*.66+.1;
            return "第 "+(pattern.Count-2)+" / 5 轮   ·   "+(show?"记住亮起的顺序":"按相同顺序点彩珠")+"   ·   剩余 "+tries+" 次机会";
        }
        if(game==2)return "第 "+(round+1)+" / 10 圈   ·   在水中上下移动鼠标，带鱼钻圈";
        return "第 "+(round+1)+" / 10 拍   ·   指针到绿色区域时点击水面或按空格";
    }
    void GameBtn(string id,string text,double x,double y,double w,double h,bool main){
        string color=main?(hover==id?"#129F95":"#26BDAA/#16A696"):(hover==id?"#CAF1EC":"#E6F6F4");
        if(main)R(x,y+3,w,h,h/2,"#168B84");
        R(x,y,w,h,h/2,color);
        Txt(text,x+w/2,y+h/2,15,main?white:mint);
        GameTarget(id,x,y,w,h);
    }
    void GameView(){
        R(65,92,390,220,19,"#20486C");
        d.PushClip(new RectangleGeometry(new Rect(65,92,390,220),19,19));
        Op(.7);d.DrawImage(WaterScene(g.Habitat),new Rect(65,92,390,220));Pop();
        R(65,92,390,220,0,"#56133856");
        if(game==0){
            if(!paused)GameTarget("arena",65,92,390,220);
            if(waitingForBubble && !paused){
                E(260,205,31,31,null,"#DBFFF7D0",2+Sin(t*5)*.7);
                Txt("点这颗金泡开始",260,145,18,white);
                Txt("第一颗也计分 · 计时 18 秒",260,263,14,white);
            }
            foreach(var o in orbs){
                Bubble(o.X,o.Y,24);
                if(o.Good)Pearl(o.X,o.Y,16);
                else{E(o.X,o.Y,16,16,"*#D69BFF/#7C4ABD",white);L(o.X-5,o.Y-5,o.X+5,o.Y+5,white,3);L(o.X+5,o.Y-5,o.X-5,o.Y+5,white,3);}
            }
        }else if(game==1){
            if(arcadeIntro){
                R(65,92,390,220,0,"#A6133856");
                R(96,112,328,176,18,"#FAFFFFFF/#F0FCF9",white,1.4);
                Txt("珊瑚回声",260,136,21,ink);
                Txt("记住彩珠亮起的顺序，",260,163,14.5,ink,true,0,300);
                Txt("再按相同顺序点它们，每轮会多亮一颗。",260,184,14.5,ink,true,0,310);
                Txt("初始有 2 次机会，点错一次扣 1 次。",260,205,13.5,sub,false,0,310);
                GameBtn("coralStart","看懂了，开始",171,230,178,38,true);
            }else if(startCountdown>0){
                Txt("准备好了吗？",260,148,18,white);
                E(260,206,53,53,null,"#70FFFFFF",2);
                Txt(Math.Ceiling(startCountdown).ToString(),260,206,62,white);
                Txt("倒计时结束后开始记顺序",260,270,14,"#DDFFFF");
            }else{
                double since=elapsed-phaseStart-.45;
                bool show=since<pattern.Count*.66+.1;
                int idx=(int)(since/.66);
                int on=show?(since>=0 && idx<pattern.Count && since%.66<.46?pattern[idx]:-1):elapsed-lastHit<.23?lit:-1;
                for(int i=0;i<4;i++){
                    int x=128+88*i;
                    if(!paused)GameTarget("pad"+i,x-39,155,78,102);
                    if(on==i)E(x,205,42,42,"#FFFFB2",white,2);
                    E(x,205,34,34,pads[i],white,on==i?5:1.8);
                    Txt((i+1).ToString(),x,204,26,white);
                    if(on==i)Spark(x+22,173,12,white);
                }
                for(int i=0;i<pattern.Count;i++)E(260+(i-(pattern.Count-1)*.5)*24,276,6,6,i<seq?"#FFF990":"#80FFFFFF",white);
                Txt(show?"看闪光顺序":"轮到你了",260,126,18,white);
            }
        }else if(game==2){
            E(gateX,gateY,16,37,null,"#FFFABA",7);E(gateX,gateY,17,38,null,"#FFB744",3);
            Spark(gateX,gateY-36,9,white);
            L(140,115,140,288,"#55FFFFFF",2);
            DrawFish(g.Fish.Count>0?g.Fish[0].Kind:0,140,hero,.56,1,elapsed*7,0,elapsed-lastHit<.5&&mark==1,false);
        }else{
            if(!paused)GameTarget("strike",65,92,390,220);
            DrawFish(g.Fish.Count>0?g.Fish[0].Kind:0,178,160,.72,1,elapsed*5,0,false,false);
            DrawFish(g.Fish.Count>1?g.Fish[1].Kind:1,342,160,.72,-1,elapsed*5,0,false,false);
            Heart(260,157,20+Sin(elapsed*3.2)*3);
            R(92,215,336,31,15,"#99557A99",white,1.5);
            R(center-BeatHalf,216,BeatHalf*2,29,12,"#36E59F",white,1.5);
            R(Signal-5,208,10,45,5,white,ink,1.3);
            Bar(134,274,252,Clamp(1-(elapsed-phaseStart)/BeatTimeout,0,1));
        }
        if(elapsed-lastHit<.36){
            R(232,99,56,26,13,mark==1?"#15AA97":"#E76666");
            Txt(mark==1?"好棒":"哎呀",260,112,14,white);
        }
        Pop();
        if(panel==10 && paused){
            R(64,91,392,222,20,"#DA21475C");
            Txt("休息一下",260,151,22,white);
            Txt("当前得分  "+score+"    ·    退出本局不结算",260,191,15,"#DDFFFF");
            GameTarget("",64,91,392,222);
            GameBtn("leave","退出本局",108,234,140,40,false);
            GameBtn("resume","继续游戏",271,234,140,40,true);
        }
    }
    void DrawTankArcade(){
        if(panel==11){
            Target("outside",0,0,520,H);
            Target("",58,78,404,250);
            DrawTankResult();return;
        }
        if(paused)Target("outside",0,0,520,H);
        d.PushClip(Geo(tank));
        R(0,36,520,68,0,"#D9FFFFFF/#00FFFFFF");
        Pop();
        Txt(games[game],62,65,18,ink,true,-1,220);
        Txt("得分  "+score,430,65,17,mint,true,1,100);
        if(!paused)Small("pause",464,75);
        Txt(paused?"已暂停 · 继续游戏或退出本局":GameHintText(),260,86,13.5,ink,true,0,390);
        PushGame();
        GameView();
        Pop();
    }
    void DrawTankResult(){
        d.PushClip(Geo(tank));
        R(0,30,520,336,0,"#38133856");
        Pop();
        R(58,82,404,250,24,"#37295864");
        R(58,78,404,250,24,"#FFFFFF/#F1FBF9",white,2);
        R(61,81,398,44,21,"#DBF7F3/#F5FCFA");
        Txt(games[game]+"   ·   "+score+" 分"+(newRecord?"   新纪录！":""),260,103,18,ink,true,0,374);
        for(int i=0;i<3;i++){
            int x=206+i*54;E(x,151,27,27,i<got?"#FFF0CC":"#EBF1F6");
            Spark(x,151,22,i<got && gameRewarded?"#F9A32B":"#B9CDD6");
        }
        if(dailyPrize){
            Txt("合计   星星 +"+(gameRewardStars+3)+"     珍珠 +"+(gameRewardPearls+g.LastWishPearls),260,195,17,mint);
            Txt("含今日心愿奖励   3 星 · "+g.LastWishPearls+" 珍珠",260,221,14,ink);
            string roundNote=!gameRewarded?"今日游戏奖励已领完":got==0?"本局达到 "+levels[game,0]+" 分可得第一颗星":
                "本局 "+got+" 星 · 成长加速 "+gameRewardCare+" 秒";
            Txt(roundNote,260,246,13,sub,false);
        }else if(gameRewarded){
            Txt("星星 +"+gameRewardStars+"     珍珠 +"+gameRewardPearls+"     成长 +"+gameRewardCare+" 秒",260,195,15.5,mint);
            Txt(got<3?"下一颗星需要 "+levels[game,got]+" 分":"三星达成！去试试其他小游戏吧",260,227,14,sub,false,0,360);
        }else{
            Txt("今日 3 次奖励已领完，本局只记录成绩",260,195,15.5,mint);
            Txt(newRecord?"新纪录已记下，明天再来领取星星与珍珠":"明天再来领取奖励，今天还可以练习破纪录",260,227,14,sub,false,0,360);
        }
        if(GuideActive){
            Btn("games","返回乐园",78,278,110,38);
            Btn("again","再来一次",196,278,110,38);
            Btn("dismiss","继续引导",314,278,128,38,true);
        }else{
            Btn("games","返回乐园",78,282,170,38);
            Btn("again","再来一次",272,282,170,38,true);
        }
    }
}
