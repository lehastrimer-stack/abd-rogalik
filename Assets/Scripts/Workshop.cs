using System;
using UnityEngine;

public partial class Abdrogalik {
    // All thirty use the same swept collisions, ammo, reloads and rank modifiers
    // as the other guns. Capture origin, damage and reach before scheduling a burst.
    void FireWorkshop(double power,bool special) {
        double heading=barrelAngle;
        int id=(int)weapon;
        double range=RangeOf(id)*(special && Has(2)?1.25:1);
        double focus=Math.Min(AimDistance,range);
        int left=rounds[id],used=Current.capacity-left;
        Round Make(double spread=0,double factor=1,int rebounds=0,bool through=false) {
            var p=new Round(hero,weapon,heading+spread,power*factor) {
                special=special,remaining=range,rebounds=rebounds
            };
            if(through || rebounds>0) p.struck=new();
            return p;
        }
        void Fan(int count,double width,double strength=1,int rebounds=0,bool through=false) {
            for(int j=0;j<count;j++) Launch(Make((j-(count-1)*.5)*width,strength,rebounds,through));
        }
        void Burst(int count,double interval,double factor) {
            for(int j=0;j<count;j++) QueueShot(Make(0,factor),j*interval);
        }
        switch(weapon) {
            case Weapon.Bus:
            case Weapon.Toast: {
                bool bus=weapon==Weapon.Bus;
                int count=bus?special?3:1:special?4:2;
                for(int j=0;j<count;j++) {
                    var p=Make(0,special && bus?.84:1,through:true);
                    p.crossing=focus;
                    p.wave=(j-(count-1)*.5)*(bus?22:14);
                    Launch(p);
                }
                break;
            }
            case Weapon.Borscht: Fan(special?3:1,.165,special?.79:1);break;
            case Weapon.Cuckoo:
            case Weapon.Bee: {
                bool bee=weapon==Weapon.Bee;
                int count=special?5:Current.pellets;
                for(int j=0;j<count;j++) {
                    int sign=j%2==0?1:-1;
                    var p=Make(j==0?0:sign*(bee?.24:.12),special && bee && j==0?2:1);
                    p.signal=j;
                    p.address=Nearest(p,range);
                    QueueShot(p,j*(bee?.054:.108));
                }
                break;
            }
            case Weapon.Bowling: Launch(Make(0,special?1.32:1,special?3:0));break;
            case Weapon.Pencil:
                if(special) Fan(7,.097,1.81,through:true);
                else Launch(Make(0,1+used*.17,through:left==1));
                break;
            case Weapon.Jelly: Fan(special?3:1,.146,.98,special?2:1);break;
            case Weapon.Duck:
                for(int j=special?-1:0;j<=(special?1:0);j++) {
                    var p=Make(j*.129,special?1.3:1);
                    p.wave=(j==0?1:-1)*(left%2==0?6:-6);
                    Launch(p);
                }
                break;
            case Weapon.Mustard:
                if(!special) Launch(Make());
                else for(int j=0;j<4;j++) foreach(int sign in new[]{-1,1})
                    QueueShot(Make(sign*.033,.9),j*.063);
                break;
            case Weapon.Chimney: Launch(Make(0,special?1.62:1));break;
            case Weapon.Drum: Burst(special?5:1,.078,special?.61:1);break;
            case Weapon.Saw: Fan(special?3:1,.17,special?1.17:1,1);break;
            case Weapon.Elastic:
            case Weapon.Squash: {
                int count=!special?1:weapon==Weapon.Elastic?2:3;
                for(int j=0;j<count;j++) {
                    var p=Make(0,weapon==Weapon.Squash?1-.22*j:special?1.24:1,through:true);
                    p.signal=j;
                    p.secondary=j>0;
                    QueueShot(p,j*.145);
                }
                break;
            }
            case Weapon.Waffle:
                for(int i=0;i<(special?2:1);i++) {
                    var p=Make(0,special?1.09:1);
                    p.trail=Math.Min(93,focus*.67);
                    QueueShot(p,i*.145);
                }
                break;
            case Weapon.Nut: {
                Launch(Make(0,special?2:1));
                if(special) for(int j=0;j<2;j++) {
                    var p=Make(0,1.56,through:true);
                    p.satellite=.08+j*Math.PI;
                    Launch(p);
                }
                break;
            }
            case Weapon.Photo: Burst(special?3:1,.176,special?.64:1);break;
            case Weapon.Bell: Fan(special?3:1,.168,special?.68:1);break;
            case Weapon.Fish: Fan(special?5:1,.14,special?1.3:1);break;
            case Weapon.Microwave: Burst(special?8:1,.054,special?.76:1);break;
            case Weapon.Snow:
                Fan(special?3:1,.163,special?1.5:1,through:special);
                break;
            case Weapon.Foam:
                if(!special) Fan(2,.056);
                else for(int j=0;j<3;j++)
                    for(int i=-4;i<=4;i++) QueueShot(Make(i*.073,1.32),j*.092);
                break;
            case Weapon.Tea: Burst(special?2:1,.114,special?1.54:1);break;
            case Weapon.Fork: Fan(special?3:1,.13,special?1.43:1,through:true);break;
            case Weapon.Domino:
                for(int i=0;i<(special?2:1);i++) {
                    int dots=special?6:used+1;
                    var p=Make(0,1+.21*dots,special?1:0,dots==6);
                    p.signal=dots;
                    QueueShot(p,i*.133);
                }
                break;
            case Weapon.Berry: Fan(special?3:1,.152,special?.87:1);break;
            case Weapon.Umbrella:
                for(int j=special?-4:-1;j<=(special?4:1);j++) {
                    var p=Make(j*(special?.083:.063),special?1.55:1,through:true);
                    p.signal=Math.Sign(j);
                    Launch(p);
                }
                break;
            case Weapon.Pool: Fan(special?3:1,.285,special?1.38:1,3);break;
            case Weapon.Doll: Burst(special?2:1,.181,special?.82:1);break;
        }
    }

