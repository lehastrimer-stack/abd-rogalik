using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

partial class Basement {
    readonly string[,] moves={
        {"Импульс","Салат из битов","Берил","Бигерек"},
        {"Тычок и кулак","Удар тростью","Доработка 1С","Карбонара"},
        {"Шлепок","Удар животом","Мегабургер","Сметанный сгусток"},
        {"Свист","Воздуханство","Чирик","Несёт хрень"},
        {"Пробка","Молочко","Розовый Nemiroff","Сложное слово"},
        {"Кулачище","Хук Пуджа","Пивной баф","Пивная отрыжка"}
    };
    readonly string[] starters={
        "Стреляй импульсами. Восемь басовых волн оттесняют толпу.",
        "Чередуй тычки и удары кулаком. Замах тростью отбрасывает и оглушает.",
        "Бей вблизи. Удар животом отталкивает всех вокруг.",
        "Свист бьёт на расстоянии. Порыв ветра разгоняет врагов перед тобой.",
        "Стреляй пробками. Вблизи несколько струй молока могут попасть в одну цель.",
        "Подтягивай крюком и бей кулаком, пока противник оглушён."
    };
    readonly string[] bindings={"ЛКМ","Space","Q","R"};
    readonly string[] passiveNames={"На бис","Карманы с мочой","Алёна","Лада Гранта","Весельчак","Слот"};
    readonly string[] passiveHints={
        "При 25 ОЗ все приёмы готовы",
        "При 23 ОЗ ядовитый пар разгоняет врагов",
        "При 23 ОЗ Алёна оглушает врагов",
        "При 23 ОЗ по комнате проезжает машина",
        "Попадание словом восстанавливает 4 ОЗ",
        "При 23 ОЗ шанс 50% вылечить 24 ОЗ, иначе отталкивание"
    };
    readonly string[][] decks={
        new[]{"Взял берил и всех побрил|Q   Очередь из пяти выстрелов","Бигерек|R   Замедляющее облако наносит урон 10 с",
            "Стерео|Басовые волны на 50% шире","Ещё один бит|Девятая волна в каждой серии","Навылет|Берил пробивает ещё одну цель","Густой туман|Радиус Бигерека +24"},
        new[]{"Срочная доработка 1С|Q   Обновление падает на цель и оглушает","Карбонара|R   Восстановить 20 ОЗ",
            "Длинная трость|Дальность замаха +25","Золотой набалдашник|Удар тростью оглушает на 0,7 с","Массовый релиз|Радиус падения 1С +25","Двойной сыр|Карбонара лечит ещё 15 ОЗ"},
        new[]{"Мегабургер|Q   Прыжок к прицелу и удар при посадке","Сметанный сгусток|R   Снаряд взрывается при попадании",
            "Полный живот|Радиус удара животом +24","Тяжеловес|Удар животом наносит ещё 22 урона","Двойная котлета|Радиус приземления +30","Жирность 30%|Взрыв сметаны замедляет на 3 с"},
        new[]{"Чирик|Q   Пронзающая звуковая волна","Несёт хрень|R   Враги рядом смеются и замирают на 2 с",
            "Сквозняк|Порыв ветра шире на 50%","Ураган|Ветер сдувает вражеские снаряды","Птичий хор|Ещё два чирика под углом","Анекдот с бородой|Смех длится ещё 1,5 с"},
        new[]{"Розовый Nemiroff|Q   Бутылка разбивается по площади у прицела","Сложное слово|R   Оглушает врага и лечит Ванька",
            "Семь струй|Молочко выпускает ещё две струи","Сгущёнка|Урон каждой струи +6","Осколки|Радиус взрыва бутылки +24","Словарный запас|Слово пробивает врагов и лечит за каждое попадание"},
        new[]{"Пивной баф|Q   Урон +40% на 7 с","Пивная отрыжка|R   Облако отравляет на 4 с",
            "Якорная цепь|Дальность крюка +100","Зазубрина|Хук оглушает ещё на 1 с","Большая кружка|Баф держится ещё 4 с","Хмель|Яд наносит вдвое больше урона"}
    };
    readonly string[] stats={"Сила|Урон базовой атаки +5","Темп|Частота базовой атаки +25%","Разгон|Скорость +12","Запас сил|Здоровье и максимум +20"};
    readonly double[,] cooldown={
        {.24,4,3,12},{.25,2.4,5,14},{.38,3,5,3},{.18,3,3,7},{.26,3,4,4},{.4,2.5,13,6}
    };
    string Card(int id) {return id<6?decks[pick][id]:stats[id-6];}
    bool Has(int id) {return owned.Contains(id);}
    enum Shot { Pulse,Wave,Rifle,Enemy,Cream,Whistle,Wind,Chirp,Cork,Milk,Word,Hook,Car }
    enum Effect { Hit,Kill,Slash,Smash,Update,Bottle,Jump,Heal,Steam,Laugh,Pull,Windup,Drink,Reload,Scream,Shards }
    class Fx : Body {
        public Effect kind;
        public Body target;
        public int move;
        public double span;
        public Fx(Effect k,Body p,double time,double size,double a):base(p.x,p.y) {
            kind=k; span=t=time; r=size; angle=a;
        }
    }
    readonly List<Fx> effects=new List<Fx>();
    readonly HashSet<int> spent=new HashSet<int>();
    double boost,slot,freeze,pose,aim,poseLength;
    int action;
    bool fist;
    Fx jump;
    const double RollDuration=.44, RollDelay=.72;
    double roll,rollDelay,rollAngle;
    bool Dodging {get {return roll>RollDuration-.28;}}
    void Roll() {
        if(mode!=Mode.Play || keys.Contains(Keys.Tab) || slot>0 || jump!=null || rollDelay>0) return;
        int dx=Down(Keys.D)-Down(Keys.A),dy=Down(Keys.S)-Down(Keys.W);
        rollAngle=dx==0 && dy==0?hero.Aim(mouse):Math.Atan2(dy,dx);
        roll=RollDuration; rollDelay=RollDelay;
        pose=0; bass=burst=0;
        effects.RemoveAll(f=>f.kind==Effect.Windup);
    }
    void ShowFx(Effect kind,Body p,double time,double radius,double a=0) {
        effects.Add(new Fx(kind,p,time,radius,a));
    }
    void ResetCombat() {
        effects.Clear(); roll=rollDelay=strideTime=0; jump=null; pose=freeze=slot=0; fist=false;
    }
    void Heal(int n) {
        hero.hp=Math.Min(hero.max,hero.hp+n);
        ShowFx(Effect.Heal,hero,.65,16);
    }
    void Push(Body e,double a,double dist) {
        if(e.type==2) dist*=.2;
        for(double d=0;d<dist;d+=3) MoveBody(e,a,Math.Min(3,dist-d));
    }
    void Strike(Body e,double n,double a,double push=0,double stun=0) {
        if(e.hp<=0) return;
        e.hp-=n*(boost>0?1.4:1);
        e.stun=Math.Max(e.stun,e.type==2?stun*.2:stun); e.recoil=.15;
        e.flash=.095;
        ShowFx(Effect.Hit,e,.17,Math.Min(23,7+n*.2),a);
        if(push>0) Push(e,a,push);
        if(n>=30) freeze=.035;
    }
    void Swing(int id) {
        effects.Add(new Fx(Effect.Windup,hero,id==5 || id==9?.105:Math.Min(.075,delay*.35),0,aim){move=id});
    }
    void Blast(Body p,double radius,double n,double push,double stun=0,double arc=Math.PI,double slow=0) {
        foreach(var e in foes) {
            double a=p.Aim(e);
            if(p.Dist(e)>radius+e.r || Math.Cos(a-aim)<Math.Cos(arc) || !ClearLine(p,e,0)) continue;
            Strike(e,n,a,push,stun);
            e.slow=Math.Max(e.slow,slow);
        }
        ShowFx(arc<Math.PI?Effect.Slash:Effect.Smash,p,.24,radius,aim);
    }
    Body Target(double range) {
        var p=new Body(hero.x,hero.y);
        double length=Math.Min(range,hero.Dist(mouse));
        for(double d=0;d<length;d+=3) {
            double x=p.x,y=p.y;
            p.Move(aim,Math.Min(3,length-d));
            if(Blocked(p.x,p.y,p.r)) {p.x=x;p.y=y;break;}
        }
        return p;
    }
    void Fire(Shot type,int n,double velocity,double offset=0,double range=600) {
        var s=new Bullet(hero,type,hero.Aim(mouse)+offset,n,velocity){t=range/velocity};
        if(type==Shot.Word) s.word=rng.Next(10)==0?"Энтропия":rng.Next(2)==0?"Канцероген":"Эмульсия";
        shots.Add(s);
    }
    void Attack(int i) {
        if(mode!=Mode.Play || roll>0 || slot>0 || jump!=null || cd[i]>0 || (i>=2 && !Has(i-2))) return;
        if(i==0 && pose>0 && action!=0) return;
        if(pick==1 && i==3 && hero.hp==hero.max) return;
        cd[i]=i==0?delay:cooldown[pick,i];
        aim=hero.Aim(mouse); action=i;
        pose=poseLength=i==0?Math.Min(.26,delay):.36;
        switch(pick*4+i) {
            case 0: Fire(Shot.Pulse,damage,265); break;
            case 1: bass=Has(3)?9:8; nextWave=0; break;
            case 2: burst=5; nextShot=0; break;
            case 3: cloud=Target(260); cloud.r=Has(5)?70:46; cloud.t=10; break;
            case 4: fist=!fist; Swing(fist?4:24); break;
            case 5: Swing(5); break;
            case 6: ShowFx(Effect.Update,Target(300),.48,Has(4)?82:57); break;
            case 7: Heal(Has(5)?35:20); break;
            case 8: Swing(8); break;
            case 9: Swing(9); break;
            case 10:
                jump=new Fx(Effect.Jump,Target(185),.48,Has(4)?99:69,aim);
                jump.speed=hero.Dist(jump)/jump.span;
                effects.Add(jump); break;
            case 11: Fire(Shot.Cream,56,228); break;
            case 12: Fire(Shot.Whistle,damage-2,345); break;
            case 13: Fire(Shot.Wind,32,220,0,225); break;
            case 14:
                Fire(Shot.Chirp,36,310);
                if(Has(4)) {Fire(Shot.Chirp,36,310,-.38);Fire(Shot.Chirp,36,310,.38);}
                break;
            case 15: Blast(hero,145,15,0,Has(5)?3.5:2); ShowFx(Effect.Laugh,hero,.65,145); break;
            case 16: Fire(Shot.Cork,damage+2,300); break;
            case 17:
                int count=Has(2)?3:2;
                for(int j=-count;j<=count;j++) Fire(Shot.Milk,Has(3)?21:15,295,j*.105);
                break;
            case 18:
                var bottle=new Fx(Effect.Bottle,Target(290),.53,Has(4)?82:58,aim);
                bottle.speed=hero.Dist(bottle);
                effects.Add(bottle); break;
            case 19: Fire(Shot.Word,36,247); break;
            case 20: Swing(20); break;
            case 21: Fire(Shot.Hook,40,405,0,Has(2)?380:280); break;
            case 22: boost=Has(4)?11:7; ShowFx(Effect.Drink,hero,.5,20); break;
            case 23: cloud=Target(110); cloud.r=58; cloud.t=2; break;
        }
    }
    void Passive() {
        if(pick==4 || hero.hp<=0 || hero.hp>(pick==0?25:23) || !spent.Add(room)) return;
        switch(pick) {
            case 0: cd[1]=cd[2]=cd[3]=0; ShowFx(Effect.Reload,hero,.8,36); break;
            case 1:
                ShowFx(Effect.Steam,hero,.8,111);
                foreach(var e in foes) if(hero.Dist(e)<111 && ClearLine(hero,e,0)) {
                    e.poison=4; Push(e,hero.Aim(e),80);
                }
                break;
            case 2:
                foreach(var e in foes) e.stun=Math.Max(1.6,e.stun);
                ShowFx(Effect.Scream,hero,1,160); break;
            case 3:
                var nearest=foes.OrderBy(e=>e.Dist(hero)).FirstOrDefault();
                shots.Add(new Bullet(new Body(origins[room].X,nearest==null?hero.y:nearest.y),Shot.Car,0,24,380)); break;
            case 5: slot=.85; break;
        }
    }
    void UpdateFx(double dt) {
        for(int j=effects.Count-1;j>=0;j--) {
            var f=effects[j];
            f.t-=dt;
            if(f.kind==Effect.Jump) MoveBody(hero,f.angle,Math.Min(f.speed*dt,hero.Dist(f)));
            if(f.kind==Effect.Pull && f.target.hp>0) {
                var e=f.target;
                double length=Math.Max(0,e.Dist(hero)-26);
                Push(e,e.Aim(hero),Math.Min(length,f.speed*dt));
            }
            if(f.t>0) continue;
            effects.RemoveAt(j);
            switch(f.kind) {
                case Effect.Windup:
                    double old=aim;
                    aim=f.angle;
                    switch(f.move) {
                        case 4: Blast(hero,63,damage+3,5,0,.63);break;
                        case 24: Blast(hero,44,damage+10,5,0,1.15);break;
                        case 5: Blast(hero,Has(2)?103:78,49,38,Has(3)?.7:.25,1.8);break;
                        case 8: Blast(hero,54,damage+17,10,0,1.36);break;
                        case 9: Blast(hero,Has(2)?102:78,Has(3)?68:46,106,.22);break;
                        case 20: Blast(hero,57,damage+23,9,.12,1.25);break;
                    }
                    aim=old; break;
                case Effect.Update: Blast(f,f.r,60,0,1.15); break;
                case Effect.Bottle: Blast(f,f.r,52,15); ShowFx(Effect.Shards,f,.42,f.r); break;
                case Effect.Jump: jump=null; Blast(hero,f.r,72,22,.55); break;
            }
        }
    }
    int WidthWave {get {return Has(2)?36:24;}}
    bool Expired(Bullet s,double dt) {
        double c=Math.Cos(s.angle),d=Math.Sin(s.angle);
        s.x+=c*s.speed*dt; s.y+=d*s.speed*dt;
        bool car=s.kind==Shot.Car;
        if((s.t-=dt)<=0 || s.x<0 || s.x>bath.Width || s.y<0 || s.y>bath.Height || (!car && Blocked(s.x,s.y,2))) return true;
        if(s.kind==Shot.Enemy) {
            if(Dodging || hero.Dist(s)>hero.r+3) return false;
            Hurt(s.damage); return true;
        }
        bool wave=s.kind==Shot.Wave || s.kind==Shot.Wind || s.kind==Shot.Chirp;
        int width=s.kind==Shot.Chirp?14:WidthWave;
        if(s.kind==Shot.Wind && Has(3)) foreach(var b in shots)
            if(b.kind==Shot.Enemy && b.Dist(s)<width) b.t=0;
        foreach(var e in foes) {
            if(e.hp<=0 || s.hits.Contains(e)) continue;
            double x=e.x-s.x,y=e.y-s.y;
            if(wave ? Math.Abs(x*c+y*d)>e.r+4 || Math.Abs(y*c-x*d)>width+e.r || !ClearLine(s,e,0) :
                e.Dist(s)>e.r+(car?21:s.kind==Shot.Cream?6:3)) continue;
            s.hits.Add(e);
            switch(s.kind) {
                case Shot.Wave: Strike(e,s.damage,s.angle,12); break;
                case Shot.Wind: Strike(e,s.damage,s.angle,95,.35); break;
                case Shot.Chirp: Strike(e,s.damage,s.angle,0,.4); break;
                case Shot.Car: Strike(e,24,0,0,.25); break;
                case Shot.Cream: Blast(s,43,s.damage,6,0,Math.PI,Has(5)?3:0); return true;
                case Shot.Hook:
                    Strike(e,s.damage,s.angle,0,Has(3)?1.8:.8);
                    effects.Add(new Fx(Effect.Pull,e,.24,10,0){target=e,speed=e.Dist(hero)/.24});
                    return true;
                case Shot.Word:
                    Strike(e,s.damage,s.angle,0,1.35); Heal(4);
                    if(!Has(5)) return true;
                    break;
                default:
                    Strike(e,s.damage,s.angle);
                    if(s.kind!=Shot.Rifle || !Has(4) || s.hits.Count==2) return true;
                    break;
            }
        }
        return false;
    }
}
