using System;
using System.Linq;

public partial class Pool {
    const int DecorFavoritesPage=21;
    int pendingOverwrite=-1;

    static int ShownInFavorite(DecorFavorite f){
        return f.Ornaments==null?0:f.Ornaments.Count(o=>o!=null && !o.Stored);
    }
    void RefreshFavoritesView(){
        InvalidateVisual();
        if(shelfView!=null)shelfView.InvalidateVisual();
    }
    void DecorFavoritesView(){
        Txt("已收藏 "+g.UsedEnvironmentSlots+" / "+Garden.EnvironmentSlots,407,62,13,sub,false,1,204);
        for(int i=0;i<Garden.EnvironmentSlots;i++){
            int col=i%2,row=i/2;
            double x=62+col*201,y=96+row*46,w=195;
            var f=g.EnvironmentFavorites!=null && i<g.EnvironmentFavorites.Length?g.EnvironmentFavorites[i]:null;
            bool occupied=f!=null;
            bool hot=hover=="envUse"+i || hover=="envSave"+i;
            R(x,y,w,41,12,occupied?(hot?"#D6F7F0":"#E7F8F5"):(hot?"#F0FAF9":"#F5FAFA"),occupied?"#B9E9E1":"#D9ECEC",1);
            Txt((i+1).ToString("00")+(occupied?" · "+scenes[f.Habitat]:" · 空位"),x+9,y+13,13,ink,true,-1,95);
            Txt(occupied?frames[f.Tank]+" · "+ShownInFavorite(f)+"件":"保存当前环境",x+9,y+29,12,occupied?sub:"#7C9AA3",false,-1,95);
            Btn("envUse"+i,"使用",x+107,y+8,38,25,occupied,occupied);
            Btn("envSave"+i,occupied?"覆盖":"保存",x+148,y+8,39,25,!occupied,true);
        }
        if(pendingOverwrite>=0){
            Txt("覆盖收藏 "+(pendingOverwrite+1).ToString("00")+"？",64,345,14,ink,true,-1,198);
            Btn("envCancelOverwrite","取消",270,332,72,27);
            Btn("envConfirmOverwrite","确认覆盖",348,332,110,27,true);
        }else{
            Txt("使用收藏只替换环境，不会改变小鱼、珍珠与进度",260,344,12,sub,false,0,392);
        }
    }
    bool DecorFavoritesAction(string id){
        if(id=="decorFavorites"){
            if(panel==Studio){Open(DecorFavoritesPage);return true;}
            return false;
        }
        if(panel!=DecorFavoritesPage)return false;
        if(id=="envCancelOverwrite"){
            pendingOverwrite=-1;RefreshFavoritesView();return true;
        }
        if(id=="envConfirmOverwrite"){
            int slot=pendingOverwrite;pendingOverwrite=-1;
            if(slot>=0 && g.SaveEnvironment(slot))Say("已覆盖收藏 "+(slot+1).ToString("00")+" · 环境已保存",2.4);
            RefreshFavoritesView();return true;
        }
        if(id.StartsWith("envSave")){
            int slot;
            if(!int.TryParse(id.Substring(7),out slot) || slot<0 || slot>=Garden.EnvironmentSlots)return true;
            bool occupied=g.EnvironmentFavorites!=null && slot<g.EnvironmentFavorites.Length && g.EnvironmentFavorites[slot]!=null;
            if(occupied){pendingOverwrite=slot;toastEnd=0;}
            else if(g.SaveEnvironment(slot)){
                pendingOverwrite=-1;Say("已保存到收藏 "+(slot+1).ToString("00")+" · 环境已收入收藏夹",2.4);
            }
            RefreshFavoritesView();return true;
        }
        if(id.StartsWith("envUse")){
            int slot;
            if(!int.TryParse(id.Substring(6),out slot) || slot<0 || slot>=Garden.EnvironmentSlots)return true;
            if(g.UseEnvironment(slot)){
                pendingOverwrite=-1;ClearSelection();lookIndex=-1;
                RefreshShelf();Say("已使用收藏 "+(slot+1).ToString("00")+" · 环境已恢复",2.4);
            }
            RefreshFavoritesView();return true;
        }
        return false;
    }
}
