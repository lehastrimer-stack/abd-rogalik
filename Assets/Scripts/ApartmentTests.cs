using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    static bool apartmentLaunched;
    bool apartmentTour;
    bool ApartmentLaunch() {
        var args=Environment.GetCommandLineArgs();
        bool preview=args.Contains("--preview-apartment"),test=args.Contains("--test-apartment");
        bool tour=args.Contains("--apartment-tour");
        if(preview || test || tour) sandboxRun=true;
        if(!preview && !test && !tour && !args.Contains("--apartment")) return false;
        if(village && !apartmentLaunched) {
            apartmentLaunched=true;
            // Never replace another active run when using the apartment shortcut.
            if(menuSave!=null) {
                if(menuSave.apartment || menuSave.startedInApartment) ContinueRun();
                return true;
            }
            devDestination=ApartmentId;
            LoadLocation("Bath");
        } else if(!village && tour) {
            soundOn=false;showcase=apartmentTour=concert=true;
            rng=new System.Random(538);
            StartRun(Location.Apartment);
            trackEvents=true;
        } else if(!village && (preview || test)) {
            try {
                if(!InApartment || room!=entryRoom) throw new Exception("Apartment boot");
                if(preview) CaptureApartment();
                else TestApartment();
                Application.Quit(0);
            } catch(Exception error) {Debug.LogException(error);Application.Quit(1);}
        }
        return true;
    }

    void CaptureApartment() {
        soundOn=false;showcase=true;
        rng=new System.Random(538);
        StartRun(Location.Apartment);
        var seen=new HashSet<string>();
        foreach(int i in Enumerable.Range(0,plan.Count).OrderByDescending(i=>i==entryRoom)) {
            if(plan[i].HasChest || !seen.Add(flat.rooms[i].kind)) continue;
            DeveloperWarp(i);
            if(i==bossRoom) {hero.x=center.x-124;hero.y=center.y+50;TrackRoom(0,true);}
            Advance(80);
            mouse.x=hero.x+61;mouse.y=hero.y-34;
            CaptureFrame("Apartment",flat.rooms[i].kind);
            if(foes.Any(e=>e.type==SushiBox)) {
                Advance(134);
                CaptureFrame("Apartment","Sushi");
            }
        }
        DeveloperWarp(entryRoom);
        var door=doors[room].First(d=>d.width==FlatDoorWidth);
        hero.x=door.center.x;hero.y=door.center.y+35;
        TrackRoom(1,true);StepDoors(1);
        CaptureFrame("Apartment","Threshold");
        keys.Add(KeyCode.Tab);
        CaptureFrame("Apartment","Map");
        keys.Clear();
        TakeApartmentGuns();
        VisitPirate();Advance(20);
        CaptureFrame("Apartment","Pirat");
        Interact();
        TradePointer(GunTile(0).center,true,0);
        TradePointer(GunTile(1).center,true,0);
        CaptureFrame("Apartment","Exchange");
        TradePointer(tradeAccept.center,true,0);
        Advance(54);
        CaptureFrame("Apartment","Reward");
        DeveloperWarp(bossRoom);
        hero.x=center.x-131;hero.y=center.y+36;TrackRoom(0,true);
        var enemy=foes.Single(IsNeighbor);
        enemy.t=0;
        Advance(38);
        CaptureFrame("Apartment","NeighborFight");
        Advance(95);
        CaptureFrame("Apartment","Slippers");
        Change(Mode.Pause);
        seenMask=-1;
        OpenBook();bookIndex=Redbox;
        CaptureFrame("Apartment","Bestiary");
        Debug.Log($"PASS: apartment capture, {seen.Count} different interiors");
    }

    const int TourFrames=52*MovieRate;
    bool TourCleared=>room==transitionRoom && occupants[bossRoom].Count==0 && coins==3 &&
        hero.hp>0 && Armed && pirateReward==(int)weapon;

    void RecordApartment() {
        const string folder="ApartmentTour";
        if(reelFrame>=TourFrames) {
            string path=System.IO.Path.Combine(Application.dataPath,"..","..","Previews",folder);
            System.IO.File.WriteAllText(System.IO.Path.Combine(path,"sounds.txt"),reelAudio.ToString());
            if(!TourCleared) {
                Debug.LogError($"Unexpected apartment tour ending {room} {mode} {weapon}");
                Application.Quit(1);return;
            }
            Debug.Log($"PASS: apartment tour, exchanged for {weapon}, neighbor defeated, {coins} coins, player HP {hero.hp}");
            Application.Quit(0);return;
        }
        ApartmentTourFrame(reelFrame);
        CaptureFrame(folder,reelFrame.ToString("D4"));
        reelFrame++;
    }

    void ApartmentTourFrame(int f) {
        void Visit(string kind) {
            int i=Enumerable.Range(0,plan.Count).First(j=>flat.rooms[j].kind==kind && occupants[j].Count>0);
            DeveloperWarp(i);
        }
        keys.Clear();
        if(f<156) {
            if(f>=19 && f<44) keys.Add(KeyCode.A);
            if(f>=44 && f<151) keys.Add(KeyCode.W);
        } else if(f<576) {
            int part=(f-156)/84,local=(f-156)%84;
            if(local==0) Visit(new[]{"Kitchen","Bed","Toys","Living","corridor"}[part]);
            if(part==0 && local>=60 && local<84) keys.Add(KeyCode.W);
            if(part==1 && local>=40 && local<68) keys.Add(KeyCode.S);
            if((part==2 && local==39) || (part==3 && local==77)) { keys.Add(KeyCode.S);Roll(); }
            if(part==4 && local<18) keys.Add(KeyCode.D);
            if(part==4 && local==44) { keys.Add(KeyCode.A);Roll(); }
        } else if(f<728) {
            int local=(f-576)%76;
            if(local==0) OpenDemoChest(f==576);
            if(local>=58 && local<68) keys.Add(KeyCode.D);
            if(local==69) Interact();
        } else if(f<882) {
            int local=f-728;
            if(local==0) VisitPirate();
            if(local==30) Interact();
            if(local==44) TradePointer(GunTile(0).center,true,0);
            if(local==63) TradePointer(GunTile(1).center,true,0);
            if(local==100) TradePointer(tradeAccept.center,true,0);
        } else if(occupants[bossRoom].Count==0) {
            firing=false;
            double dy=hero.y-interiors[bossRoom].center.y;
            if(Math.Abs(dy)>2) keys.Add(dy<0?KeyCode.S:KeyCode.W);
            else if(hero.x<exitDoor.center.x-32) keys.Add(KeyCode.D);
        } else {
            f-=882;
            if(f==0) {
                var b=interiors[bossRoom];
                int west=plan[bossRoom].links.Find(n=>interiors[n].xMax<b.x);
                DeveloperWarp(west);
                DeveloperClearRoom();
                hero.y=b.center.y;
                hero.x=interiors[west].xMax-64;
                TrackRoom(0,true);
            }
            if(f<73) keys.Add(KeyCode.D);
            if(f>=115 && f<141) keys.Add(KeyCode.W);
            if(f>=162 && f<221) keys.Add(KeyCode.D);
            if(f>=226 && f<275) keys.Add(KeyCode.S);
            if(f>=309 && f<367) keys.Add(KeyCode.A);
            if(f>=380 && f<477) keys.Add(KeyCode.D);
            if(f>=459 && f<497) keys.Add(KeyCode.W);
            if(f>=518 && f<600) keys.Add(KeyCode.A);
            if(f==118 || f==238) Roll();
            firing=f>=89 && foes.Count>0;
        }
        mouse.x=hero.x+(keys.Contains(KeyCode.A)?-72:72);
        mouse.y=hero.y+(keys.Contains(KeyCode.W)?-142:keys.Contains(KeyCode.S)?142:0);
        if(room==bossRoom && foes.Count>0) {
            mouse.x=foes[0].x;mouse.y=foes[0].y-8;
            if(f==152 || f==301 || f==453) Attack(1);
            if(f==213 || f==435) Attack(2);
        }
        Advance(120/MovieRate);
        if(mode==Mode.Level) DeferLevel();
    }

    // Test the same entrance event as a live playthrough through the
    // existing effects recorder without playing sound on the host.
    void TestDoorbell() {
        int next=plan[bossRoom].links.First(n=>n!=transitionRoom);
        DeveloperWarp(next);
        concert=trackEvents=true;
        int Rings()=>reelAudio.ToString().Split(new[]{" Doorbell "},StringSplitOptions.None).Length-1;
        try {
            Advance(6);
            if(Rings()!=0) throw new Exception("Premature bell");
            DeveloperWarp(bossRoom);Advance(150);
            if(Rings()!=1) throw new Exception("No single chime on entry");
            DeveloperWarp(next);DeveloperWarp(bossRoom);
            if(Rings()!=2) throw new Exception("No chime on re-entry");
        } finally {
            concert=trackEvents=false;reelAudio.Clear();eventLock=null;
        }
    }

    void VisitPirate() {
        DeveloperWarp(flat.balcony);
        hero.x=flat.bench.x+Math.Sign(center.x-flat.bench.x)*18;
        hero.y=flat.bench.y+43;
        TrackRoom(0,true);
        revealTime=RevealDuration;
        if(!NearPirate || Blocked(hero.x,hero.y,hero.r)) throw new Exception("Unreachable pirate");
    }

    void OpenDemoChest(bool first) {
        DeveloperWarp(plan.FindIndex(n=>n.type==TreasureId && !n.opened));
        // Reproducible chest rolls for the filmed two-gun exchange.
        if(first) rng=new System.Random(105);
        Interact();
    }

    int[] TakeApartmentGuns() {
        var saved=rng;
        var ids=new int[2];
        for(int j=0;j<ids.Length;j++) {
            OpenDemoChest(j==0);
            Advance(240);
            var drop=plan[room].loot;
            if(drop==null || drop.kind!=LootKind.Weapon || drop.id<=0 || AlreadyOwned(drop))
                throw new Exception("Missing apartment gun");
            ids[j]=drop.id;
            hero.x=drop.landing.x;hero.y=drop.landing.y;
            if(Blocked(hero.x,hero.y,hero.r)) throw new Exception("Blocked apartment gun");
            Interact();
            if(plan[room].loot!=null || (int)weapon!=drop.id) throw new Exception("Apartment pickup");
        }
        rng=saved;
        return ids;
    }

    void TestResidents(int pass) {
        if(!pirat || pirat.width!=384 || pirat.height!=32 || !NeighborArt || NeighborArt.width!=512)
            throw new Exception("Resident art");
        VisitPirate();Interact();
        if(mode!=Mode.Trade || TradePossible || CompleteTrade() || weapon!=Weapon.Cane)
            throw new Exception("Trade without guns");
        Press(KeyCode.Escape);
        var guns=TakeApartmentGuns();
        VisitPirate();
        Interact();
        if(!TradePossible || exchangeGuns.Count!=2 || exchangeGuns.Contains(0)) throw new Exception("Pirate's list");
        TradePointer(GunTile(0).center,true,0);
        if(payment.Count!=1 || CompleteTrade()) throw new Exception("Partial trade");
        TradePointer(GunTile(0).center,true,0);
        if(payment.Count!=0) throw new Exception("Cannot undo selection");
        Press(KeyCode.Return);Press(KeyCode.RightArrow);Press(KeyCode.Return);
        if(payment.Count!=2 || weaponRanks[guns[0]]!=1 || weaponRanks[guns[1]]!=1) throw new Exception("Trade before confirmation");
        Press(KeyCode.Escape);
        if(mode!=Mode.Play || weaponRanks.Sum()!=3 || weaponRanks[0]!=1) throw new Exception("Cancelled trade");
        weaponStats[guns[0],0]=2;weaponRanks[guns[0]]=3;reloadLeft[guns[0]]=1;
        Interact();
        TradePointer(GunTile(0).center,true,0);
        TradePointer(GunTile(1).center,true,0);
        if(pass%2==0) Press(KeyCode.Return); else TradePointer(tradeAccept.center,true,0);
        if(mode!=Mode.Play || !Armed || guns.Contains((int)weapon) || weaponRanks.Sum()!=2 ||
           weaponRanks[0]!=1 || weaponStats[guns[0],0]!=0 || reloadLeft[guns[0]]!=0 || CompleteTrade())
            throw new Exception("Trade did not deliver a third gun");
        if(pass==0) {
            Interact();
            if(exchangeGuns.Count!=1 || TradePossible || CompleteTrade()) throw new Exception("Trade with one gun");
            Press(KeyCode.Escape);
            GrantArsenal();Interact();
            for(int j=1;j<weapons.Length;j++) Press(KeyCode.RightArrow);
            if(TradePossible || CompleteTrade() || weaponRanks.Sum()!=weapons.Length) throw new Exception("Full inventory");
            Press(KeyCode.Escape);
            Equip(0);
            int missing=weapons.Length-1;
            weaponRanks[missing]=0;
            Interact();
            TradePointer(GunTile(0).center,true,0);
            TradePointer(tradeNext.center,true,0);
            if(TradePage!=1 || payment.Count!=1) throw new Exception("Trade page lost selection");
            TradePointer(GunTile(TradePageSize).center,true,0);
            TradePointer(Vector2.zero,false,1);
            if(TradePage!=0 || !CompleteTrade() || (int)weapon!=missing || weaponRanks[1]!=0 ||
               weaponRanks[TradePageSize+1]!=0 || weaponRanks.Sum()!=weapons.Length-2)
                throw new Exception("Trade across pages");
            ResetWeapons();
        }
        int next=plan[bossRoom].links.First(j=>j!=transitionRoom);
        DeveloperWarp(next);
        var to=doors[bossRoom][plan[bossRoom].links.IndexOf(next)].center;
        var axis=(interiors[bossRoom].center-to).normalized;
        hero.x=to.x-axis.x*15;hero.y=to.y-axis.y*15;
        TrackRoom(0,true);
        keys.Add(axis.x>0?KeyCode.D:axis.x<0?KeyCode.A:axis.y>0?KeyCode.S:KeyCode.W);
        Advance(65);keys.Clear();
        if(room!=bossRoom || !DoorsLocked(room) || foes.Count!=1 || !IsNeighbor(foes[0]) ||
           Blocked(hero.x,hero.y,hero.r) || CanTravel) throw new Exception("Neighbor door lock");
        var e=foes[0];
        e.fuse=e.cast=e.t=e.pattern=0;
        TickNeighbor(e,.01);
        if(e.cast<=0 || e.burst!=ThrowSlipper || shots.Count!=0) throw new Exception("Missing warning");
        TickNeighbor(e,1);
        if(shots.Count!=3 || shots.Any(b=>b.type!=Neighbor)) throw new Exception("Slipper fan");
        shots.Clear();e.hp=e.max/2;e.t=0;
        TickNeighbor(e,.01);
        if(e.burst!=RunAtHero) throw new Exception("Missing charge");
        TickNeighbor(e,1);
        double startDist=hero.Dist(e);
        TickNeighbor(e,.05);
        if(e.fuse==0 || hero.Dist(e)>=startDist) throw new Exception("Stationary neighbor");
        e.fuse=e.cast=e.t=0;e.pattern=2;
        TickNeighbor(e,.01);TickNeighbor(e,1);
        if(shots.Count!=5) throw new Exception("Missing rage phase");
        hero.x=e.x+22;hero.y=e.y;hero.t=0;e.t=0;
        double hp=hero.hp;
        TickNeighbor(e,.01);
        if(e.burst!=PoundFloor || hero.hp!=hp) throw new Exception("Immediate contact damage");
        TickNeighbor(e,1);
        if(hero.hp!=hp-HalfHeart) throw new Exception("Missing slipper impact");
        Strike(e,NeighborHealth,0);Advance(3);
        if(DoorsLocked(room) || occupants[bossRoom].Count!=0 || shots.Count!=0) throw new Exception("Win did not release room");
        if(pass==0) Debug.Log("PASS: pirate proximity, pickups, cancel and confirm, no duplicate, full arsenal, multiple pages, neighbor entry, charge, slam, rage and release");
    }

    void TestApartmentFoes() {
        if(!FlatFoeArt || FlatFoeArt.width!=13*64 || FlatFoeArt.height!=(FlatEffectRow+1)*64 ||
            FlatFoeArt.filterMode!=FilterMode.Point || FlatFoeArt.mipmapCount!=1) throw new Exception("Apartment sprites");
        StartRun(Location.Apartment);
        int next=0;
        var gate=doors[next][plan[next].links.IndexOf(entryRoom)].center;
        var axis=(interiors[next].center-gate).normalized;
        hero.x=gate.x-axis.x*15;hero.y=gate.y-axis.y*15;
        keys.Add(axis.x>0?KeyCode.D:axis.x<0?KeyCode.A:axis.y>0?KeyCode.S:KeyCode.W);
        Advance(65);keys.Clear();
        if(room!=next || !DoorsLocked(room) || !Blocked(gate.x,gate.y,1) || Blocked(hero.x,hero.y,hero.r) ||
            foes.Any(e=>(seenMask&(1<<e.type))==0)) throw new Exception("Apartment combat threshold");
        DeveloperWarp(bossRoom);
        Body Set(int type,int distance) {
            DeveloperClearRoom();
            Change(Mode.Play);
            hero.x=center.x+distance;hero.y=center.y;hero.hp=hero.max;hero.t=0;
            var e=new Body(center.x,center.y,type);
            foes.Add(e);
            return e;
        }
        var wine=Set(WineBag,120);
        Advance(100);
        if(poisonPools.Count<3 || wine.x<=center.x) throw new Exception("No wine trail");
        Strike(wine,100,0);
        hero.x=poisonPools[0].x;
        roll=RollDuration;StepPoisonPools(.1);roll=0;
        if(poisonLeft!=0) throw new Exception("Poison during dodge");
        Advance(2);hero.y+=60;
        if(DoorsLocked(room) || poisonLeft<=0 || hero.hp!=hero.max) throw new Exception("Missing poison delay");
        Advance(60);
        if(hero.hp!=hero.max-HalfHeart) throw new Exception("No lingering poison");
        Advance(410);
        if(poisonPools.Count!=0 || poisonLeft>0 || hero.hp!=hero.max-1) throw new Exception("Poison did not expire");
        Set(WineBag,5);Advance(3);
        DeveloperWarp(entryRoom);
        if(poisonLeft!=0 || poisonPools.Count!=0) throw new Exception("Carried wine into next room");
        DeveloperWarp(bossRoom);
        var box=Set(SushiBox,142);
        seenMask=0;
        Advance(90);
        if(foes.Count!=1 || box.cast<=0) throw new Exception("Box opened without warning");
        Advance(6);
        if(foes.Count!=7 || foes.Skip(1).Any(e=>e.type!=Sushi || e.Dist(hero)<35 || Blocked(e.x,e.y,e.r)) ||
            (seenMask&(1<<Sushi))==0) throw new Exception("Sushi burst");
        box.t=0;Advance(96);box.t=0;Advance(96);
        if(foes.Count!=MaxSushi+1) throw new Exception("Sushi cap");
        int before=xp;
        foreach(var piece in foes.Skip(1)) Strike(piece,10,0);
        Advance(1);
        if(xp!=before || foes.Count!=1) throw new Exception("Farmable sushi XP");
        var bite=Set(Sushi,20);
        Advance(22);
        if(bite.hp>0 || hero.hp!=hero.max-HalfHeart || DoorsLocked(room)) throw new Exception("Sushi bite");
        var mine=Set(FloorMine,70);
        Advance(2);
        if(mine.fuse!=0) throw new Exception("Distant mine");
        hero.x=center.x+33;Advance(70);
        if(mine.fuse<=0 || hero.hp!=hero.max) throw new Exception("Premature mine");
        Advance(30);
        if(mine.hp>0 || hero.hp!=hero.max-HalfHeart) throw new Exception("Mine explosion");
        mine=Set(FloorMine,22);Advance(4);Strike(mine,12,0);Advance(100);
        if(hero.hp!=hero.max) throw new Exception("Disarmed mine exploded");
        mine=Set(FloorMine,25);Advance(4);hero.x+=65;Advance(100);
        if(mine.hp>0 || hero.hp!=hero.max) throw new Exception("Mine escape");
        foreach(var id in new[]{Sausage,Doll,PinkBear,Ghost,Redbox}) {
            var e=Set(id,id==PinkBear?33:81);
            Advance(12);
            if(e.cast<=0 || shots.Count!=0 || hero.hp!=hero.max) throw new Exception("No windup "+id);
            Advance((int)Math.Ceiling(FlatWindup(id)*120)-9);
            int count=id switch { Sausage=>3,Redbox=>10,Ghost=>1,_=>0 };
            if(shots.Count!=count || shots.Any(b=>b.type!=id)) throw new Exception("Wrong volley "+id);
            if(id==Doll) Advance(41);
            if(id is PinkBear or Doll && hero.hp!=hero.max-HalfHeart) throw new Exception("No melee hit "+id);
        }
        Debug.Log("PASS: apartment roster, wine trail, poison ticks, dodge and expiry, sushi wave, cap, XP, mine warning and disarm, melee and volleys");
    }

    void TestApartment() {
        var before=rng;
        bool audio=soundOn;
        soundOn=false;rng=new System.Random(50628);
        if(doorbell.clip==null || doorbell.clip.length<10 || doorbell.clip.length>11 || doorbell.loop)
            throw new Exception("Missing original doorbell");
        var templates=new HashSet<string>();
        var routes=new HashSet<string>();
        int checkedDoors=0;
        for(int pass=0;pass<1000;pass++) {
            if(pass<10) StartRun(Location.Apartment);
            else PlanApartment();
            routes.Add(string.Join(",",plan.OrderBy(n=>n.cell.x).ThenBy(n=>n.cell.y)
                .Select(n=>n.cell.ToString()+string.Join("",n.links.Select(j=>plan[j].cell.ToString()).OrderBy(s=>s)))));
            if(PathTo(transitionRoom,bossRoom)!=null || PathTo(transitionRoom)==null)
                throw new Exception("Stairs must be behind the neighbor");
            foreach(int i in PathTo(bossRoom).Skip(1))
                if(i!=bossRoom && PathTo(bossRoom,i)==null) throw new Exception("No second route");
            var names=new HashSet<string>();
            if(plan.Count(n=>n.type==ShopId)!=1 || flat.rooms[plan.FindIndex(n=>n.type==ShopId)].kind!="shop")
                throw new Exception("Missing apartment shop");
            for(int i=0;i<plan.Count;i++) {
                var t=flat.rooms[i];
                if(!names.Add(t.key)) throw new Exception("Duplicate room layout "+t.key);
                templates.Add(t.key);
                if(t.kind=="balcony" && plan[i].links.Count!=1) throw new Exception("Through balcony");
                var bounds=interiors[i];
                var art=new RectInt(bounds.x-10,bounds.y-56,bounds.width+20,bounds.height+66);
                if(art.x<0 || art.y<0) throw new Exception("Room out of bounds "+t.key);
                for(int j=0;j<i;j++) {
                    var q=interiors[j];
                    if(art.Overlaps(new RectInt(q.x-10,q.y-56,q.width+20,q.height+66)))
                        throw new Exception($"Overlapping rooms {t.key} and {flat.rooms[j].key}");
                }
                if(pass>=10) continue;
                if(!t.art || t.art.width!=art.width || t.art.height!=art.height ||
                   t.art.mipmapCount!=1 || t.art.filterMode!=FilterMode.Point)
                    throw new Exception("Incorrect artwork "+t.key);
                if(plan[i].pad==default || !TryLanding(i,out _))
                    throw new Exception("No safe landing "+t.key);
                bool safe=plan[i].HasChest || t.kind is "hall" or "balcony" or "bath" or "wc" or "stairs" or "shop";
                if(occupants[i].Count!=(i==bossRoom?1:safe?0:2) ||
                   occupants[i].Any(e=>Blocked(e.x,e.y,e.r) || !bounds.Contains(new Vector2Int((int)e.x,(int)e.y)) ||
                       doors[i].Any(gate=>Vector2.Distance(gate.center,new Vector2((float)e.x,(float)e.y))<60)))
                    throw new Exception("Unsafe apartment encounter "+t.key);
            }
            if(pass>=10) continue;
            if(pass==0) TestDoorbell();
            if(!HasShopGun || heartSold || merchant==null || !apartmentStand || !Resources.Load<Texture2D>("Apartment/ShopCounter"))
                throw new Exception("Incomplete apartment shop");
            var roster=occupants.SelectMany(group=>group).Select(e=>e.type).ToHashSet();
            if(!roster.SetEquals(Enumerable.Range(Neighbor,Redbox-Neighbor+1).Where(id=>id!=Sushi)))
                throw new Exception("Missing apartment enemies");
            int beforeFloor=coins;
            for(int i=0;i<plan.Count;i++) {
                if(i==bossRoom || occupants[i].Count==0) continue;
                DeveloperWarp(i);
                if(!DoorsLocked(i) || CanTravel) throw new Exception("Open combat room");
                int beforeClear=coins;
                int reward=plan[i].coinsLeft;
                foreach(var e in foes) Strike(e,e.hp,0);
                Advance(1);
                if(DoorsLocked(i) || coins!=beforeClear || plan[i].drops.Count!=reward || plan[i].coinsLeft!=0)
                    throw new Exception("Apartment coin drop");
                for(int tick=0;tick<120;tick++) StepCoins(1f/120);
                if(coins!=beforeClear+reward || plan[i].drops.Count!=0) throw new Exception("Apartment clear reward");
            }
            if(coins!=beforeFloor+FloorCoins || plan[bossRoom].coinsLeft!=3) throw new Exception("Apartment floor budget");
            TestResidents(pass);
            if(secretRoom<0 || !plan[secretRoom].hidden || !Blocked(SecretGate.center.x,SecretGate.center.y,1))
                throw new Exception("Missing hidden room");
            DeveloperWarp(SecretParent);
            var toward=SecretGate.center-interiors[room].center;
            var spot=SecretGate.center-(Math.Abs(toward.x)>Math.Abs(toward.y)?
                new Vector2(Math.Sign(toward.x)*22,0):new Vector2(0,Math.Sign(toward.y)*22));
            hero.x=spot.x;hero.y=spot.y;
            CheckSecret();
            if(plan[secretRoom].hidden) throw new Exception("Secret passage failed to open");
            for(int i=0;i<plan.Count;i++) {
                DeveloperWarp(i);
                if(i!=room || Blocked(hero.x,hero.y,hero.r)) throw new Exception("Room entry "+RoomName(i));
                foreach(int j in plan[i].links) {
                    var a=doors[i][plan[i].links.IndexOf(j)].center;
                    var b=doors[j][plan[j].links.IndexOf(i)].center;
                    var axis=(b-a).normalized;
                    if(axis.x*axis.y!=0 || axis==Vector2.zero) throw new Exception("Misaligned entrances");
                    var start=a-25*axis;
                    var end=b+25*axis;
                    int distance=Mathf.RoundToInt((end-start).magnitude);
                    for(int t=0;t<=distance;t++) {
                        var v=start+axis*t;
                        if(Blocked(v.x,v.y,hero.r)) throw new Exception($"Blocked threshold {flat.rooms[i].key} to {flat.rooms[j].key}, {v}");
                    }
                    hero.x=start.x; hero.y=start.y;
                    TrackRoom(0,true);
                    keys.Add(axis.x>0?KeyCode.D:axis.x<0?KeyCode.A:axis.y>0?KeyCode.S:KeyCode.W);
                    Advance(Mathf.CeilToInt(distance*120/(float)speed));
                    keys.Clear();
                    if(room!=j) throw new Exception($"Cannot cross {RoomName(i)} to {RoomName(j)}");
                    checkedDoors++;
                }
            }
            DeveloperWarp(transitionRoom);
            hero.x=exitDoor.center.x;hero.y=exitDoor.center.y;
            if(!NearExit) throw new Exception("Stairs");
            coins=9;Interact();
            if(room!=entryRoom || !InIndustrial || floorNumber!=3 || coins!=9) throw new Exception("Lift to industrial zone");
        }
        if(routes.Count<900 || templates.Count!=flatCatalog.templates.Length)
            throw new Exception($"Only {routes.Count} layouts and {templates.Count} different templates");
        Debug.Log($"PASS: apartment, 1000 floors, {routes.Count} distinct routes, {templates.Count} templates, {checkedDoors} door crossings, secret room, landing, bell and lift");
        TestApartmentFoes();
        rng=new System.Random(538);
        StartRun(Location.Apartment);
        for(int frame=0;frame<TourFrames;frame++) ApartmentTourFrame(frame);
        if(!TourCleared) throw new Exception($"Apartment tour: {RoomName(room)}, {hero.x}/{hero.y}, {mode} HP {hero.hp}, {weapon}, coins {coins}, boss {occupants[bossRoom].FirstOrDefault()?.hp ?? 0}");
        Debug.Log($"PASS: apartment tour, trade, door, full fight and stairs with {weapon}, {coins} coins, {hero.hp} hearts left");
        rng=before;soundOn=audio;
    }
}
