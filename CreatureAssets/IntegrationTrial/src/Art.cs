using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Reflection;

public partial class Pool : FrameworkElement {
    DrawingContext d;
    const string ink="#23566B", sub="#50798A", mint="#148D87", white="#FFFFFF", coral="#EE7754";
    static Dictionary<string,Brush> paints=new Dictionary<string,Brush>();
    static Dictionary<string,Geometry> shapes=new Dictionary<string,Geometry>();
    static Dictionary<string,Pen> pens=new Dictionary<string,Pen>();
    static Color Col(string code){return (Color)ColorConverter.ConvertFromString(code);}
    static Brush B(string code) {
        if(code==null)return null;
        Brush b;
        if(paints.TryGetValue(code,out b))return b;
        string[] a=code.TrimStart('*','>','~').Split('/');
        if(a.Length==1)b=new SolidColorBrush(Col(a[0]));
        else {
            GradientBrush g;
            if(code[0]=='~')g=new RadialGradientBrush();
            else if(code[0]=='*')g=new RadialGradientBrush{Center=new Point(.38,.27),GradientOrigin=new Point(.34,.18),RadiusX=.76,RadiusY=.80};
            else g=new LinearGradientBrush{StartPoint=new Point(0,0), EndPoint=new Point(code[0]=='>'?1:0,code[0]=='>'?0:1)};
            for(int i=0;i<a.Length;i++)g.GradientStops.Add(new GradientStop(Col(a[i]),i/(double)(a.Length-1)));
            b=g;
        }
        b.Freeze();paints[code]=b;return b;
    }
    static Pen P(string c,double w) {
        if(c==null)return null;
        string k=c+":"+w;
        Pen p;
        if(!pens.TryGetValue(k,out p)){
            p=new Pen(B(c),w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
            p.Freeze();pens[k]=p;
        }
        return p;
    }
    static Geometry Geo(string path){
        Geometry g;
        if(!shapes.TryGetValue(path,out g)){
            g=Geometry.Parse(path);g.Freeze();shapes[path]=g;
        }
        return g;
    }
    void G(string path,string color,string stroke=null,double w=1){d.DrawGeometry(B(color),P(stroke,w),Geo(path));}
    void E(double x,double y,double rx,double ry,string c,string s=null,double w=1){d.DrawEllipse(B(c),P(s,w),new Point(x,y),rx,ry);}
    void R(double x,double y,double w,double h,double r,string c,string s=null,double t=1){d.DrawRoundedRectangle(B(c),P(s,t),new Rect(x,y,w,h),r,r);}
    void L(double x,double y,double xx,double yy,string c,double w){d.DrawLine(P(c,w),new Point(x,y),new Point(xx,yy));}
    void T(double x,double y){d.PushTransform(new TranslateTransform(x,y));}
    void S(double x,double y){d.PushTransform(new ScaleTransform(x,y));}
    void A(double a,double x=0,double y=0){d.PushTransform(new RotateTransform(a,x,y));}
    void Op(double a){d.PushOpacity(Math.Min(1,Math.Max(0,a)));}
    void Pop(int n=1){while(n-->0)d.Pop();}
    static Typeface bold=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
    static Typeface regular=new Typeface("Microsoft YaHei UI");
    Dictionary<string,FormattedText> labels=new Dictionary<string,FormattedText>();
    void Txt(string str,double x,double y,double sz,string c=ink,bool strong=true,int align=0,double limit=500){
        string key=str+"|"+sz+c+strong+limit;
        FormattedText f;
        if(!labels.TryGetValue(key,out f)){
            f=new FormattedText(str,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,strong?bold:regular,sz,B(c),VisualTreeHelper.GetDpi(this).PixelsPerDip);
            if(f.Width>limit){f.MaxTextWidth=limit;f.MaxLineCount=1;f.Trimming=TextTrimming.CharacterEllipsis;}
            if(labels.Count>360)labels.Clear();
            labels[key]=f;
        }
        d.DrawText(f,new Point(x-(align==0?f.Width/2:align>0?f.Width:0),y-f.Height/2));
    }
    static double Sin(double a){return Math.Sin(a);}
    static double Cos(double a){return Math.Cos(a);}
    static double Clamp(double x,double a,double b){return Math.Max(a,Math.Min(b,x));}
    // Fade small particles with cached brushes. PushOpacity would allocate a
    // separate software compositing layer for every heart, bubble and shadow.
    static readonly Dictionary<string,Brush[]> fades=new Dictionary<string,Brush[]>();
    static Brush Fade(string color,double opacity){
        if(opacity>=1)return B(color);
        int index=(int)Math.Round(Clamp(opacity,0,1)*64);
        Brush[] steps;
        if(!fades.TryGetValue(color,out steps))fades[color]=steps=new Brush[65];
        if(steps[index]==null){
            var b=B(color).Clone();b.Opacity=index/64.0;b.Freeze();steps[index]=b;
        }
        return steps[index];
    }
    static readonly Dictionary<Pen,Pen[]> fadedPens=new Dictionary<Pen,Pen[]>();
    static Pen FadeEdge(string color,double width,double opacity){
        var pen=P(color,width);
        if(opacity>=1)return pen;
        int index=(int)Math.Round(Clamp(opacity,0,1)*64);
        Pen[] steps;
        if(!fadedPens.TryGetValue(pen,out steps))fadedPens[pen]=steps=new Pen[65];
        if(steps[index]==null){
            var edge=pen.Clone();edge.Brush=Fade(color,opacity);edge.Freeze();steps[index]=edge;
        }
        return steps[index];
    }
    void Spark(double x,double y,double r,string c,double opacity=1){
        T(x,y);S(r,r);
        d.DrawGeometry(Fade(c,opacity),null,Geo("M 0,-1 C .14,-.25 .22,-.15 .82,0 C .22,.15 .14,.25 0,1 C -.14,.25 -.22,.15 -.82,0 C -.22,-.15 -.14,-.25 0,-1"));Pop(2);
    }
    void Heart(double x,double y,double r,double opacity=1){
        T(x,y);S(r/12,r/12);
        d.DrawGeometry(Fade("#FFA8BA/#FF527A",opacity),FadeEdge("#FFF8F7",1.6,opacity),Geo("M0,10 C-4,7 -13,1 -11,-6 Q-8,-14 0,-7 Q8,-14 11,-6 C13,1 4,7 0,10 Z"));
        d.DrawEllipse(Fade("#DEFFFFFF",opacity),null,new Point(-5,-5),2,1.4);Pop(2);
    }
    void Pearl(double x,double y,double r){
        E(x,y+1.1,r,r,"#50A86524");
        E(x,y,r,r,"*#FFFFFB/#FFE886/#FFAF3B","#FFFAE0",1.5);
        E(x-r*.29,y-r*.36,r*.33,r*.25,white);
        Spark(x+r*.66,y-r*.75,r*.51,white);
    }
    void Bubble(double x,double y,double r,double opacity=1){
        d.DrawEllipse(Fade("#49FFFFFF/#05FFFFFF/#8EFFFFFF",opacity),FadeEdge("#B2FFFFFF",1,opacity),new Point(x,y),r,r);
        d.DrawEllipse(Fade(white,opacity),null,new Point(x-r*.34,y-r*.45),r*.27,r*.17);
        d.DrawEllipse(Fade("#D3FFFFFF",opacity),null,new Point(x+r*.4,y+r*.5),r*.17,r*.12);
    }
    void Duck(double x,double y,double s,double angle){
        T(x,y);S(s,s);A(angle);
        E(0,11,23,3,"#6590DFDB",white,1.3);
        G("M-17,0 Q-8,-6 2,-3 Q12,0 19,-5 Q21,11 5,12 L-10,12 Q-19,10 -17,0 Z","#FFF6A4/#FFD749/#FFB92E","#E8A32C",1);
        E(-7,-5,11,11,"*#FFF7AC/#FFDE4F/#FFC22E");
        E(-11,-6,1.75,2.2,"#513536");E(-5,-2,3,1.8,"#FF9971");
        E(-18,-2,4.7,2.4,"#FF9951/#FA6E27");
        E(5,4,7,4,"#FFEE86/#FFC72E");
        E(-8,-12,3,1.3,"#C3FFFFFF");
        if(g.Level==1){
            G("M-7,-14 Q-11,-25 -16,-22 Q-15,-15 -7,-14 Q0,-23 6,-22 Q3,-15 -7,-14","#BCF875/#36BE7F","#55AF77",.7);
        }else if(g.Level==2){
            for(int i=0;i<5;i++){A(72*i,0,-14);E(0,-18,3,4,"#FFDBE6/#FF658A",white,.6);Pop();}
            E(0,-14,2.8,2.8,"#FFE360");
        }else if(g.Level==3){
            G("M-16,-15 Q-11,-29 0,-19 L1,-12 Z","#FFFFFF/#B5E9FF","#5693CB",.8);
            L(-16,-15,0,-12,"#367CBB",3);E(-6,-21,2.4,2.4,"#FC7B67");
        }else if(g.Level==4){
            G("M-13,-14 L-15,-23 L-9,-19 L-6,-26 L-2,-19 L4,-22 L1,-13 Z","#FFF79B/#FFB32E","#DB8622",.9);
            E(-6,-17,2,2,"#FF6E7B",white,.7);Spark(4,-24,4,white);
        }
        Pop(3);
    }
    void Icon(int id,double x,double y,double size){
        T(x,y);S(size,size);
        if(id==0){
            A(-14);
            R(-11,-11,22,26,6,"#FFF1BE/#FFCC63","#CA7836",1.5);
            R(-12,-15,24,7,3,"#FFAF67/#FB7346","#D26639",1.4);
            R(-11,-4,22,14,2,"#FFFAE7");
            E(1,3,6,4,"#FF864A");G("M-3,3 L-8,-1 L-8,7 Z","#FF9553");E(4,2,1,1,"#934322");
            L(-7,-12,4,-12,"#FFE8AE",1.6);Pop();
        }
        if(id==1){
            L(-10,13,5,-6,"#B86644",6);L(-10,13,5,-6,"#FFD98E",3.7);
            A(15,4,-5);Heart(4,-5,12);Pop();Spark(-11,-7,5,"#FFBB3D");Spark(11,8,4,"#FFB44B");
        }
        if(id==2){
            A(-8);
            R(-12,-13,24,28,4,"#4D89C8","#467BA9",1.4);
            R(-10,7,22,6,3,"#FFF6DC");
            R(-12,-14,24,24,4,"#8DDAFF/#629DF0","#4487C9",1.4);
            L(-7,-13,-7,9,"#B5ECFF",1.6);
            E(2,-2,6,4,white);G("M-1,-2 L-5,-6 L-5,2 Z",white);E(5,-3,1,1,"#447DA7");
            G("M4,9 L4,16 L7,14 L10,16 L10,9","#FF9966");Pop();
        }
        if(id==3){
            R(-14,-10,28,23,8,"#D8FDFC/#80E3E4","#369FAE",1.6);
            G("M-12,-2 Q-6,-5 0,-2 T12,-2 L12,5 Q12,11 6,11 L-6,11 Q-12,11 -12,5 Z","#63E4DB/#2EC3BD");
            E(-3,4,5,3.2,"#FF9956");G("M-6,4 L-10,1 L-10,7 Z","#FF9956");
            L(7,1,7,-14,"#FFFFFF",6);G("M1,-9 L7,-15 L13,-9",null,white,6);
            L(7,1,7,-14,"#1DB187",3.5);G("M1,-9 L7,-15 L13,-9",null,"#1DB187",3.5);
        }
        Pop(2);
    }
}
