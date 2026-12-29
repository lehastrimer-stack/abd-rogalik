using System;
using UnityEngine;

public partial class Abdrogalik {
    readonly Texture2D[] weaponArt=new Texture2D[weapons.Length];
    Texture2D WeaponIcon(int slot) {
        if(!weaponArt[slot]) weaponArt[slot]=Resources.Load<Texture2D>("Gun"+slot);
        return weaponArt[slot];
    }

    void DrawWeaponIcon(int slot,float x,float y,float size,float angle=35) {
        bool cane=slot==(int)Weapon.Cane;
        float rotation=cane?angle:-15;
        if(!cane && angle==-65) rotation=0;
        var saved=PixelCanvas.matrix;
        PixelCanvas.RotateAroundPivot(rotation,new Vector2(x,y));
        PixelCanvas.DrawTexture(new Rect(x-12*size,y-8*size,24*size,16*size),WeaponIcon(slot));
        PixelCanvas.matrix=saved;
    }

    static void DrawCoin(float x,float y,float s) {
        void Band(int dx,int dy,int w,int h,Color ink) =>
            DevFill(new Rect(x+dx*s,y+dy*s,w*s,h*s),ink);
        var edge=new Color32(104,48,21,255);
        var shine=new Color32(255,244,159,255);
        Band(-3,-5,6,10,edge); Band(-5,-3,10,6,edge);
        Band(-4,-4,8,8,edge);
        Band(-2,-4,4,8,devGold); Band(-4,-2,8,4,devGold);
        Band(-3,-3,6,6,devGold);
        Band(-2,-3,4,1,shine); Band(-3,-2,1,3,shine);
        Band(-1,-2,2,4,edge); Band(1,2,2,1,new Color32(211,116,31,255));
    }

    void HudText(float x,float y,float w,string label,Color ink,float s,bool center=true) {
        PixelText(new Rect((x+1)*s,(y+1)*s,w*s,11*s),label,8*s,Color.black,center);
        PixelText(new Rect(x*s,y*s,w*s,11*s),label,8*s,ink,center);
    }
    Texture2D skillTokens;
    void DrawReadiness(float s) {
        if(!skillTokens) skillTokens=Resources.Load<Texture2D>("SkillTokens");
        int x=9,y=31+26*((int)(hero.max-1)/14);
        void Token(int art,double remaining,double span,Color tint,bool spentCharge=false) {
            var old=PixelCanvas.color;
            bool cooling=remaining>0;
            var shade=new Color32(14,18,18,204);
            DevFill(new Rect((x-1)*s,y*s,18*s,17*s),shade);
            DevFill(new Rect(x*s,(y-1)*s,16*s,19*s),shade);
            if(cooling || spentCharge) PixelCanvas.color=new Color(.44f,.42f,.52f,.78f);
            PixelCanvas.DrawTextureWithTexCoords(new Rect(x*s,y*s,16*s,16*s),skillTokens,new Rect(.2f*art,0,.2f,1));
            PixelCanvas.color=old;
            int fill=spentCharge?0:cooling?Mathf.FloorToInt(16*Mathf.Clamp01(1-(float)(remaining/Math.Max(span,.001)))):16;
            if(fill>0) DevFill(new Rect(x*s,(y+16)*s,fill*s,s),tint);
            x+=22;
        }
        Token(0,rollDelay,RollDelay,devMint);
        Token(Armed?1:4,cd[1],abilitySpan[1],devGold);
        if(Has(0)) Token(2,cd[2],abilitySpan[2],new Color32(98,229,199,255));
        if(Has(1)) Token(3,0,1,new Color32(255,131,119,255),mealUsed);
        if(shield>0) HudText(7,y+20,60,$"Щит ×{shield}",devMint,s,false);
    }

    void DrawMagazine(int slot,float s) {
        int count=rounds[slot],capacity=Current.capacity;
        int pitch=Math.Min(15,(HudHeight-131)/capacity);
        int right=HudWidth-14,bottom=HudHeight-44;
        int half=Math.Min(8,(pitch+3)/2);
        // Use the very same atlas cell as the projectile. Empty positions remain
        // small dim notches so even a partial magazine is legible without numbers.
        int top=bottom-(capacity-1)*pitch;
        DevFill(new Rect((right-9)*s,(top-8)*s,18*s,((capacity-1)*pitch+16)*s),new Color32(12,18,17,142));
        for(int i=0;i<capacity;i++) {
            int y=bottom-i*pitch;
            if(i>=count) {
                DevFill(new Rect((right-2)*s,(y-1)*s,4*s,2*s),new Color32(117,122,107,229));
                continue;
            }
            int col=slot,row=1;
            if(weapon==Weapon.Domino) {col=34+capacity-i;row=0;}
            if(weapon==Weapon.Signal) {col=9+(signalPhase+count-1-i)%3;row=0;}
            PixelCanvas.DrawTextureWithTexCoords(new Rect((right-half)*s,(y-half)*s,2*half*s,2*half*s),
                shotArt,new Rect(col*16f/shotArt.width,.5f*row,16f/shotArt.width,.5f));
        }
    }

    void DrawWeaponHud(float s) {
        int slot=(int)weapon;
        DrawReadiness(s);
        int x=HudWidth-54,y=HudHeight-32;
        var tint=Current.color;
        var edge=new Color32(14,18,17,222);
        void Box(int left,int top,int w,int h,Color c)=>DevFill(new Rect((x+left)*s,(y+top)*s,w*s,h*s),c);
        if(Armed) DrawMagazine(slot,s);
        Box(0,1,49,26,edge);Box(2,0,45,28,edge);
        Box(2,0,45,1,tint);
        DrawWeaponIcon(slot,(x+24)*s,(y+13)*s,1.56f*s);
        if(ReloadTime>0) Box(2,25,Mathf.CeilToInt(45*(1-(float)(ReloadTime/ReloadDuration(slot)))),2,devMint);
        if(weaponNotice>0) {
            string label=Current.name;
            int w=label.Length*6+10;
            Box(-w,7,w,14,edge);
            HudText(x-w,y+8,w,label,tint,s);
        }
        DrawCoin(17*s,(y+16)*s,s);
        HudText(26,y+11,55,coins.ToString(),devGold,s,false);
        if(upgradePoints>0) HudText(55,y+11,80,$"Очки {upgradePoints}",devMint,s,false);
        if(Armed && (ReloadTime>0 || charging) && roll<=0) {
            int hx=Mathf.RoundToInt((float)(hero.x-CameraX));
            int hy=Mathf.RoundToInt((float)(hero.y-CameraY))-4;
            int fill=Mathf.CeilToInt(30*(charging?(float)(pressure/BoilTime):1-(float)(ReloadTime/ReloadDuration(slot))));
            DevFill(new Rect((hx-17)*s,(hy-1)*s,34*s,5*s),edge);
            DevFill(new Rect((hx-15)*s,hy*s,30*s,3*s),new Color32(62,78,73,255));
            DevFill(new Rect((hx-15)*s,hy*s,fill*s,3*s),tint);
            DevFill(new Rect((hx-16)*s,(hy-1)*s,s,5*s),Color.white);
            DevFill(new Rect((hx+15)*s,(hy-1)*s,s,5*s),Color.white);
        }
    }

}
