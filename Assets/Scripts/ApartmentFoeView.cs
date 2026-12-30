using System;
using UnityEngine;

public partial class Abdrogalik {
    Texture2D flatFoeArt;
    Texture2D FlatFoeArt=>flatFoeArt?flatFoeArt:flatFoeArt=Resources.Load<Texture2D>("Apartment/Foes");
    const int FlatEffectRow=Redbox-Sausage+1;

    void DrawApartmentHazards() {
        if(poisonPools.Count>0) {
            var old=PixelCanvas.color;
            foreach(var pool in poisonPools) {
                PixelCanvas.color=new Color(1,1,1,Mathf.Clamp01((float)pool.t*2));
                if(pool.type==OilBoss) Frame(OilEffects,pool.x,pool.y,pool.pattern%4,1,64,96,48);
                else Frame(FlatFoeArt,pool.x,pool.y,(int)(pool.t*6)%4,FlatEffectRow,64,64,32);
            }
            // Draw the bubbles on top of the complete slick so that neighbouring
            // deposits don't clip the animation.
            foreach(var pool in poisonPools) {
                if(pool.type!=OilBoss || pool.pattern%2!=0) continue;
                PixelCanvas.color=new Color(1,1,1,Mathf.Clamp01((float)pool.t*2));
                Frame(OilEffects,pool.x,pool.y,(int)(pool.t*8+pool.pattern*3)%8,2,64,96,48);
            }
            PixelCanvas.color=old;
        }
        foreach(var e in foes) {
            bool mine=e.type==FloorMine && e.fuse>0;
            if(mine || e.type==PinkBear && e.cast>0) {
                double r=mine?MineRadius:BearReach;
                double t=mine?e.fuse/MineDelay:e.cast/FlatWindup(PinkBear);
                Ring(e.x,e.y,r,1,52,neighborRed);
                Ring(e.x,e.y,r*(1-t),1,32,devGold);
            } else if(e.type==Doll && e.cast>0) {
                for(int d=9;d<DollRush*DollSpeed;d+=5) {
                    double x=e.x+Math.Cos(e.angle)*d,y=e.y+Math.Sin(e.angle)*d;
                    if(Blocked(x,y,e.r)) break;
                    WorldPixel(x,y,2,(d+(int)(e.cast*24))%3==0?devGold:neighborRed);
                }
            }
        }
    }

    void DrawApartmentFoe(Body e) {
        int f=(int)(e.anim*11)%8;
        if(e.type is Ghost or WineBag or FloorMine or SushiBox or Redbox) f=(int)(fireClock*8)%8;
        if(e.cast>0 || e.type==FloorMine && e.fuse>0) {
            double left=e.type==FloorMine?e.fuse/MineDelay:e.cast/FlatWindup(e.type);
            f=8+Math.Clamp((int)(4*(1-left)),0,3);
            var ink=e.type==Ghost?devMint:e.type==Sausage?devGold:neighborRed;
            Glow(e.x,e.y-FoeHeight(e.type)*.45,25,ink,(float)(.27+.54*(1-left)));
        } else if(e.type==Doll && e.fuse>0) f=11;
        if(e.type==Ghost) Glow(e.x,e.y-16,26,devMint,.31f);
        if(e.type==Sushi && e.t>0) f=8+(int)(e.t*12)%4;
        Frame(FlatFoeArt,e.x,e.y,f,e.type-Sausage,64,64,58,e);
    }

    void DrawApartmentShot(Bullet shot) {
        int col=shot.type==Sausage?4:shot.type==Ghost?5:6;
        Glow(shot.x,shot.y,14,col==4?devGold:col==5?devMint:neighborRed,.59f);
        Frame(FlatFoeArt,shot.x,shot.y,col,FlatEffectRow,64,64,32);
    }
}
