using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    [SerializeField] Texture2D croutonBag,canGrenadier,greenCroutonBag,baconCroutonBag,lemon,blackCanGrenadier,canGrenade;
    const int Speaker=(int)LevelPart.EnemyType.Speaker;
    const int Blue=0,Hooch=1,Green=3,Bacon=4,Lemon=5,Black=6,Runner=7;
    [System.Serializable]
    class Missile : Body {
        public double startX,startY,age,dx,dy;
        public Missile(Body e):base(e.x,e.y,e.type) {startX=x;startY=y;}
    }
    readonly List<Missile> missiles=new List<Missile>();
    readonly List<Body> bursts=new List<Body>();
    void Face(Body e,double x,double y) {
        e.facing=y<0?(x<0?3:2):(x<0?1:0);
    }
    void EnemyStep(Body e,double dt) {
        if(e.type is PlaneDrone or FpvDrone or OilBoss) return;
        if(IndustrialFoe(e.type)) {
            if((int)(e.anim*4)!=(int)((e.anim-dt)*4)) Sound(Fx.Clink,.12f,e,.83f);
            return;
        }
        if(e.type==Ghost) return;
        if(e.type is Neighbor or PinkBear) {
            if((int)(e.anim*4)!=(int)((e.anim-dt)*4))
                Sound(e.type==PinkBear?Fx.Bump:Fx.Boards,e.type==PinkBear?.28f:.42f,e,.68f);
            return;
        }
        if(e.type==Speaker) return;
        if(NewSnack(e.type)) {
            if((int)(e.anim*4)!=(int)((e.anim-dt)*4)) Sound(Giant(e.type)?Fx.Bump:Fx.Rattle,.13f,e,.8f);
            return;
        }
        bool can=e.type==Hooch || e.type==Black;
        int frames=can?5:e.type==Runner || e.type==Lemon?2:4;
        if((int)(e.anim*12/frames)==(int)((e.anim-dt)*12/frames)) return;
        Sound(can?Fx.Tap:Fx.Skitter,can?.12f:.09f,e,can?.84f:e.type==Runner?1.42f:1.13f,.145f);
    }
    void SnackTick(Body e,double dt,double d,double a) {
        if(e.type==Runner) {
            if(e.cast>0) {e.cast-=dt;return;}
            if(d<11) {Hurt();e.hp=0;}
            else MoveBody(e,Chase(e,hero),78*dt);
            return;
        }
        bool can=e.type==Hooch || e.type==Black;
        if(e.cast<=0) {
            if(d>(can?168:145) || !ClearLine(e,hero,0)) {
                MoveBody(e,Chase(e,hero),dt*(can?33:42));
                return;
            }
            Face(e,hero.x-e.x,hero.y-e.y);
            if((e.t-=dt)>0) return;
            e.cast=can?.8:e.type==Bacon?2.36:.88;
            Sound(can?Fx.Pin:Fx.Bag,can?.37f:.22f,e,e.type==Black || e.type==Bacon?.81f:1);
            e.burst=0;
        }
        e.cast-=dt;
        if(e.type==Bacon) {
            if(e.burst==0 && e.cast<=1.92) {
                e.burst=1;
                Sound(Fx.Spin,.44f,e);
                int sides=new[]{12,3,4}[e.pattern++%3];
                for(int i=0;i<12;i++) {
                    double u=i*sides/12.0,step=2*Math.PI/sides;
                    double p=Math.Floor(u)*step-Math.PI/2,q=p+step,f=u-Math.Floor(u);
                    missiles.Add(new Missile(e){angle=a,dx=23*((1-f)*Math.Cos(p)+f*Math.Cos(q)),
                        dy=23*((1-f)*Math.Sin(p)+f*Math.Sin(q))});
                }
            }
        } else if(e.burst<(can?1:3) && e.cast<=(can?.28:.65-.24*e.burst)) {
            missiles.Add(new Missile(e){x=hero.x,y=hero.y,t=can?1.08:.92});
            Sound(can?Fx.Throw:Fx.Shot,.38f,e,can?(e.type==Black?.78f:1):
                (e.type==Green?1.12f:.92f)+e.burst*.065f);
            e.burst++;
        }
        if(e.cast<=0) e.t=can?1.55:1.9;
    }
    void DeathArt(Body e) {
        if(e.type==OilBoss) { OilDown(e);return; }
        if(IndustrialFoe(e.type)) {
            Sound(Fx.Tin,.4f,e,e.type==Shutter?.71f:1.04f);
            LeaveBody(e);
            Scatter(e.x,e.y,Scrap.Metal,9,27);
            ShowStrike(StrikeRow.Spark,e.x,e.y-12,21);
            return;
        }
        if(ApartmentFoe(e.type)) {
            if(e.type is not (Ghost or Sushi or FloorMine)) LeaveBody(e);
            Sound(e.type switch {WineBag=>Fx.Splash,Ghost=>Fx.Fumes,FloorMine=>Fx.Tin,
                Doll=>Fx.Glass,Sushi or Sausage=>Fx.Crumb,_=>Fx.Rip},.35f,e);
            if(e.type==Ghost) ShowStrike(StrikeRow.Spark,e.x,e.y-16,23);
            else Scatter(e.x,e.y,e.type switch {FloorMine=>Scrap.Metal,Sushi or Sausage=>Scrap.Crumb,
                Doll=>Scrap.Glass,_=>Scrap.RedBag},e.type==Sushi?3:8,e.type==Sushi?12:28);
            return;
        }
        if(e.type==Neighbor) {
            Sound(Fx.Bump,.68f,e,.63f); Shake(3,.25);
            ShowStrike(StrikeRow.Spark,e.x,e.y-18,30,0);
            return;
        }
        if(e.type==Speaker) { SpeakerDown(e); return; }
        LeaveBody(e);
        if(NewSnack(e.type)) {
            Sound(e.type==Sprat?Fx.Tin:Fx.Rip,.47f,e);
            Scatter(e.x,e.y,e.type switch { BaconXL=>Scrap.RedBag,OnionXL=>Scrap.GreenBag,
                Sprat=>Scrap.Metal,_=>Scrap.Crumb },Giant(e.type)?15:8,34);
            Scatter(e.x,e.y,Scrap.Crumb,7,23);
            if(Giant(e.type)) Shake(1.6,.18);
            return;
        }
        if(e.type==Hooch || e.type==Black) Sound(Fx.Tin,.26f,e,e.type==Black?.8f:1);
        if(e.type==Runner) Sound(Fx.Crumb,.26f,e);
        if(e.type==Lemon) ExplosionMarks(e);
        else if(e.type==Blue || e.type==Green || e.type==Bacon) {
            Sound(Fx.Rip,.46f,e);
            Sound(Fx.Crumb,.2f,e,.8f);
            Scatter(e.x,e.y,e.type==Blue?Scrap.BlueBag:e.type==Green?Scrap.GreenBag:Scrap.RedBag,7,32);
            Scatter(e.x,e.y,Scrap.Crumb,8,23);
        } else if(e.type==Runner) Scatter(e.x,e.y,Scrap.Crumb,4,13);
        else Scatter(e.x,e.y,Scrap.Metal,7,26);
        if(e.type==Blue || e.type==Green || e.type==Bacon || e.type==Lemon || e.type==Runner)
            bursts.Add(new Body(e.x,e.y,e.type){facing=e.facing});
    }
    void TickMissiles(double dt) {
        for(int i=bursts.Count-1;i>=0;i--)
            if((bursts[i].anim+=dt)>=.4) bursts.RemoveAt(i);
        for(int i=missiles.Count-1;i>=0;i--) {
            var m=missiles[i];
            m.age+=dt;
            if(m.type==Bacon) {
                double spin=Math.Floor(m.age/.04)*2*Math.PI/48,r=Math.Min(1,m.age/.23);
                double dist=Math.Max(0,m.age-.23)*92;
                m.x=m.startX+dist*Math.Cos(m.angle)+r*(m.dx*Math.Cos(spin)-m.dy*Math.Sin(spin));
                m.y=m.startY+dist*Math.Sin(m.angle)+r*(m.dx*Math.Sin(spin)+m.dy*Math.Cos(spin));
                bool hit=!Dodging && hero.Dist(m)<hero.r+3 && !Blocked(m.x,m.y,2,true,true);
                if(!hit && m.age<4 && !Blocked(m.x,m.y,2,true,true)) continue;
                if(hit) Hurt();
                else HitProps(m,3,1);
                Sound(Fx.Crumb,.18f,m,1.16f,.09f);
                Scatter(m.x,m.y,Scrap.Crumb,2,11);
                bursts.Add(new Body(m.x,m.y,Runner));
            } else {
                if(m.age<m.t) continue;
                if(m.type==OnionXL) {
                    if(!Dodging && hero.Dist(m)<22 && ClearLine(m,hero,0)) Hurt();
                    if(!Blocked(m.x,m.y,2)) cream.Add(new Body(m.x,m.y){r=22,t=3});
                    Sound(Fx.Splash,.39f,m);
                    missiles.RemoveAt(i);continue;
                }
                bool can=m.type==Hooch || m.type==Black;
                bool hit=!Dodging && hero.Dist(m)<(can?27:12) && ClearLine(m,hero,0);
                if(hit) Hurt();
                if(!hit && m.type==Green && !Blocked(m.x,m.y,5)) {
                    Sound(Fx.Sprout,.41f,m);
                    foes.Add(new Body(m.x,m.y,Runner){hp=8,max=8,r=4,cast=.4});
                    RememberFoes();
                } else {
                    if(can) ExplosionMarks(m);
                    else { Sound(Fx.Crumb,.28f,m); Scatter(m.x,m.y,Scrap.Crumb,3,12); }
                    bursts.Add(new Body(m.x,m.y,can?Lemon:Runner));
                }
            }
            missiles.RemoveAt(i);
        }
    }

    void Frame(Texture2D tex,double x,double y,int col,int row,int w=48,int h=48,int feet=24,Body target=null) {
        float s=scale;
        float left=(float)Math.Round(x)-CameraX-w/2,top=(float)Math.Round(y)-CameraY+34-feet;
        if(left>=ViewWidth || top>=ViewHeight || left+w<0 || top+h<0) return;
        PaintSprite(target,new Rect(left*s,top*s,w*s,h*s),tex,
            new Rect((float)(col*w)/tex.width,1-(float)((row+1)*h)/tex.height,(float)w/tex.width,(float)h/tex.height));
    }
    Texture2D Bag(int type) => type==Green?greenCroutonBag:type==Bacon?baconCroutonBag:croutonBag;
    void DrawFoe(Body e) {
        int f=(int)(e.anim*12),row=2*e.facing;
        bool cast=e.cast>0;
        float s=scale;
        Graphics.DrawTexture(new Rect(((float)e.x-CameraX-(float)e.r-2)*s,((float)e.y-CameraY+32)*s,(float)(2*e.r+4)*s,4*s),
            artem,new Rect(409/1408f,4/1000f,17/1408f,4/1000f),0,0,0,0);
        if(e.type==OilBoss) { DrawOilBoss(e);return; }
        if(IndustrialFoe(e.type)) { DrawIndustrialFoe(e);return; }
        if(ApartmentFoe(e.type)) { DrawApartmentFoe(e);return; }
        if(NewSnack(e.type)) { DrawNewSnack(e);return; }
        switch(e.type) {
            case Neighbor: DrawNeighbor(e);break;
            case Speaker:
                DrawSpeaker(e);break;
            case Hooch: case Black:
                Frame(e.type==Hooch?canGrenadier:blackCanGrenadier,e.x,e.y,
                    cast?Math.Min(9,(int)((.8-e.cast)*12.5)):f%10,row+(cast?1:0),44,52,47,e);break;
            case Lemon:
                Frame(lemon,e.x,e.y,e.fuse>0?Math.Min(7,(int)(8*(1-e.fuse/.38))):f%8,
                    row+(e.fuse>0?1:0),48,48,35,e);break;
            case Runner:
                Frame(greenCroutonBag,e.x,e.y,cast?Math.Min(7,(int)((.4-e.cast)*20)):f%8,
                    cast?15:16+e.facing,48,48,cast?35:33,e);break;
            default:
                int frame=cast?(e.type==Bacon?(int)((2.36-e.cast)*12)%8:(int)((.88-e.cast)*9)):f%8;
                Frame(Bag(e.type),e.x,e.y,frame,row+(cast?1:0),48,48,35,e);break;
        }
    }
    void DrawShots() {
        foreach(var m in missiles) {
            int frame=(int)(m.age*25)%8;
            if(m.type==Bacon) {
                Frame(baconCroutonBag,m.x,m.y,frame,8);
                ProjectileLight(m.x,m.y,m.type);
                continue;
            }
            bool can=m.type==Hooch || m.type==Black;
            double t=m.age/m.t;
            if(m.type==OnionXL) {
                Ring(m.x,m.y,22,1,24,snackInk[1]);
                Ring(m.x,m.y,22*t,1,16,Color.white);
                DrawSnackBullet(m.type,m.startX+(m.x-m.startX)*t,m.startY+(m.y-m.startY)*t-67*4*t*(1-t),0);
                continue;
            }
            Frame(croutonBag,m.x,m.y,frame,9,48,48,35);
            double x=can?m.startX+(m.x-m.startX)*t:t<.5?m.startX:m.x;
            double y=can?m.startY+(m.y-m.startY)*t-80*4*t*(1-t):
                t<.5?m.startY-800*t:m.y-800*(1-t);
            if(can) Frame(canGrenade,x,y,0,0,7,9,5);
            else Frame(Bag(m.type),x,y,frame,8);
            ProjectileLight(x,y,m.type);
        }
        foreach(var b in bursts) {
            int frame=Math.Min(7,(int)(b.anim*20));
            if(b.type==Lemon)
                Glow(b.x,b.y-5,56,new Color32(210,91,24,0),1-(float)b.anim/.4f);
            if(b.type==Lemon) Frame(lemon,b.x,b.y,frame,8,48,48,32);
            else if(b.type==Runner) Frame(croutonBag,b.x,b.y,frame,10,48,48,31);
            else Frame(Bag(b.type),b.x,b.y,frame,(b.type==Bacon?16:11)+b.facing,48,48,35);
        }
        foreach(var shot in shots) {
            if(IndustrialFoe(shot.type) || shot.type==OilBoss) DrawIndustrialShot(shot);
            else if(shot.type==Neighbor) DrawSlipper(shot);
            else if(ApartmentFoe(shot.type)) DrawApartmentShot(shot);
            else if(NewSnack(shot.type)) DrawSnackBullet(shot.type,shot.x,shot.y,(float)shot.angle*Mathf.Rad2Deg);
            else DrawBassShot(shot);
        }
    }
}
