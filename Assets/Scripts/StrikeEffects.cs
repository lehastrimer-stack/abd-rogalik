using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    // ArtemStrikes.png: two windup cells followed by six impact cells per row.
    [SerializeField] Texture2D artemStrikes;
    enum StrikeRow { Jab, Punch, Swing, Spin, Update, Shock, Spark }
    static readonly int[] spriteRadii={63,44,78,78,57,90,16};
    const int StrikeCell=208;
    [System.Serializable]
    struct StrikeFx {
        public StrikeRow row;
        public double x,y,radius,angle;
        public float born;
    }
    readonly List<StrikeFx> strikeEffects=new List<StrikeFx>();

    static StrikeRow StrikeSprite(HitKind kind,double arc) {
        switch(kind) {
            case HitKind.Jab: return StrikeRow.Jab;
            case HitKind.Punch: return StrikeRow.Punch;
            case HitKind.Swing: return arc==Math.PI?StrikeRow.Spin:StrikeRow.Swing;
            case HitKind.Update: case HitKind.Echo: return StrikeRow.Update;
            default: return StrikeRow.Shock;
        }
    }

    void ShowStrike(StrikeRow row,double x,double y,double radius,double angle=0) {
        strikeEffects.Add(new StrikeFx{row=row,x=x,y=y,radius=radius,angle=angle,born=fireClock});
    }
    int StrikeFrame(StrikeFx fx) {
        float duration=fx.row==StrikeRow.Spark?.15f:
            fx.row==StrikeRow.Jab || fx.row==StrikeRow.Punch?.16f:.24f;
        return 2+(int)((fireClock-fx.born)*6/duration);
    }
    void StepStrikes() {
        for(int i=strikeEffects.Count-1;i>=0;i--)
            if(StrikeFrame(strikeEffects[i])>=8) strikeEffects.RemoveAt(i);
    }

    void DrawStrikes(bool sparks) {
        if(Teleporting || mode==Mode.Dead || mode==Mode.Win) return;
        if(!sparks) foreach(var hit in pendingHits) {
            var (radius,arc)=HitArea(hit);
            Body origin=hit.IsTargeted?hit:hero;
            DrawStrike(StrikeSprite(hit.kind,arc),hit.t>hit.windup*.5?0:1,
                origin.x,origin.y,radius,hit.angle);
        }
        foreach(var fx in strikeEffects)
            if((fx.row==StrikeRow.Spark)==sparks)
                DrawStrike(fx.row,StrikeFrame(fx),fx.x,fx.y,fx.radius,fx.angle);
    }
    void DrawStrike(StrikeRow row,int frame,double x,double y,double radius,double angle) {
        float s=scale;
        var center=new Vector2((float)Math.Round(x-CameraX)*s,(float)Math.Round(y-CameraY+34)*s);
        float r=(float)radius*s;
        int src=spriteRadii[(int)row],half=StrikeCell/2;
        float w=artemStrikes.width,h=artemStrikes.height;
        var uv=new Rect((frame*StrikeCell+half-src)/w,1-((int)row*StrikeCell+half+src)/h,2*src/w,2*src/h);
        var saved=PixelCanvas.matrix;
        if(angle!=0) PixelCanvas.RotateAroundPivot((float)angle*Mathf.Rad2Deg,center);
        PixelCanvas.DrawTextureWithTexCoords(new Rect(center.x-r,center.y-r,r*2,r*2),artemStrikes,uv,true);
        PixelCanvas.matrix=saved;
    }
}
