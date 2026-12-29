using System;
using UnityEngine;

public partial class Abdrogalik {
    static readonly Color32[] signalColors={
        new(255,73,71,255),new(255,213,50,255),new(105,255,86,255)
    };
    static readonly Color32[] danceColors={
        new(255,110,220,255),new(74,241,255,255),new(255,234,120,255),
        new(237,103,49,255),new(255,124,91,255),new(145,255,165,255)
    };
    static Color32 ShotTint(Round p) => p.gun==Weapon.Signal?signalColors[p.signal]:weapons[(int)p.gun].color;

    void ImpactRing(Round p,int radius) {
        gunEffects.Add(new GunEffect{kind=GunFx.Bubble,tint=ShotTint(p),radius=radius,
            from=new Vector2((float)p.x,(float)p.y-MuzzleHeight),born=fireClock,duration=.29f});
    }

    void RoundSprite(Weapon gun,double x,double y,int half,float angle=0) {
        float s=scale;
        var pos=new Vector2(Mathf.Round((float)x-CameraX)*s,Mathf.Round((float)y-CameraY+34)*s);
        var saved=PixelCanvas.matrix;
        if(angle!=0) PixelCanvas.RotateAroundPivot(angle,pos);
        float r=half*s;
        PixelCanvas.DrawTextureWithTexCoords(new Rect(pos.x-r,pos.y-r,2*r,2*r),shotArt,
            new Rect((int)gun*16f/shotArt.width,.5f,16f/shotArt.width,.5f));
        PixelCanvas.matrix=saved;
    }

    void BeamFx(Body origin,Body to,Color32 tint,float duration,int width) {
        gunEffects.Add(new GunEffect{kind=GunFx.Beam,tint=tint,radius=width,
            from=new Vector2((float)origin.x,(float)origin.y-MuzzleHeight),
            to=new Vector2((float)to.x,(float)to.y-MuzzleHeight),born=fireClock,duration=duration});
    }

    void LightRay(Vector2 start,Vector2 end,Color color,float width) {
        var line=end-start;
        float len=line.magnitude;
        if(len<=0 || color.a<=0) return;
        float s=scale;
        var pivot=new Vector2((start.x-CameraX)*s,(start.y-CameraY+34)*s);
        var saved=PixelCanvas.matrix;
        PixelCanvas.RotateAroundPivot(Mathf.Atan2(line.y,line.x)*Mathf.Rad2Deg,pivot);
        Color halo=color;halo.a*=.19f;
        DevFill(new Rect(pivot.x,pivot.y-(width*.5f+2)*s,len*s,(width+4)*s),halo);
        DevFill(new Rect(pivot.x,pivot.y-width*.5f*s,len*s,width*s),color);
        if(width>=2) DevFill(new Rect(pivot.x,pivot.y-.5f*s,len*s,s),new Color(1,1,1,color.a));
        PixelCanvas.matrix=saved;
        Glow(end.x,end.y,19,color,.43f*color.a);
    }

    void DrawStatus(Body e) {
        if(e.magnetized>0 || e.heat>0) {
            double top=e.y-FoeHeight(e.type)-6-SnackLift(e);
            if(e.magnetized>0) RoundSprite(Weapon.Nut,e.x+9,top,5,fireClock*170);
            for(int i=0;i<e.heat;i++) WorldPixel(e.x-4+4*i,top,3,weapons[(int)Weapon.Microwave].color);
        }
        if(e.marked>0) {
            var c=weapons[(int)Weapon.Paint].color;
            double y=e.y-(e.type==Speaker?85:FoeHeight(e.type)+9+SnackLift(e));
            Ring(e.x,y,5,1,12,c);
            WorldPixel(e.x,y,3,Color.white);
            Glow(e.x,y,12,c,.6f);
        }
        if(e.chilled>0) {
            var c=weapons[(int)Weapon.Ice].color;
            Ring(e.x,e.y,e.r+3,.44f,14,c);
            for(int i=0;i<e.frost;i++) RoundSprite(Weapon.Ice,e.x-e.r+i*6,e.y-4,5,-90);
            Glow(e.x,e.y-3,18,c,.36f);
        }
        if(e.scorched>0) {
            var c=weapons[(int)Weapon.Coal].color;
            for(int i=-1;i<=1;i++) WorldPixel(e.x+5*i,e.y-3-(15*fireClock+6*i)%13,2,c);
        }
    }

