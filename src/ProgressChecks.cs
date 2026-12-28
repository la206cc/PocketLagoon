using System;
using System.IO;
using System.Windows;
using System.Linq;

public partial class Pool {
    static void TestProgress(){
        var young=TestPair();
        Assert(Garden.GrowTime(young.Fish[0])==5000 && Garden.GrowTime(new Pet{Id=3,Generation=2})==18000,"one hour opening");
        young.Advance(1000);Assert(Math.Abs(young.Fish[0].Growth-.62)<1e-9 && young.Adults==0,"growth rate");
        young.Feed();Assert(Math.Abs(young.Fish[0].Growth-.62-8.0/5000)<1e-9,"feeding rate");
        young.Advance(1900);Assert(young.Adults==1,"different growth");
        young.Advance(692);Assert(young.Full,"breeding still works");
        var fish=TestPair();var q=new Pool(null,fish,"");
        double min=600,max=180;
        for(int n=0;n<300;n++){
            double wait=fish.BonusAt-fish.Clock;
            min=Math.Min(min,wait);max=Math.Max(max,wait);
            Assert(wait>=180 && wait<=600,"pearl respawn");
            fish.Clock=fish.BonusAt-.01;int before=fish.Pearls;
            q.Action("gift");Assert(fish.Pearls==before,"no early pearl");
            fish.Clock=fish.BonusAt;q.Action("gift");q.Action("gift");
            Assert(fish.Pearls==before+1,"claim once");
        }
        Assert(max-min>300,"pearl variation");
        var dir=Path.GetFullPath("check/progress");
        string file=Path.Combine(dir,"garden2.xml");
        var g=TestPair();
        g.RandomPearl=false;g.BonusAt=42;g.Save(file);
        var old=Garden.ReadSnapshot(file);
        Assert(old.RandomPearl && old.BonusAt>=180 && old.BonusAt<=600,"migrate short timer");
        g.BonusAt=0;g.Save(file);Assert(Garden.ReadSnapshot(file).BonusAt==0,"keep visible pearl");
        g.SchedulePearl();g.Advance(50);
        g.Level=3;g.Pearls=83;g.Locked=true;g.Fish[0].Name="星星";
        g.Ornaments.Add(new Ornament{Kind=2,X=180,Y=213});
        var p=new Pool(null,g,file);
        p.Action("desktop");p.Action("settings");p.Action("quick");p.Shot("settings");
        Assert(p.panel==SettingsPage && p.Hit(PanelScreen(new Point(341,120)))=="records","settings nav");
        Assert(LoginCommand.StartsWith("\"") && LoginCommand.EndsWith("\" --startup"),"quoted login path");
        p.Action("closeTray");Assert(g.CloseToTray && Garden.ReadSnapshot(file).CloseToTray,"tray preference");
        p.Action("records");
        p.Action("writeSlot0");if(p.panel==ConfirmPage)p.Action("commitProgress");
        double waitLeft=g.BonusAt-g.Clock;
        g.Fish[0].Name="新进度";g.Pearls=12;g.Advance(5);
        p.Action("writeSlot0");Assert(p.panel==ConfirmPage,"overwrite needs confirmation");p.BackKey();
        Assert(Garden.ReadSnapshot(p.SlotFile(0)).Pearls==83,"cancel overwrite");
        p.Action("writeSlot1");if(p.panel==ConfirmPage)p.Action("commitProgress");
        p.Action("readSlot0");p.BackKey();Assert(p.g==g && p.panel==SlotsPage,"cancel load");
        p.Action("readSlot0");p.Action("commitProgress");
        Assert(p.g.Pearls==83 && p.g.Clock==50 && p.g.Fish[0].Name=="星星" && p.g.Ornaments.Count==1 &&
            p.g.BonusAt-p.g.Clock==waitLeft && p.school[0].F==p.g.Fish[0],"exact restore");
        p.Action("settings");p.Action("records");p.Shot("records");
        p.Action("readSlot3");p.Action("commitProgress");Assert(p.g.Pearls==12 && p.g.Clock==55,"load undo");
        p.Action("settings");p.Action("resetProgress");p.Shot("reset");p.BackKey();
        Assert(p.g.Pearls==12 && p.panel==SettingsPage,"cancel reset");
        p.Action("resetProgress");p.Action("commitProgress");
        Assert(p.g.Level==0 && p.g.Pearls==6 && p.g.Ornaments.Count==0 && p.g.Locked && p.g.CloseToTray &&
            p.g.Fish.Count==0 && p.g.Residents==0 && p.g.Guide==0 && Garden.ReadSnapshot(file).Level==0,"reset game only");
        p.Action("records");p.Action("readSlot3");p.Action("commitProgress");
        Assert(p.g.Level==3 && p.g.Pearls==12 && p.g.Ornaments.Count==1,"undo reset");
        p.Action("records");p.Action("readSlot1");var beforeFail=p.g;
        File.WriteAllText(p.SlotFile(1),"invalid");p.Action("commitProgress");
        Assert(p.panel==SlotsPage && p.g==beforeFail && p.slots[1]==null && p.slots[0]!=null,"invalid slot refused");
        p.Action("writeSlot1");p.Action("commitProgress");
        Assert(p.slots[1]!=null && p.slots[1].Pearls==12,"replace corrupt slot");
        p.Action("readSlot0");
        using(var block=File.Create(p.SlotFile(3)+".tmp"))p.Action("commitProgress");
        Assert(p.g==beforeFail && Garden.ReadSnapshot(file).Pearls==12,"abort on backup failure");
        p.Action("commitProgress");Assert(p.g.Pearls==83,"retry");
    }
}
