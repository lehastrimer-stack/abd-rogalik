using System;
using UnityEngine;

// Deterministic offscreen poses for reviewing combat and the UI across window sizes.
public partial class Abdrogalik {
    bool showcase,nativePreview;
    string liveFrame;
    bool immediateRepaint;
    int directFrames;
    int still;

    // Exercise the real IMGUI repaint path as well as the batch renderer.
    // These frames are drawn by the game into its own render target only.
    void PrepareNativePreview() {
        Application.runInBackground=true;
        soundOn=false;
        if(!village) PrepareShowcase();
    }
    void StepNativePreview() {
        if(loading) return;
        // A minimized window can suppress Repaint. In that case use the same
        // DrawGame method with the render texture backend on the next Update.
        if(liveFrame!=null) {
            try { CaptureFrame("Player",liveFrame);directFrames++;liveFrame=null; }
            catch(Exception e) { Debug.LogException(e);Application.Quit(1);return; }
        }
        if(village) {
            switch(still++) {
                case 0: liveFrame="Start";break;
                case 1: ActivateItem(2);liveFrame="Settings";break;
                case 2: ActivateItem(3);liveFrame="Bindings";break;
                default: LoadLocation("Bath");break;
            }
        } else if(still<=41) {
            pointerX=double.NaN;
            devInvulnerable=true;
            CaptureShowcase();
        } else {
            Debug.Log($"PASS: Windows scene capture, {directFrames} direct frames in Bath");
            Application.Quit(0);
        }
    }

    void PrepareShowcase() {
        Application.runInBackground=true;
        showcase=true;
        Debug.Log($"Previewing {(village?"yard":"bath")} at {Screen.width} x {Screen.height}");
        if(village) { LoadLocation("Bath");return; }
        rng=new System.Random(812);
        StartRun();
        soundOn=false;
        fadeRemaining=fallRemaining=0;
        devInvulnerable=true;
        mouse.x=hero.x+84;mouse.y=hero.y-34;
        Advance(48);
        Debug.Log("Showcase ready");
    }

