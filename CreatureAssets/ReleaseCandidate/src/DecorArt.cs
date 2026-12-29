using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pool {
    static BitmapSource ReadArt(string name){
        using(var stream=typeof(Pool).Assembly.GetManifestResourceStream(name)){
            var source=BitmapFrame.Create(stream,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
            var bitmap=new FormatConvertedBitmap(source,PixelFormats.Pbgra32,null,0);
            bitmap.Freeze();return bitmap;
        }
    }
    // No objects are baked into the water. Only the colour and the light
    // change when the player switches themes.
    static readonly string[] waterTints={
        "#47F2EC/#0DC5EE/#0599E3/#1375C2","#FFC5DE/#F29CDE/#B094F6/#7369D6",
        "#28C6ED/#0966D7/#1239BC/#201D81","#A7F89E/#24D7AB/#0AA897/#087F85",
        "#9FF6CC/#36E2E9/#12B1E9/#107DB9","#B0FFF0/#5BE7EC/#32B5E0/#4A91C4"
    };
    readonly DrawingImage[,] seas=new DrawingImage[waterTints.Length,Garden.LightCount];
    ImageSource WaterScene(int theme,int style=0){
        if(seas[theme,style]!=null)return seas[theme,style];
        var group=new DrawingGroup();var outer=d;
        try{using(d=group.Open()){
            d.PushClip(new RectangleGeometry(new Rect(0,0,506,315)));
            R(0,0,506,315,0,waterTints[theme]);
            // Grade only the water, so dark environments retain the colours of the fish and props.
            if(style>0)R(0,0,506,315,0,waterGrade[style]);
            if(style==0 && theme==Garden.Sand)E(242,72,350,210,"*#60FAFFD0/#00B2FFF7");
            else if(style==0){
                E(271,12,255,246,theme==2?"~#A551FFFF/#0000DAFF":"~#96FFFEDF/#00FAFFFF");
                for(int j=-5;j<=5;j++){
                    T(263+j*24,-18);A(-j*5.6);
                    G("M0,0 L14,0 L25,225 L-10,225 Z",j%3==0?"#30FFFFEC/#00FFFFFF":"#15FFFFFF/#00FFFFFF");Pop(2);
                }
            }
            Pop();
        }}finally{d=outer;}
        group.Freeze();var img=new DrawingImage(group);img.Freeze();return seas[theme,style]=img;
    }
    static BitmapSource Cut(BitmapSource source,int x,int y,int right,int bottom){
        var part=new CroppedBitmap(source,new Int32Rect(x,y,right-x,bottom-y));
        part.Freeze();return part;
    }
    // Pixel bounds in the painted atlas, in permanent catalogue order.
    static readonly BitmapSource[] ornaments=SliceArt();
    static BitmapSource[] SliceArt(){
        var atlas=ReadArt("ornaments.png");
        int[,] edges={
            {20,30,232,243},{270,42,483,241},{528,12,717,245},{772,28,969,244},{1006,60,1236,240},
            {12,275,240,490},{267,276,477,487},{502,280,738,485},{754,284,985,486},{1006,270,1231,488},
            {14,562,231,715},{254,540,493,720},{512,530,732,724},{746,528,998,722},{1014,516,1241,723},
            {60,760,189,971},{268,762,475,968},{514,784,727,963},{764,759,961,965},{1016,746,1229,968},
            {9,1008,237,1221},{262,1002,491,1225},{517,992,673,1231},{739,1006,971,1231},{992,988,1247,1229}
        };
        var result=new BitmapSource[DecorItem.All.Length];
        for(int i=0;i<edges.GetLength(0);i++)
            result[i]=Cut(atlas,edges[i,0],edges[i,1],edges[i,2],edges[i,3]);
        var sand=ReadArt("ground.png");
        int[] top={94,285,473,661,853},bottom={214,401,590,777,969};
        for(int i=0;i<5;i++)result[25+i*5]=Cut(sand,0,top[i],1536,bottom[i]);
        var a=ReadArt("nature.png");var b=ReadArt("relics.png");var c=ReadArt("extra.png");
        result[26]=Cut(a,15,74,403,355);result[27]=Cut(a,442,95,812,354);
        result[28]=Cut(a,856,64,1233,353);result[29]=Cut(c,24,336,825,737);
        result[31]=Cut(a,15,443,413,820);result[32]=Cut(a,450,491,778,775);
        result[33]=Cut(a,840,465,1235,788);result[34]=Cut(b,839,862,1240,1214);
        result[36]=Cut(a,14,872,398,1213);result[37]=Cut(a,449,869,793,1223);
        result[38]=Cut(a,874,901,1221,1209);result[39]=Cut(c,876,158,1745,749);
        result[41]=Cut(b,36,26,373,408);result[42]=Cut(b,436,22,806,399);
        result[43]=Cut(b,871,29,1222,398);result[44]=Cut(b,412,862,811,1218);
        result[46]=Cut(b,19,427,402,830);result[47]=Cut(b,436,433,761,821);
        result[48]=Cut(b,845,536,1226,753);result[49]=Cut(b,69,856,369,1216);
        return result;
    }
    // Continue a sloping bed beyond the bottom corners by reflecting the
    // painted texture. Its visible ridge still has the same 20% soft edge.
    void SlopedSand(Ornament o,Rect frame){
        A(o.Angle,o.X,frame.Top);
        T(o.X,frame.Top);
        if(o.Flipped)S(-1,1);
        var texture=new ImageBrush(ornaments[o.Kind]){
            ViewportUnits=BrushMappingMode.Absolute,
            Viewport=new Rect(-260,0,520,frame.Height),
            TileMode=TileMode.FlipXY,Stretch=Stretch.Fill
        };
        var mask=new LinearGradientBrush(Colors.Transparent,Colors.White,new Point(0,0),new Point(0,.2*frame.Height)){
            MappingMode=BrushMappingMode.Absolute
        };
        d.PushOpacityMask(mask);
        d.DrawRectangle(texture,null,new Rect(-460,0,920,560));
        Pop(o.Flipped?4:3);
    }
    void SandArt(int kind,Rect rect,bool flip){
        if(flip){T(rect.X+rect.Width,rect.Y);S(-1,1);rect=new Rect(0,0,rect.Width,rect.Height);}
        d.PushOpacityMask(B("#00FFFFFF/#FFFFFFFF/#FFFFFFFF/#FFFFFFFF/#FFFFFFFF/#FFFFFFFF"));
        d.DrawImage(ornaments[kind],rect);
        Pop(flip?3:1);
    }
    void OrnamentArt(int kind,double x,double y,double scale,bool flip=false,double flow=0){
        var item=DecorItem.All[kind];
        double w=item.Width*scale,h=item.Height*scale;
        T(x,y);if(flip)S(-1,1);
        // Bend around the base. The editor always uses the rest pose.
        if(flow!=0)d.PushTransform(new SkewTransform(flow*4.8,0,0,h/2));
        d.DrawImage(ornaments[kind],new Rect(-w/2,-h/2,w,h));
        Pop(1+(flip?1:0)+(flow!=0?1:0));
    }
}



