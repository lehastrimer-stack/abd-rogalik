using System;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    // Only the requested destination survives the asynchronous scene change.
    static int devDestination=-1;
    const int SoundcheckId=100;
    bool devOpen,devInvulnerable,devBounds,devStats;
    float devSpeed=1;
    int devTab,devPage;
    string devNotice="";
    static readonly int[] devDestinations={EntryId,ShopId,TreasureId,BossId};
    static readonly string[] devTabs={"Забег","Комнаты","Враги","Карты","Оружие"};
    static readonly string[] devEnemies={"Синие «Кириешки»","Hooch","Басилий","Зелёные «Кириешки»",
        "«Кириешки» с беконом","Лимонка","Чёрный русский","Бегущий сухарик",
        "Бекон XXL","Сметана и лук XXL","Сыр XXL","Шпрот-снайпер","Бифидок","Семки-рикошетки","Злой сосед",
        "Сосиска в тесте","Вино в пакетике","Фудзияма суши","Мини-суши","Мина",
        "Жуткая кукла","Розовый мишка","Призрак","Redbox",
        "Дрон-самолёт","FPV-дрон","Клапан","Затворка","Гайка","Шуруп","Болты","Мазут"};

    void ResetDeveloperOptions() {
        devOpen=devInvulnerable=devBounds=devStats=false;
        devSpeed=1;
        devPage=devTab=0;
        devNotice="";
    }

    bool DeveloperInput() {
        if(devOpen && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F1))) {
            Sound(Fx.Back);
            devOpen=false;
            return true;
        }
        if(!devOpen && Input.GetKeyDown(KeyCode.F1) && !Teleporting && entryTime<=0 &&
           (village || mode==Mode.Play || mode==Mode.Pause || mode==Mode.Shop)) {
            Sound(Fx.Accept);
            devOpen=true;
            keys.Clear();
            charging=firing=false;
            devNotice="";
        }
        return devOpen;
    }

    void ApplyDeveloperStart() {
        if(devDestination<0) return;
        int type=devDestination;
        devDestination=-1;
        fadeRemaining=fallRemaining=0;
        if(type==SoundcheckId) {
            DeveloperWarp(bossRoom);
            hero.x=center.x-124; hero.y=center.y;
            TrackRoom(0,true);
            GrantArsenal();
            TakeCard(0);
            OpenBuild();
            SelectBuildTab(BuildTab.Weapons);
            return;
        }
        if(type is not (EntryId or ApartmentId or IndustrialId)) DeveloperWarp(plan.FindIndex(n=>n.type==type));
    }

    void GrantArsenal() {
        for(int i=1;i<weaponRanks.Length;i++) if(weaponRanks[i]==0) weaponRanks[i]=1;
        devNotice="Все пушки открыты.";

    }

    // Search near the target, keeping feet on the floor and away from other bodies.
    Vector2Int? RoomSpot(int target,Vector2Int near,int radius,int separation,Body moving=null) {
        var area=interiors[target];
        int best=int.MaxValue;
        Vector2Int? spot=null;
        for(int y=near.y-144;y<=near.y+144;y+=8)
        for(int x=near.x-240;x<=near.x+240;x+=8) {
            var p=new Vector2Int(x,y);
            int d=(p-near).sqrMagnitude;
            if(d>=best || !area.Contains(p) || Blocked(x,y,radius)) continue;
            if(Shaped(target) && !decking.Exists(rect=>rect.Contains(p+new Vector2Int(0,15)))) continue;
            bool Overlaps(Body b,int gap) => (b.x-x)*(b.x-x)+(b.y-y)*(b.y-y)<(b.r+radius+gap)*(b.r+radius+gap);
            if(separation>0 && Overlaps(hero,separation)) continue;
            if(occupants[target].Exists(e=>e!=moving && Overlaps(e,separation>0?4:24))) continue;
            best=d; spot=p;
        }
        return spot;
    }

    void ClearDeveloperEffects() {
        ClearProjectiles();
        pendingHits.Clear(); strikeEffects.Clear();
    }

    void DeveloperWarp(int target) {
        if(target<0 || target>=plan.Count) { devNotice="Комнаты нет на этом этаже";return; }
        var near=origins[target]+new Vector2Int(240,135);
        var spot=RoomSpot(target,near,6,0);
        if(!spot.HasValue) { devNotice="В комнате нет свободного места";return; }
        ResetCombat();
        ClearDeveloperEffects();
        fadeRemaining=fallRemaining=0;
        hero.x=spot.Value.x;hero.y=spot.Value.y;
        TrackRoom(0,true);
        revealTime=RevealDuration;
        StepDoors(1);
        Change(Mode.Play);
        devOpen=false;
    }

    void DeveloperSpawn(int type) {
        var e=new Body(0,0,type){t=1.25};
        var spot=RoomSpot(room,new Vector2Int((int)hero.x,(int)hero.y),(int)e.r,64);
        if(!spot.HasValue) { devNotice="Нет места для нового врага"; return; }
        e.x=spot.Value.x;e.y=spot.Value.y;
        foes.Add(e);
        RememberFoes();
        lastMap=default;
        devNotice="Добавлен противник  ·  "+devEnemies[type];
    }

    void DeveloperClearRoom() {
        foes.Clear();
        plan[room].waveTimer=0;
        plan[room].wave=null;
        ClearDeveloperEffects();
        lastMap=default;
        devNotice="Враги и снаряды убраны без выдачи наград";
    }

    void DeveloperCard(int id) {
        if(Has(id)) return;
        int required=cards[id].requires;
        if(required>=0 && !Has(required)) TakeCard(required);
        TakeCard(id);
        devNotice=cards[id].title+"  ·  "+cards[id].text;
    }

    static readonly Color32 devInk=new Color32(19,23,24,255),devGold=new Color32(255,201,112,255),
        devMint=new Color32(116,224,190,255),devMuted=new Color32(185,192,185,255);

    static void DevFill(Rect r,Color color) {
        PixelCanvas.Fill(r,color);
    }
    void DevText(Rect rect,string text,int size,Color color,bool center=false) {
        if(Event.current.type!=EventType.Repaint) return;
        PixelText(rect,text,size,color,center);
    }

    void DrawDeveloperHud() {
        if(!devInvulnerable && !devStats && !devBounds && devSpeed==1) return;
        float s=scale;
        GUI.BeginGroup(new Rect(offset.x-ExtraX*s,offset.y-ExtraY*s,ViewWidth*s,ViewHeight*s));
        if(devBounds) {
            void Bounds(Body b,Color color) {
                float x=(float)(b.x-CameraX-b.r)*s,y=(float)(b.y-CameraY+34-b.r)*s,w=(float)b.r*2*s;
                DevFill(new Rect(x,y,w,s),color); DevFill(new Rect(x,y+w-s,w,s),color);
                DevFill(new Rect(x,y,s,w),color); DevFill(new Rect(x+w-s,y,s,w),color);
            }
            Bounds(hero,devMint);
            foreach(var e in foes) Bounds(e,devGold);
        }
        string line=(devInvulnerable?"Бессмертие":"")+(devSpeed!=1?$"   ×{devSpeed}":"");
        if(devStats) line+=$"   №{room+1}   X {(int)hero.x-origins[room].x}   Y {(int)hero.y-origins[room].y}   Враги {foes.Count}   {1/Time.smoothDeltaTime:F0} FPS";
        if(line.Length==0) { GUI.EndGroup();return; }
        line=line.TrimStart();
        int font=Mathf.RoundToInt(7*s);
        DevFill(new Rect(4*s,32*s,(line.Length*6+10)*s,13*s),devInk);
        DevText(new Rect(8*s,32*s,456*s,13*s),line,font,devMint);
        GUI.EndGroup();
    }

    void DrawDeveloperPanel() {
        var previous=GUI.matrix;
        DevFill(new Rect(0,0,Screen.width,Screen.height),new Color32(9,13,12,202));
        float s=Mathf.Min(Screen.width/832f,Screen.height/526f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-800*s)/2,(Screen.height-496*s)/2,0),
            Quaternion.identity,new Vector3(s,s,1));
        DevFill(new Rect(0,0,800,496),devInk);
        DevFill(new Rect(0,0,800,4),devGold);
        DevText(new Rect(24,12,530,42),"ИНСТРУМЕНТЫ РАЗРАБОТЧИКА",21,devGold);
        bool Button(int x,int y,int w,string label,bool active=false,bool enabled=true,int height=40) {
            var r=new Rect(x,y,w,height);
            bool hover=enabled && r.Contains(Event.current.mousePosition);
            DevFill(r,active?devMint:hover?new Color32(91,93,76,255):new Color32(46,56,52,255));
            DevText(r,label,16,!enabled?devMuted:active?devInk:Color.white,true);
            if(!enabled || !GUI.Button(r,GUIContent.none,GUIStyle.none)) return false;
            Sound(Fx.Accept);
            return true;
        }
        if(Button(608,15,168,"Закрыть",false,true,34)) devOpen=false;
        void Destination(int i,int y) {
            if(UsesTemplates) {
                int id=flat.shortcuts[i];
                int width=760/flat.shortcuts.Length;
                if(Button(24+i*width,y,width-8,RoomName(id))) DeveloperWarp(id);
                return;
            }
            int type=devDestinations[i];
            if(!Button(24+i*190,y,182,rooms[type])) return;
            if(village) {
                devDestination=type;
                devOpen=false;
                LoadLocation("Bath");
            } else DeveloperWarp(plan.FindIndex(n=>n.type==type));
        }
        void Heading(int y,string label) => DevText(new Rect(24,y,752,32),label,15,devMuted);
        if(village) {
            DevText(new Rect(24,130,752,48),"Где начать забег?",31,Color.white);
            Heading(184,"Артём сразу появится в выбранной комнате. Выбор героя и двор будут пропущены.");
            for(int i=0;i<4;i++) Destination(i,234);
            if(Button(24,309,752,"Саундчек   ·   Все пушки против Басилия")) {
                devDestination=SoundcheckId;
                devOpen=false;
                LoadLocation("Bath");
            }
            if(Button(24,363,752,"Квартира бабки Мышпа   ·   Злой сосед")) {
                devDestination=ApartmentId;
                devOpen=false;
                LoadLocation("Bath");
            }
            if(Button(24,417,752,"Промзона   ·   Мазут")) {
                devDestination=IndustrialId;
                devOpen=false;
                LoadLocation("Bath");
            }
        } else {
            Heading(52,$"№{room+1}   {RoomName(room)}      Сердца {hero.hp:0.#}/{hero.max:0}      Урон {damage}      Монеты {coins}      Враги {foes.Count}");
            for(int i=0;i<devTabs.Length;i++)
                if(Button(24+i*152,94,144,devTabs[i],devTab==i)) { devTab=i; devPage=0; devNotice=""; }
            if(devTab==0) {
                Heading(142,"Герой");
                if(Button(24,178,182,"Бессмертие",devInvulnerable)) devInvulnerable=!devInvulnerable;
                if(Button(214,178,182,"Вылечить")) hero.hp=hero.max;
                if(Button(404,178,182,"Оставить полсердца")) hero.hp=HalfHeart;
                if(Button(594,178,182,"+15 монет")) coins+=15;
                if(Button(24,226,182,"Открыть приёмы")) { TakeCard(0);TakeCard(1);devNotice="Открыты второй приём оружия и «Карбонара»"; }
                if(Button(214,226,182,"Сбросить откаты")) { Array.Clear(cd,0,cd.Length); basicLock=rollDelay=0;devNotice="Способности готовы"; }
                if(Button(404,226,182,"Показатели",devStats)) devStats=!devStats;
                if(Button(594,226,182,"Границы тел",devBounds)) devBounds=!devBounds;
                Heading(277,"Скорость игры");
                if(Button(24,311,182,"× 0,25",devSpeed==.25f)) devSpeed=.25f;
                if(Button(214,311,182,"× 0,5",devSpeed==.5f)) devSpeed=.5f;
                if(Button(404,311,182,"× 1",devSpeed==1)) devSpeed=1;
                if(Button(594,311,182,"× 2",devSpeed==2)) devSpeed=2;
                Heading(360,"Быстрый переход");
                for(int i=0;i<(UsesTemplates?flat.shortcuts.Length:devDestinations.Length);i++) Destination(i,394);
            } else if(devTab==4) {
                const int perPage=15;
                int pages=(weapons.Length+perPage-1)/perPage;
                Heading(141,$"Оружие  {devPage+1} / {pages}");
                for(int j=0;j<perPage;j++) {
                    int slot=devPage*perPage+j;
                    if(slot>=weapons.Length) break;
                    string label=weapons[slot].name+(weaponRanks[slot]>0?"   ·   есть":"");
                    if(!Button(24+j%3*253,174+j/3*44,246,label,(int)weapon==slot)) continue;
                    if(!ObtainWeapon(slot)) Equip(slot);
                    devNotice=weapons[slot].description;
                }
                if(Button(24,403,128,"Назад",false,devPage>0)) devPage--;
                if(Button(161,403,478,"Выдать весь арсенал")) GrantArsenal();
                if(Button(648,403,128,"Далее",false,devPage+1<pages)) devPage++;
            } else {
                bool cardsTab=devTab==3,enemiesTab=devTab==2;
                int count=cardsTab?cards.Length:enemiesTab?devEnemies.Length:plan.Count;
                const int pageSize=15;
                int pages=(count+pageSize-1)/pageSize;
                Heading(144,cardsTab?"Связанные умения открываются автоматически.":enemiesTab?"Добавление противника":"Быстрый переход");
                for(int j=0;j<pageSize;j++) {
                    int id=devPage*pageSize+j;
                    if(id>=count) break;
                    int x=24+j%3*253,y=182+j/3*44;
                    if(cardsTab) {
                        string suffix=Repeatable(id)?$"  ×{stacks[id-6]}":"";
                        if(Button(x,y,246,cards[id].title+suffix,Has(id))) DeveloperCard(id);
                    } else if(enemiesTab) {
                        if(Button(x,y,246,devEnemies[id])) DeveloperSpawn(id);
                    } else if(Button(x,y,246,$"{id+1}   {RoomName(id)}",id==room)) DeveloperWarp(id);
                }
                if(Button(24,410,106,"Назад",false,devPage>0,32)) devPage--;
                if(enemiesTab) {
                    if(Button(138,410,524,"Убрать врагов и снаряды без награды",false,true,32)) DeveloperClearRoom();
                } else DevText(new Rect(130,410,540,32),$"{devPage+1} / {pages}",16,devMuted,true);
                if(Button(670,410,106,"Далее",false,devPage+1<pages,32)) devPage++;
            }
        }
        DevText(new Rect(24,454,752,30),devNotice!=""?devNotice:"Игра приостановлена. Изменения действуют до конца забега.",15,devMint);
        GUI.matrix=previous;
    }
}
