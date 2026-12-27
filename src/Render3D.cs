using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// The same depth-buffered renderer feeds both the transparent desktop surface and WPF.
internal sealed partial class FishRenderer {
    const double PI=Math.PI;
    static double Sin(double x){return Math.Sin(x);}
    static double Cos(double x){return Math.Cos(x);}
    static double Sat(double x){return x<0?0:x>1?1:x;}
    static double Smooth(double a,double b,double x){double f=Sat((x-a)/(b-a));return f*f*(3-2*f);}
    struct V {
        public double x,y,z;
        public V(double x,double y,double z){this.x=x;this.y=y;this.z=z;}
        public static V operator +(V a,V b){return new V(a.x+b.x,a.y+b.y,a.z+b.z);}
        public static V operator -(V a,V b){return new V(a.x-b.x,a.y-b.y,a.z-b.z);}
        public static V operator *(V a,double b){return new V(a.x*b,a.y*b,a.z*b);}
        public V Unit(){return this*(1.0/Math.Sqrt(x*x+y*y+z*z+1e-18));}
        public V Cross(V b){return new V(y*b.z-z*b.y,z*b.x-x*b.z,x*b.y-y*b.x);}
    }
    static V RGB(int c){return new V(c>>16&255,c>>8&255,c&255);}
    static V Mix(V a,V b,double k){return a+(b-a)*k;}
    static V white=RGB(0xffffff);
    struct P {
        public float x,y,z,r,g,b;
    }
    readonly int w,h;
    readonly double density;
    readonly int[] pixels;
    readonly float[] depths;
    // Only the live tank needs picking. Store the owner of the winning
    // triangle, including fine details like fins and tentacles.
    readonly sbyte[] owners;
    public sbyte PickId;
    public int OwnerAt(double x,double y){
        int ix=(int)(x*density),iy=(int)(y*density);
        if(owners==null || x<0 || y<0 || ix>=w || iy>=h)return 0;
        return owners[iy*w+ix];
    }
    readonly WriteableBitmap picture;
    P[] vert=new P[4096];
    double ox,oy,oz,mul,ambient;
    // Camera-space illumination shared by fish and reef animals. The defaults
    // are the original warm rig so neutral thumbnails and direct renderer tests
    // keep their appearance.
    double fishKeyX=-.39,fishKeyY=.78,fishKeyZ=.44;
    double reefKeyX=-.42,reefKeyY=.73,reefKeyZ=.54;
    double reefSpecX=-.397,reefSpecY=.584,reefSpecZ=.708;
    double keyAmount=1,shadowAmount=1,highlightAmount=1,rimAmount=1,hazeDepth=.26;
    double tintR=1,tintG=1,tintB=1;
    V fishHighlight=new V(255,239,184),reefHighlight=new V(255,247,203);
    V reefRim=new V(150,237,255),hazeTint=new V(128,224,240);
    internal LightRig lightRig;
    V forward,up,side;
    public int Triangles;
    public FishRenderer(int width,int height,double resolution,bool picking=false)
        :this((int)Math.Ceiling(width*resolution),(int)Math.Ceiling(height*resolution),resolution,picking,false){}
    FishRenderer(int width,int height,double resolution,bool picking,bool worker) {
        density=resolution;
        w=width;h=height;
        pixels=new int[w*h];depths=new float[w*h];
        if(picking)owners=new sbyte[w*h];
        if(worker)touched=new int[32768];
        else picture=new WriteableBitmap(w,h,96,96,PixelFormats.Pbgra32,null);
    }
    internal void SetLighting(LightRig rig){
        if(rig==null)return;
        lightRig=rig;
        fishKeyX=rig.FishKeyX;fishKeyY=rig.FishKeyY;fishKeyZ=rig.FishKeyZ;
        reefKeyX=rig.ReefKeyX;reefKeyY=rig.ReefKeyY;reefKeyZ=rig.ReefKeyZ;
        reefSpecX=rig.ReefSpecX;reefSpecY=rig.ReefSpecY;reefSpecZ=rig.ReefSpecZ;
        keyAmount=rig.KeyAmount;shadowAmount=rig.ShadowAmount;
        highlightAmount=rig.HighlightAmount;rimAmount=rig.RimAmount;
        fishHighlight=new V(rig.FishHighlightR,rig.FishHighlightG,rig.FishHighlightB);
        reefHighlight=new V(rig.ReefHighlightR,rig.ReefHighlightG,rig.ReefHighlightB);
        reefRim=new V(rig.ReefRimR,rig.ReefRimG,rig.ReefRimB);
        hazeTint=new V(rig.HazeR,rig.HazeG,rig.HazeB);hazeDepth=rig.HazeDepth;
        tintR=rig.TintR;tintG=rig.TintG;tintB=rig.TintB;
    }
    public void Clear(){
        Array.Clear(pixels,0,pixels.Length);
        Array.Clear(depths,0,depths.Length);
        if(owners!=null)Array.Clear(owners,0,owners.Length);
        PickId=0;batchSize=0;
        Triangles=0;outlinePending=false;
    }
    public BitmapSource Frame(){
        FlushBatch();
        if(outlinePending)InkEdges();
        picture.WritePixels(new Int32Rect(0,0,w,h),outlinePending?paintedFrame:pixels,w*4,0);
        return picture;
    }
    V Rotate(V a){
        return new V(forward.x*a.x+up.x*a.y+side.x*a.z,
            forward.y*a.x+up.y*a.y+side.y*a.z,forward.z*a.x+up.z*a.y+side.z*a.z);
    }
    void Camera(double x,double y,double z,double size,double yaw,double pitch,double roll){
        ox=x*density-.5;oy=y*density-.5;oz=500+z;
        mul=density*size;
        ambient=Sat((10-z)/160)*hazeDepth;
        double s=Sin(yaw),c=Cos(yaw),p=Sin(pitch),q=Cos(pitch),u=Sin(roll),v=Cos(roll);
        forward=new V(s*q,p,c*q);
        up=new V(-s*p*v-c*u,q*v,-c*p*v+s*u);
        side=new V(-c*v+s*p*u,-q*u,s*v+c*p*u);
    }
    // A narrow local-colour contour along the visible silhouette and depth breaks.
    // It never extends past the mesh or touches the desktop background.
    bool outlinePending;
    int[] paintedFrame;
    void InkEdges(){
        if(paintedFrame==null)paintedFrame=new int[pixels.Length];
        Array.Copy(pixels,paintedFrame,pixels.Length);
        for(int y=1;y<h-1;y++){
            int end=(y+1)*w-1;
            for(int j=y*w+1;j<end;j++){
                int color=pixels[j];if((uint)color<0xff000000u)continue;
                float z=depths[j]-19;
                if(depths[j-1]>z && depths[j+1]>z && depths[j-w]>z && depths[j+w]>z)continue;
                int r=(color>>16)&255,g=(color>>8)&255,b=color&255;
                paintedFrame[j]=unchecked((int)0xff000000)|((r*7/10+16)<<16)|((g*6/10+20)<<8)|(b*7/10+28);
            }
        }
    }
    // Painted light bands with warm shadow colours. Only the eye gets catchlights.
    V PaintFish(V n,V c,int finish){
        if(finish==3)return c;
        if(reefAnimal)return ReefPaint(n,c,finish);
        if(finish==1){
            double shine=Smooth(.971,.993,-.215*n.x+.297*n.y+.930*n.z)
                +Smooth(.989,.999,.235*n.x-.191*n.y+.953*n.z);
            double iris=Smooth(.12,.49,-n.y)*Smooth(.15,.53,n.z);
            V eye=Mix(new V(43,31,57),new V(161,80,73),iris);
            return Mix(eye,white,Sat(shine));
        }
        double light=keyAmount*(fishKeyX*n.x+fishKeyY*n.y+fishKeyZ*n.z);
        double shadow=1-Smooth(-.16,.135,light),sun=Smooth(.53,.79,light);
        double rim=1-Smooth(.0,.32,n.z);
        double low=Sat(shadowAmount*(.22*(1-light)+.42*shadow+.42*rim*rimAmount));
        if(finish==2)low*=.82;
        // Hue-shift shadows instead of adding a white softbox reflection.
        V shade=new V(c.x*.76+23,c.y*.64+17,c.z*.80+31);
        V paint=Mix(c,shade,low);
        double warm=(finish==2?.19:.125)*sun*highlightAmount;
        return Mix(paint,fishHighlight,warm);
    }
    void Vertex(int i,V pt,V normal,V baseColor,int finish){
        if(!reefAnimal && pt.x<8)Flex(ref pt,ref normal);
        V pos=Rotate(pt),n=Rotate(normal);
        double perspective=1/(1-pos.z*.00122),f=perspective*mul;
        V ink=PaintFish(n,baseColor,finish);
        ink.x=Math.Min(255,ink.x*tintR);
        ink.y=Math.Min(255,ink.y*tintG);
        ink.z=Math.Min(255,ink.z*tintB);
        P painted;
        painted.x=(float)(ox+pos.x*f);painted.y=(float)(oy-pos.y*f);painted.z=(float)(oz+pos.z*mul/density);
        painted.r=(float)Math.Min(255,ink.x+(hazeTint.x-ink.x)*ambient);
        painted.g=(float)Math.Min(255,ink.y+(hazeTint.y-ink.y)*ambient);
        painted.b=(float)Math.Min(255,ink.z+(hazeTint.z-ink.z)*ambient);
        vert[i]=painted;
    }
    // Screen-space barycentric interpolation, with a shared Z buffer between fish.
    void Triangle(int i,int j,int k,int winding) {
        P a=vert[i],b=vert[j],c=vert[k];
        float x1=b.x-a.x,x2=c.x-a.x,y1=b.y-a.y,y2=c.y-a.y;
        float area=x1*y2-y1*x2;
        if(area*winding>0 || Math.Abs(area)<.0001f)return;
        int x0=(int)Math.Min(a.x,Math.Min(b.x,c.x)),y0=(int)Math.Min(a.y,Math.Min(b.y,c.y));
        int xmax=(int)Math.Max(a.x,Math.Max(b.x,c.x)),ymax=(int)Math.Max(a.y,Math.Max(b.y,c.y));
        if(xmax>=w)xmax=w-1;if(ymax>=h)ymax=h-1;
        if(x0<0)x0=0;if(y0<0)y0=0;
        if(xmax<x0 || ymax<y0)return;
        Triangles++;
        float inv=1/area,ux=y2*inv,uy=-x2*inv,vx=-y1*inv,vy=x1*inv;
        float dz1=b.z-a.z,dz2=c.z-a.z;
        for(int y=y0;y<=ymax;y++){
            float u=(x0-a.x)*ux+(y-a.y)*uy,v=(x0-a.x)*vx+(y-a.y)*vy;
            int index=y*w+x0;
            for(int x=x0;x<=xmax;x++,index++,u+=ux,v+=vx){
                if(u<-.0002f || v<-.0002f || u+v>1.0002f)continue;
                float z=a.z+dz1*u+dz2*v;
                if(z<depths[index])continue;
                if(touched!=null && depths[index]==0){
                    if(used==touched.Length)Array.Resize(ref touched,used*2);
                    touched[used++]=index;
                }
                depths[index]=z;
                if(owners!=null)owners[index]=PickId;
                float t=1-u-v;
                int r=(int)(a.r*t+b.r*u+c.r*v+.5f),g=(int)(a.g*t+b.g*u+c.g*v+.5f),bl=(int)(a.b*t+b.b*u+c.b*v+.5f);
                pixels[index]=veil>0?GlazePixel(x,y,r,g,bl):unchecked((int)0xff000000)|(r<<16)|(g<<8)|bl;
            }
        }
    }
    bool Facing(int i,int j,int k,int winding){
        P a=vert[i],b=vert[j],c=vert[k];
        float area=(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x);
        return area*winding<=0 && Math.Abs(area)>=.0001f;
    }
    void Grid(int rows,int columns,int winding=0,int offset=0){
        int step=columns+1;
        for(int row=0;row<rows;row++)for(int col=0;col<columns;col++){
            int j=row*step+col+offset;
            // Both triangles of a quad face the same way almost everywhere.
            // Check the first once, then only test the second when needed.
            if(Facing(j,j+1,j+step,winding)){
                Triangle(j,j+1,j+step,winding);Triangle(j+step,j+1,j+step+1,winding);
            }else if(Facing(j+step,j+1,j+step+1,winding))Triangle(j+step,j+1,j+step+1,winding);
        }
    }
    // Unit spheres are shared across all rigid parts. Each vertex has a real normal.
    static V[] MakeSphere(int lat,int lon){
        V[] unit=new V[(lat+1)*(lon+1)];
        int i=0;
        for(int a=0;a<=lat;a++)for(int b=0;b<=lon;b++){
            double polar=a*PI/lat,theta=b*2*PI/lon;
            unit[i++]=new V(Cos(polar),Sin(polar)*Sin(theta),Sin(polar)*Cos(theta));
        }
        return unit;
    }
    static readonly V[] fleck=MakeSphere(5,8),bead=MakeSphere(8,12),eyeBall=MakeSphere(16,24),lens=MakeSphere(36,52);
    void Oval(V center,V along,V across,V vertical,double a,double b,double c,V color,int finish=0){
        V[] unit=finish==1?(mul>2.5?lens:eyeBall):bead;
        if(reefAnimal){
            double radius=Math.Max(a,Math.Max(b,c));
            unit=radius>10 && mul>3?lens:radius>8 || (radius>2.7 && mul>3)?eyeBall:radius*mul<5?fleck:bead;
        }
        V va=along*a,vb=across*b,vc=vertical*c;
        V na=along*(1/a),nb=across*(1/b),nc=vertical*(1/c);
        V eyeNormal=vertical;
        if(finish==1){
            V camera=new V(forward.z,up.z,side.z);
            eyeNormal=(vertical*.32+camera*.68).Unit();
        }
        for(int j=0;j<unit.Length;j++){
            V s=unit[j];
            V point=center+va*s.x+vb*s.y+vc*s.z;
            V normal=finish==1?(along*s.x+across*s.y+eyeNormal*(1.65*s.z)).Unit():(na*s.x+nb*s.y+nc*s.z).Unit();
            Vertex(j,point,normal,color,finish);
        }
        V n=along.Cross(across);
        int wind=n.x*vertical.x+n.y*vertical.y+n.z*vertical.z>0?1:-1;
        if(unit==lens)Grid(36,52,wind);else if(unit==eyeBall)Grid(16,24,wind);else if(unit==fleck)Grid(5,8,wind);else Grid(8,12,wind);
    }
    static V X=new V(1,0,0),Y=new V(0,1,0),Z=new V(0,0,1);
    void Ball(V center,double radius,V color,int finish){
        Oval(center,X,Y,Z,radius,radius,radius,color,finish);
    }
    void Tube(V a,V b,double r0,double r1,V color,int finish){
        V axis=(b-a).Unit();
        V right=axis.Cross(Math.Abs(axis.y)<.9?Y:X).Unit(),top=right.Cross(axis);
        for(int j=0;j<=8;j++){
            V n=right*Cos(j*PI/4)+top*Sin(j*PI/4);
            Vertex(j,a+n*r0,n,color,finish);
            Vertex(9+j,b+n*r1,n,color,finish);
        }
        Grid(1,8);
    }
}
