using System;
using System.Linq;
using System.Windows;

public partial class Pool {
    // The guide is deliberately non-modal: it points at the real game and
    // only blocks clicks on the card itself. Step 0..3 are derived from real
    // progress, so buying a fish or playing a game outside the card counts.
    bool guideTestMode;
    int GuideStep {
        get {
            if(g.Fish.Count==0)return 0;
            if(g.FeedAt<=0)return 1;
            if(g.PlayAt<=0)return 2;
            if(g.Games<=0)return 3;
            return 4;
        }
    }
    bool GuideActive { get { return g.Guide==0 && (!testMode || guideTestMode); } }
    public bool ShouldShowGuideAtStart(){ return g.Guide==0; }
    void StartAtFirstRun(){ if(ShouldShowGuideAtStart())RestoreWindow(false); else StartDesktop(false); }
    void GuideChanged(){
        if(shelfView!=null)shelfView.InvalidateVisual();
        InvalidateVisual();
    }
    void FinishGuide(bool desktop){
        g.Guide=4;
        if(!Save()){g.Guide=0;return;}
        if(desktop && !testMode && layer==IntPtr.Zero)Place();
        GuideChanged();
    }
    bool GuideAction(string k){
        if(k=="guideCard")return true;
        if(!GuideActive)return false;
        if(k=="guideSkip"){g.Guide=4;Save();GuideChanged();return true;}
        if(k=="guideStay"){g.Guide=4;Save();GuideChanged();return true;}
        if(k=="guideDesktop"){FinishGuide(true);return true;}
        if(k=="guideMain"){
            int step=GuideStep;
            if(step==0){stockPage=0;Open(FishShop);return true;}
            if(step==1){Action("b0");return true;}
            if(step==2){
                var first=school.FirstOrDefault();
                if(first==null)return true;
                touched=first;start=new Point(first.X,SwimY(first));Action("fish");return true;
            }
            if(step==3){g.Day();Open(9);return true;}
            return false;
        }
        return false;
    }
    void GuideView(){
        if(!GuideActive || panel!=0 || mini || g.Clean)return;
        int step=GuideStep;
        string badge=step==4?"完成":(step+1)+" / 4";
        string title,line1,line2,primary;
        if(step==0){
            title="先挑一条喜欢的小鱼";
            line1="水族小铺里，蜜橘和海盐各只要 2 颗珍珠。";
            line2="想迎接宝宝？挑两条同种鱼，留一个空位。";
            primary="去水族小铺";
        }else if(step==1){
            title="喂它第一顿饭";
            line1="按空格、点下方按钮，或从托盘右键菜单投喂。";
            line2="今天前 3 次投喂有珍珠，之后好好吃饭也一样重要。";
            primary="现在喂一次";
        }else if(step==2){
            title="摸摸它，认识一下";
            line1="轻点小鱼，它会回头、冒爱心；再点一次看它的档案。";
            line2="每天前 5 次摸摸有珍珠，亲密度会一直留在档案里。";
            primary="摸摸它";
        }else if(step==3){
            title="去乐园玩一局";
            line1="每天前 3 局小游戏给星星、珍珠，还会帮小鱼长大。";
            line2="今日心愿也在乐园里，集齐有额外奖励。";
            primary="去泡泡乐园";
        }else{
            title="欢迎成为小家长";
            line1=g.Fish.Count==1?"再买一条同种鱼，留个空位，照顾好它们的心情。":"在鱼册里点「繁育」，可以查看下一条宝宝的进度。";
            line2="要不要把它放到桌面图标后面？随时可以从托盘找回。";
            primary="去桌面图标后";
        }
        // Sit just above the tool bar so the first fish (near the upper-middle
        // water) stays visible while the player follows the guide.
        R(58,184,404,120,22,"#241C4D66");
        R(58,180,404,120,22,"#F5FFFFFF/#F1FCFB","#D8FFFFFF",1.4);
        Target("guideCard",58,180,404,120);
        R(72,194,54,22,11,"#26BDAA/#16A696");
        Txt(badge,99,205,12,white);
        Txt(title,138,205,16.5,ink,true,-1,296);
        Txt(line1,72,232,13,sub,false,-1,378);
        Txt(line2,72,251,12.5,sub,false,-1,378);
        if(step<4){
            Btn("guideSkip","跳过",246,267,48,28);
            Btn("guideMain",primary,300,267,148,28,true);
        }else{
            Btn("guideStay","留在窗口",200,267,94,28);
            Btn("guideDesktop",primary,300,267,148,28,true);
        }
    }
}
