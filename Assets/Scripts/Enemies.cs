using System;
using UnityEngine;
using System.Collections.Generic;

public partial class Abdrogalik {
    [System.Serializable]
    class Vent : Body {
        public Vent(double x,double y,double time,double radius):base(x,y) {t=time; r=radius;}
    }
    readonly List<Vent> vents=new List<Vent>();
    // Field size follows the actual room. Keep separate paths for a crouton,
    // a tin and an XXL bag, because they fit through different gaps.
    const int MaxNav=(ArenaCell/8)*(ArenaCell/8);
    readonly int[][] walkDistance={new int[MaxNav],new int[MaxNav],new int[MaxNav]};
    readonly int[] lastGoal={-1,-1,-1};
    readonly Queue<int> frontier=new();
    readonly int[] directions={1,-1,0,0};
    readonly Body navPoint=new(0,0);
    void InvalidatePaths()=>Array.Fill(lastGoal,-1);

    double Chase(Body actor,Body destination) {
        if(ClearLine(actor,destination,actor.r)) return actor.Aim(destination);
        var bounds=RoomBounds(room);
        var o=bounds.min;
        int w=bounds.width/8,h=(bounds.height+7)/8;
        int size=actor.r>10?2:actor.r>7?1:0;
        int radius=size==2?actor.type==Speaker?16:17:size==1?9:7;
        var distance=walkDistance[size];
        int goal=Math.Clamp((int)(destination.x-o.x)/8,1,w-2)+w*Math.Clamp((int)(destination.y-o.y)/8,1,h-2);
        if(lastGoal[size]!=goal) {
            lastGoal[size]=goal;
            directions[2]=w;directions[3]=-w;
            Array.Clear(distance,0,w*h);
            distance[goal]=1;frontier.Enqueue(goal);
            while(frontier.Count>0) {
                int cell=frontier.Dequeue();
                foreach(int dir in directions) {
                    int n=cell+dir;
                    if(n<0 || n>=w*h || distance[n]!=0 || n%w==0 || n%w==w-1) continue;
                    if(Blocked(o.x+4+n%w*8,o.y+4+n/w*8,radius)) continue;
                    distance[n]=distance[cell]+1;frontier.Enqueue(n);
                }
            }
        }
        int cx=(int)(actor.x-o.x)/8,cy=(int)(actor.y-o.y)/8,best=int.MaxValue;
        double angle=actor.Aim(center);
        for(int y=Math.Max(0,cy-4);y<=Math.Min(h-1,cy+4);y++)
            for(int x=Math.Max(0,cx-4);x<=Math.Min(w-1,cx+4);x++) {
                int score=distance[x+y*w];
                if(score==0 || score>=best) continue;
                navPoint.x=o.x+x*8+4;navPoint.y=o.y+y*8+4;
                if(ClearLine(actor,navPoint,actor.r)) {best=score;angle=actor.Aim(navPoint);}
            }
        return angle;
    }
    void Volley(Body e,double angle,int count,double spread,double velocity) {
        for(int i=0;i<count;i++) shots.Add(new Bullet(e,angle+(i-(count-1)*.5)*spread,velocity));
    }
    void VentTick(double dt) {
        for(int i=vents.Count-1;i>=0;i--) {
            var v=vents[i]; v.t-=dt;
            if(v.t<-.52) vents.RemoveAt(i);
            else if(v.t<=0 && hero.Dist(v)<v.r && ClearLine(v,hero,0)) Hurt();
        }
    }
    void EnemyTick(Body e,double dt) {
        if(e.type==OilBoss) { TickOilBoss(e,dt); return; }
        if(IndustrialFoe(e.type)) { TickIndustrialFoe(e,dt);return; }
        if(e.type==Neighbor) { TickNeighbor(e,dt); return; }
        if(ApartmentFoe(e.type)) { TickApartmentFoe(e,dt); return; }
        if(e.type==Speaker) { SpeakerTick(e,dt); return; }
        double d=hero.Dist(e),a=e.Aim(hero);
        if(e.type==Bacon && BaconRetreat(e,dt,d,a)) return;
        if(NewSnack(e.type)) { NewSnackTick(e,dt,d,a);return; }
        bool visible=ClearLine(e,hero,0);
        if(e.type==(int)LevelPart.EnemyType.Lemon) {
            if(e.fuse==0) {
                if(!visible || d>20) {
                    MoveBody(e,Chase(e,hero),60*dt);
                    return;
                }
                e.fuse=.38;
                Sound(Fx.Fuse,.39f,e);
            }
            e.fuse-=dt;
            if(e.fuse<=0) {
                e.hp=0;
                if(visible && d<=24) Hurt();
            }
            return;
        }
        SnackTick(e,dt,d,a);
    }
}
