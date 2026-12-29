using System;

internal sealed partial class FishRenderer {
    // Per-pose only. Cached forms are shared by all the fish of a given look.
    double reaction;
    static readonly int[] rainbowBands={0xff4777,0xff9c39,0xffe751,0x4deb98,0x29c6fb,0x5264ef,0xbe64fa};
    static V Spectrum(double u){
        double p=Sat(u)*6;
        int i=Math.Min(5,(int)p);
        return Mix(RGB(rainbowBands[i]),RGB(rainbowBands[i+1]),Smooth(.28,.72,p-i));
    }
    V PrismLight(V c,double x){
        double v=(c.x+c.y+c.z)/3;
        V silver=new V(v*.86,v*.95,v+10);
        double shine=reaction<=0?.59*(1+reaction):.59+.41*Smooth(.85,-.1,1-x-4*reaction);
        return Mix(silver,c,shine);
    }
    static V SecondPattern(int k,double x,double y,double z,V c){
        if(k==39){
            c=Mix(RGB(0x17162f),RGB(0x514084),Smooth(-.7,1,y));
            return Mix(c,RGB(0x95b9fc),.76*(Spot(x,y,-.28,.41,.073,.08)+Spot(x,y,-.5,.16,.04,.045)));
        }
        if(k==32){
            double u=(x+.27)*3.8,v=(y-.18)*3;
            double heart=u*u+Math.Pow(v-.55*Math.Sqrt(Math.Abs(u)),2);
            c=Mix(c,RGB(0xff416c),Smooth(1.12,.86,heart));
        }else if(k==33){
            c=Mix(c,RGB(0xddff92),Smooth(.6,.98,Cos(14*x-3*Math.Abs(y-.26)))*Smooth(.25,-.24,x));
        }else if(k==34){
            double moon=Spot(x,y,-.24,.16,.37,.38)*(1-Spot(x,y,-.1,.3,.33,.36));
            c=Mix(c,RGB(0xffdb65),moon);
            c=Mix(c,Milk,Spot(x,y,-.54,.56,.07,.08)+Spot(x,y,.11,.45,.052,.06));
        }else if(k==35){
            double slash=Math.Abs(y-.14-.13*Sin(13*x));
            c=Mix(c,RGB(0x561941),Smooth(.21,.09,slash)*Smooth(.45,.14,x));
            c=Mix(c,Milk,Smooth(1.5,1.96,Cos(27*x)+Cos(14*y))*Smooth(.48,.26,x));
        }else if(k==36){
            c=Mix(c,Milk,Smooth(.08,.02,Math.Abs(x+.3+.27*y-.11*Math.Sign(y-.1)))*Smooth(.58,.48,Math.Abs(y-.1)));
        }else if(k==37){
            c=Spectrum(.48-.51*y+.09*Sin(4*x));
            c=Mix(c,Milk,.47*Smooth(.8,1,x));
        }else if(k==38){
            double scales=Cos(21*x+2.8*Math.Abs(Sin(y*6)));
            c=Mix(c,RGB(0xd5fff3),.8*Smooth(.65,1,scales)*Smooth(.3,-.12,x));
        }
        c=Mix(c,Milk,Smooth(-.29,-.5,y-.1*x));
        return Mix(c,RGB(0xff8297),.85*Spot(x,y,.62,-.2,.19,.12)*Smooth(.2,.55,z));
    }
    void KissLips(bool eating){
        double r=eating?6.5:8+2*Math.Max(0,reaction);
        V o=new V(31,-4,0);
        Oval(o,X,Y,Z,4,r*.91,r,RGB(0xf64a75));
        Oval(o+X*3,X,Y,Z,1.6,r*.51,r*.61,RGB(0x923053));
        Ball(o+new V(2,r*.6,2),1.4,Milk,3);
    }
    void NightEyes(){
        for(int j=-1;j<=1;j+=2){
            V n=new V(.77,.08,j*.64).Unit(),right=n.Cross(Y).Unit();
            V c=form.Surface(2,j*18);
            double open=Math.Max(.09,1-blink);
            Oval(c,right,Y,n,7.6,10*open,2.6,RGB(0x141329));
            Oval(c+n*1.7,right,Y,n,5.4,8.5*open,2,RGB(0xffe385),3);
            if(open>.4)Ball(c+n*3+Y*3,2.3,white,3);
        }
    }
    void SecondFeatures(){
        if(kind!=38 && kind!=39)Tail();
        if(kind!=39 && kind!=38)SideFins();
        double wave=Sin(beat*.68);
        if(kind==32){
            // Two heart-shaped paddles.
            for(int j=-1;j<=1;j+=2){
                V root=new V(-8,20,j*7);
                Leaf(root,new V(-.44,.86,.53*j),21,7,RGB(0xff6985));
                Leaf(root,new V(.13,.85,.52*j),17,6,RGB(0xffb2ba));
            }
        }else if(kind==33){
            V o=new V(1,29+wave,0);
            for(int j=-1;j<=1;j+=2)Leaf(o-Y*11,new V(-1,.46,j*.88),28,8,RGB(0x50bf65));
            for(int i=0;i<6;i++){
                double a=i*PI/3+.12*wave;
                V dir=new V(Cos(a),.42,Sin(a)).Unit();
                Leaf(o,dir,21,8,RGB(i%2==0?0xff5c83:0xff98a2));
            }
            Ball(o+Y*6,7.4,RGB(0xffc53e),0);
        }else if(kind==34){
            // Tapering folded nightcap with a bobbing pompom.
            for(int i=0;i<=24;i++){
                double u=i/24.0;
                curve[i]=new V(-2-38*u*u,20+64*u-54*u*u+wave*u*u*4,4*u*wave);
                widths[i]=19-17*u;
            }
            Strand(24,Z,RGB(0x5d44b0),RGB(0xc694ff),2);
            Oval(new V(-2,24,0),X,Y,Z,21,6,20,RGB(0xffedd5));
            for(int j=-1;j<=1;j+=2){
                Ball(new V(-8,35,13*j),2.2,Milk,2);
                Ball(new V(-16,39,9*j),1.6,Milk,2);
            }
            Ball(curve[24],7.5,RGB(0xffda75),0);
        }else if(kind==35){
            V head=new V(18,22+Math.Max(0,reaction)*3,0);
            Oval(head,X,Y,Z,20,21,22,RGB(0xffede1));
            for(int j=-1;j<=1;j+=2){
                for(int i=0;i<3;i++)Ball(head+new V(-5+i*5,6-i*2,j*20),1.9,RGB(0xff947f),0);
                Leaf(new V(-15,16,j*6),new V(-1,.42,j*.1),34,7,RGB(0xa92548));
            }
        }else if(kind==36){
            V cloud=Mix(RGB(0xd2efff),RGB(0x4f547f),Sat(-reaction));
            for(int i=-1;i<=1;i++)Ball(new V(i*14,23+(i==0?6:0)+wave,0),i==0?14:11,cloud,0);
            for(int j=-1;j<=1;j+=2)Ball(new V(3,21,j*13),10,cloud,0);
        }else if(kind==37){
            for(int j=-1;j<=1;j+=2)for(int i=0;i<4;i++)
                Leaf(new V(-3-i*5,j*(15-i*2),0),new V(-.62-i*.26,j*(1.05-.15*i),wave*.21),
                    25-i*2,6.6,PrismLight(Spectrum(j<0?1-i*.1:i*.1),-.2));
        }else if(kind==38){
            // Twin flukes, shell comb and long drifting ribbons.
            for(int j=-1;j<=1;j+=2){
                Leaf(new V(-31,0,0),new V(-.83,j*(.87+.15*wave),.28*wave),49,13,RGB(0x6784dd));
                Leaf(new V(5,6,j*22),new V(-.55,.94,j*.21),26,9,RGB(0xffa6c9));
                Leaf(new V(7,-11,j*19),new V(.38+.62*reaction,-.55,j*.47),24,6,RGB(0x84efdc));
                for(int i=0;i<=14;i++){
                    double u=i/14.0;
                    curve[i]=new V(4-63*u,14+u*12*Sin(beat*.53-5*u),j*(17+u*10));
                    widths[i]=5-4*u;
                }
                Strand(14,Y,RGB(0xf58bc9),RGB(0xfce9ff),2);
                for(int i=0;i<3;i++)Ball(new V(8-i*6,24-i*1.5,j*(3+i*3)),3.6,Milk,0);
                Ball(form.Surface(-5,j*18),3.1,RGB(0x84f4ff),3);
            }
            Ball(new V(11,27,0),6,RGB(0xffdfa6),0);
            Leaf(new V(10,28,0),new V(-.25,.95,0),14,5,RGB(0x88f5fc));
        }else if(kind==39){
            double spread=1-.7*Sat(-reaction);
            for(int j=-1;j<=1;j+=2){
                Leaf(new V(-8,0,25*j),new V(-.95,.25*wave,j*.37),24*spread,9,finTint);
                Leaf(new V(-24,0,0),new V(-1,j*.56,wave*.25),29*spread,9,finTint);
            }
            Leaf(new V(-4,27,0),new V(-.65,1,wave*.2),14,7,RGB(0x514084));
        }
    }
}
