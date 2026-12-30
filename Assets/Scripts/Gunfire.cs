using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    const int MuzzleHeight=10;
    // Keep floor coordinates for cover and pit checks. Projectiles are drawn at hand height.
    [System.Serializable]
    sealed class Round : Body {
        public readonly Weapon gun;
        public HashSet<Body> struck;
        public double power, remaining, age, fuseLeft, travel, wave, satellite, trail;
        public int signal,rebounds;
        public bool guard,simple;
        public double crossing;
        public bool returning, bounced, special, secondary, charged;
        public bool Pierces => struck!=null && gun!=Weapon.Tesla && gun!=Weapon.Pancake;
        public double Stun => special?.25:0;
        public Body attached,address;

        public Round(Body origin,Weapon gun,double angle,double power):base(origin.x,origin.y) {
            var spec=weapons[(int)gun];
            this.gun=gun;
            this.angle=angle;
            this.power=power;
            speed=spec.velocity;
            remaining=spec.range;
            if(gun is Weapon.Slipper or Weapon.Tesla or Weapon.Pancake or Weapon.Coal or Weapon.Piercer)
                struck=new HashSet<Body>();
        }
    }

    readonly List<Round> roundsInFlight=new();
    double recoil,weaponNotice,barrelAngle;
    double GunAngle => Math.Atan2(mouse.y-hero.y+MuzzleHeight,mouse.x-hero.x);

    void ClearProjectiles() {
        roundsInFlight.Clear();
        gunEffects.Clear();
        recoil=0;
        brokenSpeaker=null;
        shots.Clear();
        vents.Clear();
        missiles.Clear();
        cream.Clear();
        ClearPoisonPools();
        kickX=kickY=0;shakeLeft=0;
        bursts.Clear();
        ResetArsenalState();
    }

    void ReloadGun(bool manual) {
        if(!Armed || mode!=Mode.Play || keys.Contains(KeyCode.Tab) || Teleporting) return;
        int slot=(int)weapon;
        if(manual && weapon==Weapon.Soap) {
            // The last bubble can still be in the air during the automatic reload.
            for(int i=roundsInFlight.Count-1;i>=0;i--) {
                Round ball=roundsInFlight[i];
                if(ball.gun!=Weapon.Soap) continue;
                PopBubble(ball);
                roundsInFlight.RemoveAt(i);
            }
        }
        if(ReloadTime>0 || rounds[slot]==Current.capacity) return;
        charging=false;
        reloadLeft[slot]=ReloadDuration(slot);
        Sound(Fx.Reload,.31f,null,Math.Clamp((float)(.57/reloadLeft[slot]),.58f,1.8f));
    }

    double AttackInterval=>FireInterval((int)weapon)*(weapon==Weapon.Seed?1-.56*spin:1);
    void FireGun(bool special=false,double charge=0) {
        int slot=(int)weapon;
        if(!special && (ReloadTime>0 || rounds[slot]==0)) return;
        var spec=Current;
        if(!special) {
            cd[0]=AttackInterval;
            if(weapon==Weapon.Seed) spin=Math.Min(1,spin+.15);
        }
        recoil=.105;
        barrelAngle=GunAngle;
        double power=PelletPower(slot);
        int count=spec.pellets;
        double spacing=.117;
        if(special) {
            // A second barrel has its own cooldown and does not reset a partial reload.
            switch(weapon) {
                case Weapon.Kvass: count=5; spacing=.14; break;
                case Weapon.Pelmeni: count=12; spacing=.074; power*=.72; break;
                case Weapon.Slipper: count=3; spacing=.26; power*=.9; break;
                case Weapon.Soap: power*=2.15; break;
                case Weapon.Tesla: power*=3.4; break;
            }
            if(Has(Sweep)) power*=Paired(Sweep)?1.5:1.3;
        } else power*=ComboPower();
        Sound(spec.sound,weapon==Weapon.Pelmeni?.48f:weapon==Weapon.Tesla || weapon==Weapon.Scan?.23f:.34f,
            null,special?.79f:1,weapon==Weapon.Scan?.16f:.055f);
        if(weapon>=Weapon.Bus) FireWorkshop(power,special);
        else if(weapon>=Weapon.Ticket) FirePayload(power,special,charge);
        else for(int i=0;i<count;i++) {
            double spread=(i-(count-1)*.5)*spacing;
            var p=new Round(hero,weapon,barrelAngle+spread,power){special=special,remaining=RangeOf(slot)};
            if(special && Has(2)) p.remaining*=1.25;
            if(special && weapon==Weapon.Soap) { p.speed=330; p.remaining=Math.Min(p.remaining,AimDistance); }
            if(weapon==Weapon.Pelmeni) p.speed-=Math.Abs(spread)*140;
            // Sweep out to the muzzle as well, so point-blank shots hit the target or the wall.
            Launch(p);
        }
        if(!special && --rounds[slot]==0) ReloadGun(false);
    }

    void Launch(Round p,double start=18) {
        if(!Fly(p,start)) roundsInFlight.Add(p);
    }

    void StepGuns(double dt) {
        recoil=Math.Max(0,recoil-dt);
        weaponNotice=Math.Max(0,weaponNotice-dt);
        StepArsenal(dt);
        for(int i=1;i<reloadLeft.Length;i++) {
            if(reloadLeft[i]<=0) continue;
            reloadLeft[i]=Math.Max(0,reloadLeft[i]-dt);
            if(reloadLeft[i]==0) {
                rounds[i]=weapons[i].capacity;
                AfterReload((Weapon)i);
                if(i==(int)weapon) Sound(Fx.Clink,.15f);
            }
        }
        for(int i=gunEffects.Count-1;i>=0;i--)
            if(fireClock-gunEffects[i].born>=gunEffects[i].duration) gunEffects.RemoveAt(i);
        for(int i=roundsInFlight.Count-1;i>=0;i--) {
            Round p=roundsInFlight[i];
            p.age+=dt;
            if(p.attached!=null) {
                p.x=p.attached.x; p.y=p.attached.y;
                if((p.fuseLeft-=dt)>0 && p.attached.hp>0) continue;
                PopBubble(p);
            } else {
                if(p.returning) p.angle=p.Aim(hero);
                if(p.gun==Weapon.Mail) SteerMail(p,dt);
                else if(p.gun>=Weapon.Bus) GuideWorkshop(p,dt);
                if(!Fly(p,p.speed*dt)) continue;
            }
            roundsInFlight.RemoveAt(i);
        }
    }

    bool Fly(Round p,double distance) {
        // Substeps also handle frame hitches and the initial travel to the barrel tip.
        while(distance>0) {
            double step=Math.Min(2,distance),x=p.x,y=p.y;
            distance-=step;
            p.Move(p.angle,step);
            if(p.wave!=0 || p.satellite!=0) Curve(p,step);
            p.travel+=step;
            p.remaining-=step;
            if(Blocked(p.x,p.y,2,true,true)) {
                bool wallX=Blocked(p.x,y,2,true,true),wallY=Blocked(x,p.y,2,true,true);
                HitProps(p,4,1);
                p.x=x;p.y=y;
                GunImpact(p);
                if(p.gun==Weapon.Kvass && !p.bounced || p.rebounds>0) {
                    if(p.rebounds>0) {
                        p.rebounds--;
                        p.struck.Clear();
                    } else { p.bounced=true; p.power*=1.5; }
                    p.angle=wallX==wallY?p.angle+Math.PI:wallX?Math.PI-p.angle:-p.angle;
                    if(p.gun>=Weapon.Bus) WorkshopBounce(p);
                    Sound(Fx.Ping,.29f,p);
                    continue;
                }
                return EndFlight(p);
            }
            if(p.gun>=Weapon.Bus) CatchBullets(p);
            if(p.guard || p.special && Has(Parry) || p.gun==Weapon.Signal && p.signal==1) ClearShotsAt(p,11);
            if(p.gun==Weapon.Coal && p.travel>=p.trail) {
                PlaceField(p,1.08,9);
                p.trail=p.travel+13;
            }
            if(p.returning && p.Dist(hero)<9) {
                Sound(Fx.Tuck,.21f,null,1.3f);
                return true;
            }
            if(p.gun==Weapon.Waffle && !p.simple && !p.secondary && p.travel>=p.trail) return EndFlight(p);
            if(!IsDeployable(p)) foreach(var e in foes) {
                if(e.hp<=0 || !TouchesRound(p,e) || (p.struck!=null && !p.struck.Add(e))) continue;
                if(p.gun==Weapon.Soap) {
                    if(p.special) { PopBubble(p);return true; }
                    p.attached=e; p.fuseLeft=.46;
                    return false;
                }
                if(p.gun>=Weapon.Bus) {
                    if(WorkshopHit(p,e)) return true;
                    continue;
                }
                if(p.gun>=Weapon.Ticket) {
                    if(PayloadHit(p,e)) return true;
                    continue;
                }
                Strike(e,p.power,p.angle,p.gun==Weapon.Pelmeni?3:1.5,RoundStun(p));
                GunImpact(p);
                if(p.gun==Weapon.Slipper) {
                    Sound(Fx.Slap,.4f,e);
                    continue; // Each target can be hit once on the way out and once on the way back.
                }
                if(p.gun==Weapon.Tesla) ChainLightning(p,e);
                else Sound(Fx.Heavy,.19f,e,1.3f,.08f);
                return true;
            }
            if(p.remaining<=0) return EndFlight(p);
        }
        return false;
    }

    double RoundStun(Round p) => p.special && Has(3)?.7:p.Stun;

    static bool TouchesRound(Round p,Body e) {
        // Aiming at the head or body of the tall speaker should work as well as aiming at its base.
        if(e.type==Screw && e.fuse>0) return false;
        double height=TargetHeight(e);
        double dx=p.x-e.x,dy=p.y-MuzzleHeight;
        dy-=Math.Clamp(dy,e.y-Math.Max(height-e.r,e.r),e.y-e.r);
        double radius=e.r+(p.gun==Weapon.Slipper?6:p.gun==Weapon.Soap?5:3);
        return dx*dx+dy*dy<=radius*radius;
    }

    bool EndFlight(Round p) {
        if(p.gun==Weapon.Slipper && !p.returning) {
            p.returning=true;
            p.struck.Clear();
            p.speed*=1.3;
            p.angle=p.Aim(hero);
            p.remaining=360;
            return false;
        }
        if(p.gun==Weapon.Soap) PopBubble(p);
        if(p.gun>=Weapon.Bus) FinishWorkshop(p);
        else if(p.gun>=Weapon.Ticket) FinishPayload(p);
        return true;
    }

    void PopBubble(Round p) {
        double radius=p.special?68:40;
        Sound(Fx.Sprout,.32f,p,1.35f);
        GunImpact(p,burst:true);
        foreach(var e in foes) {
            if(e.hp<=0 || p.Dist(e)>radius+e.r || !ClearLine(p,e,0)) continue;
            Strike(e,p.power,p.Aim(e),6,p.special?RoundStun(p):.13);
        }
        HitProps(p,radius,1);
    }

    void ChainLightning(Round p,Body from) {
        for(int hop=0;hop<(p.special?4:2);hop++) {
            Body next=null;
            double range=94;
            foreach(var e in foes) {
                if(e.hp<=0 || p.struck.Contains(e)) continue;
                double d=from.Dist(e);
                if(d>range || !ClearLine(from,e,0)) continue;
                next=e; range=d;
            }
            if(next==null) return;
            p.struck.Add(next);
            Strike(next,p.power*.75,from.Aim(next),0,RoundStun(p));
            ElectricArc(from,next);
            from=next;
        }
    }
}
