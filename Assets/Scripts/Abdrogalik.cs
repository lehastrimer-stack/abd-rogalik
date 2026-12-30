using System;
using UnityEngine;
using Random = System.Random;
using System.Collections.Generic;

using System.Linq;
using UnityEngine.SceneManagement;

public partial class Abdrogalik : MonoBehaviour {
    [System.Serializable]
    class Body {
        public double x,y,r,hp,max,t,angle,speed,poison,stun,fuse,flash;
        public double anim,cast,marked,chilled,scorched,discoUntil,magnetized,exposed;
        public int heat;
        public double flinchAngle,flinchStrength,tickFlash;
        public int facing,burst,type,pattern,frost;
        public SpeakerFight speaker;
        public SnackState snack;
        [System.Runtime.Serialization.OptionalField] public OilFight oil;
        public bool fleeing;

        public Body(double x,double y,int type=0) {
            this.x=x; this.y=y; this.type=type;
            r=type switch {
                Neighbor or PinkBear=>15, Speaker=>16, SushiBox=>13, Sushi=>4, Redbox=>11,
                Sausage or WineBag or Doll or Ghost or FloorMine=>8,
                OilBoss=>18, PlaneDrone=>12, FpvDrone or Screw=>7,
                Valve or Shutter=>11, HexNut or Bolts=>9,
                _=>Giant(type)?17:type==Sprat?6:NewSnack(type)?9:6
            };
            max=hp=type switch {
                Neighbor=>NeighborHealth,Speaker=>SpeakerHealth, Hooch=>48,Green=>62,Bacon=>55,
                BaconXL=>250,OnionXL=>210,CheeseXL=>230,Sprat=>46,Medic=>38,Sunflower=>42,
                Sausage=>54,WineBag=>42,SushiBox=>82,Sushi=>8,FloorMine=>12,
                OilBoss=>OilHealth,PlaneDrone=>88,FpvDrone=>38,Valve=>96,
                Shutter=>126,HexNut=>74,Screw=>58,Bolts=>78,
                Doll=>42,PinkBear=>168,Ghost=>36,Redbox=>88,_=>36
            };
        }
        public double Dist(Body b) { return Math.Sqrt((x-b.x)*(x-b.x)+(y-b.y)*(y-b.y)); }
        public double Aim(Body b) { return Math.Atan2(b.y-y,b.x-x); }
        public void Move(double a,double d) {
            x+=Math.Cos(a)*d;
            y+=Math.Sin(a)*d;
        }
    }
    Random rng=new Random();
    readonly string[] rooms={"Предбанник","Топочная","Моечная","Комната отдыха","Купель","Лавка Манакова","Парная · Басилий","Сокровищница","Вход в баню","Переход","Тайник"};
    List<Body>[] occupants;
    List<Body> foes;
    readonly List<Bullet> shots=new List<Bullet>();
    readonly HashSet<KeyCode> keys=new HashSet<KeyCode>();
    readonly HashSet<int> owned=new HashSet<int>(), items=new HashSet<int>();
    readonly Body mouse=new Body(320,135), center=new Body(240,135);
    readonly double[] cd=new double[4];
    Body hero;
    int room,level,xp,upgradePoints,coins,damage;
    double delay,speed;
    bool firing;
    enum Mode { Pick, Yard, Play, Pause, Build, Shop, Level, Dead, Win, Menu, Trade }
    Mode mode,beforeBuild;
    int[] choices,deferredChoices;
    int Need { get {return 3+level;} }
    void Change(Mode state) {
        switch(state) {
            case Mode.Pause: if(mode!=Mode.Build) Sound(Fx.Accept); break;
            case Mode.Build: Sound(Fx.Map); break;
            case Mode.Shop: Sound(Fx.Shop,.75f); break;
            case Mode.Level: Sound(Fx.Cards,.34f); break;
            case Mode.Dead: Sound(Fx.Defeat,.68f); break;
            case Mode.Win: Sound(Fx.Victory,.52f); break;
        }
        mode=state; firing=false; charging=false; keys.Clear();
        if(state==Mode.Dead || state==Mode.Win) {
            ForgetRun();
            roll=0;
            if(state==Mode.Dead) PlayAction(artemDeath,.48,faceLeft);
            else PlayAction(artemVictory,1.2,faceLeft);
        }
        if(state==Mode.Pause) { ShowMainPage(0); SaveRun(); }
    }
    bool loading;
    static bool enteringBath;
    float fadeRemaining;
    const float FallDuration=.55f;
    float fallRemaining;
    float FallHeight {
        get {
            float t=1-fallRemaining/FallDuration;
            return Mathf.Round(210*(1-t*t));
        }
    }
    float FadeAlpha => Mathf.SmoothStep(0,1,village?(float)(entryTime-EntryWalkDuration):fadeRemaining);
    void LoadLocation(string scene) {
        if(loading) return;
        if(scene=="Village") SaveRun();
        loading=true;
        returningToYard=scene=="Village";
        enteringBath=scene=="Bath";
        SceneManager.LoadSceneAsync(scene,LoadSceneMode.Single);
    }
    const int StartingHearts=4;
    const double HalfHeart=.5;
    bool LowHealth => hero.hp<=1;

