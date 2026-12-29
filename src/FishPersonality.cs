using System;
using System.Windows;

public partial class Pool {
    // Voice belongs to the individual. The visible model supplies the movement.
    static readonly string[] voices={
        "分你一瓣小太阳","今天的海风有点甜","泡泡像不像莓果","酸得我摇尾巴","来草丛里躲猫猫","我梦见紫色的海",
        "给你一点好运","桃花开到水里啦","我在数星星","今天也甜一点","海葵里有空位","我才没有生气",
        "排好队，出发啦","给你看看我的鳍","大海装得下我吗","小灯给你留着","贴着沙子飞","尾巴借你当被子",
        "月亮掉进水里了","花瓣落在鼻尖啦","摘颗星星送给你","叶子在挠我痒痒","太阳藏在尾巴里","一起去追极光",
        "今天也不想起","…没说你","刚才是不是开饭了","…被你发现了","我们什么也没看见","…你好","就飞一小下","啊！",
        "就贴一下","今天的花，给你","…再来一碗","你瞅啥","陪我坐会儿","今天有点灰","这个给你，别嫌丑","还醒着吗？",
        "…下次给你看全脸","睡吧，我看着","我忍得住…嗝！","尾巴那里，哈哈哈！","你刚刚摸了谁？",
        "看我把海举起来","独唱！一、二、咕——","我刚游到哪颗星了？","我躲好了吗？","一、二，换边！",
        "这一秒，正好","再送你一小段","裙摆里藏了一句话"
    };
    string FishLine(Pet fish,string shared){
        string line=PersonalLine(fish,false);
        if(g.MoodOf(fish)>=Feeling.Low || line==thought)return shared;
        return rand.Next(3)==0?line:shared;
    }
    // A short, staggered idle routine. Feeding, greeting and collection take precedence.
    void FamilyMotion(Swimmer s,ref double x,ref double y,ref double speed){
        int k=s.F.Look;
        if(k<24 || k>=32 || t<s.Happy || t<s.Dance || t<feedEnd)return;
        double age=(t+s.F.Id*6.23)%23;
        if(age>6)return;
        s.Figure=Sin(age*Math.PI/6);
        switch(k){
            case 24: speed=5;break;
            case 25: speed=9;break;
            case 26:
                speed=12;
                if(age>3 && t>s.BubbleAt){Burst(s.X,s.Y,1,3);s.BubbleAt=t+5;s.Mouth=t+.44;}
                break;
            case 27: x=s.X;y=281;speed=s.Y<268?68:2;break;
            case 28: x=110+(s.F.Id%6)*60;y=age<3?273:243;speed=78;break;
            case 29:
                if(s.HideUntil<=t){
                    s.HideUntil=t+6;
                    if(!PickPlantRest(s,ProfileOf(k),out s.HideX,out s.HideY)){
                        s.HideX=s.X<260?64:456;s.HideY=233;
                    }
                }
                x=s.HideX;y=s.HideY;
                speed=60;break;
            case 30:
                if(age<2){x=s.X;y=109;speed=93;}
                else{x=s.Tx<260?70:450;y=111+10*Cos(age*1.6);speed=103;}
                break;
            case 31:
                if(age>2 && age<3 && t>s.Ripple+5){s.Ripple=t;s.Mouth=t+.55;}
                if(s.Ripple>0 && t-s.Ripple<1.2){x=s.X<260?450:70;speed=125;}
                break;
        }
    }
    void DrawRipples(Swimmer s){
        if(s.F.Look!=31 || s.Ripple<=0)return;
        for(int i=0;i<2;i++){
            double u=(t-s.Ripple-i*.24)/.88;
            if(u<0 || u>=1)continue;
            Op(1-u);
            E(s.X,SwimY(s)+12*s.Scale,(18+u*49)*s.Scale,(7+u*13)*s.Scale,null,"#C7FFFFFF",1.5);
            Pop();
        }
    }
}
