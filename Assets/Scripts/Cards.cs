using System;
using System.Collections.Generic;
using System.Linq;

public partial class Abdrogalik {
    const int Sweep=10, Knuckles=11, Landing=12, QuickRoll=13, Venom=14, Catalyst=15,
        Echo=16, Hotfix=17, Crust=18, Pepper=19, Combo=20, Parry=21, Armor=22, Rage=23,
        Toxin=24, Fumes=25;
    // Tier: common, uncommon, rare, epic, legendary. Only the four stats can stack.
    readonly (string title,string text,int tier,int requires)[] cards={
        ("Второй приём","Открывает второй приём оружия",1,-1),
        ("Карбонара","Восстанавливает одно сердце. Один раз за этаж",1,-1),
        ("Длинная трость","Дальность замаха +25. Спецвыстрел летит на 25% дальше",0,-1),
        ("Золотой набалдашник","Замах и спецвыстрел оглушают на 0,7 с",1,-1),
        ("Массовый релиз","Зона второго приёма шире на 25",1,0),
        ("Двойной сыр","Карбонара лечит ещё на полсердца",0,1),
        ("Сила","Урон обычных атак +5",0,-1),
        ("Темп","Частота обычных атак +25%",0,-1),
        ("Разгон","Скорость +12",0,-1),
        ("Запас сил","Добавляет одно полное сердце",0,-1),
        ("Вертушка","Замах бьёт по кругу. Урон спецвыстрела +30%",3,-1),
        ("Кастет","Удар кулаком наносит ещё 14 урона",0,-1),
        ("Сейсмолог","После переката удар на 24 вокруг Артёма",1,-1),
        ("Скользкий пол","Перезарядка переката 0,55 с вместо 0,72",2,-1),
        ("Ржавая трость","Тычок тростью отравляет цель на 3 с",1,-1),
        ("Реагент","Прямой урон по отравленным +50%",3,-1),
        ("Двойная проводка","Второй приём повторяется через 0,4 с",4,0),
        ("Горячая правка","Убийство сокращает откат второго приёма на 1,5 с",2,0),
        ("Сырная корка","Карбонара даёт щит на один удар даже при полном здоровье",3,1),
        ("Чёрный перец","После карбонары прямой урон +50% на 6 с",1,1),
        ("Правило трёх","Каждая третья обычная атака наносит двойной урон",3,-1),
        ("Отбойник","Замах и спецвыстрел сбивают вражеские пули",2,-1),
        ("Бронный халат","Щит на один удар при входе в новый бой",4,-1),
        ("На пределе","При 40% здоровья и ниже прямой урон +50%",2,-1),
        ("Концентрат","Яд наносит 24 урона в секунду вместо 12",3,-1),
        ("Паровой след","После переката яд на 3 с в радиусе 70",2,-1)
    };
    readonly (int a,int b,string title,string text)[] pairs={
        (2,Sweep,"Карусель","Замах +25 урона. Бонус спецвыстрела растёт до 50%"),
        (3,Knuckles,"Нокаут","Замах почти не отталкивает. Тройной урон кулаком по оглушённым"),
        (Landing,QuickRoll,"Раскат","Приземление оглушает на 0,6 с и бьёт в радиусе 90"),
        (Venom,Catalyst,"Заражение","Отравленный враг при гибели заражает соседей на 4 с"),
        (4,Echo,"Крах сервера","Повтор второго приёма наносит двойной урон"),
        (5,Crust,"Сырный доспех","Карбонара даёт два заряда щита вместо одного"),
        (Hotfix,Pepper,"Обеденный перерыв","Карбонара мгновенно сбрасывает откат второго приёма"),
        (Combo,Parry,"Третий лишний","Каждая третья обычная атака стирает пули в радиусе 90"),
        (Armor,Rage,"Последний рубеж","При потере заряда щита удар на 45 в радиусе 100"),
        (Toxin,Fumes,"Газовая атака","Яд переката действует 6 с в радиусе 110")
    };
    readonly int[] stacks=new int[4];
    int shield,comboCount;
    double pepperTime;
    double RollDelay => Has(QuickRoll)?.55:.72;
    bool Has(int id) => owned.Contains(id);
    bool Repeatable(int id) => id>=6 && id<=9;
    int Partner(int id) {
        foreach(var p in pairs) {
            if(id==p.a) return p.b;
            if(id==p.b) return p.a;
        }
        return -1;
    }
    bool Paired(int id) => Has(id) && Has(Partner(id));
    List<int> AvailableCards() => Enumerable.Range(0,cards.Length).Where(i=>!Has(i) &&
        (cards[i].requires<0 || Has(cards[i].requires))).ToList();

    int DrawCard(List<int> pool,int[] weights,bool preferPartner=false) {
        var groups=pool.GroupBy(i=>cards[i].tier).ToArray();
        int draw=rng.Next(groups.Sum(g=>weights[g.Key]));
        var group=groups.First(g=>(draw-=weights[g.Key])<0);
        if(preferPartner) {
            var partners=group.Where(i=>Has(Partner(i))).ToList();
            if(partners.Count>0) return partners[rng.Next(partners.Count)];
        }
        return group.ElementAt(rng.Next(group.Count()));
    }

    void OfferCards(int[] saved=null) {
        var pool=AvailableCards();
        // A chest may have granted a unique card while the level was deferred.
        if(saved!=null) pool.RemoveAll(i=>saved.Contains(i));
        choices=saved??new int[3];
        for(int slot=0;slot<3;slot++) {
            if(saved!=null && !Has(choices[slot]) &&
               !(IsTraining(choices[slot]) && WeaponRank==MaxWeaponRank)) continue;
            if(saved==null && slot==2 && WeaponRank<MaxWeaponRank) {
                choices[slot]=TrainingCard+TierFromRoll(rng.Next(1000));
                continue;
            }
            int id;
            bool skillSlot=saved==null?slot==0:choices[slot]<2;
            if(skillSlot && (pool.Contains(0) || pool.Contains(1))) id=Has(0)?1:Has(1)?0:rng.Next(2);
            else id=DrawCard(pool,rarityWeights,slot==1 && rng.Next(2)==0);
            choices[slot]=id;
            pool.Remove(id);
        }
        // Keep forced offers from always occupying the same hotkey.
        if(saved==null) for(int i=2;i>=1;i--) {
            int j=rng.Next(i+1);
            (choices[i],choices[j])=(choices[j],choices[i]);
        }
        PrepareWeaponBonuses(saved!=null);
        PrepareCardText();
        Change(Mode.Level);
    }
    void TakeCard(int id) {
        if(!Repeatable(id)) {
            owned.Add(id);
            if(id==Armor) shield=Math.Max(1,shield);
            return;
        }
        stacks[id-6]++;
        if(id==6) damage+=5;
        if(id==7) delay/=1.25;
        if(id==8) speed+=12;
        if(id==9) AddHeart();
    }
}
