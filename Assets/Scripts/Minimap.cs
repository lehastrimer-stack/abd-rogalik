using System;
using UnityEngine;

public partial class Abdrogalik {
    const int MiniWidth=108,MiniHeight=74;
    Texture2D minimap;
    float mapOpacity;
    readonly Color32[] miniPixels=new Color32[MiniWidth*MiniHeight];
    readonly Color32[] floorPixels=new Color32[480*338];
    (int x,int y,int room,int rooms,bool opened,bool full,int hover) lastMap;

    void ResetMinimap() {
        lastMap=default;
        mapOpacity=1;
    }

    (float zoom,float cx,float cy) FloorProjection() {
        var min=RoomBounds(room).min;var max=RoomBounds(room).max;
        for(int i=0;i<plan.Count;i++) if(plan[i].visited) {
            min=Vector2Int.Min(min,RoomBounds(i).min);
            max=Vector2Int.Max(max,RoomBounds(i).max);
        }
        float zoom=Mathf.Min(.115f,Mathf.Min(368f/(max.x-min.x),228f/(max.y-min.y)));
        return (zoom,(min.x+max.x)*.5f,(min.y+max.y)*.5f);
    }

    int MapRoomAtPointer() {
        if(!CanTravel || double.IsNaN(pointerX)) return -1;
        var (zoom,cx,cy)=FloorProjection();
        int x=(int)pointerX,y=(int)pointerY;
        for(int i=0;i<plan.Count;i++) {
            if(i==room || !ActivePad(i)) continue;
            foreach(var a in decking) {
                if(!InRoom(a,i)) continue;
                if(x>=239+Mathf.RoundToInt((a.x-cx)*zoom) && x<=240+Mathf.RoundToInt((a.xMax-cx)*zoom) &&
                   y>=168+Mathf.RoundToInt((a.y-cy)*zoom) && y<=169+Mathf.RoundToInt((a.yMax-cy)*zoom)) return i;
            }
        }
        return -1;
    }

    void DrawMinimap(float s) {
        bool full=keys.Contains(KeyCode.Tab);
        if(!full && mapOpacity<=0) return;
        int w=full?480:MiniWidth,h=full?338:MiniHeight;
        int hover=full?MapRoomAtPointer():-1;
        var state=((int)hero.x/8,(int)hero.y/8,room,visitedCount,plan[room].opened,full,hover);
        if(!minimap || state!=lastMap) {
            if(!minimap) minimap=new Texture2D(w,h,TextureFormat.RGBA32,false) {
                filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp
            };
            else if(minimap.width!=w) minimap.Reinitialize(w,h);
            var pixels=full?floorPixels:miniPixels;
            PaintMap(pixels,w,h,full,hover);
            minimap.SetPixels32(pixels);
            minimap.Apply(false);
            lastMap=state;
        }
        var color=PixelCanvas.color;
        PixelCanvas.color=new Color(1,1,1,full?1:mapOpacity);
        PixelCanvas.DrawTexture(new Rect((full?HudX:HudWidth-w)*s,full?HudY*s:0,w*s,h*s),minimap);
        PixelCanvas.color=color;
        if(!full) {
            if(UsesTemplates && revealTime<2.8f) {
                var name=RoomName(room);
                float fade=mapOpacity*Mathf.Clamp01((2.8f-revealTime)*2);
                int labelWidth=name.Length*6+10;
                var label=new Rect((HudWidth-5-labelWidth)*s,(HudY+h)*s,labelWidth*s,14*s);
                DevFill(label,new Color(.05f,.06f,.06f,fade*.8f));
                PixelText(label,name,8*s,new Color(1,.92f,.74f,fade));
            }
            return;
        }
        if(UsesTemplates) {
            DevFill(new Rect((HudX+157)*s,(HudY+9)*s,166*s,19*s),devInk);
            PixelText(new Rect((HudX+157)*s,(HudY+9)*s,166*s,19*s),InIndustrial?"ПРОМЗОНА":"КВАРТИРА БАБКИ МЫШПА",10*s,devGold);
        }
        string status=DoorsLocked(room) || roll>0?"Телепорт недоступен":
            !ActivePad(room)?"Телепорт включается…":hover>=0?RoomName(hover):UsesTemplates?RoomName(room):"";
        PixelText(new Rect((HudX+30)*s,(HudY+295)*s,420*s,21*s),status,10*s,hover<0?Color.white:devMint);
    }

