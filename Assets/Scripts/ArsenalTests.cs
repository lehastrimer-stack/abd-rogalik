using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    void TestArsenal() {
        var oldRandom=rng;
        var oldPointer=(pointerX,pointerY);
        bool oldSound=soundOn;
        pointerX=double.NaN;
        soundOn=false;
        rng=new System.Random(812);
        StartRun();
        devDestination=SoundcheckId;
        ApplyDeveloperStart();
        if(room!=bossRoom || mode!=Mode.Build || !weaponTab || BuildCount!=weapons.Length || !Has(0))
            throw new Exception("Soundcheck launch");
        if(BuildPages>1) {
            TurnPage(1);
            InspectBuildAt(BuildSlot(BuildCount-1).center);
            if(buildIndex!=BuildCount-1 || BuildPage!=1 || BuildSlot(buildIndex).yMax>280) throw new Exception("Inventory page 2");
            BuildKey(KeyCode.RightArrow);
            if(buildIndex!=0 || BuildPage!=0) throw new Exception("Inventory wrap");
        }
        SelectBuildItem(29);
        Press(KeyCode.Return);
        if(weapon!=Weapon.Disco || mode!=Mode.Play) throw new Exception("Last inventory slot");
        if(shotArt.width!=weapons.Length*16 || shotArt.height!=32 || weapons.Length!=gunAbilities.Length
            || weapons.Length!=specialShots.Length || gunAbilities.Select(a=>a.name).Distinct().Count()!=weapons.Length)
            throw new Exception("Incomplete arsenal catalogue");
        Body RangeTarget(Weapon gun,int distance=108) {
            Change(Mode.Play);
            ResetCombat();
            Array.Clear(cd,0,cd.Length);
            Array.Clear(reloadLeft,0,reloadLeft.Length);
            for(int i=1;i<rounds.Length;i++) rounds[i]=weapons[i].capacity;
            Equip((int)gun);
            hero.x=center.x-112;hero.y=center.y;hero.hp=hero.max;
            foes.Clear();
            var actor=new Body(hero.x+distance,hero.y,Hooch){hp=10000,max=10000,t=30,stun=10};
            foes.Add(actor);
            mouse.x=actor.x;mouse.y=actor.y-MuzzleHeight;
            if(Blocked(actor.x,actor.y,6) || !ClearLine(hero,actor,0)) throw new Exception("Blocked test lane");
            return actor;
        }

        var failures=new List<string>();
        for(int i=1;i<weapons.Length;i++) {
            var gun=(Weapon)i;
            var spec=weapons[i];
            var icon=WeaponIcon(i);
            if(!icon || icon.width!=24 || icon.filterMode!=FilterMode.Point ||
                WrapText(spec.description,27).Length>4 || WrapText(gunAbilities[i].text,27).Length>2 ||
                (spec.description+gunAbilities[i].name+gunAbilities[i].text+specialShots[i].text)
                .Any(ch=>ch!=' ' && !InterfaceGlyphs.Contains(ch))) throw new Exception("Art/text "+gun);
            var modeDamage=new int[3];
            for(int action=0;action<3;action++) {
                var target=RangeTarget(gun);
                int initial=rounds[i];
                if(action==0) Attack(0);
                else Press(action==1?KeyCode.Space:KeyCode.Q);
                if(rounds[i]!=initial-(action==0?1:0) || cd[action]<=0 || pendingHits.Count!=0 ||
                    action==2 && (casts.Count!=1 || casts[0].gun!=gun))
                    throw new Exception($"Charge or wrong move {gun}, action {action}");
                if(action==0 && gun!=Weapon.Scan && target.hp!=target.max)
                    throw new Exception("Ranged attack applied instant damage "+gun);
                double timer=cd[action];
                keys.Add(KeyCode.Tab);Advance(24);keys.Clear();
                if(cd[action]!=timer || roundsInFlight.Any(p=>p.age>0) || casts.Any(c=>c.age>0))
                    throw new Exception("Pause advanced "+gun);
                Advance(390);
                double dealt=target.max-target.hp;
                modeDamage[action]=(int)Math.Round(dealt);
                if(dealt<=0 || double.IsNaN(dealt)) failures.Add(gun+" action "+action);
                if(action==0) {
                    ReloadGun(true);
                    Equip(0);
                    Advance(210);
                    if(rounds[i]!=spec.capacity || reloadLeft[i]!=0)
                        throw new Exception("Background reload "+gun);
                }
            }
            if(Environment.GetCommandLineArgs().Contains("--balance")) {
                var test=RangeTarget(gun);
                firing=true;
                double peak=0;
                for(int tick=0;tick<1200;tick++) {
                    test.x=hero.x+108; test.y=hero.y; test.stun=12;
                    Advance(1);
                    peak=Math.Max(peak,fields.Count+roundsInFlight.Count+followups.Count);
                }
                ReleaseTrigger();
                if(mode!=Mode.Play || test.hp<=0 || peak>200) throw new Exception("Sustained fire "+gun);
                Debug.Log($"BALANCE {gun,-10} normal {modeDamage[0],3} special {modeDamage[1],3} second {modeDamage[2],3} damage/s {(test.max-test.hp)/10,5:0.0} peak {peak}");
            }
        }
        if(failures.Count>0) throw new Exception("Missing distant hits: "+string.Join(", ",failures));
        Debug.Log($"PASS: {weapons.Length-1} ranged primaries, {specialShots.Length-1} special shots, {gunAbilities.Length-1} unique second skills, icons, pages, pauses and reloads");

        var mark=RangeTarget(Weapon.Paint);
        Attack(0);Advance(42);
        if(mark.marked<=0) throw new Exception("No paint");
        double before=mark.hp;
        Equip((int)Weapon.Kvass);Attack(0);Advance(45);
        if(Math.Abs(before-mark.hp-19.6)>.01) throw new Exception("Marked cross-weapon damage");
        var cold=RangeTarget(Weapon.Ice);
        for(int i=0;i<3;i++){Attack(0);Advance(37);}
        if(cold.hp>=cold.max-3*13 || cold.frost!=0 || cold.chilled!=0) throw new Exception("Third icicle");
        var kettle=RangeTarget(Weapon.Boiler);
        firing=true;Attack(0);Advance(27);
        if(!charging || rounds[(int)Weapon.Boiler]!=4) throw new Exception("Boiler fired prematurely");
        ReleaseTrigger();Advance(52);
        double quick=kettle.max-kettle.hp;
        firing=true;Attack(0);Advance(84);ReleaseTrigger();Advance(52);
        if(quick<=0 || kettle.max-kettle.hp<quick*3 || rounds[(int)Weapon.Boiler]!=2) throw new Exception("Boiler pressure");
        RangeTarget(Weapon.Tape);
        Attack(0);Advance(36);mouse.y-=15; Attack(0);Advance(5);
        var recorded=recording.ToArray();
        ReloadGun(true);Advance(125);
        if(recorded.Length!=2 || recording.Count!=0 || roundsInFlight.Count!=1 ||
            Math.Abs(roundsInFlight[0].angle-recorded[1])>.001 || followups.Count!=1 ||
            Math.Abs(followups[0].shot.angle-recorded[0])>.001) throw new Exception("Tape reversal");
        RangeTarget(Weapon.Tesla);
        TakeCard(Echo);TakeCard(4);
        Attack(2); Equip(0);Advance(12);
        if(casts.Count!=1 || casts[0].gun!=Weapon.Tesla || casts[0].power!=2 || pendingHits.Count>0)
            throw new Exception("Echo lost weapon identity");
        Advance(60);
        if(casts.Count>0 || pendingHits.Count>0) throw new Exception("Endless echo");
        RangeTarget(Weapon.Magnet);
        Attack(0);Advance(58);
        if(activeMagnets!=1 || MagneticDrag(new Bullet(foes[0],0,90))>=1) throw new Exception("Magnetic field");
        DeveloperWarp(entryRoom);
        if(activeMagnets!=0 || fields.Count!=0 || casts.Count!=0 || roundsInFlight.Count!=0 || followups.Count!=0)
            throw new Exception("Orphaned shots after room change");
        Debug.Log("PASS: paint switch, ice shatter, charge/release, reverse tape, echo ownership and room cleanup");
        TestDogCollision();
        TestTraining();
        TestEconomy();
        TestDeferredWeapon();
        rng=oldRandom;
        (pointerX,pointerY)=oldPointer;
        soundOn=oldSound;
    }

    void TestDeferredWeapon() {
        for(int i=0;i<3;i++) {
            StartRun();
            xp=Need;
            CheckLevel();
            int slot=Array.FindIndex(choices,IsTraining);
            if(slot<0 || choices.Count(IsTraining)!=1) throw new Exception("Wrong training count");
            (choices[i],choices[slot])=(choices[slot],choices[i]);
            PrepareWeaponBonuses(false);
            int id=choices[i],bonus=id-TrainingCard+1;
            var stats=offeredStats[i].ToArray();
            Press(KeyCode.Escape);
            ObtainWeapon(i+1);
            Press(KeyCode.U);
            if(choices[i]!=id || !stats.SequenceEqual(offeredStats[i]))
                throw new Exception("Re-equipping changed the saved offer");
            pointerX=88+i*152;pointerY=286;
            PrimaryClick();
            if(mode!=Mode.Level || upgradePoints!=1 || WeaponRank!=1)
                throw new Exception("Firing at a bonus spent a point");
            Press(KeyCode.Alpha1+i);
            if(mode!=Mode.Play || upgradePoints!=0 || firing || weaponRanks[0]!=1 ||
               weaponRanks[i+1]!=1+bonus || stats.Any(s=>weaponStats[i+1,(int)s]!=1))
                throw new Exception("Deferred bonuses did not apply only to equipped weapon");
        }
        Debug.Log("PASS: deferred levels after changing weapon, three card positions and accidental click protection");
    }

    void TestDogCollision() {
        StartRun();
        DeveloperWarp(bossRoom);
        var boss=foes.Single(IsSpeaker);
        boss.x=center.x+107;boss.y=center.y;boss.stun=20;
        hero.x=center.x-110;hero.y=center.y-16;
        boss.speaker=new SpeakerFight();
        boss.angle=Math.PI;
        ReleaseHound(boss);
        int full=shots.Count;
        Advance(23);
        if(hero.hp!=4 || shots.Any(b=>b.anim>=Hound.FormTime)) throw new Exception("Dogs hit during warning");
        Advance(50);
        var dog=shots[0].dog;
        var centerBead=shots.First(b=>Hound.points[b.bead].part=='C');
        ClearShotsAt(centerBead,11);
        int after=shots.Count;
        if(after==0 || after>=full || shots.Contains(centerBead)) throw new Exception("Cannot shoot a hole through a dog");
        Advance(16);
        if(shots.Count!=after || shots.Any(b=>b.dog!=dog)) throw new Exception("Broken dog regenerated");
        Advance(190);
        if(hero.hp>=4) throw new Exception("Dog missed a stationary player");
        Debug.Log("PASS: dog formation, partial parry, persistent gap and player collision");
    }

    void TestTraining() {
        StartRun();
        if(CaneDelay<=.25 || weaponRanks.Sum()!=1 || Armed) throw new Exception("Starting gear");
        ObtainWeapon(1);
        double initial=PelletPower(1),cadence=FireInterval(1),reach=RangeOf(1),reload=ReloadDuration(1),ability=CooldownFor(1,2);
        if(owned.Count!=0 || stacks.Sum()!=0) throw new Exception("Starting perks");
        int levelBefore=WeaponRank;
        for(int tier=0;tier<5;tier++) {
            choices=new[]{TrainingCard+tier,6,7};
            PrepareWeaponBonuses(false);
            if(offeredStats[1].Length!=0 || offeredStats[2].Length!=0 || offeredStats[0].Distinct().Count()!=tier+1)
                throw new Exception("Non-unique bonus list "+tier);
            upgradePoints=1;Change(Mode.Level);
            var statList=offeredStats.Select(a=>a.ToArray()).ToArray();
            Press(KeyCode.Escape);Press(KeyCode.U);
            if(offeredStats.Where((s,k)=>!s.SequenceEqual(statList[k])).Any())
                throw new Exception("Deferral rerolled bonuses");
            Press(KeyCode.Alpha1);
            if(WeaponRank!=levelBefore+tier+1 || weaponRanks[0]!=1 || upgradePoints!=0 || owned.Count!=0 || stacks.Sum()!=0)
                throw new Exception("Rank delta "+tier);
            levelBefore=WeaponRank;
        }
        if(PelletPower(1)<=initial || FireInterval(1)>=cadence || RangeOf(1)<=reach ||
            ReloadDuration(1)>=reload || CooldownFor(1,2)>=ability)
            throw new Exception("Weapon bonuses have no effect");
        Equip(0);
        if(WeaponRank!=1 || CaneDelay!=.39 || BasicPower(HitKind.Jab,CaneMultiplier)!=12)
            throw new Exception("Leaked gun stats into cane");
        Equip(1);
        for(int i=0;i<24;i++) {
            choices=new[]{TrainingCard+4,6,7};PrepareWeaponBonuses(false);
            upgradePoints=1;Change(Mode.Level);
            Choose(0);
        }
        int spent=0;
        for(int j=0;j<StatCount;j++) spent+=weaponStats[1,j];
        if(WeaponRank!=99 || spent!=98 || BonusCount(0)!=0) throw new Exception("Weapon cap");
        StartRun();
        if(weaponStats.Cast<int>().Any(x=>x!=0) || weaponRanks.Sum()!=1 || QuickSlot(1)!=-1)
            throw new Exception("Training survived restart");
        int[] tiers=new int[5];
        int[] actual=new int[5];
        for(int i=0;i<1000;i++) tiers[TierFromRoll(i)]++;
        var pool=Enumerable.Range(0,cards.Length).ToList();
        for(int i=0;i<10000;i++) actual[cards[DrawCard(pool,rarityWeights)].tier]++;
        if(!tiers.SequenceEqual(rarityWeights) || actual.Where((v,k)=>Math.Abs(10*tiers[k]-v)>170).Any())
            throw new Exception("Rarity weights");
        Debug.Log("PASS: stat counts 1 to 5, deferred offers, separate levels, hard cap 99, reset. Rarities / 10000 "+string.Join(",",actual));
    }

    void TestEconomy() {
        var stock=new HashSet<int>();
        for(int attempt=0;attempt<15;attempt++) {
            StartRun();
            if(shopGun<=0 || !HasShopGun) throw new Exception("Shop missing a gun");
            stock.Add(shopGun);
            foreach(var n in plan) {
                if(n.type>=ShopId) continue;
                room=plan.IndexOf(n);
                int amount=n.coinsLeft;
                DropRoomCoins(hero,true);
                DropRoomCoins(hero,true);
                if(n.loot!=null || n.drops.Count!=amount) throw new Exception("Room gun or missing reward");
                StepCoins(.25f);
            }
            if(coins!=FloorCoins || coins<GunPrice || coins>=GunPrice+ShopPrice || GunPrice!=2*ShopPrice)
                throw new Exception("Floor budget "+coins);
        }
        if(stock.Count<6) throw new Exception("Fixed gun stock");
        StartRun();
        int treasure=plan.FindIndex(n=>n.type==TreasureId);
        DeveloperWarp(treasure);
        var counts=new int[5];
        var skins=new HashSet<Texture2D>();
        for(int i=0;i<5;i++) {
            plan[room].chestTier=i;
            var shut=ChestArt(i,false);
            var open=ChestArt(i,true);
            if(!shut || !open || !skins.Add(shut) || !skins.Add(open) || shut.width!=42 || open.width!=42)
                throw new Exception("Missing chest skin "+i);
            for(int j=0;j<1000;j++) {
                var drop=RollLoot();
                if(drop.kind!=LootKind.Weapon) continue;
                if(drop.id<=0 || drop.id==shopGun || weaponRanks[drop.id]!=0)
                    throw new Exception("Duplicate treasure weapon");
                counts[i]++;
            }
            if(counts[i]<=500 || Math.Abs(counts[i]-10*gunChances[i])>58)
                throw new Exception("Chest rates "+i);
        }
        Debug.Log("PASS: unrepeatable room payouts, 15 runs, one shop gun, 10 chest sprites. Guns per 1000 chests "+string.Join(",",counts));
    }
}