    // Secondary fragments can't split forever. Each gets its own origin and
    // stays in this room even when the owner changes guns.
    void Shards(Round p,int count,double spread,double damage,double distance,double angle) {
        for(int j=0;j<count;j++) {
            double a=angle+(j-(count-1)*.5)*spread;
            var q=new Round(p,p.gun,a,p.power*damage) {
                secondary=true,signal=p.signal+1,remaining=distance,special=p.special,speed=p.speed*.91
            };
            if(p.gun==Weapon.Bowling || p.gun==Weapon.Berry) {
                q.struck=new();
                if(p.address!=null) q.struck.Add(p.address);
            }
            q.Move(a,3);
            if(!Blocked(q.x,q.y,2,true,true)) roundsInFlight.Add(q);
        }
    }

    void FinishWorkshop(Round p) {
        if(p.simple) return;
        switch(p.gun) {
            case Weapon.Borscht:
                foreach(var e in foes) if(Affects(p,e,38)) {
                    if(e.poison>0) Strike(e,p.power*.38,p.angle);
                    if(p.special) e.poison=Math.Max(1.33,e.poison);
                }
                BurstAt(p,38,p.power,Fx.Splash,1);
                break;
            case Weapon.Bowling when !p.secondary:
                Shards(p,5,.28,.45,139,p.angle);
                Sound(Fx.Clink,.43f,p);
                break;
            case Weapon.Chimney:
                BurstAt(p,(p.special?51:31)+p.signal*4,p.power,Fx.Boom,6);
                break;
            case Weapon.Waffle when !p.secondary:
                Shards(p,p.special?5:3,.154,p.special?.36:.38,p.remaining>0?p.remaining:97,p.angle);
                ImpactRing(p,13);break;
            case Weapon.Bell: PlaceField(p,.27,44);break;
            case Weapon.Berry when !p.secondary:
                Shards(p,8,Math.PI*.25,.26,94,p.angle);
                ImpactRing(p,23);break;
            case Weapon.Squash:
                BurstAt(p,31,p.power*.34,Fx.Sprout);break;
            case Weapon.Doll when p.signal<2:
                Shards(p,2,.56,.31,105-32*p.signal,p.angle);
                ImpactRing(p,p.signal==0?25:13);
                Sound(Fx.Cork,.29f,p,1.3f+p.signal*.34f,.038f);
                break;
        }
    }

