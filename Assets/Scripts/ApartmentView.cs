using System;
using UnityEngine;

public partial class Abdrogalik {
    Texture2D flatFront,flatSide,flatSill,flatWalk;

    void DrawTemplateFloor(float s) {
        if(!flatFront) {
            flatFront=Resources.Load<Texture2D>(RoomAssets+"Front");
            flatSide=Resources.Load<Texture2D>(RoomAssets+"Side");
            flatSill=Resources.Load<Texture2D>(RoomAssets+"Sill");
            flatWalk=Resources.Load<Texture2D>(RoomAssets+"Walk");
        }
        int cx=CameraX,cy=CameraY-34;
        Rect ScreenRect(int x,int y,int w,int h)=>new((x-cx)*s,(y-cy)*s,w*s,h*s);
        void Paint(Texture2D tex,int x,int y) =>
            PixelCanvas.DrawTexture(ScreenRect(x,y,tex.width,tex.height),tex);
        // Only draw the link when it is revealed at one end. Keep the door
        // and its wall above the passage so the room art has no cutouts.
        foreach(var pair in passages) {
            var (i,j)=pair.Value;
            if(plan[i].hidden || plan[j].hidden || !plan[i].visited && !plan[j].visited) continue;
            var a=pair.Key;
            if(a.xMax<cx || a.x>=cx+ViewWidth || a.yMax<cy || a.y>=cy+ViewHeight) continue;
            PixelCanvas.Fill(ScreenRect(a.x-4,a.y-4,a.width+8,a.height+8),InIndustrial?devInk:new Color32(44,23,26,255));
            PixelCanvas.Fill(ScreenRect(a.x-3,a.y-3,a.width+6,a.height+6),InIndustrial?new Color32(117,134,137,255):new Color32(136,78,50,255));
            var pos=ScreenRect(a.x,a.y,a.width,a.height);
            if(a.height==FlatDoorWidth) {
                var old=PixelCanvas.matrix;
                PixelCanvas.RotateAroundPivot(90,pos.center);
                PixelCanvas.DrawTexture(new Rect(pos.center.x-pos.height/2,pos.center.y-pos.width/2,pos.height,pos.width),flatWalk);
                PixelCanvas.matrix=old;
            } else PixelCanvas.DrawTexture(pos,flatWalk);
        }

        foreach(int i in visibleRooms) {
            var b=interiors[i];
            Paint(flat.rooms[i].art,b.x-10,b.y-56);
            for(int k=0;k<doors[i].Length;k++) {
                int j=plan[i].links[k];
                if(!plan[i].visited && !plan[j].visited) continue;
                var gate=doors[i][k];
                if(plan[j].hidden) {SecretSeam(gate,s);continue;}
                bool side=gate.width<gate.height;
                bool back=!side && gate.y<b.y;
                float open=Mathf.SmoothStep(0,1,gateOpening[i][k]);
                int gap=Mathf.RoundToInt(open*FlatDoorWidth);
                int x=gate.x,y=gate.y;
                if(back) {
                    Paint(flatFront,x-6,b.y-45);
                    // Reveal the walkway as the front panel slides back.
                    if(gap==0) continue;
                    int length=b.y-interiors[j].yMax;
                    PixelCanvas.DrawTextureWithTexCoords(ScreenRect(x,b.y-56,FlatDoorWidth,56),flatWalk,new Rect(0,0,1,56f/length));
                    for(int z=0;z<5;z++) PixelCanvas.Fill(ScreenRect(x,b.y-8-z*8,FlatDoorWidth,8),new Color(0,0,0,(5-z)*.034f));
                    int w=FlatDoorWidth-gap;
                    if(w>0) PixelCanvas.DrawTextureWithTexCoords(ScreenRect(x,b.y-40,w,40),flatFront,
                        new Rect(6/50f,3/48f,38/50f,40/48f));
                } else {
                    if(side) Paint(flatSide,x,y-4);
                    else Paint(flatSill,x-4,y);
                    if(gap==0) continue;
                    var area=side?ScreenRect(x,y+(38-gap)/2,10,gap):ScreenRect(x+(38-gap)/2,y,gap,10);
                    PixelCanvas.Fill(area,InIndustrial?new Color32(71,86,92,255):new Color32(109,67,48,255));
                    PixelCanvas.Fill(side?ScreenRect(x+4,y+(38-gap)/2,2,gap):ScreenRect(x+(38-gap)/2,y+4,gap,2),
                        InIndustrial?devMint:new Color32(190,123,65,255));
                }
            }
        }
    }

    // Repaint just the fronts of tall furniture when the player walks
    // behind it. Fade the tallest pieces so the hero is always visible.
    void DrawTemplateForeground(float s) {
        var b=interiors[room];
        var t=flat.rooms[room];
        var old=PixelCanvas.color;
        foreach(var part in t.blocks) {
            if(part.rise<=0) continue;
            int x=b.x+part.x,y=b.y+part.y-part.rise;
            if(hero.x<x-13 || hero.x>x+part.w+13 || hero.y<y || hero.y>b.y+part.y) continue;
            float k=Mathf.Clamp01(((float)hero.y-y-6)/14);
            PixelCanvas.color=new Color(1,1,1,1-k*.63f);
            int height=part.rise+part.h;
            var dst=new Rect((x-CameraX)*s,(y-CameraY+34)*s,part.w*s,height*s);
            var uv=new Rect((part.x+10f)/t.art.width,(t.h+10f-part.y-part.h)/t.art.height,
                (float)part.w/t.art.width,(float)height/t.art.height);
            PixelCanvas.DrawTextureWithTexCoords(dst,t.art,uv);
        }
        PixelCanvas.color=old;
    }

    void LightApartment() {
        foreach(int i in visibleRooms) {
            if(!plan[i].visited) continue;
            var b=interiors[i];
            foreach(var lamp in flat.rooms[i].lights) {
                int x=b.x+lamp.x,y=b.y+lamp.y;
                if(lamp.day) {
                    Glow(x,y,lamp.radius,new Color32(56,74,83,0),.67f);
                    LightShaft(x,y,.23f,154,.54f,.56f);
                } else {
                    Glow(x,y,lamp.radius,new Color32(97,46,16,0),.82f);
                    Glow(x,y,21,new Color32(86,45,17,0),.46f);
                }
            }
        }
    }
}
