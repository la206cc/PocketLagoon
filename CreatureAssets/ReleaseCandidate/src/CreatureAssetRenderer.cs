// Isolated integration trial. The shipped game and its save files are untouched.
using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Media.Imaging;

internal sealed partial class FishRenderer {
    sealed class CreatureRuntime {
        public int Count, JointCount;
        public float Extent;
        public float[] Positions,Normals,Uv,Weights;
        public ushort[] Joints;
        public int[] Indices,Pixels;
        public int TexW,TexH;
        public readonly Dictionary<string,Clip> Clips=new Dictionary<string,Clip>();
        public string Key;
        public string Signature;
        public sealed class Clip { public float Length; public int Frames; public float[] Matrices; }
        static float[] Floats(BinaryReader b,int n){var x=new float[n];for(int i=0;i<n;i++)x[i]=b.ReadSingle();return x;}
        public static CreatureRuntime Read(string path){
            string key=Path.GetFileNameWithoutExtension(path);
            string texture=Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(path)),"BaseColor",key+"_BC.png");
            return ReadStreams(File.OpenRead(path),File.OpenRead(texture),key);
        }
        public static CreatureRuntime ReadStreams(Stream mesh,Stream tex,string key){
            var a=new CreatureRuntime();a.Key=key;
            using(var b=new BinaryReader(mesh)){
                if(new string(b.ReadChars(4))!="PGL1")throw new InvalidDataException("runtime magic");
                a.Count=b.ReadInt32();int ni=b.ReadInt32();a.Extent=b.ReadSingle();a.JointCount=b.ReadInt32();
                a.Positions=Floats(b,a.Count*3);a.Normals=Floats(b,a.Count*3);a.Uv=Floats(b,a.Count*2);a.Weights=Floats(b,a.Count*4);
                a.Joints=new ushort[a.Count*4];for(int i=0;i<a.Joints.Length;i++)a.Joints[i]=b.ReadUInt16();
                a.Indices=new int[ni];for(int i=0;i<ni;i++)a.Indices[i]=b.ReadInt32();
                int clips=b.ReadInt32();
                for(int i=0;i<clips;i++){
                    string name=System.Text.Encoding.UTF8.GetString(b.ReadBytes(b.ReadInt32()));
                    var c=new Clip();c.Length=b.ReadSingle();c.Frames=b.ReadInt32();c.Matrices=Floats(b,c.Frames*a.JointCount*12);a.Clips.Add(name,c);
                    if(!new[]{"Idle","Swim","Move","SwimFast","Glide","Greet","Happy","Eat","Blink","TurnLeft","TurnRight"}.Contains(name))a.Signature=name;
                }
                if(b.BaseStream.Position!=b.BaseStream.Length)throw new InvalidDataException("unexpected runtime tail");
            }
            using(tex)using(var img=new Bitmap(tex))using(var bmp=new Bitmap(img.Width,img.Height,PixelFormat.Format32bppArgb)){
                using(var gr=Graphics.FromImage(bmp))gr.DrawImageUnscaled(img,0,0);
                a.TexW=bmp.Width;a.TexH=bmp.Height;a.Pixels=new int[a.TexW*a.TexH];var data=bmp.LockBits(new Rectangle(0,0,a.TexW,a.TexH),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
                try{for(int y=0;y<a.TexH;y++)Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),a.Pixels,y*a.TexW,a.TexW);}finally{bmp.UnlockBits(data);}
            }
            return a;
        }
        public Clip Get(string name){Clip c;if(Clips.TryGetValue(name,out c))return c;return Clips.ContainsKey("Swim")?Clips["Swim"]:Clips["Idle"];}
    }
    static string assetRoot;
    static readonly Dictionary<int,CreatureRuntime> loadedAssets=new Dictionary<int,CreatureRuntime>();
    static bool assetPreviewOnly=false;
    public static void ConfigureAssetTrial(string dir){lock(loadedAssets){assetRoot=Path.Combine(dir,"Runtime");loadedAssets.Clear();assetPreviewOnly=true;}}
    public static void ConfigureEmbeddedAssets(){lock(loadedAssets){assetRoot=null;loadedAssets.Clear();assetPreviewOnly=true;}}
    static CreatureRuntime GetAsset(int k,bool animal){
        if(!assetPreviewOnly||animal||k==29||k==46||k==51)return null; // no approved new design for these current IDs
        int id=animal?1000+k:k;
        lock(loadedAssets){
            CreatureRuntime a;if(loadedAssets.TryGetValue(id,out a))return a;
            string prefix=animal?String.Format("P{0:00}_",k+1):String.Format("{0:00}_",k+1);
            if(assetRoot==null){
                var asm=System.Reflection.Assembly.GetExecutingAssembly();
                var matches=asm.GetManifestResourceNames().Where(n=>n.StartsWith("creature."+prefix,StringComparison.Ordinal)&&n.EndsWith(".pgl",StringComparison.Ordinal)).ToArray();
                if(matches.Length!=1)throw new InvalidDataException("embedded asset "+prefix);
                string key=matches[0].Substring("creature.".Length).Replace(".pgl","");
                a=CreatureRuntime.ReadStreams(asm.GetManifestResourceStream(matches[0]),asm.GetManifestResourceStream("creature."+key+"_BC.png"),key);
            }else{
                var paths=Directory.GetFiles(assetRoot,prefix+"*.pgl");
                if(paths.Length!=1)throw new InvalidDataException("asset missing "+prefix);
                a=CreatureRuntime.Read(paths[0]);
            }
            loadedAssets[id]=a;return a;
        }
    }
    struct AV {public float x,y,z,u,v,light;}
    AV[] assetVertices=new AV[0];
    bool assetTransparent;
    static readonly double[] assetDisplayScale={1,1,1,1,1,1,1,1,1.02,1.01,1,1,1.33,1.69,1.38,1.1,1.31,1.17,1,1.7,1.34,1.66,1.65,1.43,1.05,1.13,1,1,2.18,1.08,1.46,1.39,1.25,1.47,1.21,1,1,1.31,1,1,1.25,1.45,1,1.89,1,1,1.27,1.07,1,1,1.39,1.7,1.28};
    float[] assetMatrices=new float[0],assetOverlay=new float[0];
    static void SampleClip(CreatureRuntime a,CreatureRuntime.Clip clip,float normalized,float[] dst){
        int stride=a.JointCount*12;float f=Math.Max(0,Math.Min(1,normalized))*(clip.Frames-1);
        int k=(int)f,k2=Math.Min(k+1,clip.Frames-1);float t=f-k;int i=k*stride,j=k2*stride;
        for(int x=0;x<stride;x++)dst[x]=clip.Matrices[i+x]*(1-t)+clip.Matrices[j+x]*t;
    }
    static float Cycle(double phase){double x=phase/(2*Math.PI);return (float)(x-Math.Floor(x));}
    bool TryDrawCreature(int k,bool animal,double x,double y,double z,double size,double yaw,double pitch,double roll,double phase,bool happy,bool eating,double stroke,double bend,double lid,double expression,double signatureAge=-1){
        var a=GetAsset(k,animal);if(a==null)return false;
        Camera(x,y,z,size,yaw,pitch,roll);outlinePending=true;assetTransparent=animal?k==0:k==52;if(assetTransparent)BeginBell(140);
        if(assetVertices.Length<a.Count)assetVertices=new AV[a.Count];
        int stride=a.JointCount*12;if(assetMatrices.Length<stride){assetMatrices=new float[stride];assetOverlay=new float[stride];}
        var baseClip=a.Get(animal?"Idle":stroke<.25?"Idle":stroke<.43?"Glide":stroke>.88?"SwimFast":"Swim");
        float phase01=Cycle(phase);SampleClip(a,baseClip,phase01,assetMatrices);
        string overlay=null;float wgt=0,t=phase01;
        if(eating){overlay="Eat";wgt=1;}
        else if(lid>.12){overlay="Blink";wgt=(float)Sat(lid);t=.5f;}
        else if(happy){overlay=(k==11&&!animal&&a.Signature!=null)?a.Signature:"Happy";wgt=.85f;}
        else if(signatureAge>=0&&a.Signature!=null){overlay=a.Signature;wgt=(float)Sat(Math.Sin(Math.PI*signatureAge)*4);t=(float)Sat(signatureAge);}
        else if(expression>.08&&a.Signature!=null){overlay=a.Signature;wgt=(float)Sat(expression);}
        else if(animal&&expression>.08&&a.Signature!=null){overlay=a.Signature;wgt=(float)Sat(expression);}
        else if(Math.Abs(bend)>.22){overlay=bend>0?"TurnLeft":"TurnRight";wgt=(float)Sat(Math.Abs(bend));}
        if(overlay!=null){SampleClip(a,a.Get(overlay),t,assetOverlay);for(int i=0;i<stride;i++)assetMatrices[i]=assetMatrices[i]*(1-wgt)+assetOverlay[i]*wgt;}
        double worldScale=(animal?(k==6?86.0:k==7?82.0:64.0):(k==48?84.0:k==14||k==16||k==23?96.0:82.0)*assetDisplayScale[k])/Math.Max(.01,a.Extent);
        for(int v=0;v<a.Count;v++){
            int i=v*3,wi=v*4;float px=a.Positions[i],py=a.Positions[i+1],pz=a.Positions[i+2],nx=a.Normals[i],ny=a.Normals[i+1],nz=a.Normals[i+2];
            double sx=0,sy=0,sz=0,rx=0,ry=0,rz=0;
            for(int j=0;j<4;j++){
                float f=a.Weights[wi+j];if(f<=0)continue;int m=a.Joints[wi+j]*12;
                sx+=f*(assetMatrices[m]*px+assetMatrices[m+1]*py+assetMatrices[m+2]*pz+assetMatrices[m+3]);
                sy+=f*(assetMatrices[m+4]*px+assetMatrices[m+5]*py+assetMatrices[m+6]*pz+assetMatrices[m+7]);
                sz+=f*(assetMatrices[m+8]*px+assetMatrices[m+9]*py+assetMatrices[m+10]*pz+assetMatrices[m+11]);
                rx+=f*(assetMatrices[m]*nx+assetMatrices[m+1]*ny+assetMatrices[m+2]*nz);
                ry+=f*(assetMatrices[m+4]*nx+assetMatrices[m+5]*ny+assetMatrices[m+6]*nz);
                rz+=f*(assetMatrices[m+8]*nx+assetMatrices[m+9]*ny+assetMatrices[m+10]*nz);
            }
            V pos=Rotate(new V(sx*worldScale,sy*worldScale,sz*worldScale)),n=Rotate(new V(rx,ry,rz).Unit());
            double scale=mul/(1-pos.z*.00122);
            AV q;q.x=(float)(ox+pos.x*scale);q.y=(float)(oy-pos.y*scale);q.z=(float)(oz+pos.z*mul/density);
            q.u=a.Uv[v*2];q.v=a.Uv[v*2+1];double d=fishKeyX*n.x+fishKeyY*n.y+fishKeyZ*n.z;q.light=(float)(.77+.25*Sat((d+1)*.5)+.08*Smooth(.60,.94,n.z));assetVertices[v]=q;
        }
        int[] indices=a.Indices;
        for(int i=0;i<indices.Length;i+=3)RasterAsset(ref assetVertices[indices[i]],ref assetVertices[indices[i+1]],ref assetVertices[indices[i+2]],a);
        return true;
    }
    void RasterAsset(ref AV a,ref AV b,ref AV c,CreatureRuntime m){
        float x1=b.x-a.x,x2=c.x-a.x,y1=b.y-a.y,y2=c.y-a.y,area=x1*y2-y1*x2;
        if(area>=-.0001f)return; // glTF CCW front face projected through inverted screen Y
        int x0=Math.Max(0,(int)Math.Floor(Math.Min(a.x,Math.Min(b.x,c.x)))),y0=Math.Max(0,(int)Math.Floor(Math.Min(a.y,Math.Min(b.y,c.y))));
        int xmax=Math.Min(w-1,(int)Math.Ceiling(Math.Max(a.x,Math.Max(b.x,c.x)))),ymax=Math.Min(h-1,(int)Math.Ceiling(Math.Max(a.y,Math.Max(b.y,c.y))));
        if(xmax<x0||ymax<y0)return;Triangles++;
        float inv=1/area,ux=y2*inv,uy=-x2*inv,vx=-y1*inv,vy=x1*inv,dz1=b.z-a.z,dz2=c.z-a.z;
        for(int y=y0;y<=ymax;y++){
            float u=(x0-a.x)*ux+(y-a.y)*uy,v=(x0-a.x)*vx+(y-a.y)*vy;int at=y*w+x0;
            for(int x=x0;x<=xmax;x++,at++,u+=ux,v+=vx){
                if(u<-.0002f||v<-.0002f||u+v>1.0002f)continue;
                float z=a.z+dz1*u+dz2*v;if(z<depths[at])continue;
                if(depths[at]==0){bands[y/BandHeight].Include(x);if(touched!=null){if(used==touched.Length)Array.Resize(ref touched,used*2);touched[used++]=at;}}
                depths[at]=z;if(owners!=null)owners[at]=PickId;
                float t=1-u-v,uu=a.u*t+b.u*u+c.u*v,vv=a.v*t+b.v*u+c.v*v,light=a.light*t+b.light*u+c.light*v;
                int tx=Math.Max(0,Math.Min(m.TexW-1,(int)(uu*m.TexW))),ty=Math.Max(0,Math.Min(m.TexH-1,(int)(vv*m.TexH)));
                float fu=uu*(m.TexW-1),fv=vv*(m.TexH-1);
                int x0t=Math.Max(0,Math.Min(m.TexW-1,(int)fu)),y0t=Math.Max(0,Math.Min(m.TexH-1,(int)fv)),x1t=Math.Min(m.TexW-1,x0t+1),y1t=Math.Min(m.TexH-1,y0t+1);
                float fx=fu-x0t,fy=fv-y0t;int q0=m.Pixels[y0t*m.TexW+x0t],q1=m.Pixels[y0t*m.TexW+x1t],q2=m.Pixels[y1t*m.TexW+x0t],q3=m.Pixels[y1t*m.TexW+x1t];
                int ar=ColorChannel(q0,q1,q2,q3,16,fx,fy),ag=ColorChannel(q0,q1,q2,q3,8,fx,fy),ab=ColorChannel(q0,q1,q2,q3,0,fx,fy),aa=ColorChannel(q0,q1,q2,q3,24,fx,fy);
                int rgb=(ar<<16)|(ag<<8)|ab;int r=(int)Cap(((rgb>>16)&255)*light*tintR*(1-ambient)+hazeTint.x*ambient),g=(int)Cap(((rgb>>8)&255)*light*tintG*(1-ambient)+hazeTint.y*ambient),bl=(int)Cap((rgb&255)*light*tintB*(1-ambient)+hazeTint.z*ambient);
                if(assetTransparent&&aa<255&&below!=null&&x>=bx&&y>=by&&x<bx+bw&&(y-by)*bw+x-bx<below.Length){
                    int bg=below[(y-by)*bw+x-bx],iv=255-aa;
                    int pa=aa+((int)((uint)bg>>24)*iv+127)/255;
                    pixels[at]=(pa<<24)|((r*aa+((bg>>16)&255)*iv+127)/255<<16)|((g*aa+((bg>>8)&255)*iv+127)/255<<8)|((bl*aa+(bg&255)*iv+127)/255);
                }else pixels[at]=unchecked((int)0xff000000)|(r<<16)|(g<<8)|bl;
            }
        }
    }
    static int ColorChannel(int a,int b,int c,int d,int shift,float x,float y){
        float q0=((a>>shift)&255)*(1-x)+((b>>shift)&255)*x,q1=((c>>shift)&255)*(1-x)+((d>>shift)&255)*x;
        return Math.Max(0,Math.Min(255,(int)(q0*(1-y)+q1*y+.5f)));
    }
    public static void AssetMotionTrial(string folder,string output){
        ConfigureAssetTrial(folder);Directory.CreateDirectory(output);
        var r=new FishRenderer(640,480,1.5,true);
        for(int page=0;page<4;page++){
            string section=Path.Combine(output,String.Format("page{0}",page+1));Directory.CreateDirectory(section);
            for(int frame=0;frame<48;frame++){
                r.Clear();double t=frame/24.0;
                for(int tile=0;tile<16;tile++){
                    int id=page*16+tile;if(id>=61)continue;bool animal=id>=53;int k=animal?id-53:id;
                    double x=80+(tile%4)*160,y=60+(tile/4)*120,age=frame>=24?(frame-24)/23.0:-1;
                    double yaw=1.25+.12*Math.Sin(t*2+tile*.3);
                    r.PickId=(sbyte)(tile+1);
                    if(animal)r.QueueAnimal(k,x,y,20,.85,yaw,.05,0,t*4,frame>=24?Math.Sin(Math.PI*age):0,0);
                    else r.QueueFish(k,x,y,20,k==48?.65:.75,yaw,.04,0,t*4+tile*.5,frame>=24&&k<16,false,.65,.04,frame==19?.95:0,frame>=24?.75:0,age);
                }
                var pic=r.Frame();var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(pic));
                using(var f=File.Create(Path.Combine(section,String.Format("{0:00}.png",frame))))enc.Save(f);
            }
        }
    }
    public static void AssetTrial(string folder,string output){
        if(folder=="embedded")ConfigureEmbeddedAssets();else ConfigureAssetTrial(folder);
        Directory.CreateDirectory(output);
        var renderer=new FishRenderer(108,92,2,true);
        int successes=0;
        for(int k=0;k<61;k++){
            bool animal=k>=53;int i=animal?k-53:k;renderer.Clear();renderer.PickId=1;
            if(animal)renderer.Animal(i,54,46,20,1,1.12,.08,.05,2.5,.6);
            else renderer.Fish(i,54,46,20,1,1.12,.08,.05,2.5,true,false,.67,.1,0,.5);
            var pic=renderer.Frame();int[] data=new int[pic.PixelWidth*pic.PixelHeight];pic.CopyPixels(data,pic.PixelWidth*4,0);
            int alpha=data.Count(v=>(uint)v>0x01000000);if(alpha<80)throw new Exception("blank asset "+k);
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(pic));using(var f=File.Create(Path.Combine(output,String.Format("{0:00}.png",k))))enc.Save(f);
            successes++;
        }
        var front=new FishRenderer(196,156,1);
        using(var log=new StreamWriter(Path.Combine(output,"front_metrics.txt"))){
            for(int k=0;k<53;k++){
                front.Clear();front.Fish(k,98,78,95,k==48?2.5:1,0,0,0,1,false,false);
                var im=front.Frame();int[] stats=new int[196*156];im.CopyPixels(stats,196*4,0);
                int countFront=stats.Count(v=>v!=0);bool center=stats[78*196+98]!=0;
                front.Clear();front.Fish(k,98,78,0,1,1.57,0,0,1,false,false);im=front.Frame();im.CopyPixels(stats,196*4,0);
                log.WriteLine(k+" front="+countFront+" center="+center+" side="+stats.Count(v=>v!=0));
            }
        }
        var full=new FishRenderer(520,322,2,true);
        Stopwatch sw=Stopwatch.StartNew();int count=48,tri=0;
        for(int f=0;f<count;f++){
            full.Clear();for(int i=0;i<16;i++)full.QueueFish((i*3)%53,50+(i%5)*100,40+(i/5)*76,20,.88,1.1,.07,.02,f*.18+i*.38,false,false,.65,0,0,0);
            for(int i=0;i<8;i++)full.QueueAnimal(i,30+i*64,260,22,.7,1.1,0,0,f*.10+i,0,0);
            var pic=full.Frame();tri=full.Triangles;
            if(f==count-1){var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(pic));using(var file=File.Create(Path.Combine(output,"full_tank.png")))enc.Save(file);}
        }
        sw.Stop();
        File.WriteAllText(Path.Combine(output,"asset_test.txt"),"visible_assets="+successes+"\nnew_assets="+loadedAssets.Count+"\nlegacy_fallback="+(61-loadedAssets.Count)+"\nfull_tank_frames="+count+"\nfull_tank_ms="+sw.Elapsed.TotalMilliseconds+"\nmean_ms="+(sw.Elapsed.TotalMilliseconds/count)+"\ntriangles_last_frame="+tri);
    }
}

