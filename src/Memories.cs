using System;
using System.Linq;
using System.Windows;

// Relationship milestones belong to the individual fish. Letters represent
// departed fish and must never be assigned to a resident with the same name.
public partial class Pool {
    const int MemoryPage=22;
    int memoryTab,memoryPage,memoryMailPage,memoryLetter=-1;
    Pet memoryFish;
    static readonly string[] memoryPlaces={"晚霞岛","云朵湾","月光礁","风铃岛","薄荷海","星星港"};
    static readonly string[] memoryNotes={"我在海边等到一朵橘色的云。","今天的浪花像一团团奶油。","月亮在水里碎成了好多小银币。","这里的贝壳被风吹得叮当响。","我跟着海龟，游过了绿绿的海草。","我找到一颗特别亮的星星。"};
    static readonly string[] memoryEnds={"跟你给我的第一口鱼粮一样甜。","你忙完了，也去吃点喜欢的东西吧。","给你留了一枚，祝你今晚做个好梦。","听起来，像你轻轻敲鱼缸的声音。","慢慢游，也能看到这么多风景呀。","想我的时候，就抬头看看天空吧。"};

    void ResetMemory(){
        memoryTab=0;memoryPage=0;memoryMailPage=0;memoryLetter=-1;memoryFish=null;
    }
    static void BondInfo(double love,out string stage,out int current,out int next,out double progress){
        int value=(int)Math.Floor(Math.Max(0,love));
        if(value<3){stage="初识";current=value;next=3;progress=value/3.0;}
        else if(value<8){stage="熟悉";current=value-3;next=5;progress=(value-3)/5.0;}
        else if(value<16){stage="亲近";current=value-8;next=8;progress=(value-8)/8.0;}
        else{stage="默契";current=16;next=16;progress=1;}
    }
    static string MemoryTemperLine(int temper){
        switch(temper){
            case 1:return "慢热：多一点耐心，熟悉后会主动靠近。";
            case 2:return "活泼：游得快，爱围着玩具转。";
            case 3:return "黏人：喜欢靠在你的手指边。";
            default:return "好奇：爱凑过来看看你在做什么。";
        }
    }
    Pet EnsureMemoryFish(){
        if(g.Fish.Count==0){memoryFish=null;return null;}
        memoryPage=Math.Max(0,Math.Min(memoryPage,(g.Fish.Count-1)/4));
        if(memoryFish==null || !g.Fish.Contains(memoryFish))memoryFish=g.Fish[memoryPage*4];
        return memoryFish;
    }
    bool ReadVisibleLetter(){
        int index=panel==7?letter:panel==MemoryPage && memoryTab==1?memoryLetter:-1;
        if(index<0 || index>=g.Mail.Count || !g.UnreadLetter(g.Mail[index]))return false;
        g.Mail[index].Read=true;
        return true;
    }
    bool MemoryAction(string id){
        if(panel!=MemoryPage)return false;
        bool redraw=false,saved=false;
        if(id=="memoryTab0" || id=="memoryTab1"){
            int tab=id=="memoryTab0"?0:1;
            if(memoryTab!=tab){
                memoryTab=tab;memoryLetter=-1;redraw=true;
                if(tab==1 && g.HasMail)memoryMailPage=g.FirstUnreadLetter/4;
            }
            else if(tab==1 && memoryLetter>=0){memoryLetter=-1;redraw=true;}
        }else if(id.StartsWith("memoryFish") && id.Length==11 && char.IsDigit(id[10])){
            int slot;
            if(int.TryParse(id.Substring(10),out slot) && slot>=0 && slot<4){
                int index=memoryPage*4+slot;
                if(index<g.Fish.Count){memoryFish=g.Fish[index];redraw=true;}
            }
        }else if(id=="memoryFishPrev" || id=="memoryFishNext"){
            int pages=(g.Fish.Count+3)/4;
            int next=(int)Clamp(memoryPage+(id=="memoryFishPrev"?-1:1),0,Math.Max(0,pages-1));
            if(next!=memoryPage){memoryPage=next;memoryFish=g.Fish[Math.Min(memoryPage*4,g.Fish.Count-1)];redraw=true;}
        }else if(id=="memoryProfile"){
            var f=EnsureMemoryFish();
            if(f!=null)Detail(f);
            return true;
        }else if(id=="memoryShop"){
            stockPage=0;Open(FishShop);return true;
        }else if(id=="memoryBook"){
            page=0;Open(2);return true;
        }else if(id.StartsWith("memoryMail")){
            if(id=="memoryMailUnread" && g.HasMail){
                memoryLetter=g.FirstUnreadLetter;memoryMailPage=memoryLetter/4;
                saved=ReadVisibleLetter();redraw=true;
            }else if(id=="memoryMailBack"){
                if(memoryLetter>=0){memoryLetter=-1;redraw=true;}
            }else if(id=="memoryMailPrev" || id=="memoryMailNext"){
                int pages=(g.Mail.Count+3)/4;
                int next=(int)Clamp(memoryMailPage+(id=="memoryMailPrev"?-1:1),0,Math.Max(0,pages-1));
                if(next!=memoryMailPage){memoryMailPage=next;memoryLetter=-1;redraw=true;}
            }else if(memoryLetter<0 && id.Length==11 && char.IsDigit(id[10])){
                int slot;
                if(int.TryParse(id.Substring(10),out slot) && slot>=0 && slot<4){
                    int index=memoryMailPage*4+slot;
                    if(index<g.Mail.Count){
                        memoryLetter=index;saved=ReadVisibleLetter();
                        redraw=true;
                    }
                }
            }
        }else return false;
        if(!redraw)return false;
        if(saved)Save();
        hit.Clear();InvalidateVisual();
        if(shelfView!=null)shelfView.InvalidateVisual();
        return true;
    }
    void MemoryTick(double x,double y,string label,bool done){
        E(x,y,3.7,3.7,done?"#F2A332":"#FFFFFF",done?"#F2A332":"#B8CFD5",1.1);
        if(done)Spark(x,y,5,"#FFF2C4");
        Txt(label,x+10,y,12,done?ink:sub,false,-1,52);
    }
    void MemoryView(){
        Btn("memoryTab0","关系",244,45,72,31,memoryTab==0);
        Btn("memoryTab1","信笺",322,45,72,31,memoryTab==1);
        if(g.HasMail)Badge(388,49);
        if(memoryTab==0)MemoryRelationView();
        else{
            if(memoryLetter>=0 && memoryLetter<g.Mail.Count)MemoryLetterView();
            else{memoryLetter=-1;MemoryLettersView();}
        }
    }
    void MemoryRelationView(){
        if(g.Fish.Count==0){
            R(106,104,308,202,20,"#F7FDFC/#FFFCF3","#DDEFF0",1.2);
            E(260,142,31,31,"#DDF7F6",white,2.2);
            Icon(1,260,143,1.32);
            Txt("还没有小鱼",260,190,18,ink);
            Txt("先去水族小铺挑一条喜欢的小鱼。",260,214,13,sub,false);
            Txt("等你们熟悉了，这里会写下第一段回忆。",260,235,13,sub,false,0,292);
            Btn("memoryShop","去水族小铺",166,254,188,34,true);
            return;
        }
        int pages=(g.Fish.Count+3)/4;
        memoryPage=(int)Clamp(memoryPage,0,Math.Max(0,pages-1));
        var current=EnsureMemoryFish();
        for(int i=0;i<4;i++){
            int index=memoryPage*4+i;if(index>=g.Fish.Count)break;
            var f=g.Fish[index];string id="memoryFish"+i;bool on=f==current;
            double y=98+i*44;
            R(58,y,140,38,12,on?"#D5F6EF":hover==id?"#E6F8F5":"#F3FAF9",on?mint:white,on?1.6:1.1);
            Target(id,58,y,140,38);
            DrawFish(f.Look,82,y+19,.235,1,t*4,0,false,false);
            Txt(f.Name,99,y+12,13.5,ink,true,-1,92);
            string stage;int cur,next;double prog;BondInfo(f.Love,out stage,out cur,out next,out prog);
            Txt(stage+" · "+(f.Adult?"成鱼":"成长中"),99,y+27,10.5,on?mint:sub,false,-1,92);
        }
        if(pages>1){
            Btn("memoryFishPrev","‹",62,281,32,27,false,memoryPage>0);
            Txt((memoryPage+1)+" / "+pages,114,295,12,sub);
            Btn("memoryFishNext","›",134,281,32,27,false,memoryPage<pages-1);
        }else Txt("点选一条小鱼",128,296,12,sub,false);

        R(206,94,252,154,16,"#F5FDFB/#EDF9F7","#D5EFEA",1.2);
        E(246,143,34,34,"#D6F4F9/#B7EAE8",white,2);
        DrawFish(current.Look,246,143,.52,1,t*4,0,false,false);
        Txt(current.Name,294,114,18,ink,true,-1,142);
        Txt((Garden.IsRare(current.Kind)?"稀有 · ":"")+Garden.Styles[current.Kind]+" · 第 "+current.Generation+" 代",294,136,11.5,sub,false,-1,142);
        string bond;int now,goal;double ratio;BondInfo(current.Love,out bond,out now,out goal,out ratio);
        int love=(int)Math.Floor(Math.Max(0,current.Love));
        R(292,151,116,22,11,"#FFF3DB","#F1DAB0",1);
        Txt(bond+" · 亲密度 "+love,350,162,11.5,"#9B6825",true,0,108);
        Txt("小性子",222,191,11.5,mint,true,-1,70);
        Txt(MemoryTemperLine(Temper(current)),222,208,12.5,ink,true,-1,228);
        Txt("靠近一点",222,230,11.5,sub,false,-1,64);
        Bar(284,225,116,ratio);
        Txt(love<16?"还差 "+(goal-now)+" 点":"MAX",444,230,11.5,mint,true,1);

        R(206,256,252,68,14,"#FFF8EB/#FFFCF5","#EFE0C8",1.2);
        Txt("回忆碎片",222,271,12.5,"#8A6338",true,-1);
        if(current.TearGift)Txt("它送过我一滴眼泪",444,271,11,mint,true,1);
        MemoryTick(226,296,"初见",true);
        MemoryTick(302,296,current.Adult?"长大":"长大中",current.Adult);
        MemoryTick(382,296,current.Children>0?"育儿 "+current.Children:"待育儿",current.Children>0);
        Btn("memoryProfile","看它的档案",206,331,130,28,true);
        Txt("点左侧小鱼切换",458,345,11.5,sub,false,1,128);
    }
    void MemoryLettersView(){
        if(g.Mail.Count==0){
            R(92,104,336,190,20,"#FFF9EE/#FFFDF8","#F0E1C8",1.2);
            R(234,124,52,34,6,"#FFF3DA","#E4B878",1.6);
            G("M235,126 L260,145 L285,126",null,"#E4B878",1.5);
            Heart(260,141,8);
            Txt("还没有收到明信片",260,184,18,ink);
            Txt("送一条成鱼去旅行，约 10 分钟后会寄回一封信。",260,208,13,sub,false,0,310);
            Txt("每一封信都会收进这里。",260,229,13,sub,false);
            Btn("memoryBook","去鱼册送行",166,248,188,34,true);
            return;
        }
        int pages=(g.Mail.Count+3)/4;
        memoryMailPage=(int)Clamp(memoryMailPage,0,Math.Max(0,pages-1));
        for(int i=0;i<4;i++){
            int index=memoryMailPage*4+i;if(index>=g.Mail.Count)break;
            var m=g.Mail[index];bool arrived=m.Due<=g.Clock;
            double x=60+(i%2)*202,y=98+(i/2)*94;string id="memoryMail"+i;
            R(x,y,190,86,14,hover==id?"#FFF4DF":"#FFF9EE/#FFFDF7",hover==id?mint:"#F0E1C8",hover==id?1.6:1.2);
            Target(id,x,y,190,86);
            Txt((arrived?"来自":"去往")+memoryPlaces[m.Place],x+14,y+21,14,ink,true,-1,114);
            E(x+166,y+22,11,11,arrived?"#FFE8DD":"#E7F3F5",arrived?"#E67E68":"#9DBFC6",1.1);
            Txt("邮",x+166,y+22,10.5,arrived?coral:sub);
            Txt(m.Name,x+14,y+42,11.5,sub,false,-1,110);
            Txt(arrived?memoryNotes[m.Place]:"还需 "+Garden.Duration(m.Due-g.Clock),x+14,y+62,11.5,arrived?ink:sub,false,-1,116);
            DrawFish(m.Kind,x+148,y+58,.22,1,t*4,0,false,false);
            if(g.UnreadLetter(m))Badge(x+181,y+9);
        }
        if(pages>1){
            Btn("memoryMailPrev","‹",60,290,32,27,false,memoryMailPage>0);
            Txt((memoryMailPage+1)+" / "+pages,112,304,12,sub);
            Btn("memoryMailNext","›",132,290,32,27,false,memoryMailPage<pages-1);
        }
        if(g.HasMail)Btn("memoryMailUnread","查看新信",309,289,139,31,true);
        Txt("点开明信片读信 · 旅途中的信会显示送达时间",260,337,12,sub,false);
    }
    void MemoryLetterView(){
        var m=g.Mail[memoryLetter];bool arrived=m.Due<=g.Clock;
        R(60,94,400,206,20,"#FFF9EA/#FFFDF7","#EAD8B9",1.5);
        Txt((arrived?"来自":"寄往")+memoryPlaces[m.Place],82,117,18,ink,true,-1,244);
        Txt(arrived?"旅行明信片":"旅行途中",82,139,12.5,mint,false,-1,180);
        E(418,123,14,14,arrived?"#FFE9DF":"#E7F3F5",arrived?"#E27B65":"#9DBFC6",1.3);
        Txt("邮",418,123,13,arrived?coral:sub);
        DrawFish(m.Kind,397,152,.6,1,t*4,0,arrived,false);
        L(82,166,438,166,"#E9DCC6",1);
        Txt(arrived?memoryNotes[m.Place]:m.Name+"正游向"+memoryPlaces[m.Place]+"。",82,186,15,ink,false,-1,354);
        Txt(arrived?memoryEnds[m.Place]:"再过 "+Garden.Duration(m.Due-g.Clock)+" 就能收到来信。",82,209,15,ink,false,-1,354);
        Txt("—— "+m.Name,438,238,15,coral,true,1);
        Txt(arrived?"已收进回忆":"还在路上",82,264,12.5,mint,false,-1,200);
        Btn("memoryMailBack","返回信笺",60,310,130,31,true);
        if(g.HasMail)Btn("memoryMailUnread","下一封未读",306,310,154,31,true);
        else Txt("翻翻其他明信片",458,326,11.5,sub,false,1,128);
    }
}
