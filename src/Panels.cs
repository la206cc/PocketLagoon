using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

public partial class Pool {
    void Btn(string id,string text,double x,double y,double w,double h,bool main=false,bool enabled=true){
        string color=main?(hover==id?"#129F95":"#26BDAA/#16A696"):(hover==id?"#CAF1EC":panel==Studio?white:"#E6F6F4");
        if(!enabled)color="#EBF0F0";
        if(main && enabled)R(x,y+3,w,h,h/2,"#168B84");
        R(x,y,w,h,h/2,color);
        Txt(text,x+w/2,y+h/2,15,!enabled?"#7C9498":main?white:mint);
        if(enabled)Target(id,x,y,w,h);
    }
    void Bar(double x,double y,double w,double ratio){
        R(x,y,w,9,4.5,"#D8EDED");
        if(ratio>0)R(x,y,Math.Max(9,ratio*w),9,4.5,"#71DDD2/#29BDA6");
    }
    void PanelView(){
        R(43,35,434,337,26,"#37295864");
        R(43,31,434,337,26,"#FFFFFF/#F1FBF9",white,2);
        R(46,34,428,53,23,"#DBF7F3/#F5FCFA");
        L(70,87,450,87,"#D8EFED",1);
        Target("",43,31,434,337);
        if(path.Count>0)Small("back",73,61);
        string[] titles={"","小缸日常","鱼册","换个大鱼缸","小鱼档案","海洋旅行",selected==null?"小鱼图鉴":"自由换装","海洋来信","我的水世界","泡泡乐园",games[game],"本局成绩","桌面模式","","","存档与设置","存档管理","操作确认","","","","装饰收藏夹","回忆"};
        double tx=path.Count==0?72:100;
        double end=panel==2?193:panel==13?306:panel==9?262:panel==3?275:panel==1?258:343;
        string title=panel==FamilyPage?"出生记录":panel==NewsPage?"鱼缸动态":panel==BreedingPage?"小鱼繁育":panel==ToyPage?"水面玩具":panel==ReefPage || panel==FishShop?"水族小铺":titles[panel];
        if(panel==13)title=(viewingAnimal>=0?reefNames[viewingAnimal]:selected==null?Garden.Styles[previewKind]:selected.Name)+" · 3D 近看";
        Txt(title,tx,62,20,ink,true,-1,end-tx);
        if(panel==ReefPage || panel==FishShop)ReefPanel();
        if(panel==ToyPage)ToyShelfView();
        if(panel==13)InspectFish();
        Small("dismiss",445,61);
        if(panel==8)DecorPanel();
        if(panel==9)GamesPanel();
        if(panel==12)DesktopPanel();
        if(panel==SettingsPage)SettingsView();
        if(panel==SlotsPage)SlotsView();
        if(panel==DecorFavoritesPage)DecorFavoritesView();
        if(panel==MemoryPage)MemoryView();
        if(panel==BreedingPage)BreedingView();
        if(panel==NewsPage)NewsView();
        if(panel==FamilyPage)FamilyView();
        if(panel==ConfirmPage)ConfirmView();
        if(panel==1){
            Btn("sense",g.IgnorePointer?"开启靠近互动":"关闭靠近互动",263,45,142,33);
            Txt("Lv."+(g.Level+1)+"   "+Garden.Homes[g.Level],74,110,17,ink,true,-1);
            Txt(g.Fish.Count+" / "+g.Capacity+" 条",441,110,16,mint,true,1);
            Pet first,second;
            g.Candidates(out first,out second);
            Bar(74,131,367,g.Full?1:BreedingProgress(second));
            Txt(g.Next(),257,162,15,mint,true,0,389);
            Txt("单击摸鱼，双击看档案。悬停玩具或按空格喂食。",74,199,15,sub,false,-1);
            Txt("成鱼会帮忙捡珍珠泡泡，每次 +1。",74,225,15,sub,false,-1);
            Txt("每 5 分钟 +1 珍珠，离线最多结算 8 小时。",74,251,15,sub,false,-1);
            Txt("拖动水面移动鱼缸，按 M 切换迷你模式。",74,277,15,sub,false,-1);
            Btn("settings","存档与设置",74,306,367,39,true);
        }
        if(panel==2){
            Btn("news","动态",151,45,53,32,g.HasNews);
            if(g.HasNews)Badge(198,50);
            if(g.Mail.Count>0){
                Btn("mail","来信",208,45,53,32);
                if(g.HasMail)Badge(255,50);
            }
            Btn("shop","水族小铺",265,45,78,32,true);
            Btn("album","图鉴",347,45,74,32,g.NewRares!=0);
            if(g.NewRares!=0)Badge(414,50);
            for(int i=0;i<4;i++){
                int idx=page*4+i;if(idx>=g.Fish.Count)break;
                var f=g.Fish[idx];string k="row"+i;double y=116+54*i;
                Target(k,65,y-23,390,48);
                R(65,y-23,390,48,16,k==hover?"#D8F6F0":"#EBF8F7");
                DrawFish(f.Look,104,y,.43,1,t*4,0,false,false);
                if(Garden.IsRare(f.Kind))Spark(78,y-11,6,"#F3A12E");
                Txt(f.Name,139,y-9,15,ink,true,-1,104);
                Txt(Garden.Styles[f.Kind]+" · "+g.MoodName(f),139,y+10,11.5,g.MoodOf(f)>=Feeling.Low?coral:mint,false,-1,115);
                Txt(f.Generation==1?"初代":"第 "+f.Generation+" 代",256,y-9,13,mint,true,-1,64);
                Txt(f.Adult?"成鱼":(int)(f.Growth*100)+"%",332,y-9,12,sub,false,-1);
                Bar(372,y-13,48,f.Growth);
                Txt(f.Generation==1?"水族小铺":f.Origin==null?"双亲未记录":f.Origin.PairText,256,y+10,12,sub,false,-1,168);Txt("›",436,y-2,22,mint);
            }
            if(g.Fish.Count<2){
                if(g.Fish.Count==0)Txt("还没有小鱼",260,154,19,ink);
                Pearl(216,196,10);Txt(g.Pearls+" 颗珍珠",271,196,16,mint);
                if(SingleStockKind>=0)Btn("match","挑选繁育伙伴",167,225,186,39,true);
                else Btn("shop",g.Fish.Count==0?"挑选第一条鱼":"再挑一条鱼",172,225,176,39,true);
            }else if(g.Fish.Count<4){
                bool pair=g.Fish.Count==2;
                Txt(pair?"两条成鱼留一个空位，就能迎来稀有小鱼":"点小鱼卡片，可以近看、改名和换装",260,g.Fish.Count==3?278:250,14,pair?mint:sub,false);
            }
            if(g.Fish.Count>4){
                Btn("prev","上一页",74,312,90,34,false,page>0);Btn("next","下一页",353,312,90,34,false,(page+1)*4<g.Fish.Count);
                Txt((page+1)+" / "+((g.Fish.Count+3)/4),202,329,14);
                Btn("breeding","繁育进度",241,312,103,34,true);
            }else{
                Btn("breeding","繁育进度",66,312,102,34,true);
                Txt(g.Next(),180,329,13,mint,true,-1,273);
            }
        }
        if(panel==3){
            Btn("decor","款式与造景",278,45,128,32,true);
            bool max=g.Level>=Garden.Prices.Length;
            int to=Math.Min(g.Level+1,Garden.Caps.Length-1);
            R(71,98,378,105,20,"#DFF9F4/#EBF7FC");
            Icon(3,128,151,2.2);
            Txt(Garden.Homes[to],191,121,20,ink,true,-1);
            Txt(max?"已是最大的鱼缸":"容量   "+g.Capacity+" 条   →   "+Garden.Caps[to]+" 条",191,151,16,mint,true,-1);
            Txt(max?"已达到最大尺寸":"鱼缸宽度   "+TankWidth(g.Level,false)+"  →  "+TankWidth(to,false),191,180,14,sub,false,-1);
            Pearl(96,230,10);Txt("已有 "+g.Pearls+" 颗珍珠",116,230,15,ink,true,-1);
            if(!max)Txt("需要 "+Garden.Prices[g.Level]+" 颗",429,230,15,coral,true,1);
            string hint=max?"已达到最大尺寸 · 满缸时可以从鱼册送成鱼旅行":
                !g.Full?"住满 "+g.Capacity+" 条小鱼就能搬家，投喂可加速成长":
                g.Pearls<Garden.Prices[g.Level]?"小家住满啦 · 再攒 "+(Garden.Prices[g.Level]-g.Pearls)+" 颗珍珠就能搬家":
                "小家住满啦 · 现在可以搬家扩容";
            Txt(hint,260,268,14,sub,false,0,390);
            Btn(max?"b2":"upgrade",max?"去鱼册看看":g.CanUpgrade?"搬进新家":!g.Full?"等小鱼住满":"继续收集珍珠",111,302,298,43,true,max||g.CanUpgrade);
        }
        if(panel==4){
            var f=selected;
            E(132,153,60,58,"#D9F6FA/#BAEEE7");
            DrawFish(f.Look,139,144,.87,1,t*4,0,false,false);
            Btn("inspect","3D 近看",86,182,92,30,true);
            Target("inspect",72,95,120,118);
            Btn("dress","换装",300,45,104,32);
            R(209,106,160,44,12,"#F0FBFB","#99DAD3",1);
            if(testMode)Txt(f.Name,222,128,17,ink,true,-1);
            Btn("rename","保存",377,107,70,41);
            Txt((Garden.IsRare(f.Kind)?"稀有 · ":"")+Garden.Styles[f.Kind]+(f.Generation==1?" · 初代":" · 第 "+f.Generation+" 代"),211,174,16,Garden.IsRare(f.Kind)?"#AA6219":ink,true,-1,235);
            Txt(tempers[Temper(f)]+" · 亲密 "+(int)f.Love+" · "+g.MoodName(f),211,201,14,g.MoodOf(f)>=Feeling.Low?coral:mint,true,-1,234);
            double stay=Math.Max(Garden.ResidenceLimit-f.AdultSeconds,g.NextDeparture-g.Clock);
            string age=!f.Adult?"距离长大约 "+Garden.Duration(f.Remaining):
                g.Adults<=2?"保留两条成鱼 · 暂不自动出海":stay<=0?"已到出海时间":"最早 "+Garden.Duration(stay)+" 后自动出海";
            Txt(age,78,239,14,ink,true,-1,306);
            Txt((int)(f.Growth*100)+"%",440,239,16,mint,true,1);
            Bar(78,261,362,f.Growth);
            string outfit=f.Look==f.Kind?"":"穿着 "+Garden.Styles[f.Look]+" · ";
            Txt(outfit+(f.Generation==1?"来自水族小铺":f.Origin==null?"双亲未记录":"双亲 "+f.Origin.PairText),78,284,12.5,sub,false,-1,360);
            if(f.Origin!=null)Btn("family","出生记录",199,45,94,32);
            Btn("send",g.CanSend(f)?"送去旅行":!f.Adult?"长大后可旅行":"需留两条成鱼",76,300,173,43,false,g.CanSend(f));
            Btn(path.Contains(2)?"list":"b2",path.Contains(2)?"返回鱼册":"我的鱼册",268,300,173,43,true);
        }
        if(panel==5){
            DrawFish(selected.Look,266,143,1.12,1,t*4,0,true,false);
            Txt("送「"+selected.Name+"」去大海旅行吗？",260,215,18);
            Txt(selected.Generation>1 && g.Fish.All(other=>other==selected || other.Generation<selected.Generation)?"唯一最高代将永久离开，下一代的代数会降低。":"它将永久离开鱼缸，花色仍会留在图鉴里。",260,249,15,sub,false);
            Txt("腾出 1 个位置，收到 1 颗珍珠，10 分钟后有来信。",260,275,14,mint);
            Btn("cancel","再陪我一会儿",72,307,177,38,true);Btn("confirm","确认送行",270,307,177,38);
        }
        if(panel==6)Album();
        if(panel==7 && g.Mail.Count>0){
            var m=g.Mail[letter];
            bool arrived=m.Due<=g.Clock;
            Txt((letter+1)+" / "+g.Mail.Count,256,61,13,sub,true,1);
            R(70,97,380,190,19,"#E1F8F8/#FFFAE8","#C9EBE9",1.5);
            Txt(arrived?"来自"+memoryPlaces[m.Place]:"旅行途中",93,130,18,mint,true,-1);
            DrawFish(m.Kind,395,132,.58,1,t*4,-5,true,false);
            Txt(arrived?memoryNotes[m.Place]:m.Name+"正游向"+memoryPlaces[m.Place]+"。",93,175,16,ink,false,-1);
            Txt(arrived?memoryEnds[m.Place]:"再过 "+Garden.Duration(m.Due-g.Clock)+" 就能收到来信。",93,205,16,ink,false,-1);
            Txt("—— "+m.Name,421,250,16,coral,true,1);
            Btn("newer","上一封",71,307,96,36,false,letter>0);
            if(g.HasMail)Btn("nextUnread","下一封未读",273,45,106,31,true);
            Btn("older","下一封",353,307,96,36,false,letter<g.Mail.Count-1);
            Btn("list","返回鱼册",193,307,134,36,true);
        }
    }
}
