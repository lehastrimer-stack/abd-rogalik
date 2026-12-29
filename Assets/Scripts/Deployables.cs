using System;
using System.Collections.Generic;

public partial class Abdrogalik {
    // All persistent shots live in the room where they landed. Removing a field also
    // removes its hazard, so returning through the map can never resurrect a trap.
    [System.Serializable]
    sealed class Field : Body {
        public readonly Round source;
        public readonly double lifetime;
        public readonly double[] rays;
        public double age,next;
        public Field previous,closing;
        public Weapon Kind=>source.gun;
        public Field(Round shot,double lifetime,double radius):base(shot.x,shot.y) {
            source=shot; this.lifetime=lifetime; r=radius; angle=shot.angle;
            if(Kind==Weapon.Disco) rays=new double[shot.special?6:3];
        }
    }

    readonly List<Field> fields=new();
    int activeMagnets;
    static bool IsDeployable(Round p) => !p.secondary && (p.gun is
        Weapon.Builder or Weapon.Alarm or Weapon.Disco or Weapon.Magnet ||
        p.special && p.gun==Weapon.Thread);

    Field PlaceField(Round p,double duration,double radius) {
        var field=new Field(p,duration,radius);
        if(p.gun==Weapon.Magnet) activeMagnets++;
        fields.Add(field);
        return field;
    }

    void Lob(Round p) {
        // Find a patch of open floor behind cover, staying inside the current room.
        double x=p.x,y=p.y;
        for(double d=p.remaining;d>=0;d-=3) {
            p.x=x; p.y=y; p.Move(p.angle,d);
            if(InRoom(new UnityEngine.RectInt((int)p.x,(int)p.y,1,1),room)
                && !Blocked(p.x,p.y,2)) break;
        }
        var field=PlaceField(p,.27+hero.Dist(p)/715,34);
        field.speed=hero.Dist(p);
    }

    void PlacePin(Round p) {
        Field first=null,second=null;
        for(int i=fields.Count-1;i>=0;i--) {
            Field other=fields[i];
            if(other.Kind!=Weapon.Thread || p.Dist(other)>239 || !ClearLine(p,other,0)) continue;
            if(p.special && (!other.source.special || other.age>1.3)) continue;
            if(first==null) first=other;
            else {second=other;break;}
        }
        var pin=PlaceField(p,3.8,4);
        pin.previous=first;
        if(p.special) pin.closing=second;
        if(first!=null) Sound(Fx.Pin,.29f,p,1.3f);
    }

    static bool CrossesThread(Field a,Field b,Body e) {
        if(b==null || b.age>=b.lifetime) return false;
        double dx=b.x-a.x,dy=b.y-a.y;
        double t=Math.Clamp(((e.x-a.x)*dx+(e.y-a.y)*dy)/Math.Max(1,dx*dx+dy*dy),0,1);
        double x=a.x+dx*t-e.x,y=a.y+dy*t-e.y;
        return x*x+y*y<(e.r+2)*(e.r+2);
    }

    bool DetonateAlarms() {
        bool any=false;
        for(int i=fields.Count-1;i>=0;i--) {
            var f=fields[i];
            if(f.Kind!=Weapon.Alarm) continue;
            any=true;
            f.source.special=true;
            BurstAt(f.source,57,f.source.power*1.35,Fx.Boom,8);
            fields.RemoveAt(i);
        }
        return any;
    }

    double MagneticDrag(Bullet bullet) {
        foreach(var f in fields)
            if(f.Kind==Weapon.Magnet && f.Dist(bullet)<f.r) return .36;
        return 1;
    }

