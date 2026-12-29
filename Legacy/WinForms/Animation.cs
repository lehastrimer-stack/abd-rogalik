using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Basement {
    const int white=0xfff8d3, yellow=0xffc342, orange=0xff6638, blue=0x65eaff, pink=0xff68ae, green=0xa7fa52;
    static readonly int[] accents={blue,yellow,orange,0x78edb4,pink,green};
    static int Cos(double a,double r) {return (int)Math.Round(Math.Cos(a)*r);}
    static int Sin(double a,double r) {return (int)Math.Round(Math.Sin(a)*r);}
    static Color Tint(int c) {return Color.FromArgb(unchecked((int)0xff000000)|c);}
    static void Disc(Graphics g,int c,int x,int y,int r) {
        using(var brush=new SolidBrush(Tint(c))) g.FillEllipse(brush,x-r,y-r,2*r+1,2*r+1);
    }
    static void Line(Graphics g,int c,int x,int y,int u,int v,int w=1) {
        using(var pen=new Pen(Tint(c),w)) g.DrawLine(pen,x,y,u,v);
    }
    static void Ring(Graphics g,int c,int x,int y,int r,int width=1) {
        using(var pen=new Pen(Tint(c),width)) g.DrawEllipse(pen,x-r,y-r,r*2,r*2);
    }
    static void Spark(Graphics g,int x,int y,int c,int r) {
        Rect(g,c,x-r,y,r*2+1,1); Rect(g,c,x,y-r,1,2*r+1);
        Rect(g,white,x-1,y-1,3,3);
    }
    void DrawTag(Graphics g,string label,int x,int y,int c) {
        int w=label.Length*6+6;
        x=Math.Max(w/2,Math.Min(world.Width-w/2,x));
        y=Math.Max(1,Math.Min(world.Height-12,y));
        Rect(g,ink,x-w/2,y,w,12); Label(g,label,x,y+2,c,1,true);
    }
    bool Walking {get {return Down(Keys.D)!=Down(Keys.A) || Down(Keys.S)!=Down(Keys.W);}}
    readonly Bitmap actions=new Bitmap(typeof(Basement),"Actions.png");
    readonly Bitmap merchant=new Bitmap(typeof(Basement),"Manakov.png");
    double strideTime;
    void DrawHero(Graphics g,int i,int x,int feet,bool npc,bool left) {
        if(npc) {
            g.DrawImage(sprites,new Rectangle(x-16,feet-36,32,36),i*32,0,32,36,GraphicsUnit.Pixel);
            return;
        }
        bool battle=mode!=Mode.Yard;
        int dx=Down(Keys.D)-Down(Keys.A),dy=Down(Keys.S)-Down(Keys.W);
        double direction=battle?hero.Aim(mouse):Math.Atan2(dy,dx);
        int row=0,frame=(int)(seconds*5)%8;
        if(battle && roll>0) {
            direction=rollAngle;
            row=6;
            frame=Math.Min(7,(int)(8*(1-roll/RollDuration)));
            for(int j=0;j<5;j++) {
                int d=8+(frame*3+j*5)%18;
                int u=x-Cos(direction,d)+Sin(direction,6-j*3);
                int v=feet-Sin(direction,d)-2+Cos(direction,6-j*3);
                Line(g,Dodging?blue:light,u,v,u+Cos(direction,5),v+Sin(direction,5));
            }
        } else if(battle && (pose>0 || bass>0 || burst>0 || jump!=null)) {
            int move=action;
            direction=aim;
            if(jump!=null) {
                move=2;
                frame=Math.Min(7,(int)(8*(1-jump.t/jump.span)));
            } else if(pose>0) {
                frame=Math.Min(7,(int)(8*(1-pose/poseLength)));
            } else {
                move=burst>0?2:1;
                direction=hero.Aim(mouse);
                frame=(int)(seconds*24)%8;
            }
            // The fifth strip is the alternate punch for Artem or the running basic attack.
            if(move==0 && (i==1 ? !fist : Walking)) move=4;
            int sector=(int)Math.Round(Math.Asin(Math.Sin(direction))*4/Math.PI);
            // Each attack has five angles, mirrored for the left half of the circle.
            row=9+move*5+(sector<0?2-sector:sector);
        } else if(Walking) {
            direction=Math.Atan2(dy,dx);
            row=3;
            frame=(int)(strideTime*(i==1?14:19))%8;
        }
        if(row<9) row+=Math.Sin(direction)<-.72?2:Math.Sin(direction)>.72?1:0;
        if(battle) left=Math.Cos(direction)<0;
        var state=g.Save();
        g.TranslateTransform(x,feet-8);
        if(left) g.ScaleTransform(-1,1);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(actions,new Rectangle(-40,-40,80,80),(i*8+frame)*80,row*80,80,80,GraphicsUnit.Pixel);
        g.Restore(state);
    }
    void DrawFoe(Graphics g,Body e) {
        int x=(int)e.x,y=(int)e.y;
        if(e.type==2) {DrawBannik(g,e);return;}
        bool casting=e.type!=0 && e.t<.38 && e.stun<=0;
        int c=e.flash>0?white:e.poison>0?green:e.slow>0?blue:e.type==3?0x79c553:e.type==4?0x50c5d3:e.type==0?0xfc5957:0xff9f40;
        double beat=seconds*(casting?24:9)+e.max;
        int bounce=e.stun>0?0:Sin(beat,2);
        g.FillEllipse(Brushes.Black,x-(int)e.r,y+2,(int)e.r*2,5);
        var state=g.Save();
        g.TranslateTransform(x,y-2+bounce);
        if(e.recoil>0) g.TranslateTransform(Cos(e.Aim(hero),-4*e.recoil/.15),-2);
        if(hero.x<x) g.ScaleTransform(-1,1);
        for(int j=-1;j<=1;j+=2) {
            int foot=j*4;
            Rect(g,ink,foot-2,4+j*Sin(beat,2),5,4);
            Rect(g,c,foot-2,4+j*Sin(beat,2),4,2);
        }
        if(e.type==0) {
            int tip=Sin(beat,3);
            Rect(g,ink,-6,-12,11,8);
            Rect(g,ink,tip-3,-15,6,6);
            Rect(g,orange,-5,-11,9,7);
            Rect(g,yellow,tip-2,-14,4,5);
            Rect(g,white,tip,-14,1,3);
            Rect(g,yellow,tip+3,-18+bounce,2,2);
        }
        Disc(g,ink,0,-1,9); Disc(g,c,0,-2,8);
        Rect(g,e.type==0?0xc22e46:0xc26034,-5,2,11,4);
        Rect(g,light,-6,-6,3,2);
        Rect(g,ink,-7,4,15,2);
        Rect(g,0xffd69a,-3,4,4,1);
        for(int j=-1;j<=1;j+=2) {
            int arm=j*8,hand=j*Sin(beat,2);
            Disc(g,ink,arm,hand,3); Disc(g,c,arm,hand-1,2);
        }
        Rect(g,ink,-5,-5,13,6);
        Rect(g,casting?yellow:white,-2,-4,2,3); Rect(g,white,4,-4,2,3);
        if(e.type!=0) {
            Rect(g,ink,-9,-10,19,5); Rect(g,0xf2dab3,-8,-9,17,3);
            Rect(g,ink,-6,-13,13,4); Rect(g,white,-5,-12,11,4);
            Rect(g,c,-1,-11,3,3);
            Rect(g,0xb07351,-8,-7,16,1);
            for(int j=0;j<3;j++) {
                int t=((int)(seconds*14)+j*5)%15;
                Rect(g,t<8?0xffefcf:0xbca99d,Sin(beat+j,3)+j*3-3,-14-t,3-t/6,2);
            }
        }
        if(e.type==3) {
            for(int j=-2;j<=2;j++) {
                int h=-12-Math.Abs(j)*2-Sin(beat+j,2);
                Disc(g,0x24503e,j*4,h,5);Disc(g,0x91cf3e,j*4,h-1,3);
            }
            Rect(g,wood,-9,2,18,4);Rect(g,yellow,-8,2,16,1);
            if(e.dash>0) for(int j=0;j<4;j++) Rect(g,white,-25+j*2,j*4-9,11,1);
        }
        if(e.type==4) {
            Rect(g,ink,-10,-14,20,6);Rect(g,0x76dae3,-8,-13,16,4);
            Rect(g,ink,8,-8,6,6); Rect(g,blue,9,-7,4,4);
            Rect(g,0x10526e,-7,2,14,4); Rect(g,blue,-3,2,5,2);
        }
        g.Restore(state);
        int w=(int)e.r*2+6,top=y-24;
        if(e.hp<e.max) {
            Rect(g,ink,x-w/2,top,w,3);
            Rect(g,c,x-w/2,top,(int)(w*e.hp/e.max),2);
        }
        if(e.stun>0) for(int j=0;j<3;j++)
            Spark(g,x+Cos(seconds*6+j*2.1,10),top-4+Sin(seconds*6+j*2.1,3),yellow,2);
    }
    void DrawShot(Graphics g,Bullet s) {
        int x=(int)s.x,y=(int)s.y;
        if(s.kind==Shot.Enemy) {
            Disc(g,ink,x,y,5); Disc(g,0xff293a,x,y,4); Disc(g,white,x,y,2); return;
        }
        if(s.kind==Shot.Car) {
            Rect(g,ink,x-22,y-11,44,20); Rect(g,ink,x-13,y-17,25,9);
            Rect(g,0x547892,x-11,y-15,21,6); Rect(g,ink,x-2,y-15,2,6);
            Rect(g,yellow,x+18,y-8,4,4); Rect(g,0x485267,x-21,y-6,32,2);
            for(int k=-1;k<=1;k+=2) {Disc(g,ink,x+k*13,y+8,6);Disc(g,0x9ca5c3,x+k*13,y+8,3);}
            return;
        }
        if(s.kind==Shot.Word) {DrawTag(g,s.word,x,y-6,pink);return;}
        if(s.kind==Shot.Wave || s.kind==Shot.Wind || s.kind==Shot.Chirp) {
            int r=s.kind==Shot.Chirp?14:WidthWave;
            for(int j=-r;j<=r;j++) {
                int offset=-j*j/(r*3);
                int u=x-Sin(s.angle,j)+Cos(s.angle,offset),v=y+Cos(s.angle,j)+Sin(s.angle,offset);
                Rect(g,accents[pick],u-2,v-2,5,5); Rect(g,white,u,v,2,2);
                if(j%5==0) Rect(g,accents[pick],u-Cos(s.angle,7),v-Sin(s.angle,7),2,2);
            }
            return;
        }
        if(s.kind==Shot.Hook) {
            Chain(g,x,y); Ring(g,yellow,x,y,5,3); Disc(g,white,x+4,y,2);return;
        }
        int c=s.kind==Shot.Milk || s.kind==Shot.Cream?white:s.kind==Shot.Rifle?yellow:accents[pick];
        Line(g,c,x-Cos(s.angle,11),y-Sin(s.angle,11),x,y,3);
        Disc(g,c,x,y,s.kind==Shot.Cream?6:3);
        if(s.kind==Shot.Pulse) Ring(g,c,x,y,5+Sin(seconds*27,2));
        if(s.kind==Shot.Cork) {
            var state=g.Save(); g.TranslateTransform(x,y); g.RotateTransform((int)(seconds*820));
            Rect(g,ink,-4,-4,9,8); Rect(g,0xe68c47,-3,-3,7,6); Rect(g,white,-3,-2,6,1);
            g.Restore(state);
        }
        Disc(g,0xffffff,x,y,1);
    }
    void Chain(Graphics g,int x,int y) {
        Line(g,ink,(int)hero.x,(int)hero.y,x,y,3);
        double length=Math.Max(1,hero.Dist(new Body(x,y)));
        for(int i=0;i<length;i+=6) Rect(g,0xc0c9d4,(int)(x+(hero.x-x)*i/length),(int)(y+(hero.y-y)*i/length),3,2);
    }
    void DrawEffect(Graphics g,Fx f) {
        double t=1-f.t/f.span;
        int x=(int)f.x,y=(int)f.y,r=(int)f.r,c=accents[pick];
        switch(f.kind) {
            case Effect.Update:
            case Effect.Bottle:
            case Effect.Jump:
                Ring(g,c,x,y,r); Ring(g,white,x,y,(int)(r*(1-t)));
                if(f.kind==Effect.Update) {
                    int h=(int)(y-90*(1-t*t));
                    Rect(g,ink,x-16,h-19,32,24); Rect(g,yellow,x-15,h-18,30,22);
                    DrawTag(g,"1С",x,h-12,yellow);
                } else if(f.kind==Effect.Bottle) {
                    int bx=x-Cos(f.angle,(1-t)*f.speed),by=y-Sin(f.angle,(1-t)*f.speed)-Sin(t*Math.PI,45);
                    var state=g.Save();
                    g.TranslateTransform(bx,by); g.RotateTransform((int)(t*540));
                    Rect(g,ink,-4,-5,9,13); Rect(g,pink,-3,-5,7,12); Rect(g,white,-3,-2,7,5);
                    Rect(g,pink,-1,-10,3,6); Rect(g,yellow,-2,-11,5,2);
                    g.Restore(state);
                }
                return;
            case Effect.Windup: return;
            case Effect.Pull:
                Chain(g,(int)f.target.x,(int)f.target.y);
                Ring(g,yellow,(int)f.target.x,(int)f.target.y,8,2); return;
            case Effect.Shards:
                for(int j=0;j<20;j++) {
                    int u=x+Cos(j*2.4,r*t),v=y+Sin(j*2.4,r*t)-Sin(t*Math.PI,13);
                    Line(g,j%3==0?white:pink,u,v,u+Cos(j+t*9,4),v+Sin(j+t*9,4),2);
                }
                return;
            case Effect.Slash:
                int span=pick==1 && f.r>70?200:125;
                using(var pen=new Pen(Tint(t<.4?white:c),Math.Max(1,(int)(6*(1-t)))))
                    g.DrawArc(pen,x-r,y-r,2*r,2*r,(float)(f.angle*180/Math.PI-span*.5),Math.Max(1,(int)(span*Math.Min(1,t*3))));
                return;
            case Effect.Smash:
                Ring(g,t<.5?white:c,x,y,(int)(r*(2*t-t*t)),t<.45?3:1);
                break;
            case Effect.Heal: c=green;break;
            case Effect.Drink: c=yellow;break;
            case Effect.Reload: DrawTag(g,"НА БИС",x,y-32-(int)(12*t),blue);break;
            case Effect.Laugh: DrawTag(g,"ХА-ХА!",x,y-35-(int)(12*t),yellow);break;
            case Effect.Scream:
                int ax=x-20-(int)(80*Math.Max(0,1-t*4));
                Disc(g,wood,ax,y-18,8); Rect(g,light,ax-4,y-20,10,7); Rect(g,pink,ax-5,y-12,11,14);
                DrawTag(g,"Алёна",ax,y-40,white);
                Ring(g,white,x,y,(int)(r*t)); break;
            case Effect.Steam: c=yellow;break;
        }
        int count=f.kind==Effect.Kill?18:9;
        for(int j=0;j<count;j++) {
            double a=j*2.4+f.angle;
            int d=(int)(r*(.55+j%4*.15)*(2*t-t*t));
            int u=x+Cos(a,d),v=y+Sin(a,d);
            if(f.kind==Effect.Heal || f.kind==Effect.Drink) {
                if(j%2==0) Spark(g,u,v-(int)(t*20),c,3);
            } else if(f.kind==Effect.Steam) Ring(g,c,u,v,6+j);
            else Line(g,j%2==0?white:c,u,v,u+Cos(a,6*(1-t)),v+Sin(a,6*(1-t)),t<.6?2:1);
        }
    }
    void DrawBattle(Graphics screen) {
        using(var g=Graphics.FromImage(world)) {
            g.DrawImageUnscaled(bath,0,0);
            DrawLevel(g);
            DrawVents(g);
            if(cloud!=null) {
                int x=(int)cloud.x,y=(int)cloud.y,r=(int)cloud.r;
                using(var brush=new SolidBrush(Color.FromArgb(68,Tint(green)))) {
                    g.FillEllipse(brush,x-r,y-r,2*r,2*r);
                    for(int j=0;j<20;j++) {
                        double a=j*2.4+seconds*.6;
                        int d=(j*31)%r;
                        int u=x+Cos(a,d),v=y+Sin(a,d);
                        g.FillEllipse(brush,u-8,v-8,16,16);
                        Rect(g,green,u,v,2,2);
                    }
                }
            }
            foreach(var e in foes) Warning(g,e);
            foreach(var group in occupants) foreach(var enemy in group)
                DrawFoe(g,enemy);
            int hx=(int)hero.x,hy=(int)hero.y;
            g.FillEllipse(Brushes.Black,hx-9,hy+4,19,6);
            if(jump!=null) {
                int z=Sin(Math.PI*jump.t/jump.span,40);
                for(int j=0;j<4;j++) Rect(g,white,hx-11+j*7,hy-z+8+j,1,Math.Max(0,z/3));
                hy-=z;
            }
            if(boost>0) Ring(g,yellow,hx,hy,14+Sin(seconds*15,2));
            if(hero.t>0 && (int)(hero.t*18)%2==0) Ring(g,white,hx,hy-6,16);
            DrawHero(g,pick,hx,hy+8,false,false);
            foreach(var f in effects) DrawEffect(g,f);
            foreach(var s in shots) DrawShot(g,s);
            if(slot>0) {
                int roll=(int)(slot*20);
                DrawTag(g,"[ "+roll%7+" | "+roll%5+" | "+roll%3+" ]",hx,hy-43,yellow);
            }
        }
        using(var g=Graphics.FromImage(scene)) {
            g.Clear(Tint(night));
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            if(keys.Contains(Keys.Tab)) {
                g.DrawImage(world,5,77,470,181);
                Ring(g,yellow,5+(int)(hero.x*.30),77+(int)(hero.y*.30),8,2);
                Label(g,"БАНЯ",240,50,cream,2,true);
                Label(g,rooms[route[room]],240,275,jade,1,true);
            } else {
                int shake=freeze>0?2:hero.t>.63?1:0;
                g.DrawImageUnscaled(world,-CameraX+shake,34-CameraY-shake);
            }
            Hud(g);
            if(mode!=Mode.Play) Overlay(g);
        }
        screen.InterpolationMode=InterpolationMode.NearestNeighbor;
        screen.PixelOffsetMode=PixelOffsetMode.Half;
        screen.DrawImage(scene,0,0,W,H);
    }
}