    enum Location { Bath=1, Apartment, Industrial }
    Location startingLocation,location;
    bool mealUsed;
    int floorNumber;

    void StartRun(Location start=Location.Bath,int? resumeSeed=null) {
        if(!resumeSeed.HasValue && hero!=null) ForgetRun();
        startingLocation=start;
        ResetDeveloperOptions();
        ResetWeapons();
        floorNumber=(int)start-1;
        hallDeck.Clear();
        hero=new Body(0,0){hp=StartingHearts,max=StartingHearts};
        speed=94; damage=BaseDamage; delay=cooldown[0]; level=1; xp=coins=upgradePoints=0;
        deferredChoices=null;
        chestItems.Clear();
        comboCount=shield=0; pepperTime=0; Array.Clear(stacks,0,stacks.Length);
        owned.Clear(); items.Clear();
        EnterFloor(start,resumeSeed);
    }

    // Only the layout, room effects, ammunition and per-floor charges reset here.
    void EnterFloor(Location destination=Location.Bath,int? resumeSeed=null) {
        if(savePath!=null) {
            layoutSeed=resumeSeed??rng.Next();
            rng=new Random(layoutSeed);
            nextSave=0;
        }
        floorNumber++;
        spent.Clear();
        mealUsed=false;
        pepperTime=0;
        comboCount=0;
        Array.Clear(cd,0,cd.Length);
        Array.Clear(reloadLeft,0,reloadLeft.Length);
        for(int i=1;i<rounds.Length;i++) rounds[i]=weapons[i].capacity;
        doorbell.Stop();
        flat=null;
        location=destination;
        if(destination!=Location.Bath) {
            BuildTemplateFloor();
        } else {
            PrepareLayout();
            room=entryRoom;
            fallRemaining=FallDuration;
            BuildBath();
            var spawn=Position(runSpawn,slots[0].transform.position)+origins[room];
            hero.x=spawn.x;hero.y=spawn.y;hero.t=0;
            if(floorNumber>1) {
                fadeRemaining=.6f;
                Sound(Fx.Victory,.46f);
            }
        }
        for(int i=0;i<furniture.Count;i++) furniture[i].layoutIndex=i;
        Change(Mode.Play);
    }
    void MoveBody(Body b,double angle,double step,bool jumping=false) {
        double x=b.x,y=b.y;
        b.Move(angle,step);
        if(Blocked(b.x,y,b.r,jumping)) b.x=x;
        if(Blocked(b.x,b.y,b.r,jumping)) b.y=y;
        if(b!=hero) {
            var bounds=RoomBounds(room);
            if(b.x<bounds.x+12 || b.x>bounds.xMax-12) b.x=x;
            if(b.y<bounds.y+16 || b.y>bounds.yMax-16) b.y=y;
        }
    }
    bool ClearLine(Body a,Body b,double r) {
        int count=(int)(a.Dist(b)/4);
        for(int i=1;i<=count;i++) {
            double f=i/(double)count;
            if(Blocked(a.x+(b.x-a.x)*f,a.y+(b.y-a.y)*f,r,r==0,r==0)) return false;
        }
        return true;
    }
    void CheckLevel() {
        if(xp<Need) return;
        while(xp>=Need) {
            xp-=Need;
            level++;
            upgradePoints++;
        }
        Sound(Fx.Level,.75f);
        OpenUpgrades();
    }
    void OpenUpgrades() {
        if(upgradePoints==0) return;
        OfferCards(deferredChoices);
        deferredChoices=null;
    }
    void AddHeart() { hero.hp++; hero.max++; }
    const int ShopPrice=10,GunPrice=2*ShopPrice;
    bool NearShop => plan[room].type==ShopId && merchant!=null &&
        Math.Abs(hero.x-merchant.x)<=49 && Math.Abs(hero.y-merchant.y-16)<30;
    bool NearChest => plan[room].HasChest && !plan[room].opened &&
        Math.Abs(hero.x-center.x)<38 && Math.Abs(hero.y-center.y+ChestOffset)<46;

