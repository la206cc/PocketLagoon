from pathlib import Path
d=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets\IntegrationTrial\src')
def edit(name,a,b):
 p=d/name;s=p.read_text(encoding='utf-8-sig')
 assert a in s,(name,a[:60]);p.write_text(s.replace(a,b),encoding='utf8')
# Blend special animations on their actual gameplay age. These new arguments have defaults
# for static shop portraits and existing callers.
edit('RenderBatch.cs','headSide,expression;', 'headSide,expression,signatureAge;')
edit('RenderBatch.cs','stroke,bend,lid,expression);','stroke,bend,lid,expression,signatureAge);')
edit('RenderBatch.cs','double expression=0){','double expression=0,double signatureAge=-1){')
edit('RenderBatch.cs','lid=lid,expression=expression});','lid=lid,expression=expression,signatureAge=signatureAge});')
edit('FishModel.cs','double expression=0){','double expression=0,double signatureAge=-1){')
edit('FishModel.cs','stroke,bend,lid,expression))return;','stroke,bend,lid,expression,signatureAge))return;')
edit('Swimming.cs','s.F.Kind==49?TwinTurn(ShowAge(s)):s.Expression);','s.F.Kind==49?TwinTurn(ShowAge(s)):s.Expression, s.F.Kind>=32?ShowAge(s):s.F.Kind>=24 && s.F.Kind<32 && (t+s.F.Id*6.23)%23<=6?((t+s.F.Id*6.23)%23)/6:-1);')
edit('CreatureAssetRenderer.cs','double expression){\n        var a=','double expression,double signatureAge=-1){\n        var a=')
edit('CreatureAssetRenderer.cs','Camera(x,y,z,size,yaw,pitch,roll);outlinePending=true;','Camera(x,y,z,size,yaw,pitch,roll);outlinePending=true;assetTransparent=animal?k==0:k==52;if(assetTransparent)BeginBell(140);')
edit('CreatureAssetRenderer.cs','else if(expression>.08&&a.Signature!=null){overlay=a.Signature;wgt=(float)Sat(expression);}','else if(signatureAge>=0&&a.Signature!=null){overlay=a.Signature;wgt=(float)Sat(Math.Sin(Math.PI*signatureAge)*4);t=(float)Sat(signatureAge);}\n        else if(expression>.08&&a.Signature!=null){overlay=a.Signature;wgt=(float)Sat(expression);}')
edit('CreatureAssetRenderer.cs','AV[] assetVertices=new AV[0];','AV[] assetVertices=new AV[0];\n    bool assetTransparent;')
# Interpolate texels and retain alpha. Deferred compositing uses the same background the
# old renderer takes for a transparent jelly or skirt; each surface uses depth/picking.
edit('CreatureAssetRenderer.cs','int rgb=m.Pixels[ty*m.TexW+tx];int r=', '''float fu=uu*(m.TexW-1),fv=vv*(m.TexH-1);
                int x0t=Math.Max(0,Math.Min(m.TexW-1,(int)fu)),y0t=Math.Max(0,Math.Min(m.TexH-1,(int)fv)),x1t=Math.Min(m.TexW-1,x0t+1),y1t=Math.Min(m.TexH-1,y0t+1);
                float fx=fu-x0t,fy=fv-y0t;int q0=m.Pixels[y0t*m.TexW+x0t],q1=m.Pixels[y0t*m.TexW+x1t],q2=m.Pixels[y1t*m.TexW+x0t],q3=m.Pixels[y1t*m.TexW+x1t];
                int ar=ColorChannel(q0,q1,q2,q3,16,fx,fy),ag=ColorChannel(q0,q1,q2,q3,8,fx,fy),ab=ColorChannel(q0,q1,q2,q3,0,fx,fy),aa=ColorChannel(q0,q1,q2,q3,24,fx,fy);
                int rgb=(ar<<16)|(ag<<8)|ab;int r=''')
edit('CreatureAssetRenderer.cs','pixels[at]=unchecked((int)0xff000000)|(r<<16)|(g<<8)|bl;', '''if(assetTransparent&&aa<255&&below!=null&&x>=bx&&y>=by&&x<bx+bw&&(y-by)*bw+x-bx<below.Length){
                    int bg=below[(y-by)*bw+x-bx],iv=255-aa;
                    int pa=aa+((int)((uint)bg>>24)*iv+127)/255;
                    pixels[at]=(pa<<24)|((r*aa+((bg>>16)&255)*iv+127)/255<<16)|((g*aa+((bg>>8)&255)*iv+127)/255<<8)|((bl*aa+(bg&255)*iv+127)/255);
                }else pixels[at]=unchecked((int)0xff000000)|(r<<16)|(g<<8)|bl;''')
edit('CreatureAssetRenderer.cs','    public static void AssetTrial(','''    static int ColorChannel(int a,int b,int c,int d,int shift,float x,float y){
        float q0=((a>>shift)&255)*(1-x)+((b>>shift)&255)*x,q1=((c>>shift)&255)*(1-x)+((d>>shift)&255)*x;
        return Math.Max(0,Math.Min(255,(int)(q0*(1-y)+q1*y+.5f)));
    }
    public static void AssetTrial(''')
edit('Launch.cs','if(args.Length>0 && args[0]=="--asset-test" )','if(args.Length>0 && args[0]=="--asset-game-test"){FishRenderer.ConfigureAssetTrial(args[1]);Test();return 0;}\n        if(args.Length>0 && args[0]=="--asset-test" )')
print('Trial renderer and original gameplay cues linked')

