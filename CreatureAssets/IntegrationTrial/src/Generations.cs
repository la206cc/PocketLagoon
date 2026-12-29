using System;
using System.Linq;

public partial class Garden {
    // IDs are persistent. Collection order, shop eligibility and rarity are independent.
    public static readonly int[] Rares={18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52};
    public static readonly int[] CrossOnly={18,19,20,21,22,23,30,31,38,39,40,41};
    public static readonly int[] EitherPair={24,25,26,27,28,29,32,33,34,35,36,37,42,43,44,45,46,47,48,49,50,51,52};
    public static readonly int[] Favorite={0,1,2,3,4,2,1,3,0,2,4,5};
    public static bool IsRare(int kind){return kind>=Common && kind<Styles.Length;}
    public static bool RequiresCross(int kind){return Array.IndexOf(CrossOnly,kind)>=0;}
    public static int MinimumGeneration(int kind){
        if(kind<Common)return 1;
        if(kind>=50 || kind==41)return 6;
        if(kind==40)return 5;
        if(kind>=42)return 2+(kind-42)/2;
        if(kind>=32)return kind>=35 && kind<=37?5:4;
        return kind<=26?2:3;
    }
    public static int ChildGeneration(Pet a,Pet b){return 1+Math.Max(a.Generation,b.Generation);}
    public bool Discovered(int kind){return (Seen&(1L<<kind))!=0;}
    public int BirthLimit {get{return !CrossOnly.Any(Discovered)?4:7;}}
    public double RareChance(int generation){
        if(BirthMisses>=BirthLimit-1)return 1;
        return .12+.03*(Math.Min(8,generation)-2)+.025*BirthMisses;
    }
    int DrawRare(int generation){
        var eligible=CrossOnly.Where(k=>MinimumGeneration(k)<=generation).ToArray();
        bool missing=eligible.Any(k=>!Discovered(k));
        int total=0,chosen=eligible[0];
        foreach(int k in eligible){
            if(missing && Discovered(k))continue;
            int weight=Favorite[Array.IndexOf(CrossOnly,k)]==Habitat?3:1;
            total+=weight;
            if(Roll()*total<weight)chosen=k;
        }
        return chosen;
    }
    int Choose(int[] kinds){return kinds[(int)(Roll()*kinds.Length)];}
    int NewTier(int generation){
        int tier=0;
        foreach(int k in EitherPair)
            if(!Discovered(k) && MinimumGeneration(k)<=generation)tier=Math.Max(tier,MinimumGeneration(k));
        return tier;
    }
    int BabyKind(Pet first,Pet second){
        int generation=ChildGeneration(first,second);
        if(first.Kind!=second.Kind){
            double chance=RareChance(generation);
            if(chance>=1 || Roll()<chance){
                BirthMisses=0;return DrawRare(generation);
            }
            BirthMisses++;
        }
        var eligible=EitherPair.Where(k=>MinimumGeneration(k)<=generation);
        int tier=NewTier(generation);
        if(tier!=0)return Choose(eligible.Where(k=>!Discovered(k) && MinimumGeneration(k)==tier).ToArray());
        var parents=new[]{first.Kind,second.Kind}.Where(k=>eligible.Contains(k)).ToArray();
        if(parents.Length!=0 && Roll()<.5)return Choose(parents);
        return Choose(eligible.ToArray());
    }

    public int ParentOne,ParentTwo;
    public bool SelectParents(int a,int b){
        if(a==b || !Fish.Any(f=>f.Id==a && f.Adult) || !Fish.Any(f=>f.Id==b && f.Adult))return false;
        ParentOne=a;ParentTwo=b;return true;
    }
    public void ClearParents(){ParentOne=ParentTwo=0;}
    void RestoreParents(){if(!SelectParents(ParentOne,ParentTwo))ClearParents();}
    bool ChosenParents(out Pet a,out Pet b){
        a=b=null;
        if(ParentOne==0)return false;
        foreach(var f in Fish){
            if(f.Id==ParentOne)a=f;
            if(f.Id==ParentTwo)b=f;
        }
        if(a!=null && b!=null && a!=b && a.Adult && b.Adult)return true;
        a=b=null;return false;
    }
}
