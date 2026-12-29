using System;
using UnityEngine;

public partial class Abdrogalik {
    Texture2D speakerArt,bassCarpet,bassAmp,bassCourt;
    static readonly Color32 bassAmber=new(255,157,49,255),bassPink=new(255,62,114,255);
    static readonly Color32 bassTeal=new(61,221,202,255);
    Body brokenSpeaker;
    float brokenAt;
    static bool IsSpeaker(Body b)=>b.type==Speaker && b.hp>0;

    void DrawStage(int index) {
        var o=origins[index];
        if(randomizeRooms) {
            PixelCanvas.DrawTexture(new Rect((o.x+240-336-CameraX)*scale,(o.y+135-336-CameraY+34)*scale,
                672*scale,672*scale),bassCourt);
            return;
        }
        var rug=new RectInt(o.x+58,o.y+38,364,194);
        float s=scale;
        foreach(var floorArea in decking) {
            if(!rug.Overlaps(floorArea)) continue;
            int x=Math.Max(rug.x,floorArea.x),y=Math.Max(rug.y,floorArea.y);
            int w=Math.Min(rug.xMax,floorArea.xMax)-x,h=Math.Min(rug.yMax,floorArea.yMax)-y;
            PixelCanvas.DrawTextureWithTexCoords(new Rect((x-CameraX)*s,(y-CameraY+34)*s,w*s,h*s),
                bassCarpet,new Rect((x-rug.x)/364f,(rug.yMax-y-h)/194f,w/364f,h/194f));
        }
    }

    Vector2Int AmpBase(int index,int sign)=>origins[index]+(randomizeRooms?
        new Vector2Int(240+sign*106,135-127):new Vector2Int(240+sign*52,17));

    void DrawAmps(int index) {
        bool active=index==room && DoorsLocked(index);
        for(int sign=-1;sign<=1;sign+=2) {
            var pos=AmpBase(index,sign);
            int x=pos.x,y=pos.y;
            PixelCanvas.DrawTexture(new Rect((x-21-CameraX)*scale,(y-CameraY+8)*scale,42*scale,26*scale),bassAmp);
            if(!active) continue;
            float beat=1+Mathf.Sin(fireClock*11);
            float sweep=sign*Mathf.Sin(fireClock*1.3f)*.76f;
            LightShaft(x,y-11,randomizeRooms?sweep*.75f-sign*.42f:sweep,randomizeRooms?362:244,.18f,.61f+.24f*beat);
            if(randomizeRooms) {
                LightShaft(x+sign*110,y-77,-sign*.29f-sweep*.5f,448,.11f,.56f);
                Glow(x,y-14,75,bassAmber,.24f);
            }
            Glow(x,y-14,57,bassPink,.22f+.07f*beat);
            for(int i=-2;i<=2;i++) {
                int n=2+Mathf.FloorToInt(2+2*Mathf.Sin(11*fireClock+i*1.3f));
                for(int j=0;j<n;j++)
                    WorldPixel(x+i*3,y-9-3*j,2,j>=4?bassPink:bassAmber);
            }
        }
    }

    void DrawSpeaker(Body e) {
        var fight=e.speaker;
        bool hot=fight?.hot==true;
        bool charge=fight!=null && fight.warned && (e.t>0 || fight.beats>0);
        bool finale=fight?.finale==true;
        Color32 color=finale?bassTeal:hot?bassPink:bassAmber;
        float age=(float)(fight?.age??0);
        float beat=(float)(fight?.pulse??0)/.24f;
        int cell=beat>0?Mathf.RoundToInt((1-beat)*6)+1:(int)(age*(hot?19:14))%8;
        int row=finale?(charge?5:4):(hot?1:0)+(charge?2:0);
        int shake=charge?Mathf.RoundToInt(Mathf.Sin(age*50)):0;
        SpeakerEnergy(e,color,beat);
        Frame(speakerArt,e.x+shake,e.y,cell,row,64,88,84,e);
        Glow(e.x+4,e.y-23,26,color,.09f+beat*.55f);
        Glow(e.x+4,e.y-52,26,color,.09f+beat*.55f);
        Glow(e.x,e.y-5,57,color,.15f+beat*.4f);
        if(beat>0) Ring(e.x,e.y-4,17+41*(1-beat),.54f,28,Color.Lerp(Color.clear,color,beat));
        if(charge && fight.track==Track.Stereo) {
            for(int side=-1;side<=1;side+=2) {
                var src=StereoSource(e,side);
                var channel=side<0?devMint:bassTeal;
                Ring(src.x,src.y,12+3*Math.Sin(8*age),1,19,channel);
                Frame(shotArt,src.x,src.y,2,1,16,16,8);
                Glow(src.x,src.y,36,channel,.72f);
            }
        }
        if(!charge || (fight.track!=Track.Dogs && fight.track!=Track.Rush)) return;
        bool dogs=fight.track==Track.Dogs;
        double dx=Math.Cos(e.angle),dy=Math.Sin(e.angle);
        for(int i=14;i<Math.Min(360,dogs?340:164);i+=7) {
            double x=e.x+dx*i,y=e.y+dy*i-(dogs?16:0);
            if(Blocked(x,y,1,true,true)) break;
            WorldPixel(x,y,2,i%3==0?devGold:bassPink);
        }
    }

    void Ring(double x,double y,double radius,double aspect,int count,Color color) {
        for(int i=0;i<count;i++) {
            double a=2*Math.PI*i/count;
            WorldPixel(x+radius*Math.Cos(a),y+radius*aspect*Math.Sin(a),2,color);
        }
    }

