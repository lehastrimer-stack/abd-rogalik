using System;
using System.IO;
using System.Text;
using UnityEngine;

// A deterministic gameplay montage. Only --concert enables capture.
// It uses the real simulation in short, separately staged encounters.
public partial class Abdrogalik {
    bool concert,sampleOnly,trackEvents;
    int reelFrame;
    readonly StringBuilder reelAudio=new();
    double[] eventLock;
    const int MovieRate=30,MovieEnd=900;

    void RecordFx(Fx id,float volume,float pan,float pitch,float gap) {
        if(!trackEvents || volume<.015f) return;
        eventLock??=new double[clips.Length];
        double at=reelFrame/(double)MovieRate;
        if(eventLock[(int)id]>at) return;
        eventLock[(int)id]=at+gap;
        reelAudio.AppendLine(FormattableString.Invariant($"{reelFrame} {id} {volume:0.000} {pan:0.000} {pitch:0.000}"));
    }

    void RecordConcert() {
        string folder=sampleOnly?"Shots":"Concert";
        if(reelFrame>=MovieEnd) {
            var path=Path.Combine(Application.dataPath,"..","..","Previews",folder);
            File.WriteAllText(Path.Combine(path,"sounds.txt"),reelAudio.ToString());
            Debug.Log("PASS: captured concert");
            Application.Quit(0);return;
        }

        void Stage(Weapon gun,int phase,int warmup,double distance=119) {
            trackEvents=false;
            rng=new System.Random(812);
            StartRun();
            DeveloperWarp(bossRoom);
            GrantArsenal();Equip((int)gun);
            TakeCard(0);
            devInvulnerable=true;
            hero.x=center.x-distance;hero.y=center.y;
            TrackRoom(0,true);
            var boss=foes[0];
            boss.hp=phase==1?boss.max:phase==2?boss.max*2/3:450;
            boss.speaker=new SpeakerFight{healthTrail=boss.hp/boss.max};
            Advance(warmup);
            trackEvents=true;
            Sound(Fx.SubBass,.39f,boss);
            weaponNotice=1.5;
        }

        // Cut to the treasure room after the first dog volley.
        bool treasure=reelFrame>=137 && reelFrame<227;
        int f=treasure?-1:reelFrame<137?reelFrame:reelFrame-90;
        if(reelFrame==137) {
            trackEvents=false;
            rng=new System.Random(812);
            StartRun();
            DeveloperWarp(plan.FindIndex(n=>n.type==TreasureId));
            plan[room].chestTier=3;
            foreach(var prop in furniture)
                if(prop.art==chest && InRoom(prop.area,room)) prop.variant=ChestArt(3,false);
            rng=new System.Random(1);
            trackEvents=true;
        }
        if(reelFrame==147) Interact();
        if(reelFrame==209) keys.Add(KeyCode.D);
        if(reelFrame==219) { keys.Clear(); Interact(); }
        if(f==0) Stage(Weapon.Pelmeni,1,206);
        if(f==137) {
            trackEvents=false;
            rng=new System.Random(812);
            StartRun();
            DeveloperWarp(plan.FindIndex(n=>n.type==ShopId));
            coins=22;
            trackEvents=true;
            hero.y=Stand(Stock.Gun).y+14;
        }
        if(f>=137 && f<158) keys.Add(KeyCode.D);
        if(f==178) Interact();
        if(f==203) {
            Change(Mode.Play);
            TakeCard(0);
            choices=new[]{Parry,Sweep,TrainingCard+4};
            level=6;upgradePoints=1;
            PrepareWeaponBonuses(false);PrepareCardText();Change(Mode.Level);
        }
        if(f==277) {
            Press(KeyCode.Alpha3);GrantArsenal();
            OpenBuild();SelectBuildTab(BuildTab.Weapons);
            SelectBuildItem((int)Weapon.Kvass);
        }
        if(f==304) SelectBuildItem((int)Weapon.Boiler);
        if(f==331) SelectBuildItem((int)Weapon.Disco);
        if(f==360) Stage(Weapon.Disco,2,47,105);
        if(f==494) Equip((int)Weapon.Piercer);
        if(f==622) Stage(Weapon.Magnet,3,118,124);
        if(f==749) Equip((int)Weapon.Firework);
        bool aim=mode==Mode.Play && foes.Count>0;
        if(aim) {
            keys.Clear();
            var boss=foes[0];
            mouse.x=boss.x;mouse.y=boss.y-(weapon==Weapon.Disco || weapon==Weapon.Magnet?14:32);
            firing=f<=134 || f>=361 && f<548 || f>=614 && f<740 || f>=749;
            if(f>=51 && f<76 || f>=426 && f<453 || f>=579 && f<597) keys.Add(KeyCode.S);
            if(f>=99 && f<131 || f>=468 && f<493 || f>=539 && f<549) keys.Add(KeyCode.W);
            if(f>=670 && f<681) keys.Add(KeyCode.D);
            if(f>=711 && f<730) keys.Add(KeyCode.A);
            if(f==51 || f==426 || f==670) Roll();
            if(f==21 || f==485 || f==531 || f==686 || f==749) Attack(1);
            if(f==86 || f==382 || f==542 || f==661) Attack(2);
            if(f==564) Equip((int)Weapon.Signal);
            if(f==708) Equip((int)Weapon.Karaoke);
        }
        Advance(120/MovieRate);
        if(mode==Mode.Level && f>=360) DeferLevel();
        if(f==749 || f==0 || f==137 || f==203 || f==277 || f==360 || f==494 || f==622)
            Debug.Log($"CUT {f} {mode} {weapon}");
        if(sampleOnly && f%6!=0) { reelFrame++; return; }
        if(mode==Mode.Play && foes.Count>0) {
            pointerX=mouse.x-CameraX-ExtraX;
            pointerY=mouse.y-CameraY-ExtraY+34;
        }
        devInvulnerable=false;
        CaptureFrame(folder,reelFrame.ToString("D4"));
        pointerX=double.NaN;
        devInvulnerable=true;
        reelFrame++;
    }
}
