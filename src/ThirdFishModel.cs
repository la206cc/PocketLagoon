using System;

// Batch III. Axes are the local swimming direction, up, and across.
// The section and face share one parametrization, including the rounded cube.
internal sealed partial class FishRenderer {
    static readonly int[] lagoonCoats={0x53c7ae,0x405183,0xfff0dc,0xffe08a,0xd46baa,0xa8e6c0,0xb2b6ee,0xa9b7c6,0x2f3e5c,0x8fd9a8,0xe4c77b,0x6c5a8c,0xb8e8dc};
    static readonly int[] lagoonBellies={0xffefa6,0xffd8a6,0xffe2c2,0xfff6dc,0xffd9e8,0xf2fff6,0xe8eaff,0xe4ecf4,0xc9d6ee,0xe8fff2,0xfff8e6,0xe8e0f8,0xb8e8dc};
    static readonly int[] lagoonTrim={0xffb45e,0xff9564,0xf58aa5,0xf09a4c,0x8c3a66,0xf2c230,0xf2c230,0xc9b8e8,0xc9d6ee,0xffb3c6,0xfff0c9,0xffc4d2,0xfff0c9};
    internal static int Accent3(int k){return lagoonTrim[k-40];}
    V coat3,belly3,trim3;
    double wag;
    V Skin3(double x,double y){
        V c=Mix(coat3,belly3,1-Smooth(kind==48?-.92:-.82,kind==48?-.53:kind==51?-.18:kind==46?.4:-.17,y));
        if(kind==44 || kind==49){
            double mark=Smooth(.26,.74,Cos(x*12-y*.48))*Smooth(.36,.11,x);
            c=Mix(c,kind==49?RGB(0x44af8c):RGB(0xab4686),mark*.85);
        }
        if(kind==50)c=Mix(c,trim3,Smooth(.46,.88,Cos(x*16))*Smooth(.55,.42,x));
        if(kind==45){
            double grid=Math.Max(Cos(x*9.42),Cos(y*9.42));
            c=Mix(c,trim3,Smooth(.89,.998,grid)*Smooth(.77,.59,x));
        }
        return c;
    }

