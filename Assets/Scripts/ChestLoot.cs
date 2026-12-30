using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    enum LootKind { Card, Item, Weapon }
    const float LootRiseTime=1.15f,LootFallTime=.55f,LootBounceTime=.18f;
    const float LootDuration=LootRiseTime+LootFallTime+LootBounceTime;
    [System.Serializable]
    sealed class FloorLoot {
        public LootKind kind;
        public int id;
        public float born;
        public Vector2 start,landing;
        public string name;
        public string[] description;

        public Vector2 Position(float age) {
            var peak=start+new Vector2((landing.x-start.x)*.35f,-39);
            if(age<LootRiseTime)
                return Vector2.Lerp(start,peak,Mathf.SmoothStep(0,1,age/LootRiseTime));
            float t=(age-LootRiseTime)/LootFallTime;
            if(t<1) return new Vector2(Mathf.Lerp(peak.x,landing.x,t),Mathf.Lerp(peak.y,landing.y,t*t));
            if(age>=LootDuration) return landing;
            float bounce=(age-LootRiseTime-LootFallTime)/LootBounceTime;
            return landing-Vector2.up*(16*bounce*(1-bounce));
        }
    }

    bool NearLoot {
        get {
            var drop=plan[room].loot;
            if(drop==null || fireClock-drop.born<LootDuration) return false;
            double dx=hero.x-drop.landing.x,dy=hero.y-drop.landing.y;
            return dx*dx+dy*dy<=28*28;
        }
    }
    readonly HashSet<int> chestItems=new HashSet<int>();
    const int DuplicateCoins=2;
    // The total stays nearly constant on both a short floor and a large one.
    // Defeating summoned enemies or revisiting rooms cannot mint extra coins.
    const int FloorCoins=GunPrice+2;
    static readonly int[] gunChances={66,73,81,89,96};
    int ChestTier(int seed) => TierFromRoll(seed%1000);

    void PrepareRewards() {
        heartSold=false;
        var rooms=plan.Where((n,i)=>UsesTemplates?i!=bossRoom && occupants[i].Count>0:n.type<ShopId)
            .OrderBy(n=>n.shape).ToArray();
        for(int i=0;i<rooms.Length;i++)
            rooms[i].coinsLeft=(i+1)*FloorCoins/rooms.Length-i*FloorCoins/rooms.Length;
        var shop=plan.Find(n=>n.type==ShopId);
        var stock=Enumerable.Range(1,weapons.Length-1).Where(i=>weaponRanks[i]==0).ToArray();
        shopGun=shop==null || stock.Length==0?-1:stock[shop.shape%stock.Length];
        plan[bossRoom].coinsLeft=3;
    }

    void AddChest(int i) {
        var n=plan[i];
        n.chestTier=Mathf.Max(n.type==SecretId?1:0,ChestTier(n.shape));
        var mid=origins[i]+new Vector2Int(240,135-ChestOffset);
        AddProp(new RectInt(mid.x-21,mid.y-10,42,20),chest,ChestArt(n.chestTier,false));
    }

    [System.Serializable]
    sealed class FloorCoin {
        public Vector2 point,velocity;
        public float age,lift=7,rise=72;
    }

    void ScatterCoins(Vector2 point,int count) {
        var drops=plan[room].drops;
        // A ghost can die inside furniture.
        var target=new Vector2((float)hero.x,(float)hero.y);
        while(point!=target && Blocked(point.x,point.y,3)) point=Vector2.MoveTowards(point,target,4);
        for(int i=0;i<count;i++) {
            float angle=fireClock*4+drops.Count*2.4f;
            drops.Add(new FloorCoin{point=point,velocity=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*58});
        }
    }

    void DropRoomCoins(Body from,bool cleared=false) {
        var n=plan[room];
        if(n.coinsLeft<=0) return;
        int count=cleared?n.coinsLeft:1;
        n.coinsLeft-=count;
        ScatterCoins(new Vector2((float)from.x,(float)from.y),count);
    }

    const int PickupRadius=14;
    void StepCoins(float dt) {
        var drops=plan[room].drops;
        if(drops.Count==0) return;
        bool clear=!DoorsLocked(room);
        var target=new Vector2((float)hero.x,(float)hero.y);
        for(int i=drops.Count-1;i>=0;i--) {
            var c=drops[i];
            c.age+=dt;
            if(clear && c.age>=.24f) {
                float speed=Mathf.Max(340,Vector2.Distance(c.point,target)*5);
                c.point=Vector2.MoveTowards(c.point,target,speed*dt);
                c.lift=Mathf.MoveTowards(c.lift,12,70*dt);
            } else if(c.lift>0 || c.rise>0) {
                var next=c.point+c.velocity*dt;
                if(Blocked(next.x,next.y,3)) c.velocity*=-.45f;
                else c.point=next;
                c.rise-=440*dt;
                c.lift+=c.rise*dt;
                if(c.lift<=0) {
                    c.lift=0;
                    c.rise=c.rise< -36?-c.rise*.38f:0;
                    c.velocity*=.42f;
                }
            }
            if(c.age<.16f || (c.point-target).sqrMagnitude>PickupRadius*PickupRadius) continue;
            drops.RemoveAt(i);
            coins++;
            Sound(Fx.Coin,.27f,null,1.14f,.15f);
        }
    }

    void DrawFloorCoins(float s) {
        foreach(var c in plan[room].drops) {
            float x=(Mathf.Round(c.point.x)-CameraX)*s,y=(Mathf.Round(c.point.y)-CameraY+34)*s;
            DevFill(new Rect(x-5*s,y-2*s,10*s,3*s),new Color32(22,14,9,156));
            Glow(c.point.x,c.point.y-5-c.lift,14,devGold,.38f);
            DrawCoin(x,y-(5+Mathf.Round(c.lift))*s,s);
        }
    }

    int MissingGun() {
        // Manakov's single item and all unopened floor drops are separate prizes.
        var pool=new List<int>();
        for(int id=1;id<weapons.Length;id++) {
            if(id==shopGun || weaponRanks[id]>0) continue;
            if(!plan.Exists(n=>n.loot?.kind==LootKind.Weapon && n.loot.id==id)) pool.Add(id);
        }
        return pool.Count==0?-1:pool[rng.Next(pool.Count)];
    }

    (LootKind kind,int id) RollLoot() {
        if(rng.Next(100)<gunChances[plan[room].chestTier]) {
            int gun=MissingGun();
            if(gun>0) return (LootKind.Weapon,gun);
        }
        if(rng.Next(3)==0 && items.Count<shopCards.Length) {
            var available=Enumerable.Range(0,shopCards.Length).Where(i=>!items.Contains(i)).ToArray();
            return (LootKind.Item,available[rng.Next(available.Length)]);
        }
        return (LootKind.Card,DrawCard(AvailableCards(),rarityWeights));
    }

    Texture2D ChestArt(int tier,bool open) {
        if(tier==4) return open?chestOpen:chest;
        return Resources.Load<Texture2D>("Coffer"+tier+(open?"Open":""));
    }

    void OpenChest() {
        if(!NearChest) return;
        plan[room].opened=true;
        foreach(var prop in furniture)
            if(prop.art==chest && interiors[room].Contains(prop.area.position)) {
                prop.art=chestOpen;
                prop.variant=ChestArt(plan[room].chestTier,true);
            }
        Sound(Fx.Chest,.74f);
        var (kind,id)=RollLoot();
        // Keep the drop clear of both the chest and the teleporter at the room centre.
        var drop=new FloorLoot {
            kind=kind,id=id,born=fireClock,
            start=new Vector2((float)center.x,(float)center.y-ChestOffset-6),
            landing=new Vector2((float)center.x+(hero.x>center.x?-36:36),(float)center.y+9)
        };
        switch(kind) {
            case LootKind.Weapon:
                drop.name=weapons[id].name;
                drop.description=WrapText(weapons[id].description,30);
                break;
            case LootKind.Item:
                drop.name=string.Join(" ",shopCards[id].title);
                drop.description=WrapText(string.Join(" ",shopCards[id].text),30);
                break;
            default:
                drop.name=cards[id].title;
                drop.description=WrapText(cards[id].text,30);
                break;
        }
        plan[room].loot=drop;
    }

    // The player can obtain the same unique reward elsewhere before coming back.
    bool AlreadyOwned(FloorLoot drop) => drop.kind switch {
        LootKind.Weapon => weaponRanks[drop.id]>0,
        LootKind.Item => items.Contains(drop.id),
        _ => Has(drop.id)
    };

    void PickUpLoot() {
        if(!NearLoot) return;
        var drop=plan[room].loot;
        plan[room].loot=null;
        if(AlreadyOwned(drop)) {
            ScatterCoins(drop.landing,DuplicateCoins);
            return;
        }
        switch(drop.kind) {
            case LootKind.Weapon:
                ObtainWeapon(drop.id);
                break;
            case LootKind.Item:
                GiveItem(drop.id);
                chestItems.Add(drop.id);
                break;
            default:
                TakeCard(drop.id);
                break;
        }
        Sound(drop.kind==LootKind.Card && Paired(drop.id)?Fx.Pair:Fx.Pick,.5f);
    }

    void DrawLootIcon(FloorLoot drop,float x,float y,float size) {
        if(drop.kind==LootKind.Weapon) DrawWeaponIcon(drop.id,x,y,size/19);
        else DrawItemIcon(new Rect(x-size/2,y-size/2,size,size),drop.id,drop.kind==LootKind.Item);
    }

    void DrawGroundLoot(float s) {
        var drop=plan[room].loot;
        if(drop==null || fireClock-drop.born<LootDuration) return;
        float x=(drop.landing.x-CameraX)*s,y=(drop.landing.y-CameraY+34)*s;
        DevFill(new Rect(x-10*s,y-2*s,20*s,4*s),new Color32(18,19,15,140));
        Glow(drop.landing.x,drop.landing.y-6,23,devGold,.5f);
        bool gun=drop.kind==LootKind.Weapon;
        float hover=gun?Mathf.Round(3+2*Mathf.Sin(4*fireClock)):0;
        DrawLootIcon(drop,x,y-(8+hover)*s,20*s);
        if(gun && !NearLoot) {
            PixelText(new Rect(x-22*s,y-35*s,44*s,10*s),"ОРУЖИЕ",8*s,devGold);
        }
    }

    void DrawLootOverlay(float s) {
        var drop=plan[room].loot;
        if(drop==null) return;
        float age=fireClock-drop.born;
        var pos=drop.Position(age);
        float x=(Mathf.Round(pos.x)-CameraX)*s,y=(Mathf.Round(pos.y)-CameraY+26)*s;
        if(age<LootDuration) {
            DrawLootIcon(drop,x,y,Mathf.Lerp(8,20,age/.45f)*s);
            for(int i=0;i<8;i++) {
                int dx=(i%2==0?1:-1)*(11+i);
                float dy=13-Mathf.Floor((age*1.3f+i*.375f)%1*28);
                DevFill(new Rect(x+dx*s,y+dy*s,2*s,2*s),devGold);
            }
            return;
        }
        if(!NearLoot || mode!=Mode.Play || keys.Contains(KeyCode.Tab)) return;
        var lines=AlreadyOwned(drop)?new[]{$"Уже есть. При подборе +{DuplicateCoins} монеты."}:drop.description;
        float height=(25+lines.Length*11)*s;
        float top=y-height-30*s;
        x=Mathf.Clamp(x,101*s,(ViewWidth-101)*s);
        if(top<30*s) top=y+22*s;
        DevFill(new Rect(x-98*s,top,196*s,height),new Color32(20,23,21,226));
        PixelText(new Rect(x-92*s,top+3*s,184*s,14*s),drop.name,9*s,devGold);
        PixelLines(new Rect(x-92*s,top+18*s,184*s,height-22*s),lines,s,Color.white);
    }
}
