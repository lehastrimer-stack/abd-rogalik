using System;
using UnityEngine;

public partial class Abdrogalik {
    [SerializeField] Texture2D artemJab,artemPunch,artemUpdate,artemCarbonara,artemInteract;
    [SerializeField] Texture2D artemHurt,artemShield,artemDeath,artemVictory;
    static readonly int[] rollFrameEnds={50,95,140,190,235,280,335,390,440};
    int rollDirection;
    bool faceLeft,faceUp,sidewaysStep;
    double walkTime,idleTime,landingTime;

    Texture2D actionArt;
    bool actionLeft;
    double actionTime,actionDuration,impactTime;
    int impactFrame;

    void StepStride(double dx,double dy,bool rolling) {
        if(dx!=0) faceLeft=dx<0;
        if(dx!=0 || dy!=0) faceUp=dy<0;
        sidewaysStep=dx!=0;
        // Use distance so speed upgrades also quicken the stride.
        double before=walkTime;
        walkTime=rolling || (dx==0 && dy==0)?0:walkTime+Math.Sqrt(dx*dx+dy*dy)/83;
        StepSound(before);
    }

    void PlayAction(Texture2D art,double duration,bool left,int contact=0,double windup=0) {
        actionArt=art;
        actionLeft=left;
        actionTime=0;
        actionDuration=duration;
        impactFrame=contact;
        impactTime=windup;
    }
    void StepAnimation(double dt) {
        idleTime=(idleTime+dt)%2.4;
        landingTime=Math.Max(0,landingTime-dt);
        if(!actionArt) return;
        actionTime=Math.Min(actionDuration,actionTime+dt);
        if(actionTime>=actionDuration && mode!=Mode.Dead && mode!=Mode.Win) actionArt=null;
    }
    int ActionFrame() {
        // The first cell is the standing pose. Begin on the first moving frame.
        int last=actionArt.width/44-1;
        if(impactFrame==0) return Math.Min(last,1+(int)(last*actionTime/actionDuration));
        if(actionTime+1e-9<impactTime)
            return 1+(int)((impactFrame-1)*actionTime/impactTime);
        double recovery=Math.Max(0,actionTime-impactTime)/(actionDuration-impactTime);
        return Math.Min(last,impactFrame+(int)((last-impactFrame+1)*recovery));
    }

    (Texture2D art,int col,int row,bool left) HeroPose() {
        if(mode==Mode.Dead || mode==Mode.Win) return (actionArt,ActionFrame(),0,actionLeft);
        if(Teleporting) {
            double time=travelTime<TravelCut?travelTime:TravelDuration-travelTime;
            return (artem,Math.Clamp((int)(time*25),0,5),8,faceLeft);
        }
        if(fallRemaining>0) return (artem,fallRemaining>.12f?12:13,8,faceLeft);
        if(roll>0) {
            int frame=0;
            double ms=(1-roll/RollDuration)*rollFrameEnds[^1];
            while(frame<rollFrameEnds.Length-1 && ms>=rollFrameEnds[frame]) frame++;
            int col=(rollDirection<2?12:0)+(rollDirection%2)*9+frame;
            return (artem,col,rollDirection<2?4:5,Math.Cos(rollAngle)<-.38);
        }
        if(actionArt) return (actionArt,ActionFrame(),0,actionLeft);
        if(ShowGun) {
            double aim=SightAngle;
            bool up=Math.Sin(aim)<-.38, left=Math.Cos(aim)<0;
            if(walkTime>0) return (artem,(up?0:20)+(sidewaysStep?6:0)+(int)(walkTime*11)%6,up?1:0,left);
            return (artem,(up?10:0)+(int)(idleTime*5)%10,0,left);
        }
        if(walkTime>0) {
            int start=faceUp?(sidewaysStep?24:18):(sidewaysStep?12:6);
            return (artem,start+(int)(walkTime*11)%6,2,faceLeft);
        }
        if(landingTime>0) return (artem,landingTime>.07?14:15,8,faceLeft);
        double t=village?yardTime:idleTime;
        // Keep the cane tip and both shoes planted throughout the breath.
        int idle=faceUp?(t<.6?22:t<1.2?23:t<1.8?26:27):
            t<.5?12:t<.95?13:t<1.82?14:t<1.93?15:t<2.02?16:17;
        return (artem,idle,1,faceLeft);
    }

    void DrawActor(float x,float y,float s) {
        var (art,col,row,left)=HeroPose();
        // Full atlas and action strips share the same stance at different offsets.
        bool atlas=art==artem;
        int height=atlas?40:34, pivot=atlas?22:left?26:18;
        float w=44f/art.width,h=(float)height/art.height;
        var dst=new Rect(x-pivot*s,y-(height-4)*s,44*s,height*s);
        var uv=new Rect((col+(left?1:0))*w,1-(row+1)*h,left?-w:w,h);
        Graphics.DrawTexture(dst,art,uv,0,0,0,0,village?yardNight:null,village?1:-1);
    }
}