    void GuideWorkshop(Round p,double dt) {
        if(p.simple) {
            if(p.address!=null) SteerMail(p,dt);
            return;
        }
        // A bird or a bee can round a corner, but never see through a wall.
        if((p.gun==Weapon.Bee || p.gun==Weapon.Cuckoo) && p.signal!=0) SteerMail(p,dt);
        if(p.gun==Weapon.Nut && p.satellite==0 && (p.fuseLeft-=dt)<=0) {
            p.fuseLeft=.04;
            Body target=null;
            double range=179;
            foreach(var e in foes) if(e.magnetized>0 && Affects(p,e,range) && p.Dist(e)<range) {
                range=p.Dist(e);target=e;
            }
            if(target==null) return;
            double delta=p.Aim(target)-p.angle;
            p.angle+=Math.Clamp(Math.Atan2(Math.Sin(delta),Math.Cos(delta)),-.36,.36);
        }
    }

    void CatchBullets(Round p) {
        if(p.simple) return;
        if(p.gun==Weapon.Foam) {ClearShotsAt(p,8);return;}
        bool duck=p.gun==Weapon.Duck,sweep=p.special && p.gun==Weapon.Umbrella;
        if(!duck && !sweep && p.gun!=Weapon.Chimney || duck && p.signal>0) return;
        double reach=duck?11:sweep?13:p.special?32:17;
        for(int i=shots.Count-1;i>=0;i--) {
            var bullet=shots[i];
            if(p.Dist(bullet)>reach || !ClearLine(p,bullet,0)) continue;
            shots.RemoveAt(i);
            Sound(Fx.Parry,.29f,p);
            ImpactRing(p,11);
            if(sweep) {
                roundsInFlight.Add(new Round(bullet,p.gun,bullet.angle+Math.PI,12*PowerBoost((int)p.gun)) {
                    simple=true,secondary=true
                });
            } else if(duck) {
                p.signal=1;p.power*=2;p.charged=true;return;
            } else if(p.signal<5) {
                p.signal++;
                p.power*=1.17;
                p.charged=true;
            }
        }
    }
    void WorkshopBounce(Round p) {
        if(p.gun==Weapon.Pool) {
            var e=Nearest(p,Math.Min(290,p.remaining));
            if(e!=null) p.angle=p.Aim(e);
            p.power*=.66;
        } else if(p.gun==Weapon.Saw) p.speed=Math.Max(220,p.speed*.9);
        else if(p.gun==Weapon.Jelly) p.power*=1.15;
        if(p.gun>=Weapon.Bus) ImpactRing(p,12);
    }

    bool JumpTarget(Round p,Body last) {
        int max=p.gun==Weapon.Elastic?(p.special?5:2):3;
        if(p.struck.Count>=max) return false;
        var next=Nearest(p,Math.Min(p.remaining,167),p.struck);
        if(next==null) return false;
        p.angle=p.Aim(next);
        p.power*=.87;
        BeamFx(last,next,ShotTint(p),.16f,1);
        return true;
    }

