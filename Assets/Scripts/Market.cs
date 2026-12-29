using System;
using UnityEngine;

public partial class Abdrogalik {
    const int HeartPrice=5;
    bool heartSold;
    enum Stock { None, Gun, Heart }
    Texture2D apartmentStand;

    void PlaceShop(Vector2Int o) {
        merchant=new Body(o.x+240,o.y+96);
        AddProp(new RectInt(o.x+224,o.y+86,32,10),manakov);
        AddProp(new RectInt(o.x+184,o.y+104,112,18),counter,
            InApartment?Resources.Load<Texture2D>("Apartment/ShopCounter"):null);
        if(InApartment && !apartmentStand) apartmentStand=Resources.Load<Texture2D>("Apartment/ShopStand");
        foreach(var item in new[]{Stock.Heart,Stock.Gun}) {
            var p=Stand(item);
            FillFloor(new RectInt((int)p.x-17,(int)p.y-13,34,14),false);
        }
    }

    Vector2 Stand(Stock item)=>new((float)merchant.x+(item==Stock.Gun?78:-78),(float)merchant.y+24);
    Stock NearbyStock {
        get {
            if(mode!=Mode.Play || shopGun<0 && heartSold || merchant==null || plan[room].type!=ShopId) return Stock.None;
            var p=new Vector2((float)hero.x,(float)hero.y);
            if(HasShopGun && (p-Stand(Stock.Gun)).sqrMagnitude<23*23) return Stock.Gun;
            if(!heartSold && (p-Stand(Stock.Heart)).sqrMagnitude<23*23) return Stock.Heart;
            return Stock.None;
        }
    }

    bool BuyNearbyStock() {
        var item=NearbyStock;
        if(item==Stock.None) return false;
        int cost=item==Stock.Gun?GunPrice:HeartPrice;
        if(coins<cost || item==Stock.Heart && hero.hp>=hero.max) {
            Sound(Fx.Reject);return true;
        }
        if(item==Stock.Gun) {
            if(!ObtainWeapon(shopGun)) return true;
        } else {
            heartSold=true;
            hero.hp=Math.Min(hero.hp+1,hero.max);
            Sound(Fx.Heal,.36f);
        }
        coins-=cost;
        Sound(Fx.Buy,.44f);
        return true;
    }

    void DrawStands(float s) {
        void Show(Stock item,bool stocked) {
            var p=Stand(item);
            float x=p.x-CameraX,y=p.y-CameraY+34;
            Color accent=item==Stock.Heart?new Color32(255,87,68,255):devGold;
            void RectAt(float u,float v,float w,float h,Color c)=>DevFill(new Rect((x+u)*s,(y+v)*s,w*s,h*s),c);
            RectAt(-19,-8,38,12,new Color32(20,14,13,142));
            if(InApartment) {
                PixelCanvas.DrawTexture(new Rect((x-17)*s,(y-16)*s,34*s,18*s),apartmentStand);
            } else {
                RectAt(-17,-15,34,17,devInk);
                RectAt(-16,-14,32,15,new Color32(107,56,31,255));
                RectAt(-16,-13,32,10,new Color32(203,128,65,255));
                RectAt(-14,-13,28,10,new Color32(65,35,22,255));
                RectAt(-13,-12,26,8,new Color32(30,56,53,255));
                RectAt(-16,-3,32,1,new Color32(246,175,85,255));
                RectAt(-14,-1,2,1,devGold);
                RectAt(12,-1,2,1,devGold);
            }
            if(!stocked) return;
            RectAt(-3,-2,6,3,devInk);RectAt(-2,-2,4,2,accent);
            float lift=Mathf.Round(Mathf.Sin(fireClock*3+(item==Stock.Gun?0:1)) * 1.5f);
            bool selected=NearbyStock==item;
            float top=y-16-lift-(selected && hero.y>=p.y-6?11:0);
            if(item==Stock.Gun) DrawWeaponIcon(shopGun,x*s,top*s,1.34f*s);
            else PixelCanvas.DrawTextureWithTexCoords(new Rect((x-10)*s,(top-10)*s,20*s,20*s),healthHearts,new Rect(0,0,1f/3,1));
            Glow(p.x,p.y-12,selected?33:22,accent,selected?.34f:.16f);
            if(selected) {
                RectAt(-17,-15,34,1,accent);
                RectAt(-17,1,34,1,accent);
            }
        }
        Show(Stock.Gun,HasShopGun);
        Show(Stock.Heart,!heartSold);
    }

    void DrawPrice(float s) {
        var item=NearbyStock;
        if(item==Stock.None || keys.Contains(KeyCode.Tab)) return;
        var pos=Stand(item);
        bool gun=item==Stock.Gun;
        int cost=gun?GunPrice:HeartPrice;
        string label=(gun?weapons[shopGun].name:"СЕРДЦЕ")+" - "+cost;
        float x=pos.x-CameraX,y=pos.y-CameraY-(hero.y<pos.y-6?27:16);
        var box=new Rect((x-101)*s,(y-6)*s,202*s,17*s);
        for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++)
            if(i!=0 || j!=0) PixelText(new Rect(box.x+i*s,box.y+j*s,box.width,box.height),label,9*s,Color.black);
        PixelText(box,label,9*s,coins>=cost?Color.white:new Color32(255,134,115,255));
    }
}