    void DrawFields() {
        foreach(var f in fields) {
            var ink=weapons[(int)f.Kind].color;
            float age=(float)f.age,t=age/(float)f.lifetime;
            double x=f.x,y=f.y;
            switch(f.Kind) {
                case Weapon.Drum:
                    if(f.source.address?.hp>0) {
                        var target=f.source.address;
                        RoundSprite(f.Kind,target.x+9,target.y-21-19*(1-t),9,t*118);
                    }
                    break;
                case Weapon.Bell:
                    Ring(x,y-8,f.r*t,.7f,30,ink);
                    RoundSprite(f.Kind,x,y-9,8,Mathf.Sin(age*38)*21);
                    break;
                case Weapon.Brine:
                    // Shallow stepped ellipse under the actors. Its edge carries the only bright pixels.
                    for(int i=-4;i<=4;i++) {
                        int half=Mathf.RoundToInt((float)f.r*Mathf.Sqrt(1-i*i*.046f));
                        DevFill(new Rect(((float)x-half-CameraX)*scale,((float)y+3*i-CameraY+34)*scale,
                            half*2*scale,3*scale),new Color(.31f,.65f,.13f,.48f*(1-t*t)));
                    }
                    Ring(x,y,f.r,.48f,22,ink);
                    for(int i=0;i<6;i++) {
                        float u=(age*1.6f+i*.21f)%1;
                        double bx=x+Math.Cos(4*i)*19,by=y+Math.Sin(4*i)*9-6*u;
                        WorldPixel(bx,by,3,ink);
                        WorldPixel(bx,by,1,Color.white);
                    }
                    Glow(x,y,33,ink,.23f);
                    break;
                case Weapon.Coal:
                    for(int j=0;j<4;j++) {
                        float u=(age*2.7f+j*.29f)%1;
                        WorldPixel(x+Math.Sin(4*j+age)*5,y+Math.Cos(j)*3-u*12,
                            u<.6f?3:2,j%2==0?ink:devGold);
                    }
                    Glow(x,y-3,16,ink,.33f*(1-t));
                    break;
                case Weapon.Alarm:
                    Ring(x,y,28,.62f,19,new Color(1,.75f,.32f,.65f));
                    RoundSprite(f.Kind,x,y-6,10,Mathf.Round(Mathf.Sin(age*30)*t*13));
                    WorldPixel(x,y-15,3,(int)(age*7)%2==0?bassPink:Color.white);
                    Glow(x,y-6,21,ink,.5f);
                    break;
                case Weapon.Rain:
                    Ring(x,y,f.r,.62f,27,ink);
                    Ring(x,y,f.r*(1-t),.62f,17,Color.white);
                    break;
                case Weapon.Thread:
                    void Connection(Field b) {
                        if(b==null || b.age>=b.lifetime) return;
                        LightRay(new Vector2((float)x,(float)y-4),new Vector2((float)b.x,(float)b.y-4),ink,1);
                    }
                    Connection(f.previous); Connection(f.closing);
                    RoundSprite(f.Kind,x,y-7,9,107);
                    WorldPixel(x+2,y-13,4,ink);
                    break;
                case Weapon.Magnet:
                    for(int j=0;j<3;j++) {
                        float fraction=1-(age*1.15f+.33f*j)%1;
                        Color c=ink;c.a=fraction;
                        Ring(x,y-6,f.r*fraction,.78f,22,c);
                    }
                    RoundSprite(f.Kind,x,y-8,11,age*151);
                    Glow(x,y-9,43,ink,.54f);
                    break;
                case Weapon.Builder:
                    RoundSprite(f.Kind,x,y-5,13);
                    RoundSprite(Weapon.Thread,x+5*Math.Cos(f.angle),y-9+5*Math.Sin(f.angle),
                        10,(float)f.angle*Mathf.Rad2Deg);
                    Glow(x,y-9,16,ink,.43f);
                    break;
                case Weapon.Disco:
                    var origin=new Vector2((float)x,(float)y-11);
                    for(int i=0;i<f.rays.Length;i++) {
                        double a=f.angle+i*2*Math.PI/f.rays.Length;
                        var end=origin+new Vector2((float)Math.Cos(a),(float)Math.Sin(a))*(float)f.rays[i];
                        LightRay(origin,end,danceColors[i],2);
                    }
                    RoundSprite(f.Kind,x,y-12,13,Mathf.Floor(age*14)*15);
                    Glow(x,y-12,39,danceColors[(int)(age*11)%6],.42f);
                    break;
                case Weapon.Firework:
                    for(int j=0;j<12;j++) {
                        double a=j*Math.PI/6+age;
                        double sx=x+Math.Cos(a)*39*t,sy=y-10+Math.Sin(a)*39*t;
                        WorldPixel(sx,sy,3,danceColors[j%6]);
                        WorldPixel(sx,sy,1,Color.white);
                    }
                    break;
            }
        }
    }

