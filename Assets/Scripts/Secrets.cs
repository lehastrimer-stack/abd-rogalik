using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    int secretRoom=-1;
    // Prefer a tall log wall, where a seam can be seen even at low resolution.
    // The branch never replaces a shop, either treasure room or a route to the boss.
    void AttachSecret() {
        var occupied=new HashSet<Vector2Int>();
        int hash=17;
        foreach(var n in plan) {
            occupied.Add(n.cell);
            hash=unchecked(hash*31+n.cell.x*67+n.cell.y*7+n.type);
        }
        var sites=new List<(int parent,Vector2Int cell)>();
        foreach(var dir in new[]{Vector2Int.down,Vector2Int.left,Vector2Int.right,Vector2Int.up}) {
            for(int i=1;i<plan.Count;i++) {
                if(!Shaped(i)) continue;
                var cell=plan[i].cell+dir;
                if(!occupied.Contains(cell)) sites.Add((i,cell));
            }
            if(sites.Count>0 && dir==Vector2Int.down) break;
        }
        if(sites.Count==0) return;
        var site=sites[(hash&int.MaxValue)%sites.Count];
        secretRoom=AddRoom(site.parent,site.cell,SecretId);
        plan[secretRoom].hidden=true;
        var shift=Vector2Int.Min(Vector2Int.zero,site.cell);
        if(shift!=Vector2Int.zero) foreach(var n in plan) n.cell-=shift;
    }
    int SecretParent=>plan[secretRoom].links[0];
    RectInt SecretGate=>doors[SecretParent][plan[SecretParent].links.IndexOf(secretRoom)];
    void CheckSecret() {
        if(secretRoom<0 || !plan[secretRoom].hidden || room!=SecretParent) return;
        var gate=SecretGate;
        var point=gate.center;
        if((new Vector2((float)hero.x,(float)hero.y)-point).sqrMagnitude>42*42) return;
        plan[secretRoom].hidden=false;
        FillFloor(gate,true);
        lastMap=default;
        revealOrigin=point;
        revealTime=0;
        MapRoom(room);
        Scatter(point.x,point.y,Scrap.Wood,21,34);
        SoundAt(Fx.Splinters,.72f,point.x,point.y);
        Sound(Fx.Chest,.33f,null,1.35f);
        Shake(3.1,.24);
        InvalidatePaths();
    }

    // A few glints of light leak through the planks. No marker is painted on
    // either map until a roll breaks the wall.
    void SecretSeam(RectInt frame,float s) {
        bool side=frame.width<frame.height;
        bool high=frame.height==32;
        int x=(int)frame.center.x-CameraX,y=(int)frame.center.y-CameraY+34;
        float flicker=.5f+.5f*Mathf.Sin(fireClock*3.1f);
        var amber=new Color(1,.72f,.28f,.74f+.26f*flicker);
        var edge=new Color32(38,18,24,255);
        void Mark(int u,int v,int w,int h,Color c)=>PixelCanvas.Fill(new Rect((x+u)*s,(y+v)*s,w*s,h*s),c);
        if(high) {
            for(int i=0;i<20;i++) {
                int dx=i<6?i/2:i<11?6-i/2:(i-11)/2;
                Mark(dx-2,i-8,3,1,edge);
                if(i%6!=1) Mark(dx-1,i-8,1,1,amber);
            }
            Mark(-5,9,3,1,amber);Mark(6,5,2,1,amber);
        } else for(int i=-10;i<11;i++) {
            int d=(i+15)/4%2;
            if(side) {Mark(d-1,i,3,1,edge); if(i%4!=0) Mark(d,i,1,1,amber);}
            else {Mark(i,d-1,1,3,edge); if(i%4!=0) Mark(i,d,1,1,amber);}
        }
    }
}