    void StepFields(double dt) {
        for(int i=fields.Count-1;i>=0;i--) {
            Field f=fields[i];
            Round p=f.source;
            f.age+=dt;
            bool end=f.age>=f.lifetime;
            if(f.Kind==Weapon.Alarm && f.age>.19 && Nearest(f,28)!=null) end=true;
            if(end) {
                switch(f.Kind) {
                    case Weapon.Drum:
                        if(p.address!=null && p.address.hp>0) {
                            Strike(p.address,p.power*.72,p.angle,1,.08);
                            ImpactRing(p,14);
                            Sound(Fx.Tap,.22f,p.address,1.22f);
                        }
                        break;
                    case Weapon.Bell: BurstAt(p,44,p.power*.53,Fx.Ping);break;
                    case Weapon.Firework:
                        BurstAt(p,48,p.power*.91,Fx.Boom,5);
                        break;
                    case Weapon.Alarm:
                        BurstAt(p,44,p.power,Fx.Boom,8);
                        break;
                    case Weapon.Rain:
                        BurstAt(p,34,p.power,Fx.Splash,7);
                        break;
                    case Weapon.Magnet:
                        activeMagnets--;
                        break;
                }
                fields.RemoveAt(i);
                continue;
            }
            if(f.Kind==Weapon.Magnet && p.special) ClearShotsAt(f,f.r);
            if((f.next-=dt)>0) continue;
            f.next=.12;
            switch(f.Kind) {
                case Weapon.Coal:
                case Weapon.Brine:
                case Weapon.Magnet:
                    foreach(var e in foes) {
                        if(e.hp<=0 || f.Dist(e)>f.r+e.r || !ClearLine(f,e,0)) continue;
                        if(f.Kind==Weapon.Coal) e.scorched=.61;
                        if(f.Kind==Weapon.Brine) e.poison=Math.Max(1.05,e.poison);
                        if(f.Kind==Weapon.Magnet && f.Dist(e)>5) Push(e,e.Aim(f),Math.Min(9,f.Dist(e)));
                    }
                    break;
                case Weapon.Thread:
                    f.next=.28;
                    if(p.special && f.age<=dt) BurstAt(p,45,p.power,Fx.Pin);
                    foreach(var e in foes)
                        if(e.hp>0 && (CrossesThread(f,f.previous,e) || CrossesThread(f,f.closing,e)))
                            Strike(e,p.power*.56,f.Aim(e),0,.05);
                    break;
                case Weapon.Builder: {
                    var target=Nearest(f,f.r);
                    if(target==null) break;
                    f.angle=f.Aim(target);
                    var nail=new Round(f,p.gun,f.angle,p.power){secondary=true,special=p.special,speed=453};
                    Launch(nail,6);
                    f.next=.396;
                    Sound(Fx.Tap,.36f,p,1.34f);
                    break;
                }
                case Weapon.Disco:
                    StepDisco(f);
                    break;
            }
        }
    }

    void StepDisco(Field f) {
        f.next=.032;
        f.angle=f.source.angle+f.age*3.18;
        // The beam ends are shared by drawing and collision. A tile that blocks a ray
        // protects anything on the other side, even when the ball is turning very fast.
        double sector=2*Math.PI/f.rays.Length;
        for(int i=0;i<f.rays.Length;i++) {
            double a=f.angle+i*sector,dx=Math.Cos(a),dy=Math.Sin(a);
            double distance=0;
            while(distance<f.r && !Blocked(f.x+dx*(distance+3),f.y+dy*(distance+3),1,true,true)) distance+=3;
            f.rays[i]=distance;
        }
        foreach(var e in foes) {
            double d=f.Dist(e);
            if(e.hp<=0 || d>f.r+e.r || e.discoUntil>fireClock) continue;
            double a=(f.Aim(e)-f.angle)/sector;
            int k=(int)Math.Round(a);
            if(d>f.rays[(k%f.rays.Length+f.rays.Length)%f.rays.Length]+e.r ||
                d*Math.Abs(Math.Sin((a-k)*sector))>e.r+3 || !ClearLine(f,e,0)) continue;
            e.discoUntil=fireClock+.34;
            Strike(e,f.source.power,f.Aim(e),0,0);
        }
    }
}
