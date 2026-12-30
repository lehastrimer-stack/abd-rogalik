using System;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    // Separate player processes exercise real shutdown, menu and scene loading.
    // These checks use Build/SaveTests only, never the player's save slot.
    static int saveTestStage;
    bool RunSaveTest() {
        var args=Environment.GetCommandLineArgs();
        if(!Application.isBatchMode || !args.Contains("--test-save")) return false;
        bool write=args.Contains("--write-save");
        var target=args.Contains("--third-floor")?Location.Industrial:args.Contains("--second-floor")?Location.Apartment:Location.Bath;
        try {
            if(village) {
                if(saveTestStage==2) {
                    if(!Available(1) || menuSave.coins!=38) throw new Exception("Missing snapshot on return to title");
                    byte[] damaged=File.ReadAllBytes(savePath);
                    damaged[damaged.Length/2]^=1;
                    File.WriteAllBytes(savePath,damaged);
                    RefreshSave();
                    if(menuSave==null || !menuSave.fromBackup || menuSave.coins!=37)
                        throw new Exception("No backup recovery");
                    saveTestStage=3;
                    ActivateItem(1);
                    return true;
                }
                if(saveTestStage!=0) throw new Exception("Failed to load saved scene");
                saveTestStage=1;
                if(write) {
                    ForgetRun();
                    if(Available(1)) throw new Exception("Empty continue slot");
                    ActivateItem(0); SelectArtem(); hero.x+=3;
                    double x=hero.x;
                    Change(Mode.Pause); menuPage=MenuPage.Title; ActivatePause(0);
                    if(!Available(1)) throw new Exception("Missing yard save");
                    ActivateItem(1);
                    if(mode!=Mode.Yard || hero.x!=x) throw new Exception("Yard position");
                    LoadLocation("Bath");
                } else {
                    if(!Available(1) || menuIndex!=1) throw new Exception("Missing save after shutdown");
                    ActivateItem(0);
                    if(menuPage!=MenuPage.Restart || menuIndex!=1) throw new Exception("No restart confirmation");
                    ActivateItem(1);
                    ActivateItem(1);
                    if(!loading) throw new Exception("Continue did not request Bath");
                }
                return true;
            }
            if(write) {
                for(int index=2;index<=(int)target;index++) {
                    DeveloperWarp(bossRoom); DeveloperClearRoom(); DeveloperWarp(transitionRoom);
                    hero.x=exitDoor.center.x-13; hero.y=exitDoor.center.y; Interact();
                    if(location!=(Location)index || floorNumber!=index) throw new Exception("Lift");
                }
                PrepareSaveTest();
                if(UsesTemplates) AutoSave(); else SaveRun();
                if(ReadSave(savePath)==null) throw new Exception("Cannot read first snapshot");
                hero.hp=2.5; coins=37;
                CaptureSaveTest("Before");
                devOpen=true; // Freeze simulation while Unity delivers OnApplicationQuit.
                nextSave=float.MaxValue;
                Debug.Log($"PASS: ready for shutdown in room {room}, seed {layoutSeed}, {new FileInfo(savePath).Length} bytes");
            } else if(saveTestStage==1) {
                CaptureSaveTest("After");
                CheckSavedRun(target);
                DeferLevel();
                Change(Mode.Pause);
                coins=38;
                saveTestStage=2;
                ActivatePause(bathPause.Length-2);
                ActivatePause(0);
                return true;
            } else {
                if(!recoveredBackup || coins!=37 || room!=bossRoom || hero.hp!=2.5 || location!=target)
                    throw new Exception("Wrong state after backup recovery");
                SaveRun();
                if(ReadSave(savePath+".bak")?.coins!=37) throw new Exception("Lost known good backup");
                OpenUpgrades();
                Choose(0); if(mode==Mode.Level) DeferLevel();
                Advance(2);
                Change(Mode.Dead);
                if(File.Exists(savePath) || File.Exists(savePath+".bak")) throw new Exception("Dead run still available");
                devOpen=true;
                Debug.Log($"PASS: continued floor {floorNumber} in a new player process, inventory, map, loot, cards, combat and backup");
            }
            Application.Quit(0);
        } catch(Exception e) { Debug.LogException(e); Application.Quit(1); }
        return true;
    }

    void CaptureSaveTest(string moment) {
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null) return;
        showcase=true;
        try { CaptureFrame("SaveTests",moment+floorNumber); }
        finally { showcase=false; }
    }

    void PrepareSaveTest() {
        DeveloperWarp(plan.FindIndex(n=>n.HasChest && !n.hidden));
        OpenChest();
        if(plan[room].loot==null) throw new Exception("Test chest");
        if(!UsesTemplates) {
            var barrelProp=furniture.First(p=>p.art==barrel);
            furniture.Remove(barrelProp); FillFloor(barrelProp.area,true);
            furniture.First(p=>p.art==table).art=cover;
        }
        DeveloperWarp(bossRoom);
        hero.x=center.x-91.25; hero.y=center.y+7.5;
        var boss=foes.Single();
        boss.hp=123; boss.t=.125;
        if(!UsesTemplates) {
            boss.speaker??=new SpeakerFight(); boss.speaker.phase=2;
            ReleaseHound(boss);
        } else if(InIndustrial) {
            boss.oil.attack=4;
            CallOilJets(boss);
            TickOilJets(boss.oil,.25);
            poisonLeft=.75;
            poisonTick=.3;
            poisonPools.Add(new Body(hero.x+10,hero.y,OilBoss){r=OilPoolRadius,t=1.5});
        } else {
            poisonLeft=.75; poisonPools.Add(new Body(hero.x+10,hero.y){t=1.5});
        }
        ObtainWeapon((int)Weapon.Slipper); rounds[(int)weapon]=1;
        weaponRanks[(int)weapon]=3; weaponStats[(int)weapon,0]=2; reloadLeft[(int)weapon]=.45;
        var shot=new Round(hero,weapon,1,7){attached=boss};
        shot.struck.Add(boss); roundsInFlight.Add(shot);
        scanTarget=boss; scanTicks=2;
        fields.Add(new Field(shot,1,20)); followups.Add((shot,.2));
        pendingHits.Add(new PendingHit(HitKind.Update,boss,.5,1));
        shield=1; heartSold=true; mealUsed=true; cd[1]=.9;
        TakeCard(1); TakeCard(6); GiveItem(0); level=5; xp=2; upgradePoints=2;
        OpenUpgrades();
        if(UsesTemplates) DeferLevel();
        coins=31;
    }

    void CheckSavedRun(Location target) {
        if(location!=target || floorNumber!=(int)target || room!=bossRoom ||
           hero.x!=center.x-91.25 || hero.y!=center.y+7.5 || hero.hp!=2.5 || coins!=37 ||
           !heartSold || !mealUsed || shield!=1 || cd[1]!=.9 || level!=5 || xp!=2 || upgradePoints!=2 ||
           !Has(1) || stacks[0]!=1 || !items.Contains(0) || weapon!=Weapon.Slipper || WeaponRank!=3 ||
           weaponStats[(int)weapon,0]!=2 || rounds[(int)weapon]!=1 || ReloadTime!=.45 || weaponNotice<=0)
            throw new Exception("Lost character or inventory state");
        if(plan.Count(n=>n.visited && n.opened && n.loot!=null)!=1 ||
           !furniture.Any(p=>p.art==chestOpen) || !DoorsLocked(room)) throw new Exception("Lost floor state");
        var boss=foes.Single();
        if(boss.hp!=123 || boss.t!=.125 || scanTarget!=boss || roundsInFlight.Single().attached!=boss ||
           !roundsInFlight[0].struck.Contains(boss) || fields.Single().source!=roundsInFlight[0] ||
           followups.Single().shot!=roundsInFlight[0] || pendingHits.Single().t!=.5)
            throw new Exception("Lost combat references");
        if(UsesTemplates) {
            if(poisonLeft!=.75 || poisonPools.Single().t!=1.5 || deferredChoices==null || mode!=Mode.Play)
                throw new Exception("Lost poison or deferred card");
            if(InIndustrial && (poisonPools[0].type!=OilBoss || poisonTick!=.3 || boss.type!=OilBoss ||
               boss.oil?.move!=OilMove.Columns || boss.oil.attack!=4 || boss.oil.jets.Count<3 ||
               Math.Abs(boss.oil.jets[0].left-.51)>.0001 || boss.oil.jets[0].x!=hero.x))
                throw new Exception("Lost oil jets or toxic trail");
            OpenUpgrades();
        } else if(boss.speaker.phase!=2 || shots.Count!=Hound.points.Length || shots[0].dog!=shots[1].dog ||
                  !furniture.Any(p=>p.art==cover)) throw new Exception("Lost bath state");
        if(mode!=Mode.Level || !choices.SequenceEqual(offeredIds) || !offeredStats.Any(a=>a.Length>0))
            throw new Exception("Lost upgrade offer");
    }
}
