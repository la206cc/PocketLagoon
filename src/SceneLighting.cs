using System;

// Lighting a 3D animal by its normals is what separates a real light from a
// tinted illustration. The rigs below keep the same coat patterns and painted
// outlines, but move the key light, highlight colour and water haze together.
public sealed class LightRig {
    public double FishKeyX=-.39,FishKeyY=.78,FishKeyZ=.44;
    public double ReefKeyX=-.42,ReefKeyY=.73,ReefKeyZ=.54;
    public double ReefSpecX=-.397,ReefSpecY=.584,ReefSpecZ=.708;
    public double KeyAmount=1,ShadowAmount=1,HighlightAmount=1,RimAmount=1;
    public double FishHighlightR=255,FishHighlightG=239,FishHighlightB=184;
    public double ReefHighlightR=255,ReefHighlightG=247,ReefHighlightB=203;
    public double ReefRimR=150,ReefRimG=237,ReefRimB=255;
    public double HazeR=128,HazeG=224,HazeB=240,HazeDepth=.26;
    // Water-coloured ambient light multiplies the animal colour before the
    // key highlight and depth haze are added. 1,1,1 is the warm default.
    public double TintR=1,TintG=1,TintB=1;
}

public static class LightingRigs {
    static readonly LightRig[] rigs={
        // 暖阳: the original warm high-front key. Defaults are intentionally
        // unchanged so existing thumbnails and neutral previews keep their look.
        new LightRig(),
        // 月光: cool silver-blue light from high above, deeper opposite side.
        new LightRig{
            FishKeyX=-.15,FishKeyY=.87,FishKeyZ=.47,
            ReefKeyX=-.18,ReefKeyY=.82,ReefKeyZ=.54,
            ReefSpecX=-.16,ReefSpecY=.72,ReefSpecZ=.67,
            KeyAmount=1.06,ShadowAmount=1.40,HighlightAmount=1.22,RimAmount=1.10,
            FishHighlightR=205,FishHighlightG=228,FishHighlightB=255,
            ReefHighlightR=212,ReefHighlightG=234,ReefHighlightB=255,
            ReefRimR=168,ReefRimG=214,ReefRimB=255,
            HazeR=142,HazeG=198,HazeB=238,HazeDepth=.28,
            TintR=.88,TintG=.95,TintB=1.06
        },
        // 极光: a soft mint/teal top light with a cooler rim.
        new LightRig{
            FishKeyX=-.24,FishKeyY=.82,FishKeyZ=.52,
            ReefKeyX=-.27,ReefKeyY=.79,ReefKeyZ=.55,
            ReefSpecX=-.25,ReefSpecY=.68,ReefSpecZ=.69,
            KeyAmount=1.0,ShadowAmount=1.08,HighlightAmount=1.0,RimAmount=1.0,
            FishHighlightR=172,FishHighlightG=242,FishHighlightB=218,
            ReefHighlightR=180,ReefHighlightG=244,ReefHighlightB=224,
            ReefRimR=152,ReefRimG=238,ReefRimB=219,
            HazeR=116,HazeG=214,HazeB=222,HazeDepth=.27,
            TintR=.94,TintG=1.02,TintB=1.01
        },
        // 星海: a crisp, dim blue night with stronger contrast and blue haze.
        new LightRig{
            FishKeyX=-.08,FishKeyY=.84,FishKeyZ=.54,
            ReefKeyX=-.10,ReefKeyY=.81,ReefKeyZ=.58,
            ReefSpecX=-.08,ReefSpecY=.70,ReefSpecZ=.71,
            KeyAmount=.98,ShadowAmount=1.25,HighlightAmount=.92,RimAmount=1.04,
            FishHighlightR=182,FishHighlightG=208,FishHighlightB=255,
            ReefHighlightR=197,ReefHighlightG=220,ReefHighlightB=255,
            ReefRimR=160,ReefRimG=200,ReefRimB=255,
            HazeR=96,HazeG=151,HazeB=214,HazeDepth=.31,
            TintR=.82,TintG=.91,TintB=1.08
        },
        // 霓虹: a more saturated rose key with a vivid aqua rim, still soft.
        new LightRig{
            FishKeyX=.28,FishKeyY=.73,FishKeyZ=.62,
            ReefKeyX=.22,ReefKeyY=.76,ReefKeyZ=.61,
            ReefSpecX=.20,ReefSpecY=.64,ReefSpecZ=.74,
            KeyAmount=1.05,ShadowAmount=1.02,HighlightAmount=1.28,RimAmount=1.25,
            FishHighlightR=255,FishHighlightG=140,FishHighlightB=225,
            ReefHighlightR=255,ReefHighlightG=158,ReefHighlightB=220,
            ReefRimR=92,ReefRimG=238,ReefRimB=255,
            HazeR=156,HazeG=164,HazeB=244,HazeDepth=.26,
            TintR=1.08,TintG=.86,TintB=1.04
        }
    };
    public static LightRig For(int light){
        if(light<0 || light>=rigs.Length)return rigs[0];
        return rigs[light];
    }
}
