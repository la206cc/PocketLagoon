using System;
using System.Windows;
using System.Windows.Media;
using System.Runtime.InteropServices;

public partial class Pool {
    [StructLayout(LayoutKind.Sequential)]
    struct ScreenPoint {public int X,Y;}
    [DllImport("user32.dll")]
    static extern bool GetCursorPos(out ScreenPoint point);
    Point finger=new Point(-900,-900),lastFinger=new Point(-900,-900);
    double nearUntil,caressAt,moveTime;
    bool nearby;
    static string[] tempers={"好奇","慢热","活泼","黏人"};
    int Temper(Pet f){return (f.Id-1)%4;}
    void Sense(){
        if(layer!=IntPtr.Zero){if(!DesktopPointer()){nearby=false;nearUntil=0;return;}}
        if(g.IgnorePointer || panel!=0 || dragging){nearby=false;return;}
        if(!testMode && layer==IntPtr.Zero){
            ScreenPoint p;
            if(!IsVisible || PresentationSource.FromVisual(this)==null || !GetCursorPos(out p)){nearby=false;return;}
            finger=PointFromScreen(new Point(p.X,p.Y));
        }
        double gap=Distance(Clamp(finger.X,15,505),Clamp(finger.Y,22,355),finger)*zoom;
        bool moved=(lastFinger-finger).Length>2;
        if(moved){lastFinger=finger;moveTime=t;}
        if(gap>125){nearby=false;nearUntil=0;return;}
        if(moved)nearUntil=t+4.6;
        nearby=t<nearUntil;
    }
    // Decide once per invitation. Mood 0 ignores, 1 follows, 2 watches, 3 circles.
    int lastCue;
    double rethinkAt;
    void ChooseResponses(int cue){
        lastCue=cue;
        if(cue==0 || school.Count==0)return;
        rethinkAt=t+Rnd(4.6,7.4);
        int lead=-1,active=0;
        double best=-1;
        for(int i=0;i<school.Count;i++){
            var s=school[i];
            int trait=Temper(s.F);
            double interest=(trait==1?.46:trait==3?.88:trait==2?.74:.67)
                +Math.Min(.08,s.F.Love*.002)-(school.Count>5?.14:0)-(s.RestUntil>t?.38:0);
            double roll=rand.NextDouble();
            s.Mood=roll>interest?0:rand.NextDouble()<(trait==1?.46:.13)?2:
                rand.NextDouble()<(trait==2?.52:.19)?3:1;
            s.Greet=t+Rnd(.08,trait==1?1.54:trait==3?.35:.85);
            s.Interest=s.Greet+Rnd(trait==3?3.5:1.3,trait==0?4.1:6.7);
            s.Angle=Rnd(0,Math.PI*2);s.Radius=Rnd(.76,1.3);
            s.NewGreeting=true;
            if(s.Mood==1 || s.Mood==3)active++;
            double weight=interest*rand.NextDouble();
            if(weight>best){best=weight;lead=i;}
        }
        // Keep one quick response even when the rest of the school is distracted.
        if(active==0){
            school[lead].Mood=1;
        }else{
            int n=rand.Next(active);
            for(int i=0;i<school.Count;i++){
                if((school[i].Mood==1 || school[i].Mood==3) && n--==0){lead=i;break;}
            }
        }
        if(active==school.Count && school.Count>=4)school[(lead+1+rand.Next(school.Count-1))%school.Count].Mood=0;
        var first=school[lead];
        first.Greet=t+Rnd(.04,.23);first.Interest=rethinkAt+.1;first.Radius=.82;
    }
    bool Approach(Swimmer s,int cue,ref double tx,ref double ty,ref double pace){
        if(cue==0 || s.Mood==0 || t<s.Greet || t>s.Interest)return false;
        int trait=Temper(s.F);
        Point target=cue==2?tap:finger;
        double age=t-s.Greet;
        double theta=s.Angle+age*(s.Mood==3?1.96:.48);
        double radius=s.Radius*(s.Mood==2?117:s.Mood==3?54:trait==3?20:trait==1?45:32);
        double offset=s.Mood==2?(target.X>s.X?-radius:radius):Cos(theta)*radius;
        tx=Clamp(target.X+offset,63,457);
        ty=Clamp(target.Y+Sin(theta)*radius*.76+6*Sin(s.Phase*.65),103,275);
        pace=(s.Mood==2?45:trait==1?81:trait==2?151:117)*(.90+.10*s.Drive)+Math.Min(20,s.F.Love*.35);
        if(s.NewGreeting){
            s.NewGreeting=false;
            if(t>s.BubbleAt && s.Mood!=2 && rand.Next(3)==0){
                Burst(s.X,s.Y-13*s.Size,1,rand.Next(1,4));s.BubbleAt=t+4;
            }
        }
        if(s.Mood==2)return true;
        double dist=Distance(s.X,s.Y,target);
        if(cue==1 && dist<95 && t>s.BubbleAt && age>.5){
            Burst(s.X,s.Y-18,1,2);s.BubbleAt=t+6;s.Happy=t+.8;
        }
        if(cue==1 && dist<48*s.Size && t>caressAt && t-moveTime<.24 && age>.38){
            s.Happy=t+1.1;s.Dance=t+1.1;caressAt=t+2.4;
            Burst(s.X,s.Y-20,0,3);
            PetShow(s);
            if(g.Play(s.F))Daily(2);
        }
        return true;
    }
    void Daily(int bit){
        if(g.Wish(bit)){Say("今日心愿完成！  星星 +3   珍珠 +"+g.LastWishPearls,4);Burst(260,195,2,12);}
    }
    static double Tempo(int k){
        switch(k){case 10:return 1.42;case 11:return .73;case 12:return .82;case 13:return .92;case 14:return .86;case 15:return .8;case 16:return .68;case 17:return 1.15;case 18:return 1.2;case 19:return .77;case 20:return .66;case 21:return .84;case 22:return 1.27;case 23:return .71;case 24:return .67;case 25:return .83;case 26:return .8;case 27:return .63;case 28:return 1.05;case 29:return .91;case 30:return 1.36;case 31:return .79;
            case 32:return 1.08;case 33:return .93;case 34:return .62;case 35:return 1.13;
            case 36:return .76;case 37:return 1.21;case 38:return .87;case 39:return .69;
            case 40:return .62;case 41:return .78;case 42:return 1.17;case 43:return 1.28;case 44:return .87;
            case 45:return .72;case 46:return 1.15;case 47:return .52;case 48:return .59;case 49:return 1.08;
            case 50:return .82;case 51:return .91;case 52:return .74;}
        return 1;
    }
}
