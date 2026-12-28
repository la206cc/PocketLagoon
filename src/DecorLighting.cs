using System;
using System.Windows;
using System.Windows.Media;

public partial class Pool {
    const int LightingShelf=10;
    static readonly string[] lightNames={"暖阳","月光","极光","星海","霓虹"};
    static readonly string[] lightNotes={
        "金色日光从上方洒进水里","银蓝月辉柔和地铺在水面","绿紫色柔光在水里缓缓流动","深蓝夜色里浮着细碎星点","粉蓝柔光慢慢呼吸"
    };
    static readonly string[] waterGrade={
        null,
        "#92669ECD/#AE204885/#BD101D50",
        "#AB0D4364/#931D4679/#AB301954",
        "#D0151C55/#CD0C1C52/#DF080C30",
        "#C02F105D/#B33D1268/#CF0A1040"
    };

    void DrawLighting(){
        DrawLightEffect(DisplayLight,new Rect(0,0,520,368),g.Quiet?0:t);
    }
    // A very light atmospheric glaze over the animals and front ornaments.
    // The substantial lighting is in LightingRigs (3D normals) and behind the
    // fish; this only keeps foreground elements in the same colour climate.
    void DrawLightingWrap(){
        switch(DisplayLight){
            case 0:R(0,8,520,124,0,"#10FFE8B0/#00FFE8B0");break;
            case 1:
                R(0,8,520,354,0,"#0E15457A/#00132E52");
                R(0,8,520,130,0,"#16D6EEFF/#00D6EEFF");
                R(0,210,520,152,0,"#00081734/#2C081734");break;
            case 2:
                R(0,8,520,354,0,"#0E0C334E/#00101F3A");
                R(0,8,520,120,0,"#0C8FE6C0/#008FE6C0");break;
            case 3:
                R(0,8,520,354,0,"#1612264C/#000B1934");
                R(0,8,520,112,0,"#0C9FC8FF/#009FC8FF");break;
            default:
                R(0,8,520,354,0,"#10110F26/#000B1630");
                R(0,8,520,140,0,"#18FF3F9F/#00FF3F9F");
                R(0,220,520,142,0,"#000B1830/#240B1830");break;
        }
    }
    void LightPreview(int style,Rect r){
        d.PushClip(new RectangleGeometry(new Rect(r.X,r.Y,r.Width,r.Height),10,10));
        d.DrawImage(WaterScene(DisplayHabitat,style),r);
        DrawLightEffect(style,r,style*0.9);
        Pop();
    }
    // Broad ambient fields only. The visible light on fish and reef animals is
    // computed per vertex in FishRenderer; this layer is the water's share of
    // that environment and doubles as the catalogue preview.
    void DrawLightEffect(int style,Rect area,double tm){
        T(area.X,area.Y);S(area.Width/520.0,area.Height/368.0);
        switch(style){
            case 0:
                // Warm high-key daylight: a broad golden key from the upper
                // right and a little bounce from the sand. No painted beams.
                R(0,8,520,354,0,"#1CFFD991/#00FFE3A4");
                R(0,8,520,142,0,"#28FFE8B0/#00FFE8B0");
                E(365+Sin(tm*.22)*19,34,265,169,"~#72FFD47C/#00FFD27C");
                E(248+Sin(tm*.32)*38,310,182,39,"~#32FFDF91/#00FFDF91");
                E(396,24,124,94,"~#3CFFF3C4/#00FFE6AE");
                E(82,322,220,100,"~#22FFD18A/#00FFD18A");
                for(int i=0;i<6;i++){
                    double x=118+(i*101)%290+Sin(tm*.24+i)*12;
                    double y=70+(i*47)%190+Sin(tm*.30+i*1.7)*7;
                    double a=.12+.12*(.5+.5*Sin(tm*.8+i*1.4));
                    double r=2.1+(i%3)*.8;
                    d.DrawEllipse(Fade("~#58FFE7B0/#00FFE3A0",a),null,new Point(x,y),r,r);
                }
                break;
            case 1:
                // Moonlight is top-lit water only: no bright spot or moon
                // medallion at the upper right. Light top, deeper cool bottom.
                R(0,8,520,354,0,"#261E4F80/#0017355A");
                R(0,8,520,170,0,"#4AD8F0FF/#00CFEAFF");
                E(221+Sin(tm*.21)*24,31,203,164,"~#65D9F7FF/#00B0D7FF");
                E(190+Sin(tm*.32)*36,304,127,26,"~#3077CFFF/#0077CFFF");
                R(0,210,520,152,0,"#0006122C/#5C06122C");
                for(int i=0;i<5;i++){
                    double x=148+(i*97)%304+Sin(tm*.20+i)*10;
                    double y=76+(i*53)%186+Sin(tm*.28+i*1.7)*6;
                    double a=.12+.12*(.5+.5*Sin(tm*.8+i*1.4));
                    double r=2.2+(i%3)*.9;
                    d.DrawEllipse(Fade("~#66E8F4FF/#00E8F4FF",a),null,new Point(x,y),r,r);
                }
                break;
            case 2:
                // Aurora as drifting ambient light in two cool colours, not
                // outlined ribbons. It is distinct from neon's rose/blue.
                R(0,8,520,354,0,"#1C0C334E/#00101F3A");
                R(0,8,520,140,0,"#1C8FE6C0/#008FE6C0");
                double sway=Sin(tm*.22)*32;
                T(sway,Sin(tm*.36)*9);A(-14,260,80);
                E(174,46,226,62,"~#AD68FFB8/#5381FEDA/#0076FFD6");
                E(314,98,206,52,"~#8EA58AFF/#00BB7EFF");
                Pop(2);
                E(118+sway,92,236,150,"~#7556E0B8/#0056E0B8");
                E(408-sway,116,220,155,"~#6F9A64FF/#007C7EE0");
                E(260,320,252,110,"~#4850C6A8/#0050C6A8");
                E(260,24,200,90,"~#1E68EAC0/#0068EAC0");
                for(int i=0;i<5;i++){
                    double x=118+(i*107)%280+Sin(tm*.24+i)*15;
                    double y=86+(i*53)%186+Sin(tm*.30+i*1.6)*9;
                    double a=.10+.12*(.5+.5*Sin(tm*.82+i*1.3));
                    double r=2.4+(i%3)*.8;
                    d.DrawEllipse(Fade(i%2==0?"~#4080F0D8/#0080F0D8":"~#407A7CEC/#007A7CEC",a),null,new Point(x,y),r,r);
                }
                break;
            case 3:
                // Quiet blue-teal night water with small soft specks. No
                // four-point star shapes and no shooting-star streak.
                R(0,8,520,354,0,"#3612264C/#000B1934");
                E(138,126,190,118,"~#2E3B80C0/#003B80C0");
                E(388,178,186,134,"~#264086BE/#004086BE");
                E(258,40,220,84,"~#2478C9B4/#0078C9B4");
                E(360,69,177,126,"~#484B56E8/#004B56E8");
                for(int i=0;i<38;i++){
                    double x=50+(i*163+29)%420,y=32+(i*71+11)%218;
                    double tw=.40+.60*(.5+.5*Sin(tm*(.55+(i%4)*.17)+i*1.61));
                    double r=.8+(i%3)*.5;
                    if(i%4==0)d.DrawEllipse(Fade("~#8F88DFFF/#0088DFFF",tw),null,new Point(x,y),r*5,r*5);
                    d.DrawEllipse(Fade(i%5==0?"~#FFFFE6BA/#00FFE6BA":"~#FFF2FBFF/#00F2FBFF",.36+.64*tw),null,new Point(x,y),r,r);
                }
                R(0,214,520,148,0,"#00050A26/#40050A26");
                break;
            default:
                // More saturated rose / violet / cyan ambient pools, breathing
                // slowly. Still broad gradients, never outlined tubes or arcs.
                R(0,8,520,354,0,"#1E0F1A3A/#000A1730");
                double breathe=.5+.5*Sin(tm*.82);
                d.DrawEllipse(Fade("~#ABFF299D/#00FF3F9F",.74+.26*breathe),null,new Point(60+18*breathe,169),188,212);
                d.DrawEllipse(Fade("~#AD2A9EFF/#004A3CFF",.72+.28*(1-breathe)),null,new Point(465-20*breathe,138),180,218);
                d.DrawEllipse(Fade("~#7020CBE6/#0020CBE6",.80+.20*breathe),null,new Point(260,344),238,98);
                d.DrawEllipse(Fade("~#766F3BE8/#006F3BE8",.78+.22*(1-breathe)),null,new Point(260,24),220,84);
                d.DrawEllipse(Fade("~#64FF48C0/#00FF48C0",.50+.30*breathe),null,new Point(162,274),56,28);
                d.DrawEllipse(Fade("~#60533CFF/#00533CFF",.50+.30*(1-breathe)),null,new Point(360,230),52,26);
                R(0,220,520,142,0,"#00091630/#34091630");
                break;
        }
        Pop(2);
    }
}
