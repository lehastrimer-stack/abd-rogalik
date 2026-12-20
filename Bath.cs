using System;
using System.Drawing;
using System.Collections.Generic;

partial class Basement {
    readonly Point[] origins={new Point(0,0),new Point(544,0),new Point(544,334),new Point(1088,334),new Point(1088,0)};
    readonly Rectangle[] paths={new Rectangle(450,111,126,48),new Rectangle(758,242,52,124),
        new Rectangle(994,111+334,126,48),new Rectangle(1302,242,52,124)};
    readonly Rectangle[] gates={new Rectangle(463,111,10,48),new Rectangle(758,253,52,10),
        new Rectangle(1007,445,10,48),new Rectangle(1302,341,52,10),new Rectangle(1550,112,10,46)};
    readonly Rectangle[][] furniture={
        new[]{new Rectangle(165,162,55,18),new Rectangle(305,64,28,28),new Rectangle(61,205,64,20)},
        new[]{new Rectangle(303,55,46,33),new Rectangle(304,184,46,33),new Rectangle(123,97,22,22)},
        new[]{new Rectangle(115,188,70,30),new Rectangle(275,67,61,24),new Rectangle(64,101,20,20)},
        new[]{new Rectangle(127,175,69,25),new Rectangle(265,64,45,24),new Rectangle(375,155,28,22)},
        new[]{new Rectangle(277,183,83,50),new Rectangle(99,50,73,34),new Rectangle(368,164,24,24)},
        new[]{new Rectangle(276,95,111,21),new Rectangle(172,195,34,32),new Rectangle(316,183,57,20)},
        new[]{new Rectangle(136,67,30,30),new Rectangle(314,67,30,30),new Rectangle(136,174,30,30),new Rectangle(314,174,30,30)}
    };
    readonly Bitmap bath=new Bitmap(1568,604),world=new Bitmap(1568,604);
    readonly bool[,] floor=new bool[1568,604];
    double camX,camY,pointerX=double.NaN,pointerY;
    int CameraX {get{return (int)Math.Round(camX);}}
    int CameraY {get{return (int)Math.Round(camY);}}
    void AimWorld() {
        if(double.IsNaN(pointerX)) return;
        mouse.x=pointerX+CameraX; mouse.y=pointerY-34+CameraY;
    }
    void TrackRoom(double dt) {
        for(int i=0;i<5;i++) {
            var o=origins[i];
            if(hero.x<o.X+8 || hero.x>o.X+472 || hero.y<o.Y+8 || hero.y>o.Y+262) continue;
            if(room!=i) {
                room=i; foes=occupants[i]; center.x=o.X+240; center.y=o.Y+135;
                navCell=-1;
            }
            break;
        }
        if(room==4 && foes.Count==0 && gates[4].Contains((int)hero.x,(int)hero.y)) {Change(Mode.Win);return;}
        double blend=1-Math.Exp(-dt*10);
        camX+=(Math.Max(-14,Math.Min(1102,hero.x-240))-camX)*blend;
        camY+=(Math.Max(-14,Math.Min(348,hero.y-135))-camY)*blend;
        AimWorld();
    }
    bool Blocked(double x,double y,double r) {
        int l=(int)(x-r),u=(int)(y-r),b=(int)(y+r),v=(int)(x+r);
        if(l<0 || u<0 || v>=1568 || b>=604 || !floor[l,u] || !floor[l,b] || !floor[v,u] || !floor[v,b]) return true;
        for(int i=0;i<gates.Length;i++) {
            var gate=gates[i];
            if(v>=gate.Left && l<gate.Right && b>=gate.Top && u<gate.Bottom && occupants[i].Count>0) return true;
        }
        return false;
    }
    void FillFloor(Rectangle area,bool value) {
        for(int x=area.Left;x<area.Right;x++) for(int y=area.Top;y<area.Bottom;y++) floor[x,y]=value;
    }
    static Rectangle At(Rectangle b,Point o) {b.Offset(o);return b;}
    void BuildBath() {
        ResetCombat(); vents.Clear(); shots.Clear(); cloud=null; burst=bass=0; navCell=-1;
        center.x=240; center.y=135; camX=-14; camY=0; AimWorld();
        Array.Clear(floor,0,floor.Length);
        using(var g=Graphics.FromImage(bath)) {
            g.Clear(Tint(0x161220));
            foreach(var path in paths) {
                FillFloor(path,true); Boards(g,path,0);
                if(path.Width>path.Height) {
                    Rect(g,0x714136,path.X,path.Y-6,path.Width,6);
                    Rect(g,0x714136,path.X,path.Bottom,path.Width,6);
                } else {
                    Rect(g,0x714136,path.X-6,path.Y,6,path.Height);
                    Rect(g,0x714136,path.Right,path.Y,6,path.Height);
                }
            }
            for(int i=0;i<5;i++) {
                int id=route[i]; var o=origins[i];
                var list=occupants[i]=new List<Body>();
                var data=layouts[id];
                for(int k=0;k<data.Length;k+=3) list.Add(new Body(o.X+data[k],o.Y+data[k+1],data[k+2]){t=1.25});
                var bounds=new Rectangle(o.X+10,o.Y+16,460,244);
                FillFloor(bounds,true);
                foreach(var wall in walls[id]) FillFloor(At(wall,o),false);
                PaintRoom(g,o,id,bounds);
                foreach(var prop in furniture[id]) {
                    var p=At(prop,o);
                    FillFloor(p,false); Prop(g,p,id);
                }
            }
        }
        foes=occupants[0];
    }
    void Boards(Graphics g,Rectangle b,int id) {
        var random=new Random(b.X+b.Y);
        var state=g.Save(); g.SetClip(b);
        bool wet=id==2 || id==4;
        int tile=wet?16:10;
        int[] color=wet?new[]{0x36505a,0x3c5962,0x344c55}:id==1 || id==6?
            new[]{0x593039,0x60323a,0x68393a}:new[]{0x71433b,0x683c37,0x78483c};
        Rect(g,wet?0x233440:0x432431,b.X,b.Y,b.Width,b.Height);
        for(int y=b.Y;y<b.Bottom;y+=tile) for(int x=b.X-(wet?0:random.Next(52));x<b.Right;x+=wet?16:52) {
            int w=wet?15:51;
            Rect(g,color[random.Next(3)],x,y,w,tile-1);
            Rect(g,wet?0x557578:0x935541,x,y,w,1);
            if(wet) {
                Rect(g,0x496874,x+1,y+1,1,13);
                if(random.Next(4)==0) Rect(g,0x72949a,x+2,y+2,4,1);
            } else {
                Rect(g,0x422532,x+2,y+3,1,2);
                for(int k=0;k<4;k++) Rect(g,0x573033,x+random.Next(36),y+random.Next(2,8),random.Next(3,14),1);
            }
        }
        g.Restore(state);
    }
    void PaintRoom(Graphics g,Point o,int id,Rectangle b) {
        Boards(g,b,id);
        foreach(var wall in walls[id]) Rect(g,0x161220,o.X+wall.X,o.Y+wall.Y,wall.Width,wall.Height);
        var rnd=new Random(10+id);
        int trim=id==2 || id==4?0x639996:id==6?0xd46439:0xb47245;
        for(int y=b.Top;y<b.Bottom;y++) for(int x=b.Left;x<b.Right;x++) {
            if(!floor[x,y]) continue;
            if(!floor[x,y-1]) {
                Rect(g,ink,x,y-16,1,16); Rect(g,0x55303a,x,y-14,1,13);
                for(int j=0;j<3;j++) {
                    Rect(g,0x86503f,x,y-13+j*4,1,3);
                    Rect(g,trim,x,y-13+j*4,1,1);
                }
                Rect(g,trim,x,y-16,1,2);
                if(x%24<3) Rect(g,ink,x,y-14,1,14);
                if(x%24==1) Rect(g,0xe29d5d,x,y-13,1,11);
                using(var brush=new SolidBrush(Color.FromArgb(78,20,12,24))) g.FillRectangle(brush,x,y,1,7);
            }
            if(!floor[x,y+1]) {
                Rect(g,ink,x,y+1,1,9); Rect(g,trim,x,y+1,1,2);
                Rect(g,x%23<2?ink:0x713b33,x,y+3,1,4);
            }
            for(int j=-1;j<=1;j+=2) if(!floor[x+j,y]) {
                int u=j<0?x-9:x+1;
                Rect(g,ink,u,y,9,1);
                if(y%18!=0) {Rect(g,0x784139,u+1,y,7,1);Rect(g,trim,u+2,y,2,1);}
            }
        }
        for(int j=0;j<65;j++) {
            int x=b.X+rnd.Next(12,447),y=b.Y+rnd.Next(12,230);
            if(!floor[x,y]) continue;
            Rect(g,0x452833,x,y,3,2); Rect(g,j%3==0?0xc99b54:0x77633f,x+1,y-1,3,1);
        }
        foreach(int u in new[]{46,180,302,414}) {
            int x=o.X+u,y=b.Top;
            while(y<b.Bottom && !floor[x,y]) y++;
            if(y>=b.Bottom || floor[x,y-1]) continue;
            Lamp(g,x,y-6);
            if((u==180 || u==302) && floor[x+42,y]) {
                Rect(g,0x342531,x+14,y-7,29,2);
                for(int j=0;j<2;j++) {
                    int v=x+16+j*12;
                    Rect(g,j==0?0xf9dba3:0x74aba1,v,y-8,9,13);
                    Rect(g,0x9b6551,v,y+2,9,2);
                }
            }
        }
        for(int j=0;j<4;j++) {
            int x=o.X+new[]{85,139,350,399}[j],y=b.Top;
            while(y<b.Bottom && !floor[x,y]) y++;
            if(y>=b.Bottom || !floor[x-11,y] || !floor[x+11,y] || floor[x,y-1]) continue;
            if(id==1 || id==2 || id==4) {
                Rect(g,ink,x-16,y-10,32,8);Rect(g,0x956351,x-15,y-9,30,6);
                Rect(g,0xed9f60,x-15,y-8,30,2);
                for(int k=-1;k<=1;k+=2) Rect(g,0x4c3b48,x+k*9,y-11,4,10);
                Ring(g,0xe34937,x,y-6,5,2);Line(g,orange,x-4,y-6,x+4,y-6);
            } else {
                for(int k=-2;k<=2;k++) {
                    int u=x+k*4,v=y+4-Math.Abs(k)*2;
                    Line(g,wood,x,y-12,u,v,2); Disc(g,0x275144,u,v,5);
                    Disc(g,0x61843d,u,v-1,4);Rect(g,0xaec657,u-2,v,2,2);
                }
                Rect(g,light,x-3,y-9,7,2);
            }
        }
        if(id==3 || id==5 || id==6) {
            int x=o.X+151,y=o.Y+100;
            Rect(g,0x432336,x,y,178,70); Rect(g,0x98384a,x+2,y+2,174,66);
            Rect(g,0xd2874f,x+5,y+5,168,60); Rect(g,0x802d43,x+7,y+7,164,56);
            for(int k=0;k<13;k++) for(int j=0;j<2;j++) {
                int v=y+12+j*45;
                Rect(g,0xe8a557,x+15+k*12,v,5,1); Rect(g,0xe8a557,x+17+k*12,v-2,1,5);
            }
            Ring(g,0xbd5d48,x+89,y+35,17,2); Ring(g,0xc97948,x+89,y+35,13);
        }
    }
    void Lamp(Graphics g,int x,int y) {
        for(int r=32;r>0;r-=4) using(var glow=new SolidBrush(Color.FromArgb(20,255,140,38))) g.FillEllipse(glow,x-r,y-r,2*r,2*r);
        Rect(g,ink,x-5,y-7,11,15); Rect(g,0xdb5930,x-3,y-5,7,11);
        Rect(g,yellow,x-2,y-4,5,9); Rect(g,white,x-1,y-3,3,6); Rect(g,0x99512c,x-6,y-7,13,2);
    }
    void Prop(Graphics g,Rectangle p,int id) {
        int x=p.X,y=p.Y,w=p.Width,h=p.Height;
        Rect(g,0x34212c,x+3,y+3,w,h);
        Rect(g,ink,x,y-5,w,h+6);
        if((id==2 || id==4) && w>40) {
            Rect(g,0x997662,x+1,y-4,w-2,h+2); Rect(g,0xf6c48c,x+2,y-4,w-4,h-1);
            Rect(g,0x16465b,x+4,y-2,w-8,h-5); Rect(g,0x277789,x+5,y+1,w-10,h-9);
            for(int j=0;j<w-7;j+=8) Rect(g,0x65483c,x+j,y+h-5,1,5);
        } else if(id==1 || id==6) {
            Rect(g,0x585160,x+2,y-4,w-4,h+2);
            Rect(g,ink,x+4,y-2,w-8,h-12);
            for(int j=0;j<w-13;j+=6) {
                Disc(g,0x696171,x+7+j,y+3+j%3,4);Rect(g,0xb2a099,x+5+j,y+1+j%3,4,1);
            }
            Rect(g,ink,x+3,y+h-12,w-6,10);Rect(g,orange,x+5,y+h-11,w-10,7);
            for(int j=6;j<w-5;j+=4) Rect(g,ink,x+j,y+h-11,1,7);
        } else if(w<39) {
            for(int j=2;j<w-3;j+=4) Rect(g,0xb26139,x+j,y-4,3,h+3);
            Rect(g,0x514452,x+1,y+h-9,w-2,4);
            g.FillEllipse(Brushes.BurlyWood,x,y-9,w,12); g.FillEllipse(Brushes.SaddleBrown,x+2,y-7,w-4,8);
            Rect(g,light,x+w/2,y-7,2,9);
        } else {
            for(int j=0;j<h-3;j+=5) {
                Rect(g,0xbd7144,x+2,y-4+j,w-4,4);Rect(g,0xf8b362,x+2,y-4+j,w-4,1);
            }
            if(id==5) {
                for(int k=0;k<4;k++) {
                    int u=x+8+24*k;
                    Rect(g,ink,u,y-5,16,19);Rect(g,yellow,u+1,y-4,14,17);
                    Rect(g,accents[k],u+2,y-3,12,10);
                    Disc(g,ink,u+8,y+2,4);Disc(g,white,u+8,y+2,2);
                    Rect(g,wood,u+3,y+9,9,1);
                }
            } else for(int j=5;j<w-12;j+=22) {
                Rect(g,0xefe3b6,x+j,y-2,13,7); Rect(g,0x66afac,x+j+3,y-2,2,7);
            }
            Rect(g,0x955539,x+3,y+h-5,4,5);Rect(g,0x955539,x+w-7,y+h-5,4,5);
        }
    }

