using System;

public partial class Abdrogalik {
    const int PlaneDrone=24,FpvDrone=25,Valve=26,Shutter=27,HexNut=28,Screw=29,Bolts=30,OilBoss=31;
    static bool IndustrialFoe(int type)=>type>=PlaneDrone && type<=Bolts;
    static bool IsBoss(int type)=>type is Speaker or Neighbor or OilBoss;

    const double FpvRadius=43,FpvDelay=.52,DrillRadius=29,DrillDelay=.73;
    const double PlaneSpeed=174,NutSpeed=221,FpvSpeed=248;
    static double IndustrialWindup(int type)=>type switch {
        PlaneDrone=>.78,FpvDrone=>.56,Valve=>.8,Shutter=>1.08,HexNut=>.67,Screw=>.39,_=>.63
    };
    static double IndustrialRush(int type)=>type switch {
        PlaneDrone=>1.18,FpvDrone=>.72,_=>1.19
    };
    static double RushSpeed(int type)=>type switch {
        PlaneDrone=>PlaneSpeed,FpvDrone=>FpvSpeed,_=>NutSpeed
    };

    void TickIndustrialFoe(Body e,double dt) {
        if(e.fuse>0) {
            if(e.type==Screw || e.type==FpvDrone && e.burst==1) {
                e.fuse=Math.Max(0,e.fuse-dt);
                if(e.fuse>0) return;
                bool drone=e.type==FpvDrone;
                double r=drone?FpvRadius:DrillRadius;
                if(hero.Dist(e)<r && ClearLine(e,hero,0)) Hurt();
                ShowStrike(StrikeRow.Shock,e.x,e.y,r);
                Shake(drone?2.3:1.6,.15);
                if(drone) {e.hp=0;ExplosionMarks(e);}
                else {e.t=1.86;Sound(Fx.Clink,.52f,e,.72f);Scatter(e.x,e.y,Scrap.Metal,6,16);}
            } else IndustrialDash(e,dt);
            return;
        }
        if(e.cast>0) {
            e.cast=Math.Max(0,e.cast-dt);
            if(e.cast<=0) IndustrialAttack(e);
            return;
        }
        e.t-=dt;
        double d=e.Dist(hero);
        int reach=e.type switch {FpvDrone=>135,HexNut=>151,Screw=>165,Valve=>146,_=>192};
        bool rush=e.type is PlaneDrone or FpvDrone or HexNut;
        // A hero pressed against a wall is still a valid target for a dash.
        // The dash itself stops at the full body radius.
        bool clear=e.type==Screw || ClearLine(e,hero,rush?Math.Min(hero.r,e.r):2);
        if(e.t<=0 && d<=reach && clear) {
            e.angle=e.Aim(hero);
            e.burst=0;
            e.cast=IndustrialWindup(e.type);
            Sound(e.type switch {
                FpvDrone=>Fx.Fuse,PlaneDrone=>Fx.Wind,Valve=>Fx.Kettle,Shutter=>Fx.Shut,
                HexNut=>Fx.Spin,Screw=>Fx.Rattle,_=>Fx.Reload
            },.31f,e,e.type==Screw?1.32f:.94f);
            return;
        }
        if(!clear || d>reach*.72) {
            double speed=e.type switch {FpvDrone=>87,PlaneDrone=>66,HexNut=>50,Shutter=>29,_=>41};
            MoveBody(e,Chase(e,hero),dt*speed);
        } else if(e.type is FpvDrone or PlaneDrone) {
            MoveBody(e,e.Aim(hero)+(e.pattern%2==0?1:-1)*Math.PI/2,36*dt);
        }
    }

    void IndustrialAttack(Body e) {
        switch(e.type) {
            case PlaneDrone:
            case FpvDrone:
            case HexNut:
                e.fuse=IndustrialRush(e.type);
                Sound(Fx.Rush,.44f,e,e.type==FpvDrone?1.39f:.92f);
                break;
            case Valve:
                Volley(e,e.angle,4,Math.PI/2,103);
                Sound(Fx.Splash,.36f,e,1.3f);
                e.angle+=Math.PI/8;
                if(++e.burst<3) e.cast=.32;
                else e.t=1.88;
                break;
            case Shutter:
                for(int n=-2;n<=2;n++) {
                    var shot=new Bullet(e,e.angle,158);
                    shot.Move(e.angle+Math.PI/2,n*11);
                    if(!Blocked(shot.x,shot.y,2,true,true) && ClearLine(e,shot,0)) shots.Add(shot);
                }
                Sound(Fx.Rail,.46f,e,.68f);
                e.t=2.06;
                break;
            case Screw:
                // Lock a free patch under the hero once. The drill cannot follow a dodge.
                var spot=RoomSpot(room,new UnityEngine.Vector2Int((int)hero.x,(int)hero.y),(int)e.r+2,0,e);
                if(spot.HasValue) {
                    e.x=spot.Value.x;e.y=spot.Value.y;e.fuse=DrillDelay;
                    Sound(Fx.Spin,.34f,e,1.3f);
                } else e.t=.5;
                break;
            case Bolts:
                shots.Add(new Bullet(e,e.angle,168));
                Sound(Fx.Ping,.38f,e,1+e.burst*.14f);
                if(++e.burst<3) {e.angle=e.Aim(hero);e.cast=.33;}
                else e.t=1.64;
                break;
        }
    }

    void IndustrialDash(Body e,double dt) {
        double x=e.x,y=e.y;
        MoveBody(e,e.angle,RushSpeed(e.type)*Math.Min(dt,e.fuse));
        e.fuse=Math.Max(0,e.fuse-dt);
        bool hitX=e.x==x && Math.Abs(Math.Cos(e.angle))>.001;
        bool hitY=e.y==y && Math.Abs(Math.Sin(e.angle))>.001;
        bool wall=hitX || hitY;
        if(e.type==FpvDrone) {
            if(e.Dist(hero)>16 && !wall && e.fuse>0) return;
            e.burst=1;e.fuse=FpvDelay;
            Sound(Fx.Clock,.46f,e,1.54f);
            return;
        }
        if(e.type==PlaneDrone) {
            if(e.burst<3 && e.fuse<=IndustrialRush(PlaneDrone)-.32*e.burst) {
                for(int side=-1;side<=1;side+=2) {
                    var shot=new Bullet(e,e.angle-side*.075,208);
                    shot.Move(e.angle+Math.PI/2,side*14);
                    if(!Blocked(shot.x,shot.y,2,true,true) && ClearLine(e,shot,0)) shots.Add(shot);
                }
                Sound(Fx.Shot,.32f,e,1.24f);
                e.burst++;
            }
        } else {
            if(e.Dist(hero)<e.r+hero.r && ClearLine(e,hero,0)) Hurt();
            if(wall && e.burst==0 && e.fuse>0) {
                e.angle=hitX && hitY?e.angle+Math.PI:hitX?Math.PI-e.angle:-e.angle;
                e.burst=1;
                Sound(Fx.Ping,.47f,e,.84f);
                ShowStrike(StrikeRow.Spark,e.x,e.y,19);
                return;
            }
        }
        if(wall || e.fuse<=0) {e.fuse=0;e.t=1.42;e.pattern++;}
    }
}
