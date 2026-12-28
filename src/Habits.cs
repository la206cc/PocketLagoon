using System;
using System.Windows;

public partial class Garden {
    public double ShellX,ShellY;
    public void PlaceShell(double x,double y){
        if(double.IsNaN(x) || double.IsNaN(y)){ShellX=ShellY=0;return;}
        ShellY=Math.Max(98,Math.Min(310,y));
        double edge=26+Math.Max(Pool.GlassInset(Tank,ShellY-23),Pool.GlassInset(Tank,ShellY+17));
        ShellX=Math.Max(edge,Math.Min(520-edge,x));
    }
}

public partial class Pool {
    Swimmer collector,thinking;
    double nextThought,thoughtAt;
    string thought;
    readonly string[] thoughts={"好开心","歇一会","吃饱啦","一起玩","好奇呀","长大啦","去探险","找珍珠"};
    void ResetHabits(){
        collector=thinking=null;nextThought=t+Rnd(12,28);thought=null;
        hoverToy=-1;Array.Clear(playingUntil,0,playingUntil.Length);
        Array.Clear(greetUntil,0,greetUntil.Length);
    }
    void UpdateHabits(){
        if(panel!=0 || g.Clock<g.BonusAt+12 || t<feedEnd || pearlWait>0)collector=null;
        else{
            Point pearl=Gift;
            if(collector==null || !school.Contains(collector)){
                double best=double.MaxValue;
                collector=null;
                foreach(var s in school)if(s.F.Adult){
                    double gap=Distance(s.X,s.Y,pearl);
                    if(gap<best){best=gap;collector=s;}
                }
            }
            if(collector!=null){
                // Test against the swimming body, including its reach at the glass edges.
                double gap=Distance(collector.X,collector.Y,pearl);
                if(gap<17+27*collector.Scale){
                    var helper=collector;helper.Happy=t+1.5;helper.Mouth=t+.45;
                    helper.Until=t;helper.RestUntil=0;
                    Action("gift");
                    if(visitor<0 && g.Pearls<Garden.PearlLimit)Say(helper.F.Name+" 帮你捡到了珍珠  +1",1.9);
                }
            }
        }
        if(thinking!=null && (t>=thoughtAt+2.8 || !school.Contains(thinking) || panel!=0))thinking=null;
        if(t<nextThought || panel!=0 || school.Count==0 || t<toastEnd || pending || g.Quiet || hover=="fish")return;
        // Prefer fish asking for care. Rotate among them so one hungry fish
        // cannot crowd out all the other residents' requests.
        int offset=rand.Next(school.Count);
        var pick=school[offset];
        for(int i=0;i<school.Count;i++){
            var candidate=school[(offset+i)%school.Count];
            if(g.MoodOf(candidate.F)>=Feeling.Low){pick=candidate;break;}
        }
        Feeling mood=g.MoodOf(pick.F);
        int kind=pick==collector?7:t<pick.Happy?0:t<pick.RestUntil?1:
            pick.Ate && t<feedEnd+10?2:t<pick.Interest && pick.Mood!=0?3:
            pick.Drive>1.18?6:pick.F.Adult && pick.F.Generation>1 && rand.Next(4)==0?5:4;
        if(thoughts[kind]==thought)kind=kind==4?6:4;
        thinking=pick;thoughtAt=t;
        thought=mood==Feeling.Neglected?"饿了，陪陪我":mood==Feeling.Hungry?"肚子饿啦":
            mood==Feeling.Lonely?"想你陪我":mood==Feeling.Low?
            (pick.F.LastMeal<=pick.F.LastContact?"想吃点东西":"想你啦"):
            mood==Feeling.Cheerful?(pick.F.LastMeal>=pick.F.LastContact?"吃饱啦":"好开心"):thoughts[kind];
        nextThought=t+(mood>=Feeling.Low?Rnd(24,44):Rnd(45,85));
    }
    void DrawThought(){
        if(thinking==null || panel!=0 || g.Quiet || hover=="fish" || t<toastEnd)return;
        double age=t-thoughtAt;
        if(age<0 || age>=2.8)return;
        double x=Clamp(thinking.X,83,437);
        double y=SwimY(thinking)-41*thinking.Scale-18-3*age;
        if(y<90)y=SwimY(thinking)+41*thinking.Scale+21;
        if(CoveredByIcon(x,y))return;
        Op(Math.Min(age*4,(2.8-age)*2.5));T(x,y);double s=mini?1.19:1;S(s,s);
        double side=y<SwimY(thinking)?1:-1;
        E(-6,side*16,2.4,2.4,"#DAFFFFFF");E(-1,side*13,3,3,"#DAFFFFFF");
        bool sad=g.MoodOf(thinking.F)>=Feeling.Low;
        double half=Math.Max(39,thought.Length*6.8+19);
        R(-half,-12,half*2,25,12.5,sad?"#FFF1DF":"#EDFFFFFF","#EBFFFFFF",1);
        if(sad){
            double cx=-half+14;
            E(cx,0,8,8,"#FFCE87");
            E(cx-3,-2,1,1,"#905135");E(cx+3,-2,1,1,"#905135");
            L(cx-3,4,cx,2,"#905135",1.4);L(cx,2,cx+3,4,"#905135",1.4);
        }
        else if(thought==thoughts[1])Txt("z", -25,0,16,"#8371C9");
        else if(thought==thoughts[0] || thought==thoughts[3])Heart(-24,0,7);
        else if(thought==thoughts[7])Pearl(-24,0,6);
        else Spark(-24,0,8,"#FFAF33");
        Txt(thought,9,0,13,sad?"#8D492D":"#37647B");Pop(3);
    }
    void WallpaperMark(){
        // Part of the existing click-through image, never a separate window.
        Op(.52);T(432,55);
        R(-37,-10,74,20,10,"#6323657C","#B3FFFFFF",.85);
        R(-29,-5,13,9,1.6,null,white,1.35);
        L(-22.5,4,-22.5,6,white,1);L(-26,6,-19,6,white,1);
        Txt("互动壁纸",8,0,10.5,white);
        Pop(2);
    }
    Point shellStart;
    bool shellMoving;
    void DragShell(Point p){
        if(!shellMoving && (p-start).Length<3)return;
        shellMoving=true;
        Point dest=shellStart+(p-start);
        g.PlaceShell(dest.X,dest.Y);
        schoolFrame=null;Cursor=System.Windows.Input.Cursors.SizeAll;
    }
}
