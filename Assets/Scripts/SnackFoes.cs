using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    const int BaconXL=8, OnionXL=9, CheeseXL=10, Sprat=11, Medic=12, Sunflower=13;
    const int NewFoeCount=Sunflower-BaconXL+1;
    const double BaconBlindSpot=80, BaconSafe=112;
    static bool Giant(int id)=>id>=BaconXL && id<=CheeseXL;
    static bool NewSnack(int id)=>id>=BaconXL && id<=Sunflower;
    static int FoeHeight(int type)=>type switch {
        Speaker or Neighbor=>59, Hooch or Black=>30, Runner=>9, Sprat=>17,
        Sausage=>39, WineBag=>32, SushiBox=>27, Sushi=>12, FloorMine=>11,
        Doll=>34, PinkBear=>50, Ghost=>33, Redbox=>36,
        PlaneDrone=>39, FpvDrone=>34, Valve=>33, Shutter=>34,
        HexNut=>26, Screw=>34, Bolts=>30, OilBoss=>88,
        _=>Giant(type)?62:NewSnack(type)?34:17
    };
    static readonly Color32[] snackInk={
        new(255,97,54,255),new(147,255,124,255),new(255,195,43,255),
        new(255,59,107,255),new(107,255,217,255),new(255,225,129,255)
    };
    [System.Serializable]
    sealed class SnackState {
        public double dash,rest,jump,restTime;
        public Body patient;
        public bool healing;
        public void Rest(double seconds) {
            rest=restTime=seconds;dash=jump=0;patient=null;healing=false;
        }
    }
    readonly List<Body> cream=new();
    Texture2D snackSet,snackShots;

    // Deal one of each new enemy across six different halls. The entrance, boss
    // and second waves retain their authored compositions.
    void PlaceSnacks() {
        if(!randomizeRooms) return;
        var halls=Enumerable.Range(1,plan.Count-1).Where(i=>Shaped(i) && occupants[i].Count>0)
            .OrderBy(i=>plan[i].shape).ToList();
        var order=Enumerable.Range(BaconXL,NewFoeCount).ToArray();
        var random=new System.Random(plan[0].shape+37);
        for(int i=1;i<order.Length;i++) {
            int k=random.Next(i+1);(order[i],order[k])=(order[k],order[i]);
        }
        foreach(int id in order.OrderBy(i=>Giant(i)?0:1)) {
            foreach(int i in halls.ToArray()) {
                var old=occupants[i];
                int pick=plan[i].shape%old.Count;
                var e=new Body(old[pick].x,old[pick].y,id){t=1.38};
                if(id==Medic && old.Count<2 && halls.Count>1) continue;
                if(Blocked(e.x,e.y,e.r) || Giant(id) && e.y<origins[i].y+76) {
                    bool found=false;
                    var o=origins[i];
                    for(int attempt=0;attempt<96;attempt++) {
                        int x=o.x+random.Next(60,420),y=o.y+random.Next(81,222);
                        if(Blocked(x,y,e.r+2) || Blocked(x,y,e.r) || !interiors[i].Contains(new Vector2Int(x,y))) continue;
                        if(old.Exists(other=>other!=old[pick] && Math.Abs(other.x-x)<48 && Math.Abs(other.y-y)<48)) continue;
                        e.x=x;e.y=y;found=true;break;
                    }
                    if(!found) continue;
                }
                old[pick]=e;
                halls.Remove(i);
                break;
            }
        }
    }

    // Try the escape line, then slide along either wall. No teleportation at corners.
    void BackAway(Body e,double aim,double distance) {
        double baseDir=aim+Math.PI;
        int sign=e.facing%2==0?1:-1;
        double best=-999,candidate=baseDir;
        for(int i=0;i<13;i++) {
            double a=baseDir+((i+1)/2)*(i%2==0?sign:-sign)*Math.PI/8;
            double vx=Math.Cos(a),vy=Math.Sin(a);
            int length=0;
            for(int j=2;j<=26;j+=4) {
                if(Blocked(e.x+vx*j,e.y+vy*j,e.r)) break;
                length=j;
            }
            if(length<2) continue;
            double score=length*(1.15+Math.Cos(a-baseDir));
            if(score>best) { best=score;candidate=a; }
            if(i==0 && length==26) break;
        }
        if(best>0) MoveBody(e,candidate,distance);
    }

    bool BaconRetreat(Body e,double dt,double dist,double angle) {
        if(dist<BaconBlindSpot) e.fleeing=true;
        else if(dist>=BaconSafe) e.fleeing=false;
        if(!e.fleeing) return false;
        e.cast=0; e.burst=0; e.t=Math.Max(e.t,.34);
        BackAway(e,angle,dt*70);
        return true;
    }

    bool InCream() {
        foreach(var pool in cream) if(hero.Dist(pool)<pool.r) return true;
        return false;
    }

    void TickCream(double dt) {
        for(int i=cream.Count-1;i>=0;i--) if((cream[i].t-=dt)<=0) cream.RemoveAt(i);
    }

    void ThrowCream(Body e) {
        for(int i=-1;i<=1;i++) {
            double a=e.Aim(hero)+Math.PI/2;
            double x=hero.x+i*46*Math.Cos(a),y=hero.y+i*46*Math.Sin(a);
            if(Blocked(x,y,3)) {x=hero.x+i*18*Math.Cos(a);y=hero.y+i*18*Math.Sin(a);}
            missiles.Add(new Missile(e){x=x,y=y,t=1+(i+1)*.14});
        }
        Sound(Fx.Throw,.44f,e,.74f);
    }

    void ScatterCheese(Body e,double gap) {
        for(int j=2;j<19;j++)
            shots.Add(new Bullet(e,gap+j*Math.PI/10,92));
        Sound(Fx.Bump,.47f,e,.71f);
        Scatter(e.x,e.y,Scrap.Crumb,7,25);
    }

    Body Triage(Body healer) {
        Body patient=null;
        foreach(var ally in foes) {
            if(ally==healer || ally.hp<=0 || ally.type==Speaker || ally.type==Medic ||
               ally.hp>=ally.max || healer.Dist(ally)>160 || !ClearLine(healer,ally,1)) continue;
            if(patient==null || ally.hp/ally.max<patient.hp/patient.max) patient=ally;
        }
        return patient;
    }

    void NewSnackTick(Body e,double dt,double d,double a) {
        var st=e.snack??=new SnackState();
        if(st.rest>0) {
            st.rest=Math.Max(0,st.rest-dt);
            if(e.type==Sprat) BackAway(e,a,32*dt);
            return;
        }
        if(st.healing) {
            var friend=st.patient;
            if(friend==null || friend.hp<=0 || friend.hp>=friend.max || !foes.Contains(friend) ||
               friend.Dist(e)>178 || !ClearLine(e,friend,1)) { st.Rest(.6); return; }
            friend.hp=Math.Min(friend.max,friend.hp+8*dt);
            if((e.cast-=dt)<=0) st.Rest(.65);
            return;
        }
        if(st.dash>0) {
            double ox=e.x,oy=e.y,step=dt*247;
            MoveBody(e,e.angle,step);
            if(hero.Dist(e)<hero.r+e.r && ClearLine(e,hero,0)) Hurt();
            st.dash-=dt;
            if(st.dash<=0 || Math.Abs(e.x-ox-step*Math.Cos(e.angle))>.01 ||
               Math.Abs(e.y-oy-step*Math.Sin(e.angle))>.01) {
                st.Rest(1.5);
                Volley(e,e.angle+Math.PI,7,.38,115);
                Scatter(e.x,e.y,Scrap.Crumb,11,45);
                Sound(Fx.Splinters,.56f,e,.85f);
                Shake(2.6,.19);
                e.t=.95;
            }
            return;
        }
        if(st.jump>0) {
            MoveBody(e,e.angle,75*dt);
            st.jump=Math.Max(0,st.jump-dt);
            if(st.jump<=0) {
                if(d<27) Hurt();
                ScatterCheese(e,e.angle);
                Shake(2.4,.21);
                e.burst=1;e.cast=.47;
            }
            return;
        }
        if(e.cast>0) {
            if(e.type==Sprat && e.cast>.5) e.angle=a;
            e.cast=Math.Max(0,e.cast-dt);
            if(e.cast>0) return;
            e.t=1.55;
            switch(e.type) {
                case BaconXL:
                    st.dash=1.8;
                    Sound(Fx.Rush,.44f,e,.74f);
                    break;
                case OnionXL:
                    ThrowCream(e); st.Rest(.94);e.t=2.35; break;
                case CheeseXL:
                    if(e.burst==0) { st.jump=.64;Sound(Fx.Jump,.42f,e,.73f); }
                    else { ScatterCheese(e,e.angle+.64);st.Rest(2.1);e.burst=0;e.t=.9; }
                    break;
                case Sprat:
                    shots.Add(new Bullet(e,e.angle,326));
                    Sound(Fx.Rail,.49f,e,1.12f);
                    st.Rest(1.26); e.t=.65;break;
                case Medic: Volley(e,e.angle,3,.28,108);Sound(Fx.Bubbles,.37f,e);break;
                case Sunflower:
                    Volley(e,e.angle,2,.86,127);
                    Scatter(e.x,e.y,Scrap.Crumb,6,18);
                    Sound(Fx.Seeds,.52f,e,.72f);st.Rest(.96);e.t=.88;break;
            }
            return;
        }
        double reach=e.type==Sprat?325:e.type==OnionXL?212:Giant(e.type)?183:194;
        if(e.type==Medic && e.t<=0 && (st.patient=Triage(e))!=null) {
            st.healing=true;e.cast=2;e.t=2.45;
            Sound(Fx.Heal,.29f,e,1.34f);return;
        }
        if(d>reach || !ClearLine(e,hero,1)) {
            MoveBody(e,Chase(e,hero),dt*(Giant(e.type)?29:44));
            e.t=Math.Max(0,e.t-dt);return;
        }
        if((e.t-=dt)>0) {
            if(e.type==Sunflower) MoveBody(e,a+(e.pattern%2==0?1:-1)*Math.PI/2,36*dt);
            else if((e.type==Sprat || e.type==OnionXL) && d<138) BackAway(e,a,dt*(e.type==Sprat?46:21));
            else if(Giant(e.type) && d>70 && e.type!=OnionXL) MoveBody(e,a,18*dt);
            return;
        }
        e.pattern++;e.angle=a;e.burst=0;
        e.cast=e.type switch { Sprat=>1.15,BaconXL=>.86,CheeseXL=>.62,OnionXL=>.54,_=>.43 };
        Sound(e.type==Sprat?Fx.Scanner:Fx.Bag,.26f,e,Giant(e.type)?.64f:1.04f);
    }
}