    void PaintMap(Color32[] pixels,int w,int h,bool full,int hover=-1) {
        Array.Clear(pixels,0,pixels.Length);
        float zoom=1/16f,cx=(float)hero.x,cy=(float)hero.y;
        if(full) (zoom,cx,cy)=FloorProjection();
        int X(float x)=>w/2+Mathf.RoundToInt((x-cx)*zoom);
        int Y(float y)=>h/2+Mathf.RoundToInt((y-cy)*zoom);
        void Box(int x,int y,int width,int height,Color32 ink) {
            int right=Math.Min(x+width,w),bottom=Math.Min(y+height,h);
            for(int j=Math.Max(0,y);j<bottom;j++)
                for(int k=Math.Max(0,x);k<right;k++) pixels[(h-1-j)*w+k]=ink;
        }
        var outline=new Color32(198,202,181,235);
        var link=new Color32(163,179,156,238);
        var gold=new Color32(255,195,52,255);
        var pink=new Color32(255,150,84,255);
        var dark=new Color32(11,18,19,245);
        var white=new Color32(255,244,218,255);
        void Shop(int x,int y) {
            var mint=new Color32(51,233,189,255);
            Box(x-5,y-4,11,9,dark);
            Box(x-3,y-3,7,1,mint);
            Box(x-4,y-2,9,2,mint);
            for(int dx=-2;dx<=2;dx+=4) Box(x+dx-1,y-2,2,2,white);
            Box(x-3,y,1,3,mint);Box(x+3,y,1,3,mint);Box(x-3,y+3,7,1,mint);
            Box(x-1,y+1,2,2,gold);
        }
        // Draw links first so the room silhouettes cover their ends.
        for(int i=0;i<plan.Count;i++) if(plan[i].visited) {
            for(int k=0;k<doors[i].Length;k++) {
                int j=plan[i].links[k];
                if(plan[j].hidden || plan[j].visited && j<i) continue;
                var a=doors[i][k].center;
                var b=doors[j][plan[j].links.IndexOf(i)].center;
                int x=X(a.x),y=Y(a.y);
                var dir=new Vector2Int(Math.Sign(b.x-a.x),Math.Sign(b.y-a.y));
                int u=X(b.x),v=Y(b.y);
                if(!plan[j].visited) { u+=dir.x*4; v+=dir.y*4; }
                Box(Math.Min(x,u)-1,Math.Min(y,v)-1,Math.Abs(x-u)+3,Math.Abs(y-v)+3,dark);
                Box(Math.Min(x,u),Math.Min(y,v),Math.Abs(x-u)+1,Math.Abs(y-v)+1,link);
                if(plan[j].visited) continue;
                // Only reveal the stall at the far door, never its unexplored floor or exits.
                if(plan[j].type==ShopId || InApartment && j==flat.balcony) { Shop(u,v);continue; }
                Box(u-3,v-4,7,9,dark);
                Box(u-1,v-3,3,1,pink);Box(u-2,v-2,1,1,pink);Box(u+2,v-2,1,2,pink);
                Box(u,v,2,1,pink);Box(u,v+1,1,1,pink);Box(u,v+3,1,1,pink);
            }
        }
        // Two passes merge touching sections of a shaped room without seams.
        for(int border=1;border>=0;border--) {
            for(int i=0;i<plan.Count;i++) if(plan[i].visited) {
                var fill=i==room?new Color32(38,120,110,235):new Color32(39,59,57,220);
                if(i==hover) fill=new Color32(34,104,89,245);
                foreach(var a in decking) {
                    if(!InRoom(a,i)) continue;
                    int x=X(a.x),y=Y(a.y);
                    var rim=i==hover?new Color32(151,255,158,255):outline;
                    Box(x-border,y-border,X(a.xMax)-x+border*2,Y(a.yMax)-y+border*2,border==1?rim:fill);
                }
            }
        }
        foreach(var pit in pits) {
            for(int i=0;i<plan.Count;i++) if(plan[i].visited && InRoom(pit,i)) {
                int x=X(pit.x),y=Y(pit.y);
                Box(x,y,X(pit.xMax)-x,Y(pit.yMax)-y,dark);
                break;
            }
        }
        int px=X((float)hero.x),py=Y((float)hero.y);
        for(int i=0;i<plan.Count;i++) if(plan[i].visited) {
            int x=X(origins[i].x+240),y=Y(origins[i].y+135);
            // Leave room for the player marker when standing in the middle.
            if(Math.Abs(px-x)<9 && Math.Abs(py-y)<8) x+=px<x?8:-8;
            int symbol=plan[i].type;
            if(UsesTemplates) symbol=i==flat.balcony?ShopId:i==bossRoom?BossId:
                i==transitionRoom?TransitionId:i==entryRoom?EntryId:symbol;
            switch(symbol) {
                case ShopId: Shop(x,y);break;
                case SecretId:
                case TreasureId:
                    var trim=plan[i].opened?outline:gold;
                    Box(x-5,y-4,11,9,dark);
                    Box(x-3,y-3,7,1,trim);Box(x-4,y-2,9,2,trim);
                    Box(x-4,y+1,9,3,trim);Box(x-3,y+2,7,1,new Color32(143,76,45,255));
                    if(plan[i].opened) Box(x-3,y-2,7,3,dark);
                    else Box(x-1,y,3,2,white);
                    break;
                case BossId:
                    var red=new Color32(255,104,96,255);
                    Box(x-4,y-4,9,9,dark);
                    Box(x-2,y-3,5,7,red);Box(x-3,y-2,7,4,red);
                    Box(x-2,y-1,2,2,dark);Box(x+1,y-1,2,2,dark);
                    Box(x-1,y+3,1,1,dark);Box(x+1,y+3,1,1,dark);break;
                case TransitionId: case EntryId:
                    Box(x-2,y-2,5,5,new Color32(107,244,126,255));Box(x-1,y-1,3,3,dark);break;
            }
            if(ActivePad(i) && (plan[i].type<ShopId || InIndustrial && symbol==IndustrialId) && TryLanding(i,out var pad)) {
                x=X(pad.x);y=Y(pad.y);
                var glow=new Color32(135,255,131,255);
                Box(x-2,y-2,5,5,dark);
                Box(x-2,y,1,1,glow);Box(x+2,y,1,1,glow);
                Box(x-1,y-2,1,1,glow);Box(x+1,y-2,1,1,glow);
                Box(x-1,y+2,1,1,glow);Box(x+1,y+2,1,1,glow);
            }
        }
        Box(px-3,py-2,7,5,dark);Box(px-2,py-3,5,7,dark);
        Box(px-2,py-1,5,3,gold);Box(px-1,py-2,3,5,gold);Box(px-1,py-1,2,2,white);
        if(!full) {
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) {
                int edge=Math.Min(Math.Min(x,w-1-x),Math.Min(y,h-1-y));
                if(edge<6) pixels[y*w+x].a=(byte)(pixels[y*w+x].a*edge/6);
            }
            return;
        }
        for(int i=0;i<pixels.Length;i++)
            if(pixels[i].a==0) pixels[i]=new Color32(7,12,11,188);
        Box(22,18,w-44,1,white);Box(22,h-19,w-44,1,white);
        // Pixel lettering for the floor title, БАНЯ.
        Box(w/2-31,9,62,18,dark);
        const string title="11111001110010001001111"+
                           "10000010001010001010001"+
                           "10000010001010001010001"+
                           "11110011111011111001111"+
                           "10001010001010001000101"+
                           "10001010001010001001001"+
                           "11110010001010001010001";
        for(int i=0;i<title.Length;i++) if(title[i]=='1')
            Box(w/2-23+(i%23)*2,11+(i/23)*2,2,2,white);
        foreach(int side in new[]{22,w-23}) {
            Box(side,15,1,h-30,white);
            foreach(int y in new[]{18,h-19}) {
                Box(side-2,y-2,5,5,white);Box(side-1,y-1,3,3,dark);Box(side,y,1,1,gold);
            }
        }
    }
}
