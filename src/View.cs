using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

public partial class Pool {
    class HitBox {public Rect Rect;public string Id;}
    List<HitBox> hit=new List<HitBox>();
    void Target(string id,double x,double y,double w,double h){
        Rect r=new Rect(x,y+railShift,w,h);
        if(drawingPanel)r=new Rect(PanelScreen(new Point(x,y)),new Size(w*panelScale,h*panelScale));
        hit.Add(new HitBox{Id=id,Rect=r});
    }
    string Hit(Point p){
        for(int i=hit.Count-1;i>=0;i--)if(hit[i].Rect.Contains(p))return hit[i].Id;
        if(panel!=0)return "";
        int toy=ToyAt(p);if(toy>=0)return "splash"+toy;
        if(!Inside(p))return "drag";
        if(g.Clock>=g.BonusAt && Distance(p.X,p.Y,Gift)<25)return "gift";
        var cover=TopDecorAt(p,true);
        if(cover!=null)return cover.Kind==24?"house":"water";
        int owner=VisibleAt(p);
        if(owner==VisitorPick)return "visitor";
        if(owner<0)return "greet"+(-1-owner);
        if(owner>0)return "fish";
        // Retain forgiving hit areas on the clear water around small models.
        if(VisitorAt(p))return "visitor";
        var fish=FishAt(p);
        int resident=ResidentAt(p,fish==null?double.NegativeInfinity:fish.Depth);
        if(resident>=0)return "greet"+resident;
        if(fish!=null)return "fish";
        var back=TopDecorAt(p,false);
        return back!=null && back.Kind==24?"house":"water";
    }
    const string original="M 30,26 Q 260,1 490,26 Q 504,29 504,49 C 504,90 513,239 497,301 Q 487,343 442,350 Q 260,367 78,350 Q 33,343 23,301 C 7,239 16,90 16,49 Q 16,29 30,26 Z";
    void DrawWater(){
        if(layer==IntPtr.Zero && surface==null){T(0,6);G(tank,"#42568395","#2688A9AF",7);Pop();}
        G(tank,"#D2F4FFFF/#DAA3E3E8","#B6FFFFFF",6);
        d.PushClip(Geo(tank));
        if(DisplayTank==0 || DisplayTank==1){
            // The contour of the glass itself is the single upper rim.
            d.DrawImage(WaterScene(DisplayHabitat,DisplayLight),new Rect(7,10,506,353));
            R(7,10,506,82,0,DisplayLight==0?"#AEFFFFFF/#00FFFFFF":"#30CAEEFF/#00CAEEFF");
        }else{
            E(260,27,248,16,"#F0FDFF/#A6EAEC","#C0FFFFFF",2);
            E(260,32,240,14,"#8DE4E9/#D0FFFF","#81FFFFFF",2);
            d.DrawImage(WaterScene(DisplayHabitat,DisplayLight),new Rect(7,48,506,315));
        }
        Pop();
    }
    void Scene(){
        DrawLayer(ref waterLayer,DrawWater);
        d.PushClip(Geo(tank));
        if(DisplayTank>=2){
            T(0,Sin(t*1.6)*1.3);
            G("M10,48 C90,23 154,65 254,46 S400,22 510,46 L510,72 Q267,96 10,72 Z","#70B9F9F0/#00FFFFFF");
            G("M8,36 Q110,31 180,43 T323,42 T511,34 L511,59 C418,43 388,70 289,59 S133,70 8,57 Z","#C2E0FFFD/#A269EAE6");
            G("M8,57 C133,70 190,48 289,59 S418,43 511,59",null,"#E7FFFFFF",2.4);
            G("M45,67 Q112,72 160,63 M224,60 Q275,59 298,65 M340,67 Q405,57 439,59",null,"#75FFFFFF",2.4);Pop();
        }
        for(int i=0;i<9;i++){
            double u=(i*.618+t*(.028+.008*(i%4)))%1;
            double x=37+(i*131)%444+Sin(t*(.7+i%3*.23)+i*2)*7,y=307-u*246;
            double r=2.2+(i*7)%8;
            Bubble(x,y,r,Math.Min(1,Math.Min(u,1-u)*7)*.86);
        }
        ShowDecor(false);
        // The light is part of the water and background now. Fish and reef
        // animals are lit separately by LightingRigs in their renderer, so a
        // painted wash is no longer laid over the finished 3D animals.
        DrawLighting();
        if(t<feedEnd)for(int i=0;i<school.Count;i++){
            if(school[i].Ate)continue;
            Point p=Pellet(i);
            E(p.X,p.Y,4,4,"*#FFEF98/#FF9754/#CE6030",white,1.1);
            E(p.X+7,p.Y-7,2.5,2.5,"#FFAF3F","#FFF6D3");
        }
        // Solid pixels of the foreground plane occlude the complete animal
        // layer, including partly transparent pixels of swaying corals/plants.
        // Masking the layer (instead of relying on the ornament's own alpha)
        // keeps a translucent foreground pixel blended with water, never with
        // a fish that is behind it. The mask uses the same alpha>30 hit rule.
        BitmapSource frontMask=FrontOcclusionMask();
        bool masked=frontMask!=null;
        if(masked){
            if(frontMaskBrush==null)frontMaskBrush=new ImageBrush{
                Stretch=Stretch.Fill,ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,520,366)};
            frontMaskBrush.ImageSource=frontMask;
            d.PushOpacityMask(frontMaskBrush);
        }
        DrawSchool();
        // Thoughts, bubbles, hearts and sparkles belong to the animals, so
        // they sit under the foreground plane as well. Otherwise a foreground
        // ornament could hide a fish but leave its thought bubble floating on
        // top, making it look as though the animal were in front of the decor.
        DrawThought();
        if(t<tapEnd){
            double age=tapEnd-t;
            d.DrawEllipse(null,FadeEdge(white,2,age/2.6),tap,40-age*13,20-age*6);
        }
        foreach(var f in fx){
            if(f.Type==0) Heart(f.X,f.Y,f.Size,f.Life*3);
            if(f.Type==1) Bubble(f.X,f.Y,f.Size,f.Life*3);
            if(f.Type==2) Spark(f.X,f.Y,f.Size,"#FFF6A1",f.Life*3);
        }
        if(masked)Pop();
        ShowDecor(true);
        DrawLightingWrap();
        if(g.Clock>=g.BonusAt && panel!=Studio){
            Point p=Gift;
            Bubble(p.X,p.Y,20);Pearl(p.X,p.Y,12);
            if(pearlWait>0)for(int j=0;j<20*pearlWait/.85;j++)
                E(p.X+Sin(j*Math.PI/10)*23,p.Y-Cos(j*Math.PI/10)*23,2,2,"#FFF9A2");
            Spark(p.X-14,p.Y-13,7+Sin(t*4)*2,white);
        }
        Pop();
        DrawLayer(ref glassLayer,DrawGlass);
        if(panel!=Studio)FloatToys();
        // Both values can change while the wallpaper glass stays cached.
        if(layer!=IntPtr.Zero){
            string balance=g.Pearls.ToString();
            double width=34+Math.Max(2,balance.Length)*9;
            Op(.78);
            R(51,44,width,22,11,"#B11C5269","#B3FFFFFF",.85);
            Pearl(64,55,6.5);
            Txt(balance,51+(width+19)/2,55,14,white);
            Pop();
            if(g.HasNotifications)E(467,45,5,5,"#FF6756",white,1);
        }
    }
    void DrawGlass(){
        d.PushClip(Geo(tank));
        // Refracted edges and reflections on the front glass.
        G(tank,">#8BFFFFFF/#02FFFFFF/#00FFFFFF/#00FFFFFF/#00FFFFFF/#00FFFFFF/#00FFFFFF/#00FFFFFF/#00FFFFFF/#01FFFFFF/#88FFFFFF");
        if(layer==IntPtr.Zero && surface==null)G(tank,null,"#84F4FFFF",15);
        if(DisplayTank==0)G("M27,62 C20,130 23,208 29,251 M492,64 Q500,170 491,229",null,"#9FFFFFFF",3);
        G("M32,100 Q28,137 31,159 M32,177 L32,188 M485,102 Q489,122 486,145",null,"#B1FFFFFF",6);
        G("M41,306 Q51,335 99,335 M483,296 Q476,322 452,327",null,"#B6FFFFFF",5);
        Pop();
        G(tank,null,"#EDFAFFFF",3.7);
        Rim();
        if(layer!=IntPtr.Zero)WallpaperMark();
    }
    // The hit boxes stay put while the labels fold into the bottom rim.
    static readonly string[] tools={"games","b2","memory","studio"};
    static readonly string[] captions={"乐园","鱼册","回忆","装饰"};
    static readonly string[] trims={"#7EC9CB","#F299AE","#B97638","#C28A3B"};
    static readonly string[] surfaces={"#F6FFFF/#D4F3F2","#FFFDFD/#FFE4EB","#FFFCED/#FFE0AE","#FFF9E6/#FFE4A2"};
    double reveal=1,foldAt=2.4;
    void UpdateTools(double dt){
        if(IsMouseOver || pending || GuideVisible)foldAt=t+.65;
        reveal=Clamp(reveal+(t<foldAt?dt*7:-dt*4.6),0,1);
    }
    void Glyph(string id,double x,double y,string c,double scale){
        T(x,y);S(scale,scale);
        if(id=="close" || id=="dismiss")G("M-5,-5 L5,5 M-5,5 L5,-5",null,c,2.1);
        if(id=="pause"){L(-3,-5,-3,5,c,3);L(3,-5,3,5,c,3);}
        if(id=="back")G("M2,-6 L-4,0 L2,6",null,c,2.3);
        if(id=="min")L(-5,2,5,2,c,2.2);
        if(id=="pin"){
            A(35);G("M-5,-6 H5 M-3,-6 V-1 L-5,2 H5 L3,-1 V-6 M0,2 V7",null,c,1.85);Pop();
        }
        if(id=="mini"){
            if(mini)G("M-6,-1 V-6 H-1 M1,6 H6 V1 M-6,-6 L-1,-1 M6,6 L1,1",null,c,1.8);
            else G("M-1,-6 V-1 H-6 M1,6 V1 H6 M-6,-6 L-1,-1 M6,6 L1,1",null,c,1.8);
        }
        Pop(2);
    }
    void Small(string id,double x,double y,bool active=false,double s=1){
        Target(id,x-18*s,y-18*s,36*s,36*s);
        E(x,y,15*s,15*s,active?mint:hover==id?"#C1F3EA":"#DEF5F3",white,1);
        Glyph(id,x,y,active?white:ink,s);
    }
    double railShift;
    void TopRail(){
        railShift=g.Floats.Count>=2?-26:0;T(0,railShift);
        double extra=(g.Capacity>=10?11:0)+(g.Pearls>=10000?9:0);
        double mid=g.Capacity>=10?111:100;
        Target("status",40,43,131+extra,32);
        R(40,46,131+extra,25,12.5,hover=="status"?white:"#DBFCFFFF",white,1.25);
        DrawFish(0,56,58.5,.193,1,1,0,false,false);
        Txt(g.Fish.Count+"/"+g.Capacity,(66+mid)/2,58.5,13,ink);
        L(mid,53,mid,64,"#A1CBCD",1);
        Pearl(mid+14,58,7);
        Txt(g.Pearls.ToString(),mid+45+(g.Pearls>=10000?4:0),58.5,13,ink,true,0,g.Pearls>=10000?44:36);

        R(280,46,197,25,12.5,"#DEFAFFFF",white,1.3);
        Target("settings",280,42,43,33);
        if(hover=="settings")R(282,48,39,21,10,"#CAEEE9");
        Txt("设置",301.5,58.5,13,ink);
        L(323,52,323,65,"#A1CBCD",1);
        Target("desktop",323,42,43,33);
        if(hover=="desktop")R(325,48,39,21,10,"#CAEEE9");
        Txt("桌面",344.5,58.5,13,ink);
        L(366,52,366,65,"#A1CBCD",1);
        for(int i=0;i<4;i++){
            string id=i==0?"pin":i==1?"mini":i==2?"min":"close";
            double x=380+27*i;
            Target(id,x-13.5,42,27,33);
            bool on=i==0 && g.Pinned;
            if(hover==id || on)E(x,58.5,10,10,hover==id && i==3?"#FFE1DC":on?"#25B7A9":"#C5F3ED");
            Glyph(id,x,58.5,on?white:hover==id && i==3?"#DD615B":ink,.82);
        }
        Pop();railShift=0;
    }
    void Hud(){
        if(g.Clean)return;
        if(mini){
            if(IsMouseOver || testMode){
                Small("mini",448,63,false,1.32);Small("pin",397,63,g.Pinned,1.32);
            }
            return;
        }
        double ease=reveal*reveal*(3-2*reveal);
        if(reveal>0){Op(ease);TopRail();Pop();}
        double bow=DisplayTank==2?0:1;
        // Follow the curve and material of the tank's base.
        string lip=DisplayTank==2?"M-155,-17 H155 Q172,-17 172,0 Q172,17 155,17 H-155 Q-172,17 -172,0 Q-172,-17 -155,-17 Z":
            "M-155,-22 Q0,-12 155,-22 C178,-23 179,10 156,12 Q0,22 -156,12 C-179,10 -178,-23 -155,-22 Z";
        Op(.78+.22*ease);
        T(260,339);S(.92+.08*ease,.74+.26*ease);
        T(0,2.6);G(lip,trims[DisplayTank],trims[DisplayTank],1.6);Pop();
        G(lip,surfaces[DisplayTank],white,1.7);
        Pop(3);
        int n=tools.Length;
        for(int j=0;j<n;j++){
            double off=j-(n-1)/2.0;
            double x=260+off*(52+4*ease),y=339-bow*off*off*.72;
            string id=tools[j];
            Target(id,260+off*56-28,y-20,56,40);
            bool hot=hover==id;
            if(hot)R(x-27,y-14,54,28,14,white);
            if(j!=0 && ease>.01){
                Op(ease*.56);L(x-28.5,y-6,x-28.5,y+6,trims[DisplayTank],1);Pop();
            }
            double ix=x-15*ease,iy=y-(hot?1.4:0);
            double size=hot?.72:.52+.13*ease;
            if(id=="studio")OrnamentArt(1,ix,iy,size*.51);
            else if(id=="games")GameIcon(ix,iy,size);
            else if(id=="memory")Icon(1,ix,iy,size);
            else Icon(2,ix,iy,size);
            if(ease>0){
                Op(ease);
                Txt(captions[j],x+10,y,13,ink);
                Pop();
            }
            if((id=="b2" && g.BookBadge) || (id=="memory" && g.HasMail))
                Badge(x+12+11*ease,y-11);
        }
    }
    void Badge(double x,double y){E(x,y,4.7,4.7,"#FF6756",white,1.35);}
    void Notices(){
        if(g.Clean && panel==0)return;
        bool guiding=panel==0 && !mini && GuideActive;
        string str=t<toastEnd?toast:"";
        if(str=="" && panel==0 && !mini && (!guiding || guideFolded) && t-hoverAt>.45){
            switch(hover){
                case "pin":str=g.Pinned?"取消置顶":"窗口置顶";break;
                case "mini":str="迷你模式  ·  按 M 切换";break;
                case "min":str="最小化";break;
                case "close":str=g.CloseToTray?"保存并收起到托盘":"保存并退出";break;
                case "status":str="查看成长进度和陪伴设置";break;
                case "b2":str=g.HasNews?"鱼册 · 有未读动态":g.NewRares!=0?"图鉴 · 发现了新稀有小鱼":"小鱼档案、动态、图鉴与来信";break;
                case "memory":str=g.HasMail?"信笺 · 有新明信片":"小鱼关系与旅行信笺";break;
                case "studio":str="用珍珠购买装饰，自由摆放";break;
                case "games":str="小游戏和今日心愿";break;
                case "settings":str="存档与设置";break;
                case "desktop":str="按 Esc 进入互动壁纸模式，或点击调整互动";break;
                case "gift":str="点击收集珍珠";break;
                case "greet1":if(str=="")str="珍珠扇贝 · 拖动摆放，轻点打开";break;
                case "fish":if(str=="" && t-hoverAt>1)str="轻点摸摸，双击查看档案";break;
                case "house":if(str=="")str="叫小鱼回家";break;
            }
            if(str=="" && hover.StartsWith("splash"))str=g.Fish.Count==0 || g.IgnorePointer?
                toyMoves[int.Parse(hover.Substring(6))]:g.Clock<g.FeedAt?Garden.Duration(g.FeedAt-g.Clock)+" 后可再喂":"停留 1.25 秒喂食 · 点击玩耍";
            if(str=="" && hover.StartsWith("greet"))str=reefNames[int.Parse(hover.Substring(5))]+"  ·  轻点打招呼";
        }
        bool compact=mini && panel==0;
        if(str=="" || (compact && !IsMouseOver))return;
        double width=Math.Min(panel==0?454:394,42+str.Length*(compact?19:14.5));
        double y=guiding?(duckWait>0?104:97):panel==0?(hover.StartsWith("greet") && mouse.Y>260?251:292):15;
        R(260-width/2,y-14,width,28,14,"#E5235366","#A5FFFFFF",1);
        Txt(str,260,y,compact?18:13,white,true,0,width-18);
    }
    protected override void OnRender(DrawingContext context){
        d=context;hit.Clear();Scene();
        if(panel==10 || panel==11)DrawTankArcade();
        else if(panel==0){Hud();GuideView();}
        else if(panel==Studio){
            if(lightOffer>=0)Target("outside",0,0,520,H);
            else{Target("waterArea",8,30,504,329);DrawSelection();}
            if(testMode)DrawStudio();
        }else if(testMode)DrawPanel();
        else Target("outside",0,0,520,H);
        if(panel==0 || panel==Studio || (testMode && panel!=10 && panel!=11))Notices();
        d=null;
    }
}
