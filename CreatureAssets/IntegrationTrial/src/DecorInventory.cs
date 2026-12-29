using System;
using System.Collections.Generic;
using System.Linq;

// Kind is a persistent catalogue index. One entry represents one purchased copy.
public class Ornament {
    public const int MinSize=-3,MaxSize=6;
    public int Kind;
    public double X,Y,Angle,Size;
    public bool Flipped, Stored,Foreground;
    public double Scale {get{return 1+Size*.2;}}
    public bool Floor {get{return DecorItem.IsFloor(Kind);}}
    public static double Normalize(double degrees){
        if(double.IsNaN(degrees) || double.IsInfinity(degrees))return 0;
        degrees%=360;
        return degrees>180?degrees-360:degrees<=-180?degrees+360:degrees;
    }
    public double Radians {get{return Angle*Math.PI/180;}}
    public Ornament Copy(){return (Ornament)MemberwiseClone();}
    public void Move(double x,double y,int tank=0,double content=1){
        // Allow tucking the outer part behind the glass. Keep a grab area
        // around the centre, even at the narrower ends of the round tank.
        var item=DecorItem.All[Kind];
        double height=item.Height*Scale*content, width=item.Width*Scale*content;
        double floor=tank==2?331:tank==3?346:355;
        if(Floor){
            X=260;Y=(tank==2?333:361)-height/2;return;
        }
        if(Angle!=0){
            double c=Math.Abs(Math.Cos(Radians)),s=Math.Abs(Math.Sin(Radians));
            double rotated=width*c+height*s;height=height*c+width*s;width=rotated;
        }
        Y=Math.Max(38+Math.Max(6,height*.22),Math.Min(floor-Math.Max(5,height*.24),y));
        double edge=Pool.GlassInset(tank,Y)+Math.Max(5,width*.11);
        X=Math.Max(edge,Math.Min(520-edge,x));
    }
}

public sealed class DecorItem {
    public readonly string Name;
    public readonly int Price, Width, Height;
    DecorItem(string name,int price,int w,int h){Name=name;Price=price;Width=w;Height=h;}
    public static readonly string[] Groups={"水草","珊瑚","石头","水晶","海趣","贝壳湾","落樱里","星光洞","莲叶池","沉船港"};
    public const int PerGroup=5;
    public static bool IsFloor(int kind){return kind>=25 && kind%PerGroup==0;}
    public static readonly DecorItem[] All={
        new DecorItem("薄荷水草",3,53,70),new DecorItem("铜钱草",5,65,58),new DecorItem("波浪海带",7,58,98),new DecorItem("红柳",9,61,83),new DecorItem("睡莲",12,72,54),
        new DecorItem("鹿角珊瑚",5,66,69),new DecorItem("橘子海绵",7,58,51),new DecorItem("蓝海扇",9,84,72),new DecorItem("糖果海葵",11,67,55),new DecorItem("霞光珊瑚",14,83,68),
        new DecorItem("鹅卵石",2,56,28),new DecorItem("青苔岩",4,70,43),new DecorItem("叠石",6,54,64),new DecorItem("月牙洞",10,90,58),new DecorItem("山水石",12,85,79),
        new DecorItem("冰蓝晶",6,39,61),new DecorItem("紫晶簇",9,66,63),new DecorItem("桃心晶",12,50,45),new DecorItem("琥珀柱",15,70,79),new DecorItem("极光晶",18,82,72),
        new DecorItem("小海星",4,48,42),new DecorItem("珍珠贝",8,58,47),new DecorItem("许愿瓶",12,45,63),new DecorItem("百宝箱",16,75,60),new DecorItem("海底城堡",24,93,99),
        new DecorItem("浅金细沙",2,520,95),new DecorItem("海湾礁石",5,157,117),new DecorItem("葡萄珊瑚",6,72,51),new DecorItem("青枝珊瑚",4,66,53),new DecorItem("赤霞海绵",8,99,48),
        new DecorItem("樱粉细沙",3,520,95),new DecorItem("垂樱花枝",10,143,136),new DecorItem("春樱",3,43,37),new DecorItem("落花石",7,98,79),new DecorItem("粉扇珊瑚",6,77,68),
        new DecorItem("星蓝细沙",3,520,95),new DecorItem("钟乳岩",8,134,118),new DecorItem("星辉晶簇",9,88,89),new DecorItem("夜光海扇",6,72,64),new DecorItem("深蓝岩",5,148,102),
        new DecorItem("莲池浅沙",3,520,95),new DecorItem("映日荷花",9,99,114),new DecorItem("浮叶",7,114,189),new DecorItem("含苞荷叶",6,98,111),new DecorItem("溪边长草",4,82,73),
        new DecorItem("琥珀海沙",3,520,95),new DecorItem("沉船",16,154,165),new DecorItem("旧船锚",8,89,104),new DecorItem("金币堆",4,56,31),new DecorItem("断桅",7,86,105)
    };
}

