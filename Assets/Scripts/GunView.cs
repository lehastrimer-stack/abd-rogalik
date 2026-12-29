using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    Texture2D shotArt;
    enum GunFx { Chips, Bubble, Arc, Beam }
    [System.Serializable]
    struct GunEffect {
        public GunFx kind;
        public Vector2 from,to;
        public Color32 tint;
        public float born,duration,radius;
    }
    readonly List<GunEffect> gunEffects=new();

    void GunImpact(Round p,bool burst=false) {
        gunEffects.Add(new GunEffect{
            kind=burst?GunFx.Bubble:GunFx.Chips,tint=ShotTint(p),
            from=new Vector2((float)p.x,(float)p.y-MuzzleHeight),born=fireClock,duration=burst?.28f:.16f,
            radius=p.special?68:40
        });
    }
    void ElectricArc(Body a,Body b) {
        gunEffects.Add(new GunEffect{kind=GunFx.Arc,tint=weapons[(int)Weapon.Tesla].color,
            from=new Vector2((float)a.x,(float)a.y-MuzzleHeight),to=new Vector2((float)b.x,(float)b.y-MuzzleHeight),
            born=fireClock,duration=.17f});
    }

    bool ShowGun => !village && Armed && !actionArt && roll<=0 && fallRemaining<=0 &&
        !Teleporting && mode!=Mode.Win && mode!=Mode.Dead;
    double SightAngle => recoil>.055?barrelAngle:GunAngle;

    void DrawHeldGun(float x,float y,float s) {
        float a=(float)SightAngle;
        bool left=Mathf.Cos(a)<0;
        float kick=(float)(recoil/.105);
        float tilt=ReloadTime>0 && recoil<=0?Mathf.Sin((float)(ReloadTime/ReloadDuration((int)weapon))*Mathf.PI):0;
        a+=(left?-1:1)*(.76f*tilt-.18f*kick);
        var dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
        float wobble=walkTime>0?Mathf.Round(Mathf.Sin((float)walkTime*11)*1.5f):0;
        var origin=new Vector2(x,y-(MuzzleHeight-1+wobble)*s);
        var center=origin+dir*((13-2*kick)*s);
        var saved=PixelCanvas.matrix;
        PixelCanvas.RotateAroundPivot(a*Mathf.Rad2Deg,center);
        var uv=left?new Rect(0,1,1,-1):new Rect(0,0,1,1);
        PixelCanvas.DrawTextureWithTexCoords(new Rect(center.x-11*s,center.y-7*s,22*s,14*s),WeaponIcon((int)weapon),uv);
        float hand=left?-5:1;
        DevFill(new Rect(center.x-7*s,center.y+hand*s,5*s,4*s),devInk);
        DevFill(new Rect(center.x-6*s,center.y+(hand+1)*s,3*s,2*s),new Color32(255,195,146,255));
        if(kick>.22f) {
            float length=Mathf.Ceil(kick*(weapon==Weapon.Pelmeni?18:12));
            float tip=center.x+11*s;
            DevFill(new Rect(tip,center.y-2*s,length*s,4*s),Current.color);
            DevFill(new Rect(tip+3*s,center.y-4*s,2*s,8*s),Current.color);
            DevFill(new Rect(tip,center.y-s,(length+1)*s,2*s),Color.white);
            DevFill(new Rect(tip+(length+3)*s,center.y-2*s,2*s,s),Current.color);
            var light=center+dir*11*s;
            Glow(light.x/s+CameraX,light.y/s+CameraY-34,32,Current.color,.61f*kick);
        }
        PixelCanvas.matrix=saved;
    }

    void WorldPixel(double x,double y,int size,Color ink) {
        float u=(int)Math.Round(x)-CameraX-size/2,v=(int)Math.Round(y)-CameraY+34-size/2;
        float s=scale;
        DevFill(new Rect(u*s,v*s,size*s,size*s),ink);
    }

    void DrawGunfire() {
        DrawLobs();
        foreach(Round p in roundsInFlight) {
            double px=p.x,py=p.y-MuzzleHeight;
            var tint=ShotTint(p);
            if(p.gun==Weapon.Soap && p.attached!=null) py-=Math.Sin(30*p.age)*2;
            if(p.attached==null) for(int j=1;j<=3;j++) {
                double d=4*j;
                Color ink=tint;ink.a=.68f-.16f*j;
                WorldPixel(px-d*Math.Cos(p.angle),py-d*Math.Sin(p.angle),4-j,ink);
            }
            float angle=p.gun switch {
                Weapon.Soap or Weapon.Signal or Weapon.Alarm or Weapon.Karaoke=>0,
                Weapon.Slipper or Weapon.Corn or Weapon.Disco or Weapon.Saw or Weapon.Nut or Weapon.Elastic=>(float)p.age*870,
                Weapon.Doll or Weapon.Duck or Weapon.Bell or Weapon.Photo or Weapon.Tea=>Mathf.Sin((float)p.age*15)*13,
                _=>(float)p.angle*Mathf.Rad2Deg
            };
            int radius=p.satellite!=0 || p.secondary?5:p.charged?14:p.special?(p.gun==Weapon.Soap?16:10):p.attached!=null?10:8;
            if(p.gun==Weapon.Snow && !p.simple) radius=5+(int)Math.Min(9,p.travel/22)+(p.special?3:0);
            if(p.gun==Weapon.Doll && !p.simple) radius=11-3*p.signal;
            if(p.gun==Weapon.Squash && p.simple) radius=7+3*p.signal;
            if(p.gun==Weapon.Bowling && p.secondary) Frame(shotArt,px,py,33,1,16,16,6);
            else if(p.gun==Weapon.Domino && !p.simple) Frame(shotArt,px,py,34+p.signal,1,16,16,8);
            else if(p.gun==Weapon.Signal) Frame(shotArt,px,py,9+p.signal,1,16,16,8);
            else RoundSprite(p.gun==Weapon.Builder && p.secondary?Weapon.Thread:p.gun,px,py,radius,angle);
            Glow(px,py,p.gun==Weapon.Pelmeni?11:16,tint,p.bounced?.8f:.34f);
        }
        foreach(var fx in gunEffects) {
            float t=(fireClock-fx.born)/fx.duration;
            Color color=fx.tint;color.a=1-t;
            if(fx.kind==GunFx.Beam) {
                LightRay(fx.from,fx.to,color,fx.radius);
                continue;
            }
            if(fx.kind==GunFx.Arc) {
                var delta=fx.to-fx.from;
                var normal=new Vector2(-delta.y,delta.x).normalized;
                int count=Math.Max(2,Mathf.CeilToInt(delta.magnitude/7));
                var prev=fx.from;
                for(int j=1;j<=count;j++) {
                    var q=fx.from+delta*(j/(float)count);
                    if(j<count) q+=normal*(4*Mathf.Sin(23*j+Mathf.Floor(t*5)));
                    int steps=Mathf.CeilToInt((q-prev).magnitude);
                    for(int i=1;i<=steps;i++) {
                        var v=Vector2.Lerp(prev,q,i/(float)steps);
                        WorldPixel(v.x,v.y,2,t<.4f?Color.white:color);
                    }
                    Glow(q.x,q.y,13,fx.tint,.33f*(1-t));
                    prev=q;
                }
                continue;
            }
            bool pop=fx.kind==GunFx.Bubble;
            int n=pop?22:6;
            for(int j=0;j<n;j++) {
                float a=j*Mathf.PI*2/n+fx.born;
                float r=(1-(1-t)*(1-t))*(pop?fx.radius:8+j%3*3);
                WorldPixel(fx.from.x+Mathf.Cos(a)*r,fx.from.y+Mathf.Sin(a)*r,t<.5f?2:1,j%3==0 && t<.4f?Color.white:color);
            }
            Glow(fx.from.x,fx.from.y,pop?45:16,fx.tint,(1-t)*(pop?.7f:.32f));
        }
    }

    bool ShowReticle => !village && mode==Mode.Play && !devOpen && !Teleporting &&
        !keys.Contains(KeyCode.Tab) && fallRemaining<=0 && !double.IsNaN(pointerX);

    void DrawReticle(float s) {
        if(!ShowReticle) return;
        float x=Mathf.Round((float)pointerX+HudX),y=Mathf.Round((float)pointerY+HudY);
        Color ink=ReloadTime>0?devGold:Color.white;
        for(int i=0;i<4;i++) {
            int dx=i==0?-1:i==1?1:0,dy=i==2?-1:i==3?1:0;
            int d=5+Mathf.RoundToInt((float)recoil*18);
            float left=x+dx*d-(dx==0?1:0),top=y+dy*d-(dy==0?1:0);
            int w=dx==0?3:1,h=dy==0?3:1;
            DevFill(new Rect((left-1)*s,(top-1)*s,(w+2)*s,(h+2)*s),devInk);
            DevFill(new Rect(left*s,top*s,w*s,h*s),ink);
        }
        DevFill(new Rect((x-1)*s,(y-1)*s,3*s,3*s),devInk);
        DevFill(new Rect(x*s,y*s,s,s),ink);
    }
}
