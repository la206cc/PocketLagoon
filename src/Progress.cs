using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.Win32;
using System.Windows;

public partial class Pool {
    const int SettingsPage=15,SlotsPage=16,ConfirmPage=17;
    const string LoginKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
    const string LoginName="PocketLagoon3";
    static string LoginCommand {get{return "\""+Assembly.GetExecutingAssembly().Location+"\" --startup";}}
    bool startupEnabled;
    bool ReadStartup(){
        if(testMode || integrationTest)return false;
        try{
            using(var key=Registry.CurrentUser.OpenSubKey(LoginKey)){
                return key!=null && String.Equals(key.GetValue(LoginName) as string,LoginCommand,StringComparison.OrdinalIgnoreCase);
            }
        }catch{return false;}
    }
    void ToggleStartup(){
        if(testMode || integrationTest)return;
        try{
            bool enable=!startupEnabled;
            using(var key=Registry.CurrentUser.CreateSubKey(LoginKey)){
                if(enable)key.SetValue(LoginName,LoginCommand,RegistryValueKind.String);
                else if(String.Equals(key.GetValue(LoginName) as string,LoginCommand,StringComparison.OrdinalIgnoreCase))
                    key.DeleteValue(LoginName,false);
            }
            startupEnabled=ReadStartup();
            if(startupEnabled!=enable)throw new IOException();
            Say(enable?"已开启，下次登录 Windows 时自动启动":"已关闭开机自启");
        }catch{startupEnabled=ReadStartup();Say("无法更改启动项，请检查 Windows 权限");}
    }
    void StowWindow(){
        if(!Save())return;
        loginRetries=0;parked=true;g.Desktop=0;win.Hide();UpdateTray();
        tray.ShowBalloonTip(2200,"泡泡小缸","双击托盘小鱼可以恢复窗口",System.Windows.Forms.ToolTipIcon.Info);
    }
    void QuickSave(){
        if(Save())Say("当前进度已保存",2);
    }
    string SlotFile(int i){
        return Path.Combine(Path.GetDirectoryName(file),"records",i==3?"previous.xml":"slot"+(i+1)+".xml");
    }
    static string SlotName(int i){return i==3?"回退记录":"存档 "+(i+1);}
    readonly Garden[] slots=new Garden[4];
    readonly bool[] occupied=new bool[4];
    int chosenSlot;
    enum Change {Write,Load,Reset}
    Change request;
    void RefreshSlots(){
        for(int i=0;i<4;i++){
            occupied[i]=!String.IsNullOrEmpty(file) && File.Exists(SlotFile(i));
            slots[i]=occupied[i]?Garden.ReadSnapshot(SlotFile(i)):null;
        }
    }
    void RequestChange(Change action,int i){
        request=action;chosenSlot=i;
        if(action==Change.Write && !File.Exists(SlotFile(i))){CommitChange();return;}
        Open(ConfirmPage);
    }
    void CommitChange(){
        int i=chosenSlot;
        if(request==Change.Write){
            var target=Garden.ReadSnapshot(SlotFile(i));
            if(occupied[i]!=File.Exists(SlotFile(i)) || (target==null)!=(slots[i]==null) ||
                (target!=null && target.Saved!=slots[i].Saved)){
                Open(SlotsPage);Say("存档发生变化，已刷新列表，请重新选择");return;
            }
            try{
                if(!Save())return;
                g.Snapshot(SlotFile(i));
            }catch{Say("未能写入存档，请检查磁盘空间和权限");return;}
            Open(SlotsPage);Say("已保存至"+SlotName(i));return;
        }
        // Read the target before rotating the single undo record. Manual slots are
        // snapshots, so reading one must never award elapsed offline time.
        var next=request==Change.Reset?Garden.Start():Garden.ReadSnapshot(SlotFile(i));
        if(next==null || (request==Change.Load && (slots[i]==null || next.Saved!=slots[i].Saved))){
            Open(SlotsPage);Say("记录已变动或无法读取，当前进度未更改");return;
        }
        next.Day();
        next.Mini=g.Mini;next.Pinned=g.Pinned;next.Quiet=g.Quiet;next.Locked=g.Locked;
        next.Clean=g.Clean;next.Desktop=g.Desktop;next.IgnorePointer=g.IgnorePointer;next.CloseToTray=g.CloseToTray;
        if(!Save())return;
        next.Left=g.Left;next.Top=g.Top;
        try{
            g.Snapshot(SlotFile(3));
            next.Save(file);
        }catch{Say("无法写入备份或新进度，已取消操作");return;}
        int oldLevel=g.Level;
        g=next;guideFolded=false;
        if(g.Guide==0){resumeDock=0;g.Desktop=0;g.Clean=false;g.Mini=false;}
        ResizeSavedDock(oldLevel);
        fx.Clear();school.Clear();schoolFrame=null;visitor=-1;
        lastCue=0;duckServed=nearby=false;ResetHabits();feedEnd=tapEnd=nearUntil=duckWait=pearlWait=0;
        page=letter=0;hiddenPage=false;Sync();
        ClosePanel();
        if(g.Guide==0)Resize();
        Say(request==Change.Reset?"已重新开始，原进度在「回退记录」":"已载入"+SlotName(i),3);
    }
    bool ProgressAction(string id){
        switch(id){
            case "settings":Open(SettingsPage);return true;
            case "records":Open(SlotsPage);return true;
            case "quick":QuickSave();return true;
            case "startup":ToggleStartup();return true;
            case "closeTray":
                g.CloseToTray=!g.CloseToTray;
                if(!Save())g.CloseToTray=!g.CloseToTray;
                return true;
            case "folder":
                if(!testMode && !integrationTest){
                    try{
                        var folder=Path.GetDirectoryName(file);
                        Directory.CreateDirectory(folder);
                        Process.Start(new ProcessStartInfo(folder){UseShellExecute=true});
                    }catch{Say("无法打开存档文件夹");}
                }
                return true;
            case "resetProgress":RequestChange(Change.Reset,-1);return true;
            case "commitProgress":if(panel==ConfirmPage)CommitChange();return true;
        }
        if(panel==SlotsPage){
            for(int i=0;i<4;i++){
                if(i<3 && id=="writeSlot"+i){RequestChange(Change.Write,i);return true;}
                if(id=="readSlot"+i && slots[i]!=null){RequestChange(Change.Load,i);return true;}
            }
        }
        return false;
    }
    static string Stamp(long value,string format){
        return value<=0?"尚未保存":new DateTime(value,DateTimeKind.Utc).ToLocalTime().ToString(format);
    }
    void ToggleRow(string id,string text,double y,bool on){
        bool over=hover==id;
        Target(id,67,y-21,386,42);
        Txt(text,77,y,15,over?mint:ink,true,-1);
        R(384,y-13,54,26,13,on?(over?"#129D93":"#18B6A4"):(over?"#9ABBC3":"#AAC8CD"));
        E(on?425:397,y,10,10,white);
    }
    void SettingsView(){
        Txt("最近保存  "+Stamp(g.Saved,"HH:mm:ss"),401,62,13,sub,false,1,168);
        Btn("quick","立即保存",70,103,181,39);
        Btn("records","存档管理",264,103,184,39,true);
        Txt("每 30 秒自动保存  ·  可另存 3 份独立进度",260,165,14,sub);
        L(72,185,448,185,"#DAEDEB",1);
        ToggleRow("startup","开机自启  ·  登录 Windows 后启动",210,startupEnabled);
        ToggleRow("closeTray","点击窗口 × 时收起到托盘",254,g.CloseToTray);
        L(72,279,448,279,"#DAEDEB",1);
        Btn("guideOpen",g.Guide==0?"继续引导":"新手引导",70,301,116,39,true);
        Btn("folder","存档目录",195,301,116,39);
        Danger("resetProgress","重置游戏",332,301,116);
    }
    void Danger(string id,string label,double x,double y,double w){
        R(x,y,w,39,19,hover==id?"#FFDBD2":"#FFECE6");
        Txt(label,x+w/2,y+19.5,15,"#B54835",true);
        Target(id,x,y,w,39);
    }
    static string SummaryOf(Garden a){
        return "Lv."+(a.Level+1)+"   ·   "+a.Fish.Count+" 条鱼   ·   "+a.Pearls+" 珍珠";
    }
    void SlotsView(){
        Txt("当前  "+SummaryOf(g),407,62,13,sub,false,1,204);
        for(int i=0;i<4;i++){
            double y=96+i*57;
            var a=slots[i];
            R(62,y,396,52,14,i==3?"#FFF3DC":"#E9F7F6");
            Txt(SlotName(i),76,y+16,14,i==3?"#A86C24":ink,true,-1);
            if(a!=null)Txt(Stamp(a.Saved,"yy/MM/dd  HH:mm"),i==3?151:137,y+16,13,sub,false,-1);
            Txt(a!=null?SummaryOf(a):occupied[i]?"记录损坏，无法载入":i==3?"载入或重置前自动备份":"空存档",76,y+36,13,sub,false,-1,210);
            if(i<3)Btn("writeSlot"+i,occupied[i]?"覆盖":"保存",292,y+9,72,33,a==null);
            Btn("readSlot"+i,i==3?"回退":"载入",373,y+9,73,33,a!=null,a!=null);
        }
        Txt("手动存档保留保存时的状态，不计算离线成长。",260,340,13,sub);
    }
    void ConfirmView(){
        bool reset=request==Change.Reset,write=request==Change.Write;
        string action=reset?"重置游戏":(write?"覆盖":"载入")+SlotName(chosenSlot);
        R(76,108,368,69,17,reset?"#FFECE6":"#E2F7F3");
        Txt("确定要"+action+"吗？",260,130,18,reset?"#B54835":ink,true);
        Txt((reset || write?"当前  ":"目标  ")+SummaryOf(reset || write?g:slots[chosenSlot]),260,156,14,sub);
        Txt(reset?"从空缸重新开始，清空生物、玩具、装饰、收藏夹和收集。":write?"这份手动存档将替换为当前的鱼缸进度。":"将回到存档时的鱼缸、收集和装饰状态。",260,211,15,ink,true,0,380);
        Txt(write?"其他存档不受影响。":"当前进度自动存为回退记录，保留软件设置。",260,241,14,sub,false,0,380);
        Btn("back","取消",76,292,174,39);
        if(reset || write)Danger("commitProgress",reset?"确认重置":"确认覆盖",268,292,176);
        else Btn("commitProgress","确认载入",268,292,176,39,true);
    }
}
