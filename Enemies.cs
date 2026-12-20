using System;
using System.Drawing;
using System.Collections.Generic;

partial class Basement {
    class Vent : Body {
        public Vent(double x,double y,double time,double radius):base(x,y) {t=time; r=radius;}
    }
    readonly List<Vent> vents=new List<Vent>();
    readonly int[] distance=new int[60*34];
    readonly Queue<int> frontier=new Queue<int>();
    readonly int[] directions={1,-1,60,-60};
    int navCell=-1;
    double Chase(Body actor,Body destination) {
        if(ClearLine(actor,destination,actor.r)) return actor.Aim(destination);
        Point o=origins[room];
        int goal=Math.Max(1,Math.Min(58,(int)(destination.x-o.X)/8))+60*Math.Max(1,Math.Min(32,(int)(destination.y-o.Y)/8));
        int field=goal+(actor.type==2?distance.Length:0);
        if(field!=navCell) {
            navCell=field;
            Array.Clear(distance,0,distance.Length);
            distance[goal]=1;frontier.Enqueue(goal);
            while(frontier.Count>0) {
                int cell=frontier.Dequeue();
                foreach(int dir in directions) {
                    int n=cell+dir;
                    if(n<0 || n>=distance.Length || distance[n]!=0 || n%60==0 || n%60==59) continue;
                    if(Blocked(o.X+4+n%60*8,o.Y+4+n/60*8,actor.type==2?16:7)) continue;
                    distance[n]=distance[cell]+1;frontier.Enqueue(n);
                }
            }
        }
        int cx=(int)(actor.x-o.X)/8,cy=(int)(actor.y-o.Y)/8,best=int.MaxValue;
        double angle=actor.Aim(center);
        for(int y=Math.Max(0,cy-4);y<=Math.Min(33,cy+4);y++)
            for(int x=Math.Max(0,cx-4);x<=Math.Min(59,cx+4);x++) {
                int score=distance[x+y*60];
                if(score==0 || score>=best) continue;
                var point=new Body(o.X+x*8+4,o.Y+y*8+4);
                if(ClearLine(actor,point,actor.r)) {best=score;angle=actor.Aim(point);}
            }
        return angle;
    }
    void Volley(Body e,double angle,int count,double spread,int damage,double velocity) {
        for(int i=0;i<count;i++) shots.Add(new Bullet(e,Shot.Enemy,angle+(i-(count-1)*.5)*spread,damage,velocity));
    }
    void VentTick(double dt) {
        for(int i=vents.Count-1;i>=0;i--) {
            var v=vents[i]; v.t-=dt;
            if(v.t<-.52) vents.RemoveAt(i);
            else if(v.t<=0 && hero.Dist(v)<v.r && ClearLine(v,hero,0)) Hurt(13);
        }
    }
    void EnemyTick(Body e,double dt,bool slow) {
        bool boss=e.type==2,hot=boss && e.hp<=e.max*.5;
        double d=hero.Dist(e),a=e.Aim(hero);
        bool visible=ClearLine(e,hero,0);
        if(hot && !e.enraged) {
            e.enraged=true; e.dash=0; e.t=1.75; e.damage=0;
            e.recoil=.62; e.pattern=0;
            ShowFx(Effect.Smash,e,.48,99);
            ShowFx(Effect.Kill,e,.64,64);
            freeze=.08;
        }
        if(boss && e.damage>0 && (e.speed-=dt)<=0) {
            Volley(e,e.angle+e.damage*.32,3,Math.PI*2/3,8,105);
            e.damage--; e.speed=.074;
        }
        if(e.dash>0) {
            double before=e.x,oldY=e.y;
            MoveBody(e,e.angle,dt*(boss?290:235));
            e.dash-=dt;
            if(before==e.x && oldY==e.y) e.dash=0;
            if(e.dash<=0) {
                ShowFx(Effect.Smash,e,.28,32);
                if(boss) Volley(e,a,hot?12:8,Math.PI*2/(hot?12:8),9,95);
            }
            if(d<e.r+hero.r+4) Hurt(boss?20:14);
            return;
        }
        if(d<e.r+hero.r) Hurt(boss?15:10);
        double warning=boss?.85:e.type==3?.54:.38;
        bool casting=e.type!=0 && e.t<=warning;
        if(!casting && (!visible || d>(boss?85:e.type==1?165:e.type==3?138:e.type==4?178:10))) {
            double speed=e.type==0?49:e.type==3?40:32;
            MoveBody(e,Chase(e,hero),speed*dt*(slow?.4:1));
        }
        if(e.type==0 || (!visible && !casting)) return;
        e.t-=dt;
        if(e.t+dt>warning && e.t<=warning) {
            e.angle=a; e.markX=hero.x;e.markY=hero.y;
            if(e.type==4 || (boss && e.pattern==1)) {
                int n=boss?(hot?2:1):0;
                for(int i=-n;i<=n;i++) {
                    var v=new Vent(hero.x+Cos(a+1.57,i*47),hero.y+Sin(a+1.57,i*47),warning+.1*Math.Abs(i),boss?29:22);
                    if(!Blocked(v.x,v.y,1)) vents.Add(v);
                }
            }
        }
        if(e.t>0) return;
        if(boss) {
            int n=hot?18:12;
            switch(e.pattern) {
                case 0:
                    Volley(e,e.angle,n,2*Math.PI/n,10,106);
                    if(hot) Volley(e,e.angle+Math.PI/n,n,2*Math.PI/n,8,68);
                    break;
                case 1: ShowFx(Effect.Smash,e,.28,47);break;
                case 2: e.dash=.54;break;
                case 3: e.damage=hot?14:9; e.speed=0; break;
            }
            e.recoil=.24;
            e.pattern=(e.pattern+1)%4;
            e.t=hot?1.98:2.55;
        } else {
            if(e.type==1) Volley(e,e.angle,3,.18,8,112);
            if(e.type==3) e.dash=.56;
            e.t=e.type==1?2.15:2.8;
        }
    }
    void DrawVents(Graphics g) {
        foreach(var v in vents) {
            int x=(int)v.x,y=(int)v.y,r=(int)v.r;
            using(var fog=new SolidBrush(Color.FromArgb(v.t>0?72:164,255,86,40))) g.FillEllipse(fog,x-r,y-r,2*r,2*r);
            Ring(g,orange,x,y,r,2);
            if(v.t>0) {
                Ring(g,yellow,x,y,(int)(r*Math.Min(1,v.t)));
                Label(g,"!",x,y-6,white,2,true);
            } else for(int j=0;j<20;j++) {
                int h=(int)(-v.t*115+j*11)%49;
                Disc(g,j%2==0?white:0xffae76,x+Cos(j*5,r*.7)+Sin(h*.16,3),y-h+Sin(j,r*.45),3+h/10);
            }
        }
    }
    void Warning(Graphics g,Body e) {
        if(e.dash>0) {
            for(int j=0;j<11;j++) {
                int d=14+j*3;
                int u=(int)e.x-Cos(e.angle,d)+Sin(e.angle,j*2-10);
                int v=(int)e.y-Sin(e.angle,d)-Cos(e.angle,j*2-10);
                Line(g,j%2==0?yellow:orange,u,v,u+Cos(e.angle,11),v+Sin(e.angle,11),2);
            }
            return;
        }
        if(e.stun>0) return;
        int x=(int)e.x,y=(int)e.y;
        if(e.type==2 && e.t<.85 && e.t>0) {
            string[] cast={"ПОДДАЙ ПАРУ","КИПЯТОК","ТАРАН","ОГНЕННЫЙ ВИХРЬ"};
            DrawTag(g,cast[e.pattern],x,y-62,yellow);
            Ring(g,orange,x,y,23+(int)(e.t*20));
        }
        if((e.type==3 && e.t<.54) || (e.type==2 && e.pattern==2 && e.t<.85)) {
            for(int k=18;k<152;k+=7) {
                int u=x+Cos(e.angle,k),v=y+Sin(e.angle,k);
                if(Blocked(u,v,1)) break;
                Rect(g,orange,u-2,v-2,4,4);
            }
        }
    }
    void DrawBannik(Graphics g,Body e) {
        int x=(int)e.x,y=(int)e.y;
        bool hot=e.hp<=e.max/2;
        int c=e.flash>0?white:hot?orange:0x9f6ec4;
        double beat=seconds*(hot?8:5);
        double windup=Math.Max(0,1-e.t/.85);
        int bob=Sin(beat,2),raise=(int)(14*windup);
        if(hot) {
            for(int j=0;j<20;j++) {
                int h=((int)(seconds*45)+j*13)%38;
                int u=x+Cos(j*2.4,22)+Sin(beat+j,3);
                Rect(g,h>23?yellow:orange,u,y-h,2,h>25?2:5);
            }
        }
        if(e.recoil>.24) {bob-=Sin((e.recoil-.24)*Math.PI/.38,14);raise=16;}
        else if(e.recoil>0) bob+=Sin(e.recoil*Math.PI/.24,4);
        if(e.dash>0) {x+=Cos(e.angle,5); bob+=5;}
        if(e.pattern==2) {x-=Cos(e.angle,windup*7);bob+=(int)(windup*4);}
        g.FillEllipse(Brushes.Black,x-23,y,46,13);
        for(int j=-1;j<=1;j+=2) {
            Rect(g,ink,x+9*j-6,y+2+j*bob,13,9);
            Rect(g,0x956044,x+9*j-4,y+3+j*bob,10,5);
        }
        y+=bob;
        Disc(g,ink,x,y-9,21); Disc(g,c,x,y-10,19);
        Rect(g,0x452a43,x-16,y-10,32,14);
        Rect(g,0xad653e,x-16,y,33,5);Rect(g,yellow,x-4,y-1,8,7);
        for(int j=-1;j<=1;j+=2) {
            int u=x+j*23,v=y-10-raise+j*Sin(beat,4);
            Disc(g,ink,u,v,10); Disc(g,c,u,v,8);
            Rect(g,0x702e37,u-5,v,11,6);
            int tx=u+j*7,ty=v-19;
            if(e.pattern==3 || e.damage>0) {
                double spin=e.damage>0?seconds*20:windup*Math.PI*2;
                tx=u+Cos(spin,18)*j; ty=v+Sin(spin,18)*j;
                for(int k=1;k<7;k++) Rect(g,k<3?yellow:orange,u+Cos(spin-k*.16,18)*j,v+Sin(spin-k*.16,18)*j,3,3);
            } else if(e.pattern==1 && windup>0 && j==1) {
                tx=u+(int)(windup*16); ty=v-19+(int)(windup*18);
                for(int k=0;k<4;k++) Disc(g,blue,tx+k*2,ty+((int)(seconds*48)+k*5)%21,1);
            }
            Line(g,ink,u,v,tx,ty,5); Line(g,light,u,v,tx,ty,2);
            if(j==1) {
                Disc(g,ink,tx,ty,9);Disc(g,0xb46542,tx,ty,7);
                Rect(g,hot?yellow:blue,tx-6,ty-4,13,4);
            } else for(int k=-2;k<=2;k++) {
                int px=tx+k*4,py=ty-5+Math.Abs(k)*3;
                Line(g,0x854633,u,v,px,py,2);
                Disc(g,0x255344,px,py,6); Disc(g,hot?0xff9637:0x86ba46,px-1,py-2,4);
            }
        }
        Rect(g,ink,x-15,y-29,30,18);
        for(int j=-4;j<=4;j++) {
            int len=15-Math.Abs(j)*2+Sin(beat+j,2);
            Rect(g,0xbba6af,x+j*3-2,y-14,4,len);
            Rect(g,cream,x+j*3-2,y-14,2,len-3);
        }
        for(int j=-1;j<=1;j++) {
            Rect(g,hot?orange:yellow,x+j*7-4,y-22,8,5);
            Rect(g,white,x+j*7-1,y-22,3,4);
            Line(g,cream,x+j*13,y-26,x+j*3,y-23,3);
        }
        Rect(g,0xbb5c42,x-3,y-18,7,6);
        for(int k=0;k<14;k++) {
            Rect(g,ink,x-8-k/2,y-42+k,17+k,2);
            Rect(g,k<10?0xd4c19e:0xf3dbab,x-6-k/2,y-42+k,13+k,1);
        }
        Rect(g,cream,x-18,y-30,37,5);Rect(g,0xd54d31,x-3,y-37,7,7);
        for(int j=0;j<5;j++) {
            int h=((int)(seconds*25)+j*7)%29;
            Rect(g,hot?yellow:0xeacdac,x+Sin(beat+j,10),y-44-h,2,4);
        }
    }
}
