using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

public partial class Pool {
    void SwimPose(Swimmer s,double dt,bool greet,bool chase){
        int k=s.F.Kind;
        double show=k>=32?ShowAge(s):-1;
        bool front=!chase && show>=0 && (k==32 || k==33 || k==35 || k==39);
        double dest=front?76:greet?64:chase?40:s.DepthGoal;
        double speed=greet?3.3:chase?2.2:1.12;
        s.Vz+=(Clamp((dest-s.Depth)*speed,-78,78)-s.Vz)*dt*4;
        s.Depth+=s.Vz*dt;
        double pace=Math.Sqrt(s.Vx*s.Vx+s.Vy*s.Vy+s.Vz*s.Vz);
        double tempo=Tempo(k);
        bool ray=k==16 || k==23;
        double sign=Math.Abs(s.Vx)>5?Math.Sign(s.Vx):s.Turn<0?-1:1;
        double yaw=sign*(1.20+.15*Sin(t*.89+s.F.Id*2)-Clamp(s.Vz*.014,-.74,.84));
        if(k==25)yaw*=1-.72*s.Figure;
        if(greet)yaw=Math.Atan2(finger.X-s.X,86);
        if(k==40 && !chase)yaw=sign*((nearby?2.86:2.04+.24*Sin(t*.8))*(1-s.Expression)+.62*s.Expression);
        if(k==48 && show>=0)yaw=sign*(1.21-.68*s.Expression);
        if(front)yaw=k==35?s.MarkX*(.89+.24*Sin(show*9)):k==33?.35:0;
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
        if(k==50 && !chase){pitch=0;roll=0;}
        if(k==24)roll+=1.42*s.Figure;
        if(k==25)roll+=.58*s.Figure;
        if(k==28)pitch+=1.42*s.Figure;
        if(k==30)pitch+=.19*s.Figure;
        if(show>=0 && !chase){
            if(k>=40)pitch+=Nod3(k,show);
            if(k==34)roll+=.85*Sin(show*Math.PI);
            if(k==35)pitch+=g.MoodOf(s.F)>=Feeling.Low?-.15:.26*Sin(show*Math.PI);
            if(k==38)pitch+=.19*Sin(show*Math.PI*2);
        }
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
        return s.Y+(s.F.Kind==50?0:Sin(s.Phase*.47+s.F.Id)*2.75)+(s.F.Kind>=40?s.Scale*Lift3(s.F.Kind,ShowAge(s)):0)-(t<s.Dance?17*Sin((s.Dance-t)*Math.PI/1.1):0);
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
            double y=SwimY(s),size=s.Scale*(s.F.Kind==48?2.5:1);
            double lid=t<s.BlinkEnd?Sin(Math.PI*(t-s.BlinkStart)/(s.BlinkEnd-s.BlinkStart)):0;
            if(s.F.Kind==27 && s.Figure>.65 && t>=s.Happy)lid=1;
            if(s.F.Kind==34 && ShowAge(s)>=0 && t>=feedEnd)lid=1;
            if(s.F.Kind==39 && ShowAge(s)>=0 && ShowAge(s)<.18)lid=Sin(ShowAge(s)*Math.PI/.18);
            tankMesh.QueueFish(s.F.Kind,s.X,y-SchoolTop,s.Depth,size,s.Turn+(.026+.075*s.Stroke)*Sin(s.Phase),s.Pitch,s.Roll,
                s.Phase,t<s.Happy,t<s.Mouth,s.Stroke,s.Bank,lid,s.F.Kind==49?TwinTurn(ShowAge(s)):s.Expression, s.F.Kind>=32?ShowAge(s):s.F.Kind>=24 && s.F.Kind<32 && (t+s.F.Id*6.23)%23<=6?((t+s.F.Id*6.23)%23)/6:-1);
        }
        DrawVisitor();
        DrawReef(); // Translucent bell samples the already depth-tested school.
        renderedAt=t;renderedLight=DisplayLight;schoolFrame=tankMesh.Frame();
        d.DrawImage(schoolFrame,view);
        foreach(var s in school){
            DrawRipples(s);DrawSecondShow(s);
            if(!Garden.IsRare(s.F.Kind))continue;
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
    void DrawFish(int k,double x,double y,double scale,double face,double phase,double angle,bool happy,bool eating,bool silhouette=false){
        int id=k+(silhouette?512:0)+(happy?64:0)+(face<0?128:0)+(eating?256:0);
        int slot=panel==6 || scale<.5 || scale>1.5?0:(face>0?1:2);
        BitmapSource picture;
        if(slot!=0 || !thumbnails.TryGetValue(id,out picture)){
            if(portrait[slot]==null)portrait[slot]=new FishRenderer(196,144,1.75);
            var mesh=portrait[slot];
            mesh.Clear();
            if(slot==0)phase=1;
            mesh.Fish(k,k==51?98+face*30:98,72,0,k==51?.72:k==40 || k==44?.86:k==48?1.36:1,face*(1+.16*Sin(phase*.5)),.035,face*(k==16||k==23?.43:.09),phase,happy,eating);
            picture=mesh.Frame();
            if(slot==0){
                // Cache the solid silhouette separately so unlocking immediately reveals the full model.
                if(silhouette){
                    int w=picture.PixelWidth,h=picture.PixelHeight;
                    var pixels=new int[w*h];
                    picture.CopyPixels(pixels,w*4,0);
                    for(int i=0;i<pixels.Length;i++)pixels[i]=pixels[i]==0?0:unchecked((int)0xff63849a);
                    picture=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,pixels,w*4);
                }else picture=picture.Clone();
                picture.Freeze();thumbnails[id]=picture;
            }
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
        int k=selected==null?previewKind:selected.Kind;
        Rect box=new Rect(63,91,394,214);
        d.PushClip(new RectangleGeometry(box,19,19));
        d.DrawImage(WaterScene(g.Habitat,g.Light),new Rect(63,78,394,246));
        R(63,91,394,214,0,"#7695FCF4/#508BE6F6");
        for(int i=0;i<9;i++)Bubble(86+(i*103)%342+Sin(i+t)*8,320-(i*79+t*19)%242,3+i%5);
        d.DrawEllipse(waterShadow,null,new Point(260,284),105,13);
        inspector.Clear();
        double scale=(k>=32?1.65:k==12 || k==15 || k==18 || k==20?1.64:k==16 || k==23?1.84:2.03)/(1+.64*Math.Abs(tilt));
        if(k==40 || k==44)scale*=.78;
        if(k==51)scale*=.81;
        if(k==48)scale*=1.42;
        bool showable=viewingAnimal<0?k>=32:viewingAnimal>=6;
        double age=showable && previewEnd>t?Math.Max(0,1-(previewEnd-t)/ShowTime):-1;
        double strength=Pulse3(age);
        if(viewingAnimal>=0){
            int species=viewingAnimal;
            double zoom3=species>=6?2.22:species==3 || species==0?2.58:species==2?2.6:2.84;
            inspector.Animal(species,197,107+9*strength,0,zoom3,orbit,tilt,species==7?1:0,Phase(species),strength);
        }
        double tiltNow=tilt+(k>=40?Nod3(k,age):0)+(k==35?.22*strength:0);
        double yawNow=orbit;
        if(age>=0){
            double facing=k==40?2.86-2.43*Clamp((age-.22)*4,0,1):k==48?.49:k==42 || k==46?.59:k==32?0:k==39?.18:k==35?.78+.24*Sin(age*9):1.04;
            yawNow+=Math.IEEERemainder(facing-yawNow,2*Math.PI)*strength;
        }
        double px=260+(k==51?56:24)*Sin(yawNow),py=198+Sin(t*1.8)*3+strength*10+(k>=40?scale*Lift3(k,age):0);
        double light=age>=0 && (k==36 || k==37 || k==39)?Clamp(age*4-1,-1,1):strength;
        if(viewingAnimal<0){
            double lid=t%6.2<.23?Sin(Math.PI*(t%6.2)/.23):0;
            if(k==34 && age>=0)lid=1;
            if(k==39 && age>=0 && age<.18)lid=Sin(age*Math.PI/.18);
            inspector.Fish(k,px-63,py-91,0,scale,yawNow,tiltNow,
                (k==16||k==23?.29:.04)*Sin(yawNow)+(k==34?.7*strength:0),t*4.32*Tempo(k),false,false,.66,0,lid,k==49?TwinTurn(age):light);
        }
        d.DrawImage(inspector.Frame(),box);
        if(showable && age>=0){
            if(viewingAnimal<0)ShowEffect(k,age,px,py,k==34 || k==36?1.21:scale,yawNow,tiltNow,light);
            R(169,100,182,25,12,"#EBFFFFFF");
            Txt(viewingAnimal>=6?greetings[viewingAnimal]:k==37 && age>.4?secondHello[5]:voices[k],260,112,13,ink);
        }
        Pop();
        Target("orbit",63,91,394,214);
        if(showable)Btn("showMove",age>=0?"再看一次":"招牌动作",74,266,98,29);
        if(ShopPreview){
            R(210,272,100,26,13,"#C4235366");
            Txt("拖动旋转",260,285,13,white);
            Btn("pickPreview",g.Full?"已满缸":"选购 · "+Garden.FishPrices[k]+" 珍珠",278,45,136,32,true,!g.Full);
        }else if(viewingAnimal<0 && CurrentBirth!=null)Btn("family","出生记录",315,45,99,32);
        else Txt("拖动旋转",365,66,14,mint);
        Btn("detail",path.Contains(FishShop)||path.Contains(ReefPage)?"返回小铺":selected==null?"返回图鉴":"返回档案",65,316,115,34);
        Btn("front","看正面",191,316,114,34);
        Btn("spin",spin?"暂停旋转":"自动旋转",316,316,139,34,true);
    }
}
