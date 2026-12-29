using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    // The foreground plane is also a hit-test plane: every pixel the player
    // cannot click through (mask alpha > 30) must hide the animals behind it.
    // A foreground texture may still blend with the water, but it must not
    // blend with a fish that sits behind it. Build the inverse visibility mask
    // used as an opacity mask around the animal/effect layer.
    const int FrontMaskW=520,FrontMaskH=366;
    byte[] frontMaskPixels;
    BitmapSource frontMaskBitmap;
    ImageBrush frontMaskBrush;
    string frontMaskSignature;
    BitmapSource FrontOcclusionMask(){
        var occluders=new List<Ornament>();
        var preview=panel==Studio?trial:null;
        bool swap=preview!=null && preview.Floor;
        if(swap && preview.Foreground)occluders.Add(preview);
        foreach(var o in g.Ornaments){
            if(o.Stored || !o.Foreground || (swap && o.Floor))continue;
            if(DisplayTank==g.Tank)occluders.Add(o);
            else{
                var copy=o.Copy();
                copy.Move(o.X,o.Y,DisplayTank,ContentScale);
                occluders.Add(copy);
            }
        }
        if(!swap && preview!=null && preview.Foreground)occluders.Add(preview);
        if(occluders.Count==0){
            frontMaskSignature=null;
            frontMaskBitmap=null;
            return null;
        }
        var sig=new StringBuilder();
        var inv=CultureInfo.InvariantCulture;
        sig.Append(ContentScale.ToString("R",inv)).Append('|')
           .Append(g.Tank).Append('|').Append(DisplayTank).Append(';');
        foreach(var o in occluders){
            sig.Append(o.Kind).Append('|')
               .Append(o.X.ToString("R",inv)).Append('|')
               .Append(o.Y.ToString("R",inv)).Append('|')
               .Append(o.Angle.ToString("R",inv)).Append('|')
               .Append(o.Size.ToString("R",inv)).Append('|')
               .Append(o.Flipped?'1':'0').Append('|')
               .Append(Flow(o).ToString("R",inv)).Append(';');
        }
        string key=sig.ToString();
        if(frontMaskBitmap!=null && key==frontMaskSignature)return frontMaskBitmap;
        if(frontMaskPixels==null)frontMaskPixels=new byte[FrontMaskW*FrontMaskH*4];
        var px=frontMaskPixels;
        // White with full alpha reveals the animal layer; lower alpha hides it.
        for(int i=0;i<px.Length;i+=4){
            px[i]=255;px[i+1]=255;px[i+2]=255;px[i+3]=255;
        }
        foreach(var o in occluders)MarkForegroundOccluder(o,px);
        var bitmap=BitmapSource.Create(FrontMaskW,FrontMaskH,96,96,PixelFormats.Bgra32,null,px,FrontMaskW*4);
        bitmap.Freeze();
        frontMaskSignature=key;
        frontMaskBitmap=bitmap;
        return bitmap;
    }
    static void HideBehindForeground(byte[] px,int x,int y,double hide){
        if(hide<=0 || x<0 || y<0 || x>=FrontMaskW || y>=FrontMaskH)return;
        if(hide>1)hide=1;
        byte reveal=(byte)Math.Round(255*(1-hide));
        int off=(y*FrontMaskW+x)*4+3;
        if(reveal<px[off])px[off]=reveal;
    }
    void MarkForegroundOccluder(Ornament o,byte[] px){
        var frame=ItemFrame(o,ContentScale);
        var box=ItemBox(o,ContentScale);
        double c=Cos(o.Radians),s=Sin(o.Radians);
        double cx=o.X,cy=o.Floor?frame.Top:o.Y;
        double w=frame.Width,h=frame.Height;
        if(o.Floor){
            // Painted sand has a soft upper edge. Fade the animal layer out
            // with that same ramp, reaching full occlusion where the bed is solid.
            int x0=0,x1=FrontMaskW-1;
            int y0=Math.Max(0,(int)Math.Floor(box.Top));
            int y1=Math.Min(FrontMaskH-1,(int)Math.Ceiling(box.Bottom));
            if(o.Angle!=0){y0=0;y1=FrontMaskH-1;}
            if(y1<y0)return;
            for(int y=y0;y<=y1;y++)
            for(int x=x0;x<=x1;x++){
                double dx=x+.5-cx,dy=y+.5-cy;
                double ly=dy*c-dx*s;
                double v=ly/h;
                if(v<=0)continue;
                double effective=255*Math.Min(1,v/.2);
                HideBehindForeground(px,x,y,Clamp((effective-5)/25,0,1));
            }
            return;
        }
        // Include the full sway of anchored plants at the top of their frame.
        double pad=h*.09+2;
        int bx0=Math.Max(0,(int)Math.Floor(box.Left-pad));
        int by0=Math.Max(0,(int)Math.Floor(box.Top-pad));
        int bx1=Math.Min(FrontMaskW-1,(int)Math.Ceiling(box.Right+pad));
        int by1=Math.Min(FrontMaskH-1,(int)Math.Ceiling(box.Bottom+pad));
        if(bx1<bx0 || by1<by0)return;
        var image=ornaments[o.Kind];
        int mw=image.PixelWidth,mh=image.PixelHeight;
        byte[] mask=ItemMask(o.Kind);
        double skew=Math.Tan(Flow(o)*4.8*Math.PI/180);
        for(int y=by0;y<=by1;y++)
        for(int x=bx0;x<=bx1;x++){
            double dx=x+.5-cx,dy=y+.5-cy;
            double lx=dx*c+dy*s,ly=dy*c-dx*s;
            double v=ly/h+.5;
            if(v<0 || v>=1)continue;
            double u=((o.Flipped?-lx:lx)-skew*(ly-h*.5))/w+.5;
            if(u<0 || u>=1)continue;
            int a=mask[(int)(v*mh)*mw+(int)(u*mw)];
            if(a<=5)continue;
            // The hit plane starts at alpha 30. Ramp across the soft fringe,
            // then hide the animals completely for every solid pixel.
            HideBehindForeground(px,x,y,(a-5)/25.0);
        }
    }
}
