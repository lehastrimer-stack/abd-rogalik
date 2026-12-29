using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    Texture2D pirat;
    float pirateRewardUntil;
    int pirateReward;
    readonly List<int> exchangeGuns=new(), payment=new(2);
    int tradeIndex;
    bool confirmTrade;
    const int TradeColumns=6, TradePageSize=12;
    int TradePage=>Math.Max(0,tradeIndex)/TradePageSize;
    int TradePages=>Math.Max(1,(exchangeGuns.Count+TradePageSize-1)/TradePageSize);
    static readonly Rect tradeBack=new(60,261,123,24),tradeAccept=new(264,261,156,24);
    static readonly Rect tradePrev=new(52,137,19,45),tradeNext=new(409,137,19,45);
    Rect GunTile(int n) {
        int count=exchangeGuns.Count;
        if(count<=3) {
            float w=count==3?107:138;
            return new Rect(240+(n-(count-1)*.5f)*(w+12)-w/2,107,w,99);
        }
        int rowSize=Math.Min(TradeColumns,count-n+n%TradeColumns);
        float x=215+54*(n%TradeColumns-(rowSize-1)*.5f);
        int y=count-n/TradePageSize*TradePageSize<=TradeColumns?137:112+49*(n%TradePageSize/TradeColumns);
        return new Rect(x,y,50,45);
    }

    bool NearPirate=>InApartment && room==flat.balcony &&
        Math.Abs(hero.x-flat.bench.x)<=45 && Math.Abs(hero.y-flat.bench.y)<=55;

    void SetUpPirate() {
        if(!pirat) pirat=Resources.Load<Texture2D>("Apartment/Pirat");
        var b=interiors[flat.balcony];
        var board=Array.Find(flat.rooms[flat.balcony].blocks,q=>q.y==0 && q.w==138);
        flat.bench=new Vector2Int(b.x+board.x+board.w/2,b.y+board.y+15);
        pirateRewardUntil=0;
        payment.Clear();exchangeGuns.Clear();
    }

    int PirateFrame() {
        float remaining=pirateRewardUntil-fireClock;
        if(remaining>0) return remaining>1.46f?5:remaining>.65f?6:7;
        if(mode==Mode.Trade || NearPirate) return 4;
        int f=(int)(fireClock*6)%26;
        return f==21?3:f<6?0:f<10?1:f<17?2:1;
    }

    void DrawPirate(float s) {
        if(!plan[flat.balcony].visited || !visibleRooms.Contains(flat.balcony)) return;
        var p=flat.bench;
        float x=(p.x-CameraX)*s,y=(p.y-CameraY+34)*s;
        DevFill(new Rect(x-19*s,y-5*s,39*s,4*s),new Color32(65,30,27,118));
        Frame(pirat,p.x,p.y,PirateFrame(),0,48,32,24);
        if(room!=flat.balcony || mode!=Mode.Play || keys.Contains(KeyCode.Tab) || Teleporting) return;
        bool received=pirateRewardUntil>fireClock;
        if(!received && !NearPirate) return;
        string title=received?weapons[pirateReward].name:"ПИРАТ   2 ЗА 1";
        float w=Mathf.Max(82,12+title.Length*6)*s;
        DevFill(new Rect(x-w/2,y-46*s,w,15*s),new Color32(29,20,25,232));
        PixelText(new Rect(x-w/2,y-46*s,w,15*s),title,8*s,received?devMint:devGold);
        if(received && pirateRewardUntil-fireClock>.85f) {
            float u=1-(pirateRewardUntil-fireClock-.85f)/.75f;
            float dx=Mathf.Lerp(-13,(float)(hero.x-p.x),u);
            float dy=Mathf.Lerp(12,(float)(hero.y-p.y)-13,u)-12*Mathf.Sin(Mathf.PI*u);
            DrawWeaponIcon(pirateReward,x+dx*s,y+dy*s,(1-u*u)*1.12f*s);
        }
    }

    void OpenTrade() {
        if(!NearPirate || mode!=Mode.Play || DoorsLocked(room) || Teleporting) return;
        exchangeGuns.Clear();payment.Clear();
        for(int i=1;i<weaponRanks.Length;i++) if(weaponRanks[i]>0) exchangeGuns.Add(i);
        tradeIndex=exchangeGuns.Count>0?Math.Max(0,exchangeGuns.IndexOf((int)weapon)):-1;
        confirmTrade=false;buildPointer=BuildPointer;
        Sound(Fx.Shop,.58f);
        Change(Mode.Trade);
    }

    void CloseTrade() {
        payment.Clear();
        confirmTrade=false;
        Sound(Fx.Back,.55f);
        Change(Mode.Play);
    }

    bool TradePossible=>exchangeGuns.Count>=2 && exchangeGuns.Count<weapons.Length-1;
    void ToggleGun(int index) {
        if(mode!=Mode.Trade || index<0 || index>=exchangeGuns.Count) return;
        confirmTrade=false;
        tradeIndex=index;
        int gun=exchangeGuns[index];
        if(!payment.Remove(gun)) {
            if(!TradePossible || payment.Count==2) { Sound(Fx.Reject,.35f);return; }
            payment.Add(gun);
        }
        confirmTrade=payment.Count==2;
        Sound(Fx.Select,.43f);
    }

    bool CompleteTrade() {
        if(mode!=Mode.Trade || !NearPirate || DoorsLocked(room) || payment.Count!=2 ||
           payment[0]==payment[1] || payment.Exists(id=>id<=0 || id>=weapons.Length || weaponRanks[id]==0)) return false;
        // Choose before taking payment. An empty reward pool cannot consume either gun.
        var pool=new List<int>();
        for(int i=1;i<weaponRanks.Length;i++) if(weaponRanks[i]==0) pool.Add(i);
        if(pool.Count==0) return false;
        int reward=pool[rng.Next(pool.Count)];
        foreach(int id in payment) {
            weaponRanks[id]=0;
            reloadLeft[id]=0;
            rounds[id]=weapons[id].capacity;
            for(int j=0;j<StatCount;j++) weaponStats[id,j]=0;
        }
        payment.Clear();
        pirateReward=reward;pirateRewardUntil=fireClock+1.6f;
        Change(Mode.Play);
        ObtainWeapon(reward);
        Sound(Fx.Pair,.60f);
        return true;
    }

    void TradeKey(KeyCode k) {
        if(k==KeyCode.Escape || k==KeyCode.B) {CloseTrade();return;}
        if(k==KeyCode.Return || k==KeyCode.KeypadEnter) {
            if(confirmTrade) CompleteTrade();
            else if(TradePossible) ToggleGun(tradeIndex);
            else CloseTrade();
            return;
        }
        int count=exchangeGuns.Count;
        if(count==0) return;
        int before=tradeIndex;
        if(k==KeyCode.Tab && payment.Count==2) confirmTrade=!confirmTrade;
        else {
            confirmTrade=false;
            if(k==KeyCode.A || k==KeyCode.LeftArrow) tradeIndex=(tradeIndex+count-1)%count;
            if(k==KeyCode.D || k==KeyCode.RightArrow) tradeIndex=(tradeIndex+1)%count;
            if(k==KeyCode.W || k==KeyCode.UpArrow) tradeIndex=Math.Max(0,tradeIndex-TradeColumns);
            if(k==KeyCode.S || k==KeyCode.DownArrow) {
                if(tradeIndex+TradeColumns>=count && payment.Count==2) confirmTrade=true;
                else tradeIndex=Math.Min(count-1,tradeIndex+TradeColumns);
            }
        }
        if(tradeIndex!=before) Sound(Fx.Focus,.38f);
    }

    void TradePointer(Vector2 p,bool click,float scroll) {
        bool moved=p!=buildPointer;
        buildPointer=p;
        if(click && tradeBack.Contains(p)) { CloseTrade();return; }
        if(click && tradeAccept.Contains(p)) {
            if(!CompleteTrade()) Sound(Fx.Reject,.3f);
            return;
        }
        int page=TradePage;
        if(scroll>0 || click && tradePrev.Contains(p)) page--;
        if(scroll<0 || click && tradeNext.Contains(p)) page++;
        if(page!=TradePage && page>=0 && page<TradePages) {
            tradeIndex=Math.Min(page*TradePageSize+tradeIndex%TradePageSize,exchangeGuns.Count-1);
            confirmTrade=false; Sound(Fx.Flipflop,.28f);return;
        }
        if(!click && !moved) return;
        confirmTrade=tradeAccept.Contains(p) && payment.Count==2;
        for(int i=TradePage*TradePageSize;i<Math.Min(exchangeGuns.Count,(TradePage+1)*TradePageSize);i++) {
            if(!GunTile(i).Contains(p)) continue;
            if(click) ToggleGun(i);
            else if(tradeIndex!=i) {tradeIndex=i;Sound(Fx.Focus,.35f);}
            return;
        }
    }

    void TradeInput() {
        foreach(var k in buildKeys) {
            var key=Bound(k);
            if(key>=KeyCode.Mouse0 || key is KeyCode.UpArrow or KeyCode.DownArrow or KeyCode.LeftArrow or KeyCode.RightArrow) key=k;
            if(Input.GetKeyDown(key)) {TradeKey(k);return;}
        }
        if(Input.GetMouseButtonDown(1)) { CloseTrade();return; }
        TradePointer(BuildPointer,Input.GetMouseButtonDown(0),Input.mouseScrollDelta.y);
    }

    void DrawTrade(float s) {
        Rect R(float x,float y,float w,float h)=>new(x*s,y*s,w*s,h*s);
        void Fill(float x,float y,float w,float h,Color c)=>DevFill(R(x,y,w,h),c);
        void Text(float x,float y,float w,float h,string msg,int px,Color c)=>PixelText(R(x,y,w,h),msg,px*s,c);
        var border=new Color32(132,92,65,255);
        var dark=new Color32(25,20,27,255);
        var wood=new Color32(58,38,38,255);
        var ivory=new Color32(255,239,209,255);
        var muted=new Color32(212,176,145,255);
        Fill(39,44,402,256,dark);
        Fill(41,42,398,255,border);
        Fill(43,44,394,251,dark);
        Fill(45,46,390,50,wood);
        Fill(45,96,390,1,border);
        for(int i=0;i<2;i++) for(int j=0;j<2;j++) {
            int x=42+i*395,y=43+j*252;
            Fill(x-2,y-1,5,3,devGold);Fill(x-1,y-2,3,5,devGold);
        }
        PixelCanvas.DrawTextureWithTexCoords(R(52,48,68,46),pirat,new Rect(.5f,0,.125f,1));
        Text(120,51,183,18,"ПИРАТ",14,devGold);
        Text(107,73,212,15,"Две пушки за одну случайную",9,ivory);
        for(int j=0;j<2;j++) {
            int x=314+34*j;
            Fill(x-1,56,30,30,j<payment.Count?devMint:border);
            Fill(x,57,28,28,dark);
            if(j<payment.Count) DrawWeaponIcon(payment[j],(x+14)*s,70*s,1.05f*s);
            else Text(x,57,28,28,(j+1).ToString(),9,muted);
        }
        Fill(379,70,10,2,devGold);
        for(int n=-3;n<=3;n++) Fill(389-Math.Abs(n),71+n,2,1,devGold);
        Fill(397,56,30,30,devGold); Fill(398,57,28,28,dark);
        Text(398,57,28,28,"?",14,devGold);
        int start=TradePage*TradePageSize;
        int npage=Math.Min(TradePageSize,exchangeGuns.Count-start);
        for(int i=0;i<npage;i++) {
            int j=i+start,id=exchangeGuns[j];
            var slot=GunTile(j);
            float x=slot.x,y=slot.y;
            bool paid=payment.Contains(id), focus=tradeIndex==j && !confirmTrade;
            var tint=paid?devMint:focus?devGold:border;
            Fill(x-1,y-1,slot.width+2,slot.height+2,tint);
            Fill(x,y,slot.width,slot.height,Color.Lerp(dark,paid?devMint:weapons[id].color,paid?.22f:focus?.19f:.095f));
            if(exchangeGuns.Count<=3) {
                DrawWeaponIcon(id,slot.center.x*s,(y+34)*s,2.55f*s);
                Text(x+2,y+62,slot.width-4,15,weapons[id].name,exchangeGuns.Count==3?8:10,ivory);
            } else DrawWeaponIcon(id,slot.center.x*s,(y+18)*s,1.51f*s);
            Text(x,slot.yMax-15,slot.width,11,"УР. "+weaponRanks[id],8,paid?devMint:ivory);
            if(paid) {
                Fill(x,y,12,12,devMint);
                Text(x,y,12,12,(payment.IndexOf(id)+1).ToString(),8,dark);
            }
        }
        if(TradePages>1) {
            for(int i=-4;i<=4;i++) {
                if(TradePage>0) Fill(58+Math.Abs(i),158+i,2,1,tradePrev.Contains(buildPointer)?devGold:ivory);
                if(TradePage<TradePages-1) Fill(420-Math.Abs(i),158+i,2,1,tradeNext.Contains(buildPointer)?devGold:ivory);
            }
            Text(52,216,47,14,$"{TradePage+1}/{TradePages}",8,muted);
        }
        if(tradeIndex<0) Text(63,143,354,25,"Пушек для обмена пока нет",12,ivory);
        else if(exchangeGuns.Count<=3)
            Text(55,214,370,17,"Пират отдаст пушку, которой у тебя ещё нет",9,ivory);
        else Text(90,214,300,17,weapons[exchangeGuns[tradeIndex]].name,11,ivory);
        string info=exchangeGuns.Count<2?exchangeGuns.Count==1?"Нужна ещё одна пушка":"Трость остаётся у тебя":
            !TradePossible?"Собраны все пушки":payment.Count==2?"Обмен окончательный":$"Выбрано   {payment.Count} / 2";
        Text(56,233,368,14,info,9,payment.Count==2?devMint:muted);
        Fill(51,252,378,1,border);
        void Button(Rect pos,string label,Color c,bool highlight) {
            Fill(pos.x,pos.y,pos.width,pos.height,c);
            if(!highlight) Fill(pos.x+1,pos.y+1,pos.width-2,pos.height-2,wood);
            Text(pos.x,pos.y,pos.width,pos.height,label,9,highlight?dark:c);
        }
        Button(tradeBack,"Отмена",ivory,tradeBack.Contains(buildPointer));
        Button(tradeAccept,"Обменять",payment.Count==2?devMint:border,
               payment.Count==2 && (confirmTrade || tradeAccept.Contains(buildPointer)));
    }
}
