using System;
using UnityEngine;

public partial class Abdrogalik {
    enum Fx {
        Focus, Accept, Back, Reject, Select, Map, Cards, Pick, Pair, Shop, Buy, Coin, Chest, Clear,
        Victory, Defeat, Grass, Boards, Jump, Roll, Fall, Land, Tuck, Jab, Punch, Sweep, Cane, Fist,
        Heavy, Hurt, Shield, Parry, Phone, Update, Heal, Pasta, Fumes, Shock, Latch, Door,
        BoardsAlt, GrassAlt, Skitter, Rattle, Level, Rush, Clink, Splash, Tap, Slide, Shut, Pad,
        Warp, Arrive, Table, Barrel, Bump, Splinters, Glass, Bag, Rip, Shot, Spin, Crumb, Sprout,
        Pin, Throw, Boom, Tin, Fuse, Lemon, Wind, Fire, Water, Pulse,
        Bark, SubBass, BassDown, Cork, Dumpling, Flipflop, Slap, Bubbles, Spark, Reload, Ping,
        Ticket, Seeds, Scanner, Frost, Kettle, Airmail, Receipt, Clock, Rail, Magnet, Satellite, Salute,
        MenuFocus, MenuOk, MenuBack, MenuBlock, Meadow, Sparrows, Doorbell
    }
    const string SoundKey="Menu.Sound";
    bool soundOn;
    AudioClip[] clips;
    float[] nextSound;
    readonly AudioSource[] voices=new AudioSource[16];
    readonly System.Random soundRandom=new System.Random();
    AudioSource windBed,fireBed,waterBed,pulseBed,meadowBed,birdBed,doorbell;

    AudioSource NewVoice() {
        var source=gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false;
        source.spatialBlend=0;
        return source;
    }

    AudioSource Bed(Fx id) {
        var source=NewVoice();
        source.clip=clips[(int)id];
        source.loop=true;
        source.volume=0;
        return source;
    }

    void InitSound() {
        // Both scenes draw directly to the screen, without a camera.
        gameObject.AddComponent<AudioListener>();
        soundOn=PlayerPrefs.GetInt(SoundKey,1)!=0;
        var ids=(Fx[])Enum.GetValues(typeof(Fx));
        clips=new AudioClip[ids.Length];
        nextSound=new float[ids.Length];
        foreach(var id in ids) {
            var clip=Resources.Load<AudioClip>("Sfx/"+id.ToString().ToLowerInvariant());
            if(!clip) Debug.LogError("Missing sound "+id);
            clips[(int)id]=clip;
        }
        for(int i=0;i<voices.Length;i++) voices[i]=NewVoice();
        windBed=Bed(Fx.Wind);
        meadowBed=Bed(Fx.Meadow);
        birdBed=Bed(Fx.Sparrows);
        fireBed=Bed(Fx.Fire);
        waterBed=Bed(Fx.Water);
        pulseBed=Bed(Fx.Pulse);
        doorbell=NewVoice();
        doorbell.clip=clips[(int)Fx.Doorbell];
        doorbell.volume=.55f;
    }

    void RingDoorbell() {
        // Keep the full recording at its original pitch, isolated from the
        // short voice pool used for footsteps, projectiles and impacts.
        if(concert) RecordFx(Fx.Doorbell,doorbell.volume,0,1,0);
        else if(soundOn) doorbell.Play();
    }

    void ToggleSound() {
        soundOn=!soundOn;
        PlayerPrefs.SetInt(SoundKey,soundOn?1:0);
        PlayerPrefs.Save();
        if(!soundOn) {
            foreach(var voice in voices) voice.Stop();
            doorbell.Stop();
        }
        else Sound(Fx.Accept);
    }

    void Sound(Fx id,float gain=.5f,Body at=null,float pitch=1,float gap=.055f) {
        if(mode==Mode.Menu) {
            if(id==Fx.Reject) gain*=.63f;
            id=id switch { Fx.Focus=>Fx.MenuFocus, Fx.Accept=>Fx.MenuOk,
                Fx.Back=>Fx.MenuBack, Fx.Reject=>Fx.MenuBlock, _=>id };
        }
        if(at==null || at==hero) PlaySound(id,gain,0,pitch,gap);
        else SoundAt(id,gain,at.x,at.y,pitch,gap);
    }

