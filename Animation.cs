using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Basement {
    const int white=0xfff8d3, yellow=0xffc342, orange=0xff6638, blue=0x65eaff, pink=0xff68ae, green=0xa7fa52;
    static readonly int[] accents={blue,yellow,orange,0x78edb4,pink,green};
    static readonly int[] stepX={-4,-3,0,3,4,2,0,-2};
    static readonly int[] stepY={0,0,0,0,0,-2,-4,-3};
    static readonly int[] lift={0,1,2,1,0,1,2,1};
    static readonly int[] kick={-2,1,4,3,1,0};
    static readonly int[] split={18,19,18,16,16,18};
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
    int Phase {get {return pose>0?(int)(5.99*(1-pose/poseLength)):5;}}
    readonly Bitmap backs=new Bitmap(192,20);
    double strideTime;
    void BackViews() {
        int[] hair={0x905336,0x743924,0xb36a37,0x413742,0x492430,0x642c24};
        int[] shine={0xd4914a,0xb36132,0xe7984d,0x514b58,0x92462e,0x9b4726};
        for(int i=0;i<6;i++) for(int y=0;y<split[i];y++) for(int x=0;x<32;x++) {
            int u=i*32+x;
            var source=sprites.GetPixel(u,36+y);
            if(source.A==0) continue;
            bool outline=y==0 || x==0 || x==31 || sprites.GetPixel(u-1,36+y).A==0 ||
                sprites.GetPixel(u+1,36+y).A==0 || sprites.GetPixel(u,35+y).A==0;
            bool curl=i==4 || i==5;
            int shade=i==0?x%4:(x/2+y/3)%4;
            int color=shade==0 && y<11?shine[i]:y>=10 && shade<2?0x462334:hair[i];
            if(curl && (x+y*2)%6<2) color=0x361c26;
            if(y>=split[i]-3 && i!=0 && !curl) color=0xba5f40;
            if(i==3 && y>8) color=0xd28656;
            backs.SetPixel(u,y,Tint(outline?ink:color));
        }
    }
    void DrawHero(Graphics g,int i,int x,int feet,bool npc,bool left) {
        bool battle=!npc && mode!=Mode.Yard;
        int beat=(int)(strideTime*(i==1?14:19))%8;
        bool moving=!npc && Walking && (!battle || jump==null);
        int frame=npc?0:1;
        double look=battle?(pose>0?aim:hero.Aim(mouse)):Math.Atan2(Down(Keys.S)-Down(Keys.W),Down(Keys.D)-Down(Keys.A));
        bool away=!npc && Math.Sin(look)<-.62;
        int bob=moving?lift[beat]:!npc && Math.Sin(seconds*3.6+i)>0?1:0;
        int lean=moving?1:0;
        int crouch=0;
        if(battle) {
            if(pose>0) {
                lean+=kick[Phase]*(pick==1 || pick==2 || pick==5?1:-1);
                crouch=Phase==0?3:Phase==1?-1:0;
            }
            if(burst>0) crouch=4;
            if(hero.t>.55) lean-=3;
            if(jump!=null) {bob=2; crouch=-2;}
        }
        if(moving && jump==null) {
            int side=Down(Keys.A)-Down(Keys.D);
            for(int j=0;j<2;j++) {
                int t=(beat+j*4)%8;
                int u=x+(j==0?4:-4)+t*side*2;
                int v=feet-2+t*(Down(Keys.W)-Down(Keys.S))-t/2;
                Rect(g,battle?0xbf8760:0xc2cb79,u,v,3-t/3,2-t/5);
            }
        }
        var state=g.Save();
        g.TranslateTransform(x,feet);
        if(left) g.ScaleTransform(-1,1);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        int neck=split[i],hip=27;
        int shift=crouch-bob;
        int head=shift+(moving && beat%4==1?1:0);
        int widen=battle && i==2 && (jump!=null || (action==1 && pose>0))?4:0;
        // The standing sprite carries a cane. During a swing the weapon is drawn separately.
        int width=battle && i==1 && pose>0 && (action==1 || (action==0 && fist))?23:32;
        if(!moving) g.DrawImage(sprites,new Rectangle(-16,-9,width,9),i*32,frame*36+hip,width,9,GraphicsUnit.Pixel);
        else {
            int dx=(left?-1:1)*(Down(Keys.D)-Down(Keys.A)),dy=Down(Keys.S)-Down(Keys.W);
            for(int leg=0;leg<2;leg++) {
                int t=(beat+leg*4)%8,root=leg==0?-4:4;
                int foot=root+stepX[t]*dx,sole=-2+stepY[t]+stepX[t]*dy/2;
                int knee=root+stepX[t]*dx/2+2;
                Line(g,ink,root,-11,knee,-7,7);
                Line(g,ink,knee,-7,foot,sole,6);
                Line(g,i==4?0x579cca:i==5?0x375590:0x423e55,root,-10,knee,-6,4);
                Rect(g,ink,foot-3,sole-1,8,4);
                Rect(g,i==2?light:i==1?0x554561:white,foot-2,sole,6,2);
            }
            if(i==1 && width==32) {
                int tx=9+stepX[beat];
                Line(g,wood,8,-14,tx,-1,2); Rect(g,yellow,tx-1,-2,3,2);
            }
        }
        g.DrawImage(sprites,new Rectangle(-16+lean/2-widen,neck-36+shift,width+widen*2,hip-neck-shift),
            i*32,frame*36+neck,width,hip-neck,GraphicsUnit.Pixel);
        if(away) {
            g.DrawImage(backs,new Rectangle(-16+lean,head-36,32,neck),i*32,0,32,neck,GraphicsUnit.Pixel);
            Rect(g,i==1?white:i==3?0xebe3d0:i==4?0x25385b:i==5?0xab2828:i==2?light:0x24233b,-5+lean/2,neck-36+shift,10,5);
            if(i==0) Rect(g,white,-4+lean/2,neck-35+shift,8,2);
        } else g.DrawImage(sprites,new Rectangle(-16+lean,head-36,32,neck),i*32,frame*36,32,neck,GraphicsUnit.Pixel);
        g.Restore(state);
    }
    void Weapon(Graphics g,int x,int y) {
        double a=pose>0?aim:hero.Aim(mouse);
        int hand=pose>0?kick[Phase]:0;
        int n=pose>0?pick*4+action:pick*4;
        if(burst>0) n=2;
        if(bass>0) n=1;
        int u=x+Cos(a,10),v=y+Sin(a,10);
        if(n==17 && pose>0 && Phase<4) {
            for(int j=-1;j<=1;j+=2) {
                int u0=x+Cos(a,7)-Sin(a,j*4),v0=y+Sin(a,7)+Cos(a,j*4);
                Disc(g,white,u0,v0,3);
                Line(g,white,u0,v0,u0+Cos(a+j*.12,9),v0+Sin(a+j*.12,9),2);
            }
        } else if(n==0 || n==1) {
            int k=n==1?(int)(seconds*14)%6:3;
            Rect(g,ink,u-12,v-4,25,10); Rect(g,0x8693ae,u-11,v-3,23,7);
            for(int j=0;j<7;j++) Rect(g,k==j?blue:white,u-10+j*3,v-1,2,5);
            Rect(g,ink,u-11+k*3,v-5,6,5); Rect(g,light,u-10+k*3,v-4,4,3);
            if(pose>0 && Phase<3) Spark(g,u+Cos(a,8),v+Sin(a,8),blue,4);
        } else if(n==2 || n==16) {
            int length=n==2?23:14;
            int ex=x+Cos(a,length-hand),ey=y+Sin(a,length-hand);
            Line(g,ink,x,y,ex,ey,7); Line(g,n==2?0x75849a:pink,x,y-1,ex,ey-1,3);
            Disc(g,light,u,v+2,2);
            if((n==2 && nextShot>.045) || (pose>0 && Phase<2)) Spark(g,ex,ey,yellow,6);
        } else if(n==5 || (n==4 && fist && pose>0)) {
            double arc=n==5?a-1.6+Phase*.61:a;
            int len=n==5?(Has(2)?77:57):28+hand*5;
            int tx=x+Cos(arc,len),ty=y+Sin(arc,len);
            Line(g,ink,x,y,tx,ty,5); Line(g,0xb77242,x,y,tx,ty,2);
            Disc(g,ink,tx,ty,5); Disc(g,yellow,tx,ty,4); Rect(g,white,tx-2,ty-2,3,2);
        } else if(pose>0 && (n==7 || n==10 || n==22 || n==3)) {
            int h=y-5-Math.Max(0,hand*2);
            int dir=Math.Cos(a)<0?-1:1; x+=dir*6;
            Rect(g,ink,x-6,h-4,14,10);
            Rect(g,n==7?white:n==3?green:yellow,x-5,h-3,12,8);
            Rect(g,n==10?wood:white,x-5,h-1,12,2);
            if(n==10) Rect(g,green,x-6,h+1,14,1);
            if(n==7) {
                Rect(g,white,x-8,h+3,18,2);
                for(int j=0;j<3;j++) Rect(g,orange,x-4+j*4,h-1,2,2);
            }
            if(n==3) {Rect(g,white,x-6,h-5,14,2);Rect(g,green,x-1,h+1,4,2);}
            if(Phase>2) for(int j=0;j<5;j++) Rect(g,yellow,x+Cos(j,9),h+j+Phase,2,2);
            if(n==22) Rect(g,white,x+7,h,3,4);
        } else if(pose>0 && (n==4 || n==8 || n==20 || n==21)) {
            int tx=x+Cos(a,11+hand*4),ty=y+Sin(a,11+hand*4);
            Line(g,ink,x,y,tx,ty,7); Line(g,0xe68c54,x,y,tx,ty,4);
            Disc(g,ink,tx,ty,6); Disc(g,light,tx,ty,5);
            for(int j=-2;j<4;j+=2) Rect(g,0xbd603d,tx+j,ty-3,1,3);
        } else if(pose>0 && (n==12 || n==13 || n==14 || n==15 || n==19 || n==23)) {
            int dir=Math.Cos(a)<0?-1:1;
            Disc(g,ink,x+dir*6,y-9,3); Disc(g,0xe04449,x+dir*6,y-8,1);
            for(int j=1;j<=3;j++) {
                int radius=Phase*2+j*4;
                using(var pen=new Pen(Tint(accents[pick]),2))
                    g.DrawArc(pen,x+dir*9-radius,y-9-radius,2*radius,2*radius,dir==1?-45:135,90);
            }
        } else if(pose>0 && Phase<4) {
            Spark(g,u,v-4,accents[pick],6-Phase);
        }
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
            double facing=pose>0?aim:hero.Aim(mouse);
            bool behind=Math.Sin(facing)<-.62;
            if(behind) Weapon(g,hx,hy-8);
            DrawHero(g,pick,hx,hy+8,false,Math.Cos(facing)<0);
            if(!behind) Weapon(g,hx,hy);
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
