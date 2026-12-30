using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    void TestIndustrial() {
        var before=rng;
        bool audio=soundOn;
        soundOn=false;rng=new System.Random(35041);
        try {
            TestIndustrialRoute();
            TestIndustrialLayouts();
            TestMachines();
            TestOilFight();
            TestOilDuel();
        } finally { rng=before;soundOn=audio; }
    }

    void TestIndustrialRoute() {
        StartRun();
        var original=hero;
        hero.hp=3;TakeCard(1);ObtainWeapon((int)Weapon.Duck);
        level=5;coins=27;xp=3;
        foreach(var next in new[]{Location.Apartment,Location.Industrial}) {
            DeveloperWarp(transitionRoom);
            hero.x=exitDoor.center.x-10;hero.y=exitDoor.center.y;
            if(NearExit) throw new Exception("Lift bypassed the boss");
            DeveloperWarp(bossRoom);DeveloperClearRoom();
            DeveloperWarp(transitionRoom);
            hero.x=exitDoor.center.x-10;hero.y=exitDoor.center.y;
            mealUsed=heartSold=true;
            Interact();
            if(hero!=original || hero.hp!=3 || !Has(1) || weapon!=Weapon.Duck || level!=5 || coins!=27 || xp!=3 ||
                room!=entryRoom || location!=next || floorNumber!=(int)next || mealUsed || heartSold || !HasShopGun)
                throw new Exception("Lost run state on arrival at "+next);
        }
        Advance(85);
        DeveloperWarp(plan.FindIndex(n=>n.type==ShopId));
        Advance(85);
        keys.Add(KeyCode.Tab);
        if(!TryTeleport(entryRoom)) throw new Exception("Industrial teleport");
        Advance(205);
        if(room!=entryRoom || Teleporting || Blocked(hero.x,hero.y,hero.r)) throw new Exception("Unsafe landing at gate");
        Change(Mode.Pause);menuPage=MenuPage.Restart;ActivatePause(0);
        if(location!=Location.Bath || floorNumber!=1) throw new Exception("Campaign restart");
        StartRun(Location.Industrial);
        Change(Mode.Pause);menuPage=MenuPage.Restart;ActivatePause(0);
        if(!InIndustrial || floorNumber!=3 || room!=entryRoom) throw new Exception("Direct restart");
        Debug.Log("PASS: bath, apartment, industrial lift, retained build, fresh stock, teleport and both restart modes");
    }

    void TestIndustrialLayouts() {
        var seen=new HashSet<string>();
        var routes=new HashSet<string>();
        var assets=new[]{IndustrialArt,OilArt,OilEffects};
        if(assets.Any(t=>!t || t.mipmapCount!=1 || t.filterMode!=FilterMode.Point) ||
            OilArt.width!=1024 || OilArt.height!=448 || IndustrialArt.width!=832 || IndustrialArt.height!=512 ||
            OilEffects.width!=512 || OilEffects.height!=288)
            throw new Exception("Industrial atlas import");
        int crossings=0;
        for(int pass=0;pass<1000;pass++) {
            if(pass<10) StartRun(Location.Industrial); else PlanIndustrial();
            routes.Add(string.Join(",",plan.Select(n=>n.cell.ToString())));
            if(PathTo(transitionRoom,bossRoom)!=null || PathTo(transitionRoom)==null ||
                plan.Count(n=>n.HasChest)!=3 || plan.Count(n=>n.type==ShopId)!=1 || secretRoom<0 || !plan[secretRoom].hidden)
                throw new Exception("Broken industrial floor "+pass);
            foreach(int i in PathTo(bossRoom).Skip(1))
                if(i!=bossRoom && PathTo(bossRoom,i)==null) throw new Exception("No industrial detour");
            if(flat.rooms.Select(t=>t.key).Distinct().Count()!=plan.Count || flat.rooms.Select(t=>t.kind).Distinct().Count()!=6)
                throw new Exception("Missing workshop or repeated room");
            for(int i=0;i<plan.Count;i++) {
                var t=flat.rooms[i];
                seen.Add(t.key);
                var b=interiors[i];
                var art=new RectInt(b.x-10,b.y-56,b.width+20,b.height+66);
                if(art.x<0 || art.y<0) throw new Exception("Workshop out of bounds "+t.key);
                for(int j=0;j<i;j++) {
                    var q=interiors[j];
                    if(art.Overlaps(new RectInt(q.x-10,q.y-56,q.width+20,q.height+66)))
                        throw new Exception("Overlapping industrial rooms: "+t.key+" and "+flat.rooms[j].key);
                }
                if(pass>=10) continue;
                if(!t.art || t.art.width!=art.width || t.art.height!=art.height ||
                    t.art.mipmapCount!=1 || t.art.filterMode!=FilterMode.Point || !TryLanding(i,out _))
                    throw new Exception("Invalid workshop artwork or pad: "+t.key);
                int count=occupants[i].Count;
                if((t.kind=="special"?count!=(i==bossRoom?1:0):count<2||count>3) ||
                    occupants[i].Any(e=>Blocked(e.x,e.y,e.r) || doors[i].Any(gate=>
                        Vector2.Distance(gate.center,new Vector2((float)e.x,(float)e.y))<56)))
                    throw new Exception("Unsafe industrial spawn: "+t.key);
            }
            if(pass>=10) continue;
            var roster=occupants.SelectMany(group=>group).Select(e=>e.type).ToHashSet();
            if(!roster.SetEquals(Enumerable.Range(PlaneDrone,OilBoss-PlaneDrone+1)) ||
                plan.Sum(n=>n.coinsLeft)!=FloorCoins+3 || occupants[bossRoom].Single().type!=OilBoss)
                throw new Exception("Industrial roster or rewards");
            DeveloperWarp(SecretParent);DeveloperClearRoom();
            hero.x=SecretGate.center.x;hero.y=SecretGate.center.y;
            CheckSecret();
            if(plan[secretRoom].hidden) throw new Exception("Industrial secret gate");
            for(int i=0;i<plan.Count;i++) {
                DeveloperWarp(i);
                if(room!=i || Blocked(hero.x,hero.y,hero.r)) throw new Exception("Blocked warp: "+RoomName(i));
                if(foes.Count>0 && (!DoorsLocked(i) || ActivePad(i))) throw new Exception("Unsealed industrial fight");
                DeveloperClearRoom();
            }
            foreach(int i in Enumerable.Range(0,plan.Count)) foreach(int j in plan[i].links) {
                var a=doors[i][plan[i].links.IndexOf(j)].center;
                var b=doors[j][plan[j].links.IndexOf(i)].center;
                var axis=(b-a).normalized;
                if(axis.x*axis.y!=0 || axis==Vector2.zero) throw new Exception("Skewed walkway");
                var start=a-25*axis;
                hero.x=start.x;hero.y=start.y;
                TrackRoom(0,true);
                if(room!=i) throw new Exception("Walkway start: "+RoomName(i));
                keys.Add(axis.x>0?KeyCode.D:axis.x<0?KeyCode.A:axis.y>0?KeyCode.S:KeyCode.W);
                Advance(Mathf.CeilToInt(((b-a).magnitude+50)*120/(float)speed));
                keys.Clear();
                if(room!=j) throw new Exception("Blocked walkway "+RoomName(i)+" / "+RoomName(j));
                crossings++;
            }
        }
        if(routes.Count<900 || seen.Count!=industrialCatalog.templates.Length) throw new Exception("Industrial layout variety");
        Debug.Log($"PASS: industrial, 1000 floors, {routes.Count} routes, {seen.Count} templates, {crossings} door crossings, eight opponents, lifts, loot and secret");
    }
    void TestMachines() {
        StartRun(Location.Industrial);
        DeveloperWarp(bossRoom);DeveloperClearRoom();
        const double dt=1.0/120;
        for(int type=PlaneDrone;type<=Bolts;type++) {
            hero.x=center.x+36;hero.y=center.y;hero.hp=hero.max;hero.t=0;
            DeveloperClearRoom();
            var e=new Body(center.x-48,center.y,type);
            foes.Add(e);
            EnemyTick(e,dt);
            if(e.cast<=0 || shots.Count>0) throw new Exception("No windup: "+devEnemies[type]);
            if(type==Shutter) {
                DealDamage(e,20);
                if(e.hp!=e.max-3) throw new Exception("Closed shutter armor");
            }
            int ticks=0;
            while((e.cast>0 || e.fuse>0) && ticks++<500) {
                EnemyTick(e,dt);
                if(e.type==Screw && e.fuse>0 && ticks==60) {
                    var hp=e.hp;
                    Strike(e,60,0);
                    if(e.hp!=hp) throw new Exception("Hit buried screw");
                }
            }
            int count=type switch {PlaneDrone=>6,Valve=>12,Shutter=>5,Bolts=>3,_=>0};
            if(ticks>=500 || shots.Count!=count || shots.Any(b=>b.type!=type) ||
                type==FpvDrone && e.hp!=0 || type==HexNut && e.burst!=1 ||
                type is FpvDrone or Screw or HexNut && hero.hp!=hero.max-HalfHeart)
                throw new Exception($"Industrial attack {devEnemies[type]}: ticks {ticks}, shots {shots.Count}, HP {hero.hp}, bounce {e.burst}");
            if(type==Shutter) {
                DealDamage(e,20);
                if(e.hp!=e.max-23) throw new Exception("Open shutter armor");
            }
        }
        DeveloperClearRoom();
        var drill=new Body(hero.x-10,hero.y,Screw);
        foes.Add(drill);IndustrialAttack(drill);
        if(drill.fuse<=0 || drill.Dist(hero)>2) throw new Exception("Drill avoided its own previous position");
        Debug.Log("PASS: seven industrial attacks, warnings, shutter armor, bounce, drilling and detonation");
    }

    void TestOilDuel() {
        PrepareOilDuel();
        Body boss=occupants[bossRoom].Single();
        int frames=0;
        while(mode!=Mode.Win && frames++<MovieRate*160) OilDuelFrame();
        if(mode!=Mode.Win || boss.hp>0 || boss.oil.attack<3 || coins<3 || hero.hp<=0)
            throw new Exception($"Oil duel: {RoomName(room)}, HP {hero.hp}, boss {boss.hp}, attacks {boss.oil.attack}, coins {coins}");
        Debug.Log($"PASS: west entrance, full oil duel and freight lift, {frames/(double)MovieRate:F1}s, {boss.oil.attack} attacks, {hero.hp} hearts left");
    }

    void TestOilFight() {
        StartRun(Location.Industrial);
        seenMask=0;
        DeveloperWarp(bossRoom);
        var boss=foes.Single();
        var f=boss.oil;
        hero.x=center.x-124;hero.y=center.y+18;
        if(!DoorsLocked(room) || boss.hp!=OilHealth || f.move!=OilMove.Gather || (seenMask&(1<<OilBoss))==0)
            throw new Exception("Oil boss entry");
        var savedPage=menuPage;
        OpenBook();
        if(book.Count!=1 || book[0]!=OilBoss) throw new Exception("Final bestiary bit");
        menuPage=savedPage;
        void WaitFor(OilMove move) {
            for(int j=0;j<800 && f.move!=move;j++) Advance(1);
            if(f.move!=move || mode!=Mode.Play) throw new Exception("Stalled oil attack: "+move);
        }
        void Hit(double expected) {
            double before=boss.hp;
            Strike(boss,100,0,45);
            if(Math.Abs(before-boss.hp-expected)>.0001) throw new Exception("Oil armor: "+f.move);
        }
        Hit(65);
        WaitFor(OilMove.Columns);
        if(f.jets.Count<3 || f.jets[0].x!=hero.x || f.jets[0].y!=hero.y) throw new Exception("Oil column warning");
        double target=f.jets[0].x;
        hero.x+=58;Advance(80);
        if(hero.hp!=hero.max || f.jets[0].x!=target) throw new Exception("Moving column or early hit");
        hero.x=target;Advance(41);
        if(hero.hp!=hero.max-HalfHeart) throw new Exception("No oil column impact");
        WaitFor(OilMove.Melt);
        if(f.jets.Count!=0 || f.travel<96) throw new Exception("No oil trajectory");
        hero.y-=70;
        WaitFor(OilMove.Flow);
        Hit(25);
        var start=new Body(boss.x,boss.y);
        WaitFor(OilMove.Rise);
        if(Math.Abs(start.Dist(boss)-f.travel)>.01 || !InsideOilCourt(boss.x,boss.y) || poisonPools.Count<9 ||
            poisonPools.Any(p=>p.type!=OilBoss || Blocked(p.x,p.y,1)))
            throw new Exception("No continuous trail");
        for(int i=1;i<poisonPools.Count;i++)
            if(poisonPools[i-1].Dist(poisonPools[i])>OilPoolRadius) throw new Exception("Gap in toxic trail");
        hero.x=poisonPools[2].x;hero.y=poisonPools[2].y;
        roll=RollDuration;StepPoisonPools(.05);roll=0;
        if(poisonLeft!=0) throw new Exception("Poison through dodge");
        double hp=hero.hp;Advance(60);
        if(hero.hp!=hp-HalfHeart || poisonLeft<=0) throw new Exception("Trail did not poison hero");
        hero.y+=65;
        WaitFor(OilMove.Exposed);Hit(100);Advance(166);
        if(hero.hp!=hp-1) throw new Exception("Wrong lingering poison");
        WaitFor(OilMove.Slam);
        boss.hp=OilHealth*.4;
        WaitFor(OilMove.Drift);
        if(shots.Count!=7) throw new Exception("Missing low-HP volley");
        WaitFor(OilMove.Columns);
        if(poisonPools.Count>0 || poisonLeft>0 || f.jets.Count<3) throw new Exception("Oil lifetime");
        poisonPools.Add(new Body(hero.x,hero.y,OilBoss){r=OilPoolRadius,t=OilLife});
        poisonLeft=1;poisonTick=.45;
        Strike(boss,10000,0);
        Advance(1);
        if(DoorsLocked(room) || shots.Count!=0 || f.jets.Count!=0 || poisonLeft!=0 || poisonPools.Count!=0)
            throw new Exception("Hazard after boss death");
        Advance(125);
        if(coins!=3) throw new Exception("Oil reward");
        DeveloperWarp(transitionRoom);
        hero.x=exitDoor.center.x-10;hero.y=exitDoor.center.y;
        Interact();
        if(mode!=Mode.Win) throw new Exception("Industrial victory");
        Debug.Log("PASS: oil gathering, locked pillars, rush, dodge, lingering poison, armor, exposed window, death, reward and victory");
    }
}
