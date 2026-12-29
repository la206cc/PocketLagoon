using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    void DragGrip(bool turn,double amount){
        Shot("grip-test");
        Point pos=Grip(Picked,turn);
        downKey=Hit(pos);
        Assert(downKey==(turn?"turnHandle":"sizeHandle") && StartItemDrag(downKey,pos),"pick grip");
        var origin=Pivot(Picked);
        Vector v=pos-origin;
        double a=amount*Math.PI/180;
        Point dest=turn?origin+new Vector(v.X*Cos(a)-v.Y*Sin(a),v.X*Sin(a)+v.Y*Cos(a)):
            Picked.Floor?pos+new Vector(0,-amount):origin+v*amount;
        MoveItem(dest);EndItemDrag(dest);
    }
    void CheckClippedGrips(){
        var viewport=new Rect(21,36,478,304);
        for(int k=0;k<DecorItem.All.Length;k++)
        for(int tankId=0;tankId<4;tankId++)
        foreach(int size in new[]{Ornament.MinSize,Ornament.MaxSize})
        for(int angle=-180;angle<180;angle+=15)
        for(int corner=0;corner<4;corner++){
            var o=new Ornament{Kind=k,Size=size,Angle=angle};
            o.Move(corner%2==0?0:520,corner<2?0:366,tankId);
            var resize=Grip(o,false);var spin=Grip(o,true);
            if(!o.Floor)for(int i=0;i<4;i++)
                Assert(viewport.Contains(corners[i]) && ClearOfCorners(corners[i],i,20) && (corners[i]-spin).Length>=35.99,"independent clipped grips "+k+" "+angle+" "+corner);
            if(!viewport.Contains(resize) || !viewport.Contains(spin) || (spin-resize).Length<35.99)
                throw new Exception("grips "+k+" tank "+tankId+" size "+size+" angle "+angle+" corner "+corner+" "+resize+" "+spin);
        }
    }
    static void CheckPlanes(){
        var g=Garden.Start();g.Pearls=200;
        var path=Path.GetFullPath("check/plane-save.xml");
        var p=new Pool(null,g,path);
        p.CheckClippedGrips();
        p.Action("studio");p.Action("sample25");p.Action("placeItem");
        var sand=p.focusItem;
        p.DragGrip(false,19);p.DragGrip(true,-8);
        Assert(sand.Size==1 && sand.Angle==-8,"slope and thickness");
        p.Shot("sand-grips");
        var a=new Ornament{Kind=11,X=225,Y=296};
        var b=new Ornament{Kind=11,X=225,Y=296,Foreground=true};
        var c=new Ornament{Kind=11,X=225,Y=296};
        var d=new Ornament{Kind=11,X=225,Y=296,Foreground=true};
        foreach(var o in new[]{a,b,c,d})Assert(g.PlaceDecor(o),"plane purchase");
        p.focusItem=sand;p.Action("raiseItem");
        Assert(g.Ornaments.Where(o=>!o.Foreground).SequenceEqual(new[]{a,sand,c}),"sand steps forward");
        p.Action("raiseItem");
        Assert(g.Ornaments.Where(o=>!o.Foreground).SequenceEqual(new[]{a,c,sand}) &&
            g.Ornaments.Where(o=>o.Foreground).SequenceEqual(new[]{b,d}),"step over opposite plane");
        p.Action("lowerItem");p.focusItem=d;p.Action("lowerItem");
        Assert(g.Ornaments.Where(o=>!o.Foreground).SequenceEqual(new[]{a,sand,c}) &&
            g.Ornaments.Where(o=>o.Foreground).SequenceEqual(new[]{d,b}),"independent planes");
        p.focusItem=sand;p.Action("foreground");p.Action("raiseItem");p.Action("raiseItem");
        Assert(g.Ornaments.Last(o=>o.Foreground)==sand,"sand over foreground");
        var spot=new Point(225,296);p.ClearSelection();
        Assert(p.ItemAt(spot)==sand && p.ItemAt(spot,sand)==b && p.ItemAt(spot,d)==c,"selection order");
        p.Action("sample2");p.trial.Move(185,196);
        for(int i=0;i<4;i++){
            p.trial.Angle=37;p.trial.Size=0;p.Shot("four-grips");
            Point pos=p.corners[i],origin=Pivot(p.trial);
            p.downKey=p.Hit(pos);
            Assert(p.downKey=="sizeHandle" && p.StartItemDrag(p.downKey,pos) && p.dragCorner==i,"grab corner "+i);
            p.EndItemDrag(origin+(pos-origin)*1.25);
            Assert(p.trial.Scale==1.25 && Pivot(p.trial)==origin && p.trial.Angle==37,"resize corner "+i);
        }
        p.trial.Angle=p.trial.Size=0;p.Shot("before-grip");
        Assert(p.Hit(new Point(249,588))=="foreground","switch in preview");
        p.Action("foreground");p.DragGrip(false,1.37);p.DragGrip(true,37);
        p.Action("mirror");p.Action("placeItem");var plant=p.focusItem;
        Assert(plant.Foreground && plant.Angle==37 && Math.Abs(plant.Scale-1.37)<.001,"free rescale and rotate");
        Assert(InFrame(plant,TurnPoint(plant,1,55)) && !InFrame(plant,TurnPoint(plant,55,1)),"oriented click frame");
        var copy=plant.Copy();copy.Angle=0;
        for(int x=-37;x<=37;x+=3)for(int y=-64;y<=64;y+=3){
            var flat=new Point(copy.X+x,copy.Y+y);
            Assert(p.SolidPixel(copy,flat)==p.SolidPixel(plant,TurnPoint(plant,x,y)),"rotated alpha");
        }
        p.Action("storeItem");p.Action("sample2");p.Action("placeItem");p.Action("finishDecor");
        var saved=Garden.ReadSnapshot(path);
        Assert(saved.Ornaments.Last().Angle==37 && saved.Ornaments.Last().Foreground &&
            saved.Ornaments.Last().Flipped && Math.Abs(saved.Ornaments.Last().Scale-1.37)<.001,"read transform");
        Assert(saved.Ornaments.Single(o=>o.Floor).Angle==-8 && saved.Ornaments.Single(o=>o.Floor).Foreground,"read sand");
        PreviewPlanes();
        ForegroundCoversAnimals();
    }
    static void PreviewPlanes(){
        var g=TestPair();g.Clean=true;g.Pearls=200;g.OwnedResidents=g.Residents=15;
        g.PlaceShell(341,289);
        g.PlaceDecor(new Ornament{Kind=25,Size=1,Angle=-6});
        g.PlaceDecor(new Ornament{Kind=26,X=461,Y=259,Size=1,Angle=5});
        g.PlaceDecor(new Ornament{Kind=0,X=65,Y=269,Size=1});
        g.PlaceDecor(new Ornament{Kind=9,X=103,Y=264,Size=1});
        g.PlaceDecor(new Ornament{Kind=5,X=443,Y=259,Size=1,Angle=18,Foreground=true});
        var rock=new Ornament{Kind=11,X=210,Y=261,Size=5,Angle=-16};
        g.PlaceDecor(rock);
        var p=new Pool(null,g,"");p.school[0].X=213;p.school[0].Y=232;p.school[0].Depth=24;
        p.school[1].X=300;p.school[1].Y=137;
        var spot=new Point(213,232);
        var view=new DrawingVisual();
        using(var dc=view.RenderOpen()){
            for(int i=0;i<2;i++){
                rock.Foreground=i>0;
                p.Shot(i==0?"decor-behind":"decor-in-front");
                Assert(p.SolidPixel(rock,spot),"opaque rock");
                Assert(p.Hit(spot)==(i==0?"fish":"water") && (p.FishAt(spot)!=null)==(i==0),"occlusion controls");
                var frame=new RenderTargetBitmap(650,458,120,120,PixelFormats.Pbgra32);
                frame.Render(p);
                dc.DrawImage(frame,new Rect(i*650,0,650,458));
            }
        }
        var proof=new RenderTargetBitmap(1300,458,96,96,PixelFormats.Pbgra32);
        proof.Render(view);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(proof));
        using(var file=File.Create("check/planes.png"))png.Save(file);
        p.Action("studio");p.focusItem=rock;p.shelf=2;p.Shot("decor-handles");
        p.ClosePanel();
        g.Tank=1;p.Shot("decor-round");
    }
    static byte[] ForegroundShot(Pool p,string name){
        // Exercise the cached water and glass desktop-layer path.
        p.layerBitmap=new RenderTargetBitmap(702,494,96,96,PixelFormats.Pbgra32);
        p.layerW=702;p.layerH=494;
        p.waterLayer=p.glassLayer=null;
        p.Shot(name);
        using(var stream=File.OpenRead(Path.GetFullPath("check/"+name+".png"))){
            var frame=BitmapFrame.Create(stream,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
            var pixels=new byte[1040*732*4];
            frame.CopyPixels(pixels,1040*4,0);
            return pixels;
        }
    }
    static int DecorAlphaAt(Ornament o,double flow,double content,double x,double y){
        if(o.Floor)return 0;
        var image=ornaments[o.Kind];var mask=ItemMask(o.Kind);
        var frame=ItemFrame(o,content);
        double c=Cos(o.Radians),s=Sin(o.Radians),dx=x-o.X,dy=y-o.Y;
        double lx=dx*c+dy*s,ly=dy*c-dx*s,h=frame.Height,w=frame.Width;
        double v=ly/h+.5;
        double u=((o.Flipped?-lx:lx)-Math.Tan(flow*4.8*Math.PI/180)*(ly-h*.5))/w+.5;
        if(u<0 || u>=1 || v<0 || v>=1)return 0;
        return mask[(int)(v*image.PixelHeight)*image.PixelWidth+(int)(u*image.PixelWidth)];
    }
    // A pixel inside a translucent leaf/branch that the click plane already
    // treats as solid. This is the case the old alpha blend let fish show through.
    static Point FindSemiSolid(Ornament o,double flow,double content){
        var box=ItemBox(o,content);
        for(int y=(int)Math.Ceiling(box.Top);y<box.Bottom;y++)
        for(int x=(int)Math.Ceiling(box.Left);x<box.Right;x++){
            var q=new Point(x+.5,y+.5);
            int a=DecorAlphaAt(o,flow,content,q.X,q.Y);
            if(a<80 || a>220)continue;
            bool solid=true;
            for(int dy=-2;dy<=2 && solid;dy++)for(int dx=-2;dx<=2;dx++)
                if(DecorAlphaAt(o,flow,content,q.X+dx,q.Y+dy)<31){solid=false;break;}
            if(solid)return q;
        }
        throw new Exception("semi-transparent solid pixel not found");
    }
    static void ForegroundCoversAnimals(){
        var g=TestPair();g.Clean=true;g.Pearls=300;g.Residents=g.OwnedResidents=63;g.BonusAt=g.Clock+100000;
        var rock=new Ornament{Kind=11,X=260,Y=226,Size=6};
        Assert(g.PlaceDecor(rock),"cover rock purchase");
        var p=new Pool(null,g,"");
        int maskW=ornaments[rock.Kind].PixelWidth,maskH=ornaments[rock.Kind].PixelHeight;
        byte[] mask=ItemMask(rock.Kind);
        double maskFrameW=rock.Scale*DecorItem.All[rock.Kind].Width*g.ContentScale;
        double maskFrameH=rock.Scale*DecorItem.All[rock.Kind].Height*g.ContentScale;
        Func<Point,bool> dense=delegate(Point q){
            double u=(q.X-rock.X)/maskFrameW+.5,v=(q.Y-rock.Y)/maskFrameH+.5;
            if(u<0 || u>=1 || v<0 || v>=1)return false;
            return mask[(int)(v*maskH)*maskW+(int)(u*maskW)]>=240;
        };
        var center=new Point(260,226);
        double nearest=double.MaxValue;Point spot=center;
        for(int y=170;y<=282;y+=2)for(int x=180;x<=340;x+=2){
            var q=new Point(x,y);
            if(dense(q) && (q-center).LengthSquared<nearest){spot=q;nearest=(q-center).LengthSquared;}
        }
        Assert(nearest<double.MaxValue,"opaque cover spot near the rock centre");
        double visitAge=2.5;
        p.visitor=16;p.visitDir=1;p.visitStart=p.t-visitAge;p.visitOrigin=spot;
        var blended=p.VisitorPoint();
        Point aimOrigin=spot+(spot-blended)/Math.Exp(-visitAge*1.45);
        p.visitOrigin=aimOrigin;
        Assert((p.VisitorPoint()-spot).Length<.05,"visitor aimed at the covered pixel");
        Point fxSpot=center;bool foundFx=false;
        for(int dy=-36;dy<=36 && !foundFx;dy+=6)for(int dx=-64;dx<=64;dx+=6){
            var q=new Point(center.X+dx,center.Y+dy);
            if((q-spot).Length>18 && dense(q)){fxSpot=q;foundFx=true;break;}
        }
        Assert(foundFx,"separate effect spot under the foreground ornament");
        Assert(dense(spot) && dense(fxSpot),"cover and effect spots are fully opaque");
        Point[] away={new Point(80,120),new Point(100,170),new Point(92,285),new Point(78,270),
            new Point(96,190),new Point(84,150),new Point(112,135)};
        Action<bool,bool> pose=delegate(bool front,bool present){
            rock.Foreground=front;
            p.fx.Clear();
            if(present){
                for(int n=0;n<p.school.Count;n++){
                    p.school[n].X=spot.X;p.school[n].Y=spot.Y;p.school[n].Vx=p.school[n].Vy=0;
                    p.school[n].Depth=22+n*6;
                }
                for(int k=0;k<6;k++){
                    var c=p.critters[k];c.X=spot.X;c.Y=spot.Y;c.Z=18+k*2;c.State=0;
                    c.Perch=null;c.Den=null;
                }
                g.PlaceShell(spot.X,spot.Y);
                p.visitor=16;p.visitOrigin=aimOrigin;p.visitDir=1;p.visitStart=p.t-visitAge;
                p.fx.Add(new Mote{X=fxSpot.X,Y=fxSpot.Y,Life=1,Max=1,Size=14,Type=2});
            }else{
                p.visitor=-1;
                for(int n=0;n<p.school.Count;n++){
                    p.school[n].X=away[n].X;p.school[n].Y=away[n].Y;p.school[n].Vx=p.school[n].Vy=0;
                }
                for(int k=0;k<6;k++){p.critters[k].X=away[k].X;p.critters[k].Y=away[k].Y;p.critters[k].Z=0;p.critters[k].State=0;}
                g.PlaceShell(away[2].X,away[2].Y);
            }
        };
        Func<string,byte[]> shot=delegate(string name){return ForegroundShot(p,name);};
        // The baseline must have the foreground ornament but no animals: the
        // previous version compared two frames that both still contained them.
        pose(true,false);byte[] covered=shot("foreground-cover");
        pose(false,true);byte[] behind=shot("foreground-behind");
        pose(true,true);byte[] hiddenShot=shot("foreground-hidden");
        int at=((int)Math.Round(spot.Y*2)*1040+(int)Math.Round(spot.X*2))*4;
        Func<byte[],int,int> difference=delegate(byte[] b,int off){
            return Math.Max(Math.Abs(b[off]-covered[off]),Math.Max(Math.Abs(b[off+1]-covered[off+1]),Math.Abs(b[off+2]-covered[off+2])));
        };
        int bodyBehind=difference(behind,at),bodyHidden=difference(hiddenShot,at);
        int fxAt=((int)Math.Round(fxSpot.Y*2)*1040+(int)Math.Round(fxSpot.X*2))*4;
        int fxBehind=difference(behind,fxAt),fxHidden=difference(hiddenShot,fxAt);
        File.WriteAllText(Path.GetFullPath("check/foreground.txt"),
            "body behind="+bodyBehind+" hidden="+bodyHidden+" effect behind="+fxBehind+" hidden="+fxHidden);
        Assert(bodyBehind>12 && bodyHidden<10,"foreground body occlusion: behind="+bodyBehind+" hidden="+bodyHidden);
        Assert(fxBehind>50 && fxHidden<20,"foreground effect occlusion: behind="+fxBehind+" hidden="+fxHidden);
        Assert(p.Hit(spot)=="water" && p.FishAt(spot)==null,"foreground blocks hits through its solid pixels");

        // Semi-transparent foreground pixels are still solid for clicks. They
        // must hide the fish completely, blending their own translucency with
        // the water rather than with the fish behind them.
        var g2=TestPair();g2.Clean=true;g2.Pearls=300;g2.Clock=0;g2.BonusAt=100000;
        var coral=new Ornament{Kind=7,X=260,Y=226,Size=2,Foreground=true};
        Assert(g2.PlaceDecor(coral),"semi-transparent foreground purchase");
        var p2=new Pool(null,g2,"");p2.t=2;
        var semi=FindSemiSolid(coral,p2.Flow(coral),p2.ContentScale);
        int semiAlpha=DecorAlphaAt(coral,p2.Flow(coral),p2.ContentScale,semi.X,semi.Y);
        Assert(semiAlpha>=80 && semiAlpha<=220,"sample lies in a translucent solid pixel");
        var fish=p2.school[0];
        fish.Size=1.1;fish.X=semi.X;fish.Y=semi.Y-(Sin(fish.Phase*.47+fish.F.Id)*2.75);
        fish.Vx=fish.Vy=fish.Vz=0;fish.Depth=10;fish.Turn=1.2;fish.Pitch=fish.Roll=0;
        p2.school[1].X=-500;p2.school[1].Y=-500;
        p2.thinking=null;p2.visitor=-1;p2.fx.Clear();
        coral.Foreground=false;byte[] semiBehind=ForegroundShot(p2,"foreground-semi-behind");
        coral.Foreground=true;byte[] semiFront=ForegroundShot(p2,"foreground-semi-front");
        fish.X=-500;fish.Y=-500;byte[] semiBase=ForegroundShot(p2,"foreground-semi-base");
        int semiAt=((int)Math.Round(semi.Y*2)*1040+(int)Math.Round(semi.X*2))*4;
        Func<byte[],int,int> semiDifference=delegate(byte[] b,int off){
            return Math.Max(Math.Abs(b[off]-semiBase[off]),Math.Max(Math.Abs(b[off+1]-semiBase[off+1]),Math.Abs(b[off+2]-semiBase[off+2])));
        };
        int fishBehindSemi=semiDifference(semiBehind,semiAt),fishHiddenSemi=semiDifference(semiFront,semiAt);
        File.AppendAllText(Path.GetFullPath("check/foreground.txt"),
            "\nsemi alpha="+semiAlpha+" behind="+fishBehindSemi+" hidden="+fishHiddenSemi);
        Assert(fishBehindSemi>12 && fishHiddenSemi<10,
            "translucent solid foreground blocks fish: alpha="+semiAlpha+" behind="+fishBehindSemi+" hidden="+fishHiddenSemi);
        Assert(p2.Hit(semi)=="water" && p2.FishAt(semi)==null,"render and hit use the same solid threshold");
    }
}