public partial class Garden {
    public bool SandLayer;
    public List<Ornament> Ornaments=new List<Ornament>();
    public const int Sand=5;
    const int FreeSeas=1|(1<<Sand);
    public int OwnedSeas=FreeSeas,OwnedFrames=1;
    public static readonly int[] SeaPrices={0,8,12,18,24,0},FramePrices={0,10,16,25};
    void RestoreDecor(){
        // Grandfather the equipped scenery of older saves, without spending pearls.
        if(ShellX!=0)PlaceShell(ShellX,ShellY);
        OwnedSeas|=FreeSeas|(1<<Habitat);OwnedFrames|=1|(1<<Tank);
        if(Ornaments==null)Ornaments=new List<Ornament>();
        Ornaments.RemoveAll(o=>o==null || o.Kind<0 || o.Kind>=DecorItem.All.Length);
        if(!SandLayer){
            // Older versions drew the active sand first, regardless of purchase order.
            var sand=Ornaments.FirstOrDefault(o=>o.Floor && !o.Stored);
            if(sand!=null){Ornaments.Remove(sand);Ornaments.Insert(0,sand);}
            SandLayer=true;
        }
        foreach(var o in Ornaments){
            o.Angle=Ornament.Normalize(o.Angle);
            o.Size=double.IsNaN(o.Size)?0:Math.Max(Ornament.MinSize,Math.Min(Ornament.MaxSize,o.Size));
            o.Move(double.IsNaN(o.X)?260:o.X,double.IsNaN(o.Y)?260:o.Y,Tank,ContentScale);
        }
    }
    public bool OwnLook(bool sea,int i){return ((sea?OwnedSeas:OwnedFrames)&(1<<i))!=0;}
    public bool EquipLook(bool sea,int i,bool buy){
        var costs=sea?SeaPrices:FramePrices;
        if(i<0 || i>=costs.Length)return false;
        if(!OwnLook(sea,i)){
            if(!buy || Pearls<costs[i])return false;
            Pearls-=costs[i];
            if(sea)OwnedSeas|=1<<i;else OwnedFrames|=1<<i;
        }
        if(sea)Habitat=i;
        else if(Tank!=i){
            Tank=i;
            if(ShellX>0)PlaceShell(ShellX,ShellY);
            foreach(var o in Ornaments)o.Move(o.X,o.Y,Tank,ContentScale);
        }
        return true;
    }
    public int InStorage(int kind){return Ornaments.Count(o=>o.Kind==kind && o.Stored);}
    public void RefitDecor(){
        foreach(var o in Ornaments)o.Move(o.X,o.Y,Tank,ContentScale);
    }
    public int PlaceCost(int kind){return InStorage(kind)>0?0:DecorItem.All[kind].Price;}
    public bool PlaceDecor(Ornament draft){
        if(draft==null || draft.Kind<0 || draft.Kind>=DecorItem.All.Length || Ornaments.Contains(draft))return false;
        int cost=PlaceCost(draft.Kind);
        if(draft.Floor && Ornaments.Any(o=>o.Kind==draft.Kind && !o.Stored))return false;
        if(Pearls<cost)return false;
        if(cost==0)Ornaments.Remove(Ornaments.First(o=>o.Kind==draft.Kind && o.Stored));
        Pearls-=cost;
        draft.Stored=false;draft.Move(draft.X,draft.Y,Tank,ContentScale);
        if(draft.Floor){
            foreach(var o in Ornaments)if(o.Floor)o.Stored=true;
            Ornaments.Insert(0,draft);
        }else Ornaments.Add(draft);
        return true;
    }
}
