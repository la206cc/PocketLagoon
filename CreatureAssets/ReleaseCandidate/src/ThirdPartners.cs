using System;

internal sealed partial class FishRenderer {
    void Shrimp(double phase,double joy){
        V red=RGB(0xff4b43),pearl=RGB(0xfff6df),pink=RGB(0xffac8e);
        V head=new V(9,3,0);
        for(int i=0;i<8;i++){
            double u=i/7.0;
            V p=new V(-1-25*u,2-13*u*u+Math.Sin(u*Math.PI)*4,4*Sin(phase)*u);
            Egg(p,8-u*3,10-u*6,10-u*5,i%3==1?pearl:red,Enamel);
            if(i==7)for(int j=-1;j<=1;j++)
                Petal(p,p+new V(-10,6*j+4,-9*j),Z,4,1,red,pearl);
        }
        Egg(head,14,13,14,red,Enamel);
        Egg(head+new V(3,-5,0),12,9,13,pearl);
        for(int s=-1;s<=1;s+=2){
            V normal=new V(.73,.12,.67*s).Unit(),eye=head+normal*13;
            Egg(eye,4.72,5.63,4.7,pearl);
            BrightEye(eye+normal*3.53,normal,3.48,4,midnight);
            Mark(eye-Y*5.5+normal*1.4,normal,2.68,1.45,pink);
            for(int j=0;j<=16;j++){
                double u=j/16.0;
                curve[j]=head+new V(8+28*u-22*u*u,8+33*u-17*u*u+4*u*Sin(phase+s),s*(4+25*u));
                widths[j]=1.23-.72*u;
            }
            Strand(16,X,pearl,RGB(0xff997e));
            for(int j=0;j<4;j++){
                V start=new V(2-j*5,-2,s*7);
                V toe=start+new V(3+2*Sin(phase*2+j),-12+j,6*s);
                Tube(start,toe,1.46,.66,pink,0);
            }
            double scrub=joy*Sin(phase*6+s);
            V elbow=new V(14,-11,14*s),tip=elbow+new V(10+6*joy,6+scrub*6,-s*(1+5*joy));
            Tube(head,elbow,2.6,1.8,red,0);Tube(elbow,tip,1.95,2.42,pearl,0);
            for(int j=-1;j<=1;j+=2)
                Petal(tip-X*2,tip+new V(7,3.8*j,0),Y,2.4,-j,red,pink);
        }
        Smile(head+new V(14.85,-4,0),X,2.2,1.33,.62);
    }
    void Otter(double phase,double joy){
        V cocoa=RGB(0x89513d),brown=RGB(0x673a32),milk=RGB(0xffe2af),paw=RGB(0x563033);
        Egg(new V(-6,0,0),24,14,16,cocoa,Silk);
        Egg(new V(-5,6,0),18,10,13,milk,Silk);
        V head=new V(17,7,0),face=new V(.47,.883,0).Unit(),top=new V(.883,-.47,0).Unit();
        Egg(head,17,16,18,cocoa,Silk);
        Petal(X*-1*21,Y*(-4+4*Sin(phase))-X*49,Y,5,-4,brown,cocoa);
        Oval(head+face*7,top,Z,face,12.5,15.6,10.5,RGB(0xffcf96),Silk);
        for(int s=-1;s<=1;s+=2){
            V ear=head+top*11+Z*(12*s);
            Ball(ear,5.18,brown,Silk);Mark(ear+face*4.64,face,2.7,2.6,RGB(0xe39070),1);
            V foot=new V(-27,6+2*Sin(phase+s),s*8);
            Egg(foot,8,5,4.6,brown,Silk);
            V eye=head+face*16+top*1.3+Z*(7*s),n=(face+Z*(.38*s)).Unit();
            if(joy>.18)BrightEye(eye,n,2.53,2.92,midnight);
            else Smile(eye+n*.56,n,2.39,-1.2,.66);
            Mark(eye-top*3.1+n*.25,n,2.8,1.54,RGB(0xf18a74));
            V shoulder=new V(1,4,12*s);
            V hand=Mix(head+face*10-top*8+Z*(s*13),new V(1,28+2*Sin(phase+s),s*15),joy);
            Tube(shoulder,hand,5.56,4.15,brown,Silk);
            Ball(hand,5.1,paw,Silk);
            Mark(hand+face*4.9,face,2.63,2.22,RGB(0xf3ae91));
            for(int j=-1;j<=1;j++)Ball(hand+top*3.72+Z*(j*2.48)+face*2,1.61,brown,Silk);
        }
        for(int s=-1;s<=1;s+=2)Ball(head+face*15-top*3.46+Z*(s*2.8),4.43,milk,Silk);
        Oval(head+face*19-top*1.35,top,Z,face,1.87,3.05,1.7,midnight,Enamel);
        Smile(head+face*19-top*5.75,face,1.72,1.27,.48);
    }
}
