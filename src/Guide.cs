using System;

public partial class Pool {
    // Care and game progress survives a restart, without modifying daily rewards.
    // The first step reflects the actual tank, including on a replay.
    bool guideTestMode,guideFolded;
    int GuideStep {
        get {
            if(g.Fish.Count==0)return 0;
            if((g.GuideTasks&Garden.GuideFed)==0)return 1;
            if((g.GuideTasks&Garden.GuidePetted)==0)return 2;
            return (g.GuideTasks&Garden.GuidePlayed)==0?3:4;
        }
    }
    bool GuideActive { get { return g.Guide==0 && (!testMode || guideTestMode); } }
    bool GuideVisible {get{return GuideActive && panel==0 && layer==IntPtr.Zero && !mini && !g.Clean && !guideFolded;}}
    bool GuideFocusFish {get{return GuideVisible && (GuideStep==2 || school.Count==1);}}
    public bool ShouldShowGuideAtStart(){return g.Guide==0;}
    void StartAtFirstRun(){
        if(!ShouldShowGuideAtStart()){StartDesktop(false);return;}
        g.Mini=false;RestoreWindow(false);
    }
    void FinishGuide(bool desktop){
        g.Guide=4;
        if(!Save()){g.Guide=0;return;}
        guideFolded=false;
        if(desktop && !testMode && layer==IntPtr.Zero)Place();
        RefreshShelf();
    }
    bool GuideAction(string k){
        if(k=="guideOpen" && panel==SettingsPage){
            if(g.Guide!=0 && GuideStep==4)g.GuideTasks=0;
            g.Guide=0;guideFolded=false;
            resumeDock=0;g.Desktop=0;g.Clean=false;g.Mini=false;
            ClosePanel();Resize();return true;
        }
        if(!GuideActive || panel!=0)return false;
        if(k=="guideCard")return true;
        if(k=="guideFold"){guideFolded=!guideFolded;RefreshShelf();return true;}
        if(k=="guideSkip" || k=="guideStay"){FinishGuide(false);return true;}
        if(k=="guideMatch" && GuideStep==4 && SingleStockKind>=0){
            FinishGuide(false);
            if(!GuideActive)Action("match");
            return true;
        }
        if(k=="guideDesktop" && GuideStep==4){FinishGuide(true);return true;}
        // Distinct targets prevent a press from completing a different step on release.
        if(k=="guideShop" && GuideStep==0){Action("shop");return true;}
        if(k=="guidePet" && GuideStep==2 && school.Count>0){
            touched=school[0];Action("fish");touched=null;return true;
        }
        if(k=="guideGames"){Action("games");return true;}
        return false;
    }
    static readonly string[] guideLabels={"挑鱼","喂食","摸摸","乐园"};
    void GuideView(){
        if(!GuideActive || panel!=0 || mini || g.Clean)return;
        int step=GuideStep;
        if(guideFolded){
            Btn("guideFold",step==4?"引导完成 ›":"引导 "+(step+1)+"/4  ›",350,190,107,31,true);
            return;
        }
        string title,hint,button,action;
        if(step==0){
            if(g.Pearls>=Garden.FishPrices[0]){
                title="挑一条小鱼，住进新家";
                hint="你有 "+g.Pearls+" 颗珍珠。蜜橘和海盐各 2 颗，点价格再确认。";
                button="去水族小铺";action="guideShop";
            }else if(g.GamePrizesToday<Garden.DailyGamePrizes){
                title="先攒够 2 颗珍珠";hint="空缸也能玩乐园，试试戳金色泡泡赚珍珠。";
                button="去乐园";action="guideGames";
            }else{
                title="还差 "+(Garden.FishPrices[0]-g.Pearls)+" 颗珍珠";
                hint="今天的游戏奖励已领完。每 5 分钟攒 1 颗，也可以点珍珠泡泡。";
                button="先看看鱼";action="guideShop";
            }
        }else if(step==1){
            title="给"+Garden.Styles[g.Fish[0].Kind]+"「"+g.Fish[0].Name+"」开饭";
            hint=g.IgnorePointer?"已关闭鼠标感应，按空格喂食。每天前 3 次有珍珠。":
                TrialDuck?"在小鸭上停留 1.25 秒。体验结束后，可去「装饰」放玩具。":
                "鼠标停在水面玩具上 1.25 秒，等圆环填满。每天前 3 次有珍珠。";
            button=g.Clock<g.FeedAt?Garden.Duration(g.FeedAt-g.Clock)+" 后可喂":g.IgnorePointer?"空格键喂食":"也可按空格喂食";action=null;
        }else if(step==2){
            title="和"+g.Fish[0].Name+"打个招呼";
            hint="点一下白圈里的小鱼，双击可看档案。也可以点「摸摸小鱼」。";
            button="摸摸小鱼";action="guidePet";
            if(school.Count>0){
                var s=school[0];double y=SwimY(s);
                if(y<180)E(s.X,y,39*s.Scale+10,27*s.Scale+10,null,"#DEFFFFFF",1.8+Sin(t*4)*.55);
            }
        }else if(step==3){
            title="去乐园玩完一局";
            hint=g.Games==0?"推荐「珍珠泡泡」 · 点第一颗金泡开始，玩满 18 秒即可。":"推荐「珍珠泡泡」 · 点金泡，避开紫泡，玩满 18 秒即可。";
            button="去乐园";action="guideGames";
        }else{
            title="小鱼安家啦";
            hint=SingleStockKind>=0?"再养一条鱼，留一个空位等宝宝。只有跨种繁育能出隐藏款。":
                "在鱼册查看繁育进度。双击托盘小鱼，随时回到窗口。";
            button="去桌面图标后";action="guideDesktop";
        }

        R(55,191,410,119,21,"#301D5066");
        R(55,187,410,119,21,"#FAFFFFFF/#F0FCF9",white,1.5);
        Target("guideCard",55,187,410,119);
        for(int i=0;i<4;i++){
            bool done=i==0?g.Fish.Count>0:(g.GuideTasks&(1<<(i-1)))!=0;
            double x=72+76*i;
            if(i>0)L(x-21,205,x-5,205,"#C8E7E5",1.8);
            E(x+8,205,8,8,done?mint:i==step?"#FFB44C":"#E0EEEF");
            if(done){L(x+4,205,x+7,208,white,1.7);L(x+7,208,x+12,202,white,1.7);}
            else Txt((i+1).ToString(),x+8,205,11,i==step?white:sub);
            Txt(guideLabels[i],x+21,205,12.5,done?mint:i==step?ink:sub,true,-1);
        }
        Target("guideFold",390,190,63,30);
        Txt("收起",424,205,13,hover=="guideFold"?mint:sub);
        Txt(title,73,231,17,ink,true,-1,374);
        Txt(hint,73,252,12.5,sub,false,-1,374);
        if(step<4)Btn("guideSkip","结束引导",72,267,94,30);
        else{
            if(SingleStockKind>=0)Btn("guideMatch","找新伙伴",72,267,104,30,true);
            Btn("guideStay","留在窗口",186,267,103,30);
        }
        if(action==null)Txt(button,445,282,13,mint,true,1);
        else Btn(action,button,298,267,149,30,step<4 || SingleStockKind<0);
    }
}
