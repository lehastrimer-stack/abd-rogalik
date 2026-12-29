using System;
using UnityEngine;

public partial class Abdrogalik {
    // Half-resolution light field in camera space. Only visit the pixels under
    // each light, including for large volleys of overlapping projectiles.
    int LightWidth => ViewWidth/2;
    int LightHeight => ViewHeight/2;
    Color32[] radiance=new Color32[240*169];
    Texture2D lightField;
    float fireClock;

    void Glow(double x,double y,float radius,Color32 tint,float power=1) {
        float u=((float)x-CameraX-1)*.5f,v=((float)y-CameraY+33)*.5f,r=radius*.5f;
        int left=Math.Max(0,(int)(u-r)),right=Math.Min(LightWidth-1,(int)(u+r));
        int top=Math.Max(0,(int)(v-r)),bottom=Math.Min(LightHeight-1,(int)(v+r));
        float inv=1/(r*r);
        for(int j=top;j<=bottom;j++) {
            float dy=(j-v)*(j-v)*inv;
            for(int i=left;i<=right;i++) {
                float d=dy+(i-u)*(i-u)*inv;
                if(d>=1) continue;
                float k=power*(1-d)*(1-d)/(1+6*d);
                ref var c=ref radiance[j*LightWidth+i];
                c.r=(byte)Math.Min(255,c.r+(int)(tint.r*k));
                c.g=(byte)Math.Min(255,c.g+(int)(tint.g*k));
                c.b=(byte)Math.Min(255,c.b+(int)(tint.b*k));
            }
        }
    }

    // The alpha plane holds the light available to scatter through steam.
    // Rays stop at the room boundary and lose strength behind furniture.
    readonly float[] rayTransmission=new float[49];
    void LightShaft(float x,float y,float tilt,float length,float width,float strength) {
        float ox=x-CameraX,oy=y-CameraY+34;
        if(ox+length+12<0 || oy+length<0 || ox-length-12>ViewWidth || oy>ViewHeight) return;
        Array.Fill(rayTransmission,1f);
        int start=Math.Max(0,Mathf.CeilToInt((oy-1)*.5f));
        int end=Math.Min(LightHeight,Mathf.CeilToInt((oy+length)*.5f));
        for(int v=start;v<end;v++) {
            float d=2*v+1-oy,t=d/length,r=5+width*d,mid=ox+d*tilt;
            int left=Math.Max(0,Mathf.FloorToInt((mid-r)*.5f));
            int right=Math.Min(LightWidth,Mathf.CeilToInt((mid+r)*.5f));
            int wy=(int)(y+d);
            if(wy<0 || wy>=mapHeight) continue;
            float gain=strength*(1-t)*(1-t)*Mathf.Min(1,d*.072f);
            for(int u=left;u<right;u++) {
                float a=(2*u+1-mid)/r;
                if(Mathf.Abs(a)>=1) continue;
                int wx=2*u+1+CameraX;
                if(wx<0 || wx>=mapWidth) continue;
                int ray=(int)((1+a)*24);
                if(d>22 && !floor[wx,wy]) rayTransmission[ray]*=.74f;
                float rib=Mathf.Abs(a+.31f)<.052f || Mathf.Abs(a-.48f)<.077f?.42f:1;
                float k=gain*(1-a*a)*rib*(.15f+.85f*rayTransmission[ray]);
                ref var c=ref radiance[v*LightWidth+u];
                c.a=(byte)Math.Min(255,c.a+(int)(255*k));
            }
        }
    }

    void FireLight(RectInt a,bool lamp) {
        float phase=a.x*.31f+a.y*.17f;
        float flicker=1+.08f*Mathf.Sin(fireClock*7+phase)+.055f*Mathf.Sin(fireClock*16-phase);
        float x=a.center.x,y=lamp?a.center.y:a.yMax-16;
        if(lamp) LightShaft(x,y,.23f+.16f*Mathf.Cos(phase),152,.36f,flicker*1.05f);
        else LightShaft(x,y+3,-.13f,63,.58f,flicker*.62f);
        Glow(x,y,lamp?73:96,lamp?new Color32(119,66,21,0):new Color32(140,52,13,0),flicker);
        Glow(x,y,17*flicker,new Color32(80,48,18,0),flicker);
    }

    void ProjectileLight(double x,double y,int type) {
        if(type==Blue || type==Green || type==Bacon) {
            // Bread catches just a little warm light, even in a 12-piece volley.
            Glow(x,y,9,new Color32(18,10,3,0));
        } else if(type==Hooch || type==Black) {
            Glow(x,y,16,new Color32(89,31,9,0));
        } else {
            Glow(x,y,18,new Color32(64,85,126,0));
        }
    }

    void BindLighting() {
        if(!lightField) lightField=new Texture2D(LightWidth,LightHeight,TextureFormat.RGBA32,false,true) {
            filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
        };
        lightField.SetPixels32(radiance);
        lightField.Apply(false);
        roomFog.SetTexture("_LightField",lightField);
        roomFog.SetFloat("_Seconds",fireClock);
    }
}
