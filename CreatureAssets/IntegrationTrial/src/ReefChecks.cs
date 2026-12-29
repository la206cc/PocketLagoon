using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    static void CheckReef(){
        CheckMarket();
        CheckThemeArt();
        CheckReefDepth();
        var file=Path.GetFullPath("check/residents.xml");
        var g=TestPair();g.Residents=15;g.OwnedResidents=63;var p=new Pool(null,g,file);
        Assert(Garden.ReadSnapshot(Path.GetFullPath("check/decor-legacy.xml")).Residents==0,"pre-reef save has no free partners");
        p.Action("b2");p.Action("reef");p.Shot("residents");
        var mesh=new FishRenderer(132,132,1.5);
        for(int k=0;k<reefNames.Length;k++){
            if(k==6){p.Action("partnerNext");p.Shot("third-partners");}
            int x=k>=6?160+k%3*198:128+k%3*132,y=96+k%6/3*112;
            Assert(p.Hit(PanelScreen(new Point(x,y+(k>=6?188:86))))=="join"+k,"individual resident toggle");
            Assert(p.Hit(PanelScreen(new Point(x,y+27)))=="animal"+k,"resident portrait");
            p.Action("animal"+k);p.Shot("resident-"+k);
            Assert(p.panel==13 && p.viewingAnimal==k,"resident close-up");
            p.OrbitDrag(new Vector(108,23));p.Action("front");p.Action("detail");p.Shot("residents");
            Assert(p.panel==ReefPage && p.viewingAnimal<0,"return from close-up");
            int[] first=new int[198*198],second=new int[first.Length];
            for(int j=0;j<2;j++){
                mesh.Clear();mesh.Animal(k,66,66,0,1.35,facings[k],-.1,0,j*1.7,0);
                mesh.Frame().CopyPixels(j==0?first:second,198*4,0);
            }
            File.AppendAllText("check/asset_diagnostics.txt","reef "+k+" pixels="+first.Count(pixel=>pixel!=0)+" different="+!first.SequenceEqual(second)+"\n");
            Assert(first.Count(pixel=>pixel!=0)>2800 && !first.SequenceEqual(second),"distinct live poses "+k);
        }
        p.Action("partnerPrev");p.Action("join4");p.Action("join5");p.Action("join2");
        Assert(Garden.ReadSnapshot(file).Residents==59 && g.Fish.Count==2 && g.Pearls==6,"free and persistent");
        p.Action("join2");p.BackKey();Assert(p.panel==2,"return to book");
        p.ClosePanel();g.Clean=true;g.Residents=g.OwnedResidents=255;p.ResetCritters();p.Shot("reef-all");
        for(int k=0;k<reefNames.Length;k++){
            string id=p.Hit(p.ReefPosition(k));
            Assert(id=="greet"+k,"touch "+k);p.Action(id);Assert(p.greetUntil[k]>0,"react "+k);
        }
        p.t=.45;p.Shot("reef-greeting");
        double crabMinY=999,crabMaxY=-999,crabMinX=999,crabMaxX=-999;
        for(int i=0;i<1200;i++){
            p.Tick(.06,false);
            for(int k=0;k<reefNames.Length;k++)
                Assert(Geo(tanks[g.Tank]).FillContains(p.ReefPosition(k)),"inside tank");
            var crab=p.ReefPosition(2);crabMinX=Math.Min(crabMinX,crab.X);crabMaxX=Math.Max(crabMaxX,crab.X);
            crabMinY=Math.Min(crabMinY,crab.Y);crabMaxY=Math.Max(crabMaxY,crab.Y);
        }
        Assert(crabMaxX-crabMinX>110,"crab horizontal range");
        Assert(crabMinY>p.BareBottomY()-4 && crabMaxY<p.BareBottomY()+2,"crab walks on the bare tank bottom");
        g.Residents=15;p.ResetCritters();p.fx.Clear();p.Shot("reef-bay");
        g.Pearls=80;
        foreach(var o in new[]{
            new Ornament{Kind=20,X=234,Y=323,Size=-1},
            new Ornament{Kind=9,X=110,Y=288,Size=-1},
            new Ornament{Kind=10,X=105,Y=315},
            new Ornament{Kind=0,X=418,Y=283,Size=-1},
            new Ornament{Kind=8,X=405,Y=309,Size=-1}
        })Assert(g.PlaceDecor(o),"painted reef");
        p.SettleReef();
        p.Shot("reef-painted");
        g.Ornaments.Clear();
        var rock=new Ornament{Kind=11,X=140,Y=300};
        g.Ornaments.Add(rock);p.SettleReef();
        Assert(Math.Abs(p.shellX-rock.X)>=55,"settle beside decorations");
    }
    static void CheckMarket(){
        string file=Path.GetFullPath("check/market.xml");
        var g=Garden.Start();var p=new Pool(null,g,file);
        Assert(g.Fish.Count==0 && g.Ornaments.Count==0 && g.OwnedResidents==0 && g.Residents==0 && !g.Feed(),"start empty");
        p.Tick(.05,false);p.Shot("empty");p.Save();
        p.finger=new Point(241,58);p.UpdateToyHover(2,true);
        Assert(p.Hit(new Point(77,276))=="water" && p.ToyAt(new Point(241,58))<0 && p.panel==0,"empty water interactions");
        Assert(Garden.ReadSnapshot(file).Fish.Count==0,"reload empty tank");
        p.Action("status");p.Shot("empty-status");p.ClosePanel();
        for(int i=2;i<4;i++){p.StartGame(i);p.Shot("empty-game-"+i);p.ClosePanel();}
        p.Action("b2");p.Shot("empty-book");p.Action("shop");p.Shot("fish-shop");
        Assert(p.Hit(PanelScreen(new Point(128,182)))=="buyFish0","open shop");
        Assert(p.Hit(PanelScreen(new Point(128,295)))=="peek11" && p.Hit(PanelScreen(new Point(128,240)))=="peek11","locked price and fish explain purchase");
        p.Action("peek11");p.Shot("fish-star-hint");
        Assert(p.panel==FishShop && p.offer<0 && p.toast.Contains("还差 1 星") && p.toast.Contains("只能购买"),"locked fish explains star gap without preview");
        p.toastEnd=0;
        p.Action("buyFish0");p.BackKey();Assert(g.Pearls==6 && p.panel==FishShop,"cancel fish");
        p.Action("buyFish0");p.Shot("fish-confirm");p.Action("payOffer");p.Action("payOffer");
        Assert(g.Fish.Count==1 && g.Pearls==4 && Garden.ReadSnapshot(file).Fish.Count==1,"one fish purchase");
        p.Action("palTab");p.Shot("partner-shop");p.Action("join5");p.Action("payOffer");
        Assert(g.Pearls==4 && g.Residents==0,"reject overbudget");
        p.Action("join0");p.Action("payOffer");p.Action("join0");p.Action("join0");
        Assert(g.InReef(0) && g.Pearls==0 && Garden.ReadSnapshot(file).OwnPartner(0),"partner purchase and reuse");
        g.Advance(600);p.Action("fishTab");p.Action("buyFish0");p.Action("payOffer");
        Assert(g.Fish.Count==2 && p.school.Count==2 && g.Pearls==0,"buy second fish");
        p.ClosePanel();g.Advance(3600);p.Sync();Assert(g.Full && !g.BuyFish(0),"breeding and capacity");
        p.Action("studio");p.Action("themeShelf");p.Action("sample25");p.Action("placeItem");
        p.Action("group6");p.Action("sample30");p.Action("cancelItem");
        Assert(g.Ornaments.Single().Kind==25,"cancel sand");
        p.Action("sample30");p.Action("placeItem");p.Action("bigger");p.Action("storeItem");
        int balance=g.Pearls;p.Action("sample25");p.Action("placeItem");p.Action("finishDecor");
        var loaded=Garden.ReadSnapshot(file);
        Assert(loaded.Pearls==balance && loaded.InStorage(30)==1 && loaded.Ornaments.Count==2 && loaded.InReef(0),"floor switch and reload");
    }
    static void CheckThemeArt(){
        var g=Garden.Start();g.Pearls=100;g.Clean=true;
        var p=new Pool(null,g,"");
        var sheet=new DrawingVisual();
        using(var dc=sheet.RenderOpen()){
            for(int i=0;i<scenes.Length;i++){
                Assert(g.EquipLook(true,i,true) && g.Habitat==i,"select habitat "+i);
                var image=p.WaterScene(i);
                Assert(image.IsFrozen && image==p.WaterScene(i),"cache habitat "+i);
                Assert(image is DrawingImage && g.Ornaments.Count==0,"no permanent props "+i);
                p.Shot("water-"+i);
                if(i==Garden.Sand){p.Shot("theme-"+i);continue;}
                var demo=TestPair();demo.Pearls=999;demo.Clean=true;demo.EquipLook(true,i,true);
                int[][,] sets={
                    new int[,]{{26,51,238,1},{26,467,240,1,},{28,108,276,0},{9,61,273,1},{27,103,303,-1},{29,67,313,-1},{5,438,279,1},{27,462,308,0},{20,203,323,-2}},
                    new int[,]{{31,62,105,1},{31,469,100,1},{33,58,258,2},{33,455,255,2},{34,101,285,0},{34,421,272,0},{0,54,288,0},{32,151,301,-1},{32,380,308,-2}},
                    new int[,]{{36,52,84,0},{36,468,78,0},{39,41,242,2},{39,467,248,2},{37,65,250,1},{16,434,263,2},{38,113,290,0},{38,465,301,-1},{10,378,308,0}},
                    new int[,]{{42,72,150,2},{42,460,145,2},{43,65,232,0},{43,451,234,1},{41,54,204,0},{41,444,208,0},{44,104,287,0},{44,407,283,0},{11,70,310,1},{11,456,305,1}},
                    new int[,]{{46,68,207,1},{26,481,265,0},{5,407,240,0},{47,431,249,1},{23,458,291,0},{48,410,310,0},{9,57,281,0},{27,105,307,-1}}
                };
                Assert(demo.PlaceDecor(new Ornament{Kind=25+i*5}),"purchase sand");
                var set=sets[i];
                for(int n=0;n<set.GetLength(0);n++)
                    Assert(demo.PlaceDecor(new Ornament{Kind=set[n,0],X=set[n,1],Y=set[n,2],Size=set[n,3],Flipped=set[n,1]>260 && set[n,0]!=39}),"purchase scenery");
                var preview=new Pool(null,demo,"");preview.Shot("theme-"+i);
                if(i>0 && i<Garden.Sand){
                    var frame=new RenderTargetBitmap(650,458,120,120,PixelFormats.Pbgra32);
                    frame.Render(preview);
                    dc.DrawImage(frame,new Rect((i-1)%2*650,(i-1)/2*458,650,458));
                }
            }
        }
        Assert(g.Pearls==38,"retain original scene prices");
        var proof=new RenderTargetBitmap(1300,916,96,96,PixelFormats.Pbgra32);
        proof.Render(sheet);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(proof));
        using(var file=File.Create("check/themes.png"))png.Save(file);
    }
    static void CheckReefDepth(){
        // Only the probe and the resident should compete for the sampled
        // pixel. A second free swimmer can cover it and even breed mid-test.
        var g=Garden.Start();g.Guide=4;g.Clean=true;
        Assert(g.BuyFish(0),"depth probe fish");
        var p=new Pool(null,g,"",new Random(341));
        var fish=p.school[0];
        g.BonusAt=g.Clock+100000;
        for(int k=0;k<reefNames.Length;k++){
            g.Residents=1<<k;
            p.SyncCritter(k);
            double lo=100,hi=-100;
            for(int j=0;j<2400;j++){
                p.Tick(.06,false);
                lo=Math.Min(lo,p.ReefDepth(k));hi=Math.Max(hi,p.ReefDepth(k));
            }
            Assert(lo>=-55 && hi<46 && (k==1 || k==2 || hi-lo>12),"depth range "+k);
            Point c=p.ReefPosition(k);
            fish.X=c.X-9;fish.Y=c.Y-6;fish.Turn=1.37;
            fish.Depth=-55;
            p.Shot("depth-far-"+k);
            // Pick an actual occupied pixel near the overlap, not the bounding ellipse.
            Point sample=new Point();
            for(int y=-9;y<=6 && sample.X==0;y++)for(int x=-6;x<=6;x++){
                Point q=new Point(c.X+x,c.Y+y);
                if(p.VisibleAt(q)==-1-k){sample=q;break;}
            }
            Assert(sample.X!=0 && p.Hit(sample)=="greet"+k && p.FishAt(sample)==null,"resident in front "+k);
            fish.Depth=64;
            p.Shot("depth-near-"+k);
            Assert(p.VisibleAt(sample)==1 && p.Hit(sample)=="fish" && p.FishAt(sample)==fish,"fish in front "+k);
        }
    }
}
