using System;
using System.Collections.Generic;
using System.Linq;

// A saved snapshot of the scenery only: fish, pearls and other progress stay untouched.
public class DecorFavorite {
    public long Saved;
    public int Tank, Habitat, Light;
    public int OwnedLights=1;
    public bool SandLayer;
    public int OwnedSeas, OwnedFrames;
    public List<Ornament> Ornaments=new List<Ornament>();
}

public partial class Garden {
    public const int LightCount=5;
    public const int EnvironmentSlots=10;
    public static readonly int[] LightPrices={0,8,10,12,15};
    public int Light;
    // Bitmask of lights this save has bought. 暖阳 (0) is the free baseline.
    public int OwnedLights=1;
    public DecorFavorite[] EnvironmentFavorites=new DecorFavorite[EnvironmentSlots];

    public bool OwnLight(int k){return k>=0 && k<LightCount && (OwnedLights&(1<<k))!=0;}
    public bool EquipLight(int k,bool buy){
        if(k<0 || k>=LightCount)return false;
        if(!OwnLight(k)){
            if(!buy || Pearls<LightPrices[k])return false;
            Pearls-=LightPrices[k];
            OwnedLights|=1<<k;
        }
        Light=k;return true;
    }

    public int UsedEnvironmentSlots {get{return EnvironmentFavorites==null?0:EnvironmentFavorites.Count(f=>f!=null);}}

    public bool SaveEnvironment(int slot){
        if(slot<0 || slot>=EnvironmentSlots)return false;
        if(EnvironmentFavorites==null || EnvironmentFavorites.Length!=EnvironmentSlots)
            Array.Resize(ref EnvironmentFavorites,EnvironmentSlots);
        var f=new DecorFavorite{
            Saved=DateTime.UtcNow.Ticks,Tank=Tank,Habitat=Habitat,Light=Light,OwnedLights=OwnedLights,
            SandLayer=SandLayer,OwnedSeas=OwnedSeas,OwnedFrames=OwnedFrames
        };
        if(Ornaments!=null)foreach(var o in Ornaments)if(o!=null)f.Ornaments.Add(o.Copy());
        EnvironmentFavorites[slot]=f;
        return true;
    }

    public bool UseEnvironment(int slot){
        if(EnvironmentFavorites==null || slot<0 || slot>=EnvironmentFavorites.Length)return false;
        var f=EnvironmentFavorites[slot];
        if(f==null)return false;
        Tank=Math.Max(0,Math.Min(FramePrices.Length-1,f.Tank));
        Habitat=Math.Max(0,Math.Min(SeaPrices.Length-1,f.Habitat));
        Light=Math.Max(0,Math.Min(LightCount-1,f.Light));
        OwnedLights=(OwnedLights|OwnedLightsForFavorite(f))&((1<<LightCount)-1);
        SandLayer=f.SandLayer;
        OwnedSeas|=f.OwnedSeas;
        OwnedFrames|=f.OwnedFrames;
        Ornaments=f.Ornaments==null?new List<Ornament>():
            f.Ornaments.Where(o=>o!=null).Select(o=>o.Copy()).ToList();
        RestoreDecor();
        return true;
    }

    static int OwnedLightsForFavorite(DecorFavorite f){
        int valid=Math.Max(0,Math.Min(LightCount-1,f.Light));
        int mask=(1<<LightCount)-1;
        return (f.OwnedLights|1|(1<<valid))&mask;
    }

    void RestoreFavorites(){
        if(EnvironmentFavorites==null)EnvironmentFavorites=new DecorFavorite[EnvironmentSlots];
        if(EnvironmentFavorites.Length!=EnvironmentSlots)
            Array.Resize(ref EnvironmentFavorites,EnvironmentSlots);
        if(Light<0 || Light>=LightCount)Light=0;
        foreach(var f in EnvironmentFavorites){
            if(f==null)continue;
            if(f.Tank<0 || f.Tank>=FramePrices.Length)f.Tank=0;
            if(f.Habitat<0 || f.Habitat>=SeaPrices.Length)f.Habitat=0;
            if(f.Light<0 || f.Light>=LightCount)f.Light=0;
            if(f.Ornaments==null)f.Ornaments=new List<Ornament>();
            f.Ornaments.RemoveAll(o=>o==null || o.Kind<0 || o.Kind>=DecorItem.All.Length);
            f.OwnedSeas|=FreeSeas|(1<<f.Habitat);
            f.OwnedFrames|=1|(1<<f.Tank);
            f.OwnedLights=OwnedLightsForFavorite(f);
            foreach(var o in f.Ornaments){
                o.Angle=Ornament.Normalize(o.Angle);
                o.Size=double.IsNaN(o.Size)||double.IsInfinity(o.Size)?0:
                    Math.Max(Ornament.MinSize,Math.Min(Ornament.MaxSize,o.Size));
                o.X=double.IsNaN(o.X)||double.IsInfinity(o.X)?260:o.X;
                o.Y=double.IsNaN(o.Y)||double.IsInfinity(o.Y)?260:o.Y;
                o.Move(o.X,o.Y,f.Tank);
            }
        }
    }
}