    void DrawSteam() {
        foreach(var v in vents) {
            if(v.t>0) {
                Ring(v.x,v.y,v.r,1,32,bassPink);
                Ring(v.x,v.y,v.r*Math.Min(1,v.t/WarningTime),1,18,devGold);
                Glow(v.x,v.y,37,bassPink,.34f);
            } else {
                float t=-(float)v.t/.52f;
                Ring(v.x,v.y,v.r,1,32,bassAmber);
                Frame(lemon,v.x,v.y,Mathf.Min(7,(int)(t*8)),8,48,48,24);
                Glow(v.x,v.y,47,bassAmber,1-t);
            }
        }
    }

    void DrawBassShot(Bullet shot) {
        bool dog=shot.dog!=null;
        int frame=shot.hot?2:0;
        if(dog) {
            char part=Hound.points[shot.bead].part;
            frame=part switch { 'C'=>6, 'N'=>7, 'E'=>8, 'O'=>5, 'L'=>3, _=>frame+1 };
        }
        // While the pack forms, each bead expands from the woofer. No collision yet.
        if(dog && shot.anim<Hound.FormTime) {
            float u=(float)shot.anim/(float)Hound.FormTime;
            if(u<.11f) return;
            WorldPixel(shot.x,shot.y,1+Mathf.CeilToInt(u*5),shot.hot?bassPink:bassAmber);
            return;
        }
        Frame(shotArt,shot.x,shot.y,frame,1,16,16,8);
        if(frame==5) WorldPixel(shot.x,shot.y,3,devInk);
        Glow(shot.x,shot.y,dog?9:15,shot.hot?bassPink:new Color32(255,40,44,255),dog?.20f:.48f);
    }

    void SpeakerDown(Body e) {
        brokenSpeaker=e;
        Shake(6.7,.58);
        brokenAt=fireClock;
        shots.RemoveAll(b=>b.type==Speaker);
        vents.Clear();
        Sound(Fx.BassDown,.64f,e);
        Sound(Fx.SubBass,.65f,e,.72f);
        ShowStrike(StrikeRow.Shock,e.x,e.y-14,80);
        Scatter(e.x,e.y,Scrap.Metal,23,67);
        Scatter(e.x,e.y,Scrap.Char,11,45);
    }
    void DrawShortCircuit() {
        if(brokenSpeaker==null) return;
        float t=fireClock-brokenAt;
        if(t>=1.15f) return;
        var e=brokenSpeaker;
        if(t<.32f && (int)(t*25)%3!=0)
            Frame(speakerArt,e.x+Mathf.RoundToInt(3*Mathf.Cos(65*t)),e.y,2,3,64,88,84);
        for(int i=0;i<3;i++) {
            float phase=(t-.13f*i)/.52f;
            if(phase<0 || phase>=1) continue;
            float x=(float)e.x+8*(i-1),y=(float)e.y-52+21*i;
            Frame(lemon,x,y,Mathf.FloorToInt(phase*8),8,48,48,24);
            Glow(x,y,74,bassAmber,1-phase);
        }
    }

    void DrawSpeakerHud(float s) {
        var e=foes.Find(IsSpeaker);
        int mid=HudWidth/2, bottom=HudHeight-8;
        if(e==null) {
            if(brokenSpeaker!=null && fireClock-brokenAt<2.1f)
                HudText(mid-100,13,200,"БАСИЛИЙ   ·   ЗВУК ВЫКЛЮЧЕН",devGold,s);
            return;
        }
        var fight=e.speaker;
        bool hot=fight?.hot==true;
        bool finale=fight?.finale==true;
        Color32 tint=finale?bassTeal:hot?bassPink:bassAmber;
        void Bar(int x,int y,int w,int h,Color c)=>DevFill(new Rect((mid+x)*s,y*s,w*s,h*s),c);
        var rim=new Color32(17,20,19,245);
        Bar(-105,bottom-12,210,12,rim);Bar(-107,bottom-10,214,8,rim);
        Bar(-103,bottom-10,206,8,new Color32(81,45,34,255));
        int hp=(int)Math.Ceiling(204*VisibleBar(e));
        int trail=fight?.refill>0?hp:(int)Math.Ceiling(204*(fight?.healthTrail??1));
        Bar(-102,bottom-9,trail,6,new Color32(255,221,190,255));
        Bar(-102,bottom-9,hp,6,tint);
        Bar(-102,bottom-9,hp,1,hot?new Color32(255,176,132,255):devGold);
        if(hp>1) Bar(hp-104,bottom-9,2,6,Color.white);
        for(int i=0;i<6;i++) {
            int h=Mathf.RoundToInt(2+4*Mathf.Abs(Mathf.Cos(12*fireClock-i)));
            Bar(-110-i*3,bottom-6-h,2,h*2,tint);
            Bar(108+i*3,bottom-6-h,2,h*2,tint);
        }
        HudText(mid-99,bottom-26,198,$"БАСИЛИЙ   ·   ФАЗА {fight?.phase??1}",Color.white,s);
        if(fight==null) return;
        bool dogs=shots.Exists(p=>p.dog!=null && p.anim<1.10);
        string title=fight.phaseFlash>0?(finale?"НА БИС":"ГРОМКОСТЬ 110%"):fight.warned?trackTitles[(int)fight.track]:
            dogs?trackTitles[0]:fight.age<1?"БАСИЛИЙ":null;
        if(title==null) return;
        int w=title.Length*10+24;
        Bar(-w/2,6,w,23,rim);
        Bar(-w/2+4,6,w-8,1,tint);
        Bar(-w/2+4,28,w-8,1,tint);
        Bar(-w/2-2,11,3,13,tint);Bar(w/2-1,11,3,13,tint);
        PixelText(new Rect((mid-w/2+4)*s,6*s,(w-8)*s,23*s),title,12*s,Color.white);
    }
}
