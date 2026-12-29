using System;
using UnityEngine;

public partial class Abdrogalik {
    const float TravelCut=.65f, TravelDuration=1.55f;
    int teleportTarget=-1;
    float travelTime;
    Vector2Int landing;
    bool Teleporting=>teleportTarget>=0;
    bool HeroInTransit=>Teleporting && travelTime>=.24f && travelTime<1.32f;
    bool Cleared(int i)=>plan[i].visited && occupants[i].Count==0 && plan[i].waveTimer<=0;
    bool ActivePad(int i)=>Cleared(i) && plan[i].charge>=1 && plan[i].pad!=default;
    bool CanTravel=>mode==Mode.Play && !Teleporting && fallRemaining<=0 &&
                    roll<=0 && ActivePad(room) && hero.hp>0;

    void ChargeWaystones(float dt) {
        for(int i=0;i<plan.Count;i++) {
            var node=plan[i];
            if(!Cleared(i) || node.charge>=1) continue;
            node.charge=Mathf.Min(1,node.charge+dt/.6f);
            if(node.charge>=1) {
                if(i==room && node.pad!=default) SoundAt(Fx.Pad,.34f,node.pad.x,node.pad.y);
                lastMap=default;
            }
        }
    }

    Material padMaterial;
    void DrawWaystone(int i,float s) {
        var pad=plan[i].pad;
        if(pad==default) return;
        int x=pad.x-CameraX,y=pad.y-CameraY+34;
        if(x< -45 || x>ViewWidth+45 || y< -45 || y>ViewHeight+45) return;
        if(!padMaterial) padMaterial=new Material(Resources.Load<Shader>("Waystone"));
        float charge=plan[i].charge;
        padMaterial.SetFloat("_Charge",charge);
        Graphics.DrawTexture(new Rect((x-20)*s,(y-13)*s,40*s,26*s),waystone,padMaterial);
        float flash=Mathf.Sin(Mathf.PI*charge);
        Glow(pad.x,pad.y,33+flash*26,new Color32(28,146,69,0),flash+charge*(.32f+.07f*Mathf.Sin(4*fireClock)));
    }

    // Reserve a permanent site before combat, even for an unlit waystone.
    bool TryLanding(int i,out Vector2Int pad) {
        var area=interiors[i];
        bool Free(Vector2Int p) {
            if(!area.Contains(p) || Blocked(p.x,p.y,17) || Blocked(p.x,p.y,6)) return false;
            var plate=new RectInt(p.x-20,p.y-13,40,26);
            foreach(var prop in furniture) if(plate.Overlaps(prop.area)) return false;
            if(Shaped(i)) {
                var feet=p+new Vector2Int(0,15);
                foreach(var a in decking) if(a.Contains(feet)) return true;
                return false;
            }
            return true;
        }
        pad=plan[i].pad;
        if(pad!=default) return Free(pad);
        var center=origins[i]+new Vector2Int(240,135);
        int best=int.MaxValue;
        for(int y=area.y+16;y<area.yMax-15;y+=8) for(int x=area.x+16;x<area.xMax-15;x+=8) {
            var p=new Vector2Int(x,y);
            int d=(p-center).sqrMagnitude;
            if(d>=best || !Free(p)) continue;
            best=d;pad=p;
        }
        if(best==int.MaxValue) return false;
        plan[i].pad=pad;
        return true;
    }

    bool TryTeleport(int target) {
        if(!keys.Contains(KeyCode.Tab) || !CanTravel || target<0 || target>=plan.Count ||
           target==room || !ActivePad(target) || !TryLanding(target,out landing)) return false;
        teleportTarget=target;
        Sound(Fx.Warp,.44f);
        travelTime=0;
        firing=false; walkTime=0;
        actionArt=null;
        keys.Clear();
        return true;
    }

    void StepTeleport(float dt) {
        float before=travelTime;
        travelTime+=dt;
        if(before<TravelCut && travelTime>=TravelCut) {
            Sound(Fx.Rush,.32f);
            hero.x=landing.x; hero.y=landing.y;
            TrackRoom(0,true);
            revealTime=RevealDuration;
            ClearProjectiles();
            pendingHits.Clear();
            strikeEffects.Clear();
            StepDoors(1);
        }
        if(before<1.32f && travelTime>=1.32f) Sound(Fx.Arrive,.47f);
        if(travelTime>=TravelDuration) teleportTarget=-1;
    }
}
