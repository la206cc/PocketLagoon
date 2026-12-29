using System;
using System.Windows;
using System.Windows.Media;

public partial class Garden {
    // Persistent bits, independent of the fish collection and tank capacity.
    public int Residents,OwnedResidents;
    public static readonly int[] PartnerPrices={4,3,5,8,10,14,6,14};
    public bool OwnPartner(int k){return (OwnedResidents&(1<<k))!=0;}
    public bool BuyPartner(int k){
        if(k<0 || k>=PartnerPrices.Length || OwnPartner(k) || Pearls<PartnerPrices[k])return false;
        Pearls-=PartnerPrices[k];OwnedResidents|=1<<k;Residents|=1<<k;
        return true;
    }
    public bool InReef(int k){return (Residents & (1<<k))!=0;}
}

public partial class Pool {
    const int ReefPage=18;
    static readonly string[] reefNames={"桃心水母","珍珠扇贝","小红蟹","金色海马","小章鱼","绿海龟","清洁虾","海獭"};
    static readonly string[] greetings={"轻轻弹了一下","张开了贝壳","挥了挥钳子","卷起了尾巴","伸出小触手","拍了拍前鳍","下一位","手给我"};
    static readonly double[] speeds={2.45,1.07,2.7,2.13,3.25,2.14,2.6,1.65};
    static readonly double[] facings={.035,.24,-.065,-1.43,-.12,.84,.92,1.06};
    static readonly double[] animalScale={.96,.89,.82,.98,.92,.86,.8,.92};
    static readonly int[] hitWidth={23,22,29,16,23,29,28,33},hitHeight={25,17,17,31,22,18,21,21};
    readonly double[] greetUntil=new double[reefNames.Length];
    int viewingAnimal=-1;
    double Joy(int k){
        double elapsed=1.5-(greetUntil[k]-t);
        if(elapsed>=1.5)return 0;
        return Math.Min(1,elapsed*6)*Math.Min(1,(1.5-elapsed)*2.4);
    }
    double Phase(int k){return t*speeds[k]+k*.46;}
    double shellX=178;
    // Keep the draggable shell in an open spot without moving ornaments.
    // The other companions choose their own places from the live scene.
    void SettleReef(){
        double best=double.MaxValue;
        for(int x=122;x<=218;x+=4){
            double cost=Math.Abs(x-178)*.14;
            foreach(var o in g.Ornaments){
                if(o.Stored || o.Floor || o.Foreground)continue;
                var box=ItemBox(o,g.ContentScale);
                box.Intersect(new Rect(x-22,281,44,35));
                if(!box.IsEmpty)cost+=box.Width*box.Height;
            }
            if(cost<best){best=cost;shellX=x;}
        }
        if(crittersStarted)AdaptCrittersToScene();
    }
    // Live positions come from each animal's current state. Greeting is a
    // short visual lift layered on top, never a change to the resting place.
    Point ReefPosition(int k){
        double lift=Joy(k)*Sin(Math.PI*(greetUntil[k]-t)/1.5);
        switch(k){
            case 0:return new Point(critters[0].X,critters[0].Y-17*lift);
            case 1:return g.ShellX>0?new Point(g.ShellX,g.ShellY):new Point(shellX,299);
            case 2:return new Point(critters[2].X,critters[2].Y);
            case 3:return new Point(critters[3].X,critters[3].Y-14*lift);
            case 4:return new Point(critters[4].X,critters[4].Y-17*lift);
            default:return new Point(critters[k].X,critters[k].Y-9*lift);
        }
    }
    // Positive Z faces the glass. Bottom dwellers stay on the sand, while
    // swimmers drift through the same depth range as the fish (-55 to 46).
    double ReefDepth(int k){
        switch(k){
            case 0:return critters[0].Z;
            case 1:return -18;
            case 2:return critters[2].Z;
            case 3:return critters[3].Z;
            case 4:return critters[4].Z;
            default:return critters[k].Z;
        }
    }
    double ReefScale(int k){return 1+.0026*ReefDepth(k);}
    int ResidentAt(Point p,double nearest){
        int best=-1;
        for(int k=0;k<reefNames.Length;k++){
            if(!g.InReef(k))continue;
            Point c=ReefPosition(k);
            double x=(c.X-p.X)/hitWidth[k],y=(c.Y-p.Y)/hitHeight[k];
            double size=ReefScale(k)*g.ContentScale;
            if(x*x+y*y<=size*size && ReefDepth(k)>nearest){
                best=k;nearest=ReefDepth(k);
            }
        }
        return best;
    }
    void ReefLighting(){
        if(g.InReef(0)){
            Point p=ReefPosition(0);
            E(p.X,p.Y-7,34*g.ContentScale,33*g.ContentScale,"~#64FFF3FF/#00FFA8EB");
        }
        for(int k=1;k<=2;k++)if(g.InReef(k)){
            Point p=ReefPosition(k);
            d.DrawEllipse(waterShadow,null,new Point(p.X,p.Y+11),(k==1?26:31)*g.ContentScale,5*g.ContentScale);
        }
    }
    void DrawReef(){
        for(int k=reefNames.Length-1;k>=0;k--){
            if(!g.InReef(k))continue;
            Point p=ReefPosition(k);
            double joy=Joy(k),a=Phase(k);
            double yaw=facings[k],tilt=0,roll=0;
            if(k==0){
                roll=.11*Sin(t*1.5);
            }else if(k==1){
                tilt=-.39;
            }else if(k==2){
                tilt=-.08-CrabSlopeAt(p.X)*.48+.045*Cos(t*1.7+critters[2].Phase);
                a=t*(critters[2].State==1?5.3:1.7)+critters[2].Phase+joy*2.4;
            }else if(k==3){
                yaw+=.16*Sin(t*.82+critters[3].Phase);
                tilt=critters[3].State==2?.045*Sin(a):.11*Sin(a)-.21*joy;
                if(critters[3].State==2)a=t*.78+critters[3].Phase;
            }else if(k==4){
                yaw=.52*Sin(t*.72);roll=.13*Sin(a);
            }else if(k==6){
                yaw=p.X<260?.92:-.92;tilt=.1*Sin(a);
                if(t<cleanUntil)joy=Math.Max(joy,.92);
            }else if(k==7){
                roll=1+.10*Sin(a);tilt=.06*Cos(a);
            }else{
                yaw=1.08*Math.Tanh(critters[5].Vx*.11);
                tilt=-.15+.065*Cos(t*.52)+Clamp(-critters[5].Vy*.012,-.18,.18);
                roll=.12*Sin(a);
            }
            tankMesh.PickId=(sbyte)(-1-k);
            tankMesh.QueueAnimal(k,p.X,p.Y-SchoolTop,ReefDepth(k),animalScale[k]*ReefScale(k)*g.ContentScale,yaw,tilt,roll,a,joy,k==5?Math.Tanh(yaw*2.7):1);
        }
    }
    void GreetResident(int k){
        Point p=ReefPosition(k);greetUntil[k]=t+1.5;
        Burst(p.X,p.Y-hitHeight[k]*.6,k==1?2:0,5);
        if(k==6)cleanUntil=t+12;
        Say(k>=6?reefNames[k]+" · "+greetings[k]:reefNames[k]+greetings[k],1.7);
    }
    const int FishShop=19;
    static readonly int[] stockOrder={0,1,10,11,2,3,4,5,6,7,8,9,12,13,14,15,16,17};
    double cleanUntil;
    int offer=-1,stockPage,partnerPage;
    bool choosingMate;
    // Compare the original species, including when the resident wears a costume.
    int SingleStockKind {
        get{return g.Fish.Count==1?g.Fish[0].Kind:-1;}
    }
    bool ShopPreview {
        get{return panel==13 && viewingAnimal<0 && selected==null &&
            path.Count>0 && path[path.Count-1]==FishShop && previewKind>=0 && previewKind<Garden.Common;}
    }
    void OfferMatch(){
        int kind=SingleStockKind;
        if(kind<0 || g.Full)return;
        if(panel==0)Open(2);
        if(panel!=BreedingPage)Open(BreedingPage);
        Open(FishShop);
        choosingMate=true;
        offer=kind==0?1:0;
        stockPage=Array.IndexOf(stockOrder,offer)/6;
    }
    FishRenderer reefGallery;
    void ReefPanel(){
        bool fish=panel==FishShop;
        Btn("fishTab","小鱼",192,45,58,31,fish);
        Btn("palTab","伙伴",254,45,58,31,!fish);
        Pearl(335,61,9);Txt(g.Pearls.ToString(),378,61,15,ink,true,0,57);
        if(fish){
            Txt("累计 "+g.Stars+" 星",67,100,13,mint,true,-1,98);
            Txt("乐园每天前 "+Garden.DailyGamePrizes+" 局按得分获星 · 完成今日心愿 +3 星",453,100,12,ink,false,1,286);
        }
        bool spotlight=!fish && partnerPage==1;
        for(int i=0;i<6;i++){
            int x=66+i%3*132,y=fish?113+i/3*104:96+i/3*112;
            int priceY=y+(fish?66:74);
            int k=fish?stockOrder[stockPage*6+i]:partnerPage*6+i;
            if(!fish && k>=reefNames.Length)break;
            bool owned=!fish && g.OwnPartner(k),on=owned && g.InReef(k);
            bool locked=fish && !g.Available(k);
            string id=fish?"peek"+k:"animal"+k;
            if(spotlight){
                x=66+i*198;
                R(x,y,189,216,18,hover==id?"#D6F8F5":on?"#E4F9F7":"#EFF6F8",offer==k?coral:on?"#83DAD0":white,1.6);
                R(x+6,y+6,177,106,14,k==6?"#E3F8F9/#BCE8F4":"#FFF9E6/#E3F6F2");
                Target(id,x,y,189,173);
                Txt(reefNames[k],x+94,y+130,17,ink);
                Txt(k==6?"在珊瑚旁，等小鱼排队":"睡醒了，想牵你的手",x+94,y+155,12,sub,false);
                Btn("join"+k,owned?(on?"休息":"加入"):Garden.PartnerPrices[k]+" 珍珠",x+29,y+174,131,30,!on);
                continue;
            }
            R(x,y,124,priceY-y+31,15,hover==id?"#D6F8F5":on?"#E4F9F7":"#EFF6F8",offer==k?coral:on?"#83DAD0":white,1.6);
            // Keep the price separate from the preview. Locked prices only explain the requirement.
            Target(id,x,y,124,priceY-y-1);
            if(fish){
                if(locked)Op(.45);
                DrawFish(k,x+68,y+26,.46,1,1,0,false,false);
                if(locked)Pop();
                if(SingleStockKind>=0 && !locked){
                    R(x+4,y+4,33,17,8,"#168E83");
                    Txt(SingleStockKind==k?"同种":"跨种",x+20.5,y+12.5,10,white);
                }
            }
            Txt(fish?Garden.Styles[k]:reefNames[k],x+62,priceY-12,14,ink);
            int price=fish?Garden.FishPrices[k]:Garden.PartnerPrices[k];
            string label=owned?(on?"休息":"加入"):locked?Garden.Need[k]+" 星可购":fish && g.Full?"已满缸":price+" 珍珠";
            Btn((fish?"buyFish":"join")+k,label,x+15,priceY,94,25,!on,!locked && (!fish || !g.Full));
            if(locked)Target(id,x+15,priceY,94,25);
        }
        if(!fish){
            if(reefGallery==null)reefGallery=new FishRenderer(392,222,2);
            reefGallery.Clear();
            // Use the tank's parallel renderer, with translucent jellyfish last.
            for(int k=Math.Min(reefNames.Length,partnerPage*6+6)-1;k>=partnerPage*6;k--){
                if(spotlight){
                    reefGallery.QueueAnimal(k,95+k%3*198,61,0,1.42,facings[k],0,k==7?1:0,Phase(k),0);
                    continue;
                }
                double size=k==3?.68:k==2?.85:k==1?.87:.76;
                reefGallery.QueueAnimal(k,62+k%3*132,28+k%6/3*112,0,size,facings[k],k==1?-.39:k==5?-.26:-.06,0,Phase(k),0);
            }
            d.DrawImage(reefGallery.Frame(),new Rect(66,96,392,222));
        }
        if(offer>=0){
            int price=fish?Garden.FishPrices[offer]:Garden.PartnerPrices[offer];
            if(fish && !g.Full){
                bool lastSlot=g.Fish.Count+1==g.Capacity,match=offer==SingleStockKind;
                string detail=lastSlot?"买后满缸，繁育暂停":match?"同种也能生稀有小鱼":
                    SingleStockKind>=0?"可遇跨种限定小鱼":g.Pearls<price?"每 5 分钟攒 1 颗珍珠":"买后剩 "+(g.Pearls-price)+" 颗珍珠";
                Txt(Garden.Styles[offer]+" · "+price+" 珍珠",69,328,13,ink,true,-1,158);
                Txt(detail,69,346,12,lastSlot?coral:SingleStockKind>=0?mint:sub,false,-1,158);
            }else Txt(fish?"已满缸，无法购买":reefNames[offer]+" · "+price+" 珍珠",69,337,14,ink,true,-1);
            Btn("cancelOffer","取消",233,322,70,30);
            Btn("payOffer",fish && g.Full?"已满缸":g.Pearls<price?"还差 "+(price-g.Pearls)+" 珍珠":"购买并入缸",311,322,142,30,true,g.Pearls>=price && (!fish || !g.Full));
        }else if(fish){
            Btn("stockPrev","上一页",67,322,81,30,false,stockPage>0);
            if(g.Fish.Count==0)Txt("点小鱼近看 · 点价格选购",260,337,13,mint);
            else if(SingleStockKind>=0)Txt("初代配对，宝宝都是稀有小鱼",260,337,13,mint);
            else if(g.Fish.Count==2 && !g.Full)
                Btn("breeding","已配对 · 看进度",172,322,176,30,true);
            else Txt(g.Fish.Count+"/"+g.Capacity+" 条   ·   第 "+(stockPage+1)+" 页",260,337,14,sub);
            Btn("stockNext","下一页",372,322,81,30,false,stockPage<2);
        }else{
            Btn("partnerPrev","上一页",67,322,81,30,false,partnerPage>0);
            Txt(spotlight?"点头像看招牌动作":g.InReef(1)?"可在缸内拖动珍珠扇贝":"伙伴不占鱼位，可随时休息",260,337,13,sub,false);
            Btn("partnerNext","下一页",372,322,81,30,false,partnerPage<1);
        }
    }
    bool ReefAction(string id){
        if(id=="match"){OfferMatch();return true;}
        if(id=="pickPreview" && ShopPreview){
            int kind=previewKind;
            if(!g.Full && g.Available(kind)){BackOne();offer=kind;RefreshShelf();}
            return true;
        }
        if(id=="reef" || id=="shop"){stockPage=partnerPage=0;Open(id=="reef"?ReefPage:FishShop);return true;}
        if(panel==0 && id.StartsWith("greet")){
            GreetResident(int.Parse(id.Substring(5)));return true;
        }
        if(panel!=ReefPage && panel!=FishShop)return false;
        bool fish=panel==FishShop;
        if(id=="fishTab" || id=="palTab"){
            panel=id=="fishTab"?FishShop:ReefPage;offer=-1;
        }else if(!fish && (id=="partnerPrev" || id=="partnerNext")){
            partnerPage=id=="partnerNext"?1:0;offer=-1;
        }else if(id=="stockPrev" || id=="stockNext"){
            stockPage=(int)Clamp(stockPage+(id=="stockPrev"?-1:1),0,2);offer=-1;
        }else if(id=="cancelOffer")offer=-1;
        else if(id=="payOffer"){
            int k=offer;
            if(k<0)return true;
            if(fish?g.BuyFish(k):g.BuyPartner(k)){
                offer=-1;Sync();
                if(fish && g.Fish.Count==1 && GuideActive && resumeDock==0){
                    page=0;ClosePanel();Say(Garden.Styles[k]+" 入缸啦 · 它叫"+g.Fish[0].Name,2);
                    return true;
                }
                if(fish && choosingMate && g.Fish.Count==2){
                    Open(BreedingPage);
                    Say("配对成功 · 留一个空位等宝宝",3);
                    Save();return true;
                }
                Save();
                if(fish)page=(g.Fish.Count-1)/4;
                Say((fish?Garden.Styles:reefNames)[k]+" 已入缸",1.6);
            }
        }else if(!fish && id.StartsWith("join")){
            int k=int.Parse(id.Substring(4));
            if(!g.OwnPartner(k))offer=k;
            else{offer=-1;g.Residents^=1<<k;SyncCritter(k);schoolFrame=null;Save();}
        }else if(fish && id.StartsWith("buyFish")){
            int kind=int.Parse(id.Substring(7));
            if(!g.Full && kind>=0 && kind<Garden.Common && g.Available(kind))offer=kind;
        }else if(id.StartsWith("animal") || id.StartsWith("peek")){
            int k=int.Parse(id.Substring(fish?4:6));
            if(fish && !g.Available(k)){
                Say("还差 "+(Garden.Need[k]-g.Stars)+" 星可购 · 初代只能购买，不能繁育获得");
                return true;
            }
            selected=null;orbit=fish?1:facings[k];tilt=fish?0:k==1?-.39:k==5?-.26:0;spin=true;
            if(fish)previewKind=k;else viewingAnimal=k;
            Open(13);return true;
        }else return false;
        hit.Clear();InvalidateVisual();if(shelfView!=null)shelfView.InvalidateVisual();return true;
    }
}
