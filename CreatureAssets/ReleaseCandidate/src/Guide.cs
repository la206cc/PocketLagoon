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
            if((g.GuideTasks&Garden.GuidePlayed)==0)return 3;
            return (g.GuideTasks&Garden.GuideDesktop)==0?4:5;
        }
    }
    bool GuideActive { get { return g.Guide==0 && (!testMode || guideTestMode); } }
    bool GuideVisible {get{return GuideActive && panel==0 && layer==IntPtr.Zero && !mini && !g.Clean && !guideFolded;}}
    bool GuideFocusFish {get{return GuideVisible && (GuideStep==2 || (school.Count==1 && GuideStep<5));}}
    public bool ShouldShowGuideAtStart(){return g.Guide==0;}
    void StartAtFirstRun(){
        if(!ShouldShowGuideAtStart()){StartDesktop(false);return;}
        g.Mini=false;RestoreWindow(false);
    }
    void FinishGuide(bool desktop){
        g.Guide=4;
        if(!Save()){g.Guide=0;return;}
        guideFolded=false;
        if(desktop && !testMode && layer==IntPtr.Zero){
            Place(true);
            if(layer!=IntPtr.Zero && tray!=null && !integrationTest)
                tray.ShowBalloonTip(4500,"泡泡小缸","双击 Windows 右下角托盘里的小鱼图标，可随时恢复互动窗口。",System.Windows.Forms.ToolTipIcon.Info);
        }
        RefreshShelf();
    }
    bool GuideAction(string k){
        if(k=="guideOpen" && panel==SettingsPage){
            if(g.Guide!=0 && GuideStep>=4)g.GuideTasks=0;
            g.Guide=0;guideFolded=false;
            resumeDock=0;g.Desktop=0;g.Clean=false;g.Mini=false;
            ClosePanel();Resize();return true;
        }
        if(k=="guideSkipGame" && GuideActive && GuideStep==3 && (panel==0 || panel==9)){
            g.GuideTasks|=Garden.GuidePlayed;
            if(!Save()){g.GuideTasks&=~Garden.GuidePlayed;return true;}
            if(panel!=0)ClosePanel();
            Say("已跳过游戏，继续引导");
            return true;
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
        if(k=="guideDeskSetup" && GuideStep==4){
            g.GuideTasks|=Garden.GuideDesktop;
            if(!Save()){g.GuideTasks&=~Garden.GuideDesktop;return true;}
            RefreshShelf();return true;
        }
        if(k=="guideDesktop" && GuideStep==5){FinishGuide(true);return true;}
        // Distinct targets prevent a press from completing a different step on release.
        if(k=="guideShop" && GuideStep==0){Action("shop");return true;}
        if(k=="guidePet" && GuideStep==2 && school.Count>0){
            touched=school[0];Action("fish");touched=null;return true;
        }
        if(k=="guideGames"){Action("games");return true;}
        return false;
    }
    static readonly string[] guideLabels={"挑鱼","喂食","摸摸","乐园","桌面"};
    void GuideProgress(int step,double y){
        for(int i=0;i<guideLabels.Length;i++){
            bool done=i==0?g.Fish.Count>0:i==4?(g.GuideTasks&Garden.GuideDesktop)!=0:(g.GuideTasks&(1<<(i-1)))!=0;
            double x=66+68*i;
            if(i>0)L(x-21,y,x-5,y,"#C8E7E5",1.8);
            E(x+8,y,8,8,done?mint:i==step?"#FFB44C":"#E0EEEF");
            if(done){L(x+4,y,x+7,y+3,white,1.7);L(x+7,y+3,x+12,y-3,white,1.7);}
            else Txt((i+1).ToString(),x+8,y,11,i==step?white:sub);
            Txt(guideLabels[i],x+21,y,12.5,done?mint:i==step?ink:sub,true,-1);
        }
    }
    void GuideView(){
        if(!GuideActive || panel!=0 || mini || g.Clean)return;
        int step=GuideStep;
        if(guideFolded){
            Btn("guideFold",step==5?"桌面提醒 5/5 ›":step==4?"最后一步 4/5 ›":"引导 "+(step+1)+"/5  ›",342,190,115,31,true);
            return;
        }
        if(step==5){GuideDesktopView();return;}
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
            hint=SingleStockKind>=0?"再养一条鱼，留一个空位等宝宝。宝宝都是稀有小鱼。":
                "在鱼册查看繁育进度。双击托盘小鱼，随时回到窗口。";
            button="下一步：桌面";action="guideDeskSetup";
        }

        R(55,191,410,119,21,"#301D5066");
        R(55,187,410,119,21,"#FAFFFFFF/#F0FCF9",white,1.5);
        Target("guideCard",55,187,410,119);
        GuideProgress(step,205);
        Target("guideFold",390,190,63,30);
        Txt("收起",424,205,13,hover=="guideFold"?mint:sub);
        Txt(title,73,231,17,ink,true,-1,374);
        Txt(hint,73,252,12.5,sub,false,-1,374);
        if(step<4){
            Btn("guideSkip","结束引导",72,267,94,30);
            if(step==3)Btn("guideSkipGame","跳过游戏",180,267,104,30);
        }
        else if(step==4){
            if(SingleStockKind>=0)Btn("guideMatch","找新伙伴",72,267,104,30);
            Btn("guideStay","留在窗口",186,267,103,30);
        }
        if(action==null)Txt(button,445,282,13,mint,true,1);
        else Btn(action,button,298,267,149,30,step<4 || step==4);
    }
    void GuideDesktopView(){
        R(55,151,410,159,21,"#301D5066");
        R(55,147,410,159,21,"#FAFFFFFF/#F0FCF9",white,1.5);
        Target("guideCard",55,147,410,159);
        GuideProgress(5,168);
        Target("guideFold",390,150,63,30);
        Txt("收起",424,165,13,hover=="guideFold"?mint:sub);
        Txt("去桌面之前，记住两件事",73,194,17,ink,true,-1,374);
        R(73,210,374,27,13.5,"#E8F8F5");
        Txt("1  收起按钮后：在鱼缸上双击鼠标右键显示按钮",84,223.5,12.5,ink,true,-1,352);
        R(73,242,374,27,13.5,"#FFF5DD");
        Txt("2  互动壁纸模式：双击 Windows 右下角托盘小鱼恢复窗口",84,255.5,12.5,"#7B5420",true,-1,352);
        Btn("guideStay","留在窗口",72,274,103,27);
        Btn("guideDesktop","进入互动壁纸模式",288,274,159,27,true);
    }
}
