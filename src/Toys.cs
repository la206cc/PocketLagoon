using System;
using System.Windows;
using System.Collections.Generic;

public partial class Garden {
    public bool ToyShelf;
    public int OwnedToys;
    public List<int> Floats=new List<int>();
    public static readonly int[] ToyPrices={2,4,6,8,10,12};
    public int ToyLimit {get{return Level==0?1:Level<3?2:3;}}
    public bool OwnToy(int k){return (OwnedToys&(1<<k))!=0;}
    void RestoreToys(){
        // Previously stocked tanks already had a duck feeder.
        if(!ToyShelf && Fish.Count>0){OwnedToys=1;Floats=new List<int>{0};}
        ToyShelf=true;OwnedToys&=(1<<ToyPrices.Length)-1;
        var valid=new List<int>();
        if(Floats!=null)foreach(int k in Floats)
            if(k>=0 && k<ToyPrices.Length && OwnToy(k) && !valid.Contains(k) && valid.Count<ToyLimit)valid.Add(k);
        Floats=valid;
    }
    public bool LaunchToy(int k,bool purchase){
        if(k<0 || k>=ToyPrices.Length || Floats.Contains(k) || Floats.Count>=ToyLimit)return false;
        if(!OwnToy(k)){
            if(!purchase || Pearls<ToyPrices[k])return false;
            Pearls-=ToyPrices[k];OwnedToys|=1<<k;
        }
        Floats.Add(k);return true;
    }
}