    void CaptureShowcase() {
        try {
            if(industrialReel) { RecordIndustrial();return; }
            if(apartmentTour) { RecordApartment();return; }
            if(concert) { RecordConcert(); return; }
            string name;
            switch(still++) {
                case 0:
                    name="Entry";
                    break;
                case 1:
                    DeveloperWarp(0);
                    ObtainWeapon((int)Weapon.Kvass);
                    var target=foes[0];
                    mouse.x=target.x;mouse.y=target.y-10;
                    Attack(0);
                    Advance(8);
                    name="Kvass";
                    break;
                case 2:
                    DeveloperWarp(plan.FindIndex(n=>n.type==ShopId));
                    hero.x=merchant.x-32;
                    coins=22;
                    name="Counter";
                    break;
                case 3:
                    Interact();
                    name="Shop";
                    break;
                case 4:
                    Change(Mode.Play);
                    GrantArsenal();
                    TakeCard(0);
                    Equip((int)Weapon.Pelmeni);
                    OpenBuild();
                    if(!nativePreview) {
                        SelectBuildTab(BuildTab.Stats);
                        CaptureFrame("Arsenal","Stats");
                    }
                    SelectBuildTab(BuildTab.Weapons);
                    name="Inventory";
                    break;
                case 5:
                    Change(Mode.Play);
                    DeveloperWarp(bossRoom);
                    hero.x=center.x-124;hero.y=center.y;
                    TrackRoom(0,true);
                    mouse.x=foes[0].x; mouse.y=foes[0].y-24;
                    Advance(200);
                    name="Warning";
                    break;
                case 6:
                    Advance(122);
                    mouse.x=foes[0].x; mouse.y=foes[0].y-43;
                    Attack(0);Advance(6);
                    name="Dogs";
                    break;
                case 7:
                    Advance(100);
                    name="Pack";
                    break;
                case 8:
                    foes[0].hp=foes[0].max*.45;
                    hero.y+=47;
                    Equip((int)Weapon.Soap);
                    mouse.x=foes[0].x; mouse.y=foes[0].y-20;
                    Advance(300);Attack(0);Advance(34);
                    name="Phase2";
                    break;
                case 9:
                    Advance(285);
                    Equip((int)Weapon.Tesla);
                    keys.Add(KeyCode.D); Roll(); Advance(20);keys.Clear();
                    name="Bass";
                    break;
                case 10:
                    Advance(28);
                    Attack(0);Advance(16);
                    ReloadGun(true);
                    Advance(44);
                    name="Reload";
                    break;
                case 11:
                    foes[0].hp=foes[0].max*.25;
                    Equip((int)Weapon.Disco);
                    Advance(183);
                    mouse.x=foes[0].x; mouse.y=foes[0].y-10;
                    name="Encore";
                    break;
                case 12:
                    Attack(2); Advance(72);
                    name="Stereo";
                    break;
                case 13: case 14:
                    choices=still==14?new[]{9,TrainingCard+1,Hotfix}:new[]{Parry,Sweep,TrainingCard+4};
                    level=6;upgradePoints=1;
                    PrepareWeaponBonuses(false);PrepareCardText();Change(Mode.Level);
                    name=still==14?"Level":"Legendary";
                    break;
                case 15: case 16: case 17: case 18: case 19: {
                    int tier=still-16;
                    Change(Mode.Play);
                    DeveloperWarp(plan.FindIndex(n=>n.type==TreasureId));
                    plan[room].chestTier=tier;
                    foreach(var prop in furniture)
                        if(prop.art==chest && InRoom(prop.area,room)) prop.variant=ChestArt(tier,false);
                    hero.y+=35;
                    name="Coffer"+tier;
                    break;
                }
                case 20:
                    devDestination=SoundcheckId;
                    ApplyDeveloperStart();
                    name="Soundcheck";
                    break;
                case 22:
                    Change(Mode.Play);
                    StartRun();fadeRemaining=fallRemaining=0;
                    DeveloperWarp(bossRoom);DeveloperClearRoom();GrantArsenal();
                    TakeCard(0);TakeCard(1);
                    Equip((int)Weapon.Seed);
                    rounds[(int)weapon]=13;
                    cd[1]=1;abilitySpan[1]=2.4;cd[2]=3.8;abilitySpan[2]=5;
                    mealUsed=true;rollDelay=.18;
                    name="Magazine";break;
                case 23: case 24:
                    DeveloperClearRoom();
                    hero.x=center.x-145;hero.y=center.y+50;
                    for(int j=0;j<3;j++){
                        var e=new Body(center.x+(j-1)*104,center.y+5,BaconXL+j+(still==24?0:3)){t=1};
                        foes.Add(e);
                    }
                    Equip((int)Weapon.Signal);
                    TrackRoom(0,true);
                    name=still==24?"Chips":"Snacks";break;
                case 21:
                    Change(Mode.Play);
                    StartRun();fadeRemaining=fallRemaining=0;
                    DeveloperWarp(plan.FindIndex(n=>n.type==ShopId));
                    coins=20;
                    hero.x=Stand(Stock.Gun).x;hero.y=Stand(Stock.Gun).y+14;
                    Interact();
                    name="Sold";
                    break;
                case 25:
                    Change(Mode.Pause);name="Pause";break;
                case 26: case 27: case 28:
                    seenMask=-1;OpenBook();
                    bookIndex=still==27?BaconXL:still==28?Sprat:Speaker;
                    name=still==27?"Bestiary":still==28?"Sprat":"BossEntry";break;
                case 29:
                    menuPage=MenuPage.Bindings;name="Controls";break;
                case 30: {
                    StartRun();fadeRemaining=fallRemaining=0;
                    DeveloperWarp(SecretParent);foes.Clear();
                    plan[room].wave=null;
                    var gate=SecretGate.center;
                    var pos=gate-(Vector2)(plan[secretRoom].cell-plan[room].cell)*39;
                    hero.x=pos.x;hero.y=pos.y;
                    TrackRoom(1,true);
                    StepDoors(1);
                    mouse.x=gate.x;mouse.y=gate.y;
                    name="SecretClosed"; break;
                }
                case 31:
                    Roll();Advance(24);
                    name="SecretOpen";break;
                case 32:
                    DeveloperWarp(secretRoom);name="SecretChest";break;
                case 33:
                    Change(Mode.Pause);menuPage=MenuPage.Settings;name="PauseSettings";break;
                case 34: case 35: {
                    if(still==35) {
                        StartRun();fadeRemaining=fallRemaining=0;
                        DeveloperWarp(plan.FindIndex(n=>n.type==ShopId));
                        coins=22;hero.hp=2;
                    }
                    var shelf=Stand(still==35?Stock.Gun:Stock.Heart);
                    hero.x=shelf.x;hero.y=shelf.y+14;
                    mouse.x=hero.x-65;mouse.y=hero.y;
                    TrackRoom(1,true);
                    name=still==35?"GunPrice":"HeartPrice";break;
                }
                case 36:
                    if(!nativePreview) {
                        OpenBuild();SelectBuildTab(BuildTab.Stats);
                        CaptureFrame("Arsenal","CaneStats");
                        BuildKey(KeyCode.Escape);
                    }
                    GrantArsenal();Equip((int)Weapon.Doll);
                    OpenBuild();SelectBuildTab(BuildTab.Weapons);name="Workshop";break;
                case 37: case 38: {
                    if(still==38) {
                        StartRun();fadeRemaining=fallRemaining=0;
                        DeveloperWarp(0);DeveloperClearRoom();
                        hero.x=center.x-121;hero.y=center.y+16;
                        Equip(0);
                        foreach(var type in new[]{BaconXL,Sprat,Blue})
                            foes.Add(new Body(center.x+(foes.Count-1)*86,center.y+12,type){t=4});
                        foreach(var e in foes) Strike(e,19,0);
                        TrackRoom(1,true);
                    } else {
                        foes[1].hp=0;
                        Advance(80);
                        if(!nativePreview) CaptureFrame("Arsenal","CoinDrop");
                        foreach(var e in foes) e.hp=0;
                        Advance(1);
                        if(mode==Mode.Level) DeferLevel();
                        Advance(19);
                        if(!nativePreview) CaptureFrame("Arsenal","CoinFlight");
                        Advance(85);
                    }
                    name=still==38?"HitFlash":"Defeated";break;
                }
                case 39:
                    DeveloperWarp(bossRoom);name="Court";break;
                case 40:
                    DeveloperClearRoom();DeveloperWarp(transitionRoom);
                    hero.x=center.x-63;hero.y=center.y;TrackRoom(1,true);
                    mouse.x=center.x+120;mouse.y=center.y+16;
                    name="Lift";break;
                case 41:
                    hero.x=exitDoor.center.x-13;TrackRoom(1,true);name="LiftDoor";break;
                case >=42 and <=50: {
                    int section=still-42;
                    int index=plan.FindIndex(n=>n.pattern>=FirstNewHall && (n.pattern-FirstNewHall)%PitPlans==section-1);
                    for(int t=0;index<0 && t<20;t++) {
                        EnterFloor();
                        index=plan.FindIndex(n=>n.pattern>=FirstNewHall && (n.pattern-FirstNewHall)%PitPlans==section-1);
                    }
                    if(index<0) throw new Exception("Missing room sample");
                    DeveloperWarp(index);
                    camX=origins[room].x;camY=origins[room].y;
                    mouse.x=center.x+58;mouse.y=center.y-36;
                    name="Rooms"+(section-1);break;
                }
                default:
                    Debug.Log("PASS: arsenal and speaker previews");
                    Application.Quit(0); return;
            }
            if(mode==Mode.Play) {
                pointerX=mouse.x-CameraX-ExtraX;
                pointerY=mouse.y-CameraY-ExtraY+34;
            }
            devInvulnerable=false;
            if(nativePreview) { liveFrame=name;return; }
            CaptureFrame("Arsenal",name);
            devInvulnerable=true;
            pointerX=double.NaN;
        } catch(Exception error) { Debug.LogException(error);Application.Quit(1); }
    }
}
