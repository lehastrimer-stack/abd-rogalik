using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    const int SpeakerHealth=1650;
    enum Track { Dogs, Bass, Steam, Spiral, Rush, Stereo }
    static readonly string[] trackTitles={
        "КТО ВЫПУСТИЛ СОБАК", "БАСОВЫЙ УДАР", "ПОДДАЙ ПАРУ", "ВЕРТУШКА", "НА ВСЮ КАТУШКУ", "СТЕРЕО"
    };
    [System.Serializable]
    sealed class SpeakerFight {
        public Track track;
        public int phase=1;
        public bool hot=>phase>=2;
        public bool finale=>phase==3;
        public bool warned;
        public int beats;
        public double age, next, dash, pulse, phaseFlash, refill, healthTrail=1;
    }
    const double WarningTime=.96;
    static double SpeakerAim(Body e,Body target) => Math.Atan2(target.y-e.y+16,target.x-e.x);

    // Every non-empty cell is a real, individually parryable projectile. The shared path
    // only supplies the pose, so holes punched through a dog stay open for its whole flight.
    [System.Serializable]
    sealed class Hound {
        public const double FormTime=.30;
        static readonly string[] silhouette={
            "........###...",
            ".......EE###..",
            ".T.....EE#O##N",
            "T.T.....#####.",
            "...#####CC.L..",
            "..######CC....",
            "..#######.....",
            "..a.b..a.b....",
            "..a.b..a.b...."
        };
        public static readonly (int x,int y,char part)[] points=MakePoints();
        static (int,int,char)[] MakePoints() {
            var list=new List<(int,int,char)>();
            for(int y=0;y<silhouette.Length;y++)
            for(int x=0;x<silhouette[y].Length;x++) {
                char part=silhouette[y][x];
                if(part!='.') list.Add((x-6,y-4,part));
            }
            return list.ToArray();
        }
        readonly double startX,startY,dx,dy,face;

        public Hound(Body origin,double aim,bool hot) {
            startX=origin.x; startY=origin.y-16;
            dx=Math.Cos(aim)*(hot?129:112); dy=Math.Sin(aim)*(hot?129:112);
            face=dx<0?-1:1;
        }
        public void Place(Bullet b) {
            var (col,row,part)=points[b.bead];
            double stride=Math.Sin(b.anim*18);
            double scale=6.9*Math.Min(1,b.anim/FormTime);
            double advance=Math.Max(0,b.anim-FormTime*.5);
            double x=col,y=row-.27*Math.Abs(stride);
            if(part=='a' || part=='b') {
                double gait=part=='a'?stride:-stride;
                x+=gait*(row==4?.56:.25);
                y-=Math.Max(0,gait)*.26;
            }
            if(part=='T') y+=stride*(col==-6?.47:.21);
            if(part=='E') x-=.14*(1+stride);
            if(part=='L') y+=.3*stride;
            b.x=startX+advance*dx+face*x*scale;
            b.y=startY+advance*dy+y*scale;
        }
    }

    void ReleaseHound(Body e) {
        var dog=new Hound(e,e.angle,e.speaker.hot);
        for(int i=0;i<Hound.points.Length;i++) {
            var p=new Bullet(e,e.angle,0){dog=dog,bead=i,t=4.5};
            dog.Place(p);
            shots.Add(p);
        }
        Sound(Fx.Bark,.59f,e,e.speaker.hot?1.13f:.96f,.45f);
    }

    void SpeakerTick(Body e,double dt) {
        var fight=e.speaker??=new SpeakerFight();
        fight.age+=dt;
        fight.pulse=Math.Max(0,fight.pulse-dt);
        fight.phaseFlash=Math.Max(0,fight.phaseFlash-dt);
        int phase=e.hp<=e.max/3?3:e.hp<=e.max*2/3?2:1;
        if(phase>fight.phase) SpeakerChange(e,phase);
        if(fight.refill>0) {
            fight.refill=Math.Max(0,fight.refill-dt);
            if(fight.refill<=0) Sound(Fx.SubBass,.51f,e,1.21f);
            return;
        }
        fight.healthTrail=Math.Max(BarFraction(e),fight.healthTrail-.76*dt);
        double d=e.Dist(hero);
        if(d<e.r+hero.r) Hurt();
        if(fight.dash>0) {
            double x=e.x,y=e.y;
            MoveBody(e,e.angle,dt*(fight.finale?346:305));
            fight.dash-=dt;
            if((x==e.x && y==e.y) || fight.dash<=0) {
                fight.dash=0;
                int count=fight.finale?18:fight.hot?15:10;
                Volley(e,e.angle,count,2*Math.PI/count,96);
                SpeakerPulse(e);
                NextTrack(e);
            }
            return;
        }
        if(fight.beats>0) {
            fight.next-=dt;
            if(fight.next<=0) PlayBeat(e);
            return;
        }
        if(e.t>WarningTime && d>99)
            MoveBody(e,Chase(e,hero),dt*(InArena && d>218?115:fight.finale?64:fight.hot?50:34));
        // Never suspend the attack clock behind a stove. Even a partially blocked volley
        // puts pressure on the player, and the next steam pattern can reach behind cover.
        e.t-=dt;
        if(e.t>WarningTime) return;
        if(!fight.warned) {
            fight.warned=true;
            e.angle=SpeakerAim(e,hero);
            if(fight.track==Track.Rush) e.angle=e.Aim(hero);
            if(fight.track==Track.Steam) {
                int n=fight.hot?2:1;
                for(int i=-n;i<=n;i++) {
                    var v=new Vent(hero.x-Math.Sin(e.angle)*i*53,hero.y+Math.Cos(e.angle)*i*53,
                        WarningTime+.12*Math.Abs(i),25);
                    if(!Blocked(v.x,v.y,1)) vents.Add(v);
                }
            }
            Sound(Fx.SubBass,.34f,e,1.45f);
        }
        if(e.t>0) return;
        fight.beats=fight.track switch {
            Track.Dogs or Track.Bass => fight.phase+1,
            Track.Spiral => 6+fight.phase*4,
            Track.Stereo => 6,
            _ => 1
        };
        PlayBeat(e);
    }

    void SpeakerPulse(Body e) {
        e.speaker.pulse=.24;
        Shake(e.speaker.track==Track.Rush?4.3:e.speaker.hot?2.45:1.75,.16);
        Sound(Fx.SubBass,.62f,e,e.speaker.hot?1.08f:.92f);
    }

    // Both side channels are telegraphed in advance. Clamp them to free floor
    // so the walls and the stoves can still shield the player in the final phase.
    Body StereoSource(Body e,int side) {
        var source=OffsetPoint(e,e.angle+side*Math.PI*.5,58);
        source.type=Speaker;
        source.speaker=e.speaker;
        return source;
    }

    void PlayBeat(Body e) {
        var fight=e.speaker;
        fight.beats--;
        switch(fight.track) {
            case Track.Dogs:
                SpeakerPulse(e);
                ReleaseHound(e);
                // Fix the next lane now. It cannot turn after the warning.
                e.angle=SpeakerAim(e,hero);
                fight.next=fight.finale?.66:fight.hot?.69:.82;
                break;
            case Track.Bass:
                SpeakerPulse(e);
                int n=fight.finale?20:fight.hot?18:14;
                Volley(e,e.angle+fight.beats*Math.PI/n,n,2*Math.PI/n,fight.finale?113:102);
                fight.next=.39;
                break;
            case Track.Steam:
                SpeakerPulse(e);
                Sound(Fx.Fumes,.57f,e,.85f);
                break;
            case Track.Spiral:
                if(fight.beats%4==0) SpeakerPulse(e);
                Volley(e,e.angle+fight.beats*.32,3,2*Math.PI/3,102);
                fight.next=.10;
                break;
            case Track.Rush:
                fight.dash=.51;
                Sound(Fx.Rush,.52f,e);
                return;
            case Track.Stereo:
                // Sweeping five-shot chords converge, then cross and open up again.
                if(fight.beats%2==1) SpeakerPulse(e);
                for(int side=-1;side<=1;side+=2)
                    Volley(StereoSource(e,side),e.angle-side*(.76-fight.beats*.23),5,.31,113);
                fight.next=.24;
                break;
        }
        if(fight.beats==0) NextTrack(e);
    }
    void NextTrack(Body e) {
        var fight=e.speaker;
        if(fight.track==Track.Stereo || fight.track==Track.Rush && !fight.finale) fight.track=Track.Dogs;
        else fight.track++;
        fight.warned=false;
        e.t=fight.finale?1.68:fight.hot?1.87:2.22;
    }
}
