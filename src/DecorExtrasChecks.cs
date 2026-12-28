using System;
using System.IO;
using System.Windows;

public partial class Pool {
    static void CheckDecorExtras(){
        // Lights use the same buy-then-use rule as scenery. Warm sun (0) is
        // the free baseline; the other four are bought once with pearls.
        var g=Garden.Start();g.Pearls=300;
        var p=new Pool(null,g,"");
        p.Action("studio");p.Action("group10");
        Assert(p.panel==Studio && p.shelf==LightingShelf && p.trial==null && p.lightOffer==-1,"light shelf");
        p.Shot("decor-lights");
        Assert(p.Hit(new Point(452,428))=="group10","light tab");
        for(int k=0;k<Garden.LightCount;k++)
            Assert(p.Hit(new Point(66+k*97,490))=="light"+k,"light card "+k);
        Assert(g.OwnLight(0) && g.Light==0,"warm light is the free baseline");
        p.Action("light1");
        Assert(g.Light==0 && g.Pearls==300 && !g.OwnLight(1) && p.lightOffer==1,"unowned light waits for purchase");
        p.Shot("decor-light-offer");
        p.Action("lightBuy");
        Assert(g.Light==1 && g.OwnLight(1) && g.Pearls==300-Garden.LightPrices[1] && p.lightOffer==-1,"buy light with pearls");
        p.Shot("decor-light-active");
        p.Action("light0");Assert(p.DisplayLight==0 && g.Light==1,"owned preview");p.Action("lightBuy");Assert(g.Light==0 && g.Pearls==300-Garden.LightPrices[1],"free baseline switch");
        p.Action("light1");p.Action("lightBuy");Assert(g.Light==1 && p.lightOffer==-1 && g.Pearls==300-Garden.LightPrices[1],"owned light switches freely");
        p.Action("light3");Assert(p.DisplayLight==3 && p.lightOffer==3 && g.Light==1 && g.Pearls==300-Garden.LightPrices[1],"second unowned light waits");
        p.Action("lightCancel");Assert(p.lightOffer==-1 && g.Light==1,"cancel light purchase");
        for(int k=2;k<4;k++){
            p.Action("light"+k);p.Action("lightBuy");
            Assert(g.Light==k && g.OwnLight(k),"buy another light");
        }
        var poor=Garden.Start();poor.Pearls=1;var poorPool=new Pool(null,poor,"");
        poorPool.Action("studio");poorPool.Action("group10");poorPool.Action("light4");poorPool.Action("lightBuy");
        Assert(poor.Light==0 && !poor.OwnLight(4) && poor.Pearls==1,"light cannot be bought without pearls");
        poorPool.BackKey();Assert(poorPool.panel==Studio && poorPool.lightOffer==-1,"back cancels pending light");
        g.Pearls=500;p.Action("light4");p.Action("lightBuy");
        Assert(g.Light==4 && g.OwnLight(4) && g.Ornaments.Count==0,"paid lights bought");
        p.Action("group0");
        p.Shot("decor-basic");
        Assert(p.shelf==0 && p.Hit(new Point(452,428))=="group10","basic shelf keeps light tab");
        p.Action("sample0");
        Assert(p.trial!=null && p.trial.Kind==0,"basic samples intact");
        p.Action("cancelItem");p.Action("group10");p.Action("finishDecor");
        Assert(p.panel==0,"light studio exits");

        g.Pearls=500;
        var leaf=new Ornament{Kind=0,X=92,Y=268,Size=2,Angle=8};
        var castle=new Ornament{Kind=24,X=410,Y=270,Size=1};
        var coral=new Ornament{Kind=9,X=300,Y=220,Size=0,Foreground=true};
        Assert(g.PlaceDecor(leaf) && g.PlaceDecor(castle) && g.PlaceDecor(coral),"light showcase decor");
        g.Clean=true;
        for(int k=0;k<Garden.LightCount;k++){
            g.Light=k;p.t=1.7+k*.4;p.Shot("light-"+k);
        }
        string msg,lightFile=Path.GetFullPath("check/lights.xml");
        g.Light=4;g.Save(lightFile);
        var loggedLight=Garden.Load(lightFile,out msg);
        Assert(loggedLight.Light==4 && loggedLight.OwnLight(4) && loggedLight.OwnLight(0),"light ownership persisted");
        File.WriteAllText(lightFile,File.ReadAllText(lightFile).Replace("<Light>4</Light>","<Light>99</Light>"));
        var resetLight=Garden.ReadSnapshot(lightFile);
        Assert(resetLight.Light==0 && resetLight.OwnLight(4),"invalid light resets without losing ownership");

        // Ten slots store an independent environment snapshot, never fish or pearls.
        g=Garden.Start();g.Pearls=500;g.Tank=2;g.Habitat=3;g.Light=2;g.OwnedLights|=1<<2;
        g.OwnedFrames|=1<<2;g.OwnedSeas|=1<<3;
        var plant=new Ornament{Kind=0,X=128,Y=256,Size=2,Angle=14,Flipped=true,Foreground=true};
        var rock=new Ornament{Kind=11,X=262,Y=270,Size=-1};
        var spare=new Ornament{Kind=4,X=335,Y=245,Size=1};
        Assert(g.PlaceDecor(plant) && g.PlaceDecor(rock) && g.PlaceDecor(spare),"favorite decor setup");
        spare.Stored=true;
        var sand=new Ornament{Kind=25,Size=1,Angle=-7};
        Assert(g.PlaceDecor(sand) && g.SandLayer && g.Ornaments.Count==4,"favorite sand setup");
        int fishCount=g.Fish.Count,level=g.Level,stars=g.Stars;double clock=g.Clock;
        string file=Path.GetFullPath("check/favorites.xml");
        p=new Pool(null,g,file);
        p.Action("studio");p.Action("decorFavorites");
        Assert(p.panel==DecorFavoritesPage && g.UsedEnvironmentSlots==0,"empty favorites");
        p.Shot("decor-favorites-empty");
        for(int i=0;i<Garden.EnvironmentSlots;i++){
            double x=62+(i%2)*201,y=96+(i/2)*46;
            Assert(p.Hit(PanelScreen(new Point(x+167,y+20)))=="envSave"+i,"favorite save hit "+i);
            Assert(p.Hit(PanelScreen(new Point(x+125,y+20)))!="envUse"+i,"empty favorite use disabled "+i);
        }
        p.Action("envSave2");
        Assert(g.UsedEnvironmentSlots==1 && g.EnvironmentFavorites[2]!=null && p.pendingOverwrite==-1,"save favorite");
        var fav=g.EnvironmentFavorites[2];
        Assert(fav.Tank==2 && fav.Habitat==3 && fav.Light==2 && fav.Ornaments.Count==4 && fav.SandLayer,"favorite content");
        p.Shot("decor-favorites-saved");
        double favoriteX=fav.Ornaments[1].X,appliedX=fav.Ornaments[1].X;

        g.Tank=0;g.Habitat=0;g.Light=4;g.OwnedLights|=1<<4;g.Ornaments.Clear();g.Pearls=77;
        p.Action("envUse2");
        Assert(p.panel==DecorFavoritesPage && g.Tank==2 && g.Habitat==3 && g.Light==2 && g.Pearls==77,
            "favorite applied without touching pearls");
        Assert(g.Ornaments.Count==4 && g.SandLayer,"favorite restores decor inventory");
        Assert(g.Ornaments[0].Kind==25 && g.Ornaments[0].Angle==-7 && g.Ornaments[0].Size==1 && !g.Ornaments[0].Stored,"sand restored");
        Assert(g.Ornaments[1].Kind==0 && g.Ornaments[1].X==appliedX && g.Ornaments[1].Y==fav.Ornaments[1].Y &&
            g.Ornaments[1].Size==2 && g.Ornaments[1].Angle==14 && g.Ornaments[1].Flipped &&
            g.Ornaments[1].Foreground && !g.Ornaments[1].Stored,"plant restored");
        Assert(g.Ornaments[2].Kind==11 && g.Ornaments[2].Size==-1,"rock restored");
        Assert(g.Ornaments[3].Kind==4 && g.Ornaments[3].Stored,"stored decoration restored");
        Assert(g.Fish.Count==fishCount && g.Level==level && g.Stars==stars && Math.Abs(g.Clock-clock)<.001,
            "favorite keeps progress");
        g.Ornaments[1].X=300;
        Assert(fav.Ornaments[1].X==favoriteX,"loaded favorite is an independent copy");
        g.Ornaments[1].X=appliedX;

        g.Light=1;g.OwnedLights|=1<<1;
        p.Action("envSave2");
        Assert(p.pendingOverwrite==2 && g.EnvironmentFavorites[2].Light==2,"overwrite awaits confirmation");
        p.Shot("decor-favorites-confirm");
        p.Action("envCancelOverwrite");
        Assert(p.pendingOverwrite==-1 && g.EnvironmentFavorites[2].Light==2,"cancel overwrite");
        p.Action("envSave2");p.BackKey();
        Assert(p.panel==DecorFavoritesPage && p.pendingOverwrite==-1,"back cancels overwrite");
        p.Action("envSave2");p.Action("envConfirmOverwrite");
        Assert(g.EnvironmentFavorites[2].Light==1 && g.UsedEnvironmentSlots==1,"confirm overwrite");
        p.Shot("decor-favorites-used");

        for(int i=0;i<Garden.EnvironmentSlots;i++){
            p.Action("envSave"+i);
            if(p.pendingOverwrite>=0)p.Action("envConfirmOverwrite");
            Assert(g.EnvironmentFavorites[i]!=null && p.pendingOverwrite==-1,"favorite slot "+i);
        }
        Assert(g.UsedEnvironmentSlots==10,"ten favorite slots");
        p.Action("envSave10");
        Assert(g.UsedEnvironmentSlots==10 && p.pendingOverwrite==-1,"favorite slot limit");
        p.Shot("decor-favorites-full");
        g.Save(file);
        var reloaded=Garden.Load(file,out msg);
        Assert(reloaded.UsedEnvironmentSlots==10 && reloaded.EnvironmentFavorites[2].Tank==2 &&
            reloaded.EnvironmentFavorites[2].Habitat==3 && reloaded.EnvironmentFavorites[2].Light==1 &&
            reloaded.EnvironmentFavorites[2].Ornaments.Count==4,"favorite persistence");
        reloaded.Pearls=42;
        Assert(reloaded.UseEnvironment(9) && reloaded.Pearls==42 && reloaded.Ornaments.Count==4 &&
            reloaded.Ornaments[2].Kind==11 && reloaded.Ornaments[3].Stored,"reloaded favorite reuse");

        string legacy=Path.GetFullPath("check/favorites-legacy.xml");
        File.WriteAllText(legacy,"<Garden><Fish><Pet><Id>1</Id><Kind>0</Kind><Name>A</Name></Pet><Pet><Id>2</Id><Kind>1</Kind><Name>B</Name></Pet></Fish><Born>2</Born><Pearls>46</Pearls><Saved>"+DateTime.UtcNow.Ticks+"</Saved></Garden>");
        var old=Garden.Load(legacy,out msg);
        Assert(old.Light==0 && old.OwnLight(0) && old.EnvironmentFavorites.Length==10 && old.UsedEnvironmentSlots==0,"legacy favorites migration");
        var legacyFavorite=Garden.Start();legacyFavorite.EnvironmentFavorites[0]=new DecorFavorite{Light=3,OwnedLights=1};
        Assert(legacyFavorite.UseEnvironment(0) && legacyFavorite.Light==3 && legacyFavorite.OwnLight(3) && !legacyFavorite.OwnLight(1),
            "old favorite keeps its saved light without granting other lights");

        var up=TestPair();up.Advance(3600);
        var upPool=new Pool(null,up,"");upPool.Sync();
        Assert(up.CanUpgrade && upPool.panel==0,"context upgrade ready");
        upPool.Action("status");
        upPool.Shot("status-upgrade");
        Assert(upPool.Hit(PanelScreen(new Point(257,162)))!="openUpgrade","status keeps upgrade inside decor");
        upPool.BackKey();
        upPool.Action("studio");upPool.Action("decor");upPool.Shot("decor-upgrade");
        Assert(upPool.panel==8 && upPool.Hit(PanelScreen(new Point(145,337)))=="openUpgrade","tank page upgrade entry");
        upPool.Action("openUpgrade");Assert(upPool.panel==3,"tank page opens upgrade page");
        upPool.Action("upgrade");Assert(up.Level==1 && upPool.panel==0,"context upgrade works");
        upPool.Action("b3");Assert(upPool.panel==0,"retired b3 action");

        var browse=TestPair();var browsePool=new Pool(null,browse,"");
        browsePool.Action("studio");browsePool.Action("decor");browsePool.Shot("decor-upgrade-browse");
        Assert(browsePool.Hit(PanelScreen(new Point(145,337)))=="openUpgrade","upgrade requirements stay reachable before full");
        browsePool.Action("openUpgrade");Assert(browsePool.panel==3,"early upgrade page");
        browsePool.Shot("upgrade-early");
        Assert(browsePool.Hit(PanelScreen(new Point(260,323)))!="upgrade","early upgrade button stays disabled");

        var nav=TestPair();var navPool=new Pool(null,nav,"");
        navPool.Action("studio");navPool.Shot("decor-toolbar");
        Assert(navPool.Hit(new Point(193,384))=="toys" && navPool.Hit(new Point(249,384))=="decorFavorites" &&
            navPool.Hit(new Point(450,384))=="finishDecor","decor toolbar entries");
        navPool.Action("toys");
        Assert(navPool.panel==ToyPage && navPool.path.Count==1 && navPool.path[0]==Studio,"toys nested under decor");
        navPool.BackKey();Assert(navPool.panel==Studio,"toys return to decor");
        navPool.Action("finishDecor");Assert(navPool.panel==0,"decor exit after toys");
    }
}
