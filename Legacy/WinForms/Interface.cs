using System;
using System.Drawing;
using System.Collections.Generic;

partial class Basement {
    const int night=0x171323,panel=0x272034,edge=0x574058,cream=0xffedc5,muted=0xb39bb0,jade=0x70edbd;
    static readonly Dictionary<char,Rectangle[]> alphabet=Alphabet();
    static Dictionary<char,Rectangle[]> Alphabet() {
        var result=new Dictionary<char,Rectangle[]>();
        foreach(string row in new[]{
            "АA 0e11111f111111","Б 1f10101e11111e","ВB 1e11111e11111e","Г 1f101010101010",
            "Д 07090909111f11","ЕE 1f10101e10101f","Ё 0a001f101e101f","Ж 1515150e151515",
            "З 1e01010e01011e","И 11111315191111","Й 0a041113151911","КK 11121418141211",
            "Л 0f090909091911","МM 111b1515111111","НH 1111111f111111","ОO 0e11111111110e",
            "П 1f111111111111","РP 1e11111e101010","СC 0f10101010100f","ТT 1f040404040404",
            "УY 1111110f01010e","Ф 040e1515150e04","ХX× 11110a040a1111","Ц 12121212121f01",
            "Ч 1111110f010101","Ш 1515151515151f","Щ 15151515151f01","Ъ 1810080e09090e",
            "Ы 1111111d15151d","Ь 1010101e11111e","Э 1e01010f01011e","Ю 1215151d151512","Я 0f11110f050911",
            "D 1e11111111111e","F 1f10101e101010","G 0f10101711110e","I 0e04040404040e","J 0702020212120c",
            "L 1010101010101f","N 11191513111111","Q 0e11111115120d","R 1e11111e141211","S 0f10100e01011e",
            "U 1111111111110e","V 11111111110a04","W 11111115151b11","Z 1f01020408101f",
            "0 0e11131519110e","1 040c040404040e","2 0e11010204081f","3 1e01010e01011e","4 02060a121f0202",
            "5 1f10101e01011e","6 0e10101e11110e","7 1f010204080808","8 0e11110e11110e","9 0e11110f01010e",
            ". 00000000000c0c",", 00000000000c08","! 04040404040004","? 0e110102040004","/ 01010204081010",
            "+ 0004041f040400","-–— 0000001f000000","% 19190204081313","· 00000004000000",": 00040000000400",
            "[ 0e08080808080e","] 0e02020202020e","| 04040404040404","« 0000050a140a05","» 0000140a050a14"
        }) {
            var data=row.Split(' ');
            var bars=new List<Rectangle>();
            for(int y=0;y<7;y++) {
                int bits=Convert.ToInt32(data[1].Substring(y*2,2),16);
                for(int x=0;x<5;x++) if((bits&(16>>x))!=0) {
                    int start=x;
                    while(x<4 && (bits&(8>>x))!=0) x++;
                    bars.Add(new Rectangle(start,y,x-start+1,1));
                }
            }
            foreach(char key in data[0]) result.Add(key,bars.ToArray());
        }
        return result;
    }
    static void Label(Graphics g,string message,int x,int y,int c,int size=1,bool centered=false) {
        if(centered) x-=(message.Length*6-1)*size/2;
        using(var brush=new SolidBrush(Tint(c))) foreach(char key in message.ToUpperInvariant()) {
            Rectangle[] glyph;
            if(key!=' ') {
                if(!alphabet.TryGetValue(key,out glyph)) glyph=alphabet['?'];
                foreach(var b in glyph) g.FillRectangle(brush,x+b.X*size,y+b.Y*size,b.Width*size,size);
            }
            x+=size*6;
        }
    }
    void Lines(Graphics g,string text,int x,int y,int width,int c) {
        string line="";
        foreach(string word in text.Split(' ')) {
            if(line.Length+word.Length+1>width) {
                Label(g,line,x,y,c,1,true); y+=11; line="";
            }
            line+=(line.Length==0?"":" ")+word;
        }
        Label(g,line,x,y,c,1,true);
    }
    void Panel(Graphics g,int x,int y,int w,int h,int border,int fill) {
        Rect(g,0x0d0a15,x+2,y+3,w,h); Rect(g,border,x+2,y,w-4,h);Rect(g,border,x,y+2,w,h-4);
        Rect(g,fill,x+2,y+2,w-4,h-4);
        for(int i=0;i<2;i++) for(int j=0;j<2;j++) Rect(g,cream,x+3+i*(w-8),y+3+j*(h-8),2,2);
    }
    void Meter(Graphics g,int x,int y,int w,int h,double ratio,int c) {
        Rect(g,0x100d18,x,y,w,h);
        int n=(int)Math.Round((w-2)*Math.Max(0,Math.Min(1,ratio)));
        if(n>0) {Rect(g,c,x+1,y+1,n,h-2);Rect(g,cream,x+1,y+1,n,1);}
    }
    void Hud(Graphics g) {
        Rect(g,night,0,0,480,34); Rect(g,edge,0,33,480,1);
        Panel(g,3,2,30,28,accents[pick],panel);
        g.DrawImage(sprites,new Rectangle(5,5,26,23),pick*32+3,36,26,23,GraphicsUnit.Pixel);
        Label(g,names[pick],38,5,cream);
        Label(g,hero.hp+"/"+hero.max,96,5,0xffada2);
        Meter(g,38,15,103,7,hero.hp/hero.max,0xec4657);
        Meter(g,38,24,103,4,(double)xp/Need,jade);
        Label(g,"УР "+level,150,5,jade);
        Disc(g,yellow,154,22,4);Rect(g,wood,154,20,1,5);
        Label(g,coins.ToString(),162,19,yellow);
        Meter(g,149,27,34,4,1-rollDelay/RollDelay,Dodging?blue:rollDelay>0?yellow:jade);
        if(room!=4 || foes.Count==0) {
        Label(g,"БАНЯ  /  "+(room+1)+" ИЗ 5",192,5,muted);
        Label(g,rooms[route[room]],192,19,cream);
        if(foes.Count>0) Label(g,"ВРАГИ "+foes.Count,321,6,0xff9982);
        else Label(g,"ОТКРЫТО",321,6,jade);
        if(boost>0) Label(g,"+40% "+boost.ToString("0.0"),321,19,yellow);
        else if(items.Count>0) foreach(int i in items) Spark(g,327+i*14,22,yellow,4);
        }
        for(int i=0;i<5;i++) {
            var o=origins[i]; int u=389+o.X/18,v=4+o.Y/23;
            if(i<4) Line(g,edge,u+10,v+5,399+origins[i+1].X/18,9+origins[i+1].Y/23,3);
            Rect(g,i==room?yellow:occupants[i].Count==0?jade:edge,u,v,21,10);
            Rect(g,i==room?0x794637:night,u+1,v+1,19,8);
            if(i==2 || i==4) Label(g,i==2?"М":"Б",u+10,v+2,i==2?jade:pink,1,true);
        }
        Rect(g,white,389+(int)hero.x/18,4+(int)hero.y/23,3,3);
        Rect(g,night,0,304,480,34);
        for(int i=0;i<4;i++) {
            int x=i*120;
            bool locked=i>=2 && !Has(i-2);
            int c=locked?muted:cd[i]>.01?yellow:jade;
            Rect(g,edge,x,304,119,1);
            Label(g,bindings[i],x+5,309,c);
            if(locked) Label(g,"ЗАКРЫТО",x+72,309,muted);
            else if(cd[i]>.01 && i>0) Label(g,cd[i].ToString("0.0")+" С",x+74,309,yellow);
            Label(g,moves[pick,i],x+5,320,locked?muted:cream);
            Meter(g,x+3,331,114,4,locked?0:1-cd[i]/(i==0?delay:cooldown[pick,i]),c);
        }
        if(room==4 && foes.Count>0) {
            var boss=foes[0];
            Panel(g,186,3,195,27,0xab5263,night);
            Label(g,boss.hp>boss.max/2?"БАННИК":"БАННИК  /  ЛЮТЫЙ ПАР",283,8,cream,1,true);
            Meter(g,192,18,183,7,boss.hp/boss.max,0xf44756);
        }
    }
    int CardTop(int i) {
        double t=Math.Max(0,Math.Min(1,(clock.Elapsed.TotalSeconds-overlayStart-i*.04)*4));
        return 81+(int)(32*Math.Pow(1-t,3)-Math.Sin(t*Math.PI)*4);
    }
    int CardAtPointer() {
        for(int i=0;i<3;i++) if(new Rectangle(15+i*152,CardTop(i),146,181).Contains((int)pointerX,(int)pointerY)) return i;
        return -1;
    }
    void Emblem(Graphics g,int id,int x,int y,int color) {
        for(int j=0;j<12;j++) {double a=j*Math.PI/6+clock.Elapsed.TotalSeconds*.42; Rect(g,color,x+Cos(a,24),y+Sin(a,24),2,2);}
        Ring(g,color,x,y,21); Ring(g,edge,x,y,18);
        if(id==9 || id==12) {
            Disc(g,0xf05161,x-5,y-3,6);Disc(g,0xf05161,x+5,y-3,6);
            for(int j=0;j<11;j++) Rect(g,0xf05161,x-10+j,y+j,21-2*j,1);
            Rect(g,cream,x-7,y-7,4,3);
        } else if(id==2 || id==3) {
            for(int j=0;j<3;j++) {
                int r=5+4*j;
                using(var pen=new Pen(Tint(j==1?cream:color),2)) {
                    g.DrawArc(pen,x-r,y-r,r*2,r*2,-55,110);
                    g.DrawArc(pen,x-r,y-r,r*2,r*2,125,110);
                }
            }
            if(id==3) Label(g,"+",x,y-3,white,1,true);
        } else if(id==4 || id==5) {
            Label(g,id==4?"Q":"R",x-3,y-7,color,2,true);
            Spark(g,x+8,y-7,white,5);
        } else if(id==7) {
            Ring(g,color,x,y,10,2);Line(g,white,x,y,x+5,y-6,2);
            Disc(g,cream,x,y,2); Rect(g,color,x-3,y-14,7,3);
        } else if(id==11) {
            Line(g,green,x,y+12,x,y-1,3);
            Disc(g,0x469861,x-6,y-5,6); Disc(g,green,x+6,y-7,6);
            Line(g,white,x-9,y-7,x,y+2);Line(g,white,x+9,y-10,x,y+2);
        } else if(id==8) {
            for(int j=-1;j<=1;j+=2) for(int k=-9;k<=9;k++) Rect(g,color,x+j*5-Math.Abs(k),y+k,5,1);
        } else if(id<2) {
            g.DrawImage(sprites,new Rectangle(x-16,y-16,32,31),pick*32,36,32,31,GraphicsUnit.Pixel);
            Label(g,id==0?"Q":"R",x+10,y+8,yellow);
        } else {
            for(int j=0;j<19;j++) Rect(g,color,x-9+j,y-2-Math.Min(j,18-j),5,5);
            Rect(g,color,x-3,y-6,8,16);Rect(g,cream,x-2,y-6,2,14);
            Spark(g,x+10,y+8,white,4);
        }
    }
    void Overlay(Graphics g) {
        using(var dim=new SolidBrush(Color.FromArgb(198,11,8,21))) g.FillRectangle(dim,0,0,480,338);
        bool shop=mode==Mode.Shop;
        if(shop || mode==Mode.Level) {
            Label(g,shop?"ЛАВКА МАНАКОВА":"УРОВЕНЬ "+level,240,35,yellow,2,true);
            Label(g,shop?"КАРТОЧКИ ПОКЕМОНОВ   /   МОНЕТ "+coins:"ВЫБЕРИ ОДНО УЛУЧШЕНИЕ",240,59,cream,1,true);
            for(int i=0;i<3;i++) {
                int id=shop?10+i:choices[i],x=15+i*152,y=CardTop(i);
                bool selected=CardAtPointer()==i,off=shop && (items.Contains(i)||coins<5);
                int c=off?muted:shop?yellow:id<2?accents[pick]:id<6?0xd4a0ff:jade;
                Panel(g,x,y,146,181,selected?white:c,selected?0x423149:panel);
                if(selected) {
                    int glint=(int)(clock.Elapsed.TotalSeconds*82)%134;
                    Spark(g,x+6+glint,y,white,4); Spark(g,x+140-glint,y+180,white,4);
                }
                Rect(g,night,x+6,y+6,134,64);
                Label(g,(i+1).ToString(),x+11,y+11,c);
                Emblem(g,id,x+73,y+38,c);
                string[] info=(shop?artifacts[i]:Card(id)).Split('|');
                Lines(g,info[0],x+73,y+78,21,c);
                Rect(g,edge,x+15,y+102,116,1);
                Lines(g,info[1],x+73,y+110,21,cream);
                Rect(g,night,x+8,y+156,130,17);
                Label(g,shop?(items.Contains(i)?"КУПЛЕНО":"5 МОНЕТ"):id<2?"НОВЫЙ ПРИЁМ":id<6?"УСИЛЕНИЕ":"ХАРАКТЕРИСТИКА",x+73,y+161,c,1,true);
            }
            Label(g,shop?"ЛКМ   КУПИТЬ      ESC   ВЫЙТИ":"ЛКМ   ИЛИ   1 / 2 / 3",240,287,cream,1,true);
            return;
        }
        Panel(g,43,46,394,246,yellow,panel);
        bool pause=mode==Mode.Pause;
        Label(g,pause?"ПАУЗА":mode==Mode.Win?"БАНЯ ПРОЙДЕНА":"ЗАБЕГ ОКОНЧЕН",240,69,yellow,2,true);
        Label(g,names[pick]+"   /   УРОВЕНЬ "+level+"   /   "+coins+" МОНЕТ",240,101,cream,1,true);
        if(pause) {
            Lines(g,starters[pick],240,122,56,cream);
            for(int i=0;i<2;i++) Lines(g,Card(i).Replace("|","   "),240,153+i*26,56,Has(i)?jade:muted);
            Lines(g,passiveNames[pick]+"   "+passiveHints[pick],240,211,56,yellow);
            int n=0; foreach(int id in items) Label(g,artifacts[id].Split('|')[0],80+105*n++,239,blue);
        } else Emblem(g,0,240,179,jade);
        Label(g,pause?"ПКМ   ПЕРЕКАТ    ESC   ПРОДОЛЖИТЬ    ENTER   ВО ДВОР":"ENTER   ВО ДВОР",240,264,jade,1,true);
    }
}
