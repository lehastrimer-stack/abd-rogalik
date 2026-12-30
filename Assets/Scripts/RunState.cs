using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    // Rebuild static geometry from the floor seed. Store changes to props by
    // their initial index, since barrels can move and furniture can disappear.
    [Serializable]
    struct SavedProp {
        public int index,x,y,wear;
        public double vx,vy,travel;
        public bool overturned,rolling;
    }

    [Serializable]
    sealed class RunState {
        [NonSerialized] public bool fromBackup;
        public bool yard,apartment,startedInApartment,mealUsed,heartSold;
        // Keep version-one bath and apartment saves readable, including direct starts.
        [System.Runtime.Serialization.OptionalField] public bool industrial,startedInIndustrial;
        public Location Destination=>industrial?Location.Industrial:apartment?Location.Apartment:Location.Bath;
        public int seed,floorNumber,room,level,xp,upgradePoints,coins,damage,shield,comboCount,shopGun;
        public Mode screen;
        public Body hero;
        public System.Random random;
        public double delay,speed,pepperTime,camX,camY,yardTime,entryTime;
        public float fireClock,fallRemaining,mapOpacity,revealTime;
        public Vector2 revealOrigin;
        public double mouseX,mouseY;
        public Weapon weapon;
        public int[] ranks,ammo,stats,stacks,owned,items,chestItems,spent,choices,deferred,offeredIds;
        public GunStat[][] offeredStats;
        public double[] reload,cd,abilitySpan;
        public Node[] rooms;
        public List<Body>[] occupants;
        public float[][] gates;
        public SavedProp[] props;
        public int teleportTarget,rollDirection,scanTicks,signalPhase,bankHits,activeMagnets;
        public float travelTime;
        public Vector2Int landing;
        public Vector2 jumpStart;
        public bool jab,faceLeft,faceUp,sidewaysStep,actionLeft;
        public double basicLock,roll,rollDelay,rollAngle,walkTime,idleTime,landingTime;
        public int action,impactFrame;
        public double actionTime,actionDuration,impactTime;
        public double recoil,barrelAngle,weaponNotice,spin,scanLeft,poisonLeft,poisonTick;
        public Body scanTarget,brokenSpeaker;
        public float brokenAt;
        public List<Bullet> shots;
        public List<PendingHit> hits;
        public List<Missile> missiles;
        public List<Vent> vents;
        public List<Body> bursts,cream,puddles;
        public List<Round> rounds;
        public List<Field> fields;
        public List<Cast> casts;
        public List<double> recording;
        public List<(Round shot,double delay)> followups;
        public List<StrikeFx> strikes;
        public List<GunEffect> effects;
        public int pirateReward,tradeIndex;
        public float pirateRewardUntil;
        public bool confirmTrade;
        public int[] exchange,payment;
    }

    Texture2D[] ActionSheets()=>new[]{artemJab,artemPunch,artemUpdate,artemCarbonara,artemInteract,
        artemHurt,artemShield,artemDeath,artemVictory,reach};

    RunState CaptureRun() {
        var s=new RunState {
            yard=village, hero=hero, yardTime=yardTime, entryTime=entryTime,
            faceLeft=faceLeft, faceUp=faceUp, sidewaysStep=sidewaysStep, walkTime=walkTime,
            idleTime=idleTime, landingTime=landingTime, roll=roll, rollDelay=rollDelay,
            rollAngle=rollAngle, rollDirection=rollDirection, jumpStart=jumpStart
        };
        if(village) return s;
        s.screen=mode is Mode.Level or Mode.Shop or Mode.Trade?mode:Mode.Play;
        s.seed=layoutSeed; s.random=rng; s.floorNumber=floorNumber; s.room=room;
        s.apartment=InApartment; s.industrial=InIndustrial;
        s.startedInApartment=startingLocation==Location.Apartment;
        s.startedInIndustrial=startingLocation==Location.Industrial;
        s.rooms=plan.ToArray(); s.occupants=occupants; s.gates=gateOpening;
        s.props=furniture.Select(p=>new SavedProp {
            index=p.layoutIndex,x=p.area.x,y=p.area.y,wear=p.wear,vx=p.vx,vy=p.vy,travel=p.travel,
            overturned=p.art==cover,rolling=p.art==rolling
        }).ToArray();
        s.camX=camX; s.camY=camY; s.fireClock=fireClock; s.fallRemaining=fallRemaining;
        s.mapOpacity=mapOpacity; s.mouseX=mouse.x; s.mouseY=mouse.y;
        s.weaponNotice=weaponNotice; s.revealTime=revealTime; s.revealOrigin=revealOrigin;
        s.teleportTarget=teleportTarget; s.travelTime=travelTime; s.landing=landing;
        s.level=level; s.xp=xp; s.upgradePoints=upgradePoints; s.coins=coins;
        s.damage=damage; s.speed=speed; s.delay=delay; s.mealUsed=mealUsed;
        s.shield=shield; s.comboCount=comboCount; s.pepperTime=pepperTime;
        s.shopGun=shopGun; s.heartSold=heartSold; s.weapon=weapon;
        s.owned=owned.ToArray(); s.items=items.ToArray(); s.chestItems=chestItems.ToArray();
        s.spent=spent.ToArray(); s.stacks=stacks; s.choices=choices; s.deferred=deferredChoices;
        s.offeredIds=offeredIds; s.offeredStats=offeredStats;
        s.ranks=weaponRanks; s.ammo=rounds; s.reload=reloadLeft; s.cd=cd; s.abilitySpan=abilitySpan;
        s.stats=new int[weaponStats.Length];
        Buffer.BlockCopy(weaponStats,0,s.stats,0,Buffer.ByteLength(weaponStats));
        s.basicLock=basicLock; s.jab=jab; s.recoil=recoil; s.barrelAngle=barrelAngle; s.spin=spin;
        s.scanLeft=scanLeft; s.scanTicks=scanTicks; s.scanTarget=scanTarget;
        s.signalPhase=signalPhase; s.bankHits=bankHits; s.activeMagnets=activeMagnets;
        s.poisonLeft=poisonLeft; s.poisonTick=poisonTick; s.puddles=poisonPools;
        s.shots=shots; s.hits=pendingHits; s.missiles=missiles; s.vents=vents;
        s.bursts=bursts; s.cream=cream; s.rounds=roundsInFlight; s.fields=fields;
        s.casts=casts; s.recording=recording; s.followups=followups;
        s.strikes=strikeEffects; s.effects=gunEffects; s.brokenSpeaker=brokenSpeaker; s.brokenAt=brokenAt;
        s.action=actionArt?Array.IndexOf(ActionSheets(),actionArt):-1;
        s.actionLeft=actionLeft; s.actionTime=actionTime; s.actionDuration=actionDuration;
        s.impactFrame=impactFrame; s.impactTime=impactTime;
        s.pirateReward=pirateReward; s.pirateRewardUntil=pirateRewardUntil;
        s.exchange=exchangeGuns.ToArray(); s.payment=payment.ToArray();
        s.tradeIndex=tradeIndex; s.confirmTrade=confirmTrade;
        return s;
    }

    void RestoreProps(SavedProp[] saved) {
        var layout=furniture.ToArray();
        var remaining=new HashSet<int>(saved.Select(p=>p.index));
        if(remaining.Count!=saved.Length || remaining.Any(i=>i<0 || i>=layout.Length))
            throw new InvalidDataException("Invalid furniture index");
        for(int i=0;i<layout.Length;i++)
            if(!remaining.Contains(i)) FillFloor(layout[i].area,true);
        foreach(var p in saved) {
            var a=layout[p.index].area;
            if(a.x!=p.x || a.y!=p.y) FillFloor(a,true);
        }
        furniture.Clear();
        foreach(var p in saved) {
            var prop=layout[p.index];
            prop.wear=p.wear; prop.vx=p.vx; prop.vy=p.vy; prop.travel=p.travel;
            if(p.overturned) prop.art=cover;
            if(p.rolling) {
                prop.art=rolling;
                prop.area.position=new Vector2Int(p.x,p.y);
                FillFloor(prop.area,false);
            }
            if(prop.art==chest) {
                int i=Array.FindIndex(interiors,a=>a.Contains(prop.area.position));
                if(i>=0 && plan[i].opened) {
                    prop.art=chestOpen;
                    prop.variant=ChestArt(plan[i].chestTier,true);
                }
            }
            furniture.Add(prop);
        }
    }

    void RestoreRun(RunState s) {
        if(s.yard) {
            OpenYard();
            picked=true; yardTime=s.yardTime; entryTime=s.entryTime;
            Change(Mode.Yard);
        } else {
            StartRun(s.Destination,s.seed);
            RestoreFloor(s);
        }
        hero=s.hero;
        recoveredBackup=s.fromBackup;
        faceLeft=s.faceLeft; faceUp=s.faceUp; sidewaysStep=s.sidewaysStep; walkTime=s.walkTime;
        idleTime=s.idleTime; landingTime=s.landingTime; roll=s.roll; rollDelay=s.rollDelay;
        rollAngle=s.rollAngle; rollDirection=s.rollDirection; jumpStart=s.jumpStart;
        // Never synthesize held keys or a held trigger on a new process.
        keys.Clear(); firing=charging=false;
        nextSave=Time.realtimeSinceStartup+SaveInterval;
    }

    void RestoreFloor(RunState s) {
        if(s.rooms.Length!=plan.Count || s.occupants.Length!=plan.Count || s.gates.Length!=plan.Count ||
           s.room<0 || s.room>=plan.Count || s.floorNumber<1 ||
           s.stats.Length!=weaponStats.Length || s.ranks.Length!=weapons.Length ||
           (uint)s.weapon>=weapons.Length || s.ranks[(int)s.weapon]<1)
            throw new InvalidDataException("Incompatible run");
        for(int i=0;i<plan.Count;i++) {
            var a=plan[i]; var b=s.rooms[i];
            if(a.cell!=b.cell || a.type!=b.type || a.shape!=b.shape || a.pattern!=b.pattern ||
               !a.links.SequenceEqual(b.links) || s.gates[i].Length!=a.links.Count)
                throw new InvalidDataException("Floor layout changed");
        }
        rng=s.random; floorNumber=s.floorNumber;
        startingLocation=s.startedInIndustrial?Location.Industrial:s.startedInApartment?Location.Apartment:Location.Bath;
        plan.Clear(); plan.AddRange(s.rooms);
        occupants=s.occupants; gateOpening=s.gates; room=s.room; foes=occupants[room];
        center.x=origins[room].x+240; center.y=origins[room].y+135;
        camX=s.camX; camY=s.camY; fireClock=s.fireClock; fallRemaining=s.fallRemaining; fadeRemaining=0;
        teleportTarget=s.teleportTarget; travelTime=s.travelTime; landing=s.landing;
        RestoreProps(s.props);
        if(secretRoom>=0 && !plan[secretRoom].hidden) FillFloor(SecretGate,true);
        visitedCount=plan.Count(n=>n.visited);
        ResetRoomFog();
        for(int i=0;i<plan.Count;i++) if(i!=room && plan[i].visited) MapRoom(i);
        MapRoom(room);
        weaponNotice=s.weaponNotice; revealTime=s.revealTime; revealOrigin=s.revealOrigin;
        ResetMinimap(); InvalidatePaths(); mapOpacity=s.mapOpacity;
        mouse.x=s.mouseX; mouse.y=s.mouseY;

        level=s.level; xp=s.xp; upgradePoints=s.upgradePoints; coins=s.coins;
        damage=s.damage; speed=s.speed; delay=s.delay; mealUsed=s.mealUsed;
        shield=s.shield; comboCount=s.comboCount; pepperTime=s.pepperTime;
        shopGun=s.shopGun; heartSold=s.heartSold; weapon=s.weapon;
        owned.UnionWith(s.owned); items.UnionWith(s.items); chestItems.UnionWith(s.chestItems);
        spent.UnionWith(s.spent); s.stacks.CopyTo(stacks,0); choices=s.choices; deferredChoices=s.deferred;
        s.offeredIds.CopyTo(offeredIds,0); s.offeredStats.CopyTo(offeredStats,0);
        s.ranks.CopyTo(weaponRanks,0); s.ammo.CopyTo(rounds,0); s.reload.CopyTo(reloadLeft,0);
        s.cd.CopyTo(cd,0); s.abilitySpan.CopyTo(abilitySpan,0);
        Buffer.BlockCopy(s.stats,0,weaponStats,0,Buffer.ByteLength(weaponStats));
        basicLock=s.basicLock; jab=s.jab; recoil=s.recoil; barrelAngle=s.barrelAngle; spin=s.spin;
        scanLeft=s.scanLeft; scanTicks=s.scanTicks; scanTarget=s.scanTarget;
        signalPhase=s.signalPhase; bankHits=s.bankHits; activeMagnets=s.activeMagnets;
        poisonLeft=s.poisonLeft; poisonTick=s.poisonTick;
        void Restore<T>(List<T> target,IEnumerable<T> saved) { target.Clear(); target.AddRange(saved); }
        Restore(shots,s.shots); Restore(pendingHits,s.hits); Restore(missiles,s.missiles);
        Restore(vents,s.vents); Restore(bursts,s.bursts); Restore(cream,s.cream);
        Restore(poisonPools,s.puddles); Restore(roundsInFlight,s.rounds); Restore(fields,s.fields);
        Restore(casts,s.casts); Restore(recording,s.recording); Restore(followups,s.followups);
        Restore(strikeEffects,s.strikes); Restore(gunEffects,s.effects);
        brokenSpeaker=s.brokenSpeaker; brokenAt=s.brokenAt;
        actionArt=s.action<0?null:ActionSheets()[s.action];
        actionLeft=s.actionLeft; actionTime=s.actionTime; actionDuration=s.actionDuration;
        impactFrame=s.impactFrame; impactTime=s.impactTime;
        pirateReward=s.pirateReward; pirateRewardUntil=s.pirateRewardUntil;
        Restore(exchangeGuns,s.exchange); Restore(payment,s.payment);
        tradeIndex=s.tradeIndex; confirmTrade=s.confirmTrade;
        if(s.screen==Mode.Level) PrepareCardText();
        mode=s.screen;
    }
}
