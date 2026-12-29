using System;
using System.Windows;

public partial class Pool {
    void WaveGoodbye(){
        foreach(var fish in school)if(fish.F.Kind==51)BeginShow(fish);
    }
    // Keep the same two customers in line even as their distance to the shrimp changes.
    Swimmer firstCustomer,nextCustomer;
    double lastQueue;
    void LineUp(Swimmer s,ref double x,ref double y,ref double pace){
        if(!g.InReef(6) || t>=cleanUntil || panel!=0 || t<feedEnd || t<s.RestUntil)return;
        var station=ReefPosition(6);
        if(lastQueue!=cleanUntil){
            lastQueue=cleanUntil;
            firstCustomer=nextCustomer=null;
            double first=double.MaxValue,second=double.MaxValue;
            foreach(var other in school){
                if(t<other.RestUntil)continue;
                double distance=Distance(other.X,other.Y,station);
                if(distance<first){
                    nextCustomer=firstCustomer;second=first;firstCustomer=other;first=distance;
                }else if(distance<second){nextCustomer=other;second=distance;}
            }
        }
        if(s!=firstCustomer && s!=nextCustomer)return;
        bool done=t>cleanUntil-5;
        if(done && s==firstCustomer)return;
        double gap=s==firstCustomer || done?52:133;
        x=station.X+(station.X<260?gap:-gap);y=station.Y-12;pace=80;
    }
    bool ThirdCue(Swimmer s,bool close){
        int k=s.F.Kind;
        if(k==40)return close && t-moveTime>.78;
        if(k==41)return NightWater;
        if(k==43 || k==48)return close;
        if(k==44){
            foreach(var other in school)if(other!=s && other.Happy>t)return true;
            return false;
        }
        if(k==50)return t%60<1;
        if(k==51)return false;
        return (t+s.F.Id*3.13)%31<2;
    }
    static double TwinTurn(double age){
        return age<0?0:.5-.5*Cos(2*Math.PI*age);
    }
    static double Pulse3(double age){
        return age<0?0:Math.Min(1,Math.Min(age,1-age)*6);
    }
    static double Lift3(int k,double age){
        if(age<0)return 0;
        double wave=Pulse3(age);
        if(k==42)return -wave*14*Math.Pow(Math.Max(0,Sin(age*6*Math.PI)),4);
        if(k==46)return -wave*(6+7*Sin(age*8*Math.PI));
        if(k==45)return wave*5*Sin(age*4*Math.PI);
        if(k==47)return -wave*9;
        return 0;
    }
    static double Nod3(int k,double age){
        if(age<0)return 0;
        double wave=Pulse3(age);
        switch(k){
            case 42:return -.19*wave*Sin(age*6*Math.PI);
            case 43:return .15*wave*Sin(age*32);
            case 44:return .23*wave;
            case 45:return .35*wave*Sin(age*4*Math.PI);
            case 46:return (.27+.18*Sin(age*25))*wave;
            case 47:return .28*wave;
            case 48:return -.12*wave;
            case 50:return .09*wave*Math.Sign(Sin(age*12*Math.PI));
            case 51:return .14*wave*Sin(age*15);
            case 52:return .12*wave*Sin(age*7);
        }
        return 0;
    }
    void ThirdMotion(Swimmer s,double age,ref double x,ref double y,ref double pace){
        if(!s.Marked){s.Marked=true;s.MarkX=s.X;s.MarkY=s.Y;}
        int k=s.F.Kind;
        switch(k){
            case 40:y=120;pace=age<.37?55:3;break;
            case 41:
                x=s.MarkX<260?431:89;y=265;pace=70;
                foreach(var other in school){
                    if(other==s || t>=other.RestUntil && !(other.F.Kind==34 && ShowAge(other)>=0))continue;
                    if(Distance(s.X,s.Y,new Point(other.X,other.Y))<100){x=s.X;y=s.Y;pace=0;s.Expression=0;break;}
                }
                break;
            case 43:x=s.MarkX+(s.MarkX<260?1:-1)*73*Sin(age*Math.PI);y=s.MarkY+18*Sin(age*23);pace=100;break;
            case 44:x=260;y=171;pace=82;break;
            case 45:y=266;x=s.MarkX;pace=65;break;
            case 48:
                x=s.MarkX<260?130:390;y=241;pace=60;
                foreach(var plant in g.Ornaments)if(!plant.Stored && IsPlantKind(plant.Kind)){
                    x=Clamp(plant.X,132,388);y=Clamp(plant.Y-34,166,241);break;
                }
                break;
            case 49:x=s.MarkX+50*Sin(age*Math.PI*2);y=s.MarkY-34*Sin(age*Math.PI);pace=90;break;
            case 51:x=s.MarkX<260?72:448;y=s.MarkY;pace=105;break;
            default:x=s.MarkX;y=s.MarkY;pace=2;break;
        }
    }
    void ThirdEffect(int k,double age,double sx,double dy){
        double a=Pulse3(age);
        Op(a);
        if(k==41){
            for(int j=0;j<6;j++){
                double glow=Clamp(10*age-j,0,1);
                Spark((13-j*13)*sx,27+j%2*5,glow*6,"#FFDF89");
            }
        }else if(k==42 || k==46){
            for(int i=0;i<3;i++){
                double u=(age*3-i*.27+1)%1;
                double x=(k==42?40:50)*sx+u*12*Sin(u*7+i)+(sx<0?-1:1)*(7+13*u),y=1+42*dy-56*u;
                Op(1-u);Bubble(x,y,(k==42?12:8)*(1-.16*i));
                if(k==46){
                    T(x,y);A(33*Sin(u*9+i));
                    E(-2,2,3.1,2.5,"#FDD54C");L(.5,2,.5,-5,"#FDD54C",1.7);L(.5,-5,4,-3,"#FDD54C",1.7);Pop(2);
                }
                Pop();
            }
        }else if(k==43){
            for(int i=0;i<3;i++)Bubble((-66+i*6)*sx,19*Sin(age*31+i),2.6);
        }else if(k==44){
            for(int i=0;i<2;i++)L(31*sx+i*7,-31-i*2,35*sx+i*10,-38-i*3,"#FEE2EB",2.8);
        }else if(k==45){
            for(int s=-1;s<=1;s+=2)Spark(s*35,-19+6*Sin(age*13),7,"#FFE267");
        }else if(k==47){
            for(int i=0;i<3;i++)Spark(24*sx+14*Cos(age*6+i*2),-33+9*Sin(age*6+i*2),5,"#FFF2FF");
        }else if(k==48 && panel==13){
            // A single transparent leaf is much too small to hide behind.
            T(11+4*Sin(age*8),28);A(8*Sin(age*5));
            G("M0,0 Q-32,-30 -13,-49 Q10,-44 0,0 Z","#B192E7BD/#B32BB39F","#C2B4F6D4",.9);
            G("M0,0 Q-3,-27 -12,-45 M0,-4 Q4,-28 20,-33 Q25,-14 0,-4 Z","#B756D6AE","#CAD0FFD9",.84);
            Pop(2);
        }else if(k==50){
            for(int j=0;j<6;j++)E((27-9*j)*sx,23,2,2,j<=age*6?"#FFE097":"#9AFFFFFF");
        }else if(k==52){
            for(int i=0;i<4;i++)Spark(-34+21*i,33+6*Sin(i+age*9),4+2*Cos(i+age*8),"#FFF2BF");
        }
        Pop();
    }
}
