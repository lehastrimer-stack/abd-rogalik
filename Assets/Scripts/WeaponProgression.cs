using System;
using UnityEngine;

public partial class Abdrogalik {
    // Character perks and weapon training are separate. Only spending a level point
    // calls ApplyWeaponBonuses. Owning a gun starts it at level one.
    enum GunStat { Damage, Rate, Range, Handling, Recovery }
    const int StatCount=5;
    // Dedicated level offers occupy a separate id range and never enter the perk deck.
    const int TrainingCard=100;
    static bool IsTraining(int id)=>id>=TrainingCard && id<TrainingCard+StatCount;
    readonly int[,] weaponStats=new int[weapons.Length,StatCount];
    readonly GunStat[][] offeredStats=new GunStat[3][];
    readonly int[] offeredIds={-1,-1,-1};
    static readonly int[] rarityWeights={600,290,80,24,6};

    static int TierFromRoll(int draw) {
        for(int i=0;i<rarityWeights.Length;i++) if((draw-=rarityWeights[i])<0) return i;
        throw new ArgumentOutOfRangeException(nameof(draw));
    }

    static string BonusName(GunStat stat,bool cane) => stat switch {
        GunStat.Damage=>"Урон +15%",
        GunStat.Rate=>"Темп +12%",
        GunStat.Range=>"Дальность +8%",
        GunStat.Handling=>cane?"Ширина удара +12%":"Скор. перезарядки +15%",
        _=>"Скорость отката +12%"
    };

    // The chosen stat types stay with the card across deferrals. A saved point can
    // be used on a newly found gun without rerolling or changing the card's rarity.
    void PrepareWeaponBonuses(bool restore) {
        for(int i=0;i<3;i++) {
            int id=choices[i];
            if(restore && offeredIds[i]==id && offeredStats[i]!=null) continue;
            offeredIds[i]=id;
            if(!IsTraining(id)) { offeredStats[i]=Array.Empty<GunStat>(); continue; }
            var bag=new[]{GunStat.Damage,GunStat.Rate,GunStat.Range,GunStat.Handling,GunStat.Recovery};
            int count=1+id-TrainingCard;
            for(int j=0;j<count;j++) {
                int k=rng.Next(j,bag.Length);
                (bag[j],bag[k])=(bag[k],bag[j]);
            }
            Array.Resize(ref bag,count);
            offeredStats[i]=bag;
        }
    }

    int BonusCount(int choice) => Math.Min(MaxWeaponRank-WeaponRank,offeredStats[choice].Length);

    void ApplyWeaponBonuses(int choice) {
        if(mode!=Mode.Level || upgradePoints<=0 || !IsTraining(choices[choice]) || offeredIds[choice]!=choices[choice]) return;
        int slot=(int)weapon,count=BonusCount(choice);
        double previous=ReloadDuration(slot);
        for(int j=0;j<count;j++)
            weaponStats[slot,(int)offeredStats[choice][j]]++;
        weaponRanks[slot]+=count;
        if(reloadLeft[slot]>0 && previous>0) reloadLeft[slot]*=ReloadDuration(slot)/previous;
    }

    double Factor(int slot,GunStat stat,double value)=>1+value*weaponStats[slot,(int)stat];
    double PowerBoost(int slot)=>Factor(slot,GunStat.Damage,.15);
    double Reach(int slot)=>Factor(slot,GunStat.Range,.08);
    double RangeOf(int slot)=>weapons[slot].range*Reach(slot);
    double ReloadDuration(int slot)=>weapons[slot].reload/Factor(slot,GunStat.Handling,.15);
    double CooldownFor(int slot,int action)=>cooldown[action]/Factor(slot,GunStat.Recovery,.12);
    double FireInterval(int slot)=>Math.Max(.045,weapons[slot].interval*(delay/cooldown[0])/Factor(slot,GunStat.Rate,.12));
    double CaneDelay=>FireInterval((int)Weapon.Cane);
    double CaneArc(double radians)=>Math.Min(Math.PI,radians*Factor(0,GunStat.Handling,.12));
    double PelletPower(int slot)=>weapons[slot].power*PowerBoost(slot)+(damage-BaseDamage)/(double)weapons[slot].pellets;
    double CaneMultiplier=>.8*PowerBoost(0);
    int SwingRange=>(int)Math.Round((Has(2)?103:78)*Reach(0));
    int SecondRadius=>Has(4)?82:57;
    int WeaponRank=>weaponRanks[(int)weapon];
    const int BaseDamage=12;

    double BasicPower(HitKind kind,double multiplier) {
        int bonus=kind==HitKind.Jab?3:Has(Knuckles)?24:10;
        return (BaseDamage+bonus)*multiplier+(damage-BaseDamage);
    }
}