    void DrawLevel(Graphics g) {
        for(int i=0;i<5;i++) {
            var o=origins[i]; int id=route[i];

            foreach(var prop in furniture[id]) {
                var p=At(prop,o);
                if((id==4 || id==2) && p.Width>40) {
                    for(int j=0;j<7;j++) {
                        int t=(int)(seconds*9+j*13)%(p.Width-20);
                        Rect(g,j%2==0?blue:0x55a6b0,p.X+6+t,p.Y+3+(j*9)%(p.Height-12),7,1);
                    }
                }
                if(id==1 || id==6 || ((id==4 || id==2) && p.Width>40)) {
                    for(int j=0;j<9;j++) {
                        int h=((int)(seconds*23)+j*7)%35;
                        int x=p.X+6+(j*13)%(p.Width-12)+Sin(h*.16+j,3);
                        using(var brush=new SolidBrush(Color.FromArgb(125-h*3,id==1 || id==6?Tint(yellow):Color.White)))
                            g.FillEllipse(brush,x,p.Y-h,3+h/5,4+h/6);
                    }
                }
            }
            if(id==5) {
                int x=o.X+240,y=o.Y+135;
                g.FillEllipse(Brushes.Black,x-12,y+5,24,6);
                for(int k=-1;k<=1;k+=2) {
                    Rect(g,ink,x+k*4-4,y-6,8,15);
                    Rect(g,0x41544d,x+k*4-3,y-6,6,12);
                    Rect(g,0x768171,x+k*4-2,y-4,2,8);
                }
                y+=Sin(seconds*4,1);
                Rect(g,ink,x-9,y-19,18,16);Rect(g,0xb7bdbe,x-8,y-18,16,13);
                Rect(g,white,x-6,y-18,11,11);Rect(g,wood,x-8,y-32,16,17);
                Rect(g,light,x-5,y-26,10,9);Rect(g,ink,x-7,y-24,14,2);
                for(int k=-1;k<=1;k+=2) Rect(g,ink,x+k*3-2,y-24,5,4);
                int hand=Sin(seconds*5,2);
                Rect(g,light,x+7,y-14+hand,6,5);Rect(g,yellow,x+10,y-21+hand,6,9);
                Rect(g,blue,x+11,y-20+hand,4,5);
                DrawTag(g,"МАНАКОВ · E",x,y-49,yellow);
            }
            var b=gates[i];bool open=occupants[i].Count==0;
            int c=open?jade:0xe7463f;
            if(!open || i==4) Rect(g,ink,b.X,b.Y,b.Width,b.Height);
            for(int j=0;j<2;j++) {
                int px=b.Width<b.Height?b.X+5:b.X+b.Width*j;
                int py=b.Width<b.Height?b.Y+b.Height*j:b.Y+5;
                Rect(g,ink,px-8,py-8,16,16);Rect(g,wood,px-6,py-6,12,12);
                Rect(g,light,px-5,py-6,10,2);
                if(open) Spark(g,px,py-9-(int)(seconds*14+j*6)%14,jade,2);
            }
            if(b.Height>b.Width) {
                for(int k=0;k<b.Height;k+=6) Rect(g,c,b.X,b.Y+k,b.Width,open?1:3);
                for(int j=0;j<2;j++) Disc(g,c,b.X+5,b.Y+b.Height*j,4);
            } else {
                for(int k=0;k<b.Width;k+=6) Rect(g,c,b.X+k,b.Y,open?1:3,b.Height);
                for(int j=0;j<2;j++) Disc(g,c,b.X+b.Width*j,b.Y+5,4);
            }
            if(i==4 && open) DrawTag(g,"ВЫХОД",b.X-15,b.Y-15,jade);
        }
    }
}



