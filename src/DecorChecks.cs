using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    static void CheckLayerSteps(){
        var g=Garden.Start();var p=new Pool(null,g,"");
        var back=new Ornament{Kind=0,X=249,Y=265};
        var stored=new Ornament{Kind=1,Stored=true};
        var middle=new Ornament{Kind=2,X=260,Y=265};
        var sand=new Ornament{Kind=25,Size=Ornament.MinSize};sand.Move(260,320);
        var front=new Ornament{Kind=3,X=271,Y=265};
        var items=g.Ornaments;
        items.AddRange(new[]{back,stored,middle,sand,front});
        p.Action("studio");p.focusItem=front;
        var forward=new Point(315,588);var backward=new Point(393,588);
        p.Shot("decor-front");
        Assert(p.Hit(forward)=="" && p.Hit(backward)=="lowerItem","front limit");
        Assert(!p.IgnoreStudioPress("placeItem",1) && p.IgnoreStudioPress("lowerItem",2),"purchase double click");
        Assert(!p.IgnoreStudioPress("lowerItem",1) && !p.IgnoreStudioPress("lowerItem",2),"repeat step");
        p.Action(p.Hit(backward));p.Shot("decor-layers");
        Assert(items.SequenceEqual(new[]{back,stored,front,middle,sand}) && p.focusItem==front,"one step back");
        Assert(p.Hit(forward)=="raiseItem" && p.Hit(backward)=="lowerItem","both directions");
        p.Action(p.Hit(backward));p.Action("lowerItem");p.Shot("decor-back");
        Assert(p.Hit(backward)=="" && items[0]==front,"back limit");
        p.Action(p.Hit(forward));
        Assert(items.SequenceEqual(new[]{back,front,stored,middle,sand}) && p.focusItem==front,"one step forward");
        string file=Path.GetFullPath("check/layers.xml"),message;
        g.Save(file);
        Assert(Garden.Load(file,out message).Ornaments.Select(o=>o.Kind).SequenceEqual(new[]{0,3,1,2,25}),"layer order saved");
        File.WriteAllText(file,File.ReadAllText(file).Replace("<SandLayer>true</SandLayer>",""));
        var legacy=Garden.ReadSnapshot(file);
        Assert(legacy.SandLayer && legacy.Ornaments.Select(o=>o.Kind).SequenceEqual(new[]{25,0,3,1,2}),"legacy sand behind all");
        legacy.Ornaments.RemoveAt(0);legacy.Ornaments.Add(sand);legacy.Save(file);
        Assert(Garden.ReadSnapshot(file).Ornaments.Last().Floor,"sand order migrated once");
        p.ClearSelection();p.downKey="waterArea";
        var spot=new Point(185,272);
        foreach(var o in new[]{back,front,middle,stored}){o.Kind=0;o.Move(spot.X,spot.Y);}
        foreach(var expected in new[]{middle,front,back,middle,front}){
            p.StartItemDrag(p.downKey,spot);p.EndItemDrag(new Point(186,273));
            Assert(p.focusItem==expected && expected.X==185 && expected.Y==272,"cycle without moving");
        }
        p.StartItemDrag(p.downKey,spot);p.EndItemDrag(new Point(200,272));
        Assert(front.X==200 && middle.X==185 && back.X==185,"drag covered selection");
        p.StartItemDrag(p.downKey,spot);p.EndItemDrag(spot);
        Assert(p.focusItem==middle,"drag ends click cycle");
        p.focusItem=back;p.lastPickSpot=null;
        var edge=new Point(ItemBox(back).Right+4,272);
        p.StartItemDrag(p.downKey,edge);p.EndItemDrag(edge+new Vector(-12,0));
        Assert(p.focusItem==back && back.X==173 && front.X==200,"drag from frame without jumping to neighbour");
        p.StartItemDrag(p.downKey,spot);p.EndItemDrag(spot);
        Assert(p.focusItem==middle,"click still selects top after dragging");
        back.Move(185,272);front.Move(350,272);p.focusItem=back;
        p.Action("raiseItem");
        Assert(items.SequenceEqual(new[]{front,stored,middle,back,sand}),"skip distant item without swapping it");
        p.Action("lowerItem");
        Assert(items.SequenceEqual(new[]{front,stored,back,middle,sand}) && p.AdjacentLayer(2,-1)<0,"skip distant item at limit");
        front.Move(237,203);
        Assert(ItemBox(back).IntersectsWith(ItemBox(front)) && !p.Overlap(back,front),"ignore transparent corners");
        middle.Move(375,272);p.Shot("decor-isolated");
        Assert(p.Hit(forward)=="" && p.Hit(backward)=="","isolated item has no layer actions");
    }
    static void CheckDecor(){
        CheckLayerSteps();CheckPlanes();
        var screen=new Rect(-1600,0,1600,900);
        foreach(int top in new[]{0,260,520})foreach(int left in new[]{-1600,-400}){
            var tankRect=new Rect(left,top,400,366);
            var menu=ShelfBounds(tankRect,screen);
            Assert(screen.Contains(menu) && !menu.IntersectsWith(tankRect),"popup stays on monitor");
        }
        foreach(bool regular in new[]{true,false}){
            var shortWork=new Rect(0,0,1280,680);
            foreach(double h in new[]{360,500,610}){
                var fish=new Rect(250,(680-h)/2,700,h);
                var popup=ShelfBounds(fish,shortWork,regular);
                Assert(shortWork.Contains(popup) && !fish.IntersectsWith(popup) && popup.Height>0,"short screen");
            }
        }
        var g=Garden.Start();var p=new Pool(null,g,"");
        p.Action("studio");p.Shot("decor-shop");
        Assert(p.Hit(new Point(67,498))=="sample0" && p.Hit(new Point(300,258))=="waterArea","studio hit areas");
        p.Action("sample0");p.Action("mirror");p.Action("bigger");
        Assert(g.Pearls==6 && g.Ornaments.Count==0,"trial is free");
        p.BackKey();Assert(p.panel==Studio && p.trial==null,"cancel trial");
        p.Action("group4");p.Action("sample24");p.Action("placeItem");
        Assert(g.Pearls==6 && g.Ornaments.Count==0,"insufficient funds");
        p.Action("cancelItem");p.Action("group0");p.Shot("decor-shop");
        p.downKey=p.Hit(new Point(67,490));p.StartItemDrag(p.downKey,new Point(67,490));p.EndItemDrag(new Point(162,262));
        p.Action("placeItem");p.Action("placeItem");
        Assert(g.Pearls==3 && g.Ornaments.Count==1 && p.focusItem.X==162,"commit just once");
        p.downKey="waterArea";p.StartItemDrag(p.downKey,new Point(167,265));p.EndItemDrag(new Point(190,275));
        Assert(p.focusItem.X==185 && p.focusItem.Y==272,"drag offset");
        p.Action("mirror");p.Action("bigger");p.Action("storeItem");
        Assert(g.InStorage(0)==1,"stored");
        p.Action("sample0");p.Action("placeItem");
        Assert(p.focusItem.Flipped && p.focusItem.Size==1 && p.focusItem.Y==265 && g.Pearls==3 && g.InStorage(0)==0,"reuse stored");
        var first=p.focusItem;
        p.Action("sample0");p.trial.Move(185,272);p.Action("placeItem");var second=p.focusItem;
        Assert(g.Pearls==0 && g.Ornaments.Count==2 && p.ItemAt(new Point(185,272))==second,"copies");
        p.Action("lowerItem");Assert(p.ItemAt(new Point(185,272))==first,"layer order");
        p.ClearSelection();p.Action("cycleItem");
        Assert(p.ItemAt(new Point(185,272))==second,"can drag covered ornament after cycling");
        p.Action("raiseItem");p.Action("storeItem");
        p.Action("decor");p.Action("sea2");p.Action("buyLook");
        Assert(g.Habitat==0 && p.DisplayHabitat==2 && g.Pearls==0,"no credit still previews");
        g.Pearls=150;p.Action("sea2");p.Action("cancelLook");
        Assert(g.Pearls==150 && g.Habitat==0 && p.DisplayHabitat==0,"cancel background");
        p.Action("sea2");p.Action("buyLook");p.Action("sea0");
        Assert(p.DisplayHabitat==0 && g.Habitat==2,"owned background remains a preview");
        p.Action("buyLook");p.Action("sea2");p.Action("buyLook");
        p.Action("tank1");p.Action("buyLook");p.Action("tank0");
        Assert(p.DisplayTank==0 && g.Tank==1,"owned frame remains a preview");
        p.Action("buyLook");p.Action("tank1");p.Action("buyLook");
        Assert(g.Pearls==128 && g.Habitat==2 && g.Tank==1,"pay once for scenery");
        p.Action("studio");Assert(p.panel==Studio,"return to editor");
        string file=Path.GetFullPath("check/decor.xml"),message;
        p.Action("sample24");p.Action("decor");p.Action("tank2");p.Shot("frame-preview");g.Save(file);
        var saved=Garden.Load(file,out message);
        Assert(saved.Tank==1 && saved.Habitat==2 && saved.Pearls==128 && saved.Ornaments.Count==2 && saved.Ornaments[0].Flipped &&
            saved.Ornaments[0].Size==1 && saved.Ornaments[0].X==185 && saved.Ornaments[0].Y==265 &&
            saved.InStorage(0)==1 && saved.OwnLook(true,2) && saved.OwnLook(false,1),"decor reload without trial");
        // A 3.x save lacks both ownership fields and the entire ornament collection.
        string old=Path.GetFullPath("check/decor-legacy.xml");
        File.WriteAllText(old,"<Garden><Fish><Pet><Kind>0</Kind></Pet><Pet><Kind>1</Kind></Pet></Fish><Tank>2</Tank><Habitat>4</Habitat><Pearls>42</Pearls><Saved>"+DateTime.UtcNow.Ticks+"</Saved></Garden>");
        var legacy=Garden.Load(old,out message);
        Assert(legacy.Ornaments.Count==0 && legacy.Pearls==42 && legacy.OwnLook(true,4) && legacy.OwnLook(false,2),"keep old scenery");
        g=Garden.Start();g.Pearls=130;p=new Pool(null,g,"");p.Action("studio");
        p.Action("decor");p.Action("sea5");p.Action("buyLook");p.Action("studio");
        Assert(g.Habitat==Garden.Sand && g.Pearls==130,"clear sand without purchase");
        int[] kinds={2,24,11,7,1,5,10,20,21};int[] xs={84,145,111,406,435,364,376,175,320};
        int[] baseY={309,304,318,300,314,311,320,321,320};
        for(int i=0;i<kinds.Length;i++){
            p.Action("sample"+kinds[i]);p.trial.Move(xs[i],baseY[i]-DecorItem.All[kinds[i]].Height/2);
            p.Action("placeItem");
        }
        p.fx.Clear();
        for(int i=0;i<DecorItem.Groups.Length;i++){
            p.Action("group"+i);p.Shot("decor-group"+i);
            for(int j=0;j<5;j++)Assert(p.Hit(new Point(66+j*97,490))=="sample"+(i*5+j),"catalogue hit");
        }
        p.Action("group3");p.Action("sample16");p.trial.Move(224,285);p.Shot("decor-trial");
        p.Action("placeItem");p.fx.Clear();p.Shot("decor-edit");p.Action("finishDecor");p.Shot("decor-home");
        Assert(p.panel==0 && g.Ornaments.Count==10 && p.Hit(new Point(344,338))=="studio","finished decor");
        g.Clean=true;p.Shot("decor-aquarium");
        for(int frame=0;frame<tanks.Length;frame++)
        for(int i=0;i<DecorItem.All.Length;i++)
        for(int size=Ornament.MinSize;size<=Ornament.MaxSize;size++){
            var o=new Ornament{Kind=i,Size=size};
            if(o.Floor){
                o.Move(-999,170,frame);
                Assert(o.X==260 && ItemBox(o).Width==520 && ItemBox(o).Bottom>330,"sand spans tank");
                continue;
            }
            foreach(double x in new[]{-999,999})foreach(double y in new[]{-999,170,999}){
                o.Move(x,y,frame);
                Assert(Geo(tanks[frame]).FillContains(new Point(o.X,o.Y)) && o.Y>38 && o.Y<355,"grabbable after clipping");
                if(frame==0 && y==170)Assert(x<0?ItemBox(o).Left<17:ItemBox(o).Right>503,"wider sides");
            }
        }
        g=Garden.Start();g.Pearls=999;p=new Pool(null,g,"");p.Action("studio");
        int[] wk={0,24,13,4,20};
        double[] wx={37,449,83,407,457},wy={55,81,324,323,323};
        for(int i=0;i<wk.Length;i++){
            p.Action("sample"+wk[i]);p.trial.Move(wx[i],wy[i]);
            Assert(p.ItemAt(new Point(p.trial.X,p.trial.Y))==p.trial,"accessible preview");
            p.Action("placeItem");
        }
        p.ClearSelection();p.fx.Clear();p.Shot("decor-wide");
        Assert(p.Hit(new Point(37,55))=="waterArea" && p.Hit(new Point(450,380))=="finishDecor","studio controls clear of water");
        p.Action("cycleItem");Assert(p.focusItem==g.Ornaments[0],"cycle through hidden props");
        p.StudioKey(System.Windows.Input.Key.Right);Assert(p.focusItem.X>37,"nudge");
        for(int i=0;i<12;i++)p.Action("bigger");
        Assert(p.focusItem.Size==Ornament.MaxSize,"large prop");
        for(int i=0;i<16;i++)p.Action("smaller");
        Assert(p.focusItem.Size==Ornament.MinSize,"small prop");
        for(int group=0;group<5;group++)p.OrnamentRow(group);
        g=Garden.Start();g.Pearls=300;g.EquipLook(true,2,true);
        p=new Pool(null,g,"");p.Action("studio");
        int[] types={2,7,3,24,0,14,9,13,1,8,11,10,20,21,19};
        int[] sizes={5,2,1,3,1,3,1,1,2,0,1,0,-1,0,2};
        int[] locations={28,433,147,93,56,479,375,194,457,350,60,154,205,300,417};
        int[] ground={330,320,314,324,325,331,321,331,337,336,339,340,345,334,345};
        for(int i=0;i<types.Length;i++){
            var o=new Ornament{Kind=types[i],Size=sizes[i]};
            o.Move(locations[i],ground[i]-ItemBox(o).Height*.5,g.Tank);Assert(g.PlaceDecor(o),"reef placement");
        }
        p.Action("group3");p.Shot("decor-reef-edit");p.Action("finishDecor");
        g.Clean=true;p.t=1.3;p.Shot("decor-reef");
        for(int k=0;k<ornaments.Length;k++){
            var img=ornaments[k];
            int[] data=new int[img.PixelWidth*img.PixelHeight];
            img.CopyPixels(data,img.PixelWidth*4,0);
            Assert(img.IsFrozen && data.Count(px=>px<0)>data.Length/7 && (DecorItem.IsFloor(k) || data.Any(px=>px==0)),"cutout or sand "+k);
        }
        var arch=new Ornament{Kind=13,X=210,Y=240};
        var rock=new Ornament{Kind=10,X=210,Y=253};
        g.Ornaments.Add(rock);g.Ornaments.Add(arch);
        Assert(p.ItemAt(new Point(210,253))==rock,"reach through arch");
        g.Ornaments.Remove(arch);g.Ornaments.Remove(rock);
        g.Save(file);saved=Garden.Load(file,out message);
        Assert(saved.Ornaments[0].Size==5 && saved.Ornaments[0].X==g.Ornaments[0].X && saved.Ornaments.Count==types.Length,"enlarged reef reload");
    }

    // Large, neutral contact sheet used to review the painted sprites.
    void OrnamentRow(int group){
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen()){
            var bg=new LinearGradientBrush(Col("#F3FCFB"),Col("#D8F1EF"),90);
            dc.DrawRectangle(bg,null,new Rect(0,0,1100,224));
            var old=d;d=dc;
            try{
                for(int i=0;i<5;i++)OrnamentArt(group*5+i,110+i*220,114,2.08);
            }finally{d=old;}
        }
        var bmp=new RenderTargetBitmap(1100,224,96,96,PixelFormats.Pbgra32);
        bmp.Render(visual);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));
        using(var fs=File.Create(Path.Combine("check","ornament-row"+group+".png")))enc.Save(fs);
    }
}
