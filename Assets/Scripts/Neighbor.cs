using System;
using UnityEngine;

public partial class Abdrogalik {
    const int Neighbor=14;
    const int NeighborHealth=760;
    const int ThrowSlipper=1, RunAtHero=2, PoundFloor=3;
    Texture2D neighborArt;
    Texture2D NeighborArt => neighborArt?neighborArt:neighborArt=Resources.Load<Texture2D>("Apartment/AngryNeighbor");
    static readonly Color32 neighborRed=new(255,83,60,255),neighborAmber=new(255,180,69,255);
    const int StompRadius=59;
    static bool Angry(Body e) => e.hp<=e.max*.5;
    static bool IsNeighbor(Body e) => e.type==Neighbor && e.hp>0;

    void SetUpNeighbor() {
        var c=interiors[bossRoom].center;
        occupants[bossRoom].Add(new Body(c.x,c.y,Neighbor){t=1.65});
    }

    // Close the lock behind the player's entire footprint, even during a diagonal roll.
    void ClearApartmentThreshold(int index) {
        if(!DoorsLocked(index)) return;
        var b=interiors[index];
        double margin=hero.r+2;
        hero.x=Math.Clamp(hero.x,b.x+margin,b.xMax-margin);
        hero.y=Math.Clamp(hero.y,b.y+margin,b.yMax-margin);
    }

    static double WindUp(Body e) => (e.burst==PoundFloor?.68:e.burst==RunAtHero?.86:.72)*(Angry(e)?.83:1);
    void TickNeighbor(Body e,double dt) {
        bool mad=Angry(e);
        double d=e.Dist(hero);
        if(e.fuse>0) {
            double x=e.x,y=e.y;
            MoveBody(e,e.angle,dt*(mad?345:292));
            if(e.Dist(hero)<e.r+hero.r+3 && ClearLine(e,hero,0)) Hurt();
            e.fuse=Math.Max(0,e.fuse-dt);
            if(Math.Abs(e.x-x)+Math.Abs(e.y-y)<.15*dt || e.fuse<=0) {
                e.fuse=0;e.t=.92;Shake(2.6,.18);Sound(Fx.Bump,.68f,e,.71f);
            }
            return;
        }
        if(e.cast>0) {
            e.cast=Math.Max(0,e.cast-dt);
            if(e.cast>0) return;
            if(e.burst==PoundFloor) {
                Sound(Fx.Slap,.78f,e,.79f);
                Shake(3,.19);
                if(d<StompRadius+hero.r && ClearLine(e,hero,0)) Hurt();
                e.t=mad?.62:.87;
            } else if(e.burst==RunAtHero) {
                e.fuse=.54;Sound(Fx.Rush,.52f,e,.77f);
            } else {
                int count=mad?5:3;
                for(int n=-count/2;n<=count/2;n++) {
                    var shoe=new Bullet(e,e.angle+n*.23,mad?168:136){r=4,t=3.6};
                    shoe.Move(shoe.angle,14);
                    shots.Add(shoe);
                }
                Sound(Fx.Flipflop,.78f,e,.91f);
                e.t=mad?.69:.96;
            }
            return;
        }
        e.t-=dt;
        bool clear=ClearLine(e,hero,1);
        if(e.t<=0 && clear && d<312) {
            e.angle=e.Aim(hero);
            e.burst=d<50?PoundFloor:e.pattern%3==1 && ClearLine(e,hero,e.r)?RunAtHero:ThrowSlipper;
            e.pattern++;
            e.cast=WindUp(e);
            Sound(e.burst==RunAtHero?Fx.Heavy:Fx.Sweep,.4f,e,.74f);
            return;
        }
        if((d>35 && (e.t<.57 || e.pattern==0)) || !clear) MoveBody(e,Chase(e,hero),(mad?74:55)*dt);
    }

    void DrawNeighbor(Body e) {
        bool mad=Angry(e);
        var color=mad?neighborRed:neighborAmber;
        int frame=(int)(e.anim*8)%2+2;
        if(e.cast>0) {
            double t=Math.Clamp(e.cast/WindUp(e),0,1);
            frame=t>.83?4:t>.3?5:6;
            if(e.burst==PoundFloor) {
                Ring(e.x,e.y,StompRadius,1,55,neighborRed);
                Ring(e.x,e.y,StompRadius*(1-t),1,36,devGold);
            } else {
                bool dash=e.burst==RunAtHero;
                int spread=dash?0:mad?2:1;
                for(int j=-spread;j<=spread;j++) {
                    double a=e.angle+j*.23;
                    for(int i=17;i<(dash?(mad?187:158):79);i+=7) {
                        double u=e.x+Math.Cos(a)*i,v=e.y+Math.Sin(a)*i;
                        if(Blocked(u,v,dash?e.r:2,true,true)) break;
                        WorldPixel(u,v,dash?3:2,(int)(t*15+i/7)%3==0?devGold:neighborRed);
                    }
                }
            }
            Glow(e.x+18,e.y-40,25,color,(float)(.85-.4*t));
        } else if(e.fuse>0) frame=7;
        else if(e.t>.57 && e.pattern!=0 || e.anim==0) frame=(int)(fireClock*4)%2;
        if(e.burst==PoundFloor && e.cast==0 && e.t>(mad?.4:.65))
            Ring(e.x,e.y,StompRadius,1,42,devGold);
        Frame(NeighborArt,e.x,e.y,frame,0,64,64,61,e);
    }

    void DrawSlipper(Bullet shot) {
        // Use the slipper from the approved raised-hand frame, above the fingers.
        float s=scale;
        float x=(float)Math.Round(shot.x-CameraX)*s,y=(float)Math.Round(shot.y-CameraY+34)*s;
        var saved=PixelCanvas.matrix;
        PixelCanvas.RotateAroundPivot((float)shot.angle*Mathf.Rad2Deg+fireClock*580,new Vector2(x,y));
        PixelCanvas.DrawTextureWithTexCoords(new Rect(x-8*s,y-7*s,16*s,14*s),NeighborArt,
            new Rect((5*64+45)/512f,48/64f,16/512f,14/64f));
        PixelCanvas.matrix=saved;
        Glow(shot.x,shot.y,13,neighborAmber,.48f);
    }

    void DrawNeighborHud(float s) {
        var e=foes.Find(IsNeighbor);
        if(e==null) return;
        int mid=HudWidth/2, bottom=HudHeight-8;
        var rim=new Color32(27,17,26,248);
        void Bar(int x,int y,int w,int h,Color ink)=>DevFill(new Rect((mid+x)*s,(bottom+y)*s,w*s,h*s),ink);
        Bar(-105,-12,210,12,rim);Bar(-107,-10,214,8,rim);
        Bar(-103,-10,206,8,new Color32(98,39,42,255));
        int life=(int)Math.Ceiling(204*e.hp/e.max);
        Bar(-102,-9,life,6,Angry(e)?neighborRed:neighborAmber);
        Bar(-102,-9,life,1,devGold);
        Bar(-1,-10,2,8,rim);
        HudText(mid-106,bottom-26,212,Angry(e)?"ЗЛОЙ СОСЕД   ·   В ЯРОСТИ":"ЗЛОЙ СОСЕД",Color.white,s);
    }
}
