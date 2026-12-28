using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Reflection;

public partial class Pool {
    static readonly string[] tanks={original,
        "M40,25 Q260,2 480,25 C461,52 511,79 511,179 C511,306 444,359 336,359 L184,359 C76,359 9,306 9,179 C9,79 59,52 40,25 Z",
        "M24,24 L496,24 Q504,24 504,32 L504,342 Q504,352 494,352 L26,352 Q16,352 16,342 L16,32 Q16,24 24,24 Z",
        "M46,19 L474,19 505,52 505,300 449,353 71,353 15,300 15,52 Z"};
    static readonly string[] frames={"水晶缸","樱桃圆缸","原木方缸","鎏金切面"};
    static readonly string[] scenes={"贝壳湾","落樱里","星光洞","莲叶池","沉船港","清水湾"};
    int lookIndex=-1;
    bool lookSea;
    // Preview only the rendered scene. Autosave and breeding use the confirmed environment.
    int DisplayTank {get{return panel==8 && !lookSea && lookIndex>=0?lookIndex:g.Tank;}}
    int DisplayHabitat {get{return panel==8 && lookSea && lookIndex>=0?lookIndex:g.Habitat;}}
    int DisplayLight {get{return panel==Studio && lightOffer>=0?lightOffer:g.Light;}}
    string tank{get{return tanks[DisplayTank];}}
    // All four outlines are symmetric. Cache each scanline as it is used.
    static readonly double[,] wallInset=new double[4,366];
    internal static double GlassInset(int frame,double y){
        int row=(int)Math.Round(y);
        if(wallInset[frame,row]==0){
            var outline=Geo(tanks[frame]);
            int lo=0,hi=260;
            while(lo+1<hi){
                int mid=(lo+hi)/2;
                if(outline.FillContains(new Point(mid,row)))hi=mid;else lo=mid;
            }
            wallInset[frame,row]=hi;
        }
        return wallInset[frame,row];
    }
    void Rim(){
        if(DisplayTank==1){
            G(tank,null,"#FFC1CE",5);
            G("M31,97 Q-1,221 54,294 M489,97 Q521,221 466,294",null,"#8DFFFFFF",5);
            for(int i=0;i<2;i++){
                T(i==0?49:471,28);
                for(int j=0;j<5;j++){A(72*j);E(0,-8,6,8,"#FFF3FA/#FF759A",white,1);Pop();}
                E(0,0,5,5,"#FFE781",white,1);Pop();
            }
        }else if(DisplayTank==2){
            for(int i=0;i<2;i++){
                T(0,i==0?16:331);R(9,0,502,26,9,"#FFE6B1/#CF8243","#985B38",2.2);
                L(17,5,502,5,"#FEEAC3",2);L(16,22,504,22,"#A7613F",1.4);
                for(int j=0;j<6;j++){T(j*82+18,7);G("M1,8 Q18,1 36,6 T74,3",null,"#76BA6E33",1.6);Pop();}
                Pop();
            }
            for(int i=0;i<2;i++){T(i==0?28:492,28);E(0,0,5,5,"#B17B3C/#FFDC94","#9D5E37",1);L(-2,-1,2,1,"#975835",1.5);Pop();}
        }else if(DisplayTank==3){
            G(tank,null,"#324668",10);G(tank,null,"#FFDA8D",4);
            G("M16,54 L48,32 H472 L504,54 M16,297 L81,339 H439 L504,297",null,"#FFD994",3);
            R(47,12,426,20,6,"#4B608A/#20304C","#FBD18A",2);
            for(int i=0;i<3;i++){T(54+i*206,23);A(45);R(-9,-9,18,18,2,"#A1F6FF/#42ABD4","#FFD492",3);Pop(2);}
        }
    }
    void GameIcon(double x,double y,double size){
        T(x,y);S(size,size);
        G("M-14,-6 Q-11,-14 -4,-10 L4,-10 Q11,-14 14,-6 L17,6 Q16,15 9,10 L5,6 H-5 L-9,10 Q-16,15 -17,6 Z","#BDACFF/#8C67DD","#7153B5",1.6);
        L(-11,-2,-3,-2,white,2.7);L(-7,-6,-7,2,white,2.7);
        E(6,0,2.3,2.3,"#FFF383");E(11,-4,2.3,2.3,"#FFAAB3");Pop(2);
    }
    void DecorPanel(){
        Pearl(325,62,9);Txt(g.Pearls.ToString(),367,62,15,ink);
        Txt("点击预览 · 确认后生效",446,105,12,sub,false,1);
        Txt("水下背景",72,105,15,sub,true,-1);
        for(int i=0;i<scenes.Length;i++){
            int x=71+i*64;string id="sea"+i;bool on=g.Habitat==i,ok=g.OwnLook(true,i);
            Target(id,x,122,58,87);var box=new Rect(x,122,58,54);
            d.PushClip(new RectangleGeometry(box,11,11));d.DrawImage(WaterScene(i),box);Pop();
            R(x,122,58,54,11,null,on?mint:lookSea && lookIndex==i?coral:hover==id?"#7CDBD3":white,2.4);
            Txt(scenes[i],x+29,190,14,on?mint:ink);
            if(!ok){R(x+6,152,46,20,10,"#D4254963");Pearl(x+18,162,6);Txt(Garden.SeaPrices[i].ToString(),x+38,162,13,white);}
        }
        Txt("鱼缸款式",72,220,15,sub,true,-1);
        for(int i=0;i<4;i++){
            int x=72+i*96;string id="tank"+i;bool on=g.Tank==i,ok=g.OwnLook(false,i);
            Target(id,x,237,86,74);
            R(x,237,86,74,12,on?"#D9F7ED":hover==id?"#E0F7F4":"#ECF3F7",on?mint:!lookSea && lookIndex==i?coral:white,1.8);
            T(x+11,240);S(.123,.123);
            G(tanks[i],"#F7FCFE/#5FD6DB",new[]{"#7FCDD2","#FFABC2","#CA8845","#334E70"}[i],22);Pop(2);
            if(!ok){R(x+43,241,40,19,9,"#DB254963");Pearl(x+53,250,6);Txt(Garden.FramePrices[i].ToString(),x+71,250,12,white);}
            Txt(frames[i],x+43,296,14,on?mint:ink);
        }
        if(lookIndex<0){
            bool max=g.Level>=Garden.Prices.Length;
            Btn("openUpgrade",max?"已是最大鱼缸":"搬家扩容",72,321,146,32,g.CanUpgrade,!max);
            Btn("studio",path.Contains(Studio)?"返回装饰":"摆放装饰",321,321,124,32,true);
        }else{
            bool owned=g.OwnLook(lookSea,lookIndex);
            int cost=owned?0:(lookSea?Garden.SeaPrices:Garden.FramePrices)[lookIndex];
            Txt("预览 · "+(lookSea?scenes:frames)[lookIndex]+(owned?"":" · "+cost+" 珍珠"),73,338,13,ink,true,-1,154);
            Btn("cancelLook","取消",230,321,72,32);
            Btn("buyLook",owned?"应用":g.Pearls>=cost?"购买并使用":"还差 "+(cost-g.Pearls)+" 珍珠",309,321,139,32,true,g.Pearls>=cost);
        }
    }
    bool hiddenPage;
    int previewKind;
    static readonly string[] rareHints={"一对长耳朵","六瓣小花鳃","顶着一颗星","叶脉般的鳍","金色小皇冠","会发光的翼"};
    int recentRares;
    void ViewRares(){
        recentRares=g.NewRares;
        g.NewRares=0;
    }
    void HiddenAlbum(bool change){
        for(int i=0;i<Garden.Favorite.Length;i++){
            int k=Garden.Common+i;
            bool known=g.Available(k);
            int x=68+i%3*131,y=96+i/3*98;
            string id="look"+k;
            Target(id,x,y,122,91);
            bool wearing=change && selected.Look==k;
            R(x,y,122,91,16,hover==id?"#D6F8EE":known?"#FFF0CC/#FFF9EE":"#E5E8FB/#F1F4FC",wearing?mint:known?"#F2C375":white,wearing?2.5:1.3);
            if(known){
                if((recentRares&(1<<k))!=0){
                    R(x+6,y+6,28,18,9,"#FF8469");Txt("新",x+20,y+15,11,white);
                }else Spark(x+16,y+16,7,"#E7A432");
                Spark(x+104,y+43,4,"#FFBC56");
                DrawFish(k,x+67,y+37,.64,1,1,0,false,false);
                Txt(Garden.Styles[k],x+61,y+76,14,ink);
            }else{
                E(x+61,y+27,15,15,"#C5CCED/#ADB8E4",white,1.3);
                Txt("?",x+61,y+27,19,white);
                Spark(x+43,y+13,5,white);Spark(x+81,y+35,5,white);
                Txt(rareHints[i],x+61,y+55,13,"#535D8F");
                Txt(scenes[Garden.Favorite[i]]+" 更常见",x+61,y+76,12,sub,false);
            }
        }
        Txt(change?"点亮后可换装":"仅跨种繁育有机会获得",69,311,14,ink,true,-1);
        Txt("已遇见 "+g.RareCount+" / "+Garden.Favorite.Length+"    ·    优先发现新伙伴",69,335,13,sub,false,-1);
        Btn(change?"original":"list",change?"换回原样":"返回鱼册",328,306,119,38,true);
    }
    void Album(){
        bool change=selected!=null;
        Btn("toggleRare",hiddenPage?"常规款":"隐藏款 "+g.RareCount+"/6",202,45,115,32,!hiddenPage);
        if(!hiddenPage && g.NewRares!=0)Badge(310,50);
        Txt(g.Stars+" 星",405,61,14,coral,true,1);
        if(hiddenPage){HiddenAlbum(change);return;}
        int n=0;
        for(int i=0;i<18;i++){
            int k=(i+10)%18;
            bool ok=g.Available(k);if(ok)n++;
            int x=95+i%6*66,y=118+i/6*68;
            string id="look"+k;
            Target(id,x-30,y-24,60,66);
            R(x-29,y-23,58,62,13,hover==id?"#D4F7F2":ok?"#E4F6F4":"#EEF1F6",change&&selected.Look==k?mint:white,1.5);
            if(!ok)Op(.46);
            DrawFish(k,x+5,y,.37,1,t*4,0,false,false);
            if(!ok)Pop();
            Txt(ok?Garden.Styles[k]:Garden.Need[k]+" 星",x,y+27,12,ok?ink:sub);
        }
        Txt(change?"点选换装，保留名字和成长":n+" / 18  ·  出生或累积星星解锁",68,328,14,sub,false,-1);
        Btn(change?"original":"list",change?"换回原样":"返回鱼册",330,310,118,36,true);

    }
    bool ExtraAction(string k){
        if(k=="memory"){
            ResetMemory();
            if(g.HasMail){memoryTab=1;memoryMailPage=g.FirstUnreadLetter/4;}
            Open(MemoryPage);return true;
        }
        if(k=="decor"){Open(8);return true;}
        if(DecorFavoritesAction(k))return true;
        if(k=="sense"){g.IgnorePointer=!g.IgnorePointer;return true;}
        if(k=="toggleRare"){
            hiddenPage=!hiddenPage;
            if(hiddenPage)ViewRares();
            toastEnd=0;hit.Clear();InvalidateVisual();return true;
        }
        if(k=="dress"){hiddenPage=selected.Look>=Garden.Common;if(hiddenPage)ViewRares();Open(6);return true;}
        if(k=="original"){selected.Costume=-1;Detail(selected);return true;}
        if(k=="games"){g.Day();Open(9);return true;}
        if(k=="again"){StartGame(game);return true;}
        if(k.StartsWith("play")){StartGame(int.Parse(k.Substring(4)));return true;}
        if(k.StartsWith("look")){
            int j=int.Parse(k.Substring(4));
            if(j>=Garden.Common && !g.Available(j))
                Say("试试「"+scenes[Garden.Favorite[j-Garden.Common]]+"」 · 跨种繁育更容易遇见",3);
            else if(!g.Available(j))Say(Garden.Styles[j]+" · 再积累 "+(Garden.Need[j]-g.Stars)+" 星或等宝宝出生");
            else if(selected==null){previewKind=j;orbit=.83;tilt=.075;spin=true;Open(13);}
            else{selected.Costume=j;Detail(selected);}
            return true;
        }
        return false;
    }
    bool LookAction(string k){
        if(panel!=8)return false;
        if(k=="cancelLook" || k=="buyLook"){
            if(k=="buyLook" && lookIndex>=0){
                if(!g.EquipLook(lookSea,lookIndex,true))return true;
                Save();
            }
            lookIndex=-1;RefreshShelf();return true;
        }
        if(k.StartsWith("sea")||k.StartsWith("tank")){
            bool sea=k.StartsWith("sea");int i;
            if(!int.TryParse(k.Substring(sea?3:4),out i) || i<0 || i>=(sea?scenes:frames).Length)return true;
            lookSea=sea;lookIndex=i==(sea?g.Habitat:g.Tank)?-1:i;
            toastEnd=0;RefreshShelf();return true;
        }
        return false;
    }
}
