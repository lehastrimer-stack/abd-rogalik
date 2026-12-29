using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    const int BuildColumns=6,BuildRows=5,PageSize=BuildColumns*BuildRows;
    int BuildPage=>Mathf.Max(buildIndex,0)/PageSize;
    int BuildPages=>Mathf.Max(1,(BuildCount+PageSize-1)/PageSize);
    static readonly Rect previousBuildPage=new(16,295,54,24),nextBuildPage=new(221,295,54,24);
    void TurnPage(int direction) {
        int page=Mathf.Clamp(BuildPage+direction,0,BuildPages-1);
        if(page!=BuildPage) SelectBuildItem(Mathf.Min(page*PageSize+buildIndex%PageSize,BuildCount-1));
    }
    readonly List<(int id,bool shop)> buildCards=new List<(int,bool)>();
    readonly List<int> buildWeapons=new List<int>();
    enum BuildTab { Cards, Weapons, Stats }
    BuildTab buildTab;
    bool weaponTab=>buildTab==BuildTab.Weapons;
    int BuildCount => weaponTab?buildWeapons.Count:buildTab==BuildTab.Cards?buildCards.Count:0;
    int buildIndex,buildPartnerIndex;
    Vector2 buildPointer;
    (string[] title,string[] text,string note) buildDetail;
    string[] buildBonus;
    static readonly Rect buildBack=new Rect(87,295,117,24);
    static readonly Rect equipButton=new Rect(299,294,159,23);
    static readonly Rect[] buildTabs={new(15,15,99,22),new(118,15,79,22),new(201,15,76,22)};

    void SelectBuildTab(BuildTab tab) {
        buildTab=tab;
        buildIndex=buildPartnerIndex=-1;
        buildBonus=null;
        SelectBuildItem(weaponTab?buildWeapons.IndexOf((int)weapon):0);
    }

    void OpenBuild() {
        beforeBuild=mode;
        buildCards.Clear();
        for(int id=0;id<cards.Length;id++)
            if(Repeatable(id)?stacks[id-6]>0:Has(id)) buildCards.Add((id,false));
        for(int id=0;id<shopCards.Length;id++)
            if(items.Contains(id)) buildCards.Add((id,true));
        buildWeapons.Clear();
        for(int i=0;i<weaponRanks.Length;i++) if(weaponRanks[i]>0) buildWeapons.Add(i);
        Change(Mode.Build);
        buildPointer=BuildPointer;
        SelectBuildTab(BuildTab.Cards);
    }

    void SelectBuildItem(int index) {
        if(index<0 || index>=BuildCount || index==buildIndex) return;
        if(buildIndex>=0) Sound(Fx.Focus,.62f);
        buildIndex=index;
        if(weaponTab) return;
        var (id,shop)=buildCards[index];
        // Shop items share numeric IDs with regular cards, but cannot complete a pair.
        buildPartnerIndex=shop?-1:buildCards.IndexOf((Partner(id),false));
        buildBonus=null;
        if(shop) {
            buildDetail=(shopCards[id].title,shopCards[id].text,chestItems.Contains(id)?"ИЗ СУНДУКА":"ЛАВКА МАНАКОВА");
            return;
        }
        buildDetail=CardText(id,true);
        if(buildPartnerIndex>=0) {
            foreach(var pair in pairs) if(pair.a==id || pair.b==id) {
                buildBonus=WrapText(pair.text,25);
                break;
            }
        }
    }

    void BuildKey(KeyCode key) {
        if(key==KeyCode.Escape || key==KeyCode.B) {
            Sound(Fx.Back);
            Change(beforeBuild);
            if(mode==Mode.Pause) ShowMainPage(PauseBuildIndex);
            return;
        }
        if(key==KeyCode.Tab) {
            SelectBuildTab(buildTab==BuildTab.Stats?BuildTab.Cards:buildTab+1);
            Sound(Fx.Focus,.62f);
            return;
        }
        int count=BuildCount;
        if(count==0) return;
        if(weaponTab && (key==KeyCode.Return || key==KeyCode.KeypadEnter)) {
            Equip(buildWeapons[buildIndex]);
            BuildKey(KeyCode.Escape);
            return;
        }
        if(key==KeyCode.LeftArrow || key==KeyCode.A) SelectBuildItem((buildIndex+count-1)%count);
        if(key==KeyCode.RightArrow || key==KeyCode.D) SelectBuildItem((buildIndex+1)%count);
        if(key==KeyCode.UpArrow || key==KeyCode.W) SelectBuildItem(buildIndex-BuildColumns);
        if(key==KeyCode.DownArrow || key==KeyCode.S) {
            int nextRow=(buildIndex/BuildColumns+1)*BuildColumns;
            if(nextRow<count) SelectBuildItem(Mathf.Min(buildIndex+BuildColumns,count-1));
        }
    }

    static readonly KeyCode[] buildKeys={KeyCode.Tab,KeyCode.Escape,KeyCode.B,KeyCode.LeftArrow,KeyCode.RightArrow,
        KeyCode.UpArrow,KeyCode.DownArrow,KeyCode.A,KeyCode.D,KeyCode.W,KeyCode.S,KeyCode.Return,KeyCode.KeypadEnter};
    static Rect BuildSlot(int index)=>new Rect(16+index%BuildColumns*44,53+index%PageSize/BuildColumns*45,39,39);
    Vector2 BuildPointer {
        get {
            var p=Input.mousePosition;
            return (new Vector2(p.x,Screen.height-p.y)-offset)/scale;
        }
    }

    void InspectBuildAt(Vector2 point) {
        for(int i=BuildPage*PageSize;i<Mathf.Min(BuildCount,(BuildPage+1)*PageSize);i++) if(BuildSlot(i).Contains(point)) {
            SelectBuildItem(i);
            return;
        }
    }

    void BuildInput() {
        var p=BuildPointer;
        bool moved=p!=buildPointer;
        buildPointer=p;
        foreach(var key in buildKeys) {
            var bound=Bound(key);
            if(bound>=KeyCode.Mouse0 || bound is KeyCode.UpArrow or KeyCode.DownArrow or KeyCode.LeftArrow or KeyCode.RightArrow)
                bound=key;
            if(Input.GetKeyDown(bound)) { BuildKey(key);return; }
        }
        bool click=Input.GetMouseButtonDown(0);
        if(click) for(int i=0;i<buildTabs.Length;i++) if(buildTabs[i].Contains(p)) {
            if((int)buildTab!=i) { SelectBuildTab((BuildTab)i);Sound(Fx.Focus,.62f); }
            return;
        }
        if(click && buildBack.Contains(p)) { BuildKey(KeyCode.Escape);return; }
        float scroll=Input.mouseScrollDelta.y;
        if(BuildPages>1) {
            if(click && previousBuildPage.Contains(p)) {TurnPage(-1);return;}
            if(click && nextBuildPage.Contains(p)) {TurnPage(1);return;}
            if(scroll!=0) {TurnPage(scroll>0?-1:1);return;}
        }
        if(scroll!=0) BuildKey(scroll>0?KeyCode.LeftArrow:KeyCode.RightArrow);
        else if(moved || click) {
            InspectBuildAt(p);
            if(click && weaponTab && buildIndex>=0 && (BuildSlot(buildIndex).Contains(p) || equipButton.Contains(p)))
                BuildKey(KeyCode.Return);
        }
    }

    void DrawBuildStats(float s) {
        Rect A(float x,float y,float w,float h)=>new(x*s,y*s,w*s,h*s);
        var charcoal=new Color32(33,34,33,255);
        var green=new Color32(42,73,62,255);
        var rim=new Color32(179,164,132,255);
        int left=20,right=271,y=76;
        void Row(string label,string value) {
            float w=value.Length*6+2;
            PixelText(A(left,y,right-left-w-4,14),label,8*s,Color.white,false);
            PixelText(A(right-w,y,w,14),value,8*s,Color.white,right:true);
            y+=14;
        }
        void Gap() {
            DevFill(A(left,y+3,right-left,1),new Color32(71,73,65,255));
            y+=8;
        }

        DevFill(A(9,43,274,237),charcoal);
        DevFill(A(9,44,274,26),green);
        DevFill(A(9,70,274,1),rim);
        PixelText(A(left,44,120,26),"Стата",13*s,Color.white,false);
        PixelCanvas.DrawTextureWithTexCoords(A(249,46,22,22),healthHearts,new Rect(0,0,1f/3,1));
        Row("Здоровье",$"{hero.hp:0.#}");
        Row("Макс. ХП",$"{hero.max:0.#}");
        Row("Лечение за зачистку",$"{(items.Contains(1)?HalfHeart:0):0.#}");
        Row("Щит",shield.ToString());
        Row("Карбонара",!Has(1)?"закрыта":mealUsed?"использована":$"+{MealHeal:0.#} ХП");
        Gap();
        Row("Скорость передвижения",$"{MoveSpeed:0.#} пикс/с");
        Row("Откат переката",$"{RollDelay:0.##} с");
        Row("Неуязвимость в перекате",$"{RollImmunity:0.##} с");
        Row("Радиус подбора монет",$"{PickupRadius} пикс.");
        Gap();
        Row("Уровень героя",level.ToString());
        Row("Опыт",$"{xp} / {Need}");
        Row("Очки улучшений",upgradePoints.ToString());
        Row("Монеты",coins.ToString());

        int id=(int)weapon;
        left=296;right=461;y=80;
        DevFill(A(286,11,185,316),charcoal);
        DevFill(A(286,11,185,61),green);
        DevFill(A(286,72,185,1),rim);
        DrawWeaponIcon(id,378*s,33*s,2*s);
        PixelText(A(292,51,173,19),Current.name,11*s,Color.white);
        Row("Уровень оружия",WeaponRank.ToString());
        Row("Сила оружия",$"{PowerBoost(id):0.##}×");
        Row("Бонус к урону",$"+{damage-BaseDamage}");
        Row("Усиление ударов",$"{HitMultiplier:0.##}×");
        Row("Скорость атаки",$"{Current.interval/AttackInterval*100:0}%");
        Row("Атак в секунду",$"{1/AttackInterval:0.##}");
        Gap();
        if(Armed) {
            Row("Урон снаряда",$"{PelletPower(id)*HitMultiplier:0.#}");
            Row("Снарядов за выстрел",Current.pellets.ToString());
            Row("Скорость снаряда",$"{Current.velocity:0} пикс/с");
            Row("Дальность",$"{RangeOf(id):0} пикс.");
            Row("Магазин",$"{rounds[id]} / {Current.capacity}");
            Row("Перезарядка",$"{ReloadDuration(id):0.##} с");
        } else {
            Row("Урон трости",$"{BasicPower(HitKind.Jab,CaneMultiplier)*HitMultiplier:0.#}");
            Row("Урон кулака",$"{BasicPower(HitKind.Punch,CaneMultiplier)*HitMultiplier:0.#}");
            Row("Дальность тычка",$"{RangeOf(id):0} пикс.");
            Row("Дальность кулака",$"{PunchRange:0} пикс.");
            Row("Дальность замаха",$"{SwingRange} пикс.");
            Row("Угол замаха",$"{SwingArc*360/System.Math.PI:0} град.");
        }
        Gap();
        Row("Урон яда в секунду",PoisonDamage.ToString());
        Row("Откат 1-го приёма",$"{CooldownFor(id,1):0.##} с");
        Row("Откат 2-го приёма",Has(0)?$"{CooldownFor(id,2):0.##} с":"закрыто");
    }

    void DrawBuild(float s) {
        Rect Area(float x,float y,float w,float h)=>new Rect(x*s,y*s,w*s,h*s);
        void Box(float x,float y,float w,float h,Color ink)=>DevFill(Area(x,y,w,h),ink);
        var ivory=new Color32(255,245,222,255);
        var navy=new Color32(18,23,23,255);
        var rim=new Color32(108,106,84,255);
        var shadow=new Color32(11,15,14,255);
        void Gem(int x,int y,Color ink) {
            Box(x-3,y-1,7,3,ink);
            Box(x-1,y-3,3,7,ink);
            Box(x,y,1,1,ivory);
        }
        Box(5,7,470,324,shadow);
        Box(7,9,466,320,rim);
        Box(8,10,464,318,navy);
        Box(286,11,185,316,new Color32(29,36,35,255));
        Box(284,10,1,318,rim);
        Box(8,42,276,1,rim);
        Box(8,280,276,1,rim);
        void Corners(int x) { Gem(x,9,devGold);Gem(x,328,devGold); }
        Corners(7);Corners(284);Corners(472);
        void Tab(BuildTab tab,string text) {
            Rect r=buildTabs[(int)tab];
            bool active=buildTab==tab;
            var ink=active?devGold:r.Contains(buildPointer)?ivory:devMuted;
            Box(r.x,r.y,r.width,r.height,active?new Color32(62,48,53,255):shadow);
            if(active) Box(r.x,r.yMax-2,r.width,2,ink);
            PixelText(Area(r.x,r.y,r.width,r.height),text,9*s,ink);
        }
        Tab(BuildTab.Cards,$"УЛУЧШЕНИЯ · {buildCards.Count}");
        Tab(BuildTab.Weapons,$"ОРУЖИЕ · {buildWeapons.Count}");
        Tab(BuildTab.Stats,"СТАТИСТИКА");
        bool hover=buildBack.Contains(buildPointer);
        Box(buildBack.x,buildBack.y,buildBack.width,buildBack.height,devGold);
        if(!hover) Box(buildBack.x+1,buildBack.y+1,buildBack.width-2,buildBack.height-2,navy);
        PixelText(Area(buildBack.x,buildBack.y,buildBack.width,buildBack.height),
            beforeBuild==Mode.Pause?"В меню паузы":"В игру",8*s,hover?navy:devGold);
        if(buildTab==BuildTab.Stats) {
            DrawBuildStats(s);
            return;
        }
        for(int i=BuildPage*PageSize;i<(BuildPage+1)*PageSize;i++) {
            var slot=BuildSlot(i);
            int x=(int)slot.x,y=(int)slot.y;
            if(weaponTab && i<buildWeapons.Count) {
                int slotId=buildWeapons[i];
                Box(x-1,y-1,41,41,i==buildIndex?devGold:slotId==(int)weapon?devMint:rim);
                Box(x,y,39,39,Color.Lerp(shadow,weapons[slotId].color,i==buildIndex?.23f:.055f));
                DrawWeaponIcon(slotId,(x+19)*s,(y+18)*s,1.5f*s);
                if(slotId==(int)weapon) Gem(x+35,y+4,devMint);
                Box(x+1,y+28,15,10,shadow);
                PixelText(Area(x+1,y+28,15,10),weaponRanks[slotId].ToString(),8*s,weapons[slotId].color);
                continue;
            }
            if(weaponTab || i>=buildCards.Count) {
                Box(x,y,39,39,new Color32(43,53,51,255));
                Box(x+1,y+1,37,37,new Color32(24,30,30,255));
                Box(x+18,y+18,3,3,new Color32(50,57,51,255));
                continue;
            }
            var (id,shop)=buildCards[i];
            int tier=shop?shopCards[id].frame:cards[id].tier;
            var tint=rarityInk[tier];
            bool active=i==buildIndex,partner=i==buildPartnerIndex;
            if(active || partner) {
                Box(x-2,y-2,43,43,partner?devMint:devGold);
                Box(x-1,y-1,41,41,shadow);
            }
            Box(x,y,39,39,tint);
            Box(x+1,y+1,37,37,partner?Color.Lerp(shadow,devMint,.45f):Color.Lerp(shadow,tint,active?.32f:.13f));
            DrawItemIcon(Area(x+1.5f,y+1.5f,36,36),id,shop);
            if(partner) {
                Gem(x,y,devMint);Gem(x+38,y,devMint);
                Gem(x,y+38,devMint);Gem(x+38,y+38,devMint);
            }
            if(!shop && Repeatable(id)) {
                string rank=stacks[id-6].ToString();
                int w=rank.Length*6+5;
                Box(x+39-w,y+28,w,11,shadow);
                PixelText(Area(x+39-w,y+28,w,11),rank,8*s,devGold);
            }
        }
        if(BuildPages>1) {
            void PageArrow(Rect r,int direction) {
                int next=BuildPage+direction;
                bool enabled=next>=0 && next<BuildPages;
                float mid=r.center.x;
                var ink=enabled && r.Contains(buildPointer)?devGold:enabled?ivory:rim;
                Box(r.x,r.y,r.width,r.height,shadow);
                for(int i=-4;i<=4;i++) Box(mid+direction*(3-Mathf.Abs(i)),r.y+12+i,2,1,ink);
            }
            PageArrow(previousBuildPage,-1);PageArrow(nextBuildPage,1);
            PixelText(Area(90,282,111,12),$"{BuildPage+1} / {BuildPages}",8*s,devMuted);
        }
        if(buildIndex<0) {
            PixelCanvas.DrawTextureWithTexCoords(Area(338,22,82,70),chest,new Rect(0,0,1,1));
            Box(285,104,187,1,rim);
            PixelText(Area(294,119,170,25),"Улучшений пока нет",12*s,devGold);
            return;
        }
        if(weaponTab) {
            int id=buildWeapons[buildIndex];
            var info=weapons[id];
            bool cane=id==(int)Weapon.Cane;
            int rank=weaponRanks[id];
            Box(286,11,185,50,Color.Lerp(shadow,info.color,.14f));
            Box(286,61,185,1,info.color);
            DrawWeaponIcon(id,378*s,36*s,2.38f*s);
            PixelText(Area(292,65,172,18),info.name,14*s,ivory);
            string state=id==(int)weapon?"В РУКЕ":cane?"БЛИЖНИЙ БОЙ":"СТРЕЛЬБА";
            PixelText(Area(292,84,172,12),$"УР. {rank}   ·   {state}",8*s,id==(int)weapon?devMint:devGold);
            PixelLines(Area(295,98,168,45),WrapText(info.description,27),s,info.color);
            Box(300,145,158,1,rim);
            string power=cane?$"Тычок {BasicPower(HitKind.Jab,CaneMultiplier):0.#}   Кулак {BasicPower(HitKind.Punch,CaneMultiplier):0.#}":
                $"Урон {PelletPower(id):0.#}"+(info.pellets==1?"":$" × {info.pellets}")+$"   Дальность {RangeOf(id):0}";
            PixelText(Area(290,149,176,12),power,8*s,ivory);
            PixelText(Area(292,162,172,12),cane?$"Темп {1/CaneDelay:0.##}/с   Размах {CaneArc(1.8)*180/System.Math.PI:0}":
                $"Магазин {info.capacity}   Темп {1/FireInterval(id):0.##}/с",8*s,ivory);
            PixelText(Area(292,175,172,12),cane?$"Дальность замаха {SwingRange}":$"Перезарядка {ReloadDuration(id):0.##} с",8*s,devMuted);
            for(int j=0;j<2;j++) {
                int top=191+j*49;
                bool locked=j==1 && !Has(0);
                var skill=j==0?specialShots[id]:gunAbilities[id];
                Box(300,top,158,1,rim);
                string label=skill.name+"  ·  "+(locked?"закрыто":$"{CooldownFor(id,j+1):0.#} с");
                PixelText(Area(290,top+5,177,14),label,8*s,locked?devMuted:j==0?devGold:devMint);
                string body=j==0 && cane && Has(Sweep)?"Бьёт по кругу":skill.text;
                PixelLines(Area(294,top+18,169,27),WrapText(body,27),s,locked?devMuted:ivory);
            }
            bool take=equipButton.Contains(buildPointer);
            Box(equipButton.x,equipButton.y,equipButton.width,equipButton.height,take?devGold:devMint);
            PixelText(Area(equipButton.x,equipButton.y,equipButton.width,equipButton.height),
                id==(int)weapon?"Вернуться":"Взять",8*s,shadow);
            return;
        }
        var entry=buildCards[buildIndex];
        int frame=entry.shop?shopCards[entry.id].frame:cards[entry.id].tier;
        var ink=rarityInk[frame];
        DrawCardFrame(Area(286,11,185,93),frame,true);
        DrawItemIcon(Area(343,21,72,72),entry.id,entry.shop);
        Box(285,104,187,1,ink);
        Gem(379,104,ink);
        PixelText(Area(293,111,172,13),entry.shop?shopCards[entry.id].category:rarityNames[frame],8*s,ink);
        PixelLines(Area(293,128,172,32),buildDetail.title,s,ivory,12);
        PixelLines(Area(293,164,172,50),buildDetail.text,s,Color.white,10);
        Box(300,225,158,1,rim);
        Gem(379,225,ink);
        bool paired=buildBonus!=null;
        if(!entry.shop && Partner(entry.id)>=0) {
            PixelText(Area(293,235,172,12),paired?"СИНЕРГИЯ":"ДЛЯ ПАРЫ",8*s,paired?devMint:devMuted);
            PixelText(Area(293,249,172,17),buildDetail.note,10*s,ivory);
            if(paired) PixelLines(Area(293,270,172,48),buildBonus,s,devMuted);
        } else PixelText(Area(293,239,172,20),buildDetail.note,10*s,entry.shop?devMint:ink);
    }
}