public partial class Pool {
    const int ToyPage=20;
    static readonly string[] toyNames={"小黄鸭","彩虹球","乘风号","喷水鲸","桃兔泳圈","海风车"};
    static readonly string[] toyMoves={"点一下听它说悄悄话","拍一下，彩球会弹起来","点一下，扬帆冲浪","点一下，喷出一串水花","点一下，送出爱心","点一下，让风车转起来"};
    int toyOffer=-1,hoverToy=-1;
    readonly double[] playingUntil=new double[toyNames.Length];
    void ToyShelfView(){
        int n=g.Floats.Count;
        Txt("水面  "+n+" / "+g.ToyLimit,239,61,15,mint);
        Pearl(321,61,9);Txt(g.Pearls.ToString(),366,61,15,ink,true,0,66);
        for(int k=0;k<toyNames.Length;k++){
            int x=66+k%3*132,y=96+k/3*112;
            bool on=g.Floats.Contains(k),owned=g.OwnToy(k);
            string id="float"+k;
            R(x,y,124,105,15,on?"#E2FAF5":"#EDF7FA",toyOffer==k?coral:on?"#75D5C9":white,1.6);
            ToyArt(k,x+62,y+29,1.18,0,0);
            Txt(toyNames[k],x+62,y+61,14,ink);
            Btn(id,on?"收起":owned?"放入水面":Garden.ToyPrices[k]+" 珍珠",x+15,y+74,94,25,!on,on || n<g.ToyLimit);
        }
        if(toyOffer>=0){
            int cost=Garden.ToyPrices[toyOffer];
            Txt(toyMoves[toyOffer],67,337,13,ink,true,-1,167);
            Btn("toyCancel","取消",235,322,67,30);
            Btn("toyBuy",g.Pearls<cost?"还差 "+(cost-g.Pearls)+" 珍珠":cost+" 珍珠 · 放入",310,322,144,30,true,g.Pearls>=cost);
        }else Txt(n==g.ToyLimit?"水面已满，先收起一件"+(g.ToyLimit==3?"":"，升至 "+(g.Level==0?2:4)+" 级可多放一件"):"点击玩具互动，鼠标停留 1.25 秒喂食",260,337,14,sub,false);
    }
    bool ToyAction(string id){
        if(id=="toys"){
            if(panel==Studio){Open(ToyPage);return true;}
            return false;
        }
        if(panel==0 && id.StartsWith("splash")){
            int k=int.Parse(id.Substring(6));
            if(g.Floats.Contains(k) || (TrialDuck && k==0))PlayToy(k);
            return true;
        }
        if(panel!=ToyPage)return false;
        bool changed=false;
        if(id=="toyBuy"){
            if(toyOffer>=0)changed=g.LaunchToy(toyOffer,true);
            toyOffer=-1;
        }else if(id=="toyCancel")toyOffer=-1;
        else if(id.StartsWith("float")){
            int k=int.Parse(id.Substring(5));toyOffer=-1;
            if(g.Floats.Remove(k))changed=true;
            else if(g.OwnToy(k))changed=g.LaunchToy(k,false);
            else if(g.Floats.Count<g.ToyLimit)toyOffer=k;
        }else return false;
        if(changed){Save();hoverToy=-1;duckWait=0;duckServed=false;}
        RefreshShelf();return true;
    }
    double ToyTime(int k){return Clamp(1-(playingUntil[k]-t)/1.8,0,1);}
    // A guide-only toy never enters the inventory or affects the habitat score.
    bool TrialDuck {get{return g.Floats.Count==0 && GuideVisible && GuideStep==1 && !g.IgnorePointer;}}
    int FloatCount {get{return TrialDuck?1:g.Floats.Count;}}
    int FloatKind(int slot){return g.Floats.Count==0?0:g.Floats[slot];}
    Point FloatAt(int slot){
        int k=FloatKind(slot),count=FloatCount;
        double f=ToyTime(k),hop=Math.Abs(Sin(f*Math.PI*3))*(1-f);
        double x=count==1?241:count==2?164+151*slot:124+106*slot;
        double y=count>1 && !mini && !g.Clean && panel==0 && layer==IntPtr.Zero?70:58;
        x+=10*Sin(.56*t+slot*2.5);
        if(k==2)x+=31*Sin(f*Math.PI*2)*Sin(f*Math.PI);
        y+=1.7*Sin(2.1*t+slot*1.6)-hop*(k==1?32:k==0?15:6);
        return new Point(x,y);
    }
    int ToyAt(Point pt){
        for(int i=0;i<FloatCount;i++)if((FloatAt(i)-pt).Length<(mini?30:23)*g.ContentScale)return FloatKind(i);
        return -1;
    }
    void PlayToy(int k){
        if(playingUntil[k]>t+.9)return;
        var q=FloatAt(Math.Max(0,g.Floats.IndexOf(k)));
        playingUntil[k]=t+1.8;
        Burst(q.X,q.Y+8,k==4?0:k==5?2:1,k==3?9:4);
        if(k==0 && layer==IntPtr.Zero)Say(new[]{"肩膀松一松，陪我漂一会儿吧","今天的你也值得一朵小红花","喝口水吧，我也陪你一起","慢一点也没关系，我在这里呀"}[rand.Next(4)]);
        tap=new Point(q.X,103);tapEnd=t+2.35;lastCue=0;
    }
    void FloatToys(){
        for(int i=0;i<FloatCount;i++){
            int k=FloatKind(i);Point q=FloatAt(i);
            double f=ToyTime(k);
            double angle=5*Sin(t*2.7+i)+13*Sin(f*18)*(1-f);
            if(k==1)angle+=360*f;
            ToyArt(k,q.X,q.Y,(mini?1.24:1)*g.ContentScale,angle,f);
            if(hoverToy==k)DuckProgress(q);
        }
    }
    void ToyArt(int k,double x,double y,double size,double angle,double f){
        if(k==0){Duck(x,y,size,angle);return;}
        T(x,y);S(size,size);
        E(0,12,23,3,"#5593DAE0","#D8FFFFFF",1.25);
        A(angle);
        if(k==1){
            E(0,-2,16,16,"*#FFFDF1/#FFF5DB/#FAB093","#DF754B",.7);
            for(int j=0;j<3;j++){
                A(120*j,0,-2);
                G("M-4,-6 C-2,-15 6,-18 9,-15 A16,16 0 0 1 16,-2 Q9,-11 -4,-6",j==0?"#FF9697/#F83B66":j==1?"#46F0E2/#2195D5":"#FFF386/#FFA92F");Pop();
            }
            E(-4,-6,4.6,4.3,"#FFF9DE","#FF9C5C",.8);
            E(-8,-11,4,2,"#BFFFFFFF");E(7,6,2,1.5,"#87FFFFFF");
        }else if(k==2){
            L(-1,-18,-1,6,"#A4593D",2.4);
            G("M-2,-17 Q-13,-15 -16,-10 L-2,-12 Z","#FF7860/#F63450");
            G("M1,-14 Q10,-8 16,2 L1,1 Z","#FFFCEA/#FFCD72","#DF8741",.9);
            G("M-4,-8 L-4,2 L-14,2 Z","#AEF8FF/#3BB8DB","#2287C1",1);
            G("M-20,3 Q1,5 20,2 L13,11 Q-2,15 -15,11 Z","#FF825E/#DB3B5A","#AC4165",1);
            L(-16,6,15,6,"#FFF5CB",2);
            for(int i=-1;i<=1;i++)E(i*8,9.3,1.3,1.3,"#505785",white,.5);
        }else if(k==3){
            G("M8,4 Q17,5 17,-9 Q22,-11 23,-5 Q31,-5 23,2 Q19,10 10,10 Z","#76E4FE/#3277DB","#3A7ED0",1);
            E(-3,0,17,13,"*#86F2FB/#50B8FC/#5869DE","#4578D5",1);
            G("M-19,4 Q-10,9 11,6 Q7,14 -6,13 Q-15,13 -19,4 Z","#FFFDEB/#B9F6FF");
            E(-12,0,2.1,2.5,"#243255");E(-12.6,-1,.8,.8,white);E(-8,3,3,1.5,"#FFA1BE");
            E(6,5,6,3,"#75D2FF/#3667CF");E(-7,-8,4,1.6,"#ADFFFFFF");
            for(int j=-1;j<=1;j++){
                double v=Math.Abs(Sin(f*9.42))*(1-f);
                E(-3+j*(4+v*12),-15-3*(1-Math.Abs(j))-v*(22-8*Math.Abs(j)),2.2,2.8,"#C3FFFF/#2ACDEA",white,.65);
            }
        }else if(k==4){
            E(0,6,20,7,"#FD7AAB/#D94A83");
            for(int j=-1;j<=1;j+=2){
                A(14*j,j*5,-7);E(j*5,-10,3.8,9,"#FFF8EC","#EEA584",.8);E(j*5,-11,1.6,5,"#FFAFBF");Pop();
            }
            E(0,-1,12,10,"#FFFFFF/#FFE4D1","#FFBA9E",.8);
            for(int j=-1;j<=1;j+=2){E(j*5,-1,1.38,1.8,"#603850");E(j*8,2,2,1.2,"#FF94AA");}
            E(0,1,1,.8,"#E9737B");
            G("M-20,5 Q0,11 20,5 L18,11 Q0,18 -18,11 Z","#FFB3CE/#FF5483");
            L(-12,8,-11,12,white,4);L(12,8,11,12,white,4);Heart(0,10,4.7);
        }else{
            G("M-16,6 Q0,3 16,6 L12,12 Q0,15 -12,12 Z","#FFEF89/#FF9944","#E99849",1);
            L(0,-10,0,7,"#AF603B",2.7);
            T(0,-6);A(17*t+720*f*(2-f));
            for(int j=0;j<4;j++){
                A(j*90);
                G("M0,0 Q-11,-1 -13,-13 Q-3,-13 0,-10 Z",j==0?"#FFBECC/#F3396F":j==1?"#8DFFFF/#06A29E":j==2?"#FFF88E/#FF9629":"#C8B2FF/#8269F1",white,.6);
                G("M0,0 Q-3,-10 -13,-13 Q-3,-13 0,-10 Z","#82FFFFFF");Pop();
            }
            E(0,0,3.6,3.6,"*#FFFCC2/#FFBD19",white,1);Pop(2);
        }
        Pop(3);
    }
}
