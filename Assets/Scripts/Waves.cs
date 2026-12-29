using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    const double WaveWarning=1.35;

    void PrepareWaves() {
        // Use the room seed so encounter rolls don't alter card or layout draws.
        for(int i=1;i<plan.Count;i++) {
            var node=plan[i];
            if(node.type>=ShopId || occupants[i].Count==0 || node.shape%10>=3) continue;
            node.wave=new List<Body>();
            foreach(var e in occupants[i]) {
                if(e.type==Speaker) continue;
                node.wave.Add(new Body(e.x,e.y,e.type){t=1.1+node.wave.Count*.22});
            }
        }
    }

    bool WarnNextWave() {
        var node=plan[room];
        if(node.wave==null) return false;
        // Recheck the original spawn sites after barrels and furniture have moved.
        node.wave.RemoveAll(e=>e.Dist(hero)<70 || Blocked(e.x,e.y,e.r));
        node.wave.Sort((a,b)=>a.Dist(hero).CompareTo(b.Dist(hero)));
        if(node.wave.Count>3) node.wave.RemoveRange(3,node.wave.Count-3);
        if(node.wave.Count==0) { node.wave=null;return false; }
        node.waveTimer=WaveWarning;
        return true;
    }

    void StepWave(double dt) {
        var node=plan[room];
        if(node.waveTimer<=0) return;
        node.waveTimer=Math.Max(0,node.waveTimer-dt);
        if(node.waveTimer>0) return;
        foreach(var e in node.wave) {
            if(Blocked(e.x,e.y,e.r)) continue;
            e.stun=.25;
            foes.Add(e);
        }
        node.wave=null;
        RememberFoes();
        if(foes.Count==0) {
            RewardClear();
            CheckLevel();
        }
    }

    void DrawWaveMarkers(float s) {
        var node=plan[room];
        if(node.waveTimer<=0) return;
        float progress=1-(float)(node.waveTimer/WaveWarning);
        float pulse=.5f+.5f*Mathf.Cos(progress*6*Mathf.PI);
        var red=Color.Lerp(new Color32(224,26,38,255),new Color32(255,111,85,255),pulse);
        foreach(var e in node.wave) {
            int x=(int)Math.Round(e.x)-CameraX,y=(int)Math.Round(e.y)-CameraY+34;
            Glow(e.x,e.y,33,new Color32(246,16,12,0),.7f+.45f*pulse);
            int radius=15-Mathf.RoundToInt(progress*6);
            for(int i=0;i<32;i++) {
                float a=i*Mathf.PI/16;
                int dx=Mathf.RoundToInt(Mathf.Cos(a)*radius);
                int dy=Mathf.RoundToInt(Mathf.Sin(a)*radius*.65f);
                DevFill(new Rect((x+dx-1)*s,(y+dy-1)*s,2*s,2*s),red);
            }
            for(int j=-4;j<=4;j++) {
                DevFill(new Rect((x+j-1)*s,(y+j-1)*s,2*s,2*s),red);
                DevFill(new Rect((x-j-1)*s,(y+j-1)*s,2*s,2*s),red);
            }
        }
    }
}
