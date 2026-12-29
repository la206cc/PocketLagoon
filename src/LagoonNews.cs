using System;

public partial class Pool {
    const int NewsPage=24;
    int newsPage;

    void NewsView(){
        if(g.HasNews)Txt("点击标为已读",278,61,12,sub,false,1,92);
        Btn("newsRead","全部已读",289,45,115,32,true,g.HasNews);
        if(g.News.Count==0){
            Heart(260,162,17);
            Txt("还没有新动态",260,202,18,ink);
            Txt("宝宝出生、小鱼出海时，会在这里留一条消息。",260,235,14,sub,false);
            Btn("list","返回鱼册",168,302,184,37,true);
            return;
        }
        int pages=(g.News.Count+3)/4;
        newsPage=Math.Min(newsPage,pages-1);
        for(int row=0;row<4;row++){
            int index=newsPage*4+row;
            if(index>=g.News.Count)break;
            var n=g.News[index];
            double y=121+row*53;
            string id="newsRow"+row;
            if(!n.Read)Target(id,64,y-23,392,48);
            R(64,y-23,392,48,13,!n.Read && hover==id?"#C9F4EA":n.Departure?"#FFF3DE":"#E2F8F4");
            DrawFish(n.Kind,106,y,.40,1,1,0,false,false);
            if(!n.Read)Badge(74,y-13);
            string label=n.Automatic?"自动出海":n.Departure?"送行出海":"宝宝出生";
            if(!n.Departure && n.ParentA!=null && n.ParentB!=null)label=n.ParentA+"和"+n.ParentB+"的宝宝";
            Txt(label+" · "+n.Name,145,y-9,14,ink,true,-1,217);
            Txt((Garden.IsRare(n.Kind)?"稀有 · ":"")+Garden.Styles[n.Kind]+(n.Generation>0?" · 第 "+n.Generation+" 代":"")+"  ·  "+(n.Reward>0?"珍珠 +"+n.Reward:"珍珠已满"),145,y+10,12,sub,false,-1,235);
            int minutes=(int)Math.Floor(Math.Max(0,g.Clock-n.At)/60);
            string ago=minutes==0?"刚刚":minutes<60?minutes+" 分钟前":minutes<1440?minutes/60+" 小时前":minutes/1440+" 天前";
            Txt(ago,442,y,12,sub,false,1,80);
        }
        Btn("newsNewer","上一页",73,316,102,33,false,newsPage>0);
        Txt((newsPage+1)+" / "+pages,260,332,14,sub);
        Btn("newsOlder","下一页",345,316,102,33,false,newsPage+1<pages);
        int first=g.News.FindIndex(n=>!n.Read);
        if(first>=0 && first/4<newsPage)Badge(168,321);
        if(g.News.FindLastIndex(n=>!n.Read)/4>newsPage)Badge(440,321);
    }
}
