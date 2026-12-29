using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    enum Scrap { Wood,Glass,Metal,Crumb,BlueBag,GreenBag,RedBag,Char }
    [System.Serializable]
    struct Fragment {
        public Vector2 start,end;
        public float born,duration,height;
        public Scrap kind;
        public int frame;
    }
    Texture2D fragments,scorch;
    readonly System.Random scatter=new System.Random(247);
    const int MaxFragments=180;

    void Scatter(double x,double y,Scrap kind,int count,float spread) {
        var list=plan[room].debris;
        var origin=new Vector2((float)x,(float)y);
        for(int i=0;i<count;i++) {
            float angle=(float)scatter.NextDouble()*Mathf.PI*2;
            var direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            var end=origin;
            float radius=spread*(.3f+.7f*(float)scatter.NextDouble());
            for(float d=2;d<=radius;d+=2) {
                var point=origin+direction*d;
                if(Blocked(point.x,point.y,0)) break;
                end=point;
            }
            if(OverPit(end.x,end.y,0) || !InRoom(new RectInt((int)end.x,(int)end.y,1,1),room)) continue;
            if(list.Count>=MaxFragments) list.RemoveAt(0);
            list.Add(new Fragment{start=origin,end=end,born=fireClock,
                duration=.32f+.22f*(float)scatter.NextDouble(),height=scatter.Next(8,24),
                frame=scatter.Next(8),kind=kind});
        }
    }

    void ExplosionMarks(Body p) {
        if(p.type==Lemon) {
            Sound(Fx.Lemon,.46f,p);
            Sound(Fx.Glass,.48f,p,1.22f);
        } else Sound(Fx.Boom,.47f,p,p.type==Black?.81f:1);
        HitProps(p,42,3);
        var marks=plan[room].scorches;
        if(!OverPit(p.x,p.y,0)) {
            if(marks.Count>=16) marks.RemoveAt(0);
            marks.Add(new Vector2((float)p.x,(float)p.y));
        }
        Scatter(p.x,p.y,Scrap.Char,8,39);
        Scatter(p.x,p.y,Scrap.Glass,6,30);
    }

    void HitProps(Body source,double radius,int damage,double arc=Math.PI,double aim=0) {
        for(int i=furniture.Count-1;i>=0;i--) {
            var p=furniture[i];
            var a=p.area;
            if(!InRoom(a,room)) continue;
            bool keg=p.art==barrel || p.art==rolling;
            if(!keg && p.art!=table && p.art!=cover && p.art!=bench && p.art!=tub) continue;
            double dx=Math.Clamp(source.x,a.x,a.xMax)-source.x;
            double dy=Math.Clamp(source.y,a.y,a.yMax)-source.y;
            double dist=Math.Sqrt(dx*dx+dy*dy);
            if(dist>radius || (dist>0 && Math.Cos(Math.Atan2(dy,dx)-aim)<Math.Cos(arc))) continue;
            bool blocked=false;
            for(double d=2;d<dist-1;d+=2)
                if(Blocked(source.x+dx*d/dist,source.y+dy*d/dist,0,true)) {blocked=true;break;}
            if(blocked) continue;
            p.wear+=damage;
            if(p.wear<(keg?1:p.art==tub || p.art==cover?3:2)) {
                SoundAt(Fx.Bump,.41f,source.x+dx,source.y+dy);
                Scatter(source.x+dx,source.y+dy,Scrap.Wood,2,12);
                continue;
            }
            furniture.RemoveAt(i);
            FillFloor(a,true);
            InvalidatePaths();
            var center=a.center;
            SoundAt(Fx.Splinters,.42f,center.x,center.y,keg?1.12f:.91f);
            if(p.art==tub) SoundAt(Fx.Splash,.26f,center.x,center.y);
            if(p.art==table || p.variant==benchArt[3]) SoundAt(Fx.Glass,.38f,center.x,center.y);
            Scatter(center.x,center.y,Scrap.Wood,keg?9:13,31);
            if(p.art==table || p.variant==benchArt[3] || p.art==tub)
                Scatter(center.x,center.y,Scrap.Glass,7,24);
            if(keg || p.art==tub) Scatter(center.x,center.y,Scrap.Metal,4,19);
        }
    }

    void DrawDebris(bool airborne) {
        foreach(int i in visibleRooms) {
            var node=plan[i];
            if(!node.visited) continue;
            if(!airborne) DrawFallen(i);
            if(!airborne) foreach(var p in node.scorches) Frame(scorch,p.x,p.y,0,0,48,32,16);
            foreach(var f in node.debris) {
                float t=Mathf.Clamp01((fireClock-f.born)/f.duration);
                if(airborne!=(t<1)) continue;
                float z=t<.75f?f.height*4*t*(.75f-t)/.5625f:f.height*8*(t-.75f)*(1-t);
                var p=Vector2.Lerp(f.start,f.end,t*(2-t));
                Frame(fragments,p.x,p.y-z,(f.frame+(int)(t*8))%8,(int)f.kind,10,10,5);
            }
        }
    }
}