    void GiveItem(int id) {
        items.Add(id);
        if(id==0) damage+=6;
        if(id==2) AddHeart();
    }

    void Choose(int n) {
        if(n<0 || n>=3) return;
        if(mode==Mode.Shop) {
            if(coins<ShopPrice || items.Contains(n)) { Sound(Fx.Reject); return; }
            coins-=ShopPrice;
            GiveItem(n);
            Sound(Fx.Buy,.44f);
        } else if(mode==Mode.Level && upgradePoints>0) {
            int id=choices[n];
            if(IsTraining(id)) {
                if(BonusCount(n)==0) return;
                ApplyWeaponBonuses(n);
            } else TakeCard(id);
            Sound(!IsTraining(id) && Paired(id)?Fx.Pair:Fx.Pick,.5f);
            upgradePoints--;
            if(upgradePoints>0) OpenUpgrades();
            else Change(Mode.Play);
        }
    }

    void DeferLevel() {
        deferredChoices=choices;
        Sound(Fx.Back);
        Change(Mode.Play);
    }

    void Interact() {
        if(UseFurniture() || DoorsLocked(room)) return;
        if(NearPirate) { OpenTrade();return; }
        if(NearExit) {
            if(InIndustrial) Change(Mode.Win);
            else EnterFloor(InApartment?Location.Industrial:Location.Apartment);
            return;
        }
        if(NearLoot) PickUpLoot();
        else if(NearChest) OpenChest();
        else if(!BuyNearbyStock() && NearShop) Change(Mode.Shop);
    }
    [System.Serializable]
    class Bullet : Body {
        public Hound dog;
        public int bead;
        public bool hot, bounced;
        public Bullet(Body from,double a,double velocity):base(from.x,from.y,from.type) {
            angle=a; speed=velocity; t=4;
            hot=from.speaker?.hot==true;
        }
    }
    void Hurt() {
        if(devInvulnerable || hero.t>0 || Dodging) return;
        hero.t=.72;
        Sound(shield>0?Fx.Shield:Fx.Hurt,.59f);
        if(!actionArt || actionTime>=impactTime)
            PlayAction(shield>0?artemShield:artemHurt,.24,faceLeft);
        if(shield>0) {
            shield--;
            if(Paired(Armor)) Blast(hero,100,45,18);
        } else hero.hp=Math.Max(0,hero.hp-HalfHeart);
    }
    int Down(KeyCode k) {return keys.Contains(k)?1:0;}
    double MoveSpeed=>speed*(InCream()?.58:1);
    void TickGame(double dt) {
        if(mode==Mode.Yard || mode==Mode.Pick) { YardTick(dt); return; }
        if(mode==Mode.Dead || mode==Mode.Win) { StepAnimation(dt); return; }
        if(mode!=Mode.Play || keys.Contains(KeyCode.Tab)) return;
        fireClock+=(float)dt;
        StepStrikes();
        StepShake(dt);
        TickCream(dt);
        if(Teleporting) { StepTeleport((float)dt); return; }
        StepAnimation(dt);
        StepWave(dt);
        if(mode!=Mode.Play) return;
        mapOpacity=Mathf.MoveTowards(mapOpacity,DoorsLocked(room)?0:1,4*(float)dt);
        basicLock-=dt; pepperTime=Math.Max(0,pepperTime-dt);
        ResolveHits(dt); VentTick(dt); TickFurniture(dt); TickMissiles(dt); StepGuns(dt);
        int dx=Down(KeyCode.D)-Down(KeyCode.A),dy=Down(KeyCode.S)-Down(KeyCode.W);
        double prevX=hero.x,prevY=hero.y;
        double step=RollStep(dt);
        if(step>0) {
            MoveBody(hero,rollAngle,step,true);
            CheckSecret();
            if(roll==0) { FinishJump(); Land(); }
        } else {
            if(dx!=0 || dy!=0) MoveBody(hero,Math.Atan2(dy,dx),dt*MoveSpeed);
        }
        StepStride(hero.x-prevX,hero.y-prevY,step>0);
        TrackRoom(dt);
        StepDoors((float)dt);
        if(mode!=Mode.Play) return;
        StepCoins((float)dt);
        hero.t-=dt;
        // All overlapping toxic pools share a single poison timer.
        if(poisonPools.Count>0 || poisonLeft>0) StepPoisonPools(dt);
        for(int i=0;i<4;i++) cd[i]=Math.Max(0,cd[i]-dt);
        if(firing) Attack(0);
        // A sushi box can add pieces. They get their first turn on the next tick.
        for(int i=0,count=foes.Count;i<count;i++) {
            var e=foes[i];
            e.flash=Math.Max(0,e.flash-dt);
            e.tickFlash=Math.Max(0,e.tickFlash-dt);
            e.marked=Math.Max(0,e.marked-dt);
            e.magnetized=Math.Max(0,e.magnetized-dt);
            e.exposed=Math.Max(0,e.exposed-dt);
            e.chilled=Math.Max(0,e.chilled-dt);
            if(e.chilled<=0) e.frost=0;
            double beforeBurn=e.hp;
            if(e.scorched>0) {
                DealDamage(e,18*Math.Min(e.scorched,dt));
                e.scorched-=dt;
            }
            e.stun-=dt;
            if(e.poison>0) {
                e.poison-=dt;
                DealDamage(e,PoisonDamage*dt);
            }
            if(e.hp<beforeBurn && e.tickFlash<=0 && e.flash==0) {
                e.tickFlash=.31;e.flash=.048;
            }
            if(e.hp<=0) continue;
            if(e.oil!=null) TickOilJets(e.oil,dt);
            if(e.stun>0) continue;
            double x=e.x,y=e.y;
            EnemyTick(e,e.chilled>0?dt*(IsBoss(e.type)?.84:.53):dt);
            if(x!=e.x || y!=e.y) {
                e.anim+=dt; Face(e,e.x-x,e.y-y);
                EnemyStep(e,dt);
            }
        }
        shots.RemoveAll(s=>Expired(s,dt));
        if(hero.hp<=0) { Change(Mode.Dead); return; }
        if(foes.Count>0) Passive();
        int kills=0;
        Body last=null;
        foreach(var e in foes) if(e.hp<=0) {
            last=e;
            if(e.type is not (Sushi or Runner)) DropRoomCoins(e);
            if(e.type!=Sushi) kills++;
            DeathArt(e);
            if(e.poison>0 && Paired(Venom)) PoisonArea(e,85,4);
        }
        if(foes.RemoveAll(e=>e.hp<=0)==0) return;
        if(Has(Hotfix)) cd[2]=Math.Max(0,cd[2]-1.5*kills);
        xp+=kills;
        if(foes.Count==0) {
            vents.Clear(); shots.Clear(); missiles.Clear(); cream.Clear(); roundsInFlight.Clear();
            if(!WarnNextWave()) RewardClear(last);
        }
        CheckLevel();
    }