    void SoundAt(Fx id,float gain,double x,double y,float pitch=1,float gap=.07f) {
        if(hero==null) return;
        double dx=x-hero.x,dy=y-hero.y;
        float range=(float)Math.Sqrt(dx*dx+dy*dy);
        float attenuation=1-Mathf.InverseLerp(30,345,range);
        PlaySound(id,gain*attenuation,Mathf.Clamp((float)dx/250,-.78f,.78f),pitch,gap);
    }

    void PlaySound(Fx id,float gain,float pan,float pitch,float gap) {
        if(concert) { RecordFx(id,gain,pan,pitch,gap);return; }
        int i=(int)id;
        if(!soundOn || gain<.015f || !clips[i] || Time.unscaledTime<nextSound[i]) return;
        // The simulation may resolve an entire volley across several substeps in one frame.
        nextSound[i]=Time.unscaledTime+gap;
        AudioSource voice=null;
        foreach(var v in voices) {
            if(!v.isPlaying) { voice=v; break; }
            if(voice==null || v.volume<voice.volume) voice=v;
        }
        if(voice.isPlaying && voice.volume>=gain) return;
        voice.Stop();
        voice.clip=clips[i];
        voice.volume=gain;
        voice.panStereo=pan;
        voice.pitch=pitch*(.96f+.08f*(float)soundRandom.NextDouble());
        voice.Play();
    }

    void FadeBed(AudioSource bed,float target) {
        bed.volume=soundOn?Mathf.MoveTowards(bed.volume,target,.45f*Time.unscaledDeltaTime):0;
        if(bed.volume==0) {
            if(bed.isPlaying) bed.Stop();
        } else if(!bed.isPlaying && bed.clip) bed.Play();
    }

    void LateUpdate() {
        bool live=!loading && !devOpen && !keys.Contains(KeyCode.Tab);
        bool outside=village && mode!=Mode.Menu;
        float titleMix=live && mode==Mode.Menu?1-FadeAlpha:0;
        FadeBed(meadowBed,titleMix*.18f);
        FadeBed(birdBed,titleMix*.085f);
        float fire=0,water=0;
        bool playing=live && mode==Mode.Play && !Teleporting && fadeRemaining<=0;
        if(playing && soundOn) {
            if(InIndustrial) {
                fire=room==bossRoom?.65f:.33f;
                water=room==bossRoom?.87f:.2f;
            }
            foreach(var p in furniture) {
                if(p.art!=stove && p.art!=tub) continue;
                var c=p.area.center;
                double x=c.x-hero.x,y=c.y-hero.y;
                float near=1-Mathf.InverseLerp(24,184,(float)Math.Sqrt(x*x+y*y));
                if(p.art==stove) fire=Mathf.Max(fire,near);
                else water=Mathf.Max(water,near);
            }
        }
        FadeBed(windBed,live && outside && mode!=Mode.Pause?.28f*(1-FadeAlpha):playing && InIndustrial?.08f:0);
        FadeBed(fireBed,fire*.105f);
        FadeBed(waterBed,water*.095f);
        FadeBed(pulseBed,playing && LowHealth && foes.Count>0?.19f:0);
    }

    void StepSound(double before) {
        int step=(int)(walkTime*11/3);
        if(step==(int)(before*11/3) || walkTime<=0) return;
        bool alt=(step&1)!=0;
        if(village) Sound(alt?Fx.Grass:Fx.GrassAlt,.57f);
        else if(InIndustrial) Sound(alt?Fx.Clink:Fx.Tap,.16f,null,alt?.79f:.92f);
        else {
            Sound(alt?Fx.Boards:Fx.BoardsAlt,alt?.24f:.31f);
            if(!alt && !actionArt) Sound(Fx.Tap,.16f,null,1.14f);
        }
    }
}
