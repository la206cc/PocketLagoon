using System;

internal sealed partial class FishRenderer {
    // X points to the snout, Y to the back, Z across the body.
    static readonly int[] coat={0xff9326,0x37baff,0xff77a2,0xffce30,0x59da80,0xb978f4,0xfff1cf,0xff9475,0x5163dc,0xe7b16c,0xff7421,0xffcc4e,0xe0ecff,0x37c9ce,0x4f9bca,0x8561bd,0x528ecd,0xff472e,0xffdbec,0xff91b7,0x293d99,0x13ba90,0xe74136,0x634bd6,0x6aaec8,0xe9ad65,0xff9880,0x849795,0xffe29c,0xaf88d9,0x49cde6,0x45538e,0xff94ad,0x48c99a,0x8580dd,0xe74759,0x669ac6,0x73e4f8,0x38ccc7,0x242347};
    static readonly int[] fin={0xff6531,0x236deb,0xef396e,0xff9120,0x0cac89,0x7750d5,0xf7532b,0xf6625a,0x4d38b5,0xb9623e,0xff8328,0xe49121,0x7b95cc,0x6847ed,0x236eaf,0x4e338c,0x3889db,0xf22c36,0xe28cb9,0xe84888,0x2568c9,0x088463,0xff7c18,0x2273c4,0x3679ac,0xbe6341,0xd65061,0x52636e,0xf77c24,0x7441aa,0x496ae7,0x55307a,0xf05181,0x128a70,0x5242aa,0xa11f49,0x4a65a3,0x864dd9,0x297fa7,0x131531};
    static readonly int[] crown={0xffda58,0x8aeaff,0xffc1bd,0xffed83,0xcdf969,0xe6b8ff,0xfff3d6,0xffcf98,0xa496ff,0xffe5ac,0xffab4e,0xfff4ad,0xffeb83,0x6bfff5,0x9fd9ff,0xe8a9ff,0x73ddea,0xffcb67,0xfffaf3,0xffe6c6,0x9775ff,0xdafb68,0xffeb65,0x6ffff1,0xaaf4eb,0xffdf94,0xffda87,0xc3e0a4,0xfff8cb,0xffcee8,0xf5fbff,0xbdabff,0xffdfcc,0xa9ed68,0xb7a6ff,0xffb8a4,0xe2faff,0xff81af,0xffbde1,0x62528d};
    static readonly V Milk=RGB(0xfff3dd),Ink=RGB(0x572535);
    sealed class Form {
        public readonly int rings,slices;
        public double l=42,h=32,w=31,taper=.245;
        public V[] point,normal,tint;
        public Form(int k,int lod){
            rings=lod==2?128:lod==1?42:26;slices=lod==2?152:lod==1?52:32;
            int count=(rings+1)*(slices+1);
            point=new V[count];normal=new V[count];tint=new V[count];
            if(k==10){h=25;w=24;}
            if(k==11){l=34;h=33;w=33;taper=.025;}
            if(k==12){l=34;h=35;w=19;}
            if(k==13){l=38;h=24;w=21;}
            if(k==14){l=48;h=22;w=27;taper=.32;}
            if(k==15){l=37;h=30;w=29;}
            if(k==16){l=36;h=17;w=34;taper=.14;}
            if(k==17){l=36;h=31;w=27;}
            if(k==18){l=34;h=32;w=30;taper=.09;}
            if(k==19){l=36;h=26;w=30;taper=.28;}
            if(k==20){l=47;h=29;w=32;taper=.26;}
            if(k==21){l=42;h=24;w=22;taper=.3;}
            if(k==22){l=35;h=29;w=24;}
            if(k==23){l=36;h=19;w=34;taper=.12;}
            if(k==1 || k==5 || k==9){l=39;h=34;w=33;taper=.18;}
            if(k==2 || k==7){l=37;h=33;w=32;taper=.16;}
            if(k==6 || k==8){l=46;h=29;w=28;taper=.31;}
            if(k==10){w=27;h=27;}
            if(k==12){w=23;}
            if(k==13){w=25;}
            if(k==14){h=24;w=29;}
            if(k==17 || k==22){w=31;h=33;}
            if(k==24){l=31;h=35;w=16;taper=.04;}
            if(k==25){l=44;h=17;w=32;taper=.14;}
            if(k==26){l=39;h=33;w=35;taper=.49;}
            if(k==27){l=36;h=25;w=32;taper=.12;}
            if(k==28){l=52;h=12;w=12;taper=.22;}
            if(k==29){l=30;h=28;w=26;taper=.07;}
            if(k==30){l=46;h=19;w=19;taper=.32;}
            if(k==31){l=40;h=23;w=31;taper=.31;}
            if(k==32){l=31;h=27;w=32;taper=.08;}
            if(k==33){l=39;h=23;w=24;taper=.28;}
            if(k==34){l=33;h=31;w=28;taper=.06;}
            if(k==35){l=41;h=27;w=30;taper=.34;}
            if(k==36){l=32;h=24;w=26;taper=.09;}
            if(k==37){l=43;h=23;w=22;taper=.26;}
            if(k==38){l=41;h=24;w=26;taper=.32;}
            if(k==39){l=33;h=32;w=32;taper=.015;}
            int i=0;
            for(int a=0;a<=rings;a++){
                double u=PI*a/rings,x=Cos(u),s=Sin(u),f=Profile(x);
                double radial=s*f,delta=x*f-s*s*(Profile(x+.001)-Profile(x-.001))*500;
                for(int b=0;b<=slices;b++,i++){
                    double theta=b*2*PI/slices,y=Sin(theta),z=Cos(theta);
                    double belly=1-.055*y;
                    point[i]=new V(l*x,h*radial*y*belly,w*radial*z*belly);
                    normal[i]=new V(delta/l,s*y/h,s*z/w).Unit();
                    tint[i]=Pattern(k,x,radial*y,radial*Math.Abs(z));
                }
            }
        }
        double Profile(double x){
            double waist=taper<.1?.025:.155;
            return 1+taper*x-.115*x*x-waist*Smooth(-.33,-.87,x)+.17*Smooth(-.83,-.99,x);
        }
        public V Surface(double y,double z){
            double target=y*y/(h*h)+z*z/(w*w);
            double f0=1-.055*y/(h*Math.Sqrt(target+1e-12));
            target/=f0*f0;
            double lo=.05,hi=1;
            for(int i=0;i<11;i++){
                double x=.5*(lo+hi),f=Profile(x);
                if((1-x*x)*f*f<target)hi=x;else lo=x;
            }
            return new V(l*(lo+hi)*.5,y,z);
        }
    }
    static Form[,] forms=new Form[Garden.Styles.Length,3];
    static double Spot(double x,double y,double a,double b,double r,double t){
        double xx=(x-a)/r,yy=(y-b)/t;
        return 1-Smooth(.48,1.22,xx*xx+yy*yy);
    }
    static V Pattern(int k,double x,double y,double z){
        V color=Mix(RGB(coat[k]),RGB(crown[k]),Smooth(-.05,1.04,y)*.88);
        if(k>=32)return SecondPattern(k,x,y,z,color);
        if(k>=24){
            if(k==24){
                for(int i=0;i<6;i++)color=Mix(color,Milk,.86*Spot(x,y,-.6+i*.18,.27+.23*Sin(i*2),.097,.083));
            }else if(k==25 || k==27){
                for(int i=0;i<9;i++){
                    double patch=Spot(x,y,-.83+i*.165,.26+.41*Cos(i*2.57),k==25?.11:.26,k==25?.21:.33);
                    color=Mix(color,i%3==0?Milk:RGB(fin[k]),patch*.68);
                }
            }else if(k==26){
                color=Mix(color,RGB(0xff6174),Spot(x,y,.48,-.18,.27,.16));
                color=Mix(color,Milk,.72*Smooth(.86,.98,Cos(13*x+2*y))*Smooth(.36,-.2,x));
            }else if(k==28){
                color=Mix(color,RGB(0xe96625),Smooth(.05,.31,Cos(17*x+1.4*y))*Smooth(.68,.49,x));
            }else if(k==29){
                color=Mix(color,RGB(0xffefdc),Smooth(-.1,.04,x+.12*Sin(y*6)));
            }else if(k==30){
                color=Mix(color,Milk,Smooth(.14,.04,Math.Abs(y-.22*x)));
            }else{
                color=Mix(color,RGB(0xffcf74),Smooth(.135,.04,Math.Abs(y-.3-.17*Sin(12*x)))*Smooth(.5,.13,x));
            }
        }else if(k>=Garden.Common){
            if(k==18){
                double moon=Spot(x,y,-.28,.27,.325,.38)*(1-Spot(x,y,-.16,.37,.277,.32));
                color=Mix(color,RGB(0xffac23),moon);
            }else if(k==19){
                double petals=0;
                for(int q=0;q<5;q++)petals+=Spot(x,y,-.43+.19*Sin(q*1.257),.29+.22*Cos(q*1.257),.117,.151);
                color=Mix(color,Milk,Sat(petals));
                color=Mix(color,RGB(0xffb03a),Spot(x,y,-.43,.29,.098,.11));
            }else if(k==20){
                double dots=0;
                for(int j=0;j<12;j++){
                    double a=x+.81-j*.1,b=y-.38-.34*Sin(j*8.6),f=(j%3==0?1.8:1);
                    dots+=Spot(a,b,0,0,.055*f,.106*f);
                }
                color=Mix(color,RGB(0xfff0a9),Sat(dots));
            }else if(k==21){
                double veins=Cos((x-.65*Math.Abs(y-.16*x))*17);
                color=Mix(color,RGB(0xe5ff7c),.79*Smooth(.5,1,veins)*Smooth(.51,.15,x));
                color=Mix(color,Milk,.79*Spot(x,y-.16*x,-.29,0,.722,.063));
            }else if(k==22){
                double flame=.5+.5*Sin(11*y-3*x+2*Sin(7*x));
                color=Mix(color,RGB(0xffda48),Smooth(.56,.94,flame)*Smooth(.58,-.2,x));
            }else{
                color=Mix(color,RGB(0x59fbda),.88*Smooth(.35,.91,Sin(12*x+3*y)));
                color=Mix(color,RGB(0xf4baff),.68*Smooth(.18,.79,y));
            }
        }else if(k==10||k==12){
            double u=x+.13*y*y+.07*y;
            double d=Math.Min(Math.Abs(u+.65),Math.Abs(u+.08+.085*Sin(5*y)));
            if(y>.15)d=Math.Min(d,Math.Abs(u-.53));
            if(k==10){
                color=Mix(color,RGB(0x422d3e),1-Smooth(.16,.215,d));
                color=Mix(color,Milk,1-Smooth(.09,.135,d));
            }else color=Mix(color,RGB(0x34325b),1-Smooth(.075,.135,d));
        }else if(k==0||k==4||k==8){
            double w=x-.13*y*y+.14*y;
            double stripe=1-Smooth(.065,.17,Math.Abs(w+.52));
            stripe=Math.Max(stripe,(1-Smooth(.08,.19,Math.Abs(w+.04)))*Smooth(.08,.65,y));
            color=Mix(color,Milk,.87*stripe);
        }else if(k==1||k==5||k==9){
            double cloud=Spot(x,y,-.45,.79,.32,.34)+Spot(x,y,-.17,.87,.25,.23);
            color=Mix(color,white,.85*Sat(cloud+Spot(x,y,-.64,.24,.12,.15)+Spot(x,y,-.39,.34,.07,.08)));
        }else if(k==6 || k==17){
            double patch=Spot(x,y,.47,.84,.5,.45)+Spot(x,y,-.69,.11,.32,.59)+Spot(x,y,.13,-.35,.18,.27);
            color=Mix(Milk,RGB(k==6?0xf64b23:0xff3823),Sat(patch));
            if(k==6)color=Mix(color,RGB(0x453644),Spot(x,y,-.24,.71,.20,.23));
            if(k==17)color=Mix(color,RGB(0xff431b),1-Smooth(.15,.55,x));
        }else if(k==11||k==14||k==16){
            double dots=0;
            for(int j=0;j<4;j++)for(int i=0;i<6;i++)
                dots=Math.Max(dots,Spot(x,y,-.8+i*.24+(j%2)*.11,.02+.24*j,.062,.088));
            color=Mix(color,k==11?RGB(0xae6924):Milk,dots*.95);
        }else if(k==13){
            color=Mix(RGB(0x4733b8),color,Smooth(-1,.55,x));
            color=Mix(color,RGB(0x94fffb),.55*Smooth(.32,1,Sin(24*y+3*x))*Smooth(.36,-.7,x));
        }else{
            color=Mix(color,Milk,Sat(Spot(x,y,-.55,.47,.2,.22)+Spot(x,y,-.26,.61,.105,.12)+Spot(x,y,-.72,.08,.09,.11)));
        }
        if(k<10 && k!=6){
            double flecks=Spot(x,y,-.24,.27,.083,.102)+Spot(x,y,-.076,.17,.049,.067)
                +Spot(x,y,-.048,.35,.058,.075);
            color=Mix(color,Milk,.84*Sat(flecks)*Smooth(.24,.55,z));
        }
        // Local ambient colour under the moving fin root and on the tail stock.
        if(k!=16 && k!=23){
            double soft=Spot(x,y,-.06,-.22,.44,.32)*Smooth(.52,.9,z);
            color=Mix(color,RGB(fin[k]),.29*soft+.31*Smooth(-.65,-.97,x));
        }
        double belly=1-Smooth(-.47,-.33,y-.08*x+.035*Cos(x*7)+.03*Cos(x*15));
        color=Mix(color,Milk,belly);
        double cx=(x-.655)/.213,cy=(y+.227)/.143;
        double cheek=(1-Smooth(.33,1.36,cx*cx+cy*cy))*Smooth(.28,.52,z);
        color=Mix(color,RGB(0xff7586),cheek*.88);
        double freckles=Spot(x,y,.59,-.221,.037,.048)+Spot(x,y,.694,-.225,.029,.039);
        color=Mix(color,RGB(0xffead7),Sat(freckles)*cheek*.88);
        return color;
    }
    Form form;
    int kind;
    double beat,puff;
    V bodyTint,finTint;
    // Sample the centre line once per fish. Every section keeps its length and
    // rotates its normal along with the skin, fins and trailing ribbons.
    struct Bone {public double x,z,s,c,y;}
    readonly Bone[] spine=new Bone[132];
    double effort,turn,blink;
    void PoseSpine(){
        double x=8,z=0;
        double rhythm=(kind==11?.61:kind==13 || kind==17 || kind==22?1.13:1);
        for(int i=0;i<spine.Length;i++){
            double u=i/(form.l+8);
            double tail=Smooth(.19,1.32,u);
            double swing=Sin(beat-u*2.38)+.12*Sin(2*beat-u*3.6);
            double angle=(.115+.47*effort)*rhythm*swing*tail
                +turn*.64*Smooth(.06,1.24,u);
            double sn=Sin(angle),cs=Cos(angle);
            spine[i]=new Bone{x=x,z=z,s=sn,c=cs,y=tail*(1.5+effort)*Sin(.63*beat-u*2)};
            x-=cs;z-=sn;
        }
    }
    void Flex(ref V p,ref V n){
        double along=8-p.x;
        int i=Math.Min((int)along,spine.Length-2);
        Bone a=spine[i],b=spine[i+1];
        double u=along-i,s=a.s+(b.s-a.s)*u,c=a.c+(b.c-a.c)*u;
        p=new V(a.x+(b.x-a.x)*u-p.z*s,p.y+a.y+(b.y-a.y)*u,a.z+(b.z-a.z)*u+p.z*c);
        n=new V(n.x*c-n.z*s,n.y,n.z*c+n.x*s);
    }
    void Hull(){
        var m=form;
        if(vert.Length<m.point.Length)vert=new P[m.point.Length];
        for(int j=0;j<m.point.Length;j++){
            V tint=m.tint[j];
            if(kind==37)tint=PrismLight(tint,m.point[j].x/m.l);
            Vertex(j,m.point[j]*puff,m.normal[j],tint,0);
        }
        Grid(m.rings,m.slices,1);
    }
    void Face(bool happy,bool eating){
        if(kind==39){NightEyes();return;}
        double spacing=form.w*.61,level=form.h*(kind==32?.24:.116);
        double r=Math.Min(8.35,Math.Min(form.h*.35,form.w*.34));
        for(int sign=-1;sign<=1;sign+=2){
            V center=form.Surface(level,spacing*sign)*puff;
            V normal=new V(.67,.112,.735*sign).Unit(),lat=normal.Cross(Y).Unit(),vertical=lat.Cross(normal);
            if(!happy && blink<.85){
                double open=1-.81*blink;
                Oval(center-normal*.98,lat,vertical,normal,r*1.18,r*1.26*open,r*.32,Milk);
                Oval(center-normal*.28,lat,vertical,normal,r*1.01,r*1.105*open,r*.329,Ink,1);
            }else{
                V prev=new V();
                for(int j=0;j<=8;j++){
                    double a=j/4.0-1;
                    V p=form.Surface(level+(.31-.53*a*a)*r,spacing*sign+a*r*.65)*puff;
                    if(j>0)Tube(prev,p,1.46,1.46,Ink,3);
                    if(j==0||j==8)Ball(p,1.45,Ink,3);
                    prev=p;
                }
            }
        }
        if(kind==32){KissLips(eating);return;}
        double lip=-form.h*.115;
        if(eating){
            V p=form.Surface(lip,0)*puff;
            Oval(p,X,Y,Z,1.6,3.7,3.1,Ink,3);
            Oval(p+new V(1,-1.6,0),X,Y,Z,.9,1.25,2,RGB(0xff8194),3);
        }else{
            V prev=new V();
            for(int j=0;j<=10;j++){
                double s=j/5.0-1;
                V p=form.Surface(lip+(s*s-.7)*2.85,s*form.w*.202)*puff;
                if(j>0)Tube(prev,p,1.16,1.16,Ink,3);
                if(j==0||j==10||mul>2.5)Ball(p,1.16,Ink,3);
                prev=p;
            }
        }
    }
    // Swept caudal fin with a flexible, scalloped trailing edge.
    void Tail(){
        bool veil=kind==13 || kind==17 || kind==22;
        double len=kind==39?16:kind==32?23:kind==37?49:kind==24?13:kind==28?18:kind==29?23:kind==22?50:kind==18?27:kind==11?23:kind==13?51:kind==17?47:kind==14?31:39;
        double half=kind==39?12:kind==37?36:kind==28?8:kind==24?22:kind==22?38:kind==21?29:veil?36:kind==14?30:kind==11?17:26;
        int rows=mul>2.5?20:12,cols=mul>2.5?40:24;
        double root=-form.l*.80*puff;
        double spread=1+.08*Cos(beat-2.8)+.055*effort;
        for(int i=0;i<=rows;i++){
            double u=i/(double)rows;
            for(int j=0;j<=cols;j++){
                double v=j*2.0/cols-1,f=Math.Abs(v);
                double wave=Sin(beat-2.3-1.9*u+1.7*v);
                double edge=.69+.39*Sin(PI*f*.89)-.36*f*f*f*f;
                if(kind==13 || kind==17)edge=1.08-.45*f*f+.055*Cos(v*PI*5);
                if(kind==22)edge=.91+.16*Cos(v*PI*3)-.14*f;
                if(kind==21)edge=1.22-.90*f*f;
                if(kind==1 || kind==5 || kind==9 || kind==18 || kind==19)edge=1.06-.49*f*f+.041*Cos(3*PI*v);
                if(kind==2 || kind==7 || kind==11)edge=1.05-.51*f*f;
                if(kind==14)edge=.47+.61*f;
                if(kind==37)edge=.94-.13*Cos(PI*4*v)-.28*f*f;
                if(kind==34 || kind==32)edge=1.12-.73*f*f;
                if(kind==35)edge=.95-.11*Cos(PI*5*v);
                double rib=Cos((veil?7:5)*PI*v);
                double run=len*u*(edge+.033*rib+.05*v+.036*wave);
                double wide=(.155+.845*Smooth(-.08,1.13,u))*half;
                double y=v*wide*spread+u*(1.85*wave+1.5);
                double z=u*u*((veil?5.5:3.1)*wave+1.48*rib+v*turn*3);
                double thickness=6.5*(1-u*u)*(1-f*f)+.12;
                V color=Mix(finTint,RGB(crown[kind]),.16+.42*u+.15*v);
                if(kind==13)color=Mix(RGB(0x492ad1),RGB(0xff6394),u*.8+.085*wave);
                if(kind==22)color=Mix(RGB(0xd22246),RGB(0xffdc39),Sat(u+.22*wave));
                if(kind==20)color=Mix(color,RGB(0x7affff),u*u);
                if(kind==37)color=PrismLight(Spectrum(.5-.48*v),-1-u);
                if(kind==10 && u>.76)color=RGB(0x34263c);
                color=Mix(color,Milk,.28*Smooth(.12,.9,rib)*Smooth(.12,.75,u));
                double band=Smooth(.83,.95,u)+Smooth(.84,1,f)*.75;
                color=Mix(color,Milk,.85*Sat(band));
                for(int sideIndex=0;sideIndex<2;sideIndex++){
                    int sign=sideIndex==0?1:-1;
                    V normal=new V(-.63*u,.61*v-.19*sign*Sin(5*PI*v),sign).Unit();
                    Vertex((i+sideIndex*(rows+1))*(cols+1)+j,
                        new V(root-run,y,z+sign*thickness),normal,color,2);
                }
            }
        }
        Grid(rows,cols,-1);
        Grid(rows,cols,1,(rows+1)*(cols+1));
    }
    // Two convex surfaces meet at the rim. The tip lags the base on the return stroke.
    void Fan(V basePoint,V along,V transverse,double length,double width,double depth,double cycle,bool dorsal){
        V across=along.Cross(transverse).Unit();
        V fan=across.Cross(along).Unit();
        int rows=mul>2.5?16:9,cols=mul>2.5?16:10;
        for(int i=0;i<=rows;i++){
            double u=i/(double)rows,sw=Sin(PI*u),bend=Sin(cycle-1.54*u);
            double span=width*Math.Sqrt(Math.Max(0,sw))*(.63+.66*u);
            for(int j=0;j<=cols;j++){
                double v=j*2.0/cols-1;
                double rib=Cos(3*PI*v),cup=(1-v*v);
                double tip=length*u+sw*u*(1.13*rib-1.4*v*v);
                double lift=span*v+(dorsal?-1:1)*u*u*(1.6+bend*1.5);
                double sweep=depth*u*u*(.65*bend+.12*rib*sw);
                V center=basePoint+along*tip+fan*lift+across*sweep;
                V color=Mix(finTint,RGB(crown[kind]),.12+.46*u+.12*v);
                if(kind==37)color=PrismLight(color,0);
                color=Mix(color,Milk,Sat(.19*u*(.5+.5*rib)+.52*Smooth(.79,.98,u)));
                for(int face=0;face<2;face++){
                    double sign=face==0?1:-1;
                    V pos=center+across*(sign*depth*Math.Sqrt(Math.Max(0,sw*cup)));
                    V n=(across*sign+along*(u*1.55-.73)+fan*(.78*v)).Unit();
                    Vertex((i+face*(rows+1))*(cols+1)+j,pos,n,color,2);
                }
            }
        }
        Grid(rows,cols,-1);Grid(rows,cols,1,(rows+1)*(cols+1));
    }
    void SideFins(){
        for(int sign=-1;sign<=1;sign+=2){
            double cycle=beat*1.46+.38*sign+.55*turn*sign;
            double flutter=.66+(.42-.11*effort)*Sin(cycle)+.18*turn*sign;
            V axis=new V(-Cos(flutter),-.33+.30*Cos(cycle),sign*Sin(flutter)).Unit();
            V anchor=new V(8,-.14*form.h,sign*.89*form.w)*puff;
            double len=kind==28?10:kind==14 || kind==20?31:kind==11?19:26;
            Fan(anchor,axis,Y,len,kind==28?3:kind==13?11:9.4,4.2,cycle,false);
        }
    }
    void Dorsal(bool lower){
        double sign=lower?-1:1,tilt=.72+.09*Sin(beat-.53);
        double reach=kind==12?37:kind==14?27:kind==13?34:kind==17?27:kind==1 || kind==5?22:25;
        V root=new V(3,form.h*.78*sign,0);
        V axis=new V(-tilt,sign*(kind==12?1.19:.7),.14*Cos(beat)).Unit();
        Fan(root,axis,new V(.6,sign,0),reach,kind==12?12:9.8,4.8,beat*.87,true);
    }
    void Manta(){
        for(int sideIndex=-1;sideIndex<=1;sideIndex+=2){
            for(int i=0;i<=14;i++){
                double u=i/14.0,beatAngle=beat-u*1.35;
                double lift=34*u*u*Sin(beatAngle);
                for(int j=0;j<=10;j++){
                    double f=j/5.0-1;
                    double x=-17*u+f*32*(1-u*.91);
                    double z=(19+44*u)*sideIndex;
                    double y=lift+5*(1-f*f)+5*f*u;
                    if(kind==23){x-=13*u*u;y+=5*Sin(f*5+beat)*u;}
                    V n=new V(f*.3,1,-sideIndex*u*Sin(beatAngle)*1.35).Unit();
                    if(Rotate(n).z<0)n=n*(-1);
                    V wing=Mix(bodyTint,Milk,.1+.6*u*u);
                    if(kind==23){
                        wing=Mix(bodyTint,RGB(0x59ffed),.52+.47*Cos(u*12+f*2+beat*.48));
                        if(i==14 || j==0 || j==10)wing=RGB(0xffafff);
                    }
                    Vertex(i*11+j,new V(x,y,z),n,wing,2);
                }
            }
            Grid(14,10);
        }
        V prev=new V(-26,0,0);
        for(int i=1;i<=12;i++){
            double u=i/12.0;
            V p=new V(-26-61*u,Sin(beat-u*4)*u*6,23*u*Sin(beat-3*u));
            Tube(prev,p,3.3-2.6*u,3.1-2.6*u,finTint,0);prev=p;
        }
    }
    void Leaf(V root,V direction,double length,double width,V tint){
        V a=direction.Unit();
        V b=a.Cross(Math.Abs(a.z)<.88?Z:Y).Unit();
        V n=a.Cross(b);
        Oval(root+a*(length*.43),a,b,n,length*.57,width,width*.48,tint,2);
    }
    void RareFeatures(){
        V gold=RGB(0xffbe38);
        if(kind==18){
            for(int j=-1;j<=1;j+=2){
                V basePoint=new V(-2+3*j,23,11*j);
                V axis=new V(-.33+.13*j+.14*Sin(beat+.67*j),1,.53*j);
                Leaf(basePoint,axis,30,7.5,Milk);
                Leaf(basePoint+new V(2,2,2*j),axis,23,4,RGB(0xff9aba));
            }
            Ball(new V(-34,1,0),10,Milk,0);
        }else if(kind==19){
            for(int j=-1;j<=1;j+=2)for(int m=0;m<3;m++){
                double a=.25+m*.72+.14*Sin(beat*.92+m);
                var root=new V(5,9,j*20);
                var dir=new V(-.5+.35*Cos(a),Sin(a),j*Cos(a)).Unit();
                Leaf(root,dir,25,5.5,finTint);
                Ball(root+dir*22,4.1,RGB(0xffcee0),2);
            }
        }else if(kind==20){
            Leaf(new V(-12,23,0),new V(-1,.8,0),19,6,finTint);
            V start=new V(14,22,0);
            for(int i=1;i<=9;i++){
                double u=i/9.0;
                V end=new V(14+27*u,22+20*Sin(2.24*u),6*u*Sin(beat*.42));
                Tube(start,end,1.4,1.35,gold,2);start=end;
            }
            Ball(start,6,gold,0);
            for(int j=0;j<5;j++){
                double angle=j*PI*.4+beat*.22;
                Tube(start,start+new V(12*Sin(angle),12*Cos(angle),0),4,.55,RGB(0xffef76),3);
            }
        }else if(kind==21){
            for(int j=0;j<4;j++){
                double a=beat*.61+j;
                Leaf(new V(10-j*11,18-j*1.8,0),new V(-.4-j*.31,1,.28*Sin(a)),19+j*2,7,RGB(j%2==0?0x9be434:0x17c778));
            }
            Leaf(new V(-12,-19,0),new V(-.8,-1,.3*Sin(beat)),20,6,finTint);
        }else if(kind==22){
            for(int j=-1;j<=1;j++){
                V a=new V(-.36+j*.54,1,.14*Sin(beat+j)).Unit();
                V basePoint=new V(4+j*9,23,0);
                double len=j==0?22:17;
                Leaf(basePoint,a,len,4.7,gold);
                Ball(basePoint+a*len,3.2,RGB(0xffeb72),0);
            }
            for(int j=-1;j<=1;j+=2){
                V a=new V(0,-18,14*j);
                for(int i=1;i<=12;i++){
                    double u=i/12.0;
                    V b=new V(-64*u,-18-23*Sin(2.3*u),14*j+9*u*Sin(beat-4*u));
                    Tube(a,b,2.4-u,2.35-u,RGB(0xffc635),2);a=b;
                }
            }
        }
    }
    void FamilyFins(){
        Tail();
        if(kind!=30)SideFins();
        V accent=RGB(crown[kind]);
        for(int sign=-1;sign<=1;sign+=2){
            if(kind==24){
                Fan(new V(-10,sign*24,0),new V(-.44,sign,.08*Sin(beat)).Unit(),X,31,10,4,beat,true);
            }else if(kind==25){
                Fan(new V(-4,1,sign*20),new V(-.83,0,.55*sign),X,34,25,4,beat,false);
            }else if(kind==26){
                Oval(new V(21,-9,sign*29),X,Y,Z,13,10,7,RGB(0xff9e8d));
            }else if(kind==27){
                for(int i=0;i<3;i++)
                    Oval(new V(10-i*13,20-i*2,sign*9),X,Y,Z,10,8-i,9,Mix(finTint,accent,.25+i*.13));
            }else if(kind==29){
                Leaf(new V(-9,20,sign*8),new V(-.7,.58,sign*.42),22,9,accent);
            }else if(kind==30){
                for(int i=0;i<3;i++){
                    V axis=new V(-.48-i*.27,.49-i*.19+.28*Sin(beat*.7),sign*(.95-i*.23));
                    Leaf(new V(5-i*6,5,sign*14),axis,58-i*6,10-i,Mix(finTint,accent,.78-i*.29));
                }
            }else if(kind==31){
                V prev=new V(31,-6,sign*16);
                for(int i=1;i<=18;i++){
                    double u=i/18.0;
                    V p=new V(31+18*Sin(4.3*u),-6-18*Sin(u*PI)+6*u+3*u*Sin(beat),sign*(16+39*u));
                    Tube(prev,p,2.1-u,2.05-u,RGB(0xffcf74),2);prev=p;
                }
                Ball(prev,2.5,RGB(0xffefac),2);
            }
        }
        if(kind==26 || kind==31)Dorsal(false);
    }
    void Features(){
        if(kind>=32){SecondFeatures();return;}
        if(kind>=24){FamilyFins();return;}
        if(kind==16 || kind==23){
            Manta();
            if(kind==23)for(int j=-1;j<=1;j+=2)
                Leaf(new V(11,10,14*j),new V(-.4,.85,j*.28),18,5,RGB(0xffade7));
            return;
        }
        Tail();
        SideFins();
        if(kind!=11 && kind!=12 && kind!=13 && kind!=21 && kind!=22){
            for(int sign=-1;sign<=1;sign+=2){
                V basePoint=new V(-3,-.78*form.h,sign*.29*form.w);
                V axis=new V(-.90,-.57+.14*Cos(beat+sign*.4),sign*(.42+.18*Sin(beat-.7)));
                Leaf(basePoint,axis,kind==14?18:21,5.8,Mix(finTint,Milk,.26));
            }
        }
        if(kind>=Garden.Common){RareFeatures();return;}
        if(kind==11){
            for(int i=0;i<24;i++){
                double u=i*2.39996,x=i/17.0-.98,l=Math.Sqrt(1-x*x);
                V p=new V(x,Sin(u)*l,Cos(u)*l);
                Tube(p*(30*puff),p*(39*puff),3.8,.45,RGB(0xffb84e),0);
            }
        }else{
            Dorsal(false);
            if(kind==12 || kind==13)Dorsal(true);
            if(kind==12)for(int s=-1;s<=1;s+=2){
                V a=new V(15,-20,6*s);
                for(int i=1;i<=8;i++){
                    double u=i/8.0;
                    V b=new V(15-34*u*u,-20-31*u,s*8+6*u*Sin(beat-u*2));
                    Tube(a,b,1.35,1.15,Milk,2);a=b;
                }
            }
        }
        if(kind==15){
            V prev=new V(3,25,0);
            for(int i=1;i<=12;i++){
                double u=i/12.0;
                V p=new V(3+36*u,25+20*Sin(u*PI)+6*u,6*u*Sin(beat*.72));
                Tube(prev,p,1.75,1.8,finTint,0);prev=p;
            }
            Ball(prev,7,RGB(0xffde53),0);
            Ball(prev+new V(2,3,3),3,RGB(0xfffed5),3);
        }
    }
    public void Fish(int k,double x,double y,double z,double size,double yaw,double pitch,double roll,double phase,bool happy,bool eating,
        double stroke=.67,double bend=0,double lid=0,double expression=0,double signatureAge=-1){
        if(TryDrawCreature(k,false,x,y,z,size,yaw,pitch,roll,phase,happy,eating,stroke,bend,lid,expression,signatureAge))return;
        reaction=expression;
        kind=k;beat=phase;effort=stroke;turn=bend;blink=lid;outlinePending=true;
        if(k>=40){
            reefAnimal=true;Camera(x,y,z,size,yaw,pitch,roll);
            ThirdModel(happy,eating);reefAnimal=false;return;
        }
        int lod=size*density>2.5?2:size*density>=1.21?1:0;
        lock(forms){form=forms[k,lod]??(forms[k,lod]=new Form(k,lod));}
        puff=k==11?(happy?1.16:1+.024*Sin(phase)):1+.007*Sin(phase*.68);
        PoseSpine();
        bodyTint=RGB(coat[k]);finTint=RGB(fin[k]);
        if(k==37)finTint=PrismLight(finTint,0);
        Camera(x,y,z,size,yaw,pitch,roll);
        Hull();Features();Face(happy,eating);
    }
}

