using System;
using System.Collections.Generic;

public partial class Abdrogalik {
    const int Sausage=15, WineBag=16, SushiBox=17, Sushi=18, FloorMine=19;
    const int Doll=20, PinkBear=21, Ghost=22, Redbox=23;
    static bool ApartmentFoe(int id)=>id>=Sausage && id<=Redbox;
    const double BearReach=54, DollRush=.38, DollSpeed=290;
    const int MaxSushi=12, SushiPerBurst=6;
    const double MineTrigger=43, MineRadius=57, MineDelay=.8;
    const double WineLifetime=3.6, PoolPoisonTime=1.65;
    readonly List<Body> poisonPools=new();
    double poisonLeft,poisonTick;

    static double FlatWindup(int type)=>type switch {
        Doll=>.53,PinkBear=>.84,Ghost=>.65,Redbox=>.91,SushiBox=>.78,_=>.63
    };

    void TickApartmentFoe(Body e,double dt) {
        switch(e.type) {
            case WineBag: TickWineBag(e,dt);return;
            case SushiBox: TickSushiBox(e,dt);return;
            case Sushi: TickSushi(e,dt);return;
            case FloorMine: TickFloorMine(e,dt);return;
        }
        if(e.fuse>0) {
            MoveBody(e,e.angle,DollSpeed*Math.Min(e.fuse,dt));
            if(e.Dist(hero)<e.r+hero.r && ClearLine(e,hero,0)) Hurt();
            e.fuse=Math.Max(0,e.fuse-dt);
            return;
        }
        double d=e.Dist(hero);
        if(e.cast>0) {
            e.cast=Math.Max(0,e.cast-dt);
            if(e.cast>0) return;
            switch(e.type) {
                case Sausage:
                    Volley(e,e.angle,3,.26,124);
                    Sound(Fx.Dumpling,.45f,e,.74f);e.t=1.65;break;
                case Doll:
                    e.fuse=DollRush;e.t=1.05;Sound(Fx.Rush,.44f,e,1.3f);break;
                case PinkBear:
                    if(d<BearReach+hero.r && ClearLine(e,hero,0)) Hurt();
                    ShowStrike(StrikeRow.Shock,e.x,e.y,BearReach);
                    Shake(2.5,.16);Sound(Fx.Heavy,.6f,e,.68f);e.t=1.24;break;
                case Ghost:
                    shots.Add(new Bullet(e,e.angle,73){t=3});
                    Sound(Fx.Wind,.34f,e,1.4f);e.t=1.8;break;
                case Redbox:
                    Volley(e,e.angle+(e.pattern++%2)*Math.PI/10,10,Math.PI/5,101);
                    Sound(Fx.Pulse,.53f,e,.72f);e.t=1.7;break;
            }
            return;
        }
        e.t-=dt;
        int reach=e.type switch { Doll=>104,PinkBear=>43,Ghost=>109,_=>160 };
        bool clear=ClearLine(e,hero,0);
        if(clear && d<=reach && e.t<=0) {
            e.angle=e.Aim(hero);
            e.cast=FlatWindup(e.type);
            Sound(e.type switch {Doll=>Fx.Clock,PinkBear=>Fx.Rush,Ghost=>Fx.Fumes,Redbox=>Fx.SubBass,_=>Fx.Bubbles},.35f,e);
        } else if(!clear || d>reach*.72) {
            if(e.type==Ghost) e.Move(e.Aim(hero),39*dt);
            else MoveBody(e,Chase(e,hero),dt*(e.type==Doll?62:e.type==PinkBear?36:43));
        }
    }

    void ClearPoisonPools() {
        poisonPools.Clear();
        poisonLeft=poisonTick=0;
    }

