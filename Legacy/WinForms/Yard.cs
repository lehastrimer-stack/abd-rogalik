using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Basement {
    readonly string[] names={"Лёха","Артём","Игоряо","Башик","Ванёк","Гошан"};

    readonly Point[] spots={new Point(130,156),new Point(176,137),new Point(106,235),new Point(131,228),new Point(154,236),new Point(276,255)};
    readonly Rectangle[] blocks={
        new Rectangle(43,42,138,85),new Rectangle(181,6,208,54),new Rectangle(298,110,132,93),
        new Rectangle(257,224,39,55),new Rectangle(169,191,56,25),new Rectangle(99,243,50,21),
        new Rectangle(79,213,21,21)
    };
    readonly Bitmap yard=new Bitmap(480,338);
    readonly Bitmap scene=new Bitmap(480,338);
    int pick;
    double seconds;
    void OpenYard() {
        Text="Деревня";
        Change(Mode.Pick);
    }
    void YardKey(Keys k) {
        if(mode==Mode.Yard) {
            if(k==Keys.Escape) OpenYard();
            else keys.Add(k);
            return;
        }
    }
    int PoseY(int i) {
        double wave=Math.Sin(seconds*5);
        return spots[i].Y-(i==1?(int)(13*Math.Max(0,wave)):i==5?(int)(2*wave):Math.Sin(seconds*3.6+i)>0?1:0);
    }
    int Hovered() {
        for(int i=spots.Length-1;i>=0;i--) {
            int x=(int)Math.Floor(mouse.x)-spots[i].X+16,y=(int)Math.Floor(mouse.y+34)-PoseY(i)+36;
            if(x>=0 && x<32 && y>=0 && y<36 && sprites.GetPixel(i*32+x,y).A!=0) return i;
        }
        return -1;
    }
    void PickAtMouse() {
        int i=Hovered();
        if(i<0) return;
        pick=i; facingLeft=false;
        hero=i==5?new Body(244,255):new Body(spots[i].X,spots[i].Y);
        Change(Mode.Yard);
    }
    bool Free(double x,double y) {
        if(x<15 || x>381 || y<12 || y>281) return false;
        foreach(var b in blocks)
            if(x>b.Left-5 && x<b.Right+5 && y>b.Top-2 && y<b.Bottom+3) return false;
        return true;
    }
    void YardTick(double dt) {
        seconds+=dt;
        if(mode==Mode.Pick) return;
        int dx=Down(Keys.D)-Down(Keys.A),dy=Down(Keys.S)-Down(Keys.W);
        if(dx!=0 || dy!=0) strideTime+=dt;
        if(dx!=0) facingLeft=dx<0;
        double step=dt*(dx*dy==0?83:59);
        if(Free(hero.x+dx*step,hero.y)) hero.x+=dx*step;
        if(Free(hero.x,hero.y+dy*step)) hero.y+=dy*step;
        if(Math.Abs(hero.x-318)<=12 && hero.y>=206 && hero.y<=218) StartRun();
    }
    bool TestYard(Bitmap frame) {
        if(mode!=Mode.Pick || sprites.Width!=names.Length*32 || sprites.Height!=144) return false;
        DrawToBitmap(frame,ClientRectangle);
        foreach(var b in blocks) if(Free(b.X+10,b.Y+10)) return false;
        for(int i=0;i<names.Length;i++) {
            YardKey(Keys.Enter); YardKey(Keys.E); YardKey(Keys.Right);
            mouse.x=40; mouse.y=270; PickAtMouse();
            if(mode!=Mode.Pick) return false;
            seconds=.3;
            mouse.x=spots[i].X; mouse.y=PoseY(i)-34-16;
            if(Hovered()!=i) return false;
            if(i==1) {
                DrawToBitmap(frame,ClientRectangle);
                mouse.y=spots[i].Y-35;
                PickAtMouse();
                if(mode!=Mode.Pick) return false;
                mouse.y=PoseY(i)-34-16;
            }
            PickAtMouse();
            if(!Free(hero.x,hero.y) || mode!=Mode.Yard) return false;
            YardKey(hero.y>156?Keys.W:Keys.S);
            for(int j=0;j<160 && Math.Abs(hero.y-156)>1;j++) TickGame(1.0/120);
            keys.Clear(); YardKey(Keys.D);
            for(int j=0;j<310;j++) TickGame(1.0/120);
            if(mode!=Mode.Yard || hero.x>=298) return false;
            keys.Clear(); YardKey(Keys.S);
            for(int j=0;j<81;j++) TickGame(1.0/120);
            keys.Clear(); YardKey(Keys.D);
            for(int j=0;j<40 && mode==Mode.Yard;j++) TickGame(1.0/120);
            if(mode!=Mode.Play || pick!=i) return false;
            if(i+1<names.Length) OpenYard();
        }
        return true;
    }
    static void Rect(Graphics g,int color,int x,int y,int w,int h) {
        using(var b=new SolidBrush(Color.FromArgb(color | unchecked((int)0xff000000))))
            g.FillRectangle(b,x,y,w,h);
    }
    const int ink=0x302536,wood=0x744132,light=0xf5c584;
    static void House(Graphics g,Rectangle b,int n) {
        int x=b.X,y=b.Y,w=b.Width,h=b.Height,r=h*3/5;
        for(int j=0;j<12;j++) Rect(g,0x416449,x+j,y+j/2,w,h+4);
        Rect(g,ink,x,y,w,h);
        for(int j=r;j<h-1;j+=4) {
            Rect(g,n==2?wood:0xb29067,x+2,y+j,w-4,4);
            Rect(g,n==2?0xb97444:0xffe6ae,x+2,y+j,w-4,3);
            if(n==2) for(int k=0;k<2;k++) Rect(g,light,x+2+k*(w-7),y+j,5,3);
        }
        Rect(g,ink,x+1,y+h-4,w-2,4);
        for(int j=3;j<w-8;j+=8) Rect(g,n==2?0xa35b34:0x826157,x+j,y+h-4,7,3);
        for(int j=0;j<2;j++) {
            int u=x+2+j*(w-7);
            Rect(g,0x764331,u,y+r,5,h-r);
            for(int k=y+r;k<y+h-2;k+=4) Rect(g,light,u,k,4,2);
        }
        for(int i=0;i<(n==1?4:2);i++) {
            int u=x+(n==1?16+i*49:n==2?51+i*42:12+i*101),v=y+r+5;
            Rect(g,ink,u,v,17,15); Rect(g,0xfff0cc,u+1,v+1,15,13);
            for(int j=0;j<2;j++) {
                Rect(g,n==2?0xffab48:0x52718a,u+2+j*7,v+2,6,11);
                Rect(g,n==2?0xffdd70:0x9bd5de,u+2+j*7,v+3,6,4);
            }
            Rect(g,wood,u-2,v+15,21,2);
            Rect(g,0xffefbc,u-2,v+14,21,1);
            Rect(g,0x966247,u-2,v-2,21,2);
            for(int j=0;j<2;j++) {
                Rect(g,n==2?0xfff79b:0xc2eced,u+3+j*7,v+8,2,2);
                Rect(g,n==2?0xfff79b:0xc2eced,u+5+j*7,v+6,2,2);
            }
            if(n!=2) {
                Rect(g,wood,u,v+16,16,3);
                for(int j=0;j<5;j++) {
                    Rect(g,0x4a793c,u+j*3,v+13+j%2,4,3);
                    Rect(g,j%2==0?0xee6659:0xffb640,u+j*3,v+12+j%2,2,2);
                }
            }
        }
        int door=n==0?130:n==1?280:318;
        Rect(g,ink,door-10,y+r,20,h-r);
        Rect(g,n==2?0xffbd4e:wood,door-8,y+r+2,16,h-r-3);
        for(int j=-7;j<8;j+=4) {
            Rect(g,n==2?0xf08a32:0x4b2a2a,door+j,y+r+2,1,h-r-3);
            Rect(g,n==2?0xffe379:0x935039,door+j+1,y+r+2,1,h-r-3);
        }
        Rect(g,ink,door+3,y+h-10,4,4);
        Rect(g,light,door+4,y+h-10,2,2);
        Rect(g,n==2?0x955032:0xbd9061,x+2,y+r,w-4,4);
        Rect(g,wood,x-2,y+r-1,w+4,3);
        Rect(g,ink,x-3,y+r-2,w+6,2);
        var tiles=new Random(n+32);
        for(int j=0;j<r;j++) {
            int a=5-j*9/r;
            Rect(g,ink,x+a-1,y+j,w-2*a+2,2);
            Rect(g,0x482536,x+a,y+j,w-2*a,1);
        }
        for(int j=0;j<r-3;j+=6) {
            int a=5-j*9/r;
            for(int k=x+a;k<x+w-a-4;k+=7) {
                int c=tiles.Next(4);
                Rect(g,c==0?0x8c3c35:c==1?0x9d4537:0x793334,k,y+j,6,5);
                Rect(g,c==0?0xde7744:0xc45c3d,k,y+j,2,5);
                Rect(g,0x572638,k+5,y+j,1,6);
                Rect(g,0xaa4637,k+1,y+j+5,4,1);
                if(c==1) Rect(g,0xf49356,k,y+j+1,1,3);
            }
        }
        Rect(g,ink,x+2,y-2,w-4,5);
        for(int j=3;j<w-6;j+=8) {
            Rect(g,0xb64d37,x+j,y-1,7,3);
            Rect(g,0xf18a4d,x+j,y-1,6,1);
        }
        Rect(g,ink,x-4,y+r-1,w+8,3);
        Rect(g,0x985140,x-4,y+r-1,w+8,1);
        if(n==1) return;
        for(int j=0;j<3;j++) {
            Rect(g,wood,door-15,b.Bottom+j*3,30,3);
            Rect(g,light,door-15,b.Bottom+j*3,30,2);
        }
        if(n==0) {
            for(int i=-24;i<=24;i++) {
                int top=88+i*i/50;
                Rect(g,ink,130+i,top,1,16);
                if(i%8!=0) {
                    Rect(g,i%8==1?0xffc15e:0xe4802f,130+i,top+1,1,13);
                    Rect(g,0xffbc53,130+i,top+2,1,4);
                    Rect(g,0x9c4326,130+i,top+11,1,3);
                }
            }
            for(int i=107;i<=153;i+=46) Rect(g,ink,i,109,2,20);
            Rect(g,ink,126,101,8,4); Rect(g,0xffeca4,127,102,6,2);
            Rect(g,ink,164,82,6,11); Rect(g,0x3c6384,165,83,4,9);
            Rect(g,0x72c8ef,164,86,6,3); Rect(g,0xf4f3d9,165,86,4,1);
        } else {
            Rect(g,ink,397,101,12,23); Rect(g,0xa15a42,398,103,10,19);
            for(int j=0;j<5;j++) Rect(g,0x6a3540,398,105+j*4,10,1);
            Rect(g,ink,395,100,16,4);
            Rect(g,0xd18d69,395,100,16,1);
            for(int j=0;j<7;j++) {
                Rect(g,wood,341+j*7,194,7,8);
                Rect(g,0xd89554,342+j*7,195,5,6);
                Rect(g,0x95512e,343+j*7,196,3,4);
                Rect(g,light,344+j*7,197,1,2);
            }
        }
    }
    void BuildYard() {

        var random=new Random(14);
        using(var g=Graphics.FromImage(yard)) {
            Rect(g,0x86b554,0,0,480,338);
            for(int j=0;j<800;j++) {
                int x=random.Next(408),y=random.Next(285);
                int c=y<70 || x<56 || y>247 ? 0x659849 : random.Next(2)==0?0x98be55:0x79ac4b;
                for(int k=0;k<8;k++) Rect(g,c,x+random.Next(-10,10),y+random.Next(-6,6),random.Next(6,23),4);
            }
            Rect(g,0xd7ac70,409,0,71,285);
            for(int j=0;j<90;j++) {
                int y=j*4;
                Rect(g,0xb38456,410,y,random.Next(3,10),4);
                Rect(g,0xecc17e,425+random.Next(3),y,7,4);
                Rect(g,0xecc17e,463+random.Next(3),y,6,4);
            }
            for(int i=0;i<3400;i++) {
                int x=random.Next(480),y=random.Next(300);
                Rect(g,x>409?0xbc9567:i%2==0?0x699e43:0xa5cc57,x,y,random.Next(1,6),2);
                if(x<407 && i%4==0) {
                    Rect(g,0x4f883f,x,y,1,3);
                    Rect(g,0x5c9238,x+2,y-1,1,3);
                    Rect(g,0xc0d856,x+1,y+1,1,2);
                }
                if(i%24==0 && x<380) {
                    Rect(g,0x4c8248,x,y,1,4);
                    Rect(g,i%36==0?0xffefb5:0xffae51,x-1,y,3,2);
                }
            }
            for(int i=0;i<3;i++) {
                int x=i==0?8:i==1?386:390;
                int y=i==2?202:0;
                for(int j=0;j<(i==0?285:i==1?116:100);j+=6) {
                    int u=x+(i==2?j:0);
                    Rect(g,ink,u,y+j,9,6); Rect(g,i==0?0x53789a:wood,u+1,y+j,7,5);
                    Rect(g,i==0?0x89b1bb:light,u+1,y+j,2,5);
                }
            }
            for(int y=125;y<242;y+=6) for(int x=18;x<330;x+=10) {
                if(!(y>=144 && y<165 && x<298 || x>=268 && x<298 && y>=150 && y<206 ||
                    x>=298 && y>=202 && y<218 || x>=108 && x<138 && y<150 ||
                    x>=108 && x<128 && y>=165 && y<218)) continue;
                Rect(g,0x826952,x,y,10,6);
                Rect(g,random.Next(2)==0?0xd4c59d:0xbfae8c,x,y,9,5);
                Rect(g,0xeed4a4,x+1,y,7,1);
                Rect(g,0xa48d76,x+8,y+1,1,4);
                if(random.Next(3)==0) Rect(g,0x83a244,x+7,y+4,3,2);
            }
            for(int i=0;i<3;i++) House(g,blocks[i],i);
            for(int i=0;i<4;i++) {
                int x=175+i%2*30,y=186+i/2*30;
                Rect(g,ink,x,y,12,8); Rect(g,0xd8894b,x+1,y+1,10,5);
                if(i<2) Rect(g,wood,x,y-4,12,4);
            }
            Rect(g,ink,169,194,56,19); Rect(g,0xeee3be,170,195,54,15);
            for(int i=0;i<5;i++) {
                Rect(g,0xcb5540,174+i*11,195,3,15);
                Rect(g,0xeb9153,80+i*4,214,3,17);
            }
            Rect(g,ink,99,243,50,18); Rect(g,0xa53c34,101,245,46,9);
            for(int i=0;i<7;i++) {
                Rect(g,0xd5ccab,104+i*6,241,1,15);
                Rect(g,0xff8840,103+i*6,246,3,6);
            }
            Rect(g,ink,257,224,39,55); Rect(g,0x93d7d4,259,226,35,51);
            Rect(g,0x3886ac,261,228,31,47);
            for(int j=0;j<23;j++) {
                int x=random.Next(262,286),y=random.Next(229,274);
                Rect(g,j%2==0?0x49a8be:0x28679e,x,y,random.Next(2,7),2);
            }
            for(int j=0;j<5;j++) {
                int x=5+j*96;
                Rect(g,0x543631,x,287,88,51);
                Rect(g,0x946043,x+2,289,84,47);
                for(int y=292;y<338;y+=13) {
                    Rect(g,0x6a4230,x+2,y,84,9);
                    for(int u=x+6;u<x+86;u+=10) {
                        int v=y+random.Next(3);
                        Rect(g,0x43302c,u-3,v+4,8,4);
                        Rect(g,0x28543e,u-4,v,8,6);
                        Rect(g,0x568d37,u-5,v-2,5,5);
                        Rect(g,0x96bf42,u,v-3,4,5);
                        Rect(g,0xc0da57,u-3,v-2,2,2);
                        if(j%2==0) Rect(g,j==2?0xff9632:0xec4e33,u-1,v+2,3,3);
                    }
                }
            }
            for(int j=0;j<18;j++) {
                int x=random.Next(172,220),y=random.Next(196,207);
                Rect(g,0xdbb484,x,y,3,2);
            }
            for(int j=0;j<3;j++) {
                int x=180+j*16;
                g.FillEllipse(Brushes.SlateGray,x,198,9,8);
                g.FillEllipse(Brushes.Ivory,x,197,9,7);
                Rect(g,0x8e4333,x+2,199,4,3); Rect(g,0x749840,x+5,200,2,2);
            }
            Rect(g,0x2d6851,190,192,4,9); Rect(g,0x25503d,191,189,2,4);
            Rect(g,0xffc767,190,196,4,3);
            Rect(g,ink,79,213,19,20);
            for(int j=0;j<4;j++) {
                Rect(g,0xb8abb0,81+j*4,214,1,17);
                Rect(g,0xde6934,80+j*4,217,3,10);
                Rect(g,0xffbd63,80+j*4,218,2,3);
            }
            for(int j=0;j<7;j++) {
                Rect(g,0x732f34,103+j*6,248,3,2);
                Rect(g,0xffcf6a,103+j*6,246,2,2);
            }
            foreach(var tree in new[]{new Point(37,39),new Point(89,31),new Point(131,23),
                new Point(29,211),new Point(43,259),new Point(349,267),new Point(455,86),
                new Point(223,104),new Point(366,101),new Point(23,98),new Point(16,279),
                new Point(379,274),new Point(463,235)}) {
                int x=tree.X,y=tree.Y;
                g.FillEllipse(Brushes.DarkOliveGreen,x-14,y-11,46,16);
                Rect(g,ink,x-4,y-22,9,22);
                Rect(g,0x855039,x-3,y-20,5,19);
                Rect(g,0xcf884f,x-3,y-12,2,9);
                for(int j=0;j<35;j++) {
                    int u=x+random.Next(-18,19),v=y-15-j/2+random.Next(-5,5)+Math.Abs(x-u)/2;
                    int c=j<10?0x245345:j<24?0x377644:0x589637;
                    g.FillEllipse(Brushes.DarkSlateGray,u-9,v-8,20,15);
                    for(int k=0;k<14;k++) {
                        int dx=random.Next(-9,6),dy=random.Next(-8,2);
                        Rect(g,c,u+dx,v+dy,5,5);
                        Rect(g,j<12?0x4f913d:j<25?0x7db040:0xa4c94a,u+dx,v+dy,4,2);
                        if(k%3==0) Rect(g,0xc8d959,u+dx,v+dy,2,1);
                    }
                    if(j%4==0) {
                        Rect(g,0xa33234,u,v,4,4); Rect(g,0xfa5936,u,v,3,3); Rect(g,0xffc75d,u,v,1,1);
                    }
                }
            }
            for(int i=0;i<60;i++) {
                int x=random.Next(19,105),y=random.Next(128,140);
                Rect(g,0x3c7742,x,y,4,4); Rect(g,i%2==0?0xff705a:0xffdf64,x,y,2,2);
            }
        }
    }
    // Columns follow names. Rows are yard pose, standing, left step and right step.
    readonly Bitmap sprites=new Bitmap(typeof(Basement),"Heroes.png");
    bool facingLeft;
    void DrawYard(Graphics g) {
        int bob=(int)(Math.Sin(seconds*5)*2);
        using(var a=Graphics.FromImage(scene)) {
            a.DrawImageUnscaled(yard,0,0);
            for(int j=0;j<5;j++) {
                int t=(int)(seconds*15+j*7)%35;
                Rect(a,0xf5dfbd,401+t/3,97-t,4+t/5,4);
                Rect(a,0xeee1b7,119+t/5,243-t/3,3,2);
                Rect(a,0x74c9de,264+j%2*9+bob,230+j*10,8,1);
            }
            for(int i=0;i<names.Length;i++) {
                if(mode==Mode.Yard && i==pick) continue;
                int x=spots[i].X,y=PoseY(i);
                if(i!=5) a.FillEllipse(Brushes.DarkOliveGreen,x-8,spots[i].Y-3,18,5);
                DrawHero(a,i,x,y,true,false);
            }
            if(mode==Mode.Yard) {
                int x=(int)hero.x,y=(int)hero.y;
                a.FillEllipse(Brushes.DarkOliveGreen,x-8,y-3,18,5);
                DrawHero(a,pick,x,y,false,facingLeft);
            }
        }
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(scene,0,0,W,H);
        int hover=mode==Mode.Pick?Hovered():-1;
        if(hover>=0) {
            int x=spots[hover].X*2-42,y=PoseY(hover)*2-108;
            Panel(g,x-6,y-2,96,34,accents[hover],night);
            Label(g,names[hover],x+42,y+9,cream,2,true);
        }
    }
    protected override void Dispose(bool disposing) {
        if(disposing) {actions.Dispose(); merchant.Dispose(); sprites.Dispose(); timer.Dispose(); bath.Dispose(); world.Dispose(); yard.Dispose(); scene.Dispose();}
        base.Dispose(disposing);
    }
}
