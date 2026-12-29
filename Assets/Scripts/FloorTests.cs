using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    void TestHallDeck() {
        var oldRandom=rng;
        rng=new System.Random(28743);
        var seen=new HashSet<int>();
        var layouts=new HashSet<string>();
        int draws=FirstNewHall-1+HallCount;
        int checkedHalls=0;
        StartRun();
        for(int pass=0;pass<16;pass++) {
            if(pass>0) EnterFloor();
            var thisFloor=new HashSet<int>();
            for(int t=BaconXL;t<=Sunflower;t++)
                if(occupants.Sum(list=>list.Count(e=>e.type==t))!=1)
                    throw new Exception($"Missing or duplicate foe {t}, floor {pass}");
            for(int i=1;i<plan.Count;i++) {
                if(!Shaped(i)) continue;
                int id=plan[i].pattern;
                if(!thisFloor.Add(id)) throw new Exception($"Duplicate layout {id}, floor {pass}");
                if(id>0 && seen.Count<draws && !seen.Add(id)) throw new Exception("Premature reshuffle");
                if(id>=FirstNewHall) {
                    var o=origins[i];
                    var heights=decking.Where(a=>InRoom(a,i)).Select(a=>a.height);
                    var holes=pits.Where(a=>InRoom(a,i)).Select(a=>$"{a.x-o.x},{a.y-o.y},{a.width},{a.height}");
                    layouts.Add(string.Join(",",heights)+" / "+string.Join(" ",holes));
                }
                TestFootpaths(i);
                checkedHalls++;
            }
            if(seen.Count==draws && pass>=9) break;
        }
        if(layouts.Count!=HallCount || seen.Count!=draws)
            throw new Exception($"Found {layouts.Count} distinct new halls in {seen.Count} draws");
        Debug.Log($"PASS: {layouts.Count} new geometries, no duplicates before reshuffle, {checkedHalls} halls with reachable doors, pads, enemies and all six snacks on each floor");
        rng=oldRandom;
    }

    // Flood-fill the actual walkable space at the hero's radius, including
    // furniture collisions. Do not rely on graph connectivity or roll over gaps.
    void TestFootpaths(int i) {
        var o=origins[i];
        const int stride=4,w=480/stride,h=270/stride;
        var visited=new bool[w,h];
        var q=new Queue<Vector2Int>();
        void Visit(int x,int y) {
            if(x<0 || y<0 || x>=w || y>=h || visited[x,y] || Blocked(o.x+x*stride,o.y+y*stride,6)) return;
            visited[x,y]=true;
            q.Enqueue(new Vector2Int(x,y));
        }
        Visit(240/stride,40/stride);
        while(q.Count>0) {
            var p=q.Dequeue();
            Visit(p.x-1,p.y);Visit(p.x+1,p.y);Visit(p.x,p.y-1);Visit(p.x,p.y+1);
        }
        void Check(Vector2 p,string what) {
            var local=p-o;
            int x=Mathf.RoundToInt(local.x/stride),y=Mathf.RoundToInt(local.y/stride);
            for(int a=Math.Max(0,x-2);a<=Math.Min(w-1,x+2);a++)
                for(int b=Math.Max(0,y-2);b<=Math.Min(h-1,y+2);b++)
                    if(visited[a,b]) return;
            var grid=new System.Text.StringBuilder();
            for(int row=0;row<h;row+=2) {
                for(int col=0;col<w;col+=2) {
                    int u=o.x+col*stride,v=o.y+row*stride;
                    grid.Append(Math.Abs(col-x)<2 && Math.Abs(row-y)<2?'X':
                        visited[col,row]?'.':OverPit(u,v,0)?'~':Blocked(u,v,6)?'#':'?');
                }
                grid.AppendLine();
            }
            Debug.Log("HALL MAP\n"+grid);
            throw new Exception($"Unreachable {what} at {local}, room {i} layout {plan[i].pattern} seed {plan[i].shape}");
        }
        Check(plan[i].pad,"pad");
        for(int j=0;j<doors[i].Length;j++) {
            var dir=plan[plan[i].links[j]].cell-plan[i].cell;
            Check(doors[i][j].center-(Vector2)dir*20,"door");
        }
        foreach(var e in occupants[i]) {
            if(Blocked(e.x,e.y,e.r)) throw new Exception($"Embedded enemy {e.type} in layout {plan[i].pattern}");
            Check(new Vector2((float)e.x,(float)e.y),"spawn");
        }
        foreach(var gap in pits) if(InRoom(gap,i))
            if(Blocked(gap.x,gap.y,0,true) || Blocked(gap.xMax-1,gap.yMax-1,0,true))
                throw new Exception($"Pit outside floor in layout {plan[i].pattern}");
    }

    void TestFloorFeatures() {
        var oldRandom=rng;
        var oldPage=menuPage;
        var saved=BindingSave();
        int oldSeen=seenMask;
        rng=new System.Random(10172);
        if(!sandboxRun) throw new Exception("Test must not write preferences");
        int wasd=Array.FindIndex(bindings,k=>k.key==KeyCode.W);
        Bind(wasd,KeyCode.Mouse1);
        if(Bound(KeyCode.Mouse1)!=KeyCode.W || Bound(KeyCode.W)!=KeyCode.Mouse1)
            throw new Exception("Mouse / movement swap");
        Bind(wasd,KeyCode.UpArrow);
        var remap=BindingSave();
        Bind(wasd,KeyCode.Escape);
        if(remap!=BindingSave()) throw new Exception("Reserved cancel key");
        LoadBindings("invalid");
        if(Bound(KeyCode.W)!=KeyCode.W) throw new Exception("Invalid control recovery");
        LoadBindings(remap);
        if(Bound(KeyCode.W)!=KeyCode.UpArrow || physical.Distinct().Count()!=bindings.Length)
            throw new Exception("Bindings did not survive a round trip");
        LoadBindings(saved);

        StartRun();
        seenMask=0;OpenBook();
        if(book.Count!=0 || notes.Length!=devEnemies.Length) throw new Exception("Spoiler in empty bestiary");
        menuPage=oldPage;
        DeveloperWarp(0);
        var expected=foes.Select(e=>e.type).Distinct().OrderBy(t=>t).ToArray();
        OpenBook();
        if(expected.Length==0 || !book.SequenceEqual(expected)) throw new Exception("Bestiary did not record first sight");
        menuPage=oldPage;
        int seenFirst=seenMask;
        StartRun();
        if(seenMask!=seenFirst) throw new Exception("New run erased encounters");

        var person=hero;
        int floorSeed=plan[0].shape;
        TakeCard(1);
        Attack(3);
        if(mealUsed) throw new Exception("Wasted a meal at full health");
        hero.hp=1;Attack(3);
        if(hero.hp!=2 || !mealUsed) throw new Exception("Meal not consumed");
        Advance(120*35);Attack(3);
        if(hero.hp!=2 || !mealUsed) throw new Exception("Meal on timer");
        ObtainWeapon((int)Weapon.Duck);
        coins=16;level=4;xp=1;upgradePoints=1;
        OpenUpgrades();
        int choice=Array.FindIndex(choices,IsTraining);
        if(choice<0 || choices.Count(IsTraining)!=1) throw new Exception("Missing separate weapon card");
        int rank=WeaponRank+BonusCount(choice);
        Choose(choice);
        if(WeaponRank!=rank || !Armed || !Has(1)) throw new Exception("Rank before lift");
        DeveloperWarp(bossRoom);DeveloperClearRoom();DeveloperWarp(transitionRoom);
        hero.x=exitDoor.center.x-13;hero.y=exitDoor.center.y;
        Attack(3);
        if(!NearExit || hero.hp!=2 || !mealUsed) throw new Exception("Changing rooms refreshed the meal");
        Interact();
        if(hero!=person || hero.hp!=2 || mealUsed || !Has(1) || weapon!=Weapon.Duck ||
            level!=4 || xp!=1 || WeaponRank!=rank || coins!=16 || floorNumber!=2 ||
            room!=entryRoom || floorSeed==plan[0].shape || plan.Any(n=>n.fallen.Count>0) ||
            !plan[secretRoom].hidden || !InApartment || !HasShopGun || heartSold ||
            !occupants.Any(group=>group.Any(e=>ApartmentFoe(e.type))))
            throw new Exception("Lift did not reset the floor and preserve the build");
        Attack(3);
        if(hero.hp!=3 || !mealUsed) throw new Exception("Meal not restored on new floor");
        Debug.Log("PASS: 22 control bindings, collision swap, bestiary first sights / persistence, one meal per floor, retained HP, guns, ranks, cards, coins and fresh lift layout");
        Change(Mode.Pause);menuPage=MenuPage.Restart;ActivatePause(0);
        if(InApartment || !HasShopGun || heartSold || floorNumber!=1) throw new Exception("Fresh bath stock");
        menuPage=oldPage;
        TestNewOpponents();
        seenMask=oldSeen;menuPage=oldPage;rng=oldRandom;
    }

    void TestNewOpponents() {
        const double dt=1.0/120;
        DeveloperWarp(bossRoom);DeveloperClearRoom();
        Body Setup(int type,int distance=120) {
            DeveloperClearRoom();
            hero.x=center.x-distance;hero.y=center.y;hero.hp=hero.max;hero.t=0;
            var target=new Body(center.x,center.y,type);
            foes.Add(target);
            return target;
        }
        void Step(Body target,int ticks) { for(int i=0;i<ticks;i++) EnemyTick(target,dt); }
        var bacon=Setup(Bacon,40);
        bacon.cast=2.04;
        Step(bacon,90);
        if(!bacon.fleeing || bacon.cast!=0 || bacon.Dist(hero)<=76 || missiles.Count!=0)
            throw new Exception("Bacon failed to break off and retreat");
        Step(bacon,50);
        if(bacon.fleeing || bacon.Dist(hero)<BaconSafe || missiles.Count!=0)
            throw new Exception("Bacon stopped too soon");
        Step(bacon,105);
        if(missiles.Count!=12) throw new Exception("Bacon did not resume at range");

        var giant=Setup(BaconXL);
        Step(giant,110);
        if(giant.snack.dash<=0 || giant.hp<200) throw new Exception("Bacon XXL charge");
        Step(giant,175);
        if(shots.Count!=7 || giant.snack.rest<=0) throw new Exception("Fan after XXL impact");
        var onion=Setup(OnionXL);
        Step(onion,72);
        if(missiles.Count!=3 || onion.hp<200) throw new Exception("Onion triple throw");
        TickMissiles(1.43);
        if(!InCream() || cream.Count!=3) throw new Exception("Onion puddles");
        TickCream(3.1);
        if(cream.Count>0 || InCream()) throw new Exception("Puddles never expire");
        var cheese=Setup(CheeseXL);
        Step(cheese,163);
        if(shots.Count!=17 || cheese.hp<200) throw new Exception("Missing first cheese ring");
        Step(cheese,65);
        if(shots.Count!=34 || shots[0].angle==shots[17].angle || cheese.snack.rest<1.6)
            throw new Exception("Cheese gaps or recovery");
        var fish=Setup(Sprat);
        if(fish.r!=bacon.r || FoeHeight(fish.type)!=FoeHeight(Bacon)) throw new Exception("Tin size");
        Step(fish,81);double aim=fish.angle;hero.y+=69;Step(fish,65);
        if(shots.Count!=1 || shots[0].angle!=aim || fish.snack.rest<=0)
            throw new Exception("Fishbone aim did not lock");
        var milk=Setup(Medic);
        var ally=new Body(center.x+31,center.y,Blue){hp=20};
        foes.Add(ally);
        Step(milk,85);
        if(!milk.snack.healing || ally.hp<=20) throw new Exception("No treatment");
        double hp=ally.hp;
        Strike(milk,2,0);
        if(milk.snack.healing || milk.flash<=0) throw new Exception("Impact did not interrupt healer");
        Step(milk,40);
        if(ally.hp!=hp) throw new Exception("Treatment persisted after hit");
        milk=Setup(Medic);Step(milk,65);
        if(shots.Count!=3) throw new Exception("No backup attack");
        var seeds=Setup(Sunflower);
        Step(seeds,60);
        if(shots.Count!=2) throw new Exception("Seed pair");
        var shot=shots[0];
        shot.x=center.x+Court/2-4;shot.y=center.y+80;shot.angle=0;
        if(Expired(shot,.04) || !shot.bounced || Math.Cos(shot.angle)>=0) throw new Exception("No ricochet");
        shot.angle=0;
        if(!Expired(shot,.04)) throw new Exception("Extra ricochet");

        var victim=Setup(BaconXL);victim.t=15;
        Strike(victim,35,0);
        if(victim.flash!=HitFlashTime || victim.flinchStrength<=1 || shakeLeft<=0) throw new Exception("No hit feedback");
        Advance(18);
        if(victim.flash>0) throw new Exception("Stuck flash");
        var fallen=plan[room].fallen;
        DeathArt(victim);
        DeathArt(new Body(victim.x+15,victim.y,Lemon));
        if(fallen.Count!=1 || fallen[0].type!=BaconXL) throw new Exception("Explosion left a corpse");
        DeveloperWarp(0);DeveloperWarp(bossRoom);
        if(plan[room].fallen.Count!=1) throw new Exception("Lost body after re-entry");
        Debug.Log("PASS: bacon safe range, 3 giant attack patterns, aim lock, healer interruption, single seed bounce, damage flash and persistent remains");
    }
}
