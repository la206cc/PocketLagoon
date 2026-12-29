from pathlib import Path
import shutil
P=Path(r'G:\Desktop\桌宠 鱼缸\CreatureAssets');trial=P/'IntegrationTrial';d=P/'ReleaseCandidate'
if d.exists():raise RuntimeError('Candidate directory already exists')
shutil.copytree(trial/'src',d/'src')
# Keep core trial diagnostics out of the release source; use original unchanged test file.
shutil.copy2(P.parent/'src'/'ReefChecks.cs',d/'src'/'ReefChecks.cs')
p=d/'src'/'CreatureAssetRenderer.cs';s=p.read_text('utf-8-sig')
a='''public static CreatureRuntime Read(string path){
            var a=new CreatureRuntime();a.Key=Path.GetFileNameWithoutExtension(path);
            using(var b=new BinaryReader(File.OpenRead(path))){'''
b='''public static CreatureRuntime Read(string path){
            string key=Path.GetFileNameWithoutExtension(path);
            string texture=Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(path)),"BaseColor",key+"_BC.png");
            return ReadStreams(File.OpenRead(path),File.OpenRead(texture),key);
        }
        public static CreatureRuntime ReadStreams(Stream mesh,Stream tex,string key){
            var a=new CreatureRuntime();a.Key=key;
            using(var b=new BinaryReader(mesh)){'''
assert a in s;s=s.replace(a,b)
a='''string texture=Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(path)),"BaseColor",a.Key+"_BC.png");
            using(var img=new Bitmap(texture))using(var bmp=new Bitmap(img.Width,img.Height,PixelFormat.Format32bppArgb)){'''
b='''using(tex)using(var img=new Bitmap(tex))using(var bmp=new Bitmap(img.Width,img.Height,PixelFormat.Format32bppArgb)){'''
assert a in s;s=s.replace(a,b)
a='''public static void ConfigureAssetTrial(string dir){lock(loadedAssets){assetRoot=Path.Combine(dir,"Runtime");loadedAssets.Clear();assetPreviewOnly=true;}}'''
b=a+'''
    public static void ConfigureEmbeddedAssets(){lock(loadedAssets){assetRoot=null;loadedAssets.Clear();assetPreviewOnly=true;}}'''
assert a in s;s=s.replace(a,b)
a='''var paths=Directory.GetFiles(assetRoot,prefix+"*.pgl");
            if(paths.Length!=1)throw new InvalidDataException("asset missing "+prefix);
            a=CreatureRuntime.Read(paths[0]);loadedAssets[id]=a;return a;'''
b='''if(assetRoot==null){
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
            loadedAssets[id]=a;return a;'''
assert a in s;s=s.replace(a,b)
# Test-only path still uses the explicit external directory; normal game uses its embedded resources.
a='''public static void AssetTrial(string folder,string output){
        ConfigureAssetTrial(folder);'''
b='''public static void AssetTrial(string folder,string output){
        if(folder=="embedded")ConfigureEmbeddedAssets();else ConfigureAssetTrial(folder);'''
assert a in s;s=s.replace(a,b)
p.write_text(s,encoding='utf8')
p=d/'src'/'Launch.cs';s=p.read_text('utf-8-sig').replace('AssemblyFileVersion("3.42.2.0")','AssemblyFileVersion("3.43.0.0")')
a='public static int Main(string[] args) {'; assert a in s;s=s.replace(a,a+'\n        FishRenderer.ConfigureEmbeddedAssets();')
p.write_text(s,encoding='utf8')
rsp=[]
for f in sorted((P/'Runtime').glob('*.pgl')):rsp.append('/resource:"..\\Runtime\\'+f.name+'",creature.'+f.name)
for f in sorted((P/'BaseColor').glob('*_BC.png')):rsp.append('/resource:"..\\BaseColor\\'+f.name+'",creature.'+f.name)
assert len(rsp)==122
(d/'creature_resources.rsp').write_text('\n'.join(rsp)+'\n',encoding='utf8')
build=(P.parent/'build.cmd').read_text('utf-8-sig');build=build.replace('%refs% %icon% src\\*.cs','@creature_resources.rsp %refs% %icon% src\\*.cs');assert '@creature_resources.rsp' in build
(d/'build.cmd').write_text(build,encoding='utf8')
print('ReleaseCandidate prepared, independent assets embedded',len(rsp))

