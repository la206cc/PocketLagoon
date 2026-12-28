using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

public partial class Pool {
    const int Studio=14;
    int shelf;
    Ornament focusItem,trial;
    int lightOffer=-1;
    Vector grabOffset;
    bool movingItem,cycleGrab;
    Point? lastPickSpot;
    Point grabStart;
    bool repeatPick,dragStarted;
    Ornament Picked {get{return trial??focusItem;}}
    void ResetDecor(){
        if(movingItem){pending=false;ReleaseMouseCapture();}
        ClearSelection();lookIndex=-1;pendingOverwrite=-1;lightOffer=-1;
    }
    void ClearSelection(){
        focusItem=trial=null;movingItem=cycleGrab=false;lastPickSpot=null;
    }
    void TryItem(int kind){
        if(DecorItem.IsFloor(kind)){
            var floor=g.Ornaments.FirstOrDefault(o=>o.Kind==kind && !o.Stored);
            if(floor!=null){ClearSelection();focusItem=floor;return;}
        }
        var old=g.Ornaments.FirstOrDefault(o=>o.Kind==kind && o.Stored);
        trial=old==null?new Ornament{Kind=kind}:old.Copy();trial.Stored=false;
        if(old==null)trial.Move(260,324-DecorItem.All[kind].Height*ContentScale/2.0,g.Tank,ContentScale);
        focusItem=null;cycleGrab=false;toastEnd=0;
    }
    double Flow(Ornament o){
        int k=o.Kind;
        if(g.Quiet || panel==Studio || !(k<=3 || k==8 || k==41 || k==43 || k==44))return 0;
        double phase=o.X*.038+o.Y*.017+k*.8;
        return .76*Sin(t*1.46+phase)+.24*Sin(t*2.36+phase*.74);
    }
    static readonly string[] glowColors={
        "~#CF85F7FF/#5285F7FF/#0039CEFF","~#D0E093FF/#58CD81FF/#008565F2","~#CFFFB5DB/#52FFABCB/#00E966B1",
        "~#D5FFE58A/#52FFE888/#00FFAB35","~#CF8AFFCF/#526BFFDD/#0032F7C8"
    };
    void ShowItem(Ornament o){
        var box=ItemBox(o,ContentScale);
        var f=ItemFrame(o,ContentScale);
        int k=o.Kind;
        bool animate=!g.Quiet && panel!=Studio;
        double phase=o.X*.038+o.Y*.017+k*.8,scale=o.Scale*ContentScale;
        bool crystal=k>=15 && k<=19 || k==37;
        if(o.Floor){
            if(o.Angle==0)SandArt(k,f,o.Flipped);
            else SlopedSand(o,f);
            return;
        }
        double depth=Clamp((box.Bottom-220)/86,0,1);
        if(depth>0 && k!=36 && k!=31){
            d.DrawEllipse(Fade("~#7B133765/#00133665",depth),null,new Point(o.X+2*scale,box.Bottom),box.Width*.69,scale*7.3);
            d.DrawEllipse(Fade("~#81133455/#00183951",depth),null,new Point(o.X,box.Bottom),box.Width*.45,scale*3);
        }
        if(o.Angle!=0)A(o.Angle,o.X,o.Y);
        if(crystal){
            var glow=Fade(glowColors[k==37?0:k-15],animate?.79+.19*Sin(t*1.8+phase):.72);
            d.DrawEllipse(glow,null,new Point(o.X,o.Y),f.Width*.88,f.Height*.76);
        }
        OrnamentArt(k,o.X,o.Y,scale,o.Flipped,Flow(o));
        if(crystal || k==21 || k==22 || k==23 || k==48){
            double flicker=animate?Math.Pow(Math.Max(0,Cos(t*1.95+phase)),6):.42;
            double x=o.X+(o.Flipped?1:-1)*f.Width*(k==21?.08:k==22?.16:.19);
            double y=o.Y+f.Height*(k==21?.02:k==22?.13:-.15);
            double r=(2.6+flicker*4.6)*scale;
            E(x,y,r*1.45,r*1.45,"~#AEFFFFFF/#00FFFFFF");
            Spark(x,y,r,white);
        }
        if(o.Angle!=0)Pop();
        if(animate && (k==6 || k==8 || k==21 || k==24)){
            double u=(t*.28+phase)%1;
            if(u<.55 && box.Top-u*102>60){
                Bubble(o.X+Sin(phase+u*10)*5,box.Top-u*102,(2+u*3)*scale,.8*Sin(u*5.71));
            }
        }
    }
    // The list is back-to-front within each plane. A preview occupies the
    // exact slot that PlaceDecor will commit (sand starts at the back).
    void ShowDecor(bool front){
        var preview=panel==Studio?trial:null;
        bool swap=preview!=null && preview.Floor;
        if(swap && preview.Foreground==front)ShowItem(preview);
        foreach(var o in g.Ornaments){
            if(o.Stored || o.Foreground!=front || (swap && o.Floor))continue;
            if(DisplayTank==g.Tank)ShowItem(o);
            else{
                var copy=o.Copy();
                copy.Move(o.X,o.Y,DisplayTank,ContentScale);
                ShowItem(copy);
            }
        }
        if(!swap && preview!=null && preview.Foreground==front)ShowItem(preview);
    }
    Ornament TopDecorAt(Point pt,bool front){
        for(int i=g.Ornaments.Count-1;i>=0;i--){
            var o=g.Ornaments[i];
            if(o.Stored || o.Foreground!=front || !ItemBox(o,ContentScale).Contains(pt))continue;
            if(new ItemPixels(o,Flow(o),ContentScale).Solid(pt.X,pt.Y))return o;
        }
        return null;
    }
    static readonly byte[][] masks=new byte[DecorItem.All.Length][];
    static byte[] ItemMask(int kind){
        if(masks[kind]!=null)return masks[kind];
        var image=ornaments[kind];
        var pixels=new int[image.PixelWidth*image.PixelHeight];
        image.CopyPixels(pixels,image.PixelWidth*4,0);
        var mask=new byte[pixels.Length];
        for(int i=0;i<pixels.Length;i++)mask[i]=(byte)((uint)pixels[i]>>24);
        return masks[kind]=mask;
    }
    bool SolidPixel(Ornament o,Point pt){
        return new ItemPixels(o,0,ContentScale).Solid(pt.X,pt.Y);
    }
    struct ItemPixels {
        readonly byte[] mask;
        readonly int width,height;
        readonly double cx,cy,c,s,w,h,skew;
        readonly bool floor,flip;
        public ItemPixels(Ornament o,double flow=0,double content=1){
            var image=ornaments[o.Kind];var frame=ItemFrame(o,content);
            mask=ItemMask(o.Kind);width=image.PixelWidth;height=image.PixelHeight;
            cx=o.X;cy=o.Floor?frame.Top:o.Y;c=Cos(o.Radians);s=Sin(o.Radians);
            w=frame.Width;h=frame.Height;floor=o.Floor;flip=o.Flipped;
            skew=Math.Tan(flow*4.8*Math.PI/180);
        }
        public bool Solid(double x,double y){
            // Invert the same rotation, reflection and local sway used to paint.
            double dx=x-cx,dy=y-cy,localX=dx*c+dy*s,localY=dy*c-dx*s;
            if(floor)return localY/h>30.0/(255*5);
            double v=localY/h+.5;
            double u=((flip?-localX:localX)-skew*(localY-h*.5))/w+.5;
            if(u<0 || u>=1 || v<0 || v>=1)return false;
            return mask[(int)(v*height)*width+(int)(u*width)]>30;
        }
    }
    bool Overlap(Ornament a,Ornament b){
        var area=Rect.Intersect(ItemBox(a,ContentScale),ItemBox(b,ContentScale));
        if(area.IsEmpty)return false;
        var first=new ItemPixels(a,0,ContentScale);var second=new ItemPixels(b,0,ContentScale);
        for(double y=Math.Max(30,Math.Floor(area.Top))+.5;y<area.Bottom && y<359;y++){
            double inset=GlassInset(g.Tank,y);
            double right=Math.Min(area.Right,520-inset);
            for(double x=Math.Max(inset,Math.Floor(area.Left))+.5;x<right;x++)
                if(first.Solid(x,y) && second.Solid(x,y))return true;
        }
        return false;
    }
    Ornament ItemAt(Point pt,Ornament after=null){
        if(trial!=null)return trial;
        if(after==null && cycleGrab && focusItem!=null && OnSelection(pt))return focusItem;
        Ornament fallback=null,top=null;
        bool takeNext=after==null;
        for(int plane=1;plane>=0;plane--)
        for(int i=g.Ornaments.Count-1;i>=0;i--){
            var o=g.Ornaments[i];
            if(o.Stored || o.Foreground!=(plane==1) || !ItemBox(o,ContentScale).Contains(pt))continue;
            if(fallback==null && !o.Floor && InFrame(o,pt,0,ContentScale))fallback=o;
            if(!SolidPixel(o,pt))continue;
            if(takeNext)return o;
            if(top==null)top=o;
            if(o==after)takeNext=true;
        }
        return top??fallback;
    }
    void DrawStudio(){
        R(8,364,504,261,23,"#52245068");
        R(8,361,504,259,23,"#F9FFFF/#E3F6F5",white,2);
        Btn("basicShelf","基础",14,369,42,31,shelf<5 || shelf==LightingShelf);
        Btn("themeShelf","主题",61,369,42,31,shelf>=5 && shelf<10);
        Pearl(114,385,8);Txt(g.Pearls.ToString(),125,385,14,ink,true,-1,40);
        Btn("toys","玩具",171,369,44,31);
        Btn("decorFavorites","收藏夹",220,369,58,31);
        Btn("cycleItem","换摆件",283,369,64,31,false,trial==null && g.Ornaments.Any(o=>!o.Stored));
        Btn("decor","背景与鱼缸",351,369,84,31);
        Btn("finishDecor","完成",441,369,60,31,true);
        DrawShelf();
    }
    void DrawShelf(){
        bool lighting=shelf==LightingShelf,basic=lighting || shelf<5;
        int tabs=basic?6:5;
        for(int j=0;j<tabs;j++){
            int i=basic?(j==5?LightingShelf:j):5+j;
            double x=basic?20+j*80:20+j*97,w=basic?76:92;
            string id="group"+i,label=i==10?"灯光":DecorItem.Groups[i];
            Target(id,x,410,w,35);
            if(i==shelf || hover==id)R(x,413,w,30,15,i==shelf?"#23BFA9/#14A595":"#D7F3F0");
            Txt(label,x+w/2,428,15,i==shelf?white:sub);
        }
        if(lighting){
            for(int k=0;k<Garden.LightCount;k++){
                int x=20+k*97;string id="light"+k;bool active=g.Light==k,owned=g.OwnLight(k),offered=lightOffer==k;
                Target(id,x,450,92,108);
                R(x,453,92,106,14,"#19268586");
                R(x,450,92,106,14,active?"#D4FCED/#F4FFF9":offered?"#FFF4E8/#FFFBF6":white,active?mint:offered?coral:hover==id?"#6DDCC8":"#D4EAE8",active||offered?2:1);
                LightPreview(k,new Rect(x+3,455,86,42));
                R(x+3,455,86,42,10,null,active?mint:offered?coral:hover==id?"#6DDCC8":"#CBE7E9",active||offered?2:1);
                Txt(lightNames[k],x+46,514,14,ink);
                Txt(active?"使用中":offered?"预览中":owned?"点击预览":Garden.LightPrices[k]+" 珍珠",x+46,537,13,active?mint:offered?coral:sub);
            }
            if(lightOffer>=0 && lightOffer<Garden.LightCount){
                bool available=g.OwnLight(lightOffer);
                int price=available?0:Garden.LightPrices[lightOffer];
                Txt("预览 · "+lightNames[lightOffer]+" · "+lightNotes[lightOffer],20,588,14,ink,true,-1,246);
                Btn("lightCancel","取消",274,572,58,33);
                Btn("lightBuy",available?"应用":g.Pearls<price?"还差 "+(price-g.Pearls)+" 珍珠":price+" 珍珠 · 购买并使用",338,572,160,33,true,g.Pearls>=price);
            }else Txt(lightNames[g.Light]+" · "+lightNotes[g.Light],260,588,15,sub,false,0,474);
            return;
        }
        for(int i=0;i<DecorItem.PerGroup;i++){
            int k=shelf*DecorItem.PerGroup+i,x=20+i*97;string id="sample"+k;
            var item=DecorItem.All[k];int stock=g.InStorage(k);
            bool active=Picked!=null && Picked.Kind==k;
            Target(id,x,450,92,108);
            R(x,453,92,106,14,"#19268586");
            R(x,450,92,106,14,active?"#D4FCED/#F4FFF9":white,active?mint:hover==id?"#6DDCC8":"#D4EAE8",active?2:1);
            E(x+46,498,29,5,"~#502CB2AC/#002CB2AC");
            bool floor=DecorItem.IsFloor(k);
            if(floor)SandArt(k,new Rect(x+10,459,72,39),false);
            else OrnamentArt(k,x+46,478,Math.Min(68.0/item.Width,46.0/item.Height));
            Txt(item.Name,x+46,514,14,ink);
            if(floor && g.Ornaments.Any(o=>o.Kind==k && !o.Stored))Txt("已铺设",x+46,537,13,mint);
            else if(stock>0)Txt("收纳 ×"+stock,x+46,537,13,mint);
            else{
                Pearl(x+34,537,7);
                Txt(item.Price.ToString(),x+55,537,14,"#A56326");
            }
        }
        if(Picked==null){
            Txt("选一件拖进缸里试摆，确认后才扣珍珠",260,588,15,sub,false);
            return;
        }
        var pick=Picked;
        R(19,572,104,33,16,"#FAFFFF");
        Btn("smaller","－",19,572,30,33,false,pick.Size>Ornament.MinSize);
        Txt(Math.Round(pick.Scale*100)+"%",71,588,13,ink);
        Btn("bigger","＋",93,572,30,33,false,pick.Size<Ornament.MaxSize);
        Btn("mirror","翻转",128,572,50,33);
        R(183,571,92,35,17,"#D1EBEB");
        for(int i=0;i<2;i++){
            int left=184+i*45;
            bool on=pick.Foreground==(i==1);
            string id=i==1?"foreground":"background";
            Target(id,left,572,45,33);
            if(on || hover==id)R(left,572,45,33,16,on?"#22BBAA/#129E95":white);
            Txt(i==1?"前景":"后景",left+22.5,588,14,on?white:ink);
        }
        if(trial!=null){
            int cost=g.PlaceCost(trial.Kind);
            Btn("cancelItem","取消",280,572,55,33);
            Btn("placeItem",cost==0?"从收纳中摆放":g.Pearls<cost?"还差 "+(cost-g.Pearls)+" 珍珠":cost+" 珍珠 · 购买并摆放",340,572,160,33,true,g.Pearls>=cost);
        }else{
            int index=g.Ornaments.IndexOf(pick);
            Btn("raiseItem","向前移",280,572,72,33,false,AdjacentLayer(index,1)>=0);
            Btn("lowerItem","向后移",357,572,72,33,false,AdjacentLayer(index,-1)>=0);
            Btn("storeItem","收起",434,572,66,33,true);
        }
    }
    int AdjacentLayer(int index,int step){
        var items=g.Ornaments;
        if(index<0 || items[index].Stored)return -1;
        for(int i=index+step;i>=0 && i<items.Count;i+=step)
            if(!items[i].Stored && items[i].Foreground==items[index].Foreground && Overlap(items[index],items[i]))return i;
        return -1;
    }
    // The purchase button is replaced by layer and storage controls after placement.
    string lastStudioPress;
    bool IgnoreStudioPress(string id,int clicks){
        if(clicks>1 && (id=="storeItem" || ((id=="lowerItem" || id=="raiseItem") && lastStudioPress=="placeItem")))return true;
        lastStudioPress=id;
        return false;
    }
    bool OnSelection(Point pt){
        return focusItem.Floor?SolidPixel(focusItem,pt):InFrame(focusItem,pt,0,ContentScale);
    }
    bool InSelection(Point pt){
        if(trial!=null || focusItem==null || focusItem.Floor)return false;
        return InFrame(focusItem,pt,6,ContentScale);
    }
    bool StartItemDrag(string id,Point pt){
        grabStart=pt;dragStarted=repeatPick=false;
        if(IsHandle(id) && Picked!=null){
            dragCorner=Picked.Floor?0:NearestCorner(pt);
            gripOrigin=Pivot(Picked,ContentScale);
            gripScale=Picked.Scale;gripAngle=Picked.Angle;
            lastPickSpot=null;
        }else if(id=="waterArea"){
            repeatPick=trial==null && focusItem!=null && lastPickSpot.HasValue &&
                (pt-lastPickSpot.Value).Length<=4 && OnSelection(pt);
            bool keep=repeatPick || InSelection(pt);
            var o=keep?focusItem:ItemAt(pt);
            if(o==null){ClearSelection();return false;}
            if(trial==null){focusItem=o;cycleGrab=false;shelf=o.Kind/DecorItem.PerGroup;}
            grabOffset=keep || o.Floor || InFrame(o,pt,0,ContentScale)?new Point(o.X,o.Y)-pt:new Vector();
        }else if(id.StartsWith("sample")){
            TryItem(int.Parse(id.Substring(6)));
            grabOffset=new Vector();
        }else return false;
        movingItem=true;InvalidateVisual();return true;
    }
    void MoveItem(Point pt){
        if(Picked==null)return;
        if(!dragStarted && !downKey.StartsWith("sample") && (pt-grabStart).Length<=3)return;
        if(IsHandle(downKey)){dragStarted=true;AdjustGrip(pt);return;}
        dragStarted=true;
        if(downKey.StartsWith("sample") && (pt.Y>359 || pt.Y<25))return;
        Point dest=pt+grabOffset;
        if(Picked.Floor){
            double baseY=g.Tank==2?333:361;
            double height=(baseY-dest.Y)*(downKey.StartsWith("sample")?1:2)/ContentScale;
            Picked.Size=Clamp(Math.Round((height/95-1)*100)/20,Ornament.MinSize,Ornament.MaxSize);
        }
        Picked.Move(dest.X,dest.Y,g.Tank,ContentScale);
        Cursor=Cursors.SizeAll;
    }
    void EndItemDrag(Point pt){
        MoveItem(pt);movingItem=false;
        if(focusItem==null || IsHandle(downKey)){
            if(focusItem!=null && dragStarted)Save();
            RefreshShelf();return;
        }
        if(dragStarted){lastPickSpot=null;Save();return;}
        // Wait for release so dragging a covered selection never cycles it first.
        var clicked=ItemAt(grabStart,repeatPick?focusItem:null);
        if(clicked!=null)focusItem=clicked;
        shelf=focusItem.Kind/DecorItem.PerGroup;
        lastPickSpot=grabStart;
        RefreshShelf();
    }
    bool StudioKey(Key key){
        if(key==Key.Tab){EditorAction("cycleItem");return true;}
        if(Picked==null)return false;
        int x=key==Key.Left?-1:key==Key.Right?1:0,y=key==Key.Up?-1:key==Key.Down?1:0;
        if(x==0 && y==0)return false;
        if(Picked.Floor){if(y!=0)EditorAction(y<0?"bigger":"smaller");return true;}
        double step=(Keyboard.Modifiers & ModifierKeys.Shift)!=0?5:1;
        Picked.Move(Picked.X+x*step,Picked.Y+y*step,g.Tank,ContentScale);
        if(trial==null)SaveSoon();
        return true;
    }
    void RefreshShelf(){
        hit.Clear();InvalidateVisual();
        if(shelfView!=null)shelfView.InvalidateVisual();
    }
    bool EditorAction(string id){
        if(id=="studio"){Open(Studio);return true;}
        if(panel!=Studio)return false;
        lastPickSpot=null;
        if(id=="themeShelf" || id=="basicShelf"){
            shelf=id=="themeShelf"?5+(g.Habitat==Garden.Sand?0:g.Habitat):0;
            ClearSelection();lightOffer=-1;RefreshShelf();return true;
        }
        if(!id.StartsWith("group") && !id.StartsWith("sample") && !id.StartsWith("light")){
            switch(id){
                case "cycleItem":case "finishDecor":case "cancelItem":case "placeItem":
                case "smaller":case "bigger":case "mirror":case "storeItem":
                case "foreground":case "background":case "lowerItem":case "raiseItem":break;
                default:return false;
            }
        }
        toastEnd=0;
        if(id=="finishDecor"){
            if(trial!=null){Say("请先确认摆放，或取消试摆");return true;}
            ClosePanel();return true;
        }
        if(id=="cycleItem" && trial==null){
            var visible=g.Ornaments.Where(o=>!o.Stored).ToList();
            if(visible.Count>0){
                focusItem=visible[(visible.IndexOf(focusItem)+1)%visible.Count];cycleGrab=true;
                shelf=focusItem.Kind/DecorItem.PerGroup;
            }
        }
        else if(id.StartsWith("group")){shelf=int.Parse(id.Substring(5));ClearSelection();lightOffer=-1;}
        else if(id.StartsWith("light")){
            if(id=="lightBuy"){
                if(lightOffer>=0 && lightOffer<Garden.LightCount){
                    int k=lightOffer;
                    if(g.EquipLight(k,true)){
                        lightOffer=-1;lastPickSpot=null;Say(lightNames[k]+" 已点亮",1.8);Save();
                    }
                }
            }else if(id=="lightCancel")lightOffer=-1;
            else{
                int light;
                if(int.TryParse(id.Substring(5),out light) && light>=0 && light<Garden.LightCount){
                    lightOffer=g.Light==light?-1:light;
                }
            }
            ClearSelection();
        }
        else if(id.StartsWith("sample"))TryItem(int.Parse(id.Substring(6)));
        else if(id=="cancelItem")ClearSelection();
        else if(Picked!=null){
            var o=Picked;
            if(id=="smaller" || id=="bigger"){
                double baseY=ItemBox(o,ContentScale).Bottom;
                o.Size=Clamp(o.Size+(id=="smaller"?-1:1),Ornament.MinSize,Ornament.MaxSize);
                o.Move(o.X,baseY-ItemBox(o,ContentScale).Height*.5,g.Tank,ContentScale);
            }
            if(id=="mirror")o.Flipped=!o.Flipped;
            if(id=="foreground" || id=="background")o.Foreground=id=="foreground";
            if(trial!=null){
                if(id=="placeItem" && g.PlaceDecor(trial)){
                    focusItem=trial;trial=null;Burst(o.X,o.Y,2,6);Save();
                }
            }else{
                if(id=="raiseItem" || id=="lowerItem"){
                    int index=g.Ornaments.IndexOf(o);
                    int next=AdjacentLayer(index,id=="raiseItem"?1:-1);
                    if(next<0)return true;
                    // Move only the selection. Skipped items keep their order relative to the target.
                    g.Ornaments.RemoveAt(index);
                    g.Ornaments.Insert(next,o);
                }
                if(id=="storeItem"){o.Stored=true;ClearSelection();}
                if(id=="smaller" || id=="bigger")SaveSoon();
                else Save();
            }
        }
        if(id!="smaller" && id!="bigger")RefreshShelf();
        return true;
    }
}
