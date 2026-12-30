using System;
using UnityEngine;
using Random = System.Random;
using System.Linq;
using System.Collections.Generic;

public partial class Abdrogalik {
    static int testStage;
    static bool previewFinished;
    bool previewDeveloper;
    void CaptureFrame(string group,string name) {
        var folder=System.IO.Path.Combine(Application.dataPath,"..","..","Previews",group);
        System.IO.Directory.CreateDirectory(folder);
        var target=RenderTexture.GetTemporary(Screen.width,Screen.height,0);
        var previous=RenderTexture.active;
        var frame=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
        GL.PushMatrix();
        try {
            RenderTexture.active=target;
            GL.LoadPixelMatrix(0,target.width,target.height,0);
            if((showcase || nativePreview) && !immediateRepaint) {
                PixelCanvas.offscreen=true;
                DrawGame();
            } else DrawInterface();
            frame.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            if(nativePreview) {
                int visible=0;
                for(int y=3;y<frame.height;y+=8) for(int x=3;x<frame.width;x+=8)
                    if(frame.GetPixel(x,y).maxColorComponent>.26f) visible++;
                if(visible<32) throw new Exception($"Empty native frame {name} ({visible} samples)");
            }
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,name+".png"),frame.EncodeToPNG());
        } finally {
            PixelCanvas.offscreen=false;
            RenderTexture.active=previous;
            GL.PopMatrix();
            RenderTexture.ReleaseTemporary(target);
            Destroy(frame);
        }
    }

    void CaptureDeveloperPanel() {
        CaptureFrame("Developer",village?"Start":devOpen?"Tab"+devTab:"Shop");
        if(village) {
            previewDeveloper=false;
            devDestination=ShopId;
            LoadLocation("Bath");
        } else if(!devOpen) {
            previewFinished=true;
            previewDeveloper=false;
            ResetDeveloperOptions();
            devOpen=true;
            Debug.Log("PASS: developer interface captured");
        }
        else if(++devTab==devTabs.Length) {devOpen=false;devStats=devBounds=true;}
    }

    void Start() {
        if(RunSaveTest()) return;
        if(IndustrialLaunch()) return;
        if(ApartmentLaunch()) return;
        if(nativePreview) {PrepareNativePreview();return;}
        concert=Environment.GetCommandLineArgs().Contains("--concert");
        sampleOnly=Environment.GetCommandLineArgs().Contains("--sample");
        if(concert || Environment.GetCommandLineArgs().Contains("--preview-arsenal")) {
            PrepareShowcase();
            return;
        }
        if(!previewFinished && Environment.GetCommandLineArgs().Contains("--preview-dev")) {
            previewDeveloper=devOpen=true;
            return;
        }
        if(!Environment.GetCommandLineArgs().Contains("--test")) return;
        try {
            rng=new Random(731);
            if(FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude).Length!=1 ||
               clips.Any(c=>!c || c.samples<=0 || c.channels!=1))
                throw new Exception("Sound bank or listener");
            if(FindObjectsByType<Renderer>(FindObjectsInactive.Include).Length!=0 ||
               FindObjectsByType<Camera>(FindObjectsInactive.Include).Length!=0)
                throw new Exception("Unexpected game graphics");
            if(village) {
                if(testStage==2) {
                    if(mode!=Mode.Pick) throw new Exception("Return from bath");
                    Debug.Log("PASS: main menu, pause, attack timing, cards, village, yard roll, scene transition, generation, edits, rooms, fog, lights, minimap, decor, doors, teleport activation, camera, debris, boss, roll, run, return");
                    Application.Quit(0); return;
                }
                if(testStage!=0 || dungeon) throw new Exception("Invalid village scene");
                if(Application.productName!="abdrogalik" || mode!=Mode.Menu || Available(1) ||
                   !Resources.Load<Texture2D>("FactoryField") || !Resources.Load<Texture2D>("Title") ||
                   !Resources.Load<Texture2D>("MenuLetters") || !Resources.Load<Shader>("FactoryWind"))
                    throw new Exception("Main menu");
                MoveSelection(1);
                if(menuIndex!=2) throw new Exception("Inactive continue");
                ActivateItem(menuIndex);
                if(menuPage!=MenuPage.Settings || ItemCount!=6 || !ItemText(2).StartsWith("ЗВУК"))
                    throw new Exception("Sound settings");
                ActivateItem(ItemCount-1);
                if(menuPage!=MenuPage.Main || menuIndex!=2) throw new Exception("Settings return");
                ActivateItem(0);
                if(mode!=Mode.Pick || !yardArt || !Resources.Load<Shader>("YardNight") ||
                   !artem || !reach || artem.width!=1408 || reach.width!=396 ||
                   !Free(start.x,start.y)) throw new Exception("Yard assets or spawn");
                if(yardArt.filterMode!=FilterMode.Point || yardArt.mipmapCount!=1)
                    throw new Exception("Yard pixel filtering");
                pointerX=174; pointerY=54;
                Roll();
                if(roll!=0) throw new Exception("Roll before selection");
                PickAtMouse();
                var pickView=YardView(1920,1080);
                Advance(103);
                if(YardView(1920,1080)!=pickView) throw new Exception("Camera followed jump");
                if(mode!=Mode.Pick || JumpHeight<26 || Vector2.Distance(PickFeet-new Vector2(22,20),
                    new Vector2(178,56))>1) throw new Exception("Sandal reach");
                pointerX=PickFeet.x; pointerY=PickFeet.y-17;
                PickAtMouse();
                if(mode!=Mode.Pick) throw new Exception("Interrupted jump");
                Advance(42);
                if(mode!=Mode.Yard || hero.x!=start.x || hero.y!=start.y) throw new Exception("Selection");
                if(YardView(1920,1080)!=pickView) throw new Exception("Camera moved on selection");
                var player=hero;
                Press(KeyCode.Escape);
                if(mode!=Mode.Pause || !Resources.Load<Texture2D>("BathPause") ||
                   !Resources.Load<Texture2D>("PauseFont")) throw new Exception("Pause menu");
                ActivateItem(3);
                if(menuPage!=MenuPage.Restart || menuIndex!=1) throw new Exception("Restart confirmation");
                ActivateItem(menuIndex);
                ActivateItem(0);
                if(mode!=Mode.Yard || hero!=player) throw new Exception("Continue");
                TestStride();
                TestYardRoll();
                keys.Add(KeyCode.D); Advance(100); keys.Clear();
                keys.Add(KeyCode.S); Advance(45); keys.Clear();
                keys.Add(KeyCode.D); Advance(45); keys.Clear();
                if(loading || entryTime<=0 || faceLeft || faceUp || roll>0)
                    throw new Exception("Bath entry animation");
                double porchX=hero.x;
                keys.Add(KeyCode.A); Advance(24); keys.Clear();
                if(loading || hero.x!=porchX || EntryFeet.x<=porchX || EntryFeet.x>=DoorPost)
                    throw new Exception("Interrupted bath entry");
                Advance(66);
                if(loading || EntryFeet.x-14<=DoorPost) throw new Exception("Still outside bath");
                Advance((int)((EntryWalkDuration+.5-entryTime)*120));
                if(Mathf.Abs(FadeAlpha-.5f)>.02f) throw new Exception("Bath fade out");
                Advance(59);
                if(loading) throw new Exception("Bath loaded before one second elapsed");
                Advance(3);
                if(!loading) throw new Exception("Bath entrance");
                testStage=1; return;
            }
            if(testStage!=1 || !dungeon || mode!=Mode.Play) throw new Exception("Invalid bath scene");
            if(FadeAlpha!=1) throw new Exception("Bath should start black");
            fadeRemaining=.5f;
            if(FadeAlpha!=.5f) throw new Exception("Bath fade in");
            fadeRemaining=0;
            if(FadeAlpha!=0) throw new Exception("Bath fade incomplete");
            if(FallHeight<=hero.y-origins[entryRoom].y+34 || foes.Count!=0) throw new Exception("Bath drop start");
            fallRemaining=FallDuration/2;
            if(FallHeight<=105 || FallHeight>=210) throw new Exception("Bath drop acceleration");
            fallRemaining=0;
            if(FallHeight!=0) throw new Exception("Bath landing");
            TestHearts();
            randomizeRooms=true;
            StartRun();
            Advance(60);
            TestSceneEdits();
            TestBathFeatures();
            if(!TestRooms()) throw new Exception("Room traversal");
            TestDeveloperPanel();
            if(!TestBoss()) throw new Exception("Boss");
            if(!TestRoll()) throw new Exception("Roll");
            TestLemon();
            TestAttackTiming();
            TestHeroAnimation();
            TestStrikeEffects();
            TestCards();
            TestWeapons();
            TestArsenal();
            TestHallDeck();
            TestFloorFeatures();
            TestDeferredUpgrades();
            TestApartment();
            TestIndustrial();
            if(!TestReset()) throw new Exception("Reset");
            if(!TestRoute()) throw new Exception($"Run failed: room {room}, hp {hero.hp}, mode {mode}");
            testStage=2;
            Change(Mode.Dead);
            Press(KeyCode.Return);
            if(!loading) throw new Exception("Return to village");
        } catch(Exception error) { Debug.LogException(error); Application.Quit(1); }
    }
    void TestYardRoll() {
        mouse.x=start.x-100; mouse.y=start.y;
        keys.Add(KeyCode.D); Roll(); keys.Clear();
        Advance(54);
        if(Math.Abs(roll-.15)>.001 || hero.x>=start.x+76) throw new Exception("Yard roll timing");
        Advance(19);
        if(roll!=0 || Math.Abs(hero.x-start.x-76)>.01) throw new Exception("Yard roll distance");
        Roll();
        if(roll!=0) throw new Exception("Yard roll cooldown");
        Advance(17);
        Roll(); Advance(90);
        if(!faceLeft || Math.Abs(hero.x-start.x)>.01) throw new Exception("Yard roll toward pointer");
        keys.Add(KeyCode.S); Roll(); keys.Clear();
        Advance(90);
        if(!Free(hero.x,hero.y) || hero.y<=start.y || hero.y>=start.y+76)
            throw new Exception("Yard roll through table");
        hero.y=start.y;
    }
    void TestStride() {
        foreach(var key in new[]{KeyCode.D,KeyCode.W,KeyCode.A,KeyCode.S}) {
            keys.Add(key); Advance(4); keys.Clear();
            bool left=key==KeyCode.A || key==KeyCode.S;
            bool up=key==KeyCode.W;
            if(walkTime==0 || faceUp!=up || faceLeft!=left) throw new Exception($"Walking {key}");
            Advance(12);
            if(walkTime!=0 || faceUp!=up || faceLeft!=left) throw new Exception($"Standing after {key}");
        }
        hero.y=start.y;
        keys.Add(KeyCode.D);
        foreach(int fps in new[]{30,60,120,144,240}) {
            hero.x=start.x;
            for(int i=1;i<=fps/2;i++) {
                StepFrame(1f/fps);
                if(faceLeft || faceUp || Math.Abs(hero.x-start.x-83.0*i/fps)>.001)
                    throw new Exception($"Interrupted stride at {fps} fps, frame {i}");
            }
        }
        hero.x=264; hero.y=135;
        var view=YardView(1920,1080);
        if(view.x+hero.x*6!=960 || view.y+(hero.y-13)*6!=540)
            throw new Exception("Yard camera off center");
        hero.x=443; hero.y=180;
        StepFrame(1f/60);
        if(hero.x!=443) throw new Exception("Walking into wall");
        if(YardView(1920,1080).xMax!=1920) throw new Exception("Camera past yard edge");
        keys.Clear();
        hero.x=start.x;
        hero.y=start.y;
    }
    void TestHearts() {
        if(!healthHearts || healthHearts.width!=72 || healthHearts.height!=24 ||
           healthHearts.filterMode!=FilterMode.Point || healthHearts.mipmapCount!=1)
            throw new Exception("Health sprite strip");
        if(hero.max!=4 || hero.hp!=4) throw new Exception("Starting hearts");
        for(int i=0;i<4;i++) {
            var area=HeartArea(i,1);
            if(HeartFrame(i)!=0 || area.xMin<0 || area.xMax>480-MiniWidth || area.yMin<0 ||
               area.yMax>34 || (i>0 && area.Overlaps(HeartArea(i-1,1))))
                throw new Exception("Starting heart layout");
        }
        for(int hit=1;hit<=8;hit++) {
            Hurt();
            Hurt(); // A second collision in the same frame must not count twice.
            Advance(1);
            if(hero.hp!=4-hit*.5 || mode!=(hit==8?Mode.Dead:Mode.Play))
                throw new Exception("Heart damage on hit "+hit);
            for(int i=0;i<4;i++) {
                int expected=Math.Clamp(hit-2*(3-i),0,2);
                if(HeartFrame(i)!=expected) throw new Exception("Heart frame on hit "+hit);
            }
            if(hit<8) Advance(90);
        }
        Debug.Log("PASS: four hearts, eight hits, damage immunity, heart frames and death");
    }
    void TestLemon() {
        StartRun();
        Warp(0);
        var lemon=Dummy(25);
        lemon.type=(int)LevelPart.EnemyType.Lemon;
        Advance(10);
        if(lemon.Dist(hero)!=20 || lemon.fuse!=0) throw new Exception("Lemon approach");
        Advance(45);
        if(hero.hp!=2.5 || foes.Count!=1 || lemon.fuse<=0) throw new Exception("Lemon warning");
        Advance(1);
        if(hero.hp!=2 || foes.Count!=0 || coins!=0 || plan[room].coinsLeft!=0) throw new Exception("Lemon explosion");
        lemon=Dummy(10);
        lemon.type=(int)LevelPart.EnemyType.Lemon;
        Advance(1);
        hero.x-=20;
        Advance(45);
        if(hero.hp!=2.5 || foes.Count!=0) throw new Exception("Escaped lemon");
    }
    void TestAttackTiming() {
        StartRun();
        Equip((int)Weapon.Cane);
        fallRemaining=0;
        Warp(0);
        for(int tempo=0;tempo<=2;tempo++) {
            if(tempo>0) TakeCard(7);
            var target=Dummy(25);
            foreach(var move in new[]{HitKind.Jab,HitKind.Punch,HitKind.Swing}) {
                double hp=target.hp;
                Attack(move==HitKind.Swing?1:0);
                if(pendingHits.Single().kind!=move) throw new Exception("Wrong attack");
                var art=move==HitKind.Jab?artemJab:move==HitKind.Punch?artemPunch:reach;
                int contact=move==HitKind.Jab?2:move==HitKind.Punch?3:5;
                int ticks=(int)Math.Ceiling(120*(move==HitKind.Swing?.105:Math.Min(.075,CaneDelay*.35)));
                Advance(ticks-1);
                if(target.hp!=hp) throw new Exception("Early strike");
                if(HeroPose().art!=art || HeroPose().col>=contact) throw new Exception("Early animation contact "+move);
                Advance(1);
                if(target.hp>=hp) throw new Exception("Missing strike");
                if(HeroPose().col!=contact) throw new Exception("Animation missed contact "+move);
                var row=move==HitKind.Jab?StrikeRow.Jab:move==HitKind.Punch?StrikeRow.Punch:StrikeRow.Swing;
                var trail=strikeEffects.Single(f=>f.row==row);
                if(StrikeFrame(trail)!=2 || trail.radius!=(move==HitKind.Jab?63:move==HitKind.Punch?44:78) ||
                   !strikeEffects.Any(f=>f.row==StrikeRow.Spark)) throw new Exception("Wrong strike effect "+move);
                Advance(50);
                if(strikeEffects.Count!=0) throw new Exception("Lingering strike effect "+move);
                if(HeroPose().art!=artem) throw new Exception("Stuck attack "+move);
            }
        }
    }
    void TestHeroAnimation() {
        foreach(var art in new[]{reach,artemJab,artemPunch,artemUpdate,artemCarbonara,artemInteract,
            artemHurt,artemShield,artemDeath,artemVictory})
            if(!art || art.height!=34 || art.width%44!=0 || art.filterMode!=FilterMode.Point || art.mipmapCount!=1)
                throw new Exception("Hero animation import "+art);
        Dummy(-25);
        Attack(0);
        mouse.x=hero.x+25;
        Advance(3);
        if(!HeroPose().left) throw new Exception("Attack followed cursor after windup");
        double before=actionTime;
        keys.Add(KeyCode.Tab); Advance(12); keys.Clear();
        Change(Mode.Pause); Advance(12); Change(Mode.Play);
        if(actionTime!=before) throw new Exception("Animation advanced during pause");
        Roll();
        if(actionArt || HeroPose().row!=4 || pendingHits.Count!=0 || strikeEffects.Count!=0)
            throw new Exception("Roll did not cancel attack");
        Dummy(25);
        Attack(2);
        if(actionArt) throw new Exception("Locked skill animation");
        TakeCard(0); TakeCard(1);
        Attack(2);
        if(HeroPose().art!=artemUpdate) throw new Exception("Update animation");
        Attack(3);
        if(HeroPose().art!=artemCarbonara) throw new Exception("Carbonara animation");
        shield=1; Hurt();
        if(HeroPose().art!=artemShield) throw new Exception("Shield animation");
        hero.t=0; Hurt();
        if(HeroPose().art!=artemHurt) throw new Exception("Hurt animation");
        Change(Mode.Dead); Advance(90);
        if(HeroPose().art!=artemDeath || HeroPose().col!=4) throw new Exception("Death pose");
        Change(Mode.Win); Advance(60);
        if(HeroPose().art!=artemVictory || HeroPose().col!=3) throw new Exception("Victory pose");
        ResetCombat(); Change(Mode.Play);
    }
    void TestStrikeEffects() {
        if(!artemStrikes || artemStrikes.width!=8*StrikeCell || artemStrikes.height!=spriteRadii.Length*StrikeCell ||
            artemStrikes.filterMode!=FilterMode.Point || artemStrikes.mipmapCount!=1) throw new Exception("Strike atlas import");
        Dummy(25);
        mouse.x=hero.x; mouse.y=hero.y-50;
        Attack(0);
        mouse.x=hero.x+50; mouse.y=hero.y;
        Advance(10);
        var miss=strikeEffects.Single();
        if(miss.row!=StrikeRow.Jab || Math.Abs(miss.angle+Math.PI/2)>.001) throw new Exception("Miss direction");
        int frame=StrikeFrame(miss);
        keys.Add(KeyCode.Tab); Advance(60); keys.Clear();
        if(StrikeFrame(miss)!=frame) throw new Exception("Map did not freeze trail");
        Dummy(25);
        TakeCard(2); TakeCard(Sweep);
        Attack(1); Advance(13);
        if(strikeEffects.Single(f=>f.row==StrikeRow.Spin).radius!=103) throw new Exception("Upgraded spin");
        Dummy(25);
        TakeCard(4); TakeCard(Echo);
        Attack(2);
        var mark=pendingHits.Single();
        mouse.x-=40;
        Advance(58);
        var impact=strikeEffects.Single(f=>f.row==StrikeRow.Update);
        if(impact.x!=mark.x || impact.y!=mark.y || impact.radius!=82 || pendingHits.Single().kind!=HitKind.Echo)
            throw new Exception("Update target");
        Advance(48);
        if(strikeEffects.Single(f=>f.row==StrikeRow.Update).radius!=82) throw new Exception("Echo radius");
        ResetCombat();
        owned.Clear();
    }
    void TestSounds() {
        bool saved=soundOn;
        soundOn=false;
        Array.Clear(nextSound,0,nextSound.Length);
        Sound(Fx.Cane);
        if(nextSound[(int)Fx.Cane]!=0) throw new Exception("Muted sound");
        soundOn=true;
        var enemy=Dummy(25);
        enemy.type=Speaker;
        Swing(HitKind.Jab);
        ResolveHits(.1);
        if(enemy.hp>=1000 || nextSound[(int)Fx.Jab]==0 || nextSound[(int)Fx.Cane]!=0)
            throw new Exception("Boss contact must be silent");
        enemy.type=Hooch;
        Swing(HitKind.Jab);
        ResolveHits(.05);
        if(nextSound[(int)Fx.Cane]!=0) throw new Exception("Premature hit sound");
        ResolveHits(.05);
        if(nextSound[(int)Fx.Cane]==0 || !voices.Any(v=>v.clip==clips[(int)Fx.Cane] && v.panStereo>0))
            throw new Exception("Missing directional hit");
        soundOn=saved;
        ResetCombat();
        Debug.Log($"Sounds: {clips.Length} mono clips, mute, timing, pan and boss exclusion");
    }
    void TestBathFeatures() {
        foreach(var art in new[]{speakerArt,bassCourt,liftRunner,liftCab,shotArt,lemon,croutonBag,baconCroutonBag,greenCroutonBag,canGrenadier,blackCanGrenadier,canGrenade,manakov,counter,cabinet,shopRug,stock,chest,chestOpen,lantern,rug,chasm,table,cover,rolling})
            if(!art || art.filterMode!=FilterMode.Point) throw new Exception("Bath texture import");
        foreach(var art in benchArt.Concat(tubArt).Concat(hallBoards.Skip(1)).Append(tileStove).Append(copperLamp))
            if(!art || art.filterMode!=FilterMode.Point) throw new Exception("Decor texture import");
        Warp(0);
        TestSounds();
        foreach(int type in new[]{Blue,Green,Bacon,Hooch,Black}) {
            var enemy=Dummy(40);
            enemy.type=type;enemy.t=0;
            missiles.Clear();
            for(int i=0;i<110;i++) SnackTick(enemy,1.0/120,40,Math.PI);
            if(missiles.Count!=(type==Bacon?12:type==Green || type==Blue?3:1))
                throw new Exception("Snack attack "+type);
            if(type==Green) {
                hero.x-=28;
                TickMissiles(1);
                if(foes.Count!=4 || foes[1].type!=Runner) throw new Exception("Green miss");
            }
        }
        missiles.Clear();
        var desk=furniture.First(p=>p.art==table);
        var c=desk.area.center;
        hero.x=c.x;hero.y=desk.area.yMax+9;
        if(Blocked(c.x,c.y,2,true,true) || !UseFurniture() || !Blocked(c.x,c.y,2,true,true))
            throw new Exception("Table cover");
        if(pits.Count==0) throw new Exception("Missing pit");
        var pit=pits[0];
        if(!Blocked(pit.center.x,pit.center.y,6) || Blocked(pit.center.x,pit.center.y,6,true))
            throw new Exception("Pit collision");
        Warp(1);
        foes.Clear();
        var keg=furniture.First(p=>p.art==barrel && interiors[1].Contains(p.area.position));
        var old=keg.area;
        hero.x=old.center.x;hero.y=old.yMax+9;
        if(!UseFurniture()) throw new Exception("Push barrel");
        for(int tick=0;tick<18;tick++) TickFurniture(1.0/120);
        if(keg.area.y>=old.y || Blocked(old.center.x,old.yMax-1,0) || !Blocked(keg.area.center.x,keg.area.center.y,0))
            throw new Exception("Moving barrel collision");
        FillFloor(keg.area,true);
        keg.area=old; keg.vx=keg.vy=0; keg.art=barrel;
        FillFloor(old,false);
        hero.x=pit.center.x;hero.y=pit.y-16;
        jumpStart=new Vector2((float)hero.x,(float)hero.y);
        for(int tick=0;tick<76;tick++) MoveBody(hero,Math.PI/2,1,true);
        FinishJump();
        if(hero.y<pit.yMax+6) throw new Exception("Pit roll");
        hero.y=pit.center.y;
        FinishJump();
        if(hero.y!=jumpStart.y) throw new Exception("Pit recovery");
    }
    void TestSceneEdits() {
        int surfaces=decking.Count+walls.Count;
        if(decking.Count==0 || walls.Count==0) throw new Exception("Missing bath surfaces");
        if(corners.Count==0 || !cornerAtlas || cornerAtlas.width!=16 || cornerAtlas.height!=16 || furniture.Count==0 || furniture.Any(p=>!p.art))
            throw new Exception("Missing bath artwork");
        var prop=activeRooms[0].GetComponentsInChildren<LevelPart>().First(p=>p.IsProp);
        var original=prop.transform.position;
        var old=Footprint(prop).center;
        var point=origins[0]+new Vector2Int(240,135);
        prop.transform.position=Ground(point.x,point.y);
        BuildBath();
        if(!furniture.Any(p=>p.area.Contains(point))) throw new Exception("Bath prop artwork did not move");
        if(decking.Count+walls.Count!=surfaces) throw new Exception("Bath surfaces changed on rebuild");
        if(Blocked(old.x,old.y,1) || !Blocked(point.x,point.y,1)) throw new Exception("Prop collider did not move");
        prop.transform.position=original;
        BuildBath();
        if(!Blocked(old.x,old.y,1) || Blocked(point.x,point.y,1)) throw new Exception("Prop collider did not reset");
    }
    void Advance(int ticks) {
        for(int j=0;j<ticks;j++) TickGame(1.0/120);
    }
    Body Dummy(int distance) {
        ResetCombat(); shots.Clear();
        Array.Clear(cd,0,4);
        hero.x=origins[0].x+180; hero.y=origins[0].y+135; hero.hp=2.5; hero.t=0;
        mouse.x=hero.x+distance; mouse.y=hero.y;
        foes.Clear();
        var e=new Body(mouse.x,mouse.y,1){max=1000,hp=1000,t=30};
        foes.Add(e);
        return e;
    }
    bool TestRoll() {
        StartRun();
        Warp(0);
        int ox=origins[0].x;
        Dummy(160);
        keys.Add(KeyCode.D);
        Roll();
        if(!Dodging || rollAngle!=0) return false;
        keys.Clear();
        var bullet=new Bullet(new Body(ox+215,hero.y),Math.PI,195);
        shots.Add(bullet);
        Attack(0);Attack(1);
        if(cd[0]!=0 || cd[1]!=0) return false;
        Advance(16);
        if(hero.hp!=2.5 || !shots.Contains(bullet) || bullet.x>=hero.x) return false;
        double before=roll;
        Change(Mode.Pause); Advance(30);
        if(roll!=before || menuIndex!=0) return false;
        ActivateItem(menuIndex);
        if(mode!=Mode.Play) return false;
        Advance(22);
        if(Dodging || roll<=0) return false;
        shots.Add(new Bullet(hero,0,0)); Advance(1);
        if(hero.hp!=2) return false;
        Advance(16); Roll();
        if(Math.Abs(hero.x-ox-256)>.01 || roll>0) return false;
        Advance(40); mouse.x=hero.x-90; mouse.y=hero.y;
        Roll(); Advance(54);
        if(Math.Abs(hero.x-ox-180)>.01) return false;
        Advance(40); hero.x=ox+431;
        keys.Add(KeyCode.D); Roll(); Advance(54); keys.Clear();
        if(hero.x>=ox+458 || hero.x<ox+456 || room!=0 || Blocked(hero.x,hero.y,hero.r)) return false;
        pointerX=double.NaN;
        return true;
    }
    List<int> PathTo(int target,int skip=-1) {
        var parent=new Dictionary<int,int>{{0,-1}};
        var q=new Queue<int>(); q.Enqueue(0);
        while(q.Count>0) {
            int i=q.Dequeue();
            foreach(int j in plan[i].links) if(j!=skip && !parent.ContainsKey(j)) {
                parent[j]=i; q.Enqueue(j);
            }
        }
        if(!parent.ContainsKey(target)) return null;
        var path=new List<int>();
        for(int i=target;i>=0;i=parent[i]) path.Add(i);
        path.Reverse(); return path;
    }
    void Warp(int i) {
        hero.x=origins[i].x+240; hero.y=origins[i].y+(Shaped(i)?40:135);
        TrackRoom(1);
    }
    void TestSecret() {
        if(secretRoom<0 || !plan[secretRoom].hidden || plan[secretRoom].visited ||
            plan[secretRoom].chestTier<1 || ActivePad(secretRoom)) throw new Exception("Secret placement");
        Warp(SecretParent);
        var gate=SecretGate.center;
        var point=gate-(Vector2)(plan[secretRoom].cell-plan[room].cell)*23;
        hero.x=point.x;hero.y=point.y;
        TrackRoom(1,true);
        StepDoors(1);
        if(!Blocked(gate.x,gate.y,1,true,true) || gateOpening[room][plan[room].links.IndexOf(secretRoom)]>0)
            throw new Exception("Secret door opened without a roll");
        PaintMap(floorPixels,480,338,true);
        var hidden=(Color32[])floorPixels.Clone();
        mouse.x=gate.x;mouse.y=gate.y;
        rollDelay=0;
        Roll();
        if(plan[secretRoom].hidden || Blocked(gate.x,gate.y,1) || plan[secretRoom].visited)
            throw new Exception("Roll did not unseal just the doorway");
        PaintMap(floorPixels,480,338,true);
        if(hidden.SequenceEqual(floorPixels)) throw new Exception("Secret missing on map after reveal");
        Advance(65);
        if(roll>0 || mode!=Mode.Play) throw new Exception("Roll after opening secret");
    }
    bool TestRooms() {
        randomizeRooms=true;
        var layouts=new HashSet<string>();
        for(int j=0;j<1000;j++) {
            int count=12+j%29;
            GeneratePlan(count);
            if(plan.Count!=count+2 || plan.Select(n=>n.cell).Distinct().Count()!=plan.Count) return false;
            if(plan[entryRoom].links.Single()!=0 || plan[entryRoom].cell+Vector2Int.right!=plan[0].cell ||
               plan[transitionRoom].links.Single()!=bossRoom || PathTo(transitionRoom,bossRoom)!=null) return false;
            if(plan.Count(n=>n.type==TreasureId && n.links.Count==1)!=2 ||
               !plan.Any(n=>n.links.Count>=3) || !plan.Any(n=>n.type==ShopId)) return false;
            for(int i=0;i<count;i++) {
                if(PathTo(i)==null || (i!=0 && i!=bossRoom && PathTo(bossRoom,i)==null)) return false;
            }
            AttachSecret();
            if(plan.Count!=count+3 || plan[secretRoom].links.Count!=1 || !Shaped(SecretParent) ||
                plan.Select(n=>n.cell).Distinct().Count()!=plan.Count || PathTo(secretRoom)==null)
                throw new Exception("Missing secret branch in plan "+j);
            layouts.Add(string.Join(";",plan.Select(n=>n.cell)));
        }
        Debug.Log("Distinct plans: "+layouts.Count);
        if(layouts.Count<900) return false;
        int traversals=0,transfers=0;
        for(int j=0;j<6;j++) {
            randomizeRooms=j!=0;
            StartRun();
            if(room!=entryRoom || foes.Count!=0 || occupants[transitionRoom].Count!=0 ||
               plan.Count(n=>n.visited)!=1 || activeRooms[room].GetComponentsInChildren<LevelPart>().Any(p=>p.IsProp)) return false;
            if(randomizeRooms) {
                var stage=RoomBounds(bossRoom);
                var actual=decking.Single(x=>InRoom(x,bossRoom));
                if(actual.width!=actual.height || actual.width!=Court || stage.width!=ArenaCell ||
                    doors[bossRoom].Length!=3 || !interiors[transitionRoom].Contains(plan[transitionRoom].pad))
                    throw new Exception("Stage or lift dimensions");
            }
            if(j==1) TestMapIcons();
            TestRoomFog();
            foreach(var row in doorFrames) foreach(var frame in row) {
                bool side=frame.width<frame.height;
                if(side ? frame.width!=7 : frame.height!=8 && frame.height!=32)
                    throw new Exception($"Door does not fit wall: {frame}");
            }
            if(!DoorsLocked(0) || DoorsLocked(entryRoom)) return false;
            var oldPad=plan[0].pad;
            if(oldPad==default || plan[0].charge!=0) throw new Exception("Missing dormant pad");
            fallRemaining=0;
            StepDoors(.08f);
            if(gateOpening[0].Any(v=>v<=0 || v>=1)) throw new Exception("Door did not slide closed");
            StepDoors(.1f);
            if(gateOpening[0].Any(v=>v!=0)) throw new Exception("Door lock");
            foreach(var door in doors[0]) if(!Blocked(door.center.x,door.center.y,1)) return false;
            keys.Add(KeyCode.Tab);
            if(TryTeleport(entryRoom)) throw new Exception("Escaped combat on map");
            double timer=foes[0].t; Advance(15); keys.Clear();
            if(foes[0].t!=timer) return false;
            for(int i=0;i<plan.Count;i++) {
                foreach(var e in occupants[i]) if(Blocked(e.x,e.y,e.r))
                    throw new Exception($"Spawn {j}/{i} type {e.type} at {e.x-origins[i].x},{e.y-origins[i].y} r={e.r} pit={OverPit(e.x,e.y,e.r)} secret={(secretRoom<0?-1:SecretParent)}");
                occupants[i].Clear();
            }
            StepDoors(.1f);
            if(gateOpening[0].Any(v=>v<=0 || v>=1)) throw new Exception("Door did not slide open");
            ChargeWaystones(.3f);
            if(plan[0].charge<=0 || ActivePad(0)) throw new Exception("Pad activation skipped");
            ChargeWaystones(.35f);
            if(!ActivePad(0) || oldPad!=plan[0].pad) throw new Exception("Pad moved or stayed dark");
            StepDoors(.12f);
            if(gateOpening[0].Any(v=>v!=1)) throw new Exception("Door unlock");
            keys.Add(KeyCode.Tab);
            if(TryTeleport(transitionRoom) || TryTeleport(room) || TryTeleport(-1))
                throw new Exception("Invalid map travel");
            keys.Clear();
            if(randomizeRooms) TestSecret();
            for(int i=0;i<plan.Count;i++) {
                foreach(int next in plan[i].links) {
                    Warp(i);
                    if(DoorsLocked(i) || !Traverse(i,next)) return false;
                    traversals++;
                }
                Warp(i);
                if(plan[i].HasChest) {
                    int before=RewardCount;
                    Interact();
                    var drop=plan[i].loot;
                    if(drop==null || RewardCount!=before || !plan[i].opened) return false;
                    Warp(plan[i].links[0]); Warp(i); Interact();
                    if(mode!=Mode.Play || plan[i].loot!=drop || RewardCount!=before) return false;
                    Advance(235);
                    hero.x=drop.landing.x;hero.y=drop.landing.y;
                    Press(KeyCode.E); Press(KeyCode.E);
                    if(plan[i].loot!=null || RewardCount!=before+1) return false;
                }
                if(plan[i].type==ShopId) {
                    items.Clear(); chestItems.Clear();
                    if(!NearShop || occupants[i].Count!=0 || !Blocked(merchant.x,merchant.y-2,1)) return false;
                    if(manakov.name!="BathManakovCards" || !furniture.Any(p=>InRoom(p.area,i) && (p.variant?p.variant:p.art)==manakov))
                        throw new Exception("Missing Manakov card sprite in shop");
                    coins=2*ShopPrice;Interact();
                    if(mode!=Mode.Shop) throw new Exception("Card counter");
                    double hp=hero.hp,max=hero.max;
                    Press(KeyCode.Alpha3); Press(KeyCode.Alpha3);
                    if(coins!=ShopPrice || !items.Contains(2) || hero.hp!=hp+1 || hero.max!=max+1)
                        throw new Exception("Shop health card or duplicate purchase");
                    int oldDamage=damage;
                    Press(KeyCode.Alpha1); Press(KeyCode.Alpha2);
                    if(coins!=0 || damage!=oldDamage+6 || items.Contains(1))
                        throw new Exception("Shop damage card or insufficient funds");
                    coins=ShopPrice;
                    Press(KeyCode.Alpha2);
                    if(coins!=0 || items.Count!=3) throw new Exception("Shop sold out");
                    Press(KeyCode.Escape);
                    Press(KeyCode.B);
                    if(mode!=Mode.Build || !buildCards.Where(c=>c.shop).Select(c=>c.id).SequenceEqual(new[]{0,1,2}))
                        throw new Exception("Purchased cards missing from build");
                    Press(KeyCode.B);
                    if(mode!=Mode.Play) throw new Exception("Shop exit");
                }
            }
            Warp(entryRoom);
            for(int i=0;i<plan.Count;i++) {
                if(i==room) continue;
                TestTeleport(i);
                transfers++;
            }
        }
        Debug.Log("Map transfers: "+transfers);
        Debug.Log("Corridor traversals: "+traversals);
        return true;
    }
    void TestTeleport(int target) {
        int source=room,visited=visitedCount,money=coins;
        double health=hero.hp,x=pointerX,y=pointerY;
        if(!TryLanding(target,out var pad)) throw new Exception("No safe pad "+target);
        var (zoom,cx,cy)=FloorProjection();
        pointerX=240+Mathf.RoundToInt((pad.x-cx)*zoom);
        pointerY=169+Mathf.RoundToInt((pad.y-cy)*zoom);
        if(TryTeleport(target)) throw new Exception("Travel without map");
        keys.Add(KeyCode.Tab);
        if(MapRoomAtPointer()!=target || !TryTeleport(MapRoomAtPointer()) || keys.Contains(KeyCode.Tab))
            throw new Exception("Map target "+target);
        Advance(45);
        if(room!=source || !HeroInTransit) throw new Exception("Teleport departure");
        Advance(50);
        if(room!=target || !HeroInTransit || foes!=occupants[target] || Blocked(hero.x,hero.y,hero.r) ||
           hero.x!=pad.x || hero.y!=pad.y) throw new Exception("Teleport landing "+target);
        Advance(94);
        if(Teleporting || hero.hp!=health || coins!=money || visitedCount!=visited)
            throw new Exception("Teleport state");
        pointerX=x;pointerY=y;AimWorld();
    }
    void TestDeveloperPanel() {
        devDestination=ShopId;
        ApplyDeveloperStart();
        if(!NearShop || devDestination!=-1 || fallRemaining>0) throw new Exception("Developer shop start");
        for(int i=0;i<plan.Count;i++) {
            DeveloperWarp(i);
            if(room!=i || Blocked(hero.x,hero.y,hero.r) || foes!=occupants[i])
                throw new Exception("Developer room "+i);
        }
        DeveloperWarp(0);
        devOpen=true;
        devInvulnerable=true;
        hero.t=0;
        double hp=hero.hp;
        Hurt();
        if(hero.hp!=hp || hero.t!=0) throw new Exception("Developer invulnerability");
        DeveloperCard(Echo);
        if(!Has(Echo) || !Has(0)) throw new Exception("Developer card requirement");
        DeveloperClearRoom();
        for(int i=0;i<devEnemies.Length;i++) {
            DeveloperSpawn(i);
            if(foes.Count!=1 || foes[0].type!=i || Blocked(foes[0].x,foes[0].y,foes[0].r))
                throw new Exception("Developer enemy "+i);
            StepFrame(.1f);
            if(foes[0].t!=1.25) throw new Exception("Developer pause");
            DeveloperClearRoom();
        }
        Debug.Log("PASS: developer panel, shop start, rooms, invulnerability, cards, enemies, pause");
    }
    bool TestBoss() {
        StartRun();
        if(devOpen || devInvulnerable || Has(Echo)) throw new Exception("Developer reset");
        Warp(bossRoom);
        var boss=foes.Single(e=>e.type==Speaker);
        if(boss.max!=SpeakerHealth || boss.max<=1040 || speakerArt.height!=88*6)
            throw new Exception("Speaker health or atlas");
        for(int phase=0;phase<3;phase++) {
            if(phase>0) boss.hp=boss.max*(3-phase)/3;
            EnemyTick(boss,.01);
            var fight=boss.speaker;
            if(fight.phase!=phase+1 || fight.hot!=(phase>=1)) throw new Exception("Speaker phase "+phase);
            if(phase>0) {
                if(VisibleBar(boss)>.01 || fight.refill<=0) throw new Exception("New bar failed to empty");
                double stored=boss.hp;
                DealDamage(boss,10000);
                if(boss.hp!=stored) throw new Exception("Refilling bar consumed by damage");
                for(int j=0;j<105;j++) EnemyTick(boss,1.0/120);
                if(VisibleBar(boss)!=1 || fight.refill>0) throw new Exception("Bar refill");
            }
            var sequence=phase==2?new[]{Track.Stereo,Track.Dogs,Track.Bass,Track.Steam,Track.Spiral,Track.Rush}:
                new[]{Track.Dogs,Track.Bass,Track.Steam,Track.Spiral,Track.Rush};
            foreach(Track track in sequence) {
                if(fight.track!=track) throw new Exception("Attack order "+track);
                boss.t=WarningTime+.001;
                shots.Clear();vents.Clear();
                EnemyTick(boss,.01);
                if(!fight.warned || shots.Count!=0 || fight.dash>0) return false;
                if(track==Track.Steam && vents.Count!=(phase==0?3:5)) return false;
                boss.t=.001;EnemyTick(boss,.01);
                if(track==Track.Rush && fight.dash<=0) return false;
                for(int frame=0;frame<300 && fight.track==track;frame++) EnemyTick(boss,1.0/120);
                if(fight.track==track) throw new Exception("Stuck pattern "+track);
                if(track==Track.Dogs && (shots.Count!=(2+phase)*Hound.points.Length || shots.Any(p=>p.dog==null)))
                    throw new Exception("Dog volley");
                if(track==Track.Bass && shots.Count!=(phase==0?28:phase==1?54:80)) return false;
                if(track==Track.Spiral && shots.Count!=30+phase*12) return false;
                if(track==Track.Stereo && shots.Count!=60) throw new Exception("Stereo volley");
            }
        }
        Debug.Log("PASS: speaker health, three phases, intact dogs and stereo volley");
        return true;
    }
    void TestBreakage() {
        var node=plan[entryRoom];
        if(!fragments || !scorch || !Resources.Load<Shader>("Waystone") || node.debris.Count!=0 ||
           node.scorches.Count!=0) throw new Exception("Effects reset");
        var keg=furniture.First(p=>p.art==barrel && InRoom(p.area,entryRoom));
        var c=keg.area.center;
        var point=new Body(c.x,c.y-24);
        Blast(point,32,12,0,0,.4,-Math.PI/2);
        if(!furniture.Contains(keg)) throw new Exception("Hit behind attacker");
        Blast(point,32,12,0,0,.4,Math.PI/2);
        if(furniture.Contains(keg) || Blocked(c.x,c.y,6) || node.debris.Count==0)
            throw new Exception("Broken barrel blocked movement");
        ExplosionMarks(point);
        int count=node.debris.Count;
        if(node.scorches.Count!=1 || count<12) throw new Exception("Blast marks");
        var o=origins[entryRoom];
        pointerX=480;pointerY=169;
        TrackRoom(1);
        if(CameraX+ExtraX!=o.x+18 || mouse.x!=480+CameraX+ExtraX) throw new Exception("Camera lead");
        pointerX=0;TrackRoom(1);
        if(CameraX+ExtraX!=o.x-18 || mouse.x!=CameraX+ExtraX) throw new Exception("Camera reversal");
        pointerX=double.NaN;
        Change(Mode.Pause);
        ActivateItem(2);
        if(menuPage!=MenuPage.Settings || ItemText(ItemCount-1)!="НАЗАД" ||
            ItemText(2).Any(c=>c!=' ' && !PauseGlyphs.Contains(c)))
            throw new Exception("Pause sound control");
        ActivateItem(ItemCount-1);
        if(menuPage!=MenuPage.Main || mode!=Mode.Pause || menuIndex!=2) throw new Exception("Pause settings");
        ActivateItem(4);
        if(menuPage!=MenuPage.Restart) throw new Exception("Bath restart confirmation");
        ActivateItem(1);
        ActivateItem(0);
        Warp(0);
        if(node.debris.Count!=count || node.scorches.Count!=1 || plan[0].debris.Count!=0)
            throw new Exception("Debris did not stay in room");
    }
    void TestMapIcons() {
        var pos=(hero.x,hero.y);
        bool Stall(Color32 c)=>c.r==51 && c.g==233 && c.b==189;
        bool Skull(Color32 c)=>c.r==255 && c.g==104 && c.b==96;
        bool Chest(Color32 c)=>c.r==143 && c.g==76 && c.b==45;
        int shop=plan.FindIndex(n=>n.type==ShopId);
        int neighbor=plan[shop].links[0];
        hero.x=origins[neighbor].x+240; hero.y=origins[neighbor].y+135;
        foreach(bool full in new[]{false,true}) {
            var pixels=full?floorPixels:miniPixels;
            void Paint()=>PaintMap(pixels,full?480:MiniWidth,full?338:MiniHeight,full);
            Paint();
            if(pixels.Any(Stall)) throw new Exception("Shop revealed without a visited neighbor");
            plan[neighbor].visited=true;
            Paint();
            if(!pixels.Any(Stall) || plan[shop].visited || ActivePad(shop))
                throw new Exception("Shop discovery changed travel or missing stall");
            plan[neighbor].visited=false;
        }
        foreach(int type in new[]{TreasureId,BossId,ShopId}) {
            int i=plan.FindIndex(n=>n.type==type);
            hero.x=origins[i].x+240;hero.y=origins[i].y+135;
            var n=plan[i];
            plan[n.links[0]].visited=true;
            PaintMap(miniPixels,MiniWidth,MiniHeight,false);
            if(miniPixels.Any(Skull) || miniPixels.Any(Chest)) throw new Exception("Unexplored treasure or boss revealed");
            plan[n.links[0]].visited=false;
            n.visited=true;
            PaintMap(miniPixels,MiniWidth,MiniHeight,false);
            if(type==BossId && !miniPixels.Any(Skull) || type==ShopId && !miniPixels.Any(Stall) ||
               type==TreasureId && !miniPixels.Any(Chest)) throw new Exception("Missing special room marker");
            if(type==TreasureId) {
                n.opened=true;
                PaintMap(miniPixels,MiniWidth,MiniHeight,false);
                if(!miniPixels.Any(Chest)) throw new Exception("Opened treasure marker missing");
                n.opened=false;
            }
            n.visited=false;
        }
        (hero.x,hero.y)=pos;
    }
    void TestRoomFog() {
        var oldAreas=furniture.Select(p=>p.area).ToArray();
        VaryDecor();
        if(!oldAreas.SequenceEqual(furniture.Select(p=>p.area)) ||
           !furniture.Any(p=>p.variant && InRoom(p.area,entryRoom)))
            throw new Exception("Decor changed the layout or no entry variants");
        PaintMap(miniPixels,MiniWidth,MiniHeight,false);
        bool Question(Color32 c)=>c.r==255 && c.g==150 && c.b==84;
        if(!miniPixels.Any(Question) || miniPixels.Any(c=>c.r==39 && c.g==59) ||
           !miniPixels.Any(c=>c.r==255 && c.g==195))
            throw new Exception("Map should show player and an unknown exit only");
        if(!waystone || !doorLeaves || !sideLeaves) throw new Exception("Travel textures");
        foreach(int type in new[]{Green,Blue,Bacon}) {
            Array.Clear(radiance,0,radiance.Length);
            ProjectileLight(CameraX+101,CameraY+67,type);
            var spot=radiance[50*LightWidth+50];
            if(spot.r<=spot.g || spot.r>24 || radiance[50*LightWidth+55].r!=0)
                throw new Exception("Crouton glow too bright or wide");
        }
        Array.Clear(radiance,0,radiance.Length);
        FireLight(doors[entryRoom][0],true);
        if(!radiance.Any(c=>c.r>100 && c.r>c.g)) throw new Exception("Lantern light");
        Color32 Light(Vector2 p) => visibility[(int)(p.y+FogMargin)/FogStep*fogWidth+(int)(p.x+FogMargin)/FogStep];
        var near=doors[entryRoom][0].center;
        var far=doors[0][plan[0].links.IndexOf(entryRoom)].center;
        var inside=far+Vector2.right*120;
        if(!Resources.Load<Shader>("RoomFog") || Light(near).g<245 ||
           Light((near+far)/2).g<=Light(far).g || Light(far+Vector2.right*20).g==0 || Light(inside).g!=0)
            throw new Exception("Unexplored room or passage lighting");
        TestBreakage();
        PaintMap(floorPixels,480,338,true);
        if(!floorPixels.Any(Question) || !floorPixels.Any(c=>c.r==39 && c.g==59))
            throw new Exception("Full map missing previous room or exits");
        if(revealTime!=0 || Light(inside).r!=0 || Light(inside).g!=255 ||
           Light(near).r<245 || Light(far).g<245)
            throw new Exception("Room reveal");
    }
    bool Traverse(int from,int to) {
        hero.x=origins[from].x+240;hero.y=origins[from].y+135;
        int dx=Math.Sign(origins[to].x-origins[from].x),dy=Math.Sign(origins[to].y-origins[from].y);
        var gate=doors[from][plan[from].links.IndexOf(to)].center;
        double offset=dx==0?gate.x-hero.x:gate.y-hero.y;
        if(Shaped(from) || plan[from].type==ShopId || plan[from].HasChest || randomizeRooms && (from==bossRoom || from==transitionRoom)) {
            hero.x=gate.x-20*dx;hero.y=gate.y-20*dy;
        } else if(offset!=0) {
            keys.Add(dx==0?(offset>0?KeyCode.D:KeyCode.A):(offset>0?KeyCode.S:KeyCode.W));
            Advance((int)Math.Round(Math.Abs(offset)*120/speed));
            keys.Clear();
        }
        keys.Add(dx>0?KeyCode.D:dx<0?KeyCode.A:dy>0?KeyCode.S:KeyCode.W);
        bool explored=plan[to].visited;
        var far=doors[to][plan[to].links.IndexOf(from)].center;
        bool crossed=false;
        for(int t=0;t<760 && room==from;t++) {
            if(plan[to].visited!=explored) throw new Exception("Room revealed before entry");
            if(Math.Abs(hero.x-far.x)+Math.Abs(hero.y-far.y)<12) crossed=true;
            double x=hero.x,y=hero.y;
            TickGame(1.0/120);
            if(Math.Abs(x-hero.x)+Math.Abs(y-hero.y)>2) return false;
        }
        keys.Clear();
        if(!crossed || !plan[to].visited || (explored ? revealTime==0 : revealTime>0))
            throw new Exception($"Passage visibility {from} -> {to}");
        if(room!=to) Debug.Log("Blocked "+from+" to "+to+" at "+hero.x+" "+hero.y);
        return room==to;
    }
    // The test runner dodges imminent impacts, with the same roll distance,
    // collision checks, cooldown and single meal as a normal run.
    bool DodgeIncoming(Body target) {
        if(rollDelay>0 || roll>0) return false;
        bool threat=shots.Any(b=>hero.Dist(b)<24 && (b.dog==null || b.anim>.18))
            || missiles.Any(m=>hero.Dist(m)<(m.type==Bacon?21:34) && (m.type==Bacon || m.t-m.age<.14))
            || vents.Any(v=>v.t<.15 && hero.Dist(v)<v.r+4)
            || foes.Any(e=>e.type==Lemon && e.fuse>0 && e.fuse<.14 ||
                (e.type==Speaker || e.type==Runner || e.snack?.dash>0) && e.Dist(hero)<e.r+hero.r+4);
        if(!threat) return false;
        double best=-999;
        int mx=0,my=0;
        for(int dx=-1;dx<=1;dx++) for(int dy=-1;dy<=1;dy++) {
            if(dx==0 && dy==0) continue;
            var p=new Body(hero.x,hero.y);
            double a=Math.Atan2(dy,dx);
            for(int j=0;j<19;j++) {
                p.Move(a,4);
                if(Blocked(p.x,p.y,hero.r)) {p.Move(a,-4);break;}
            }
            double score=-Math.Abs(p.Dist(target)-36)-Math.Max(0,55-p.Dist(hero));
            foreach(var b in shots) if(p.Dist(b)<30) score-=4;
            foreach(var e in foes) if(p.Dist(e)<e.r+hero.r+5) score-=50;
            if(score>best) { best=score;mx=dx;my=dy; }
        }
        keys.Clear();
        if(mx!=0) keys.Add(mx>0?KeyCode.D:KeyCode.A);
        if(my!=0) keys.Add(my>0?KeyCode.S:KeyCode.W);
        Roll();
        return true;
    }

    bool TestRoute() {
        StartRun();
        var entry=origins[entryRoom];
        if(!artem ||
           Blocked(hero.x,hero.y,hero.r) || !Blocked(entry.x+440,entry.y+100,1) ||
           !Blocked(entry.x+200,entry.y+60,1) || !Blocked(entry.x+151,entry.y+185,1)) throw new Exception("Entry room");
        if(!Blocked(entry.x+285,entry.y+172,hero.r) || Blocked(entry.x+285,entry.y+135,hero.r))
            throw new Exception("Entry table or aisle");
        if(!Traverse(entryRoom,0) || visitedCount!=2) return false;
        var path=PathTo(bossRoom);
        for(int index=0;index<path.Count;index++) {
            int i=path[index];
            if(room!=i || mode!=Mode.Play) return false;
            for(int t=0;t<7200 && (DoorsLocked(room) || mode==Mode.Level);t++) {
                if(mode==Mode.Level) {
                    if(choices.Distinct().Count()!=3) return false;
                    double time=cd[1]; TickGame(.1);
                    if(cd[1]!=time) return false;
                    int unlock=Array.FindIndex(choices,id=>id<2);
                    int preferred=Array.FindIndex(choices,id=>id==Armor || id==9 || id==6 || id==Crust);
                    if(preferred<0) preferred=Array.FindIndex(choices,IsTraining);
                    Choose(Math.Max(0,unlock>=0?unlock:preferred)); continue;
                }
                if(mode!=Mode.Play) return false;
                if(foes.Count==0) { keys.Clear(); firing=false; TickGame(1.0/120); continue; }
                var target=foes.OrderBy(e=>hero.Dist(e)).First();
                mouse.x=target.x; mouse.y=target.y;
                keys.Clear();
                if(DodgeIncoming(target)) {TickGame(1.0/120);continue;}
                if(hero.Dist(target)>30 || !ClearLine(hero,target,4)) {
                    double direction=Chase(hero,target);
                    double x=Math.Cos(direction), y=Math.Sin(direction);
                    // Slide around furniture when the main axis is blocked at a shallow angle.
                    if(Math.Abs(x)>.32 || Blocked(hero.x,hero.y+Math.Sign(y),hero.r))
                        keys.Add(x>0?KeyCode.D:KeyCode.A);
                    if(Math.Abs(y)>.32 || Blocked(hero.x+Math.Sign(x),hero.y,hero.r))
                        keys.Add(y>0?KeyCode.S:KeyCode.W);
                }
                firing=true;
                if(hero.Dist(target)<68) Attack(1);
                Attack(2); Attack(3);
                TickGame(1.0/120);
            }
            if(foes.Count>0) {
                Debug.Log($"Combat timeout {room}: hero {hero.x},{hero.y} target {foes[0].x},{foes[0].y} hp {foes[0].hp} cards {string.Join(",",owned)}");
                return false;
            }
            keys.Clear(); firing=false; Advance(120);
            if(i!=bossRoom) {if(!Traverse(i,path[index+1])) return false;}
            else {
                if(!Traverse(i,transitionRoom)) return false;
                Press(KeyCode.E); keys.Clear();
                if(mode!=Mode.Play) return false;
                keys.Add(KeyCode.D); Advance(600); keys.Clear();
                if(!NearExit || mode!=Mode.Play) throw new Exception($"Exit {exitDoor} hero {hero.x},{hero.y}");
                Press(KeyCode.Return);
                if(mode!=Mode.Play) return false;
                Press(KeyCode.E);
            }
        }
        return mode==Mode.Play && InApartment && room==entryRoom && floorNumber==2 && !mealUsed && level>=4 && visitedCount==1;
    }
    void TestCards() {
        if(!stock || stock.width!=24*shopCards.Length || stock.height!=24 || stock.filterMode!=FilterMode.Point ||
           Resources.Load<Texture2D>("CardIcons").width!=24*cards.Length ||
           Resources.Load<Texture2D>("CardFrames").width!=144*4 || rarityNames.Length!=5 ||
           Resources.Load<Texture2D>("InterfaceFont").width!=6*InterfaceGlyphs.Length)
            throw new Exception("Card art or font atlas mismatch");
        foreach(var card in cards) {
            if(WrapText(card.title,13).Length>2 || WrapText(card.text,20).Length>4 ||
               (card.title+card.text).Any(c=>c!=' ' && !InterfaceGlyphs.Contains(c)))
                throw new Exception("Card text does not fit: "+card.title);
        }
        var oldRandom=rng;
        rng=new Random(483);
        var offered=new HashSet<int>();
        for(int n=0;n<2000;n++) {
            owned.Clear();
            if(n%2==0) owned.Add(0);
            if(n%3==0) owned.Add(1);
            OfferCards();
            if(choices.Distinct().Count()!=3 ||
               choices.Count(IsTraining)!=1 || choices.Any(i=>!IsTraining(i) && (Has(i) || (cards[i].requires>=0 && !Has(cards[i].requires)))) ||
               ((!Has(0)||!Has(1)) && choices.All(i=>i>1))) throw new Exception("Card offer");
            offered.UnionWith(choices.Where(i=>!IsTraining(i)));
        }
        if(offered.Count!=cards.Length) throw new Exception("Unreachable card");
        owned.Clear(); Change(Mode.Play);
        var e=Dummy(25);
        TakeCard(2); TakeCard(0); TakeCard(1);
        choices=new[]{Sweep,Echo,Venom}; PrepareWeaponBonuses(false); upgradePoints=1; Change(Mode.Level);
        pointerY=130;
        foreach(int x in new[]{70,222,374}) {
            pointerX=x;
            PrimaryClick();
            if(mode!=Mode.Level || upgradePoints!=1 || choices.Any(Has))
                throw new Exception("Mouse selected a level card");
        }
        pointerX=double.NaN;
        Press(KeyCode.Alpha1);
        if(!Has(Sweep) || mode!=Mode.Play || upgradePoints!=0) throw new Exception("Level card keyboard selection");
        if(WeaponRank!=1) throw new Exception("Hero perk incorrectly trained a weapon");
        ResetWeapons();
        TakeCard(3); TakeCard(Knuckles);
        Attack(1); ResolveHits(.11);
        if(Math.Abs(e.hp-940.8)>.001) throw new Exception("Sweep");
        Swing(HitKind.Punch); ResolveHits(.1);
        if(Math.Abs(e.hp-854.4)>.001) throw new Exception("Knockout");
        e=Dummy(25);
        TakeCard(QuickRoll); TakeCard(Landing);
        Land();
        if(e.hp!=976 || e.stun!=.6 || RollDelay!=.55) throw new Exception("Landing");
        e=Dummy(25);
        TakeCard(4); TakeCard(Echo);
        Attack(2);ResolveHits(.49);ResolveHits(.41);
        if(e.hp!=856) throw new Exception("Echo");
        e=Dummy(25);
        TakeCard(Crust); TakeCard(5);TakeCard(Hotfix);TakeCard(Pepper);
        mealUsed=false; cd[2]=5; Attack(3);
        if(shield!=2 || hero.hp!=4 || cd[2]!=0 || pepperTime!=6) throw new Exception("Meal");
        TakeCard(Armor);TakeCard(Rage);Hurt();
        if(shield!=1 || hero.hp!=4 || e.hp!=932.5) throw new Exception("Shield");
        pepperTime=0;
        e=Dummy(25); TakeCard(Venom); TakeCard(Catalyst);
        Attack(0); ResolveHits(.1);
        if(e.poison!=3) throw new Exception("Poison");
        var victim=new Body(hero.x+20,hero.y){hp=0,poison=1};
        foes.Add(victim); Advance(1);
        if(e.poison!=4) throw new Exception("Spread");
        TakeCard(Toxin);TakeCard(Fumes); Land();
        if(e.poison!=6) throw new Exception("Fumes");
        e=Dummy(25);TakeCard(Combo);TakeCard(Parry);
        shots.Add(new Bullet(hero,0,1));
        for(int j=0;j<3;j++){Swing(HitKind.Jab); ResolveHits(.1);}
        if(shots.Count!=0 || comboCount!=3 || !pairs.All(p=>Paired(p.a))) throw new Exception("Combo");
        TestBuildView();
        pointerX=double.NaN;
        rng=oldRandom;
        Debug.Log($"Cards: {offered.Count}, offers: 2000, pairs: {pairs.Length}");
    }
    void TestBuildView() {
        TakeCard(6);TakeCard(6);TakeCard(7);TakeCard(8);TakeCard(9);
        items.UnionWith(new[]{0,1,2});
        Change(Mode.Pause);
        MoveSelection(1);
        if(ItemText(menuIndex)!="МОИ УЛУЧШЕНИЯ") throw new Exception("Pause build button");
        ActivateItem(menuIndex);
        int total=cards.Length+shopCards.Length;
        if(mode!=Mode.Build || buildCards.Count!=total || buildCards.Distinct().Count()!=total ||
           buildIndex!=0 || total>BuildColumns*BuildRows) throw new Exception("Incomplete build");
        var state=(hero.hp,hero.max,damage,coins,fireClock,stacks[0]);
        for(int i=0;i<total;i++) {
            if(buildIndex!=i || BuildSlot(i).xMax>=284 || BuildSlot(i).yMax>=280)
                throw new Exception("Grid navigation or clipping");
            var (id,shop)=buildCards[i];
            if(shop?!items.Contains(id):!Repeatable(id) && !Has(id)) throw new Exception("Unowned upgrade");
            if(!shop && Paired(id)) {
                if(buildPartnerIndex<0 || buildCards[buildPartnerIndex]!=(Partner(id),false))
                    throw new Exception("Wrong synergy partner highlighted");
            } else if(buildPartnerIndex!=-1) throw new Exception("Stale synergy highlight");
            if(!shop && Repeatable(id) && buildDetail.note!="УР. "+stacks[id-6])
                throw new Exception("Wrong stat level");
            if(shop && buildDetail.text!=shopCards[id].text ||
               !shop && string.Join(" ",buildDetail.title)!=cards[id].title.ToUpperInvariant() ||
               (buildBonus!=null)!=(!shop && Paired(id))) throw new Exception("Wrong build detail");
            Press(KeyCode.Alpha1);PrimaryClick();Advance(2);
            Press(KeyCode.RightArrow);
        }
        if(buildIndex!=0 || (hero.hp,hero.max,damage,coins,fireClock,stacks[0])!=state)
            throw new Exception("Build should be read-only and pause combat");
        Press(KeyCode.A);
        if(buildIndex!=total-1) throw new Exception("Build last item");
        Press(KeyCode.W); Press(KeyCode.DownArrow);
        if(buildIndex!=total-1) throw new Exception("Build vertical navigation");
        InspectBuildAt(BuildSlot(0).center);
        if(buildIndex!=0) throw new Exception("Build pointer");
        InspectBuildAt(BuildSlot(total-1).center);
        InspectBuildAt(BuildSlot(total).center);
        if(buildIndex!=total-1 || buildDetail.text!=shopCards[2].text) throw new Exception("Shop item inspection");
        Press(KeyCode.Escape);
        if(mode!=Mode.Pause || menuIndex!=PauseBuildIndex) throw new Exception("Build return to pause");
        ActivateItem(0);
        Press(KeyCode.B);
        if(mode!=Mode.Build || buildIndex!=0) throw new Exception("Build shortcut");
        Press(KeyCode.B);
        if(mode!=Mode.Play) throw new Exception("Build return to play");
        Debug.Log($"PASS: pause grid, {total} upgrades including purchases, stacks, pointer and keyboard");
    }
    int RewardCount => owned.Count+stacks.Sum()+items.Count+weaponRanks.Sum();

    void TestWeapons() {
        var oldRandom=rng;
        rng=new Random(731);
        StartRun();
        fallRemaining=0;
        CycleWeapon(1);
        if(weapon!=Weapon.Cane || WeaponRank!=1 || weaponRanks.Sum()!=1 || !WeaponIcon(0))
            throw new Exception("Starting weapon");
        Press(KeyCode.B); Press(KeyCode.Tab);
        if(!weaponTab || BuildCount!=1 || buildIndex!=0 || buildWeapons[0]!=(int)weapon)
            throw new Exception("Weapon inventory");
        Press(KeyCode.Tab);
        if(buildTab!=BuildTab.Stats || BuildCount!=0 || buildIndex!=-1) throw new Exception("Inventory stats");
        Press(KeyCode.Tab);
        if(buildTab!=BuildTab.Cards || BuildCount!=0 || buildIndex!=-1) throw new Exception("Inventory tab state");
        Press(KeyCode.B);
        Warp(0);
        var target=Dummy(25);
        Attack(0); ResolveHits(.1);
        if(target.hp!=988) throw new Exception("Starting cane damage");
        xp=Need; CheckLevel();
        Press(KeyCode.Escape); Press(KeyCode.U); Press(KeyCode.Alpha4);
        pointerY=308;
        foreach(int x in new[]{80,385}) { pointerX=x; PrimaryClick(); }
        pointerX=double.NaN;
        if(mode!=Mode.Level || WeaponRank!=1 || upgradePoints!=1)
            throw new Exception("Deferral or removed upgrade control");
        choices=new[]{6,2,TrainingCard};PrepareWeaponBonuses(false);
        Press(KeyCode.Alpha1);
        if(WeaponRank!=1 || damage!=BaseDamage+5 || upgradePoints!=0) throw new Exception("Hero card spent a weapon level");
        xp=Need;CheckLevel();
        choices=new[]{TrainingCard,2,7};PrepareWeaponBonuses(false);
        offeredStats[0]=new[]{GunStat.Damage};
        Press(KeyCode.Alpha1);
        target=Dummy(25);
        Attack(0); ResolveHits(.1);
        if(mode!=Mode.Play || upgradePoints!=0 || Math.Abs(target.hp-981.2)>.001 || WeaponRank!=2)
            throw new Exception("Strength and weapon training");
        TakeCard(1);
        Attack(3);
        if(hero.hp!=3.5 || !mealUsed) throw new Exception("Character skill changed with weapon");
        Warp(plan.FindIndex(n=>n.type==ShopId));
        hero.x=merchant.x+38;
        int stockId=shopGun;
        coins=GunPrice*2; Press(KeyCode.E); Press(KeyCode.Alpha4);
        if(!NearShop || mode!=Mode.Shop || shopGun<=0 || !HasShopGun || WeaponRank!=2 || coins!=GunPrice*2)
            throw new Exception("Remote purchase from the counter");
        Press(KeyCode.Escape); hero.x=merchant.x-38; Press(KeyCode.E);
        if(mode!=Mode.Shop || shopGun!=stockId) throw new Exception("Shop restocked on re-entry");
        Press(KeyCode.Escape);
        void WalkUp(Stock item) {
            var p=Stand(item);
            if((p.x<merchant.x)!=(item==Stock.Heart) || !Blocked(p.x,p.y-5,1)) throw new Exception("Misplaced stand "+item);
            hero.x=p.x;hero.y=p.y+13;
            if(Blocked(hero.x,hero.y,hero.r) || NearbyStock!=item) throw new Exception("Unreachable stand "+item);
        }
        WalkUp(Stock.Gun);
        coins=GunPrice-1;Press(KeyCode.E);
        if(!HasShopGun || coins!=GunPrice-1 || mode!=Mode.Play) throw new Exception("Unfunded stand purchase");
        coins=2*GunPrice;
        Press(KeyCode.E);Press(KeyCode.E);
        if(HasShopGun || (int)weapon!=stockId || WeaponRank!=1 || coins!=GunPrice || items.Count!=0 || weaponRanks[0]!=2)
            throw new Exception("Buying a gun should never buy ranks");
        WalkUp(Stock.Heart);
        hero.hp=hero.max;
        Press(KeyCode.E);
        if(heartSold || coins!=GunPrice) throw new Exception("Full health consumed the heart");
        hero.hp-=1.5;
        Press(KeyCode.E);Press(KeyCode.E);
        if(!heartSold || coins!=GunPrice-HeartPrice || hero.hp!=hero.max-.5 || mode!=Mode.Play)
            throw new Exception("Heart price, healing or duplicate purchase");
        Debug.Log("PASS: Manakov stands, proximity and funds, one gun and one full heart per floor");
        Array.Fill(weaponRanks,MaxWeaponRank);
        for(int i=0;i<100;i++) if(RollLoot().kind==LootKind.Weapon)
            throw new Exception("Maxed weapon dropped");
        StartRun();
        if(WeaponRank!=1 || plan.Any(n=>n.loot!=null)) throw new Exception("Weapon reset");
        var kinds=new HashSet<LootKind>();
        for(int i=0;i<200;i++) kinds.Add(RollLoot().kind);
        if(kinds.Count!=3) throw new Exception("Missing chest reward type");
        var roomsWithChests=Enumerable.Range(0,plan.Count).Where(i=>plan[i].type==TreasureId).ToArray();
        Warp(roomsWithChests[0]);
        int before=RewardCount;
        Press(KeyCode.E);
        var drop=plan[room].loot;
        if(mode!=Mode.Play || drop==null || RewardCount!=before || drop.Position(0)!=drop.start ||
           drop.Position(LootRiseTime).y>=drop.start.y || drop.Position(LootDuration)!=drop.landing ||
           Blocked(drop.landing.x,drop.landing.y,hero.r) || string.IsNullOrEmpty(drop.name) || drop.description.Length==0)
            throw new Exception("Chest trajectory or missing description");
        hero.x=drop.landing.x;hero.y=drop.landing.y;
        Advance(90); Press(KeyCode.E);
        if(NearLoot || RewardCount!=before) throw new Exception("Loot taken midair");
        Advance(160);
        if(!NearLoot || RewardCount!=before) throw new Exception("Loot auto-collected");
        Warp(roomsWithChests[1]); Press(KeyCode.E);
        var other=plan[room].loot;
        Warp(roomsWithChests[0]); Press(KeyCode.E);
        if(other==null || plan[room].loot!=drop || NearLoot || RewardCount!=before)
            throw new Exception("Floor loot lost between rooms or picked up from afar");
        hero.x=drop.landing.x;hero.y=drop.landing.y;
        Press(KeyCode.E); Press(KeyCode.E);
        if(NearLoot || RewardCount!=before+1 || plan[room].loot!=null || plan[roomsWithChests[1]].loot!=other)
            throw new Exception("Expected exactly one manual pickup");
        StartRun();
        if(plan.Any(n=>n.loot!=null)) throw new Exception("Floor loot survived restart");
        TestWaves();
        TestDisplaySizes();
        rng=oldRandom;
        Debug.Log("PASS: cane, inventory tabs, persistent ground loot, manual pickup, weapon cards and counter, waves and screen sizes");
    }

    void TestWaves() {
        int target=-1;
        for(int run=0;run<8 && target<0;run++) {
            StartRun();
            target=plan.FindIndex(n=>n.wave!=null);
        }
        if(target<1 || plan.Any(n=>n.type>=ShopId && n.wave!=null))
            throw new Exception("Wave room selection");
        DeveloperWarp(target);
        level=50;
        int first=foes.Count;
        foreach(var enemy in foes) enemy.hp=0;
        TickGame(.01);
        var node=plan[room];
        if(node.waveTimer<=0 || Cleared(room) || !DoorsLocked(room) || foes.Count!=0 || xp!=first)
            throw new Exception("Wave warning or early room reward");
        var marked=node.wave.Select(e=>(e.x,e.y)).ToArray();
        keys.Add(KeyCode.Tab); Advance(200); keys.Clear();
        if(node.waveTimer!=WaveWarning || CanTravel) throw new Exception("Wave pause");
        Advance(150);
        if(foes.Count!=0 || node.waveTimer<=0 || node.charge!=0) throw new Exception("Early wave");
        Advance(15);
        if(!foes.Select(e=>(e.x,e.y)).SequenceEqual(marked) || node.waveTimer!=0 || node.wave!=null)
            throw new Exception("Spawn did not match marks");
        foreach(var enemy in foes) enemy.hp=0;
        TickGame(.01);
        if(DoorsLocked(room) || !Cleared(room) || xp!=first+marked.Length+2)
            throw new Exception("Second wave not cleared exactly once");
    }

    void TestDisplaySizes() {
        pointerX=240;pointerY=169;AimWorld();
        var aim=(mouse.x,mouse.y);
        foreach(var (w,h) in new[]{(1920,1080),(3440,1440),(1280,1024),(960,676)}) {
            ResizeWorld(w,h); AimWorld();
            float zoom=Mathf.Min(w/480f,h/338f);
            if(ViewWidth*zoom<w-.01f || ViewHeight*zoom<h-.01f ||
               radiance.Length!=LightWidth*LightHeight || aim!=(mouse.x,mouse.y))
                throw new Exception("Display size or aim "+w+"x"+h);
        }
        pointerX=double.NaN;
    }
    void TestDeferredUpgrades() {
        var oldRandom=rng;
        rng=new Random(731);
        StartRun();
        Press(KeyCode.U);
        if(mode!=Mode.Play) throw new Exception("Upgrades without points");
        xp=Need; CheckLevel();
        var saved=choices.ToArray();
        Press(KeyCode.Escape);
        if(mode!=Mode.Play || upgradePoints!=1 || owned.Count!=0 || stacks.Sum()!=0)
            throw new Exception("Deferring spent a point");
        Press(KeyCode.U);
        if(mode!=Mode.Level || !choices.SequenceEqual(saved)) throw new Exception("Reopening rerolled cards");
        Press(KeyCode.Escape);
        xp=Need+(Need+1)+1; CheckLevel();
        if(level!=4 || xp!=1 || upgradePoints!=3 || !choices.SequenceEqual(saved))
            throw new Exception("Banked levels or leftover XP");
        Press(KeyCode.Escape);

        Warp(plan.FindIndex(n=>n.type==TreasureId));
        int skill=Array.FindIndex(saved,id=>id<2);
        int seed=0;
        do {
            if(++seed>3000) throw new Exception("Unreachable skill in chest");
            rng=new Random(seed);
        } while(RollLoot()!=(LootKind.Card,saved[skill]));
        rng=new Random(seed);
        Interact();
        var drop=plan[room].loot;
        if(Has(saved[skill])) throw new Exception("Chest granted a card before pickup");
        Advance(235);
        hero.x=drop.landing.x;hero.y=drop.landing.y;
        Press(KeyCode.E);
        if(mode!=Mode.Play || upgradePoints!=3 || !Has(saved[skill]) || !plan[room].opened)
            throw new Exception("Chest affected deferred points");
        Press(KeyCode.U);
        if(mode!=Mode.Level || choices.Any(Has) || choices.Distinct().Count()!=3 ||
           !choices.Contains(1-saved[skill]) || choices.Where((id,i)=>i!=skill && id!=saved[i]).Any())
            throw new Exception("Invalid saved offer after chest");
        Press(KeyCode.Alpha1);
        if(mode!=Mode.Level || upgradePoints!=2) throw new Exception("Expected next upgrade");
        Press(KeyCode.Escape);
        Press(KeyCode.U);
        Press(KeyCode.Alpha2);
        Press(KeyCode.Alpha3);
        Press(KeyCode.U);
        if(mode!=Mode.Play || upgradePoints!=0 || owned.Count+stacks.Sum()>4 ||
           owned.Count+stacks.Sum()+WeaponRank-1<4)
            throw new Exception("Incorrect point cost");
        xp=Need; CheckLevel();
        Press(KeyCode.Escape);
        rng=oldRandom;
        Debug.Log("PASS: deferred upgrades, multiple levels, chest overlap and spending");
    }
    bool TestReset() {
        StartRun();
        if(hero.hp!=4 || hero.max!=4 || level!=1 || upgradePoints!=0 || deferredChoices!=null || coins!=0 || items.Count!=0 || owned.Count!=0) return false;
        if(shield!=0 || comboCount!=0 || pepperTime!=0 || stacks.Any(n=>n!=0)) return false;
        Press(KeyCode.B);
        Press(KeyCode.LeftArrow);
        if(mode!=Mode.Build || buildCards.Count!=0 || buildIndex!=-1 || buildPartnerIndex!=-1) return false;
        Press(KeyCode.Escape);
        // The shop's item 2 cannot pair with Sweep in place of the long cane.
        owned.Add(Sweep); items.Add(2);
        Press(KeyCode.B);
        if(buildPartnerIndex!=-1 || buildBonus!=null) throw new Exception("Missing partner highlighted");
        Press(KeyCode.B);
        owned.Add(2);
        Press(KeyCode.B);
        InspectBuildAt(BuildSlot(1).center);
        if(buildPartnerIndex!=0) throw new Exception("Pointer did not highlight the owned partner");
        InspectBuildAt(BuildSlot(2).center);
        if(buildPartnerIndex!=-1) throw new Exception("Shop item highlighted a false partner");
        Press(KeyCode.B);
        items.Clear();
        for(int i=0;i<cards.Length;i++) if(!Repeatable(i)) owned.Add(i);
        xp=Need; CheckLevel();
        return choices.Count(IsTraining)==1 && choices.Where(i=>!IsTraining(i)).All(Repeatable);
    }
}
