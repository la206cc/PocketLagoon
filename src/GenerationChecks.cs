using System;
using System.IO;
using System.Linq;
using System.Windows;

public partial class Pool {
    static void CheckInitialFish(){
        Assert(Garden.EitherPair.Concat(Garden.CrossOnly).All(Garden.IsRare),"neither breeding pool contains initial fish");
        var shop=Garden.Start();
        Assert(!shop.BuyFish(11) && !shop.Discovered(11),"locked initial cannot be bought");
        shop.Stars=Garden.Need[11];
        Assert(!shop.Discovered(11) && shop.BuyFish(11) && shop.Discovered(11) && shop.Stars==Garden.Need[11],"purchase grants initial without spending stars");
    }
    static void CheckGenerations(){
        CheckInitialFish();
        var sample=new Pool(null,TestPair(),"");
        sample.Action("b2");sample.Action("album");sample.Shot("album-initial");
        var locked=PanelScreen(new Point(260,141));
        Assert(sample.Hit(locked)!="look11","locked initial has no action");
        sample.Action("look11");
        Assert(sample.panel==6 && sample.toastEnd<=sample.t,"no locked initial hint");
        sample.Action("toggleRare");sample.Shot("album-silhouettes");
        sample.Action("look19");
        Assert(sample.panel==6 && sample.toastEnd<=sample.t && sample.Hit(locked)!="look19","no locked rare hint");
        sample.g.Seen|=1L<<19;sample.Shot("album-unlocked");
        Assert(sample.Hit(locked)=="look19","unlocked rare opens preview");
        sample.Action("list");sample.Action("row0");sample.Action("dress");sample.Action("toggleRare");
        sample.Action("look18");Assert(sample.selected.Costume==-1 && sample.toastEnd<=sample.t,"locked costume is silent");
        var g=TestPair();g.SurpriseSeed=1;g.BirthMisses=3;
        g.Advance(3600);
        var child=g.Fish[2];
        Assert(Garden.EitherPair.Contains(child.Kind) && Garden.MinimumGeneration(child.Kind)==2 && g.BirthMisses==3 && g.RareCount==1 && g.BirthLimit==4,"same-kind second generation");
        g.Level=1;EquipTestHabitat(g);g.Stars=999;g.Pearls=500;
        Assert(!g.BuyFish(child.Kind) && !g.BuyFish(30) && !g.Available(30),"no shop or star bypass");
        Assert(!g.SelectParents(1,3) && !g.SelectParents(1,1),"invalid or juvenile pair");
        child.Growth=1;g.Fish[0].Love=g.Fish[1].Love=200;
        Pet a,b;g.Candidates(out a,out b);
        Assert(Garden.ChildGeneration(a,b)==3,"grown child joins pair");
        g.Pair=235;
        var p=new Pool(null,g,"");
        p.Action("b2");p.Action("breeding");p.Shot("generation-preview");
        p.Action("matePick");p.Action("mate1");p.Action("mate3");p.Shot("generation-pick");
        Assert(p.Hit(PanelScreen(new Point(343,320)))=="mateApply","picker confirm target");
        p.Action("outside");Assert(!p.choosingParents && g.ParentOne==0,"cancel pair picker");
        p.Action("matePick");p.Action("mate1");p.Action("mate3");p.Action("mateApply");
        Assert(g.ParentOne==1 && g.ParentTwo==3 && g.Pair==235,"pair progress retained");
        string file=Path.GetFullPath("check/generation.xml");
        g.Save(file);var copy=Garden.ReadSnapshot(file);
        Assert(copy.ParentTwo==3 && copy.Pair==235 && copy.BirthMisses==3,"load selected parents");
        g.Care(g.PairTime);copy.Care(copy.PairTime);
        Assert(g.Fish.Count>=4 && copy.Fish.Count>=4,"live and restored hatch "+g.EnvironmentScore+"/"+copy.EnvironmentScore);
        var rare=g.Fish[3];
        Assert(rare.Generation==3 && rare.Kind==copy.Fish[3].Kind && Garden.RequiresCross(rare.Kind) &&
            g.ParentOne==0 && rare.ParentA==g.Fish[0].Name && rare.ParentB==child.Name,"one-off pair and saved rolls");
        p.Sync();p.Action("list");p.Shot("family-list");p.Action("row3");p.Shot("family-profile");
        p.Action("family");p.Shot("family-birth");
        Assert(p.panel==FamilyPage && p.CurrentBirth.PairText=="蜜橘 × "+Garden.Styles[child.Kind],"exact species on birth record");
        p.Action("repeatPair");
        Assert(p.panel==BreedingPage && p.choosingParents && p.chosenA==1 && p.chosenB==3 && g.ParentOne==0,"repeat pairing requires confirmation");
        p.Action("mateApply");Assert(g.ParentTwo==3,"repeat pair committed");
        g.Fish[0].Name="改名";g.Fish[0].Costume=19;
        Assert(g.SelectParents(1,3) && g.Send(child) && g.ParentOne==0,"departed parent clears pair");

        g.Save(file);copy=Garden.ReadSnapshot(file);
        var history=copy.RecordedPair(rare.Kind);
        Assert(history.NameA=="橘子" && history.KindA==0 && history.GenB==2 && !copy.CanRepeat(history),"original species and names survive travel and costume");
        Assert(copy.RecordedPair(child.Kind)!=null && !copy.Fish.Any(f=>f.Id==child.Id),"departed child stays in album");
        var h=TestPair(1);h.SurpriseSeed=99;h.Level=4;EquipTestHabitat(h);
        h.Fish[0].Growth=h.Fish[1].Growth=1;
        foreach(int k in Garden.Rares.Take(6))h.Seen|=1L<<k;
        Assert(Math.Abs(h.RareChance(8)-.30)<1e-9 && h.RareChance(9)==h.RareChance(8),"chance cap");
        h.BirthMisses=6;h.Care(500);
        Assert(h.Fish[2].Kind>=18 && h.Fish[2].Kind<24,"pity cannot cross generation threshold");
        h.Fish[2].Growth=1;
        h.Fish[0].Love=h.Fish[1].Love=500;
        for(int n=0;n<2;n++){h.BirthMisses=6;h.Care(h.PairTime);}
        Assert(h.Discovered(30) && h.Discovered(31) && h.RareCount==8,"third generation discovers both rares");
        h.NewRares|=1L<<18;h.Save(file);
        h=Garden.ReadSnapshot(file);
        Assert(h.NewRares==((1L<<18)|(1L<<30)|(1L<<31)) && h.Discovered(31),"bit 31 survives save");
        var q=new Pool(null,h,"");
        q.Action("b2");q.Action("album");
        Assert(q.albumPage==0 && h.NewRares==((1L<<30)|(1L<<31)),"unseen page still unread");
        q.Action("albumNext");Assert(h.NewRares!=0,"middle page retains unread");q.Action("albumNext");q.Shot("generation-rare");
        Assert(h.NewRares==0 && q.albumPage==2,"third page read");
        q.Action("look31");q.Shot("generation-catfish");q.Action("family");q.Shot("family-archive");
        Assert(q.panel==FamilyPage && q.CurrentBirth.Kind==31,"album ancestry opens exact record");
        q.BackKey();q.BackKey();
        Assert(q.panel==6 && q.albumPage==2,"return to correct page");
        q.Action("albumPrev");q.Shot("generation-hints");
        foreach(int k in Garden.EitherPair)h.Seen|=1L<<k;
        q.Shot("generation-album");
        q.Action("list");q.Action("row0");q.Action("dress");q.Action("toggleRare");q.Action("albumNext");q.Action("look28");
        Assert(h.Fish[0].Look==28 && h.Fish[0].Kind==0,"offspring costume");
        Assert(voices.Length==Garden.Styles.Length && voices.Distinct().Count()==voices.Length,"individual lines for all fish");
        h.Clock+=Garden.HungryAfter+1;
        for(int n=0;n<30;n++)Assert(q.FishLine(h.Fish[0],"饿啦")=="饿啦","care messages take priority");
        var same=TestPair(1);same.Level=4;EquipTestHabitat(same);same.SurpriseSeed=222;
        same.Fish[0].Growth=same.Fish[1].Growth=1;
        same.Fish[0].Kind=same.Fish[1].Kind=18;same.Fish[0].Generation=same.Fish[1].Generation=2;same.Seen|=1L<<18;
        for(int i=0;i<10;i++){
            Assert(same.SelectParents(1,2),"select same-kind parents");
            same.Care((same.PairTime-same.Pair)/same.PairRate(same.Fish[0],same.Fish[1])+.01);
            Assert(Garden.MinimumGeneration(same.Fish.Last().Kind)==(i<5?3:2),"higher tier before lower tier");
        }
        Assert(Garden.EitherPair.Where(k=>Garden.MinimumGeneration(k)<=3).All(same.Discovered),"all ten early looks");
        var book=new Pool(null,same,"");
        book.Action("b2");book.Action("album");book.Shot("family-album");
        Assert(book.albumPage==1 && same.NewRares==(15L<<42) && same.RareCount==11,"automatic landing on first unread page");
        for(int i=0;i<4;i++){
            same.SelectParents(1,2);same.Care((same.PairTime-same.Pair)/same.PairRate(same.Fish[0],same.Fish[1])+.01);
            Assert(Garden.IsRare(same.Fish.Last().Kind) && !same.BuyFish(same.Fish.Last().Kind),"no initial species after collection");
        }
        var demo=Garden.Start();demo.Guide=4;demo.Level=4;
        for(int k=24;k<32;k++)demo.Fish.Add(new Pet{Id=++demo.Born,Name=Garden.Styles[k],Kind=k,Generation=Garden.MinimumGeneration(k),Growth=1});
        var view=new Pool(null,demo,"");
        for(int i=0;i<240;i++)view.Tick(.04,false);
        for(int i=0;i<8;i++){
            var fish=view.school[i];fish.X=92+i%4*112;fish.Y=143+i/4*102;fish.Depth=0;
            fish.Turn=1;fish.Pitch=fish.Roll=0;fish.Dance=0;
        }
        view.Shot("generation-school");
        Assert(view.FishAt(new Point(view.school[4].X,view.school[4].Y))==view.school[4],"garden eel clickable");
        view.thinking=view.school[4];view.thoughtAt=view.t-1;view.thought=voices[28];view.Shot("generation-speech");
    }
}