    void TickWineBag(Body e,double dt) {
        if(e.Dist(hero)>10) MoveBody(e,Chase(e,hero),43*dt);
        if((e.t-=dt)>0) return;
        e.t=.36;
        foreach(var pool in poisonPools) {
            if(pool.type==OilBoss || pool.Dist(e)>3) continue;
            pool.t=WineLifetime;
            return;
        }
        poisonPools.Add(new Body(e.x,e.y){r=14,t=WineLifetime});
        Sound(Fx.Splash,.21f,e,.8f,.3f);
    }

    void StepPoisonPools(double dt) {
        bool touching=false;
        for(int i=poisonPools.Count-1;i>=0;i--) {
            var pool=poisonPools[i];
            if((pool.t-=dt)<=0) {poisonPools.RemoveAt(i);continue;}
            if(!Dodging && hero.Dist(pool)<pool.r && ClearLine(pool,hero,0)) touching=true;
        }
        // Overlapping pools refresh one poison timer. Leaving a puddle does
        // not immediately cure it, but a new room never inherits the effect.
        if(touching) {
            if(poisonLeft<=0) {
                poisonTick=.48;
                Sound(Fx.Fumes,.29f,hero,.88f);
            }
            poisonLeft=PoolPoisonTime;
        }
        if(poisonLeft<=0) return;
        poisonLeft=Math.Max(0,poisonLeft-dt);
        if((poisonTick-=dt)<=0) {
            poisonTick+=1;
            Hurt();
        }
    }

    void TickFloorMine(Body e,double dt) {
        if(e.fuse<=0) {
            if((e.t-=dt)>0 || Dodging || e.Dist(hero)>MineTrigger || !ClearLine(e,hero,0)) return;
            e.fuse=MineDelay;
            Sound(Fx.Fuse,.44f,e);
            return;
        }
        if((e.fuse-=dt)>0) return;
        e.hp=0;
        if(e.Dist(hero)<MineRadius+hero.r && ClearLine(e,hero,0)) Hurt();
        ExplosionMarks(e);
        ShowStrike(StrikeRow.Shock,e.x,e.y,MineRadius);
        Shake(2.4,.15);
    }

    void TickSushiBox(Body box,double dt) {
        if(box.cast<=0) {
            if((box.t-=dt)>0) return;
            box.cast=FlatWindup(SushiBox);
            Sound(Fx.Bag,.48f,box);
            return;
        }
        box.cast=Math.Max(0,box.cast-dt);
        if(box.cast>0) return;
        box.t=4.2;
        int available=MaxSushi;
        foreach(var other in foes) if(other.type==Sushi && other.hp>0) available--;
        int released=0;
        double angle=box.Aim(hero)+box.pattern++*Math.PI/6;
        var bounds=interiors[room];
        for(int i=0;i<24 && released<Math.Min(SushiPerBurst,available);i++) {
            double a=angle+i*Math.PI/3+(i/6%2)*Math.PI/6;
            double radius=box.r+(i<12?13:27);
            double x=box.x+radius*Math.Cos(a),y=box.y+radius*Math.Sin(a);
            if(x<bounds.x+12 || x>=bounds.xMax-12 || y<bounds.y+16 || y>=bounds.yMax-16 || Blocked(x,y,6)) continue;
            var piece=new Body(x,y,Sushi){t=.35+released*.05};
            if(hero.Dist(piece)<35 || !ClearLine(box,piece,6)) continue;
            bool free=true;
            foreach(var other in foes)
                if(other.hp>0 && piece.Dist(other)<piece.r+other.r+2) {free=false;break;}
            if(!free) continue;
            foes.Add(piece);
            released++;
        }
        if(released>0) {
            RememberFoes();
            Sound(Fx.Sprout,.48f,box);
        }
    }

    void TickSushi(Body piece,double dt) {
        if((piece.t-=dt)>0) return;
        MoveBody(piece,Chase(piece,hero),86*dt);
        if(Dodging || piece.Dist(hero)>piece.r+hero.r || !ClearLine(piece,hero,0)) return;
        Hurt();
        piece.hp=0;
    }
}
