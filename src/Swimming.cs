using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

public partial class Pool {
    void SwimPose(Swimmer s,double dt,bool greet,bool chase){
        double dest=greet?64:chase?40:s.DepthGoal;
        double speed=greet?3.3:chase?2.2:1.12;
        s.Vz+=(Clamp((dest-s.Depth)*speed,-78,78)-s.Vz)*dt*4;
        s.Depth+=s.Vz*dt;
        double pace=Math.Sqrt(s.Vx*s.Vx+s.Vy*s.Vy+s.Vz*s.Vz);
        int k=s.F.Look;
        double tempo=Tempo(k);
        bool ray=k==16 || k==23;
        double sign=Math.Abs(s.Vx)>5?Math.Sign(s.Vx):s.Turn<0?-1:1;
        double yaw=sign*(1.20+.15*Sin(t*.89+s.F.Id*2)-Clamp(s.Vz*.014,-.74,.84));
        if(greet)yaw=Math.Atan2(finger.X-s.X,86);
        double turnSpeed=2.8+.92*tempo;
        double steer=Clamp((yaw-s.Turn)*4.7,-turnSpeed,turnSpeed);
        s.YawRate+=(steer-s.YawRate)*(1-Math.Exp(-dt*10.5));
        s.Turn+=s.YawRate*dt;
        // The nose leads a turn. The body leans into it, and the tail follows.
        double load=Clamp(s.YawRate/turnSpeed,-1,1);
        s.Bank+=(load-s.Bank)*(1-Math.Exp(-dt*6.4));
        double kick=Clamp(pace/115,0,1);
        if(t>s.GlideAt){
            s.GlideAt=t+Rnd(2.2,5.3)/tempo;
            s.Glide=t+Rnd(.44,1.31)/tempo;
        }
        double stroke=.24+.58*kick+.29*Math.Abs(load);
        if(t<s.Glide && !greet && !chase)stroke*=.38;
        if(t<s.Dance)stroke=.98;
        s.Stroke+=(Clamp(stroke,.09,1)-s.Stroke)*(1-Math.Exp(-dt*5.6));
        s.Phase+=dt*tempo*(2.15+5.56*s.Stroke+.66*Sin(s.Phase*2));
        double pitch=Clamp(greet?(s.Y-finger.Y)*.003:-s.Vy*.0056,-.43,.43)+.05*Sin(s.Phase*.56);
        double roll=.074*Sin(s.Phase*.69)-s.Bank*.43;
        if(ray){roll+=.34*Sin(s.Turn);pitch-=.15;}
        if(t<s.Dance){
            double u=1-(s.Dance-t)/1.1;
            roll+=.57*Sin(2*Math.PI*u);
            pitch+=.31*Sin(2*Math.PI*u+.43);
        }
        s.Pitch+=(pitch-s.Pitch)*(1-Math.Exp(-dt*5.4));
        s.Roll+=(roll-s.Roll)*(1-Math.Exp(-dt*6.7));
    }
    double SwimY(Swimmer s){
        return s.Y+Sin(s.Phase*.47+s.F.Id)*2.75-(t<s.Dance?17*Sin((s.Dance-t)*Math.PI/1.1):0);
    }
    int visitor=-1;
    double visitStart,visitHappy,visitDir;
    Point visitOrigin;
    int VisitorLaneY(int kind){
        if(kind==12)return 136;
        if(kind==16 || kind==23)return 220;
        if(kind==11 || kind==15 || kind==17)return 190;
        if(kind==13 || kind==19 || kind==21 || kind==22)return 160;
        return 176;
    }
    Point VisitorPoint(){
        double age=t-visitStart,u=age/19;
        double hop=visitHappy>t?22*Sin(Math.PI*(visitHappy-t)/1.1):0;
        double fade=Math.Exp(-age*1.45);
        double x=260-visitDir*(116-475*u*u);
        double lane=VisitorLaneY(visitor);
        return new Point(x+(visitOrigin.X-x)*fade,
            lane+(visitOrigin.Y-lane)*fade+32*Sin(age*.78)*(1-fade)+14*Sin(age*.37)*(1-fade)-hop);
    }
    bool VisitorAt(Point p){
        if(visitor<0 || t-visitStart>=19)return false;
        Point c=VisitorPoint();
        double size=Math.Min(1,(t-visitStart)*1.6);
        double reach=44*g.ContentScale,reachY=35*g.ContentScale;
        return (p.X-c.X)*(p.X-c.X)/(reach*reach)+(p.Y-c.Y)*(p.Y-c.Y)/(reachY*reachY)<size*size;
    }
    void InviteVisitor(Point pearl,int reward){
        visitor=g.PearlVisitor();
        if(visitor<0){Say(reward>0?"捡到闪亮珍珠  +"+reward:"已收集 · 珍珠已满",1.8);return;}
        visitStart=t;visitOrigin=pearl;visitDir=pearl.X<260?1:-1;
        Burst(pearl.X,pearl.Y,2,14);
        Say("小鱼来访 · "+Garden.Styles[visitor]+"  珍珠 +"+reward,4);
    }
    void DrawVisitor(){
        if(visitor<0)return;
        double age=t-visitStart,u=age/19;
        if(u>=1){visitor=-1;return;}
        Point c=VisitorPoint();double x=c.X,y=c.Y;
        double size=Math.Min(1,age*1.6)*.94*g.ContentScale;
        if(size<.03)return;
        double yaw=visitDir*(1.24-.92*Math.Exp(-Math.Pow((age-5)*.8,2)));
        for(int i=0;i<5;i++){
            double b=(u*12+i*.2)%1;
            Spark(x-visitDir*(32+58*b),y-14-b*41+Sin(i*13+age)*10,6*(1-b),"#FFF9BD");
        }
        tankMesh.PickId=VisitorPick;
        tankMesh.QueueFish(visitor,x,y-SchoolTop,165,size,yaw,-.14*Cos(age*.78),.14*Sin(age*2),age*4*Tempo(visitor),visitHappy>t || (age>5 && age<5.68),false);
    }
    FishRenderer tankMesh,inspector;
    const sbyte VisitorPick=127;
    const int SchoolTop=32;
    int VisibleAt(Point p){
        return schoolFrame==null?0:tankMesh.OwnerAt(p.X,p.Y-SchoolTop);
    }
    int renderedLight;
    BitmapSource schoolFrame;
    double renderedAt=-1;
    readonly RadialGradientBrush waterShadow=new RadialGradientBrush(Col("#53406A7C"),Col("#00406A7C"));
    void DrawSchool(){
        // Layout and input can request multiple paints of one simulation frame.
        Rect view=new Rect(0,SchoolTop,520,322);
        ReefLighting();
        foreach(var s in school)
            d.DrawEllipse(waterShadow,null,new Point(s.X+4,301+(SwimY(s)-178)*.08+s.Depth*.18),48*s.Scale,9*s.Scale);
        if(schoolFrame!=null && renderedAt==t && renderedLight==DisplayLight && !testMode){
            d.DrawImage(schoolFrame,view);return;
        }
        if(tankMesh==null)tankMesh=new FishRenderer(520,322,2,true);
        tankMesh.SetLighting(LightingRigs.For(DisplayLight));
        tankMesh.Clear();
        for(int i=0;i<school.Count;i++){
            var s=school[i];
            tankMesh.PickId=(sbyte)(i+1);
            double y=SwimY(s),size=s.Scale;
            double lid=t<s.BlinkEnd?Sin(Math.PI*(t-s.BlinkStart)/(s.BlinkEnd-s.BlinkStart)):0;
            tankMesh.QueueFish(s.F.Look,s.X,y-SchoolTop,s.Depth,size,s.Turn+(.026+.075*s.Stroke)*Sin(s.Phase),s.Pitch,s.Roll,
                s.Phase,t<s.Happy,t<s.Mouth,s.Stroke,s.Bank,lid);
        }
        DrawVisitor();
        DrawReef(); // Translucent bell samples the already depth-tested school.
        renderedAt=t;renderedLight=DisplayLight;schoolFrame=tankMesh.Frame();
        d.DrawImage(schoolFrame,view);
        foreach(var s in school){
            if(s.F.Look<Garden.Common)continue;
            double u=(t*.36+s.F.Id*.618)%1;
            if(u<.36)Spark(s.X-28*s.Scale*Sin(s.Turn),SwimY(s)-(25+35*u)*s.Scale,6*Sin(u*Math.PI/.36)*s.Scale,"#FFFAAD");
        }
        if(!g.Clean && layer==IntPtr.Zero && hover=="fish" && t>hoverAt+.38 && panel==0){
            var fish=FishAt(mouse);
            if(fish==null)return;
            double ty=SwimY(fish)-43*fish.Scale-14;
            R(fish.X-39,ty-12,78,24,12,"#DFFFFFFF");
            Txt(fish.F.Name,fish.X,ty,13,ink,true,0,67);
        }
    }
    readonly Dictionary<int,BitmapSource> thumbnails=new Dictionary<int,BitmapSource>();
    readonly FishRenderer[] portrait=new FishRenderer[3];
    void DrawFish(int k,double x,double y,double scale,double face,double phase,double angle,bool happy,bool eating){
        int id=k+(happy?32:0)+(face<0?64:0)+(eating?128:0);
        int slot=panel==6 || scale<.5 || scale>1.5?0:(face>0?1:2);
        BitmapSource picture;
        if(slot!=0 || !thumbnails.TryGetValue(id,out picture)){
            if(portrait[slot]==null)portrait[slot]=new FishRenderer(196,144,1.75);
            var mesh=portrait[slot];
            mesh.Clear();
            if(slot==0)phase=1;
            mesh.Fish(k,98,72,0,1,face*(1+.16*Sin(phase*.5)),.035,face*(k==16||k==23?.43:.09),phase,happy,eating);
            picture=mesh.Frame();
            if(slot==0){picture=picture.Clone();picture.Freeze();thumbnails[id]=picture;}
        }
        T(x,y);A(angle);
        d.DrawImage(picture,new Rect(-98*scale,-72*scale,196*scale,144*scale));Pop(2);
    }
    bool spin;
    double orbit,tilt,orbitStart,tiltStart;
    void OrbitDrag(Vector delta){
        orbit=orbitStart+delta.X*.021;
        tilt=Clamp(tiltStart-delta.Y*.009,-.78,.78);
    }
    void InspectFish(){
        if(inspector==null)inspector=new FishRenderer(394,214,2);
        inspector.SetLighting(LightingRigs.For(g.Light));
        int k=selected==null?previewKind:selected.Look;
        Rect box=new Rect(63,91,394,214);
        d.PushClip(new RectangleGeometry(box,19,19));
        d.DrawImage(WaterScene(g.Habitat,g.Light),new Rect(63,78,394,246));
        R(63,91,394,214,0,"#7695FCF4/#508BE6F6");
        for(int i=0;i<9;i++)Bubble(86+(i*103)%342+Sin(i+t)*8,320-(i*79+t*19)%242,3+i%5);
        d.DrawEllipse(waterShadow,null,new Point(260,284),105,13);
        inspector.Clear();
        double scale=(k==12 || k==15 || k==18 || k==20?1.64:k==16 || k==23?1.84:2.03)/(1+.64*Math.Abs(tilt));
        if(viewingAnimal>=0){
            int species=viewingAnimal;
            inspector.Animal(species,197,107,0,species==3 || species==0?2.58:species==2?2.6:2.84,orbit,tilt,0,Phase(species),0);
        }else inspector.Fish(k,197+24*Sin(orbit),107+Sin(t*1.8)*3,0,scale,orbit,tilt,
            (k==16||k==23?.29:.04)*Sin(orbit),t*4.32*Tempo(k),false,false,.66,0,t%6.2<.23?Sin(Math.PI*(t%6.2)/.23):0);
        d.DrawImage(inspector.Frame(),box);Pop();
        Target("orbit",63,91,394,214);
        if(ShopPreview){
            R(210,272,100,26,13,"#C4235366");
            Txt("拖动旋转",260,285,13,white);
            Btn("pickPreview",g.Full?"已满缸":"选购 · "+Garden.FishPrices[k]+" 珍珠",278,45,136,32,true,!g.Full);
        }else Txt("拖动旋转",365,66,14,mint);
        Btn("detail",path.Contains(FishShop)||path.Contains(ReefPage)?"返回小铺":selected==null?"返回图鉴":"返回档案",65,316,115,34);
        Btn("front","看正面",191,316,114,34);
        Btn("spin",spin?"暂停旋转":"自动旋转",316,316,139,34,true);
    }
}
