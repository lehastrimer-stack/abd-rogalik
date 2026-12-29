using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    const double BoilTime=.67;
    bool charging;
    double pressure,spin,scanLeft;
    Body scanTarget;
    int scanTicks,signalPhase,bankHits;
    readonly List<double> recording=new();
    readonly List<(Round shot,double delay)> followups=new();
    double AimDistance {
        get {
            double x=mouse.x-hero.x,y=mouse.y-hero.y+MuzzleHeight;
            return Math.Max(18,Math.Sqrt(x*x+y*y));
        }
    }

    void ResetArsenalState() {
        charging=false;
        pressure=spin=scanLeft=0;
        scanTarget=null;
        scanTicks=signalPhase=bankHits=activeMagnets=0;
        recording.Clear();
        followups.Clear();
        casts.Clear();
        fields.Clear();
    }

    void ReleaseTrigger() {
        firing=false;
        if(!charging) return;
        charging=false;
        if(mode==Mode.Play && weapon==Weapon.Boiler && roll<=0 && !keys.Contains(KeyCode.Tab))
            FireGun(false,pressure/BoilTime);
    }

    void StepArsenal(double dt) {
        StepCasts(dt);
        if(charging) {
            if(!firing || weapon!=Weapon.Boiler || roll>0) charging=false;
            else if((pressure+=dt)>=BoilTime) {
                charging=false;
                FireGun(false,1);
            }
        }
        if(!firing || ReloadTime>0) spin=Math.Max(0,spin-2.7*dt);
        if(scanLeft>0 && (scanLeft-=dt)<=0) {scanTarget=null;scanTicks=0;}
        for(int i=followups.Count-1;i>=0;i--) {
            var (p,delay)=followups[i];
            delay-=dt;
            if(delay>0) { followups[i]=(p,delay); continue; }
            followups.RemoveAt(i);
            // The direction was locked when the round was queued. The muzzle follows the player.
            p.x=hero.x; p.y=hero.y;
            if(p.gun==weapon && roll<=0) { recoil=.085; barrelAngle=p.angle; }
            Sound(weapons[(int)p.gun].sound,.21f,null,p.secondary?1.26f:1.04f,.04f);
            Launch(p);
        }
        StepFields(dt);
    }

    void QueueShot(Round p,double delay=0) {
        if(delay<=0) Launch(p);
        else followups.Add((p,delay));
    }

    Body Nearest(Body origin,double range,HashSet<Body> ignore=null) {
        Body best=null;
        foreach(var e in foes) {
            if(e.hp<=0 || ignore!=null && ignore.Contains(e)) continue;
            double d=origin.Dist(e);
            if(d>=range || !ClearLine(origin,e,0)) continue;
            best=e; range=d;
        }
        return best;
    }

    void AfterReload(Weapon item) {
        if(item==Weapon.Bank) {
            int n=bankHits; bankHits=0;
            for(int i=0;i<n;i++) {
                var target=Nearest(hero,RangeOf((int)item));
                if(target==null) break;
                QueueShot(new Round(hero,item,hero.Aim(target),PelletPower((int)item)*.67){secondary=true},.067*i);
            }
            if(n>0) Sound(Fx.Receipt,.33f,null,1.42f);
        }
        if(item==Weapon.Tape) {
            ReplayTape(PelletPower((int)item)*.8,false);
            recording.Clear();
        }
    }

    void ReplayTape(double power,bool special) {
        // Space also works on a blank cassette: record one loud shot in the current direction.
        if(recording.Count==0 && special) Launch(new Round(hero,Weapon.Tape,barrelAngle,power*2){special=true,secondary=true});
        for(int n=0;n<recording.Count;n++) {
            double heading=recording[recording.Count-n-1];
            QueueShot(new Round(hero,Weapon.Tape,heading,power){special=special,secondary=true},n*.085);
        }
    }

    void FirePayload(double power,bool special,double charge) {
        double heading=barrelAngle,range=RangeOf((int)weapon)*(special && Has(2)?1.25:1);
        double distance=Math.Min(range,AimDistance);
        Round Make(double spread=0,double multiplier=1) =>
            new(hero,weapon,heading+spread,power*multiplier){special=special,remaining=range};
        void Fan(int n,double step,double factor=1) {
            for(int i=0;i<n;i++) Launch(Make((i-(n-1)*.5)*step,factor));
        }
        // Aim a set of projectiles at actual points across the reticle, even at short range.
        Round Across(double side,double factor=1,double forward=0) {
            double d=Math.Max(18,distance+forward);
            var shot=Make(Math.Atan2(side,d),factor);
            shot.remaining=Math.Min(range,Math.Sqrt(d*d+side*side));
            return shot;
        }

        switch(weapon) {
            case Weapon.Ticket:
                for(int i=0;i<(special?6:3);i++) {
                    var p=Make();
                    if(special || i==2) p.struck=new();
                    QueueShot(p,.066*i);
                }
                break;
            case Weapon.Seed:
                if(special) for(int i=0;i<14;i++)
                    QueueShot(Make(.068*Math.Sin(1.37*i),.78),i*.041);
                else Launch(Make(.018*spin*Math.Sin(rounds[(int)weapon]*3.8)));
                break;
            case Weapon.Scan:
                for(int i=special?-1:0;i<=(special?1:0);i++) {
                    var p=Make(i*.16,special?6.2:1);
                    if(special) p.struck=new();
                    Fly(p,p.remaining+1);
                    BeamFx(hero,p,Current.color,special?.22f:.106f,special?4:2);
                }
                break;
            case Weapon.Brine:
            case Weapon.Firework:
            case Weapon.Rain:
                for(int i=special?-1:0;i<=(special?1:0);i++) {
                    var p=Across(i*(weapon==Weapon.Rain?60:41),special?.84:1);
                    if(weapon==Weapon.Rain) Lob(p);
                    else Launch(p);
                }
                break;
            case Weapon.Ice:
                Launch(Make(0,special?2.45:1));
                break;
            case Weapon.Boiler: {
                double heat=special?1:Math.Clamp(charge,0,1);
                var p=Make(0,1+3.45*heat*heat);
                p.charged=heat>.86;
                p.speed+=heat*98;
                if(p.charged) { p.remaining=distance; Sound(Fx.Fumes,.29f,null,1.35f); }
                Launch(p);
                break;
            }
            case Weapon.Mail:
                Fan(special?3:1,.46);
                break;
            case Weapon.Pancake:
                for(int i=0;i<(special?3:1);i++) QueueShot(Make(),i*.105);
                break;
            case Weapon.Karaoke:
                for(int i=special?-1:0;i<=(special?1:0);i++)
                for(int sign=-1;sign<=1;sign+=2) {
                    var p=Make(i*.19,special?1.12:1);
                    p.wave=sign*9;
                    Launch(p);
                }
                break;
            case Weapon.Bank:
                for(int i=special?-2:0;i<=(special?2:0);i++) {
                    var p=Make(i*.095);
                    if(special) p.struck=new();
                    Launch(p);
                }
                break;
            case Weapon.Paint:
                Launch(special?Across(0,2.4):Make());
                break;
            case Weapon.Corn:
                Launch(Across(0,special?1.6:1));
                break;
            case Weapon.Coal:
                Fan(special?3:1,.22);
                break;
            case Weapon.Alarm:
                if(special && DetonateAlarms()) break;
                Launch(Across(0));
                break;
            case Weapon.Thread:
                if(special) {
                    Launch(Across(0,1,39));
                    Launch(Across(-39,1,-22));
                    Launch(Across(39,1,-22));
                } else Launch(Across(0));
                break;
            case Weapon.Piercer:
                Launch(Make());
                if(special) QueueShot(Make(),.116);
                break;
            case Weapon.Magnet:
            case Weapon.Disco:
                Launch(Across(0,special?1.36:1));
                break;
            case Weapon.Tape:
                if(special) ReplayTape(power,true);
                else {
                    if(recording.Count<Current.capacity) recording.Add(heading);
                    Launch(Make());
                }
                break;
            case Weapon.Orbit:
                for(int i=0;i<(special?2:1);i++) {
                    double spread=special?(i==0?-.067:.067):0;
                    var main=Make(spread);
                    Launch(main);
                    for(int j=0;j<3;j++) {
                        var p=Make(spread,.34);
                        p.satellite=(j+1)*Math.PI*2/3;
                        Launch(p);
                    }
                }
                break;
            case Weapon.Signal:
                if(special) for(int i=0;i<3;i++) {
                    var p=Make();p.signal=2;
                    QueueShot(p,i*.105);
                } else {
                    var p=Make(); p.signal=signalPhase;
                    signalPhase=(signalPhase+1)%3;
                    Launch(p);
                }
                break;
            case Weapon.Builder:
                if(special) { Launch(Across(-51)); Launch(Across(51)); }
                else Launch(Across(0));
                break;
        }
    }

    static double OffsetAt(Round p,double d) => p.crossing>0
        ?p.wave*Math.Sin(Math.PI*Math.Min(1,d/p.crossing)) : p.wave!=0
        ?p.wave*Math.Sin(d*.067)
        :Math.Min(13,d*.48)*Math.Sin(p.satellite+d*.091);

    static void Curve(Round p,double step) {
        double d=OffsetAt(p,p.travel+step)-OffsetAt(p,p.travel);
        p.Move(p.angle+Math.PI*.5,d);
        if(p.satellite==0) return;
        // A second offset along the trajectory keeps the three moons in a circular orbit.
        double X(double t)=>Math.Min(13,t*.48)*.8*Math.Cos(p.satellite+t*.091);
        p.Move(p.angle,X(p.travel+step)-X(p.travel));
    }

    void SteerMail(Round p,double dt) {
        // A paper plane can bank, but it cannot turn through a wall or teleport to a target.
        if((p.fuseLeft-=dt)>0) return;
        p.fuseLeft=.037;
        var target=p.address!=null && p.address.hp>0 && ClearLine(p,p.address,0)?p.address:Nearest(p,196);
        if(target==null) return;
        double delta=p.Aim(target)-p.angle;
        p.angle+=Math.Clamp(Math.Atan2(Math.Sin(delta),Math.Cos(delta)),-.25,.25);
    }

    void ClearShotsAt(Body p,double radius) {
        bool removed=false;
        for(int i=shots.Count-1;i>=0;i--) {
            if(p.Dist(shots[i])>radius) continue;
            shots.RemoveAt(i);
            removed=true;
        }
        if(removed) Sound(Fx.Parry,.3f,p);
    }

    bool PayloadHit(Round p,Body e) {
        double n=p.power,stun=RoundStun(p);
        switch(p.gun) {
            case Weapon.Scan:
                if(!p.special) {
                    scanTicks=scanTarget==e?Math.Min(8,scanTicks+1):0;
                    scanLeft=.175; scanTarget=e;
                    n*=1+.143*scanTicks;
                }
                break;
            case Weapon.Brine:
            case Weapon.Firework:
                FinishPayload(p);
                return true;
            case Weapon.Ice:
                if(p.special || ++e.frost>=3) {
                    e.chilled=0; e.frost=0;
                    stun=.8;
                    n+=p.power*(p.special?.92:1.55);
                    ImpactRing(p,25);
                    Sound(Fx.Glass,.45f,p,1.26f);
                } else e.chilled=1.6;
                break;
            case Weapon.Boiler:
                if(p.charged) { FinishPayload(p);return true; }
                break;
            case Weapon.Bank:
                if(!p.special && !p.secondary) bankHits=Math.Min(weapons[(int)p.gun].capacity,bankHits+1);
                break;
            case Weapon.Paint:
                if(p.special && !p.secondary) { FinishPayload(p);return true; }
                e.marked=4;
                break;
            case Weapon.Piercer:
                n*=1+Math.Min(1.48,p.travel/177);
                break;
            case Weapon.Signal:
                if(p.signal==0) stun=Math.Max(stun,.45);
                if(p.signal==2) n*=2;
                break;
        }
        Strike(e,n,p.angle,p.gun==Weapon.Scan?0:1,stun);
        GunImpact(p);
        if(p.gun==Weapon.Pancake && p.struck.Count<4) {
            Body next=Nearest(p,138,p.struck);
            if(next!=null) {
                p.angle=p.Aim(next);
                Sound(Fx.Slap,.34f,e,1.14f);
                return false;
            }
        }
        if(p.gun==Weapon.Corn && !p.secondary) FinishPayload(p);
        if(p.gun==Weapon.Pancake && p.rebounds>0) return false;
        if(p.gun==Weapon.Thread) PlacePin(p);
        if(p.gun!=Weapon.Scan) Sound(Fx.Heavy,.16f,e,1.34f,.09f);
        return !p.Pierces;
    }

    void FinishPayload(Round p) {
        if(p.secondary) return;
        switch(p.gun) {
            case Weapon.Brine:
                BurstAt(p,29,p.power,Fx.Splash);
                PlaceField(p,2.1,29);
                break;
            case Weapon.Boiler:
                if(p.charged) BurstAt(p,43,p.power,Fx.Boom,6);
                break;
            case Weapon.Paint:
                if(p.special) BurstAt(p,68,p.power,Fx.Slap);
                break;
            case Weapon.Corn: {
                int count=p.special?12:6;
                Sound(Fx.Sprout,.31f,p,1.3f);
                ImpactRing(p,19);
                for(int i=0;i<count;i++) {
                    var q=new Round(p,p.gun,p.angle+Math.PI*2*i/count,p.power*.28) {
                        secondary=true,remaining=81,speed=183,special=p.special
                    };
                    // Fragments start around the impact point, never inside the parent target.
                    q.Move(q.angle,6);
                    if(!Blocked(q.x,q.y,2,true,true)) roundsInFlight.Add(q);
                }
                break;
            }
            case Weapon.Firework:
                BurstAt(p,29,p.power,Fx.Salute);
                PlaceField(p,.27,48);
                break;
            case Weapon.Alarm:
                if(p.special) BurstAt(p,51,p.power,Fx.Boom);
                else PlaceField(p,3,44);
                break;
            case Weapon.Thread:
                if(!p.special) BurstAt(p,12,p.power,Fx.Pin);
                PlacePin(p);
                break;
            case Weapon.Magnet:
                BurstAt(p,38,p.power,Fx.Magnet);
                PlaceField(p,1.85,p.special?96:63);
                break;
            case Weapon.Builder:
                PlaceField(p,2,218);
                break;
            case Weapon.Disco:
                PlaceField(p,2.15,p.special?132:107);
                break;
        }
    }

    void BurstAt(Round p,int radius,double power,Fx sound,double push=2) {
        Sound(sound,.4f,p);
        ImpactRing(p,radius);
        foreach(var e in foes) {
            if(e.hp<=0 || p.Dist(e)>radius+e.r || !ClearLine(p,e,0)) continue;
            if(p.gun==Weapon.Paint) e.marked=4;
            if(p.gun==Weapon.Brine) e.poison=Math.Max(1.3,e.poison);
            Strike(e,power,p.Aim(e),push,RoundStun(p));
        }
        HitProps(p,radius,1);
        if(p.special && Has(Parry)) ClearShotsAt(p,radius);
    }
}