    void DrawCasts() {
        foreach(var c in casts) {
            if(c.age<0) continue;
            if(c.gun>=Weapon.Bus) {DrawWorkshopCast(c);continue;}
            var at=c.at;
            float time=(float)c.age;
            var tint=c.Tint;
            float pulse=Mathf.PingPong(time*2.7f,1);
            double radius=c.radius;
            switch(c.gun) {
                case Weapon.Pelmeni:
                    for(int j=0;j<3;j++)
                        RoundSprite(c.gun,at.x+14*(j-1),at.y-15-45*(1-(time*4.35+j*.21)%1),8,time*410);
                    break;
                case Weapon.Bank:
                case Weapon.Orbit: {
                    bool bank=c.gun==Weapon.Bank;
                    int count=bank?6:5;
                    if(bank) at=hero;
                    for(int j=0;j<count;j++) {
                        double theta=2*Math.PI*j/count+time*(bank?4.7:6);
                        double size=radius*(bank?.66:Math.Max(0,1-time/1.53));
                        var orb=OffsetPoint(at,theta,size);
                        RoundSprite(c.gun,orb.x,orb.y-6,9,bank?0:time*180);
                        Glow(orb.x,orb.y-5,14,tint,.45f);
                    }
                    break;
                }
                case Weapon.Builder:
                    for(int j=-3;j<=3;j++) {
                        var block=OffsetPoint(at,c.angle+Math.Sign(j)*Math.PI*.5,Math.Abs(j)*radius/3);
                        WorldPixel(block.x,block.y-3,13,devInk);
                        WorldPixel(block.x,block.y-4,10,tint);
                        WorldPixel(block.x,block.y-5,6,devInk);
                        WorldPixel(block.x-1,block.y-6,3,devGold);
                    }
                    break;
                case Weapon.Tape:
                    at=c.from;
                    RoundSprite(c.gun,at.x,at.y-11-2*pulse,15);
                    WorldPixel(at.x+9,at.y-18,3,pulse<.5f?bassPink:Color.white);
                    break;
                case Weapon.Soap:
                case Weapon.Brine:
                case Weapon.Alarm:
                case Weapon.Seed:
                case Weapon.Signal: {
                    if(c.gun==Weapon.Brine) radius*=.52+.079*(c.beat-1);
                    if(c.gun==Weapon.Signal) tint=signalColors[Math.Clamp(c.beat-1,0,2)];
                    if(c.gun==Weapon.Seed) radius*=.35;
                    Ring(at.x,at.y,radius,1,44,tint);
                    for(int i=0;i<6;i++) {
                        double a=2*Math.PI*i/6+time*2;
                        WorldPixel(at.x+Math.Cos(a)*radius,at.y+Math.Sin(a)*radius,3,Color.white);
                    }
                    RoundSprite(c.gun,at.x,at.y-10,10);
                    Glow(at.x,at.y-5,(float)radius,tint,.29f+pulse*.2f);
                    break;
                }
            }
        }
    }

    void DrawLobs() {
        foreach(var f in fields) {
            if(f.Kind!=Weapon.Rain) continue;
            double t=f.age/f.lifetime,dist=f.speed*(1-t);
            double x=f.x-Math.Cos(f.angle)*dist;
            double y=f.y-Math.Sin(f.angle)*dist-MuzzleHeight-176*t*(1-t);
            RoundSprite(f.Kind,x,y,10);
            Glow(x,y,16,weapons[(int)f.Kind].color,.58f);
        }
    }
}
