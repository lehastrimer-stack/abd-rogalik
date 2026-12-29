using System;
using UnityEngine;

public partial class Abdrogalik {
    // All timed moves own their original aim, weapon, power and cooldown.
    // Simple shots from a move do not trigger the gun's primary payload again.
    bool WorkshopCast(Cast c) {
        const double turn=2*Math.PI;
        int n=c.beat;
        double a=c.angle,r=c.radius;
        var at=c.at;var from=c.from;
        bool More(int total,double spacing) {
            c.next+=spacing;
            return n+1<total;
        }
        Body Side(Body start,double heading,double offset)=>
            OffsetPoint(start,heading+Math.Sign(offset)*Math.PI*.5,Math.Abs(offset));
        Body Along(Body start,double heading,double offset)=>
            OffsetPoint(start,heading+(offset<0?Math.PI:0),Math.Abs(offset));
        Round Shot(Body start,double heading,double damage) =>
            new(start,c.gun,heading,c.power*damage){special=true,simple=true,remaining=c.range};
        void Pulse(Body where,double size,double damage,Fx sound,double push=0) =>
            BurstAt(Shot(where,a,damage),(int)size,c.power*damage,sound,push);
        void Shoot(Body start,double heading,double damage,bool through=false,double speed=1) {
            var p=Shot(start,heading,damage);
            if(through) p.struck=new();
            p.speed*=speed;
            Launch(p,0);
        }
        void Ray(Body start,double heading,double damage,double length,int width=3) {
            var point=OffsetPoint(start,heading,length);
            var shot=Shot(start,heading,damage);
            shot.struck=new();
            Fly(shot,Math.Max(1,start.Dist(point)));
            BeamFx(start,point,c.Tint,.145f,width);
        }
        void Inward(double angle,double size,double damage) {
            var start=OffsetPoint(at,angle,size);
            Shoot(start,start.Aim(at),damage,true);
        }
        void Drag(Body center,double radius,double distance) {
            foreach(var e in foes) if(Affects(center,e,radius))
                Push(e,e.Aim(center),Math.Min(distance,e.Dist(center)));
        }
        switch(c.gun) {
            case Weapon.Bus:
                for(int j=-1;j<=1;j++) {
                    var lane=Side(from,a,j*29);
                    Shoot(lane,a,41,true,1+n*.4);
                }
                Sound(Fx.Rail,.26f,from,1+n*.24f);
                return More(2,.32);
            case Weapon.Borscht:
                Drag(at,r+18,11);
                Pulse(at,r+16-n*6,14,Fx.Splash);
                return More(5,.213);
            case Weapon.Cuckoo:
                for(int j=0;j<3;j++) Inward(a+j*turn/3+n*.57,r+17,10);
                Sound(Fx.Clock,.27f,at,1+.12f*n);
                return More(3,.19);
            case Weapon.Bowling:
                for(int j=0;j<=n;j++)
                    Shoot(Side(from,a,(j-n*.5)*16),a,15,true,1.42);
                if(n==3) Pulse(at,r*.59,21,Fx.Clink,22);
                return More(4,.113);
            case Weapon.Pencil: {
                double slope=a+(n==0?.79:-.79);
                for(int j=-2;j<=2;j++) {
                    var center=Side(at,slope,j*17);
                    var start=Along(center,slope,-r);
                    Ray(start,slope,34,r*2,2);
                }
                return More(2,.19);
            }
            case Weapon.Jelly:
                if(n==0) {
                    ImpactRing(Shot(at,a,0),(int)r);
                    foreach(var e in foes) if(Affects(at,e,r)) {
                        e.chilled=2;
                        e.stun=Math.Max(e.stun,.59);
                    }
                } else {
                    for(int j=0;j<8;j++) Inward(turn*j/8,r,9);
                    Sound(Fx.Glass,.38f,at);
                }
                return More(2,.48);
            case Weapon.Duck: {
                var target=Nearest(hero,c.range);
                var p=Shot(hero,target==null?a:hero.Aim(target),14);
                p.guard=true;
                p.wave=n%2==0?4:-4;
                Launch(p);
                Sound(Fx.Cork,.2f,hero,.93f+.1f*(n%3));
                return More(6,.217);
            }
            case Weapon.Mustard: {
                var spot=Along(at,a,(n-1)*r*.58);
                Pulse(spot,r*.72,19,Fx.Kettle);
                foreach(var e in foes) if(Affects(spot,e,r*.72)) e.scorched=1.28;
                return More(3,.122);
            }
            case Weapon.Chimney: {
                Drag(at,r+19,7);
                for(int i=shots.Count-1;i>=0;i--) {
                    var ball=shots[i];
                    if(ball.Dist(at)>r+28 || !ClearLine(at,ball,0)) continue;
                    BeamFx(ball,at,c.Tint,.138f,1);
                    shots.RemoveAt(i);
                    c.stored=Math.Min(12,c.stored+1);
                }
                if(n==7) {
                    Pulse(at,r,58,Fx.SubBass,9);
                    int count=6+c.stored;
                    for(int j=0;j<count;j++) {
                        double angle=a+turn*j/count;
                        var mouth=OffsetPoint(at,angle,22);
                        Shoot(mouth,angle,9);
                    }
                }
                return More(8,.092);
            }
            case Weapon.Drum:
                foreach(var e in foes) if(Affects(from,e,c.range)) {
                    var tip=OffsetPoint(e,n*Math.PI/2,24);
                    BeamFx(tip,e,c.Tint,.083f,3);
                    Strike(e,c.power*(n<4?12:26),tip.Aim(e),0,.11);
                }
                Sound(n<4?Fx.Tap:Fx.SubBass,.34f,at,n%2==0?1:.8f);
                return More(5,.14);
            case Weapon.Saw: {
                double reach=r*(1-n/16.0);
                for(int j=0;j<4;j++) {
                    var blade=OffsetPoint(at,a+j*turn/4+n*.26,reach);
                    ClearShotsAt(blade,10);
                    if(n%3==0) foreach(var e in foes) if(Affects(blade,e,8))
                        Strike(e,c.power*6,blade.Aim(e));
                }
                if(n==16) Pulse(at,r*.72,48,Fx.Spin,5);
                return More(17,.069);
            }
            case Weapon.Bee: {
                var spawn=OffsetPoint(at,n*2.39,r*.42);
                var prey=Nearest(spawn,c.range);
                var p=Shot(spawn,spawn.Aim(prey??at),9);
                p.address=prey;p.secondary=true;
                Launch(p,0);
                if(n==0) foreach(var e in foes) if(Affects(at,e,r)) e.marked=1.88;
                Sound(Fx.Seeds,.2f,spawn,1.22f);
                return More(9,.133);
            }
            case Weapon.Elastic:
                foreach(var e in foes) if(Affects(at,e,r*1.6))
                    BeamFx(e,at,c.Tint,.17f,1);
                Drag(at,r*1.6,14);
                if(n==6) Pulse(at,r+10,76,Fx.Slap,9);
                return More(7,.09);
            case Weapon.Waffle:
                for(int x=-1;x<=1;x++) {
                    var cell=Side(Along(at,a,(n-1)*32),a,x*32);
                    Pulse(cell,23,x==0 && n==1?66:34,Fx.Kettle);
                }
                return More(3,.13);
            case Weapon.Nut: {
                if(n==0) c.locked=Nearest(at,r+27);
                var hub=c.locked!=null && c.locked.hp>0?c.locked:at;
                var nut=OffsetPoint(hub,a+n*turn/6,r*.78);
                Shoot(nut,nut.Aim(hub),13,true,1.4);
                BeamFx(nut,hub,c.Tint,.091f,1);
                if(n==5) Sound(Fx.Clink,.43f,hub);
                return More(6,.097);
            }
            case Weapon.Photo:
                if(n==1) {
                    var photo=Shot(at,a,0);
                    ImpactRing(photo,(int)(r*1.36));
                    Sound(Fx.Scanner,.56f,at,1.4f);
                    foreach(var e in foes)
                        if(e.hp>0 && Math.Abs(e.x-at.x)<=r*1.41+e.r && Math.Abs(e.y-at.y)<=r+e.r && ClearLine(at,e,0)) {
                            Strike(e,64*c.power,a,0,1.64);
                            e.exposed=3;e.flash=.131;
                        }
                }
                return More(2,.299);
            case Weapon.Toast:
                for(int side=-1;side<=1;side+=2)
                    Inward(a+side*Math.PI*.5,(1.2-.17*n)*r,13);
                Drag(at,r,13);
                return More(3,.214);
            case Weapon.Bell: {
                double size=r*(.55+.45*n);
                Pulse(at,size,25,Fx.Ping);
                ClearShotsAt(at,size);
                return More(3,.319);
            }
            case Weapon.Fish: {
                if(n==0) c.locked=Nearest(at,r+62);
                var fish=Side(from,a,Math.Sin(n*2.3)*28);
                var prey=c.locked!=null && c.locked.hp>0?c.locked:Nearest(fish,c.range);
                var p=Shot(fish,fish.Aim(prey??at),12);
                p.address=prey;p.wave=n%2==0?4:-4;
                Launch(p,0);
                return More(7,.109);
            }
            case Weapon.Microwave:
                if(n==0) c.locked=Nearest(at,r);
                if(c.locked!=null && c.locked.hp>0) {
                    at=c.at=new Body(c.locked.x,c.locked.y);
                    c.locked.scorched=.21;
                }
                if(n==6) {
                    Sound(Fx.Clock,.49f,at,1.51f);
                    Pulse(at,r+5,73,Fx.Boom,12);
                }
                return More(7,.163);
            case Weapon.Snow:
                for(int j=-2;j<=2;j++) {
                    var path=Side(at,Math.PI*.5,j*23);
                    var start=Along(path,Math.PI*.5,-r-15);
                    Shoot(start,Math.PI*.5,24,true,1+n*.19);
                }
                foreach(var e in foes) if(Affects(at,e,r)) e.chilled=1.6;
                return More(3,.21);
            case Weapon.Foam:
                if(n==0) for(int j=0;j<20;j++) Shoot(from,a+turn*j/20,14,true);
                ClearShotsAt(from,(n+1)*16);
                if(n==8) Pulse(from,144,51,Fx.Bubbles,14);
                return More(9,.06);
            case Weapon.Tea:
                foreach(var e in foes) if(Affects(at,e,r)) e.poison=Math.Max(1.73,e.poison);
                Pulse(at,r,5+4*n,Fx.Splash);
                return More(5,.317);
            case Weapon.Fork:
                for(int i=0;i<5;i++) {
                    var tip=OffsetPoint(at,turn*i/5+n*.52,r+31);
                    ElectricArc(tip,at);
                    Ray(tip,tip.Aim(at),7,tip.Dist(at)+3,2);
                }
                Sound(Fx.Spark,.47f,at,1.31f);
                return More(2,.342);
            case Weapon.Domino: {
                var point=Along(at,a,(n-4)*16);
                if(n>0) BeamFx(Along(at,a,(n-5)*16),point,c.Tint,.145f,3);
                Pulse(point,16,24,Fx.Clink);
                return More(9,.084);
            }
            case Weapon.Berry:
                for(int j=0;j<4;j++) Inward(Math.PI*(j*.5+.25),r,6.2);
                foreach(var e in foes) if(Affects(at,e,r*.7)) e.chilled=1;
                return More(3,.23);
            case Weapon.Umbrella:
                for(int j=-3;j<=3;j++) Ray(Side(from,a,j*16),a,32,c.range,3);
                for(int i=shots.Count-1;i>=0;i--) {
                    var b=shots[i];
                    if(from.Dist(b)>c.range || !ClearLine(from,b,0)) continue;
                    double angle=from.Aim(b)-a;
                    if(Math.Cos(angle)>0 && Math.Abs(Math.Sin(angle)*from.Dist(b))<59) shots.RemoveAt(i);
                }
                foreach(var e in foes) if(Affects(from,e,c.range) && Math.Cos(from.Aim(e)-a)>.78)
                    Push(e,a,32);
                return More(2,.24);
            case Weapon.Squash: {
                var p=Shot(from,a,13+7*n);
                p.signal=n;p.speed+=n*51;
                p.struck=new();
                Launch(p);
                Sound(Fx.Cork,.29f,from,1.32f-.186f*n);
                return More(4,.25);
            }
            case Weapon.Pool:
                if(n==0) {
                    var cue=Shot(from,a,23);
                    cue.speed=520;
                    cue.remaining=Math.Max(18,from.Dist(at));
                    Launch(cue);
                } else {
                    Pulse(at,r*.52,41,Fx.Clink);
                    for(int i=0;i<10;i++) {
                        double axis=a+i*turn/10;
                        var p=Shot(OffsetPoint(at,axis,15),axis,9);
                        p.struck=new();p.rebounds=2;p.remaining=r*3.12;
                        Launch(p,0);
                    }
                }
                return More(2,Math.Max(.087,from.Dist(at)/520));
            case Weapon.Doll:
                Pulse(at,r*(1.22-.38*n),19+6*n,Fx.Cork);
                if(n==2) for(int j=-3;j<=3;j++)
                    Shoot(OffsetPoint(at,a+j*.223,18),a+j*.223,12);
                return More(3,.188);
        }
        throw new InvalidOperationException("Missing workshop move: "+c.gun);
    }
}
