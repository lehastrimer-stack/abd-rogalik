using System;
using System.Collections.Generic;

public partial class Abdrogalik {
    const int OilHealth=2100;
    const double OilLife=4.8,OilPoolRadius=15,JetRadius=22,JetActive=.26,JetFade=.47;
    const double OilOpening=1.8,OilSlamRadius=61;

    enum OilMove { Gather, Drift, Columns, Melt, Flow, Rise, Exposed, Slam }

    [Serializable]
    sealed class OilJet {
        public double x,y,left,delay;
        public OilJet(double x,double y,double delay) {
            this.x=x;this.y=y;left=this.delay=delay;
        }
    }

    [Serializable]
    sealed class OilFight {
        public OilMove move=OilMove.Gather;
        public double left=1.28,duration=1.28,travel,trail;
        public int attack;
        public readonly List<OilJet> jets=new();
        public double Progress=>Math.Clamp(1-left/duration,0,1);
        public void Begin(OilMove next,double seconds) {
            move=next;left=duration=seconds;
        }
    }

    static double OilArmor(Body e)=>e.oil?.move switch {
        OilMove.Flow=>.75,OilMove.Exposed=>0,_=>.35
    };

    // The target of each eruption is fixed when the warning appears.
    // Once scheduled, jets keep their timing even if the boss is stunned.
    void CallOilJets(Body e) {
        var f=e.oil;
        double a=e.Aim(hero)+Math.PI/2;
        bool angry=Angry(e);
        int count=angry?3:2;
        double warn=angry?.76:.91;
        var b=interiors[room];
        void Mark(double x,double y,double delay) {
            if(x<b.x+4 || x>b.xMax-4 || y<b.y+4 || y>b.yMax-4 || Blocked(x,y,3)) return;
            f.jets.Add(new OilJet(x,y,delay));
        }
        Mark(hero.x,hero.y,warn);
        for(int k=1;k<=count;k++) {
            double turn=f.attack%6==1?0:(k%2==1?.36:-.36);
            foreach(int side in new[]{-1,1}) {
                double d=side*k*48;
                Mark(hero.x+Math.Cos(a+turn)*d,hero.y+Math.Sin(a+turn)*d,warn+.105*k);
            }
        }
        f.Begin(OilMove.Columns,warn+count*.105+.68);
        Sound(Fx.Bubbles,.57f,e,.66f);
        Sound(Fx.SubBass,.34f,e,.78f);
    }

    void TickOilJets(OilFight fight,double dt) {
        for(int i=fight.jets.Count-1;i>=0;i--) {
            var jet=fight.jets[i];
            jet.left-=dt;
            if(jet.left>0) continue;
            if(jet.left<=-JetFade) { fight.jets.RemoveAt(i);continue; }
            if(jet.left+dt>0) {
                Shake(1.9,.13);
                SoundAt(Fx.Splash,.52f,jet.x,jet.y,.73f,.08f);
                SoundAt(Fx.Heavy,.4f,jet.x,jet.y,.68f,.08f);
            }
            double dx=hero.x-jet.x,dy=hero.y-jet.y;
            if(jet.left>=-JetActive && dx*dx+dy*dy<JetRadius*JetRadius) Hurt();
        }
    }

    // The silhouette extends well past the hitbox. Keep the hands on the floor
    // and leave room for the raised fists above the tank and the HUD below it.
    bool InsideOilCourt(double x,double y) {
        if(!InIndustrial || room!=bossRoom) return true;
        var b=interiors[room];
        return x>=b.x+45 && x<=b.xMax-45 && y>=b.y+38 && y<=b.yMax-30;
    }

    void MeltOil(Body e) {
        var f=e.oil;
        // Project a single straight path before submerging. If the hero has
        // backed into a corner, return across the open part of the arena.
        double FreeRun(double angle) {
            int length=0;
            double dx=Math.Cos(angle),dy=Math.Sin(angle);
            while(length<320) {
                double x=e.x+(length+4)*dx,y=e.y+(length+4)*dy;
                if(!InsideOilCourt(x,y) || Blocked(x,y,e.r)) break;
                length+=4;
            }
            return length;
        }
        e.angle=e.Aim(hero);
        f.travel=FreeRun(e.angle);
        if(f.travel<96) {
            e.angle=e.Aim(center);
            f.travel=FreeRun(e.angle);
        }
        f.trail=0;
        f.Begin(OilMove.Melt,.76);
        Sound(Fx.Fumes,.57f,e,.67f);
    }

    void FlowOil(Body e,double dt) {
        var f=e.oil;
        if(f.trail<=0) {
            poisonPools.Add(new Body(e.x,e.y,OilBoss){r=OilPoolRadius,t=OilLife,pattern=poisonPools.Count});
            f.trail+=11;
            Sound(Fx.Splash,.21f,e,.68f,.24f);
        }
        double step=f.travel*Math.Min(f.left,dt)/f.duration;
        MoveBody(e,e.angle,step);
        f.trail-=step;
    }

    void TickOilBoss(Body e,double dt) {
        var f=e.oil??=new OilFight();
        bool angry=Angry(e);
        if(f.move==OilMove.Flow) FlowOil(e,dt);
        if(f.move==OilMove.Drift && e.Dist(hero)>58) {
            double step=dt*(angry?52:39),angle=Chase(e,hero);
            if(InsideOilCourt(e.x+step*Math.Cos(angle),e.y+step*Math.Sin(angle))) MoveBody(e,angle,step);
        }
        if((f.left-=dt)>0) return;
        switch(f.move) {
            case OilMove.Gather:
                Sound(Fx.Splash,.55f,e,.74f);
                f.Begin(OilMove.Drift,.76);break;
            case OilMove.Drift:
                switch(f.attack++%3) {
                    case 0: CallOilJets(e);break;
                    case 1: MeltOil(e);break;
                    default:
                        e.angle=e.Aim(hero);
                        f.Begin(OilMove.Slam,angry?.74:.93);
                        Sound(Fx.Rush,.44f,e,.72f);break;
                }
                break;
            case OilMove.Melt:
                f.Begin(OilMove.Flow,Math.Max(.38,f.travel/(angry?232:191)));
                Sound(Fx.Splash,.59f,e,.66f);break;
            case OilMove.Flow:
                f.Begin(OilMove.Rise,.62);
                Sound(Fx.Bubbles,.47f,e,.79f);break;
            case OilMove.Rise:
                f.Begin(OilMove.Exposed,OilOpening);
                Sound(Fx.Glass,.45f,e,.77f);break;
            case OilMove.Slam:
                if(e.Dist(hero)<OilSlamRadius && ClearLine(e,hero,0)) Hurt();
                ShowStrike(StrikeRow.Shock,e.x,e.y,OilSlamRadius);
                Volley(e,e.angle,angry?7:5,.245,angry?139:116);
                Shake(3.1,.19);Sound(Fx.Heavy,.65f,e,.64f);
                f.Begin(OilMove.Drift,angry?.87:1.26);break;
            default:
                f.Begin(OilMove.Drift,angry?.69:1.06);break;
        }
    }

    void OilDown(Body e) {
        e.oil?.jets.Clear();
        shots.RemoveAll(b=>b.type==OilBoss);
        poisonPools.RemoveAll(p=>p.type==OilBoss);
        if(poisonPools.Count==0) poisonLeft=poisonTick=0;
        LeaveBody(e);
        ShowStrike(StrikeRow.Shock,e.x,e.y,81);
        Sound(Fx.SubBass,.71f,e,.62f);
        Sound(Fx.Splash,.74f,e,.68f);
        Shake(4,.3);
    }
}
