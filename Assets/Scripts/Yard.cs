using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    [SerializeField] Texture2D yardArt,artem,reach;
    Material yardNight;
    readonly List<RectInt> blocks=new List<RectInt>();
    RectInt entrance;
    Vector2Int start;
    double yardTime;
    double entryTime;
    const double EntryWalkDuration=.85;
    // Front edge of the doorway in Yard.png on the 480 x 270 grid.
    const int DoorPost=323;
    Vector2 EntryFeet => Vector2.Lerp(new Vector2((float)hero.x,(float)hero.y),
        new Vector2(DoorPost+18,139),(float)(entryTime/EntryWalkDuration));
    bool picked;

    void OpenYard() {
        village.gameObject.SetActive(true);
        Physics.SyncTransforms();
        blocks.Clear(); entrance=default;
        start=Position(yardSpawn,village.position);
        foreach(var p in village.GetComponentsInChildren<LevelPart>()) {
            if(p.IsProp || p.kind==LevelPart.Kind.Wall) blocks.Add(Footprint(p,village.position));
            if(p.kind==LevelPart.Kind.Entrance) entrance=Footprint(p,village.position);
        }
        ResetCombat();
        yardTime=entryTime=0;
        picked=false;
        faceLeft=true;
        Change(Mode.Pick);
    }
    void YardKey(KeyCode k) {
        if(k==KeyCode.Escape) {
            if(mode==Mode.Yard) Change(Mode.Pause);
            else { Sound(Fx.Back); Change(Mode.Menu); ShowMainPage(0); }
        } else if(mode==Mode.Yard) keys.Add(k);
    }
    Rect YardView(int width,int height) {
        float s=Mathf.Max(height/180f,width/480f);
        // Anchor the camera to the ground during the jump for the sandal.
        float x=mode==Mode.Pick?start.x:Mathf.Round((float)hero.x);
        float y=mode==Mode.Pick?start.y:Mathf.Round((float)hero.y);
        return new Rect(Mathf.Clamp(width*.5f-x*s,width-480*s,0),
                        Mathf.Clamp(height*.5f-(y-13)*s,height-270*s,0),480*s,270*s);
    }

    // At full reach the tip stops just short of the sandal at (174, 54).
    float JumpHeight {
        get {
            float t=Mathf.Clamp(((float)yardTime-.86f)/.32f,-1,1);
            return 27*(1-t*t);
        }
    }
    Vector2 PickFeet => new Vector2(start.x-JumpHeight*.185f,start.y-JumpHeight);

    void PickAtMouse() {
        var feet=PickFeet;
        if(pointerX<feet.x-13 || pointerX>feet.x+12 || pointerY<feet.y-29 || pointerY>start.y+2) return;
        if(!picked) Sound(Fx.Select,.65f);
        picked=true;
        if(JumpHeight==0) SelectArtem();
    }
    void SelectArtem() {
        if(menuSave!=null) ForgetRun();
        hero=new Body(start.x,start.y);
        Change(Mode.Yard);
        nextSave=0;
    }
    bool Free(double x,double y) {
        if(x<20 || x>443 || y<31 || y>193) return false;
        foreach(var b in blocks)
            if(x>b.xMin-5 && x<b.xMax+5 && y>b.yMin-2 && y<b.yMax+3) return false;
        return true;
    }
    void YardTick(double dt) {
        yardTime=(yardTime+dt)%2.4;
        if(mode==Mode.Pick) {
            if(yardTime>=.54 && yardTime-dt<.54) Sound(Fx.Jump,.11f);
            if(yardTime>=1.18 && yardTime-dt<1.18) Sound(Fx.GrassAlt,.68f);
            if(picked && JumpHeight==0) SelectArtem();
            return;
        }
        if(entryTime>0) {
            entryTime+=dt;
            walkTime+=dt;
            if(entryTime<EntryWalkDuration) StepSound(walkTime-dt);
            if(entryTime>=EntryWalkDuration && entryTime-dt<EntryWalkDuration) Sound(Fx.Shut,.36f);
            sidewaysStep=true;
            if(entryTime>=EntryWalkDuration+1) LoadLocation("Bath");
            return;
        }
        double dx=Down(KeyCode.D)-Down(KeyCode.A),dy=Down(KeyCode.S)-Down(KeyCode.W);
        double step=RollStep(dt);
        bool rolling=step>0;
        if(rolling) {
            if(roll==0) Sound(Fx.GrassAlt,.76f,null,.8f);
            dx=Math.Cos(rollAngle);
            dy=Math.Sin(rollAngle);
        } else step=dt*(dx*dy==0?83:59);
        double x=hero.x,y=hero.y;
        if(Free(hero.x+dx*step,hero.y)) hero.x+=dx*step;
        if(Free(hero.x,hero.y+dy*step)) hero.y+=dy*step;
        StepStride(hero.x-x,hero.y-y,rolling);
        if(entrance.Contains(new Vector2Int((int)hero.x,(int)hero.y))) {
            roll=0;
            faceLeft=faceUp=false;
            entryTime=dt;
            Sound(Fx.Door,.56f);
        }
    }

    void DrawYard(int width,int height) {
        Rect view=YardView(width,height);
        float s=view.width/480;
        Graphics.DrawTexture(new Rect(0,0,width,height),Texture2D.blackTexture);
        bool jumping=mode==Mode.Pick;
        var feet=jumping?PickFeet:EntryFeet;
        float lift=jumping?JumpHeight:0;
        if(!yardNight) yardNight=new Material(Resources.Load<Shader>("YardNight"));
        yardNight.SetVector("_ActorCenter",new Vector4(feet.x,feet.y-14,0,0));
        yardNight.SetFloat("_Seconds",Time.unscaledTime);
        yardNight.SetFloat("_DoorOpen",Mathf.SmoothStep(0,1,(float)entryTime/.28f));
        Graphics.DrawTexture(view,yardArt,yardNight,0);
        float x=view.x+Mathf.Round(feet.x)*s,y=view.y+Mathf.Round(feet.y)*s;
        float shadow=Mathf.Round(8-lift*.1f)*2*s;
        Graphics.DrawTexture(new Rect(x-shadow/2,y+(Mathf.Round(lift)-2)*s,shadow,4*s),artem,
            new Rect((9*44+13)/1408f,4/1000f,17/1408f,4/1000f),0,0,0,0);

        // The two original sheets use different pivots for the same standing pose.
        if(jumping && yardTime>=.40 && yardTime<1.32) {
            double t=yardTime;
            int pose=t<.54?1:t<.61?2:t<.72?3:t<1?4:t<1.10?3:t<1.18?2:1;
            if(pose==1) y+=2*s;
            // Use the bent legs from the stride frames below the jacket hem.
            int rows=pose>=3?26:34;
            Graphics.DrawTexture(new Rect(x-26*s,y-30*s,44*s,rows*s),reach,
                new Rect((pose+1)/9f,1-rows/34f,-1/9f,rows/34f),0,0,0,0,yardNight,1);
            if(pose>=3) {
                int stride=t<.94?7:10;
                Graphics.DrawTexture(new Rect(x-8*s,y-4*s,17*s,5*s),artem,
                    new Rect((stride*44+30)/1408f,886/1000f,-17/1408f,5/1000f),0,0,0,0,yardNight,1);
            }
        } else {
            DrawActor(x,y,s);
        }
        if(entryTime>0) {
            // Draw the near wall over both the actor and his shadow.
            Graphics.DrawTexture(new Rect(view.x+DoorPost*s,view.y+90*s,44*s,65*s),yardArt,
                new Rect(DoorPost/480f,115/270f,44/480f,65/270f),0,0,0,0,yardNight,0);
        }
    }
}
