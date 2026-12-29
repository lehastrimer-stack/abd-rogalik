using System;
using UnityEngine;

public partial class Abdrogalik {
    static float SnackLift(Body e) => e.snack!=null && e.snack.jump>0 ? 37*Mathf.Sin(Mathf.PI*(float)(e.snack.jump/.64)) : 0;
    void NewSnackArt(Body target,int id,int frame,float centerX,float feet,float s,float height=1,float width=1) {
        float w=68*s*width,h=76*s*height;
        PaintSprite(target,new Rect(centerX-w*.5f,feet-h*70/76,w,h),snackSet,
            new Rect(frame/9f,1-(id-BaconXL+1)/(float)NewFoeCount,1/9f,1f/NewFoeCount));
    }
    void DrawNewSnack(Body e) {
        var st=e.snack;
        float s=scale;
        float h=1,w=1,lift=SnackLift(e);
        int frame=(int)(e.anim*11)%8;
        float angle=Giant(e.type)?Mathf.Sin((float)e.anim*8)*3:0;
        var color=snackInk[e.type-BaconXL];
        if(e.cast>0 && st?.healing!=true) {
            float t=(float)e.cast;
            h=Giant(e.type)?.83f:.93f;w=1.1f;
            angle=4*Mathf.Sin(t*22);
            Glow(e.x,e.y-18,Giant(e.type)?43:22,color,.28f);
        } else if(st!=null && st.rest>0) {
            h=Giant(e.type)?.72f:.97f;
            w=Giant(e.type)?1.16f:1;
            angle=0;
            if(e.type==Sprat) frame=8;
            if(e.type==CheeseXL || e.type==BaconXL)
                for(int i=0;i<3;i++) {
                    double a=fireClock*5+2*i;
                    Frame(shotArt,e.x+17*Math.Cos(a),e.y-53+3*Math.Sin(a),1,1,16,16,8);
                }
        } else if(st?.dash>0) {
            angle=Mathf.Cos((float)e.angle)*15;
            for(int i=2;i<=5;i++) {
                double d=i*8,x=e.x-d*Math.Cos(e.angle),y=e.y-d*Math.Sin(e.angle);
                WorldPixel(x,y+3*Math.Sin(i+fireClock*33),5-i/2,color);
            }
        }
        var pivot=new Vector2((float)(e.x-CameraX)*s,(float)(e.y-CameraY+34-lift)*s);
        var prev=PixelCanvas.matrix;
        if(angle!=0) PixelCanvas.RotateAroundPivot(angle,pivot);
        NewSnackArt(e,e.type,frame,pivot.x,pivot.y,e.type==Sprat?s*.52f:s,h,w);
        PixelCanvas.matrix=prev;
        if(e.type==Sprat && e.cast>0) Glow(e.x+4,e.y-15,9,bassPink,e.cast>.5?.54f:1.42f);
        if(e.type==Medic && st?.healing==true && st.patient!=null) {
            Body ally=st.patient;
            Vector2 start=new((float)e.x,(float)e.y-21),end=new((float)ally.x,(float)ally.y-12);
            LightRay(start,end,devMint,2);
            for(int i=0;i<3;i++) {
                var point=Vector2.Lerp(start,end,Mathf.Repeat(i/3f+fireClock*1.65f,1));
                WorldPixel(point.x,point.y,3,Color.white);
            }
            Glow(ally.x,ally.y-14,35,devMint,.47f);
        }
    }

    void DrawSnackFloor() {
        foreach(var pool in cream) {
            float alpha=Mathf.Clamp01((float)pool.t*2);
            var col=new Color(.58f,1,.43f,.74f*alpha);
            for(int k=-7;k<=7;k++) {
                int width=(int)Math.Sqrt(49-k*k)*3+2;
                DevFill(new Rect(((float)pool.x-CameraX-width)*scale,((float)pool.y+34-CameraY+k*2)*scale,
                    2*width*scale,2*scale),new Color(.75f,1,.66f,.4f*alpha));
            }
            Ring(pool.x,pool.y,pool.r,.68,24,col);
            for(int i=0;i<6;i++) WorldPixel(pool.x+14*Math.Cos(i*7),pool.y+9*Math.Sin(i*7),3,
                i%2==0?col:new Color(.15f,.44f,.14f,.85f*alpha));
        }
        foreach(var e in foes) if(e.cast>0 && (e.type==Sprat || e.type==BaconXL)) {
            bool sniper=e.type==Sprat;
            if(!sniper && e.burst>0) continue;
            var col=sniper?bassPink:bassAmber;
            double vx=Math.Cos(e.angle),vy=Math.Sin(e.angle);
            int length=sniper?510:440;
            int k=4;
            for(;k<length;k+=4) if(Blocked(e.x+vx*k,e.y+vy*k,sniper?2:e.r,sniper,sniper)) break;
            if(sniper) {
                var start=new Vector2((float)e.x+4,(float)e.y-15);
                var end=new Vector2((float)(e.x+vx*k),(float)(e.y+vy*k)-6);
                LightRay(start,end,col,e.cast>.5?1:2);
            } else for(int i=0;i<k;i+=8)
                for(int sign=-1;sign<=1;sign+=2)
                    WorldPixel(e.x+vx*i+vy*e.r*sign,e.y+vy*i-vx*e.r*sign,2,col);
        }
    }

    void DrawSnackBullet(int type,double x,double y,float angle) {
        var pivot=new Vector2((float)(x-CameraX)*scale,(float)(y+34-CameraY)*scale);
        var prev=PixelCanvas.matrix;
        if(angle!=0) PixelCanvas.RotateAroundPivot(angle,pivot);
        PixelCanvas.DrawTextureWithTexCoords(new Rect(pivot.x-8*scale,pivot.y-8*scale,16*scale,16*scale),snackShots,
            new Rect((type-BaconXL)/(float)NewFoeCount,0,1f/NewFoeCount,1));
        PixelCanvas.matrix=prev;
        Glow(x,y,15,snackInk[type-BaconXL],.38f);
    }
}
