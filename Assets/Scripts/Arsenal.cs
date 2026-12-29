using UnityEngine;

public partial class Abdrogalik {
    int shopGun=-1;
    bool HasShopGun=>shopGun>0 && weaponRanks[shopGun]==0;
    static readonly Rect closeShopButton=new(178,281,124,25);
    static Rect ShopItemRect(int i)=>new(16+i*152,84,144,176);

    void ClickShop() {
        var p=new Vector2((float)pointerX,(float)pointerY);
        if(closeShopButton.Contains(p)) { Change(Mode.Play);return; }
        for(int i=0;i<shopCards.Length;i++)
            if(ShopItemRect(i).Contains(p)) { Choose(i);return; }
    }

    void DrawShop(float s) {
        var pointer=new Vector2((float)pointerX,(float)pointerY);
        Color ivory=new Color32(255,245,222,255);
        var rim=new Color32(109,111,101,255);
        Rect Area(float x,float y,float w,float h)=>new(x*s,y*s,w*s,h*s);
        Rect Scaled(Rect r)=>Area(r.x,r.y,r.width,r.height);
        void Box(float x,float y,float w,float h,Color c)=>DevFill(Area(x,y,w,h),c);
        void Text(int x,int y,int w,int h,string t,Color c,int size=8)=>PixelText(Area(x,y,w,h),t,size*s,c);
        void Frame(Rect r,Color color,bool hover) {
            DevFill(Scaled(r),hover?ivory:color);
            Box(r.x+1,r.y+1,r.width-2,r.height-2,Color.Lerp(devInk,color,hover?.19f:.075f));
            for(int i=0;i<4;i++) {
                float x=(i%2==0?r.x:r.xMax)-1,y=(i/2==0?r.y:r.yMax)-1;
                Box(x-1,y,4,2,color);Box(x,y-1,2,4,color);Box(x,y,1,1,ivory);
            }
        }
        void Price(int x,int y,int w,int price,bool gone,bool hover) {
            bool canPay=coins>=price;
            Color c=gone?devMuted:canPay?devGold:new Color32(255,132,110,255);
            bool on=hover && canPay && !gone;
            Box(x,y,w,21,on?devGold:devInk);
            if(!gone) DrawCoin((x+15)*s,(y+10)*s,s);
            Text(x+(gone?0:12),y,w-(gone?0:12),21,gone?"ПРОДАНО":price+" монет",on?devInk:c);
        }

        Text(18,27,330,28,"ЛАВКА МАНАКОВА",ivory,16);
        DrawCoin(383*s,41*s,1.3f*s);
        Text(396,28,63,26,coins.ToString(),devGold,14);
        for(int i=0;i<shopCards.Length;i++) {
            var card=shopCards[i];
            var slot=ShopItemRect(i);
            bool taken=items.Contains(i),hover=!taken && slot.Contains(pointer);
            int x=(int)slot.x;
            Color color=taken?rim:rarityInk[card.frame];
            Frame(slot,color,hover);
            Box(x+2,86,140,56,Color.Lerp(devInk,color,.16f));
            DrawItemIcon(Area(x+6,94,39,39),i,true);
            Text(x+45,98,96,12,card.category,taken?devMuted:color);
            PixelLines(Area(x+45,114,96,15),card.title,s,taken?devMuted:ivory,10);
            PixelLines(Area(x+7,147,130,77),card.text,s,taken?devMuted:Color.white);
            Price(x+8,230,128,ShopPrice,taken,hover);
        }
        bool close=closeShopButton.Contains(pointer);
        DevFill(Scaled(closeShopButton),close?devGold:devInk);
        PixelText(Scaled(closeShopButton),"Закрыть",9*s,close?devInk:devGold);
    }
}
