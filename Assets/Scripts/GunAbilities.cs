using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    static readonly (string name,string text)[] gunAbilities={
        ("Доработка 1С","Падение 1С с оглушением"),
        ("Брызги кваса","Взрыв пробок во все стороны"),
        ("Кастрюля","Три порции с неба"),
        ("Домашний арест","Тапки зажимают врага с боков"),
        ("Мыльный купол","Купол гасит пули и лопается"),
        ("Короткая сеть","Ток бьёт всех врагов рядом"),
        ("Турникет","Стенка билетов сметает пули"),
        ("Подсолнух","Три круга летящих семечек"),
        ("Инвентаризация","Луч прочёсывает целый сектор"),
        ("Малосольный","Растущее ядовитое облако"),
        ("Снежинка","Лёд разлетается из центра"),
        ("Спустить пар","Пар отбрасывает и обжигает"),
        ("Рассылка","По самолёту каждому врагу"),
        ("Сковородка","Блин с четырьмя отскоками"),
        ("Отключить звук","Звуковые волны глушат врагов"),
        ("Копеечный щит","Монеты защищают от пуль"),
        ("Трафарет","Крест из краски метит врагов"),
        ("Кинозал","Цепочка взрывов попкорна"),
        ("Кольцо жара","Огненная ловушка вокруг цели"),
        ("Фестиваль","Ракеты сходятся с четырёх сторон"),
        ("Тихий час","Зона замедляет пули и врагов"),
        ("Потоп","Волна смывает вражеские пули"),
        ("Паутина","Шесть иголок плетут сеть"),
        ("Прямой рейс","Мощный луч пробивает строй"),
        ("Смена полюсов","Пули летят обратно во врагов"),
        ("Дубляж","Запись стреляет за тебя"),
        ("Затмение","Спутники сжимают кольцо"),
        ("Перекрёсток","Стоп, сброс пуль, двойной урон"),
        ("Заслон","Щит отбивает пули гвоздями"),
        ("Стробоскоп","Вращающийся лазерный крест"),
        ("Час пик","Две волны машин в три ряда"),
        ("Второе блюдо","Пять кипящих кругов стягивают врагов"),
        ("Гнездовье","Стая атакует из кольца вокруг цели"),
        ("Страйк","Десять кеглей летят остриём вперёд"),
        ("Штриховка","Косая сетка режет цель в два прохода"),
        ("В форме","Застывшее кольцо раскалывается внутрь"),
        ("Утиный хвост","Утята по одному стартуют от Артёма"),
        ("Поддать жару","Три вспышки бегут по полу и жгут"),
        ("Чистка","Пылевой вихрь превращает пули в залп"),
        ("Соло","По каждому врагу стучит своя палочка"),
        ("Лесоповал","Вращающиеся пилы сходятся к прицелу"),
        ("Улей","Под прицелом жужжит гнездо с роем"),
        ("Щелчок","Стягивает врагов и бьёт по центру"),
        ("В клеточку","Сетка из девяти горячих квадратов"),
        ("Шиномонтаж","Шесть гаек обжимают главную цель"),
        ("Семейное фото","Вспышка оглушает всех внутри рамки"),
        ("Клубный","Три слоя хлеба прижимают врагов"),
        ("Перезвон","Три растущих волны гасят пули"),
        ("Рыбный день","Косяк преследует пойманную цель"),
        ("Готово","Цель нагревается и взрывается с гудком"),
        ("Лавина","Три ряда снега накрывают место прицела"),
        ("Эвакуация","Кольцо пены расширяется от Артёма"),
        ("Чаепитие","Крепнущий настой травит по площади"),
        ("Розетка","Молнии в форме звезды бьют дважды"),
        ("Рыба","Костяшки падают цепочкой через цель"),
        ("Грядка","Четыре куста стреляют в центр"),
        ("Шторм","Два порыва сдувают пули и врагов"),
        ("Забери ещё","Каждый следующий кабачок крупнее"),
        ("Пирамида","Биток разбивает треугольник из шаров"),
        ("Мала мала","Вложенные взрывы и веер кукол")
    };

    // Save the gun and aim with the cast. The echo and each timed salvo must keep
    // using the same weapon even if the player switches guns in between.
    [System.Serializable]
    sealed class Cast {
        public Weapon gun;
        public Body from,at;
        public double angle,power,radius,range,age,next;
        public int beat,stored;
        public Body locked;
        public Color32 Tint=>weapons[(int)gun].color;
    }
    readonly List<Cast> casts=new();

    void GunAbility() {
        int id=(int)weapon;
        double a=GunAngle,range=RangeOf(id)+(Has(4)?25:0);
        var from=new Body(hero.x,hero.y);
        var at=OffsetPoint(from,a,Math.Min(AimDistance,range));
        barrelAngle=a;
        recoil=.105;
        void Queue(double wait,double scale) {
            casts.Add(new Cast{gun=weapon,from=from,at=at,angle=a,range=range,
                age=-wait,power=PowerBoost(id)*scale,radius=SecondRadius});
        }
        Queue(0,1);
        if(Has(Echo)) Queue(.4,Paired(Echo)?2:1);
    }

    Body OffsetPoint(Body from,double a,double distance) {
        double dx=Math.Cos(a),dy=Math.Sin(a);
        double length=0;
        while(length<distance) {
            double next=Math.Min(distance,length+3);
            if(Blocked(from.x+dx*next,from.y+dy*next,2,true,true)) break;
            length=next;
        }
        return new Body(from.x+dx*length,from.y+dy*length);
    }

    bool Affects(Body at,Body e,double radius) => e.hp>0 && at.Dist(e)<=radius+e.r && ClearLine(at,e,0);

    void StepCasts(double dt) {
        for(int i=casts.Count-1;i>=0;i--) {
            Cast c=casts[i];
            c.age+=dt;
            if(c.age<c.next) continue;
            if(c.beat==0) Sound(weapons[(int)c.gun].sound,.48f,null,.74f);
            if(!CastBeat(c)) casts.RemoveAt(i);
            c.beat++;
        }
    }

    bool CastBeat(Cast c) {
        if(c.gun>=Weapon.Bus) return WorkshopCast(c);
        int n=c.beat;
        Body from=c.from,at=c.at;
        double a=c.angle,r=c.radius;
        const double tau=Math.PI*2;
        bool More(int total,double spacing) {
            c.next+=spacing;
            return n+1<total;
        }
        Round Shot(Body start,double heading,double damage) =>
            new(start,c.gun,heading,c.power*damage){special=true,remaining=c.range};
        void Pulse(Body where,double size,double damage,Fx sound,double push=2) =>
            BurstAt(Shot(where,a,damage),(int)size,c.power*damage,sound,push);
        void Ray(Body start,double heading,double damage,double length,int width=3) {
            var end=OffsetPoint(start,heading,length);
            var shot=Shot(start,heading,damage);
            shot.struck=new();
            shot.secondary=true;
            Fly(shot,start.Dist(end));
            BeamFx(start,end,c.Tint,.145f,width);
        }
        // Fire inward from the open part of the target circle, never from inside a prop.
        Round Inward(double angle,double damage,double size) {
            var start=OffsetPoint(at,angle,size);
            var shot=Shot(start,start.Aim(at),damage);
            shot.remaining=Math.Max(4,start.Dist(at));
            return shot;
        }

        switch(c.gun) {
            case Weapon.Kvass:
                Pulse(at,r*.62,42,Fx.Cork);
                for(int j=0;j<10;j++) {
                    var q=Shot(at,a+tau*j/10,18);
                    if(!Blocked(q.x+14*Math.Cos(q.angle),q.y+14*Math.Sin(q.angle),2,true,true)) {
                        q.Move(q.angle,14);Launch(q,0);
                    }
                }
                break;
            case Weapon.Pelmeni: {
                var pot=n==1?at:OffsetPoint(at,a+(n-1)*Math.PI*.5,.39*r);
                Pulse(pot,r*.64,31,Fx.Dumpling,6);
                for(int j=-1;j<=1;j++) Launch(Shot(pot,a+.67*j,6),0);
                return More(3,.23);
            }
            case Weapon.Slipper:
                for(int j=0;j<4;j++) {
                    var q=Inward(a+Math.PI*.5*j,12,r+25);
                    q.remaining+=r;
                    Launch(q,0);
                }
                break;
            case Weapon.Soap:
                ClearShotsAt(at,r);
                if(n==0 || n==16) Pulse(at,r,39,Fx.Bubbles,7);
                return More(17,.115);
            case Weapon.Tesla:
                foreach(var e in foes) if(Affects(at,e,r+58)) {
                    ElectricArc(at,e);
                    Strike(e,64*c.power,at.Aim(e),0,.87);
                }
                ElectricArc(from,at);
                Sound(Fx.Spark,.44f);
                break;
            case Weapon.Ticket:
                for(int j=-3;j<=3;j++) {
                    var start=OffsetPoint(from,a+Math.Sign(j)*Math.PI*.5,Math.Abs(j)*(r/3));
                    var q=Shot(start,a,j==0?52:24);
                    q.struck=new();q.guard=true;
                    Launch(q);
                }
                break;
            case Weapon.Seed:
                Pulse(at,r*.42,17,Fx.Seeds);
                for(int j=0;j<11;j++) {
                    var q=Shot(at,a+tau*j/11+n*.23,6);
                    q.remaining=r+77;
                    q.speed=175;
                    q.Move(q.angle,14);
                    if(!Blocked(q.x,q.y,2,true,true)) Launch(q,0);
                }
                return More(3,.265);
            case Weapon.Scan:
                Ray(from,a+(n-7)*.00153*r,22,c.range);
                return More(15,.043);
            case Weapon.Brine: {
                double size=r*(.52+.079*n);
                if(n%4==0) Pulse(at,size,15,Fx.Fumes,0);
                foreach(var e in foes) if(Affects(at,e,size)) {
                    e.poison=Math.Max(3,e.poison);
                    e.chilled=Math.Max(e.chilled,.24);
                }
                return More(13,.13);
            }
            case Weapon.Ice:
                Pulse(at,r,47,Fx.Frost,3);
                foreach(var e in foes) if(Affects(at,e,r+5)) {
                    e.chilled=3.2;
                    e.frost=2;
                    e.stun=Math.Max(e.stun,e.type is Speaker or OilBoss?.3:1.55);
                }
                for(int j=0;j<8;j++) {
                    var q=Shot(at,tau*j/8+a,9);q.special=false;
                    q.Move(q.angle,21);
                    if(!Blocked(q.x,q.y,2,true,true)) Launch(q,0);
                }
                break;
            case Weapon.Boiler:
                for(int j=-2;j<=2;j++) {
                    var end=OffsetPoint(from,a+j*.19,80+r);
                    BeamFx(from,end,c.Tint,.145f,5);
                }
                foreach(var e in foes) if(Affects(from,e,83+r) && Math.Cos(from.Aim(e)-a)>.87) {
                    e.scorched=1.3;
                    Strike(e,8*c.power,a,9,.085);
                }
                return More(8,.095);
            case Weapon.Mail:
                foreach(var e in foes) if(Affects(from,e,c.range+r)) {
                    var mail=Shot(from,from.Aim(e)+(n==0?-.12:.12),23);
                    mail.address=e;
                    Launch(mail);
                }
                return More(3,.17);
            case Weapon.Pancake: {
                var q=Shot(from,a,30);
                q.rebounds=4;q.speed=460;q.remaining=c.range*4;
                Launch(q);
                break;
            }
            case Weapon.Karaoke:
                Pulse(at,r*(.66+n*.39),23,Fx.Satellite,5);
                ClearShotsAt(at,r*(.66+n*.39));
                foreach(var e in foes) if(Affects(at,e,r*(.66+n*.39)))
                    e.stun=Math.Max(e.stun,e.type is Speaker or OilBoss?.16:.68);
                return More(3,.26);
            case Weapon.Bank:
                for(int j=0;j<6;j++) {
                    double theta=tau*j/6+c.age*4.7;
                    var coin=OffsetPoint(hero,theta,r*.66);
                    ClearShotsAt(coin,12);
                    if(n%8==0) foreach(var e in foes) if(Affects(coin,e,10))
                        Strike(e,8*c.power,theta,4);
                }
                if(n==0 || n==32)
                    foreach(var e in foes) if(Affects(hero,e,c.range)) Launch(Shot(hero,hero.Aim(e),31));
                return More(33,.062);
            case Weapon.Paint:
                for(int j=0;j<4;j++) {
                    double dir=Math.PI*.25+j*Math.PI*.5;
                    Ray(at,dir,15,r+69,5);
                }
                Pulse(at,r*.57,33,Fx.Slap);
                break;
            case Weapon.Corn: {
                var pos=OffsetPoint(at,a+n*2.39,n*r*.158);
                var q=Shot(pos,a,12);
                q.special=false;
                Pulse(pos,r*.44,15,Fx.Sprout);
                FinishPayload(q);
                return More(6,.143);
            }
            case Weapon.Coal:
                Pulse(at,r,51,Fx.Kettle);
                for(int j=0;j<16;j++) {
                    var pos=OffsetPoint(at,tau*j/16,r*.73);
                    PlaceField(Shot(pos,a,12),2.68,15);
                }
                foreach(var e in foes) if(Affects(at,e,r+5)) e.scorched=2.1;
                break;
            case Weapon.Firework:
                Launch(Inward(a+n*Math.PI*.5,14,r+36),0);
                return More(4,.13);
            case Weapon.Alarm:
                if(n==0 || n==20) Pulse(at,r,32,Fx.Clock);
                foreach(var e in foes) if(Affects(at,e,r)) e.stun=e.type is Speaker or OilBoss?.06:.17;
                return More(21,.105);
            case Weapon.Rain: {
                var p=OffsetPoint(from,a,18+n*31);
                Pulse(p,r*.78,12,Fx.Splash,0);
                ClearShotsAt(p,r*.82);
                foreach(var e in foes) if(Affects(p,e,r*.82)) Push(e,a,17);
                return More(10,.073);
            }
            case Weapon.Thread:
                for(int j=0;j<6;j++) {
                    var pos=OffsetPoint(at,a+j*Math.PI/3,r*.79);
                    var pin=Shot(pos,a,7);
                    pin.special=false;
                    PlacePin(pin);
                }
                Pulse(at,r,45,Fx.Pin);
                break;
            case Weapon.Piercer:
                Ray(from,a,60,c.range,7);
                break;
            case Weapon.Magnet:
                for(int i=shots.Count-1;i>=0;i--) {
                    var bullet=shots[i];
                    if(bullet.Dist(at)>r+49 || !ClearLine(at,bullet,0)) continue;
                    shots.RemoveAt(i);
                    var target=Nearest(bullet,c.range);
                    var returnShot=Shot(bullet,target!=null?bullet.Aim(target):bullet.angle+Math.PI,4);
                    returnShot.secondary=true;
                    Launch(returnShot,0);
                }
                Pulse(at,r,44,Fx.Magnet,16);
                break;
            case Weapon.Tape: {
                var target=Nearest(from,c.range);
                if(target!=null) Launch(Shot(from,from.Aim(target),16));
                return More(6,.26);
            }
            case Weapon.Orbit:
                for(int j=0;j<5;j++) {
                    double theta=tau*j/5+c.age*6;
                    var moon=OffsetPoint(at,theta,r*(1-n/18.0));
                    ClearShotsAt(moon,9);
                    if(n%5==0) foreach(var e in foes) if(Affects(moon,e,7))
                        Strike(e,4*c.power,theta);
                }
                if(n==18) Pulse(at,r,58,Fx.Magnet,8);
                return More(19,.085);
            case Weapon.Signal:
                if(n==1) ClearShotsAt(at,r+18);
                else foreach(var e in foes) if(Affects(at,e,r+18))
                    Strike(e,(n==0?28:56)*c.power,a,0,n==0?1.4:0);
                var light=Shot(at,a,0);
                light.signal=n;
                ImpactRing(light,(int)r+18);
                return More(3,.37);
            case Weapon.Builder:
                for(int j=-3;j<=3;j++) {
                    var block=OffsetPoint(at,a+Math.Sign(j)*Math.PI*.5,Math.Abs(j)*r/3);
                    ClearShotsAt(block,13);
                }
                if(n%3==0) {
                    var target=Nearest(at,c.range);
                    if(target!=null) {
                        var nail=Shot(at,at.Aim(target),13);nail.secondary=true;
                        Launch(nail,4);
                    }
                }
                return More(19,.101);
            case Weapon.Disco:
                if(n==0) Pulse(at,r*.46,21,Fx.Satellite);
                for(int j=0;j<4;j++) Ray(at,a+j*Math.PI*.5+n*Math.PI/12,4,r+109,3);
                return More(6,.135);
        }
        return false;
    }
}
