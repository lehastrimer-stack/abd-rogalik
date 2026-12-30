using System;
using UnityEngine;

public partial class Abdrogalik {
    const double RefillSeconds=.84;
    double shakeLeft,shakeLength,shakePower;
    int kickX,kickY;
    void Shake(double strength,double duration) {
        if(!shakeEnabled || strength<shakePower*shakeLeft/Math.Max(.001,shakeLength)) return;
        shakePower=strength;
        shakeLeft=shakeLength=duration;
    }
    void StepShake(double dt) {
        shakeLeft=Math.Max(0,shakeLeft-dt);
        if(shakeLeft<=0 || !shakeEnabled) { kickX=kickY=0;return; }
        double k=shakeLeft/shakeLength,phase=(shakeLength-shakeLeft)*94;
        kickX=(int)Math.Round(shakePower*k*k*Math.Sin(phase));
        kickY=(int)Math.Round(shakePower*.68*k*k*Math.Sin(phase*1.39+.72));
    }
    bool shakeEnabled=true;

    // Stored HP is cumulative so poison, impact and explosion damage all use
    // the same path. A single hit cannot consume the next bar.
    static double BarFraction(Body e) => Math.Clamp(3*e.hp/e.max-3+(e.speaker?.phase??1),0,1);
    static double VisibleBar(Body e) {
        var f=e.speaker;
        if(f==null || f.refill<=0) return BarFraction(e);
        double t=Math.Clamp(1-f.refill/RefillSeconds,0,1);
        return (3-2*t)*t*t;
    }
    static void DealDamage(Body e,double amount) {
        if(e.type==OilBoss) amount*=1-OilArmor(e);
        if(e.type==Shutter && e.cast>0) amount*=.15;
        if(e.type==Screw && e.fuse>0) return;
        if(e.type!=Speaker) {e.hp-=amount;return;}
        var f=e.speaker??=new SpeakerFight();
        if(f.refill>0) return;
        e.hp=Math.Max(e.max*(3-f.phase)/3,e.hp-amount);
        // A direct blow or damage over time can cross the boundary while stunned.
        if(BarFraction(e)<=0) e.stun=0;
    }
    void SpeakerChange(Body e,int phase) {
        var f=e.speaker;
        f.phase=phase;
        f.phaseFlash=1.38;
        f.refill=RefillSeconds;
        f.healthTrail=1;
        f.track=f.finale?Track.Stereo:Track.Dogs;
        f.dash=0;f.beats=0;f.warned=false;
        shots.RemoveAll(b=>b.type==Speaker);
        vents.Clear();
        e.t=1.85;e.stun=0;e.flash=0;
        Sound(Fx.Rush,.55f,e,f.finale?1.24f:.72f);
        Sound(Fx.SubBass,.57f,e,.75f);
        Shake(5.8,.46);
        Scatter(e.x,e.y-16,Scrap.Metal,11,45);
        ShowStrike(StrikeRow.Shock,e.x,e.y-13,91);
    }

    void SpeakerEnergy(Body e,Color32 ink,float beat) {
        var f=e.speaker;
        if(f==null) return;
        if(f.refill>0) {
            float t=1-(float)(f.refill/RefillSeconds);
            float strength=1-t;
            Glow(e.x,e.y-35,123,ink,.88f*strength);
            for(int j=0;j<3;j++) {
                float v=t*1.48f-.23f*j;
                if(v<0 || v>=1) continue;
                float r=16+v*199;
                var color=Color.Lerp(ink,Color.white,.63f*v);
                color.a=(1-v)*.87f;
                Ring(e.x,e.y-18,r,.73f,108,color);
                Ring(e.x,e.y-18,r+2,.73f,108,color);
            }
            for(int i=0;i<34;i++) {
                float angle=i*2.39996f,rad=17+t*(50+i%6*12);
                float x=(float)e.x+rad*Mathf.Cos(angle),y=(float)e.y-37+rad*.58f*Mathf.Sin(angle)-42*t*(1-t);
                var color=Color.Lerp(ink,Color.white,(i%3)*.4f);
                color.a=strength;
                WorldPixel(x,y,2+i%3,color);
                if(i%4==0) Glow(x,y,13,ink,strength);
            }
            for(int sign=-1;sign<=1;sign+=2) {
                Vector2 a=AmpBase(room,sign)+new Vector2Int(0,-15);
                Vector2 b=new((float)e.x+sign*22,(float)e.y-54);
                Vector2 p=a;
                for(int i=1;i<=9;i++){
                    var q=Vector2.Lerp(a,b,i/9f);
                    if(i<9) q.x+=Mathf.Sin(fireClock*55+3.74f*i)*10;
                    LightRay(p,q,Color.Lerp(Color.clear,ink,strength),2);
                    p=q;
                }
            }
        }
        if(beat>0) {
            for(int j=0;j<2;j++) {
                double y=e.y-23-j*29;
                Ring(e.x+4,y,11+(1-beat)*19,1,26,Color.Lerp(Color.clear,ink,beat*.69f));
            }
        }
    }
}
