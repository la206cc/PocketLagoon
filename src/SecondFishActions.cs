using System;
using System.Windows;

public partial class Pool {
    static readonly string[] secondHello={
        "玻璃这边，有个吻","花瓣数过了，都给你","小声点，梦还没吃完","它也在学我抬头！",
        "云缝里有光了","你看，尾巴也亮了","眼泪也可以是礼物","你来了，我就不怕黑",
        "先别动…是你呀","嘘，脚步放轻","帮我按住这声…嗝","别碰尾尖！嘻嘻","也摸摸我嘛",
        "你靠过来，我撑着","你听，是海在跟唱","咦，你也在梦里？","借你一根手指挡挡","你要牵两只哦",
        "准时见面，加一分","你回头，我就在","只掀一点给你看"
    };
    static readonly string[] secondIdle={
        "隔着玻璃也想抱抱","这朵刚刚开","枕头游哪儿去了","谁的额头更亮？",
        "借我一小片晴天","我把晚霞穿上了","海水也有点咸","天黑了，靠近点",
        "这里没有长脖子","六只脚，都没出声","泡泡从哪儿冒的？","水流也会挠人","哼，我才没数呢",
        "这块沙子有点重","调儿先游走了","发了好长一个呆","那片叶子能遮住我","你左边，我右边",
        "等最后一粒沙","这次我先挥尾巴","有些话会透光"
    };
    string PersonalLine(Pet f,bool touch){
        if(f.Kind<32)return voices[f.Kind];
        if(touch)return secondHello[f.Kind-32];
        if(f.Kind==37 && g.MoodOf(f)<Feeling.Low)return secondIdle[5];
        if(f.Kind==39 && !NightWater)return "太阳走了叫醒我";
        return rand.Next(2)==0?voices[f.Kind]:secondIdle[f.Kind-32];
    }
    bool NightWater {get{
        int hour=DateTime.Now.Hour;
        return hour>=19 || hour<6 || g.Light==1 || g.Light==3;
    }}
    const double ShowTime=4.2;
    double previewEnd;
    void BeginShow(Swimmer s){
        s.ShowUntil=t+ShowTime;
        s.ShowLook=s.F.Kind;
        s.Marked=false;
    }
    double ShowAge(Swimmer s){
        return s.ShowLook==s.F.Kind && s.ShowUntil>t?Math.Max(0,1-(s.ShowUntil-t)/ShowTime):-1;
    }
    void PetShow(Swimmer s){
        int k=s.F.Kind;
        if(k<32 || k==33 || (s.ShowLook==k && s.ShowUntil>t))return;
        BeginShow(s);
        if(k==38 && !s.F.TearGift){s.F.TearGift=true;SaveSoon();}
    }
    void SecondMotion(Swimmer s,bool busy,double dt,ref double x,ref double y,ref double speed){
        int k=s.F.Kind;
        if(k<32)return;
        bool calm=!busy && t>=feedEnd && panel==0;
        bool close=nearby && !g.IgnorePointer && Distance(s.X,s.Y,finger)<115;
        Feeling mood=g.MoodOf(s.F);
        bool sad=mood>=Feeling.Low;
        bool night=k==39 && NightWater;
        if(calm && t>=s.ShowUntil && t>s.NextShow){
            bool start=false;
            if(k==32)start=close;
            if(k==33 && g.Today!=s.F.FlowerDay && t>1.2){
                start=true;s.F.FlowerDay=g.Today;SaveSoon();
            }
            if(k==34)start=t<s.RestUntil || (t+s.F.Id*3.1)%31<4;
            if(k==35)start=mood==Feeling.Cheerful || sad;
            if(k==36 || k==37)start=mood==Feeling.Cheerful && s.LastFeeling!=mood;
            if(k==39)start=night && close;
            if(k>=40)start=ThirdCue(s,close);
            if(start)BeginShow(s);
        }
        s.LastFeeling=mood;
        double age=ShowAge(s);
        if(age>=0)s.NextShow=s.ShowUntil+(k==32?3:12);
        double intensity=Pulse3(age);
        double target=k==37?(sad?-1:mood==Feeling.Cheerful?1:0):
            k==36 && sad && age<0?-1:k==39 && night && age<0?-1:intensity;
        s.Expression+=(target-s.Expression)*(1-Math.Exp(-dt*(k==37?2.4:6)));
        if(age<0 || busy || t<feedEnd)return;
        if(k>=40){ThirdMotion(s,age,ref x,ref y,ref speed);return;}
        switch(k){
            case 32:
                if(age<.52 && close){x=Clamp(finger.X,75,445);y=Clamp(finger.Y,110,270);speed=104;}
                else speed=8;
                if(!s.Marked && age>=.52){s.MarkX=s.X;s.MarkY=s.Y+5*s.Scale;s.Marked=true;}
                if(age>.65){x=s.MarkX+(s.MarkX<260?86:-86);speed=65;}
                break;
            case 33:
                x=260;y=210;speed=age<.55?98:7;break;
            case 34: speed=3;break;
            case 35:
                if(!s.Marked){s.Marked=true;s.MarkX=s.X<260?-1:1;}
                x=s.MarkX<0?112:408;speed=Math.Abs(x-s.X)>24?86:sad?6:20;
                break;
            case 38: speed=10;break;
            case 39: speed=13;break;
        }
    }
    // The glass-facing effects use the same local coordinates in the aquarium and in close-up.
    void ShowEffect(int k,double age,double x,double y,double size,double yaw,double pitch,double reaction){
        if(age<0 && k!=36)return;
        T(x,y);S(size,size);
        double sx=Sin(yaw)*Cos(pitch),dy=-Sin(pitch);
        double u=Clamp((age-.54)/.46,0,1);
        if(k>=40)ThirdEffect(k,age,sx,dy);
        else if(k==32 && age>=.52){
            Op(Math.Min(1,(1-age)*5));A(-12);
            G("M-12,0 Q-6,-8 0,-4 Q6,-8 12,0 Q0,11 -12,0 Z","#DFFF6C93","#FFF2F4",1.1);
            L(-7,0,7,0,"#D34D72",1);Pop(2);
        }else if(k==33){
            double mx=39*sx,my=39*dy+3;
            Op(Math.Min(1,(1-age)*5));
            if(u<.25)L(mx,my,mx+10,my-7,"#308D54",2);
            T(mx+12,my-10);
            for(int i=0;i<6;i++){
                double a=i*Math.PI/3;
                T((7+38*u)*Cos(a),7*Sin(a)-34*u+12*u*Sin(a));A(i*60+90+u*225);
                E(0,0,4.2,6.7,"#FFF8EF/#FF8DAC",white,.8);Pop(2);
            }
            E(0,-12*u,5,5,"#FFC239",white,1);Pop(2);
        }else if(k==34){
            Op(Math.Min(age*6,(1-age)*4));
            double mx=26*sx+9*Sin(age*5),my=-24-34*age;
            Bubble(mx,my,14);Bubble(mx-7,my+19,3);
            E(mx,my,7,4,"#FFE58C/#E68226","#FFF7D9",1);
            L(mx-3,my-1,mx+1,my-1,"#FFF8C2",1.3);
            Txt("z",mx+17,my-6,12,white);Pop();
        }else if(k==35 && reaction>0){
            if(panel==13 || x<140 || x>380){
                double side=x<260?-1:1;
                Op(.29*reaction);
                DrawFish(35,side*75,1,.73,-side,1,0,false,false);
                Pop();
            }
            if(reaction>.2)Spark(26*sx,-35+6*dy,11*reaction,white);
            Spark(26*sx+9,-29+6*dy,5*reaction,"#FFDD73");
        }else if(k==36){
            if(reaction<0){
                for(int i=0;i<3;i++){
                    double drop=(t*.86+i*.34)%1;
                    Op(-reaction*Sin(drop*Math.PI));L(-32-i*4,-22+35*drop,-34-i*4,-16+35*drop,"#DDF8FF",2);Pop();
                }
            }else if(age>=0){
                Op(reaction);T(-8,-33);A(-49);
                G("M-5,0 L-22,-32 L12,-32 L4,0 Z","#00FFF1A8/#EDFFF8BA");
                Spark(-4,-13,10,"#FFFAAE");Pop(3);
            }
        }else if(k==37){
            for(int i=0;i<4;i++){
                double p=age*1.7-.13*i;
                if(p>0 && p<1)Spark((40-106*p)*sx,-16+6*Sin(i+p*5),8*Sin(p*Math.PI),white);
            }
        }else if(k==38){
            double sign=yaw<0?-1:1;
            T(32*sx-15*sign*Cos(yaw)+8*u,7+dy*32+Math.Min(1,age*2)*21-34*u);
            Op(Math.Min(age*8,(1-age)*6));
            if(age<.54)G("M0,-10 Q-12,5 0,6 Q12,5 0,-10 Z","#ECFFFF/#49E5FF",white,1.3);
            else{E(0,0,6,6,"*#FFFFFF/#9FFFFD/#B689FF",white,1.3);Spark(6,-5,8,white);}
            Pop(2);
        }else if(k==39){
            Op(Math.Min(age*6,(1-age)*4));
            E(0,0,76,76,"~#42FFF0A3/#38FFCD47/#00FDC751");
            for(int i=0;i<5;i++){
                double a=i*1.257+age*2;
                Spark(48*Cos(a),38*Sin(a),4+2*Sin(a*3),"#FFF4AE");
            }
            Pop();
        }
        Pop(2);
    }
    void DrawSecondShow(Swimmer s){
        int k=s.F.Kind;
        if(k<32)return;
        bool stamp=k==32 && s.Marked;
        ShowEffect(k,ShowAge(s),stamp?s.MarkX:s.X,stamp?s.MarkY:SwimY(s),s.Scale,s.Turn,s.Pitch,s.Expression);
    }
}