    bool WorkshopHit(Round p,Body e) {
        double power=p.power,stun=RoundStun(p),push=1.5,angle=p.angle;
        if(!p.simple) switch(p.gun) {
            case Weapon.Bus:
                p.power*=1.24;p.speed=Math.Min(650,p.speed*1.35);push=7;break;
            case Weapon.Borscht:
            case Weapon.Chimney:
                FinishWorkshop(p);
                return true;
            case Weapon.Bowling:
                if(!p.secondary) {p.address=e;push=21;FinishWorkshop(p);}
                break;
            case Weapon.Jelly:
                e.chilled=Math.Max(e.chilled,p.special?2.16:1.26);break;
            case Weapon.Mustard:
                if(e.chilled>0) power*=1.75;
                e.scorched=Math.Max(e.scorched,p.special?2:.76);break;
            case Weapon.Drum:
                p.address=e;
                PlaceField(p,.28,13);break;
            case Weapon.Saw: p.speed=Math.Max(155,p.speed*.74);break;
            case Weapon.Bee: if(p.special && p.signal==0) e.marked=3.5;break;
            case Weapon.Elastic:
            case Weapon.Fish:
                if(e.type is not (Speaker or OilBoss)) {
                    BeamFx(hero,e,ShotTint(p),.16f,1);
                    Push(e,e.Aim(hero),Math.Clamp(e.Dist(hero)-43,0,p.gun==Weapon.Elastic?13:p.special?27:18));
                }
                push=0;
                if(p.gun==Weapon.Fish && p.special) stun=Math.Max(stun,.82);
                break;
            case Weapon.Nut:
                if(e.magnetized>0) power*=1.29;
                e.magnetized=1.48;
                break;
            case Weapon.Photo:
                if(e.exposed>0) power*=1.27;
                foreach(var other in foes) if(Affects(p,other,43)) {
                    other.exposed=1.8;
                    other.flash=.089;
                    other.stun=Math.Max(other.stun,other.type is Speaker or OilBoss?.042:.32);
                }
                ImpactRing(p,43);break;
            case Weapon.Bell: FinishWorkshop(p);break;
            case Weapon.Microwave:
                if(++e.heat>=4) {
                    e.heat=0;
                    BurstAt(p,41,power*1.78,Fx.Salute,2);
                }
                break;
            case Weapon.Snow:
                power*=1+Math.Min(1.35,p.travel/145);
                if(p.special || p.travel>82) {e.chilled=Math.Max(e.chilled,1.37);push=10;}
                break;
            case Weapon.Foam:
                if(e.scorched>0) {power*=2;e.scorched=0;}
                break;
            case Weapon.Tea: {
                var visited=new System.Collections.Generic.HashSet<Body>{e};
                e.poison=Math.Max(e.poison,p.special?3:1.48);
                var neighbor=Nearest(e,82,visited);
                if(neighbor!=null) {
                    neighbor.poison=Math.Max(neighbor.poison,1.26);
                    BeamFx(e,neighbor,ShotTint(p),.26f,2);
                }
                break;
            }
            case Weapon.Fork: {
                var linked=new System.Collections.Generic.HashSet<Body>{e};
                for(int j=0;j<2;j++) {
                    var next=Nearest(e,116,linked);
                    if(next==null) break;
                    linked.Add(next);
                    ElectricArc(e,next);
                    Strike(next,power*.43,e.Aim(next),0,.085);
                }
                break;
            }
            case Weapon.Berry:
                e.chilled=Math.Max(e.chilled,p.special?1.84:.81);
                if(!p.secondary) {p.address=e;FinishWorkshop(p);}
                break;
            case Weapon.Umbrella:
                angle+=p.signal*1.05;push=p.special?9:5;break;
            case Weapon.Doll: FinishWorkshop(p);break;
        }
        Strike(e,power,angle,push,stun);
        GunImpact(p);
        if(!p.simple && (p.gun==Weapon.Elastic || p.gun==Weapon.Squash)) {
            if(JumpTarget(p,e)) return false;
            if(p.gun==Weapon.Squash) FinishWorkshop(p);
            return true;
        }
        return !p.Pierces;
    }
}
