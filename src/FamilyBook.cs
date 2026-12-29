using System;
using System.Collections.Generic;
using System.Linq;

// Birth-time snapshots, never resolved by nickname or costume.
public class BirthRecord {
    public int Kind,Generation,IdA,IdB,KindA=-1,KindB=-1,GenA,GenB;
    public string NameA,NameB;
    public bool Complete {get{return KindA>=0 && KindB>=0 && KindA<Garden.Styles.Length && KindB<Garden.Styles.Length && GenA>0 && GenB>0;}}
    public string PairText {
        get{
            if(Complete)return Garden.Styles[KindA]+" × "+Garden.Styles[KindB];
            if(!String.IsNullOrEmpty(NameA) && !String.IsNullOrEmpty(NameB))return "昵称 "+NameA+" × "+NameB;
            return "双亲未记录";
        }
    }
}
public partial class Garden {
    // At most one complete reference pairing per discovered look.
    public List<BirthRecord> FamilyBook=new List<BirthRecord>();
    public BirthRecord RecordedPair(int kind){return FamilyBook.Find(r=>r.Kind==kind);}
    void RememberBirth(Pet child,Pet a,Pet b){
        var record=new BirthRecord{Kind=child.Kind,Generation=child.Generation,
            IdA=a.Id,KindA=a.Kind,GenA=a.Generation,NameA=a.Name,
            IdB=b.Id,KindB=b.Kind,GenB=b.Generation,NameB=b.Name};
        child.Origin=record;
        var previous=RecordedPair(child.Kind);
        if(previous!=null && previous.Complete)return;
        if(previous!=null)FamilyBook.Remove(previous);
        FamilyBook.Add(record);
    }
    void RestoreRecords(){
        if(FamilyBook==null)FamilyBook=new List<BirthRecord>();
        FamilyBook.RemoveAll(r=>r==null || !IsRare(r.Kind) || !Discovered(r.Kind) || r.Generation<2);
        foreach(var f in Fish){
            if(f.Generation<2)continue;
            if(f.Origin==null || f.Origin.Kind!=f.Kind || f.Origin.Generation!=f.Generation)
                f.Origin=new BirthRecord{Kind=f.Kind,Generation=f.Generation,NameA=f.ParentA,NameB=f.ParentB};
            if(IsRare(f.Kind) && RecordedPair(f.Kind)==null)FamilyBook.Add(f.Origin);
        }
        foreach(var n in News){
            if(!n.Departure && n.Generation>=2 && IsRare(n.Kind) && Discovered(n.Kind) && RecordedPair(n.Kind)==null)
                FamilyBook.Add(new BirthRecord{Kind=n.Kind,Generation=n.Generation,NameA=n.ParentA,NameB=n.ParentB});
        }
    }
    public bool CanRepeat(BirthRecord r){
        return r!=null && r.Complete && r.IdA!=r.IdB &&
            Fish.Any(f=>f.Id==r.IdA && f.Kind==r.KindA && f.Generation==r.GenA && f.Adult) &&
            Fish.Any(f=>f.Id==r.IdB && f.Kind==r.KindB && f.Generation==r.GenB && f.Adult);
    }
}

public partial class Pool {
    const int FamilyPage=25;
    BirthRecord CurrentBirth {get{return selected==null?g.RecordedPair(previewKind):selected.Origin;}}
    void FamilyParent(int x,int kind,int gen,string name,bool known){
        R(x,182,184,82,15,"#E4F7F5",white,1.5);
        if(known)DrawFish(kind,x+42,222,.45,1,t*4,0,false,false);
        else Txt("?",x+38,222,25,sub);
        Txt(name??"未记录",x+76,208,14,ink,true,-1,103);
        Txt(known?Garden.Styles[kind]+" · "+gen+"代":"品种未记录",x+76,236,12,mint,true,-1,103);
    }
    void FamilyView(){
        var r=CurrentBirth;
        if(r==null)return;
        R(67,96,386,72,17,"#FFF2D8");
        DrawFish(r.Kind,125,131,.54,1,t*4,0,false,false);
        Txt(Garden.Styles[r.Kind]+" · 第 "+r.Generation+" 代",181,118,17,ink,true,-1,253);
        Txt(selected==null?"图鉴留存的出生记录":selected.Name+" 的出生记录",181,146,13,sub,true,-1,252);
        FamilyParent(67,r.KindA,r.GenA,r.NameA,r.Complete);
        FamilyParent(269,r.KindB,r.GenB,r.NameB,r.Complete);
        Heart(260,223,8);
        bool can=g.CanRepeat(r);
        Txt(!r.Complete?"旧档未记录双亲品种，保留已有信息":can?"再次选择这对亲本，宝宝花色仍会变化":"双亲已不都在缸中，出生记录会保留",260,285,13,sub);
        Btn("familyBack","返回",68,308,154,36);
        Btn("repeatPair","再次配对",232,308,220,36,true,can);
    }
    bool FamilyAction(string id){
        if(panel==FamilyPage && id=="familyBack"){BackKey();return true;}
        if(id=="family" && (panel==4 || panel==13) && CurrentBirth!=null){
            Open(FamilyPage);return true;
        }
        if(id!="repeatPair" || panel!=FamilyPage)return false;
        var r=CurrentBirth;
        if(g.CanRepeat(r)){
            Open(2);Open(BreedingPage);
            choosingParents=true;chosenA=r.IdA;chosenB=r.IdB;
        }
        return true;
    }
}