    void RoundBody(V p,double a,double b,double c){
        bool box=kind==45;
        int rows=box?60:SmallReef?24:44,cols=box?64:SmallReef?20:36,n=0;
        for(int i=0;i<=rows;i++){
            double u=PI*i/rows,x=Cos(u),r=Sin(u);
            for(int j=0;j<=cols;j++){
                double v=2*PI*j/cols,y=r*Cos(v),z=r*Sin(v);
                V m=new V(x,y,z);
                if(box){
                    double len=Math.Pow(x*x*x*x+y*y*y*y+z*z*z*z,-.25);
                    m=m*len;
                }
                V norm=box?new V(m.x*m.x*m.x/a,m.y*m.y*m.y/b,m.z*m.z*m.z/c):new V(x/a,y/b,z/c);
                V pos=p+new V(a*m.x,b*m.y,c*m.z+wag*.21*Math.Max(0,-x)*a);
                Vertex(n++,pos,norm.Unit(),Skin3(m.x,m.y),Silk);
            }
        }
        Grid(rows,cols);
    }
    // A swept fin with a curved tip and a convex centre rib.
    void Petal(V root,V end,V wide,double width,double arch,V baseColor,V edge){
        int rows=SmallReef?8:14,cols=SmallReef?8:12,n=0;
        V axis=(end-root).Unit(),normal=axis.Cross(wide).Unit(),upward=normal.Cross(axis);
        for(int i=0;i<=rows;i++){
            double u=(double)i/rows,f=Sin(PI*u),w=width*f*(.61+.8*u);
            V center=Mix(root,end,u)+upward*(arch*f);
            for(int j=0;j<=cols;j++){
                double v=2*PI*j/cols;
                V pt=center+upward*(w*Cos(v))+normal*(w*.32*Sin(v));
                V norm=upward*(.45*Cos(v))+normal*Sin(v)-axis*(.44*Cos(u*PI));
                V tint=Mix(baseColor,edge,Smooth(.3,.96,u));
                tint=Mix(tint,white,.15*f*Math.Pow(Math.Abs(Sin(v)),8));
                Vertex(n++,pt,norm.Unit(),tint,Enamel);
            }
        }
        Grid(rows,cols);
    }
    void PairFins(V p,double a,double b,double c,double scale){
        for(int s=-1;s<=1;s+=2){
            V root=p+new V(.16*a,-.18*b,.86*s*c);
            double press=kind==45?reaction:0;
            V end=root+new V(-15+12*press,-10+4*Sin(beat+1)+23*press,s*(10+4*Cos(beat)))*scale;
            Petal(root,end,Y,5.7*scale,-2*scale,coat3,Mix(belly3,white,.36));
        }
    }
    void Tail3(V p,double len,double height,V color,V tips){
        for(int s=-1;s<=1;s+=2){
            V end=p+new V(-len,height*s,len*wag);
            Petal(p,end,Y,height*.46,-s*height*.12,color,tips);
        }
    }
    void Face3(V p,double a,double b,double c,double eye,bool happy,bool eating){
        bool narrow=kind==43 || kind==44 || kind==50;
        for(int s=-1;s<=1;s+=2){
            double h=kind==47?.16:kind==44?.04:.17;
            double z=kind==45?.58:kind==46?.79:kind==47?.70:.64;
            double x=Math.Sqrt(1-z*z-h*h);
            V normal=new V(x/a,h/b,z*s/c).Unit();
            if(kind==45){x=.97;normal=new V(.97,.03,.23*s).Unit();}
            V pt=p+new V(x*a,h*b,s*z*c);
            double r=eye*(kind==45 && s<0?.60:1);
            if(kind==42){
                V cheek=p+new V(.47*a,-.27*b,s*.74*c);
                double puff=1+reaction*(.26+.14*Sin(beat*2));
                Egg(cheek,11.5*puff,9.4*puff,9.4*puff,trim3,Enamel);
                Mark(cheek+normal*(9.82*puff),normal,2.45,1.04,RGB(0xffdacc));
            }
            if(kind==47)Mark(pt-Y*(r*.84),normal,r*.91,r*.43,trim3,1.9);
            if(kind==40 || kind==49)Mark(pt-Y*(r*1.1),normal,r*.91,r*.43,RGB(0xffb2aa),1);
            if(happy && kind!=44 && kind!=48 || blink>.84 || kind==43 && reaction>.3){
                Smile(pt+normal*.62+Y*1.2,normal,r*.85,-r*.48,Math.Max(.69,r*.18));
            }else if(narrow){
                Mark(pt+normal*.38,normal,r,kind==44?1.62:1.11,midnight,.65);
                if(kind==44){
                    V tip=normal.Cross(Y)*(s*4);
                    Tube(pt+tip+Y*5,pt-tip+Y*(2-2*reaction),1.27,.96,midnight,Flat);
                }
            }else{
                if(kind==47 || kind==48 || kind==41){
                    // Embed the eye into the head so its far rim stays attached in profile.
                    Mark(pt-normal*(r*.29),normal,r*1.2,r*1.24*(1-.84*blink),kind==41?trim3:white,r*.77);
                    pt+=normal*(r*.23);
                }
                if(kind==47)pt+=Y*(reaction*1.4);
                double open=1-.84*blink;
                V across=normal.Cross(Y).Unit();
                if(kind!=47 && kind!=48 && kind!=41)
                    Mark(pt-normal*.56,normal,r*1.14,r*1.22*open,white,r*.34);
                Oval(pt,across,across.Cross(normal),normal,r,r*1.08*open,r*.35,midnight,1);
                if(kind==52){
                    V center=pt+normal*(r*.38),wide=normal.Cross(Y).Unit();
                    Mark(center,normal,.98,r*.76,trim3);
                    Oval(center,wide,Y,normal,r*.68,1,.44,trim3,Flat);
                }
            }
        }
        V mouth=p+new V(a*.984,-.17*b,0);
        if(kind==40)return;
        if(kind==46 || kind==42 || kind==47 || kind==51 || eating){
            double r=kind==46?9+reaction*(2+2*Sin(beat*2)):kind==42?5.55+2*reaction:eating?4:2.28;
            double lip=kind==46?6:1;
            Egg(mouth,lip+1,r*1.14,r*1.12,kind==46?RGB(0xd7c9ff):Mix(belly3,trim3,.33));
            V opening=mouth+X*(lip+.84);
            Egg(opening,1.4,r*.93,r*.87,RGB(0x482038),Flat);
            Mark(opening+X*1.24-Y*(r*.55),X,r*.53,r*.22,RGB(0xff8999));
        }else if(kind==49 || kind==41 || happy && kind!=44)
            Smile(mouth+X*.38,X,eye*.68,eye*.42,.82);
        else Mark(mouth+X*.29,X,kind==44?7:3.12,kind==44?1.6:.91,midnight,.62);
    }
    void Nessie(bool happy,bool eating){
        double lift=reaction;
        V body=new V(-10,-15,0);
        Egg(body,31,16,19,coat3);
        PairFins(body,26,14,17,1);
        Tail3(body-X*22,26,12,coat3,belly3);
        for(int i=0;i<4;i++)Egg(body+new V(-22+i*9,10+3*Sin(i),0),4.9,7,3,trim3);
        for(int j=0;j<=20;j++){
            double u=j/20.0;
            curve[j]=new V(8+14*Sin(PI*u)+u*(10*lift-5),-16+u*(42+13*lift),2*Sin(beat*.57)*u);
            widths[j]=13-5*Sin(u*PI*.8);
        }
        Ball(curve[0],12.9,coat3,Silk);
        Strand(20,Z,coat3,RGB(0x80e3bd));
        V head=curve[20]+X*4;
        for(int s=-1;s<=1;s+=2){
            V ear=head+new V(-6,8,7*s);
            Petal(ear,ear+new V(-12,11+3*lift,7*s),Y,4,2,trim3,belly3);
        }
        Egg(head,17,13,15,RGB(0x80e3bd));
        Egg(head+new V(10,-5.1,0),10,6,10,belly3);
        Face3(head,17,13,15,4.2,happy,eating);
        Smile(head+new V(20,-5,0),X,2.7,1.31,.62);
    }
    void Watchman(bool happy,bool eating){
        V p=new V(21,5,0);
        for(int j=0;j<=32;j++){
            double u=j/32.0;
            curve[j]=p+new V(-88*u,-11*Sin(u*PI*1.56),14*u*Sin(beat-u*6));
            widths[j]=17-15*u;
        }
        Strand(32,Y,coat3,RGB(0x68bfd0));
        Tail3(curve[31],16,10,RGB(0x68bfd0),trim3);
        for(int j=5;j<=26;j+=3){
            V at=curve[j]+Y*(widths[j]*.87);
            Petal(at,at+new V(-9,10-j*.16,0),Y,3.7,2,trim3,belly3);
        }
        for(int j=0;j<3;j++)for(int s=-1;s<=1;s+=2){
            V knee=curve[4+j*5]+new V(0,-5,(12-j*2)*s);
            double step=beat*1.7+j*2+s*PI/2;
            V foot=knee+new V(3+4*reaction*Sin(step),-14+reaction*5*Math.Max(0,Cos(step)),4*s);
            Tube(knee,foot,4.2,2.9,coat3,0);
            Egg(foot,5.6,3.3,3.9,trim3);
        }
        Egg(p,23,21,22,coat3);
        Egg(p-Y*11+X*4,18,10.4,18,belly3);
        for(int s=-1;s<=1;s+=2){
            V root=p+new V(-5,10,11*s);
            Petal(root,root+new V(-18,14,9*s),Y,6,3,RGB(0x52aca7),trim3);
        }
        Face3(p,23,21,22,6,happy,eating);
    }
    void Streamers(V root,bool silk){
        for(int s=-1;s<=1;s+=2){
            int n=0;
            for(int j=0;j<=28;j++){
                double u=j/28.0;
                double wave=Sin(beat*(silk?.68:1.16)-u*6+s*.8+reaction*(silk?5:9));
                V p=root+new V(-(silk?123:45)*u, u*((silk?19:15)*s+(silk?16:5)*wave+reaction*10*s),u*(s*7+wave*12));
                double w=(silk?2.9:2.2)*(.3+Sin(u*PI)*.92);
                for(int i=-2;i<=2;i++){
                    double v=i*.5;
                    V norm=new V(wave*.34,v*.64,.97).Unit();
                    Vertex(n++,p+new V(0,w*v,w*(.4-v*v*.51)),norm,
                        Mix(trim3,silk?white:belly3,Math.Abs(v)*.6+.28*wave),Silk);
                }
            }
            Grid(28,4);
        }
    }
    void Gown(V p){
        int n=0;
        double spread=.9+reaction*.34;
        for(int j=0;j<=12;j++){
            double f=j/12.0;
            for(int i=0;i<=64;i++){
                double a=2*PI*i/64,fold=Cos(8*a+f*1.7+beat*.55);
                double r=(.42+.63*f*spread+.10*fold*f);
                V point=p+new V(32*Cos(a)*r-f*(13+3*Sin(beat)), -9-f*(34+3.6*fold+2*Sin(beat+a)-7*reaction),24*r*Sin(a));
                V normal=new V(Cos(a),-.37,Sin(a)).Unit();
                V tint=Mix(RGB(0x72cfc6),RGB(0xf0fff6),.48+.37*fold);
                Vertex(n++,point,normal,Mix(tint,trim3,Smooth(.86,1,f)),Silk);
            }
        }
        Grid(12,64);
    }
    void ThirdModel(bool happy,bool eating){
        int id=kind-40;
        coat3=RGB(lagoonCoats[id]);belly3=RGB(lagoonBellies[id]);trim3=RGB(lagoonTrim[id]);
        wag=(.23+.13*effort)*Sin(beat)+.16*turn;
        if(kind==40){Nessie(happy,eating);return;}
        if(kind==41){Watchman(happy,eating);return;}
        if(kind==49){
            double a=.25*Sin(beat*.56)+reaction*PI;
            for(int s=-1;s<=1;s+=2){
                V center=new V(8+s*(12*Cos(a)-15*Sin(a)),s*17*Cos(a),s*(8+18*Sin(a)));
                RoundBody(center,22,13.6,13);
                Tail3(center-X*17,18,12,trim3,RGB(0xff739b));
                PairFins(center,22,13.6,13,.6);
                Face3(center,22,13.6,13,4.3,happy,eating);
            }
            return;
        }
        V p=new V(8,0,0);
        double length=33,height=21,width=21,eye=5.8;
        switch(kind){
            case 42:length=height=width=29+reaction*2;eye=7;break;
            case 43:length=44;height=11;width=12;eye=4;p=X*16;break;
            case 44:length=21;height=29;width=14;p+=Y*-10;eye=4.7;break;
            case 45:length=height=width=26;eye=6.3;break;
            case 46:eye=7.3;break;
            case 47:height=24;width=24;eye=11.7;break;
            case 48:eye=6.2;break;
            case 50:length=42;height=15;width=15;eye=4.6;break;
            case 51:p=X*20;break;
            case 52:p+=Y*12;BeginBell(88);veil=171;Gown(p);veil=204;break;
        }
        RoundBody(p,length,height,width);
        if(kind==52)veil=0;
        V tail=p-X*(length*.84)+Z*(wag*length*.18);
        if(kind==43 || kind==51){
            Tail3(tail,kind==43?25:21,kind==43?12:17,coat3,kind==51?RGB(0xa590be):trim3);
            Streamers(tail,kind==51);
        }else if(kind==46){
            for(int i=-2;i<=2;i++){
                double angle=i*(.31+.12*reaction);
                Petal(tail,tail+new V(-34*Cos(angle),34*Sin(angle),wag*32),Y,6.2,0,
                    trim3,RGB(0x8b87dc));
            }
        }else{
            double l=kind==48?12:kind==45?22:kind==50?22:25;
            Tail3(tail,l,l*.8,coat3,kind==44?trim3:belly3);
        }
        if(kind==44){
            for(int i=0;i<4;i++){
                V root=p+new V(9-i*7,15,0);
                Petal(root,root+new V(-18-i*2,46-i*7+reaction*8,0),X,8-i*.75,7,coat3,trim3);
            }
        }
        if(kind==47){
            for(int s=-1;s<=1;s+=2)for(int i=0;i<5;i++){
                double x=-.68+i*.168,y=.16+.25*Sin(i*3.9);
                V normal=new V(x,y,s*Math.Sqrt(1-x*x-y*y));
                Mark(p+new V(x*length,y*height,width*normal.z),normal,1.5,1.5,Mix(belly3,white,.68),.7);
            }
        }
        PairFins(p,length,height,width,kind==48?.34:kind==43?.53:kind==45?1+reaction*.47:.87);
        Face3(p,length,height,width,eye,happy,eating);
    }
}
