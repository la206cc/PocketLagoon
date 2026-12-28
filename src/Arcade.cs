using System;
using System.Windows;
using System.Windows.Media;
using System.Collections.Generic;

public partial class Pool {
    static string[] games={"珍珠泡泡","珊瑚回声","穿越光环","心跳合拍"};
    static string[] tips={"戳金泡，避开紫泡","记住闪光顺序","上下移动带鱼钻圈","指针入绿区时点击"};
    static string[] pads={"#FF8575","#56C36F","#4D9FF1","#AC73EC"};
    static int[,] levels={{5,11,18},{3,12,25},{2,5,8},{3,6,9}};
    List<int> pattern=new List<int>();
    class Orb {public double X,Y,V;public bool Good;}
    List<Orb> orbs=new List<Orb>();
    int game,score,got,seq,tries,round,lit,mark;
    double elapsed,phaseStart,spawn,lastHit,gateX,gateY,hero,center;
    bool newRecord,dailyPrize,gameRewarded;
    int gameRewardStars,gameRewardPearls;
    double gameRewardCare;
    double Signal {get{return 260+158*Sin((elapsed-phaseStart)*(2.8+round*.23)-1.57);}}
    void StartGame(int index){
        Open(10);game=index;score=seq=round=0;tries=2;lit=-1;elapsed=0;spawn=0;phaseStart=0;lastHit=-2;
        gameRewarded=false;gameRewardStars=gameRewardPearls=0;gameRewardCare=0;
        orbs.Clear();pattern.Clear();hero=205;mark=0;
        for(int i=0;i<3;i++)pattern.Add(rand.Next(4));
        gateX=455;gateY=Rnd(149,269);center=Rnd(145,380);
    }
    void Finish(){
        if(panel!=10 || paused)return;
        g.Day();
        got=score>=levels[game,2]?3:score>=levels[game,1]?2:score>=levels[game,0]?1:0;
        newRecord=score>g.Best[game];g.Best[game]=Math.Max(score,g.Best[game]);
        g.Games++;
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
        if(panel!=10 || paused)return;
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
            Point local=PanelLocal(testMode?mouse:shelfView.Pointer);
            if(local.X>=60 && local.X<460 && local.Y>=75 && local.Y<=355)
                hero+=(Clamp(local.Y,117,292)-hero)*Math.Min(1,dt*10);
            gateX-=dt*(162+round*14);
            if(gateX<=140){
                bool pass=Math.Abs(hero-gateY)<=32;Pulse(pass);if(pass)score++;
                gateX=455;gateY=Rnd(140,272);
                if(++round==10)Finish();
            }
        }
        if(game==3 && elapsed-phaseStart>2.75)Beat(false);
    }
    void Beat(bool success){
        if(success)score++;
        Pulse(success);phaseStart=elapsed;center=Rnd(149,372);
        if(++round>=10)Finish();
    }
    void GameInput(string id){
        if(game==0 && id=="arena"){
            for(int i=orbs.Count-1;i>=0;i--){
                var b=orbs[i];
                if(Distance(b.X,b.Y,PanelLocal(start))>25)continue;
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
        if(game==3 && id=="strike" && elapsed-phaseStart>.27)Beat(Math.Abs(Signal-center)<32);
    }
    void GamesPanel(){
        Btn("decor","造景  ·  "+g.Pearls+" 珍珠",267,44,140,34,true);
        for(int i=0;i<4;i++){
            int x=66+(i%2)*197,y=94+(i/2)*84;string id="play"+i;
            Target(id,x,y,189,77);
            R(x,y,189,77,15,hover==id?"#D5F6E9":new[]{"#FFF2D7","#ECF0FF","#DCF7FC","#FFEAF1"}[i],white,1.4);
            if(i==0){Bubble(x+30,y+36,20);Pearl(x+30,y+36,13);}
            if(i==1)for(int j=0;j<4;j++)E(x+21+j%2*18,y+28+j/2*18,8,8,pads[j],white,1.2);
            if(i==2){E(x+31,y+38,11,24,null,"#FFB355",4);DrawFish(10,x+34,y+38,.4,1,t*4,0,false,false);}
            if(i==3)Heart(x+30,y+36,19+2*Sin(t*5));
            Txt(games[i],x+57,y+18,16,ink,true,-1);
            Txt(tips[i],x+57,y+40,13,sub,false,-1);
            Txt("最佳  "+g.Best[i],x+57,y+60,12,mint,true,-1);
        }
        Txt("今日游戏奖励  "+Math.Min(g.GamePrizesToday,Garden.DailyGamePrizes)+" / "+Garden.DailyGamePrizes+" 局",260,263,12,mint,true,0);
        Txt("今日心愿",72,282,16,ink,true,-1);
        Txt(g.Marks==7?"已收下 3 星和 6 珍珠":"集齐奖励  3 星 + 6 珍珠",444,282,13,coral,true,1);
        string[] tasks={"喂一次鱼","摸摸小鱼","玩完一局"};
        for(int i=0;i<3;i++){
            int x=70+i*128;bool done=(g.Marks&(1<<i))!=0;
            R(x,302,119,39,17,done?"#D4F5EB":"#EBF1F5");
            E(x+20,322,8,8,done?mint:white,done?mint:"#95ABB3");
            if(done){L(x+16,322,x+19,325,white,2);L(x+19,325,x+24,318,white,2);}
            Txt(tasks[i],x+69,322,14,done?mint:sub);
        }
    }
    void GameView(){
        Txt("得分  "+score,399,61,17,mint,true,1);
        R(65,92,390,220,19,"#20486C");
        d.PushClip(new RectangleGeometry(new Rect(65,92,390,220),19,19));
        Op(.7);d.DrawImage(WaterScene(g.Habitat),new Rect(65,92,390,220));Pop();
        R(65,92,390,220,0,"#56133856");
        string hint=tips[game];
        if(game==0){
            if(!paused)Target("arena",65,92,390,220);
            foreach(var o in orbs){
                Bubble(o.X,o.Y,24);
                if(o.Good)Pearl(o.X,o.Y,16);
                else{E(o.X,o.Y,16,16,"*#D69BFF/#7C4ABD",white);L(o.X-5,o.Y-5,o.X+5,o.Y+5,white,3);L(o.X+5,o.Y-5,o.X-5,o.Y+5,white,3);}
            }
            hint="剩余 "+Math.Ceiling(18-elapsed)+" 秒   ·   金色 +1    紫色 −1";
        }else if(game==1){
            double since=elapsed-phaseStart-.45;
            bool show=since<pattern.Count*.66+.1;
            int idx=(int)(since/.66);
            int on=show?(since>=0 && idx<pattern.Count && since%.66<.46?pattern[idx]:-1):elapsed-lastHit<.23?lit:-1;
            for(int i=0;i<4;i++){
                int x=128+88*i;
                if(!paused)Target("pad"+i,x-39,155,78,102);
                if(on==i)E(x,205,42,42,"#FFFFB2",white,2);
                E(x,205,34,34,pads[i],white,on==i?5:1.8);
                Txt((i+1).ToString(),x,204,26,white);
                if(on==i)Spark(x+22,173,12,white);
            }
            for(int i=0;i<pattern.Count;i++)E(260+(i-(pattern.Count-1)*.5)*24,276,6,6,i<seq?"#FFF990":"#80FFFFFF",white);
            Txt(show?"看闪光顺序":"轮到你了",260,126,18,white);
            hint="第 "+(pattern.Count-2)+" / 5 轮   ·   "+(show?"记住亮起的顺序":"按相同顺序点彩珠")+"   ·   剩余 "+tries+" 次机会";
        }else if(game==2){
            E(gateX,gateY,16,37,null,"#FFFABA",7);E(gateX,gateY,17,38,null,"#FFB744",3);
            Spark(gateX,gateY-36,9,white);
            L(140,115,140,288,"#55FFFFFF",2);
            DrawFish(g.Fish.Count>0?g.Fish[0].Look:0,140,hero,.56,1,elapsed*7,0,elapsed-lastHit<.5&&mark==1,false);
            hint="第 "+(round+1)+" / 10 圈   ·   在水中上下移动鼠标，带鱼钻圈";
        }else{
            if(!paused)Target("strike",65,92,390,220);
            DrawFish(g.Fish.Count>0?g.Fish[0].Look:0,178,160,.72,1,elapsed*5,0,false,false);
            DrawFish(g.Fish.Count>1?g.Fish[1].Look:1,342,160,.72,-1,elapsed*5,0,false,false);
            Heart(260,157,20+Sin(elapsed*6)*3);
            R(92,215,336,31,15,"#99557A99",white,1.5);
            R(center-32,216,64,29,12,"#36E59F",white,1.5);
            R(Signal-5,208,10,45,5,white,ink,1.3);
            Bar(134,274,252,Clamp(1-(elapsed-phaseStart)/2.75,0,1));
            hint="第 "+(round+1)+" / 10 拍   ·   指针到绿色区域时点击水面或按空格";
        }
        if(elapsed-lastHit<.36){
            R(232,99,56,26,13,mark==1?"#15AA97":"#E76666");
            Txt(mark==1?"好棒":"哎呀",260,112,14,white);
        }
        Pop();Txt(hint,260,338,14,ink,true,0,392);
    }
    void GameResult(){
        Txt(games[game]+"   ·   "+score+" 分"+(newRecord?"   新纪录！":""),260,110,19);
        for(int i=0;i<3;i++){
            int x=185+i*75;E(x,164,29,29,i<got?"#FFF0CC":"#EBF1F6");
            Spark(x,164,23,i<got && gameRewarded?"#F9A32B":"#B9CDD6");
        }
        if(gameRewarded){
            Txt("星星 +"+gameRewardStars+"     珍珠 +"+gameRewardPearls+"     成长 +"+gameRewardCare+" 秒",260,219,16,mint);
            Txt(dailyPrize?"今日心愿达成，额外获得 3 星和 "+g.LastWishPearls+" 珍珠":got<3?"下一颗星需要 "+levels[game,got]+" 分":"三星达成！去试试其他小游戏吧",260,259,15,sub);
        }else{
            Txt("今日 3 次奖励已领完，本局只记录成绩",260,219,16,mint);
            Txt(dailyPrize?"今日心愿达成，额外获得 3 星和 "+g.LastWishPearls+" 珍珠":newRecord?"新纪录已记下，明天再来领取星星与珍珠":"明天再来领取奖励，今天还可以练习破纪录",260,259,15,sub,false,0,388);
        }
        Btn("games","返回乐园",73,302,172,42);Btn("again","再来一次",270,302,174,42,true);
    }
}
