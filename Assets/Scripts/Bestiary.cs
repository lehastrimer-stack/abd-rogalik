using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    const string SeenKey="Bestiary.firstFloor.v1";
    static readonly (string role,string attack,string tactic)[] notes={
        ("ОБСТРЕЛ","Роняет три сухарика туда, где только что стоял Артём.","Сдвигайся после каждой метки."),
        ("ГРАНАТОМЁТЧИК","Перебрасывает гранату через мебель. Взрыв задевает всё в радиусе метки.","Уходи за пределы круга."),
        ("БОСС БАНИ","Три фазы. Собирает из пуль целую стаю, бьёт басом и выпускает пар. На бис включает «Стерео».","Сбей несколько пуль в собаке и проскочи в просвет."),
        ("ПРИЗЫВ","Обстреливает пол. Из промахнувшихся сухариков вырастают бегуны.","Сначала разберись с пачкой."),
        ("ДАЛЬНИЙ БОЙ","Раскручивает кольцо, треугольник или квадрат из сухариков. Вблизи пятится и отменяет залп.","Загоняй в угол, пока не начал стрелять."),
        ("САМОПОДРЫВ","Догоняет Артёма и зажигает фитиль. После короткой задержки взрывается.","Отойди сразу после шипения."),
        ("ТЯЖЁЛЫЙ БРОСОК","Бросает гранату навесом. В укрытии следи за меткой на полу.","Отбеги от места приземления."),
        ("ПОГОНЯ","Маленький сухарик из зелёной пачки бежит напролом и рассыпается при касании.","Перехвати его до столкновения."),
        ("РАЗГОН","Сминается, намечает полосу и несётся до стены. От удара чипсы летят веером назад.","Пропусти рывок мимо и атакуй сбоку."),
        ("ЗАМЕДЛЕНИЕ","Бросает три порции сметаны. Попадание ранит, а лужи ещё три секунды замедляют ходьбу.","Через сметану можно перекатиться."),
        ("ПРЫЖОК","Падает плашмя и выпускает два кольца сыра. У второго кольца смещён просвет.","После второго кольца долго встаёт."),
        ("СНАЙПЕР","Красный луч следит за целью и замирает за полсекунды до выстрела рыбьей костью.","Спрячься за перевёрнутым столом."),
        ("ПОДДЕРЖКА","Мятная струя лечит раненого союзника. Если лечить некого, стреляет тремя каплями.","Одно попадание прерывает лечение."),
        ("РИКОШЕТ","Выплёвывает две семечки. Каждая один раз отскакивает от стены с золотой вспышкой.","Лови паузу после залпа."),
        ("БОСС КВАРТИРЫ","Швыряет тапки веером, идёт на таран и бьёт по полу. Потеряв половину здоровья, злится ещё сильнее.","После рывка сосед переводит дух."),
        ("ОБСТРЕЛ","Из рваного теста торчит тухлая картошка. Плюётся сразу тремя комками пюре.","Отойди вбок, когда раздует щёки."),
        ("ОТРАВА","Из угла пакета течёт вино. Даже за краем лужи яд ещё некоторое время отнимает здоровье.","Перекатись через винный след."),
        ("ПРИЗЫВ","Приподнимает крышку и выпускает до шести суши. В комнате помещается целая дюжина.","Разбей коробку до следующей порции."),
        ("СТАЯ","После короткой паузы бежит за Артёмом и рассыпается при столкновении.","Собери их вместе и ударь по площади."),
        ("ЛОВУШКА","При приближении мигает красным. Взрыв достаёт дальше, чем датчик движения.","Разбей мину издалека или уйди за круг."),
        ("РЫВОК","Замирает, выворачивает голову и бросается по намеченной линии.","Сойди с линии после щелчка."),
        ("УДАР ЛАПАМИ","Поднимает обе лапы и со всей силы бьёт по полу. Удар накрывает весь круг.","Бей мишку, пока он опускает лапы."),
        ("ПРЕСЛЕДОВАНИЕ","Проплывает сквозь мебель. Выпускает огонёк, который поначалу поворачивает за Артёмом.","Заведи огонёк за шкаф."),
        ("КРУГОВОЙ ЗАЛП","Скрежещет зубами и выпускает кольцо красных осколков. Каждый раз меняет направление залпа.","Издалека проще проскочить в просвет."),
        ("НАЛЁТ","Заходит по прямой. В полёте выпускает с обоих крыльев парные очереди.","Пропусти самолёт и заходи ему в хвост."),
        ("САМОПОДРЫВ","Фиксирует курс, пикирует и взрывается после короткого писка.","Сбей его до взрыва или выйди за круг."),
        ("СБРОС ДАВЛЕНИЯ","Вращает красный маховик и трижды выпускает струи в четыре стороны.","Следи, куда повернутся спицы."),
        ("БРОНЕЩИТ","Закрывает заслонку перед залпом. Сталь гасит почти весь урон.","Бей сразу после залпа, пока щель открыта."),
        ("РИКОШЕТ","Разгоняется по прямой и один раз отскакивает от препятствия.","Дождись отскока подальше от стены."),
        ("БУРАВ","Ввинчивается в пол и выскакивает снизу в отмеченной точке.","Отойди от метки и бей на выходе."),
        ("ОЧЕРЕДЬ","Три болта по очереди целятся и стреляют. Каждый заново ловит цель.","Двигайся поперёк линии огня."),
        ("БОСС ПРОМЗОНЫ","Ныряет в нефть, оставляет ядовитый след и поднимает из пола нефтяные столбы.","После всплытия броня ненадолго исчезает.")
    };
    int seenMask,bookIndex;
    readonly List<int> book=new();
    static readonly Rect bookBack=new(339,294,121,24);
    const int BookColumns=4;
    Rect BookSlot(int i) {
        int step=book.Count>24?30:40;
        return new Rect(20+i%BookColumns*43,55+i/BookColumns*step,39,step-4);
    }

    void ReadEncounters() {
        seenMask=sandboxRun?0:PlayerPrefs.GetInt(SeenKey,0);
    }
    void RememberFoes() {
        int old=seenMask;
        foreach(var e in foes) if(e.hp>0 && e.type>=0 && e.type<notes.Length) seenMask|=1<<e.type;
        if(!sandboxRun && seenMask!=old) {
            PlayerPrefs.SetInt(SeenKey,seenMask);
            PlayerPrefs.Save();
        }
    }

    void OpenBook() {
        book.Clear();
        for(int i=0;i<notes.Length;i++) if((seenMask&(1<<i))!=0) book.Add(i);
        bookIndex=0;
        menuPage=MenuPage.Bestiary;
        buildPointer=BuildPointer;
        if(!snackSet) snackSet=Resources.Load<Texture2D>("SnackSet");
        if(!speakerArt) speakerArt=Resources.Load<Texture2D>("BasilSpeaker");
    }

    void BookInput() {
        var p=BuildPointer;
        bool click=Input.GetMouseButtonDown(0);
        if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || click && bookBack.Contains(p)) {
            ShowMainPage(pauseChoice); Sound(Fx.Back);return;
        }
        if(book.Count==0) return;
        int previous=bookIndex;
        if(p!=buildPointer || click) {
            buildPointer=p;
            for(int i=0;i<book.Count;i++) if(BookSlot(i).Contains(p)) {bookIndex=i;break;}
        }
        int move=0;
        if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(Bound(KeyCode.A)) || Input.mouseScrollDelta.y>0) move=-1;
        if(Input.GetKeyDown(KeyCode.RightArrow)|| Input.GetKeyDown(Bound(KeyCode.D)) || Input.mouseScrollDelta.y<0) move=1;
        if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(Bound(KeyCode.W))) move=-BookColumns;
        if(Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(Bound(KeyCode.S))) move=BookColumns;
        bookIndex=(bookIndex+move+BookColumns*book.Count)%book.Count;
        if(previous!=bookIndex)Sound(Fx.Focus,.54f);
    }

    void Portrait(int id,Rect r,bool large) {
        Texture2D tex;int w=48,h=48,row=0;
        float centerY=24,extent=26;
        if(id==OilBoss) {
            tex=OilArt;w=128;h=112;centerY=58;extent=124;
        } else if(IndustrialFoe(id)) {
            tex=IndustrialArt;w=h=64;row=id-PlaneDrone;
            centerY=54-FoeHeight(id)*.5f;
            extent=id switch {PlaneDrone=>44,FpvDrone=>44,Bolts=>40,_=>38};
        } else if(NewSnack(id)) {
            tex=snackSet;w=68;h=76;row=id-BaconXL;
            centerY=Giant(id)?37:50;extent=Giant(id)?70:45;
        } else if(ApartmentFoe(id)) {
            tex=FlatFoeArt;w=h=64;row=id-Sausage;
            centerY=58-FoeHeight(id)*.5f;
            extent=id switch { Sushi=>18,FloorMine=>30,SushiBox=>46,PinkBear=>60,Redbox=>48,Sausage=>46,_=>40 };
        } else if(id==Neighbor) {tex=NeighborArt;w=64;h=64;centerY=33;extent=64;}
        else if(id==Speaker) {tex=speakerArt;w=64;h=88;centerY=43;extent=84;}
        else if(id==Hooch || id==Black) {tex=id==Hooch?canGrenadier:blackCanGrenadier;w=44;h=52;centerY=29;extent=42;}
        else if(id==Lemon) {tex=lemon;centerY=25;extent=34;}
        else if(id==Runner) {tex=greenCroutonBag;row=16;centerY=28;extent=17;}
        else {tex=Bag(id);centerY=26;extent=25;}
        if(!tex) return;
        int f=large?(int)(Time.unscaledTime*6)%8:0;
        float k=Mathf.Min(r.width,r.height)/extent;
        Rect dst=new(r.center.x-w*.5f*k,r.center.y-centerY*k,k*w,k*h);
        PixelCanvas.DrawTextureWithTexCoords(dst,tex,new Rect(f*w/(float)tex.width,
            1-(row+1)*h/(float)tex.height,w/(float)tex.width,h/(float)tex.height));
    }

    void DrawBook() {
        float s=scale;
        PanelStart(s,"БЕСТИАРИЙ","Встречено   "+book.Count+" / "+notes.Length);
        Rect Area(float x,float y,float w,float h)=>new(x*s,y*s,w*s,h*s);
        Rect Size(Rect r)=>Area(r.x,r.y,r.width,r.height);
        DevFill(Area(193,55,1,234),new Color32(75,86,80,255));
        for(int i=0;i<book.Count;i++) {
            var a=BookSlot(i);
            int id=book[i];
            bool active=i==bookIndex;
            DevFill(Size(a),active?devGold:new Color32(69,81,75,255));
            DevFill(Area(a.x+1,a.y+1,a.width-2,a.height-2),active?new Color32(73,53,33,255):devInk);
            Portrait(id,Area(a.x+4,a.y+2,31,a.height-4),false);
        }
        if(book.Count==0) {
            PixelText(Area(207,133,244,20),"Записей пока нет",12*s,devGold);
            PixelLines(Area(207,162,244,43),WrapText("Здесь появятся противники, которых встретит Артём.",36),s,Color.white);
        } else {
            int id=book[bookIndex];
            var note=notes[id];
            Color ink=NewSnack(id)?snackInk[id-BaconXL]:id==Speaker?bassTeal:devGold;
            for(int j=5;j>=1;j--) {
                int w=25*j;
                DevFill(Area(330-w,99-9*j,2*w,18*j),Color.Lerp(new Color32(26,34,32,255),ink,(6-j)*.023f));
            }
            Portrait(id,Area(274,59,112,81),true);
            PixelText(Area(202,149,256,22),devEnemies[id].ToUpperInvariant(),14*s,Color.white);
            PixelText(Area(204,174,252,11),note.role,8*s,ink);
            PixelLines(Area(210,191,240,48),WrapText(note.attack,38),s,Color.white);
            DevFill(Area(212,242,235,1),new Color32(83,87,75,255));
            PixelLines(Area(210,246,240,37),WrapText(note.tactic,38),s,devMint);
        }
        bool hover=bookBack.Contains(buildPointer);
        DevFill(Size(bookBack),hover?devGold:new Color32(44,56,52,255));
        PixelText(Size(bookBack),"Назад",8*s,hover?devInk:Color.white);
        PixelCanvas.EndGroup();
    }
}