    void RewardClear(Body last=null) {
        Sound(Fx.Clear,.68f);
        xp+=2;
        DropRoomCoins(last??hero,true);
        if(items.Contains(1)) Heal(HalfHeart);
    }

    readonly KeyCode[] controls={KeyCode.W,KeyCode.A,KeyCode.S,KeyCode.D,KeyCode.Tab,KeyCode.B,KeyCode.U,KeyCode.E,KeyCode.Space,KeyCode.Q,KeyCode.R,KeyCode.F,KeyCode.Escape,KeyCode.Return,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha4,KeyCode.Alpha5,KeyCode.Alpha6};
    void OnApplicationFocus(bool focused) {
        if(focused || showcase || nativePreview) return;
        keys.Clear(); firing=false;
        if(mode==Mode.Play && !devOpen) Change(Mode.Pause);
    }
    void OnDisable() { Cursor.visible=true; }
    void Press(KeyCode k) {
        if(mode==Mode.Trade) { TradeKey(k);return; }
        if(mode==Mode.Pick || mode==Mode.Yard) { YardKey(k); return; }
        if(mode==Mode.Build) { BuildKey(k);return; }
        if(!village && k==KeyCode.B && (mode==Mode.Play || mode==Mode.Pause)) { OpenBuild();return; }
        if(k==KeyCode.Escape) {
            if(mode==Mode.Play) Change(Mode.Pause);
            else if(mode==Mode.Level) DeferLevel();
            else if(mode==Mode.Pause || mode==Mode.Shop) { Sound(Fx.Back); Change(Mode.Play); }
        } else if(mode==Mode.Play) {
            if(k==KeyCode.Tab) { charging=firing=false; Sound(Fx.Map,.38f); }
            keys.Add(k);
            if(keys.Contains(KeyCode.Tab)) return;
            if(k==KeyCode.U) OpenUpgrades();
            if(k==KeyCode.E) Interact();
            if(k==KeyCode.F) ReloadGun(true);
            if(k>=KeyCode.Alpha1 && k<=KeyCode.Alpha6) Equip(QuickSlot(k-KeyCode.Alpha1));
            if(k==KeyCode.Space) Attack(1);
            if(k==KeyCode.Q) Attack(2);
            if(k==KeyCode.R) Attack(3);
        } else if(k==KeyCode.Return && (mode==Mode.Dead || mode==Mode.Win)) LoadLocation("Village");
        else if(k>=KeyCode.Alpha1 && k<=KeyCode.Alpha3) Choose(k-KeyCode.Alpha1);

    }
    void StepFrame(float delta) {
        if(devOpen) return;
        float duration=Math.Min(.1f,delta)*(mode==Mode.Play?devSpeed:1);
        int steps=Mathf.CeilToInt(duration*120);
        for(int i=0;i<steps;i++) TickGame((double)duration/steps);
    }
    void PrimaryClick() {
        if(mode==Mode.Pick) { PickAtMouse(); return; }
        if(mode==Mode.Shop) { ClickShop(); return; }
        if(mode!=Mode.Play) return;
        if(keys.Contains(KeyCode.Tab)) {
            int target=MapRoomAtPointer();
            if(!TryTeleport(target) && target>=0) Sound(Fx.Reject,.37f);
        }
        else { firing=true; Attack(0); }
    }
    void Update() {
        if(nativePreview) { StepNativePreview();return; }
        if(showcase) { if(!loading) CaptureShowcase(); return; }
        Cursor.visible=!ShowReticle || !Application.isFocused;
        if(loading) return;
        AutoSave();
        if((!MenuVisible || menuPage!=MenuPage.Bindings) && DeveloperInput()) return;
        if(fadeRemaining>0) {
            fadeRemaining=Mathf.MoveTowards(fadeRemaining,0,Time.unscaledDeltaTime);
            return;
        }
        if(fallRemaining>0) {
            if(fallRemaining==FallDuration) Sound(Fx.Fall,.48f);
            fallRemaining=Mathf.MoveTowards(fallRemaining,0,Time.unscaledDeltaTime);
            if(fallRemaining==0) { landingTime=.15; Sound(Fx.Land,.61f); }
            return;
        }
        if(entryTime>0) { StepFrame(Time.deltaTime); return; }
        if(MenuVisible) { MenuInput(); return; }
        if(mode==Mode.Trade) { TradeInput();return; }
        if(mode==Mode.Build) { BuildInput();return; }
        if(Teleporting) { StepFrame(Time.deltaTime); return; }
        var pos=Input.mousePosition;
        if(mode==Mode.Pick || mode==Mode.Yard) {
            Rect view=YardView(Screen.width,Screen.height);
            mouse.x=pointerX=(pos.x-view.x)*480/view.width;
            mouse.y=pointerY=(Screen.height-pos.y-view.y)*270/view.height;
        } else {
            pointerX=(pos.x-offset.x)/scale;
            pointerY=338-(pos.y-offset.y)/scale;
        }
        if(mode==Mode.Play) AimWorld();
        var inputMode=mode;
        bool gameplay=mode==Mode.Play || mode==Mode.Yard;
        foreach(var k in controls) {
            var key=gameplay?Bound(k):k;
            if(Input.GetKeyDown(key)) Press(k);
            if(mode!=inputMode || loading) return;
            if(!Input.GetKey(key) && keys.Remove(k) && k==KeyCode.Tab) Sound(Fx.Back,.33f);
        }
        if(mode==Mode.Play) {
            float scroll=Input.mouseScrollDelta.y;
            if(Input.GetKeyDown(Bound(KeyCode.Z))) scroll=1;
            if(Input.GetKeyDown(Bound(KeyCode.X))) scroll=-1;
            CycleWeapon(scroll);
        }
        bool map=mode==Mode.Play && keys.Contains(KeyCode.Tab);
        if(!Input.GetKey(Bound(KeyCode.Mouse0))) ReleaseTrigger();
        if(gameplay && !map && Input.GetKeyDown(Bound(KeyCode.Mouse1))) Roll();
        if(gameplay && !map?Input.GetKeyDown(Bound(KeyCode.Mouse0)):Input.GetMouseButtonDown(0)) PrimaryClick();
        StepFrame(Time.deltaTime);
    }
}
