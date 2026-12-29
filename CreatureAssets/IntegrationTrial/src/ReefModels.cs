using System;

// Local axes: +X points out of the face, +Y points up. All parts stay in
// model space so the shop, the orbit camera and the tank share one pose.
internal sealed partial class FishRenderer {
    bool reefAnimal;
    bool SmallReef {get{return mul<2.35;}}
    const int Flat=3,Enamel=4,Nacre=5,Prism=6,Silk=7;
    static readonly V midnight=RGB(0x211727);
    V ReefPaint(V n,V c,int finish){
        double light=Sat(.48+.48*keyAmount*(reefKeyX*n.x+reefKeyY*n.y+reefKeyZ*n.z));
        double rim=1-Smooth(.03,.46,n.z);
        double shine=reefSpecX*n.x+reefSpecY*n.y+reefSpecZ*n.z;
        if(finish==Nacre){
            V pearl=Mix(RGB(0xffacd9),RGB(0x7798ee),Smooth(-.8,-.25,n.y));
            pearl=Mix(pearl,RGB(0xf8fdff),Smooth(.18,.98,shine));
            pearl=Mix(pearl,RGB(0xdac6ff),.68*rim);
            return Mix(pearl,white,Smooth(.91,.982,-.16*n.x+.39*n.y+.906*n.z));
        }
        if(finish==Prism){
            double v=Sat(Math.Abs(n.z));
            V tint=Mix(c,RGB(0xb599fc),.40*(1-v));
            tint=Mix(tint,RGB(0xffbfdb),.76*(1-Smooth(.02,.17,Math.Abs(v-.41))));
            tint=Mix(tint,RGB(0xffefb8),.54*(1-Smooth(.00,.09,Math.Abs(v-.53))));
            tint=Mix(tint,RGB(0xffefff),1-Smooth(.12,.27,v));
            return Mix(tint,white,Smooth(.962,.999,shine)*.83);
        }
        V dark=new V(c.x*.69+13,c.y*.57+10,c.z*.82+24);
        double low=Sat(1.09*(1-light)*(1-light)+.20*rim);
        V lit=Mix(c,dark,low);
        lit=Mix(lit,reefHighlight,Smooth(.56,1,light)*.16*highlightAmount);
        lit=Mix(lit,reefRim,.15*rimAmount*Smooth(.55,.95,-n.y));
        double glossy=finish==Enamel?.68:finish==Silk?.17:.37;
        return Mix(lit,white,glossy*(.51*Smooth(.89,.998,shine)+.49*Smooth(.982,.997,shine)));
    }
    // Keep only the rectangle behind the jelly. Blend the nearest fragment
    // once, against that same background even where several ribbon faces meet.
    int[] below;
    int veil,bx,by,bw;
    void BeginBell(int radius=46){
        int reach=(int)Math.Ceiling(mul*radius)+2;
        bx=Math.Max(0,(int)ox-reach);by=Math.Max(0,(int)oy-reach);
        bw=Math.Min(w,(int)ox+reach)-bx;
        int bh=Math.Min(h,(int)oy+reach)-by;
        if(bw<=0 || bh<=0)return;
        if(below==null || below.Length<bw*bh)below=new int[bw*bh];
        for(int i=0;i<bh;i++)Array.Copy(pixels,(i+by)*w+bx,below,i*bw,bw);
    }
    int GlazePixel(int x,int y,int r,int g,int b){
        int bg=below[(y-by)*bw+x-bx];
        int a=veil,inv=255-a;
        return (a+((int)((uint)bg>>24)*inv+127)/255)<<24 |
            ((r*a+((bg>>16)&255)*inv+127)/255)<<16 |
            ((g*a+((bg>>8)&255)*inv+127)/255)<<8 |
            (b*a+(bg&255)*inv+127)/255;
    }
    void Egg(V p,double a,double b,double c,V color,int finish=0){
        Oval(p,X,Y,Z,a,b,c,color,finish);
    }
    void Mark(V p,V facing,double w,double h,V color,double depth=.43,int finish=Flat){
        V side=facing.Cross(Math.Abs(facing.y)>.96?X:Y).Unit();
        Oval(p,side,side.Cross(facing),facing,w,h,depth,color,finish);
    }
    void BrightEye(V at,V normal,double width,double height,V color,bool fleck=true){
        V across=normal.Cross(Y).Unit(),upward=across.Cross(normal);
        double thick=.35*width;
        Oval(at,across,upward,normal,width,height,thick,color,Flat);
        V glint=at+upward*(height*.37)+across*(width*.31)+normal*(.9*thick);
        Mark(glint,normal,width*.279,width*.279,white,.22);
        if(fleck)Mark(at-upward*(height*.43)-across*(width*.41)+normal*(thick*.85),normal,width*.108,width*.108,RGB(0xcfe8ff),.14);
    }
    void Smile(V at,V normal,double width,double depth,double stroke){
        V across=normal.Cross(Y).Unit(),upward=across.Cross(normal);
        V last=at-across*width+upward*depth;
        Ball(last,stroke,midnight,Flat);
        for(int i=1;i<=12;i++){
            double u=i*PI/12;
            V p=at-across*(width*Cos(u))+upward*(depth*(1-Sin(u)))+normal*(.18*Sin(u));
            Tube(last,p,stroke,stroke,midnight,Flat);
            if(i==12)Ball(p,stroke,midnight,Flat);
            last=p;
        }
    }
    readonly V[] curve=new V[49];
    readonly double[] widths=new double[49];
    // Parallel transport prevents twists as a strand bends past vertical.
    void Strand(int steps,V radial,V root,V tip,int finish=0,bool pads=false){
        // Use fewer cross sections in the tank than in the inspection view.
        int n=0,stride=SmallReef && steps>=12 && steps%2==0?2:1,around=SmallReef?8:12;
        for(int j=0;j<=steps;j+=stride){
            V axis=(curve[Math.Min(j+1,steps)]-curve[Math.Max(j-1,0)]).Unit();
            V cross=axis.Cross(radial).Unit();radial=cross.Cross(axis);
            double f=j/(double)steps;
            for(int i=0;i<=around;i++){
                double u=i*2*PI/around;
                V dir=radial*Cos(u)+cross*Sin(u);
                V tint=Mix(root,tip,f);
                if(finish==Prism)tint=Mix(tint,RGB(0xffadb8),.67*Smooth(.21,.9,Sin(u+f*3)));
                if(pads)tint=Mix(tint,RGB(0xff799e),Smooth(.36,.88,-Cos(u)));
                Vertex(n++,curve[j]+dir*widths[j],dir,tint,finish);
            }
        }
        Grid(steps/stride,around);
        Ball(curve[steps],widths[steps],tip,finish);
    }
    void Gleam(V p,V normal,double r){
        V horizontal=normal.Cross(Y).Unit(),vertical=horizontal.Cross(normal);
        for(int i=0;i<=16;i++){
            double u=i*PI/8;
            V q=p+(horizontal*(.72*Cos(u))+vertical*Sin(u))*(r*(.26+.74*Math.Pow(Cos(2*u),8)));
            Vertex(i,q,normal,white,Flat);
        }
        Vertex(17,p+normal*.2,normal,white,Flat);
        for(int i=0;i<16;i++)Triangle(i,i+1,17,0);
    }
    V BellPoint(double u,double v,double radius,double height,out V norm){
        double rim=Smooth(1.12,1.82,v),lobe=Cos(9*u);
        V side=X*Cos(u)+Z*Sin(u);
        norm=(side*Sin(v)+Y*Cos(v)+side.Cross(Y)*(.31*rim*Sin(9*u))).Unit();
        return side*(radius*Sin(v)+rim*(3.25+1.24*lobe))+Y*(6+height*Cos(v)-rim*(.85+1.32*lobe));
    }
    void Jelly(double a,double joy){
        BeginBell();
        double pulse=.5+.5*Sin(a),r=24.6-2.8*pulse,h=22+3.1*pulse;
        veil=194;
        for(int j=0;j<7;j++){
            double t0=j*PI*2/7;
            V from=new V(10*Cos(t0),4,16*Sin(t0));
            double length=28.7+4*Cos(2*t0)+2*Sin(t0)+2*pulse;
            for(int k=0;k<=18;k++){
                double v=k/18.0;
                V sway=new V(2.7*Cos(a-v*5+t0),0,(4+joy*2)*Sin(a-v*6.2+.22*j));
                curve[k]=from+new V(3*v*Cos(t0),-length*v,6*v*Sin(t0))+sway*(.39+.61*v);
                widths[k]=2.8-.64*v-1.42*Smooth(.73,1,v);
            }
            Strand(18,X,RGB(0x87beff),j%2==0?RGB(0x91f6ff):RGB(0xf9bdff),Prism);
        }
        int n=0,rows=SmallReef?16:26,cols=SmallReef?54:90;
        veil=199;
        for(int j=0;j<=rows;j++)for(int i=0;i<=cols;i++){
            double u=i*2*PI/cols,v=j*1.82/rows;
            V normal;
            V p=BellPoint(u,v,r,h,out normal);
            V c=Mix(RGB(0x94bdfe),RGB(0x9dffff),Smooth(0,.88,Cos(u)*Sin(v))*.87);
            c=Mix(c,RGB(0xffdef2),.62*Smooth(19,26,p.y));
            if(j==rows)c=RGB(0xfffbff);
            Vertex(n++,p,normal,c,j==rows?Flat:Prism);
        }
        Grid(rows,cols);
        veil=0;
        for(int s=-1;s<=1;s+=2){
            V norm,p=BellPoint(s*.364,1.325,r,h,out norm);
            BrightEye(p,norm,2.77,3.33,RGB(0x1c2a48));
            p=BellPoint(s*.53,1.48,r,h,out norm);
            Mark(p+norm*.11,norm,3.15,2.08,RGB(0xffa4c7),.55,Silk);
        }
        // Follow the expanding bell at the smile, including its lobed lower edge.
        V last=new V();
        for(int i=0;i<=12;i++){
            double angle=PI*i/12;
            V facing,p=BellPoint(.115*Cos(angle),1.389+.058*Sin(angle),r,h,out facing);
            p+=X*.27;
            if(i>0)Tube(last,p,.55,.55,RGB(0x293755),Flat);
            if(i==0 || i==12)Ball(p,.55,RGB(0x293755),Flat);
            last=p;
        }
        for(int i=0;i<31;i++){
            double u=i*2.4,v=.35+(i*19%31)*.042;
            if(v>.96 && Cos(u)>.77)continue;
            V normal,p=BellPoint(u,v,r,h,out normal);
            if(i==1 || i==10 || i==21 || i==29)Gleam(p+normal*.16,normal,1.7+.35*Sin(i+a));
            else Mark(p+normal*.15,normal,.26+i%3*.092,.26+i%3*.092,white,.21);
        }
        V nn,glow=BellPoint(.38,.84,r,h,out nn);
        Gleam(glow+nn*.42,nn,2.68);
        glow=BellPoint(-.83,1.16,r,h,out nn);Gleam(glow+nn*.49,nn,2.34);
        glow=BellPoint(1.07,1.34,r,h,out nn);Gleam(glow+nn*.49,nn,1.66);
    }
    void Scallop(double a,double joy){
        // The two thick valves rotate around a common hinge. The pink lip
        // folds over the edge of the purple lining into a ribbed outer shell.
        double open=joy+(1-joy)*(.58+.42*Cos(a));
        V hinge=new V(-18,-5,0);
        for(int s=-1;s<=1;s+=2){
            double angle=s>0?.04+1.27*open:-.045;
            V axis=X*Cos(angle)+Y*Sin(angle),outward=(Y*Cos(angle)-X*Sin(angle))*s;
            V center=hinge+axis*17.6;
            int n=0,around=SmallReef?54:108;
            for(int j=0;j<=22;j++)for(int i=0;i<=around;i++){
                double u=i*2*PI/around,petal=.5+.5*Cos(9*u);
                V dir=axis*Cos(u)+Z*Sin(u);
                double lobe=1-.093*Math.Pow(1-petal,2);
                bool inner=j<=10;
                double f=inner?.884*j/10:j==11?.946:(22-j)*.1;
                double x=f*Cos(u)*18.8*lobe,z=f*Sin(u)*24.52*lobe;
                double height=inner?5.3*(1-Math.Pow(f/.884,2)):10.7*Math.Sqrt(Math.Max(0,1.001-f*f));
                if(j==11)height=-.32;
                height+=(1.04*petal-.52)*Sin(f*PI);
                V pt=center+axis*x+Z*z+outward*height;
                V normal=(outward*(inner?-1:Math.Sqrt(Math.Max(0,1-f*f)))+dir*(inner?-f*.75:f)
                    +dir.Cross(outward)*(.21*f*Sin(9*u))).Unit();
                if(j==11)normal=outward*-1;
                V color=inner?Mix(RGB(0x7d35aa),RGB(0xdf87de),.56*(1-f)+.14*petal):Mix(RGB(0x9634b9),RGB(0xf690ec),.2+.65*petal);
                if(j==10 || j==11 || j==12)color=j==11?RGB(0xffb5fb):RGB(0xffdaff);
                Vertex(n++,pt,normal,color,j>=10 && j<=12?Flat:Silk);
            }
            Grid(22,around);
        }
        Egg(hinge,3.8,2.4,8,RGB(0xb649c4));
        for(int i=0;i<8;i++){
            double u=i*PI/4;
            V v=X*Cos(u)+Z*Sin(u);
            Oval(new V(0,-6,0)+X*(6*Cos(u))+Z*(9*Sin(u)),v,Y,v.Cross(Y),
                8.44,3.75,7.15,RGB(0xff82b6),Silk);
        }
        double size=Smooth(.1,.94,open);
        Egg(new V(4,-5.7+10.3*size,0),7.8+2.68*size,1.5+8.98*size,7.8+2.68*size,white,Nacre);
    }
    void Chela(int s,double a,double joy){
        V red=RGB(0xfa3224),dark=RGB(0xba1725);
        double wave=1.5*Sin(a+s*1.5)+joy*(7+3*Cos(5*a));
        V root=new V(5,-3,15*s),joint=new V(6,-2,s*25),basePt=new V(7,4+wave,27*s);
        Tube(root,joint,3.7,4.6,dark,0);
        Ball(joint,4.64,red,0);
        Tube(joint,basePt,4.53,4.21,red,0);
        // Taper the thumb and opposing finger along two curved spines.
        V palm=basePt+Y*4;
        Egg(palm,6.6,6.7,8.25,red);
        for(int i=-1;i<=1;i+=2){
            double gape=.66+.24*Sin(2*a+s)+joy*.53;
            for(int j=0;j<=12;j++){
                double f=j/12.0;
                double bend=i*(3.52+1.3*Sin(f*PI)+(gape*3-3.52)*f);
                curve[j]=palm+Z*(s*(bend+1.9*f))+Y*(.3+(11.3+1.74*i)*f)+X*(1.12*f);
                widths[j]=(i==1?5.75:4.85)*(.95-.86*Math.Pow(f,1.95));
            }
            Strand(12,X,red,RGB(0xff5226),Enamel);
            if(i==1)Mark(curve[5]+new V(4.44,1,.97*s),new V(.93,.22,.28*s).Unit(),.88,2.38,RGB(0xffab8e),.39,Silk);
        }
    }
    V CrabFace(double z,double y,double extra){
        return new V(15*Math.Sqrt(Math.Max(0,1-z*z/441-y*y/169))+extra,y,z);
    }
    void Crab(double a,double joy){
        V red=RGB(0xfc3821),dark=RGB(0xd91e1a);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<4;j++){
                double step=a*2.7+j*PI+1.5*s;
                V root=new V(-10+j*6,-5,s*13),foot=root+new V(-6+j*3,-11.5+2.1*Sin(step),s*(20-j*4+1.7*Cos(step)));
                V knee=Mix(root,foot,.65)+Y*7;
                Tube(root,knee,3.43,3.04,dark,0);
                Ball(knee,3.18,red,0);
                for(int k=0;k<=7;k++){
                    double f=k/7.0;
                    curve[k]=Mix(knee,foot,f)+Z*(1.34*Sin(PI*f)*s);
                    widths[k]=3.1+.71*Sin(PI*f)-2.15*f*f;
                }
                Strand(7,X,red,RGB(0xe01a17),0);
            }
            Chela(s,a,joy);
        }
        Egg(new V(),15,13,21,red);
        Egg(Y*(-8.04),12.4,5.15,17,RGB(0xff9861));
        for(int s=-1;s<=1;s+=2){
            V n=new V(.996,.03,s*.084).Unit(),side=n.Cross(Y).Unit();
            V socket=new V(10,9.3,s*8.46);
            Egg(socket,6.7,8.72,7.98,RGB(0xb3221d));
            Oval(socket+n*2.88,side,Y,n,7.41,7.86,6.13,RGB(0xfff8ef),Silk);
            BrightEye(socket+n*8.52-side*(1.12*s)+Y*.24,n,4.2,4.76,RGB(0x241315),false);
            Mark(CrabFace(s*13,.05,.1),new V(.85,0,s*.52),3.12,2.06,RGB(0xff9871),.6,Silk);
        }
        int m=0;
        for(int j=0;j<=10;j++)for(int i=0;i<=20;i++){
            double u=(i-10)*.1,fr=j*.1;
            double y=1.1+1.26*u*u-fr*(.45+(6.4+joy)*Math.Sqrt(1-u*u));
            V color=RGB(0x411221);
            Vertex(m++,CrabFace(5.5*u,y,.24),X,color,Flat);
        }
        Grid(10,20);
        m=0;
        for(int j=0;j<=4;j++)for(int i=0;i<=20;i++){
            double u=(i-10)*.1,z=u*.71;
            double y=1.1+1.26*z*z-.45-(6.4+joy)*Math.Sqrt(1-z*z);
            y+=.12+(1-u*u)*2.65*j/4;
            Vertex(m++,CrabFace(5.5*z,y,.46),X,RGB(0xff6461),Flat);
        }
        Grid(4,20);
    }
    // A single profile sweeps down the neck into the belly and then spirals
    // inward. The boundary between pale belly and coral back follows the bend.
    void Seahorse(double a,double joy){
        V butter=RGB(0xffdf71),peach=RGB(0xff9978),amber=RGB(0xffb858);
        for(int i=0;i<=24;i++){
            double f=i/24.0;
            curve[i]=new V(-1+3.1*Sin(f*PI*1.52)-2.4*f,13-37*f,0);
            widths[i]=3.4+5.9*Math.Pow(Sin(PI*f),2);
        }
        V root=curve[24];
        for(int i=1;i<=24;i++){
            double f=i/24.0,u=f*(PI*2.37+.27*Sin(a)+.21*joy),r=7.15-5.73*f;
            curve[i+24]=root+new V(7.15-r*Cos(u),-r*Sin(u),.88*Sin(a)*f);
            widths[i+24]=3.4-2.44*f;
        }
        int n=0,sides=SmallReef?16:32;
        for(int i=0;i<=48;i++){
            V axis=(curve[Math.Min(48,i+1)]-curve[Math.Max(0,i-1)]).Unit(),front=Z.Cross(axis).Unit();
            for(int j=0;j<=sides;j++){
                double u=j*2*PI/sides,belly=Cos(u);
                V dir=front*belly+Z*Sin(u);
                V tint=Mix(RGB(0xff9892),RGB(0xffe682),Smooth(.02,.17,belly));
                if(i%3==0 && i<24 && belly>.14)tint=Mix(tint,RGB(0xfaa443),.57);
                tint=Mix(tint,RGB(0xf47664),Smooth(20,38,i));
                V pos=curve[i]+(front*belly+Z*(.84*Sin(u)))*widths[i];
                Vertex(n++,pos,dir,tint,Silk);
            }
        }
        Grid(48,sides);
        Ball(curve[48],.97,peach,0);
        for(int s=-1;s<=1;s+=2)for(int j=5;j<26;j+=4){
            V nrm=new V(-.4,0,s*.92);
            Mark(curve[j]+new V(-.38,0,s*.788)*widths[j],nrm,.7,.7,j%8<4?RGB(0xffd489):RGB(0xe56946),.25);
        }
        // Rounded fan fin and contrasting rays, hinged at the back.
        V fanRoot=new V(-5,-6,0);
        n=0;
        for(int j=0;j<=12;j++)for(int i=0;i<=24;i++){
            double v=j/12.0,u=(i-12)*.064;
            V dir=new V(-Cos(u),Sin(u),0);
            double bend=v*2.8*Sin(5*a+2*u);
            V pt=fanRoot+dir*((10.5-2*u*u)*v)+Z*bend;
            if(j==12)curve[i]=pt;
            V tint=Mix(RGB(0xffb076),RGB(0xe87a52),i%4==0?.79:.06);
            Vertex(n++,pt,new V(bend*.1,.18,1).Unit(),tint,0);
        }
        Grid(12,24);
        for(int i=0;i<24;i++)Tube(curve[i],curve[i+1],.35,.35,peach,0);
        for(int s=-1;s<=1;s+=2){
            V at=new V(-4.4,-5.7,s*6);
            Oval(at,X,Y,Z,2.25,3.55,1.28,RGB(0xf78959));
            for(int j=-1;j<=1;j++)Tube(at+new V(-2,j*1.36,s*.66),at+new V(.85,j*.84,s*1.26),.23,.23,RGB(0xffc48b),0);
        }
        // Coral crest wraps over the brow and down the nape.
        V head=new V(2.8,16,0);
        n=0;
        for(int j=0;j<=48;j++){
            double u=-.87+j*.062,bulge=1.32-2.67*Math.Pow(.5+.5*Cos(j*PI/4),2);
            V dir=new V(-Cos(u),Sin(u),0);
            double lobe=(3.53+bulge*.62)*(.57+.43*Sin(j*PI/48));
            V c=head+dir*(13.12+bulge*.59);
            for(int i=0;i<=16;i++){
                double v=i*PI/8;
                V q=dir*Cos(v)+Z*Sin(v);
                Vertex(n++,c+q*lobe,q,Mix(peach,RGB(0xf46657),.22-.19*bulge),0);
            }
        }
        Grid(48,16);
        Egg(head,13.23,12.76,11.86,butter,Silk);
        for(int i=0;i<=14;i++){
            double f=i/14.0;
            curve[i]=head+new V(7+12*f,-3-4.9*Sin(f*2.24)+1.4*f*f,0);
            widths[i]=5.6-3.85*f+.67*f*f;
        }
        Strand(14,Z,butter,butter,Silk);
        for(int s=-1;s<=1;s+=2){
            V normal=new V(.31,0,s*.951);
            V at=head+new V(3.43,-.03,s*11.18);
            Mark(at,normal,4.98,5.19,RGB(0xfffefa),1.12);
            BrightEye(at+normal*.97+X*.54+Y*.24,normal,3.65,3.95,RGB(0x261922),false);
            Mark(head+new V(-1.72,-5.2,s*10.79),new V(-.12,-.39,s*.91),2.86,1.9,RGB(0xffac79),.64,Silk);
            for(int j=0;j<3;j++){
                double v=(j-1)*.43;
                V p=head+new V(11*Sin(v),10*Cos(v),s*7.26);
                Mark(p,new V(Sin(v)*.75,.71,s*.59).Unit(),1.15,.85,amber,.56);
            }
        }
    }
    void Octopus(double a,double joy){
        V pink=RGB(0xffb5c5);
        // Arms sweep out in eight directions. Each curls on its own phase
        // and carries its row of suckers around the underside of the tip.
        for(int s=-1;s<=1;s+=2)for(int j=0;j<4;j++){
            double wave=Sin(a+j*1.52+s*.92),bounce=wave*3+joy*6;
            V start,c1,c2,end;
            if(j==0){
                start=new V(7,-8,4*s);c1=new V(13,-14,12*s);
                c2=new V(19,-24,14*s);end=new V(22,-23+bounce*.6,(5+wave)*s);
            }else if(j==1){
                start=new V(5,-8,10*s);c1=new V(7,-12,18*s);
                c2=new V(12,-17,25*s);end=new V(14,-9+bounce,28*s);
            }else if(j==2){
                start=new V(-4,-7,11*s);c1=new V(-7,-6,20*s);
                c2=new V(-9,6+bounce,29*s);end=new V(-11,-1+bounce,31*s);
            }else{
                start=new V(-8,-7,5*s);c1=new V(-20,-8,9*s);
                c2=new V(-23,-19,20*s);end=new V(-27,-13+bounce,21*s);
            }
            for(int k=0;k<=18;k++){
                double f=k/18.0,b=1-f;
                curve[k]=start*(b*b*b)+c1*(3*b*b*f)+c2*(3*b*f*f)+end*(f*f*f);
                widths[k]=6.31-3.59*f;
            }
            Strand(18,Y,pink,RGB(0xffadc3),Silk,true);
            for(int k=7;k<18;k+=3){
                V tangent=(curve[k+1]-curve[k-1]).Unit();
                V under=(new V(.61,-1,0)-tangent*(tangent.x*.61-tangent.y)).Unit();
                V c=curve[k]+under*(widths[k]*.99);
                Mark(c,under,1.05,1.05,RGB(0xda6083),.31);
                Mark(c+under*.25,under,.68,.68,RGB(0xffc0d0),.18);
            }
        }
        Egg(Y*(-8),15.5,6.35,15.5,pink,Silk);
        Egg(Y*9,19.7,18.3,20.44,pink,Silk);
        for(int s=-1;s<=1;s+=2){
            V normal=new V(.91,-.16,.38*s).Unit();
            BrightEye(new V(18.14,5.5,s*7.78),normal,3.45,4.26,RGB(0x160e20));
            Mark(new V(15.05,.11,s*8.95),new V(.78,-.47,.42*s).Unit(),2.69,1.52,RGB(0xfd7898),.64);
        }
        Smile(new V(18.53,2.55,0),new V(.94,-.33,0),1.63,1.84,.46);
        Mark(new V(9.9,21.7,11.1),new V(.46,.69,.57).Unit(),3.62,2.13,RGB(0xfffdfd),.74);
        Mark(new V(5.96,24,9.95),new V(.3,.84,.48).Unit(),.99,1.02,white,.49);
    }
    void Carapace(){
        V at=new V(-7,-3,0);
        Egg(at-Y*1.72,22.72,10,19.13,RGB(0xffebc3),Silk);
        Egg(at,25.24,6.52,21.88,RGB(0xffa4c6));
        int count=0,stride=SmallReef?2:1;
        for(int i=0;i<=12;i+=stride)for(int j=0;j<=56;j+=stride){
            double u=j*PI/28,v=i*PI/24;
            V d=new V(Sin(v)*Cos(u),Cos(v),Sin(v)*Sin(u));
            Vertex(count++,at+Y*2+new V(23.41*d.x,15.73*d.y,20.15*d.z),d,RGB(0x926498),Silk);
        }
        Grid(12/stride,56/stride);
        // Panels are projected onto the dome, with a raised pink rim and
        // narrow recessed seams. Lower scutes fade through periwinkle.
        int n=0;
        for(int i=0;i<14;i++){
            n=0;
            for(int j=0;j<=5;j++)for(int k=0;k<=8;k++){
                double v=j*.2,u=(i+.025+k*.119)*2*PI/14;
                double border=.96+.11*Cos((i*8+k)*PI/8);
                double b=border+(1.46-border)*v;
                V d=new V(Sin(b)*Cos(u),Cos(b),Sin(b)*Sin(u));
                V p=at+Y*2+new V(23.54*d.x,15.89*d.y,20.27*d.z);
                Vertex(n++,p+d*(.52*Sin(PI*v)*Sin(k*PI/8)),d,Mix(RGB(0xe5d5ff),RGB(0x9caff8),v),Silk);
            }
            Grid(5,8);
        }
        for(int i=0;i<7;i++){
            n=0;
            for(int j=0;j<=8;j++)for(int k=0;k<=16;k++){
                double v=j*.125,u=(i+.007+k*.0616)*2*PI/7;
                double top=.39-.069*Cos(k*PI/8);
                double b=top+(.952+.11*Cos(k*PI/8)-top)*v;
                V d=new V(Sin(b)*Cos(u),Cos(b),Sin(b)*Sin(u));
                V p=at+Y*2+new V(23.54*d.x,15.89*d.y,20.27*d.z);
                Vertex(n++,p+d*(.71*Sin(PI*v)*Sin(k*PI/16)),d,Mix(RGB(0xffb3d3),RGB(0xffdbeb),.84*(1-v)),Silk);
            }
            Grid(8,16);
        }
        n=0;
        for(int j=0;j<=5;j++)for(int k=0;k<=112;k+=stride){
            double b=(.377-.069*Cos(k*PI/8))*j/5,u=k*PI/56;
            V d=new V(Sin(b)*Cos(u),Cos(b),Sin(b)*Sin(u));
            Vertex(n++,at+Y*2+new V(23.54*d.x,16.01*d.y,20.27*d.z),d,RGB(0xffbad5),Silk);
        }
        Grid(5,112/stride);
        // Cushioned five-point starfish accessory, wrapped across the top.
        V center=at+new V(3.2,15.86,9.3),normal=new V(.21,.82,.59).Unit();
        V side=normal.Cross(X).Unit(),vertical=normal.Cross(side);
        n=0;
        for(int j=0;j<=12;j+=stride)for(int i=0;i<=70;i+=stride){
            double u=i*PI/35,b=j*PI/12,lobe=.5+.5*Cos(5*u);
            V q=side*Cos(u)+vertical*Sin(u);
            double radius=Sin(b)*(6.02+3.8*lobe*lobe);
            V p=center+q*radius+normal*(2.62*Cos(b)-.014*radius*radius);
            Vertex(n++,p,(q*(.42*Sin(b))+normal*Cos(b)).Unit(),Mix(RGB(0xff9f36),RGB(0xffe576),Smooth(-.09,.49,Cos(b))),0);
        }
        Grid(12/stride,70/stride);
        for(int i=0;i<5;i++){
            V dir=side*Cos(i*PI*.4)+vertical*Sin(i*PI*.4);
            Mark(center+dir*5.2+normal*1.95,normal,.71,.64,RGB(0xeb8933),.31);
        }
    }
    void Turtle(double a,double joy,double headSide){
        V leaf=RGB(0xbde969),mint=RGB(0x72cf91),sage=RGB(0x60b462);
        Tube(new V(-23,-5,0),new V(-37,-6,0),4.4,.62,mint,0);
        for(int s=-1;s<=1;s+=2)for(int j=0;j<2;j++){
            double swing=Sin(a+j*.92)*(.55+joy*.28)-(j==0?.58:.19);
            V dir=new V(j==0?-.31+.25*Cos(a):-1.09,swing,s).Unit();
            V normal=dir.Cross(X).Unit()*s,wide=dir.Cross(normal);
            V mid=new V(j==0?6:-21,-6,(j==0?12:11)*s)+dir*9;
            double length=j==0?16.6:11.5,width=j==0?7.53:5.7;
            int n=0,stride=SmallReef?2:1;
            for(int r=0;r<=16;r+=stride)for(int i=0;i<=24;i+=stride){
                double u=i*PI/12,v=r*PI/16;
                double local=Cos(v),y=Sin(v)*Cos(u),z=Sin(v)*Sin(u);
                V p=mid+dir*(length*local)+normal*(3.52*y-1.42*local*local)+wide*(width*z*(1-.28*local));
                V norm=(dir*(local*3.52/length)+normal*y+wide*(3.52*z/width)).Unit();
                Vertex(n++,p,norm,Mix(mint,leaf,.5+.48*y),Silk);
            }
            Grid(16/stride,24/stride);
            for(int i=0;i<3;i++){
                double f=-.42+i*.38;
                V c=mid+dir*(length*f)+normal*(3.36*Math.Sqrt(1-f*f)-1.42*f*f)+wide*((i%2-.5)*width*.59);
                Oval(c,dir,wide,normal,1.52,1.37,.28,i==1?RGB(0xe5ffc1):sage,Flat);
            }
        }
        Carapace();
        V head=new V(19,4.9,0);
        int index=0,rows=SmallReef?14:28,cols=SmallReef?24:48;
        for(int i=0;i<=rows;i++)for(int j=0;j<=cols;j++){
            double v=i*PI/rows,u=j*2*PI/cols;
            V normal=new V(Sin(v)*Cos(u),Cos(v),Sin(v)*Sin(u));
            V p=head+new V(15.8*normal.x,14.9*normal.y,16.73*normal.z);
            V tint=Mix(mint,leaf,Smooth(-.86,.34,normal.y));
            Vertex(index++,p,normal,tint,Silk);
        }
        Grid(rows,cols);
        // Head turns gently into the stroke while the shell follows the limbs.
        double turn=.66*headSide+.05*Sin(a*.6);
        V along=X*Cos(turn)+Z*Sin(turn),across=along.Cross(Y);
        V front=along*Cos(.29)+Y*Sin(.29);
        for(int s=-1;s<=1;s+=2){
            V n=(front*.83+across*(s*.55)-Y*.04).Unit();
            V eye=head+new V(n.x*15.8,n.y*14.9,n.z*16.73);
            BrightEye(eye,n,3.11,3.48,RGB(0x271a2b),false);
            V blush=(front*.74+across*(s*.59)-Y*.37).Unit();
            Mark(head+new V(blush.x*15.8,blush.y*14.9,blush.z*16.73),blush,3.33,2.14,RGB(0xff969c),.46,Silk);
            V spot=(front*.5+across*(s*.71)+Y*.64).Unit();
            Mark(head+new V(spot.x*15.8,spot.y*14.9,spot.z*16.73),spot,1.77,1.31,sage,.47,Silk);
        }
        V gloss=(front+Y*.94+across*.13).Unit();
        Mark(head+new V(gloss.x*15.8,gloss.y*14.9,gloss.z*16.73),gloss,2.6,1.49,RGB(0xeaffb6),.42);
        V chin=(front-Y*.27).Unit();
        Smile(head+new V(15.94*chin.x,15*chin.y,16.9*chin.z),chin,2.53,1.36,.42);
    }
    public void Animal(int k,double x,double y,double z,double scale,double yaw,double pitch,double roll,double phase,double joy,double headSide=1){
        if(TryDrawCreature(k,true,x,y,z,scale,yaw,pitch,roll,phase,false,false,.5,0,0,joy))return;
        reefAnimal=outlinePending=true;
        Camera(x,y,z,scale,yaw,pitch,roll);
        switch(k){
            case 0:Jelly(phase,joy);break;
            case 1:Scallop(phase,joy);break;
            case 2:Crab(phase,joy);break;
            case 3:Seahorse(phase,joy);break;
            case 4:Octopus(phase,joy);break;
            case 5:Turtle(phase,joy,headSide);break;
            case 6:Shrimp(phase,joy);break;
            case 7:Otter(phase,joy);break;
        }
        reefAnimal=false;
    }
}


