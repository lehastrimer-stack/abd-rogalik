using System;
using UnityEngine;

public partial class Abdrogalik {
    void DrawWorkshopCast(Cast c) {
        double r=c.radius,t=c.age,a=c.angle;
        var at=c.at;
        var ink=c.Tint;
        const double turn=Math.PI*2;
        void Surround(int count,double size,double phase,int half,float spin=0) {
            for(int j=0;j<count;j++) {
                var point=OffsetPoint(at,turn*j/count+phase,size);
                RoundSprite(c.gun,point.x,point.y-MuzzleHeight,half,spin);
                Glow(point.x,point.y-MuzzleHeight,15,ink,.5f);
            }
        }
        switch(c.gun) {
            case Weapon.Saw: Surround(4,r*Math.Max(0,1-t/1.104),a+t*3.77,10,(float)t*1420);break;
            case Weapon.Jelly:
                Surround(8,r,0,9);
                Ring(at.x,at.y-6,r,1,39,ink);break;
            case Weapon.Chimney:
                for(int j=0;j<20;j++) {
                    double distance=r*(1-(t*1.94+j*.171)%1);
                    double axis=a+t*7+j*2.39;
                    WorldPixel(at.x+distance*Math.Cos(axis),at.y-9+distance*Math.Sin(axis),2+j%2,ink);
                }
                RoundSprite(c.gun,at.x,at.y-10,10+c.stored/2,(float)t*620);break;
            case Weapon.Bee: Surround(3,r*.48,t*6,7);break;
            case Weapon.Photo:
                for(int x=-1;x<=1;x+=2) for(int y=-1;y<=1;y+=2) {
                    var corner=new Vector2((float)(at.x+1.41*x*r),(float)(at.y+y*r-6));
                    LightRay(corner,corner-Vector2.right*(x*18),Color.white,2);
                    LightRay(corner,corner-Vector2.up*(y*15),ink,2);
                }
                Ring(at.x,at.y-6,9,1,13,ink);
                Glow(at.x,at.y-9,85,ink,(float)(t*t*3));break;
            case Weapon.Microwave:
                Ring(at.x,at.y-9,r*Math.Max(0,1-t),1,38,ink);
                for(int j=0;j<c.beat;j++) WorldPixel(at.x+4*j-10,at.y-27,3,ink);
                Glow(at.x,at.y-10,55,ink,(float)t*.54f);
                break;
            case Weapon.Berry: Surround(4,r,Math.PI*.25,10);break;
            case Weapon.Tea:
                Ring(at.x,at.y-4,r,.77,36,ink);
                for(int j=0;j<9;j++)
                    WorldPixel(at.x+Math.Sin(5.1*j+t)*r*.77,at.y-(28*t+9*j)%31,2,ink);
                RoundSprite(c.gun,at.x,at.y-8+Math.Sin(t*8)*5,10);
                Glow(at.x,at.y-6,(float)r,ink,.1f*c.beat);break;
            case Weapon.Pool:
                for(int i=0;i<4;i++) for(int j=0;j<=i;j++) {
                    double x=i*12,y=(j-i*.5)*13;
                    RoundSprite(c.gun,at.x+x*Math.Cos(a)-y*Math.Sin(a),at.y-10+x*Math.Sin(a)+y*Math.Cos(a),8);
                }
                break;
            case Weapon.Doll:
                RoundSprite(c.gun,at.x,at.y-13,19-c.beat*4);break;
            case Weapon.Domino:
                for(int i=c.beat;i<9;i++) {
                    var point=OffsetPoint(at,i<4?a+Math.PI:a,Math.Abs(i-4)*16);
                    RoundSprite(c.gun,point.x,point.y-9,8,i==c.beat?52:0);
                }
                break;
        }
    }
}
