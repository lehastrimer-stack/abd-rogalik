using System;
using UnityEngine;

public partial class Abdrogalik {
    Material hitMaterial;
    Texture2D remains;
    const double HitFlashTime=.117;

    void ImpactFeedback(Body e,double amount,double angle) {
        bool fresh=e.flash<.052;
        e.flinchAngle=angle;
        e.flinchStrength=Math.Clamp(1+amount/19,1,3.8)*(e.type is Speaker or OilBoss?.5:1);
        e.flash=HitFlashTime;
        if(!fresh) return;
        if(e.type==OilBoss) Sound(Fx.Splash,.21f,e,.8f,.12f);
        else if(IndustrialFoe(e.type)) Sound(Fx.Tin,.22f,e,1.08f,.095f);
        else if(e.type!=Speaker && Armed)
            Sound(e.type is Hooch or Black or Sprat?Fx.Tin:Giant(e.type)?Fx.Bump:Fx.Crumb,
                Giant(e.type)?.31f:.21f,e,amount>30?.8f:1.13f,.073f);
        if(amount>=30 || e.hp<=0) Shake(Giant(e.type)?1.9:1.25,.115);
    }
    void PaintSprite(Body target,Rect dest,Texture art,Rect uv) {
        if(target==null || target.flash<=0) {
            PixelCanvas.DrawTextureWithTexCoords(dest,art,uv);return;
        }
        // Separate the reaction from the physics body and from attack telegraphs.
        double elapsed=HitFlashTime-target.flash;
        float force=(float)(target.flinchStrength*target.flash/HitFlashTime*Math.Cos(elapsed*44));
        dest.x+=scale*Mathf.Round(force*(float)Math.Cos(target.flinchAngle));
        dest.y+=scale*Mathf.Round(force*(float)Math.Sin(target.flinchAngle));
        if(!hitMaterial) hitMaterial=new Material(Resources.Load<Shader>("HitFlash"));
        float flash=elapsed<.05f?.89f:elapsed<.078?.11f:(float)(target.flash*9.5);
        hitMaterial.SetFloat("_Impact",flash);
        Graphics.DrawTexture(dest,art,uv,0,0,0,0,Color.white,hitMaterial);
    }

    [System.Serializable]
    struct Corpse {
        public float x,y,angle,born;
        public int type;
    }
    void LeaveBody(Body e) {
        if(e.type==Lemon || e.type==Speaker || OverPit(e.x,e.y,0)) return;
        var fallen=plan[room].fallen;
        if(fallen.Count>=60) fallen.RemoveAt(0);
        // Start the collapse at the current height, even for a kill mid-dive.
        int submerged=e.type==OilBoss?Math.Clamp((int)Math.Round((88-TargetHeight(e))*7/75),0,7):0;
        fallen.Add(new Corpse{x=(float)e.x,y=(float)e.y,angle=e.type==OilBoss?0:(float)(Math.Sin(e.x*4+e.y)*19),
            type=e.type,born=fireClock-submerged/11f});
    }
    void DrawFallen(int index) {
        var fallen=plan[index].fallen;
        if(fallen.Count==0) return;
        if(!remains) remains=Resources.Load<Texture2D>("Leftovers");
        float s=scale;
        var old=PixelCanvas.color;
        var matrix=PixelCanvas.matrix;
        foreach(var body in fallen) {
            float x=body.x-CameraX,y=body.y+34-CameraY;
            if(x< -36 || y< -22 || x>ViewWidth+36 || y>ViewHeight+22) continue;
            float t=Mathf.Clamp01((fireClock-body.born)*5);
            float pop=4*t*(1-t);
            var point=new Vector2(Mathf.Round(x)*s,Mathf.Round(y-6*pop)*s);
            PixelCanvas.RotateAroundPivot(body.angle*(1+.7f*pop),point);
            float h=s*(1+.3f*pop);
            PixelCanvas.color=new Color(.9f,.85f,.79f,1);
            if(body.type==OilBoss) {
                int collapse=Mathf.Clamp(7-(int)((fireClock-body.born)*11),0,7);
                Frame(OilArt,body.x,body.y,collapse,1,128,112,94);
            } else if(IndustrialFoe(body.type)) Frame(IndustrialArt,body.x,body.y-6*pop,12,body.type-PlaneDrone,64,64,54);
            else if(ApartmentFoe(body.type)) Frame(FlatFoeArt,body.x,body.y-6*pop,12,body.type-Sausage,64,64,58);
            else PixelCanvas.DrawTextureWithTexCoords(new Rect(point.x-32*s,point.y-21*h,64*s,36*h),remains,
                new Rect(body.type/14f,0,1f/14,1));
            PixelCanvas.matrix=matrix;
        }
        PixelCanvas.color=old;
    }
}
