using UnityEngine;

public partial class Abdrogalik {
    static readonly string[] rarityNames={"ОБЫЧНАЯ","НЕОБЫЧНАЯ","РЕДКАЯ","ЭПИЧЕСКАЯ","ЛЕГЕНДАРНАЯ"};
    static readonly Color32[] rarityInk={
        new Color32(214,222,237,255),new Color32(123,255,164,255),new Color32(118,234,255,255),
        new Color32(255,133,81,255),new Color32(255,219,118,255)
    };
    Texture2D cardFrames,cardIcons;
    static readonly (int frame,string category,string[] title,string[] text)[] shopCards={
        (4,"УРОН",new[]{"НАТИСК"},WrapText("+6 к урону",20)),
        (1,"ЛЕЧЕНИЕ",new[]{"ПЕРЕДЫШКА"},WrapText("Восстанавливает полсердца после зачистки зала",20)),
        (3,"ЗДОРОВЬЕ",new[]{"СТОЙКОСТЬ"},WrapText("Добавляет одно полное сердце",20))
    };
    readonly (string[] title,string[] text,string note)[] cardLabels=new (string[],string[],string)[3];

    void PrepareCardText() {
        for(int i=0;i<choices.Length;i++) cardLabels[i]=IsTraining(choices[i])?default:CardText(choices[i],false);
    }

    (string[] title,string[] text,string note) CardText(int id,bool acquired) {
        string text=cards[id].text;
        if(acquired && Repeatable(id)) text+=" за уровень";
        return (WrapText(cards[id].title.ToUpperInvariant(),13),WrapText(text,20),CardNote(id,acquired));
    }

    string CardNote(int id,bool acquired) {
        if(id<=1) return acquired?"ПРИЁМ":"НОВЫЙ ПРИЁМ";
        if(Repeatable(id)) return acquired?"УР. "+stacks[id-6]:"ПОВТОРЯЕМАЯ";
        int other=Partner(id);
        if(other<0) return "";
        if(!Has(other)) return cards[other].title;
        foreach(var pair in pairs)
            if(pair.a==id || pair.b==id) return pair.title;
        return "";
    }

    void DrawItemIcon(Rect rect,int id,bool shop) {
        if(!shop && !cardIcons) cardIcons=Resources.Load<Texture2D>("CardIcons");
        float width=1f/(shop?shopCards.Length:cards.Length);
        PixelCanvas.DrawTextureWithTexCoords(rect,shop?stock:cardIcons,new Rect(id*width,0,width,1));
    }

    // Reuse the engraved silver frame for mint and ember rarities.
    void DrawCardFrame(Rect rect,int tier,bool crop=false) {
        if(!cardFrames) cardFrames=Resources.Load<Texture2D>("CardFrames");
        int tile=tier==3?0:Mathf.Max(0,tier-1);
        var previous=PixelCanvas.color;
        if(tier==1) PixelCanvas.color=new Color(.38f,1,.62f,1);
        else if(tier==3) PixelCanvas.color=new Color(1,.50f,.32f,1);
        var uv=crop?new Rect((tile*144+9)/576f,122/216f,126/576f,64/216f):new Rect(tile*.25f,0,.25f,1);
        PixelCanvas.DrawTextureWithTexCoords(rect,cardFrames,uv);
        PixelCanvas.color=previous;
    }

    void DrawCards(float s) {
        if(mode==Mode.Shop) { DrawShop(s);return; }
        Rect A(int x,int y,int w,int h)=>new(x*s,y*s,w*s,h*s);
        var ivory=new Color32(255,245,222,255);
        PixelText(A(10,12,460,13),$"УРОВЕНЬ {level}   ·   СВОБОДНЫЕ ОЧКИ {upgradePoints}",8*s,devGold);
        PixelText(A(10,29,460,20),"УЛУЧШЕНИЯ",16*s,ivory);
        for(int i=0;i<3;i++) {
            int x=16+i*152,id=choices[i];
            bool train=IsTraining(id);
            int tier=train?id-TrainingCard:cards[id].tier;
            var ink=rarityInk[tier];
            DrawCardFrame(A(x,61,144,216),tier);
            PixelText(A(x+12,69,120,14),rarityNames[tier],8*s,ink);
            if(train) {
                DrawWeaponIcon((int)weapon,(x+72)*s,123*s,3.05f*s);
                PixelText(A(x+9,163,126,21),Current.name,12*s,ivory);
                int count=BonusCount(i);
                for(int j=0;j<count;j++)
                    PixelText(A(x+9,217-9*(count-1)/2+9*j,126,10),BonusName(offeredStats[i][j],!Armed),8*s,Color.white);
            } else {
                DrawItemIcon(A(x+48,99,48,48),id,false);
                PixelLines(A(x+9,164,126,33),cardLabels[i].title,s,ivory,12);
                PixelLines(A(x+12,200,120,45),cardLabels[i].text,s,Color.white);
                int other=Partner(id);
                if(other>=0) {
                    PixelText(A(x+22,242,100,10),Has(other)?"СИНЕРГИЯ":"ПАРА",8*s,Has(other)?devMint:ink);
                    PixelText(A(x+15,253,114,10),cardLabels[i].note,8*s,ivory);
                } else PixelText(A(x+10,249,124,16),cardLabels[i].note,8*s,ink);
            }
            DevFill(A(x+10,281,124,17),Color.Lerp(devInk,train?devGold:ink,.13f));
            PixelText(A(x+10,281,124,17),train?"ОРУЖИЕ":"АРТЁМ",8*s,train?devGold:devMuted);
        }
    }
}
