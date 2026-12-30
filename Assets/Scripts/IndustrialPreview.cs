using System;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    static bool industrialLaunched;
    bool industrialReel;
    bool IndustrialLaunch() {
        var args=Environment.GetCommandLineArgs();
        bool test=args.Contains("--test-industrial"),preview=args.Contains("--preview-industrial");
        bool reel=args.Contains("--preview-industrial-reel");
        if(!test && !preview && !reel && !args.Contains("--industrial")) return false;
        if(test || preview || reel) sandboxRun=true;
        if(village && !industrialLaunched) {
            industrialLaunched=true;
            if(menuSave!=null) {
                if(menuSave.industrial) ContinueRun();
                return true;
            }
            devDestination=IndustrialId;
            LoadLocation("Bath");
        } else if(!village && (preview || test || reel)) {
            try {
                if(!InIndustrial || room!=entryRoom || floorNumber!=3) throw new Exception("Industrial boot");
                if(test) TestIndustrial();
                else {
                    soundOn=false;showcase=true;
                    rng=new System.Random(814);
                    StartRun(Location.Industrial);
                    fadeRemaining=0;
                    pointerX=double.NaN;
                    if(reel) { industrialReel=concert=trackEvents=true;return true; }
                    CaptureIndustrial();
                }
                Application.Quit(0);
            } catch(Exception error) { Debug.LogException(error);Application.Quit(1); }
        }
        return true;
    }

    void CaptureIndustrial() {
        void Snap(string name)=>CaptureFrame("Industrial",name);
        devInvulnerable=true;
        for(int i=0;i<plan.Count;i++) {
            if(i==bossRoom || plan[i].hidden) continue;
            DeveloperWarp(i);
            mouse.x=hero.x+92;mouse.y=hero.y-32;
            Advance(86);
            Snap(flat.rooms[i].key);
        }
        keys.Add(KeyCode.Tab);Snap("Map");keys.Clear();
        DeveloperWarp(bossRoom);
        hero.x=center.x-123;hero.y=center.y+34;
        mouse.x=center.x+18;mouse.y=center.y-36;
        TrackRoom(0,true);
        Body boss=foes.Single();
        void Until(OilMove move,double progress,string file) {
            for(int i=0;i<1800;i++) {
                if(boss.oil.move==move && boss.oil.Progress>=progress) {Snap(file);return;}
                Advance(1);
            }
            throw new Exception("No oil pose "+file);
        }
        Until(OilMove.Gather,.41,"Rising");
        Until(OilMove.Drift,.32,"Mazut");
        Until(OilMove.Columns,.39,"Warning");
        keys.Add(KeyCode.A);
        Until(OilMove.Columns,.61,"Columns");
        keys.Clear();
        Until(OilMove.Melt,.28,"Melting");
        Until(OilMove.Flow,.72,"Trail");
        Until(OilMove.Exposed,.23,"Exposed");
        Until(OilMove.Slam,.63,"Fists");
        Strike(boss,10000,0);
        Advance(9);Snap("Collapse");
        Advance(120);
        DeveloperWarp(transitionRoom);
        hero.x=exitDoor.center.x-10;hero.y=exitDoor.center.y;
        TrackRoom(0,true);Interact();Advance(92);Snap("Victory");
        Change(Mode.Pause);
        seenMask=-1;OpenBook();bookIndex=OilBoss;
        Snap("Bestiary");
        Debug.Log("PASS: industrial rooms, boss poses, map, bestiary and victory captured");
    }

    // Frame-stepped gameplay capture. No test hooks are active in a normal run.
    static readonly string[] reelRooms={"Gate","Rack","Pumps","Foundry","Press","Tanks"};
    const int PlantRoomFrames=5*MovieRate/2;
    int oilCorner,winFrames;
    void PrepareOilDuel() {
        StartRun(Location.Industrial);
        var court=interiors[bossRoom];
        int west=plan[bossRoom].links.First(n=>interiors[n].xMax<court.x);
        DeveloperWarp(west);DeveloperClearRoom();
        hero.y=court.center.y;
        hero.x=interiors[west].xMax-48;
        TrackRoom(0,true);
        ObtainWeapon((int)Weapon.Kvass);
        if(devInvulnerable || hero.hp!=StartingHearts || level!=1 || !Armed) throw new Exception("Invalid duel setup");
        oilCorner=winFrames=0;
    }

    // Both the footage and the integration test use normal movement and attacks
    // from the west entrance to the freight lift. One step per movie frame.
    void OilDuelFrame() {
        keys.Clear();
        firing=false;
        mouse.x=hero.x+78;mouse.y=hero.y-9;
        if(mode==Mode.Win) winFrames++;
        else if(occupants[bossRoom].Count==0) {
            double dy=hero.y-exitDoor.center.y;
            if(NearExit) Interact();
            else if(Math.Abs(dy)>2) keys.Add(dy<0?KeyCode.S:KeyCode.W);
            else keys.Add(KeyCode.D);
        } else if(room!=bossRoom) keys.Add(KeyCode.D);
        else {
            var boss=foes[0];
            double x=hero.x-center.x,y=hero.y-center.y;
            if(oilCorner==0 && x>=-148 || oilCorner==1 && y<=-80 || oilCorner==2 && x>=148 ||
                oilCorner==3 && y>=80 || oilCorner==4 && x<=-148) oilCorner=oilCorner%4+1;
            keys.Add(oilCorner switch {1=>KeyCode.W,3=>KeyCode.S,4=>KeyCode.A,_=>KeyCode.D});
            mouse.x=boss.x;mouse.y=boss.y-TargetHeight(boss)*.42;
            var oil=boss.oil;
            bool nearColumn=oil.jets.Any(j=>j.left>-.2 && j.left<.15 &&
                (j.x-hero.x)*(j.x-hero.x)+(j.y-hero.y)*(j.y-hero.y)<28*28);
            if(nearColumn || shots.Any(b=>b.Dist(hero)<26) || poisonPools.Any(p=>p.Dist(hero)<21) ||
                oil.move==OilMove.Slam && oil.left<.16 && hero.Dist(boss)<75) Roll();
            firing=oil.move!=OilMove.Gather;
            if(oil.move==OilMove.Exposed || hero.Dist(boss)<114 && firing) Attack(1);
        }
        Advance(120/MovieRate);
        if(mode==Mode.Level) DeferLevel();
        if(mode!=Mode.Play && mode!=Mode.Win)
            throw new Exception($"Oil duel stopped in {mode} at {fireClock:F1}s, boss HP {occupants[bossRoom].FirstOrDefault()?.hp:F0}");
    }

    void RecordIndustrial() {
        int part=reelFrame/PlantRoomFrames,frame=reelFrame%PlantRoomFrames;
        if(part>=reelRooms.Length) {
            if(reelFrame==PlantRoomFrames*reelRooms.Length) PrepareOilDuel();
            if(reelFrame>MovieRate*180) throw new Exception("Oil duel timed out");
            if(winFrames>=MovieRate*2) {
                var dir=System.IO.Path.Combine(Application.dataPath,"..","..","Previews","IndustrialReel");
                System.IO.File.WriteAllText(System.IO.Path.Combine(dir,"sounds.txt"),reelAudio.ToString());
                System.IO.File.WriteAllText(System.IO.Path.Combine(dir,"frames.txt"),reelFrame.ToString());
                Debug.Log($"PASS: {reelFrame} frames of industrial combat and victory");
                Application.Quit(0);return;
            }
            OilDuelFrame();
        } else {
            if(frame==0) {
                string key=reelRooms[part];
                DeveloperWarp(Array.FindIndex(flat.rooms,t=>t.key==key || t.kind==key));
                if(part==1) ObtainWeapon((int)Weapon.Kvass);
            }
            keys.Clear();
            if(part==0) {
                if(frame>16) keys.Add(KeyCode.D);
            } else keys.Add(frame<26?KeyCode.S:frame<43?KeyCode.A:KeyCode.W);
            var enemy=foes.FirstOrDefault();
            mouse.x=enemy?.x??hero.x+88;
            mouse.y=enemy==null?hero.y-15:enemy.y-TargetHeight(enemy)*.5;
            firing=frame>=42;
            Advance(120/MovieRate);
            if(mode==Mode.Level) DeferLevel();
            if(mode!=Mode.Play) throw new Exception("Industrial capture stopped in "+mode);
        }
        CaptureFrame("IndustrialReel",reelFrame++.ToString("D4"));
    }
}
