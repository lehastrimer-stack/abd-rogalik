using System;
using UnityEngine;

public partial class Abdrogalik {
    // All slots keep their familiar local centre (240,135). Reserve a wider
    // column and a taller row at generation time, so aligned doors still meet
    // and no other room or corridor can intersect the enlarged stage.
    const int Court=704,ArenaCell=Court+32;
    const int ArenaX=(ArenaCell-480)/2,ArenaY=(ArenaCell-270)/2;
    bool InArena=>randomizeRooms && room==bossRoom && plan.Count>0 && plan[room].type==BossId;
    Vector3 CellGround(Vector2Int p) {
        var boss=plan[bossRoom].cell;
        int dx=ArenaX*(1+Math.Sign(p.x-boss.x)),dy=ArenaY*(1+Math.Sign(p.y-boss.y));
        return Ground(p.x*PitchX+dx,p.y*PitchY+dy);
    }
    RectInt RoomBounds(int index) {
        if(UsesTemplates) return interiors[index];
        var o=origins[index];
        return randomizeRooms && index==bossRoom?
            new RectInt(o.x-ArenaX,o.y-ArenaY,ArenaCell,ArenaCell):
            new RectInt(o.x,o.y,480,270);
    }
    void BuildCourt(int i) {
        var o=RoomBounds(i).min;
        const int half=ArenaCell/2,edge=16,last=ArenaCell-edge;
        var stage=new RectInt(o.x+edge,o.y+edge,Court,Court);
        interiors[i]=new RectInt(o.x+32,o.y+32,ArenaCell-64,ArenaCell-64);
        decking.Add(stage);FillFloor(stage,true);
        void Wall(int x,int y,int w,int h)=>walls.Add(new RectInt(o.x+x,o.y+y,w,h));
        int Link(int dx,int dy)=>plan[i].links.FindIndex(j=>plan[j].cell==plan[i].cell+new Vector2Int(dx,dy));
        foreach(int sign in new[]{-1,1}) {
            int side=Link(sign,0),end=Link(0,sign);
            int x=sign<0?edge-7:last,y=sign<0?edge-4:last,h=sign<0?4:8;
            if(side>=0) {
                Wall(x,edge,7,Court/2-24);
                Wall(x,half+24,7,Court/2-24);
                doors[i][side]=new RectInt(o.x+x,o.y+half-24,10,48);
            } else Wall(x,edge,7,Court);
            if(end>=0) {
                Wall(edge,y,Court/2-26,h);
                Wall(half+26,y,Court/2-26,h);
                doors[i][end]=new RectInt(o.x+half-26,o.y+y,52,10);
            } else Wall(edge,y,Court,h);

            // There is always a free central lane in both directions. The
            // corners offer cover without catching a dog at the point of launch.
            foreach(int dy in new[]{-1,1}) {
                int px=o.x+half+sign*238,py=o.y+half+dy*211;
                AddProp(new RectInt(px-18,py-13,36,26),stove);
                AddProp(new RectInt(px-23,py+dy*72-8,46,16),bench);
                AddProp(new RectInt(o.x+half+sign*304-10,py-10,20,20),barrel);
                AddProp(new RectInt(o.x+half+sign*143-22,o.y+half+dy*265-8,44,16),table);
            }
            foreach(int offset in new[]{122,300})
                furniture.Add(new Prop{area=new RectInt(o.x+half+sign*offset-9,o.y+edge-32,18,32),art=lantern});
        }
        foreach(var e in occupants[i]) if(e.type==Speaker) {
            e.x=o.x+half+78;e.y=o.y+half;
        }
    }

    void BuildLiftHall(int i) {
        var o=origins[i];
        RectInt At(int x,int y,int w,int h)=>new(o.x+x,o.y+y,w,h);
        var hall=At(61,44,358,182);
        interiors[i]=At(72,52,336,166);
        decking.Add(hall);FillFloor(hall,true);
        walls.Add(At(61,40,358,4));walls.Add(At(61,226,358,8));
        walls.Add(At(54,44,7,67));walls.Add(At(54,159,7,67));
        walls.Add(At(419,44,7,182));
        doors[i][0]=At(54,111,10,48);
        exitDoor=At(400,111,19,48);
        AddProp(At(77,67,36,26),stove);
        AddProp(At(74,183,58,30),tub);
        AddProp(At(178,58,49,16),bench);
        AddProp(At(271,57,58,30),tub);
        AddProp(At(203,191,49,16),bench);
        AddProp(At(291,189,36,26),stove);
        foreach(int x in new[]{131,236,346}) furniture.Add(new Prop{area=At(x,12,18,32),art=lantern});
        // Only the two side columns are solid. The rider walks into the car.
        FillFloor(At(355,82,64,33),false);FillFloor(At(355,156,64,11),false);
    }

    Texture2D liftRunner,liftCab;
    void DrawLift(int i) {
        var o=origins[i];
        int x=o.x+342,y=o.y+36;
        float s=scale,pulse=.5f+.5f*Mathf.Sin(fireClock*3.5f);
        PixelCanvas.DrawTexture(new Rect((x-CameraX)*s,(y-CameraY+34)*s,88*s,136*s),liftCab);
        Glow(x+44,y+30,33,bassTeal,.25f+.14f*pulse);
        Glow(x+44,y+78,64,bassTeal,NearExit?.38f:.28f);
        Glow(x+44,y+112,78,bassTeal,(NearExit?.28f:.16f)+.09f*pulse);
        LightShaft(x+44,y+50,-.14f,80,.23f,.84f);
        for(int k=0;k<2;k++) {
            int side=x+(k==0?9:80);
            for(int n=0;n<9;n++) {
                float t=Mathf.Repeat(fireClock*.54f+n*.109f+k*.33f,1);
                var color=Color.Lerp(new Color(.83f,.92f,.86f,.45f),Color.clear,t);
                WorldPixel(side+Mathf.Sin(n*1.3f+fireClock*2)*(2+6*t),y+9-t*36,1+(int)(t*6),color);
            }
            int u=x+(k==0?13:74);
            Glow(u,y+93,21,bassTeal,.36f);
            int lights=NearExit?4:1+(int)(fireClock*4)%4;
            for(int n=0;n<lights;n++) WorldPixel(u,y+85+n*5,3,Color.white);
        }
        for(int k=0;k<3;k++){
            int u=x-49+k*17;
            int phase=(int)(fireClock*4)%4;
            var color=Color.Lerp(bassTeal,Color.clear,phase==k?.09f:.73f);
            for(int n=-5;n<=5;n++) WorldPixel(u-Math.Abs(n),y+99+n,2,color);
        }
    }

    // Do not pin a square arena to a single screen. Bias toward the speaker
    // until the hero or the target approaches a wall.
    void AimStage(ref double x,ref double y) {
        var bounds=RoomBounds(room);
        var boss=foes.Find(IsSpeaker);
        double dx=boss==null?0:Math.Clamp((boss.x-hero.x)*.42,-122,122);
        double dy=boss==null?0:Math.Clamp((boss.y-hero.y-34)*.42,-98,98);
        double mx=Math.Min(ArenaCell/2,ViewWidth*.5-22);
        double my=Math.Min(ArenaCell/2,ViewHeight*.5-29);
        x=Math.Clamp(x+240+dx,bounds.x+mx,bounds.xMax-mx)-240;
        y=Math.Clamp(y+135+dy,bounds.y+my,bounds.yMax-my)-135;
    }
}
