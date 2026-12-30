using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    const int ApartmentId=11;
    const int FlatDoorWidth=38;

    // All coordinates in a room template are relative to the walkable top left.
    // The texture adds 10 px at either side, 56 above and 10 below the floor.
    [Serializable] sealed class FlatCatalog { public FlatTemplate[] templates; }
    [Serializable] sealed class FlatTemplate {
        public string key,name,kind;
        public int w,h;
        public FlatBlock[] blocks;
        public FlatLight[] lights;
        [NonSerialized] public Texture2D art;
    }
    [Serializable] struct FlatBlock { public int x,y,w,h,rise; }
    [Serializable] struct FlatLight { public int x,y,radius; public bool day; }
    sealed class TemplateLayout {
        public FlatTemplate[] rooms;
        public int[] shortcuts;
        public int balcony=-1;
        public Vector2Int bench;
    }

    TemplateLayout flat;
    FlatCatalog flatCatalog;
    bool InApartment=>location==Location.Apartment;
    bool InIndustrial=>location==Location.Industrial;
    bool UsesTemplates=>flat!=null;
    string RoomAssets=>InIndustrial?"Industrial/":"Apartment/";
    string RoomName(int i)=>UsesTemplates?flat.rooms[i].name:rooms[plan[i].type];

    void PlanApartment() {
        int min=Math.Max(12,minRooms);
        // The extra branch keeps the balcony independent of the shop and both chests.
        GeneratePlan(rng.Next(min,Math.Max(min,maxRooms)+1)+1,true);
        int balcony=plan.FindIndex(n=>n.type==ApartmentId);
        int shop=plan.FindIndex(n=>n.type==ShopId);
        // The small rooms share one bay. They have separate thresholds, floors
        // and map entries. Reserve this bay before placing the secret passage.
        var bay=plan[entryRoom].cell+Vector2Int.down;
        int left=AddRoom(entryRoom,bay,ApartmentId);
        int right=AddRoom(entryRoom,bay,ApartmentId);
        if(bay.y<0) foreach(var n in plan) n.cell.y++;
        secretRoom=-1;
        if(randomizeRooms) AttachSecret();
        flat=new TemplateLayout{
            rooms=new FlatTemplate[plan.Count],
            balcony=balcony,
            shortcuts=new[]{entryRoom,shop,balcony,bossRoom,transitionRoom}
        };
        flatCatalog??=JsonUtility.FromJson<FlatCatalog>(Resources.Load<TextAsset>("Apartment/Plan").text);
        var deck=flatCatalog.templates.OrderBy(_=>rng.Next()).ToList();
        FlatTemplate Take(string kind) {
            int k=deck.FindIndex(t=>t.kind==kind);
            if(k<0) throw new InvalidOperationException($"Missing apartment room '{kind}' in Apartment/Plan.json");
            var t=deck[k];
            deck.RemoveAt(k);
            return t;
        }
        var a=flat.rooms;
        a[entryRoom]=Take("hall");
        bool swap=rng.Next(2)==0;
        a[left]=Take(swap?"wc":"bath");
        a[right]=Take(swap?"bath":"wc");
        a[balcony]=Take("balcony");
        a[shop]=Take("shop");
        a[bossRoom]=Take("neighbor");
        a[transitionRoom]=Take("stairs");

        // Deal distinct rooms, covering all themes even on a short run.
        var kinds=new[]{"Kitchen","Bed","Toys","Living","corridor"};
        // Deal every theme to a combat room before filling the treasure rooms.
        var remaining=Enumerable.Range(0,plan.Count).Where(i=>a[i]==null).OrderBy(_=>rng.Next())
            .OrderBy(i=>plan[i].HasChest).ToArray();
        int index=0;
        while(index<remaining.Length) {
            foreach(var kind in kinds.OrderBy(_=>rng.Next())) {
                if(index==remaining.Length) break;
                if(!deck.Exists(t=>t.kind==kind)) continue;
                a[remaining[index++]]=Take(kind);
            }
            if(index<remaining.Length && !deck.Exists(t=>kinds.Contains(t.kind)))
                deck.AddRange(flatCatalog.templates.Where(t=>kinds.Contains(t.kind)).OrderBy(_=>rng.Next()));
        }

        ArrangeTemplateRooms(ApartmentId,left,right);
        // Distinguish the two half-width slots on the integer grid as well.
        foreach(var n in plan) n.cell.x*=2;
        plan[left].cell.x--;
        plan[right].cell.x++;
    }

    // Both floors reserve a wider row and column around the boss arena.
    void ArrangeTemplateRooms(int roomType,int left=-1,int right=-1) {
        var a=flat.rooms;
        var boss=plan[bossRoom].cell;
        var extra=new Vector2Int((a[bossRoom].w-400)/2,(a[bossRoom].h-240)/2);
        origins=new Vector2Int[plan.Count];
        interiors=new RectInt[plan.Count];
        mapWidth=mapHeight=0;
        for(int i=0;i<plan.Count;i++) {
            var n=plan[i];var t=a[i];
            if(!n.HasChest && n.type!=ShopId) n.type=roomType;
            n.shape=rng.Next(1000000);
            var mid=new Vector2Int(238+n.cell.x*460+extra.x*(1+Math.Sign(n.cell.x-boss.x)),
                184+n.cell.y*324+extra.y*(1+Math.Sign(n.cell.y-boss.y)));
            if(i==left || i==right) mid.x+=i==left?-78:78;
            origins[i]=mid-new Vector2Int(240,135);
            var bounds=interiors[i]=new RectInt(mid.x-t.w/2,mid.y-t.h/2,t.w,t.h);
            mapWidth=Math.Max(mapWidth,bounds.xMax+16);
            mapHeight=Math.Max(mapHeight,bounds.yMax+16);
        }
    }

    void PlaceApartmentFoes() {
        var seen=new HashSet<string>();
        for(int i=0;i<plan.Count;i++) {
            if(plan[i].HasChest) continue;
            string kind=flat.rooms[i].kind;
            int seed=plan[i].shape;
            bool alternate=!seen.Add(kind) && (seed&1)==0;
            var pair=kind switch {
                "Kitchen"=> (Sausage,alternate?SushiBox:WineBag),
                "Toys"=> (Doll,alternate?Doll:PinkBear),
                "Bed"=> (Ghost,alternate?WineBag:Doll),
                "Living"=> (SushiBox,alternate?Sausage:Redbox),
                "corridor"=> (FloorMine,alternate?Ghost:Redbox),
                _=> (-1,-1)
            };
            if(pair.Item1<0) continue;
            var area=interiors[i];
            var offset=new Vector2Int((seed&2)==0?72:-72,(seed&4)==0?31:-31);
            foreach(int type in new[]{pair.Item1,pair.Item2}) {
                var e=new Body(0,0,type){t=type==WineBag?0:.85+occupants[i].Count*.38};
                var spot=RoomSpot(i,Vector2Int.RoundToInt(area.center)+offset,(int)e.r+3,0);
                if(spot.HasValue) {
                    e.x=spot.Value.x;e.y=spot.Value.y;
                    occupants[i].Add(e);
                }
                offset=-offset;
            }
        }
    }

    void ConnectFlatRooms(int i,int j) {
        var a=interiors[i]; var b=interiors[j];
        int half=FlatDoorWidth/2;
        RectInt first,second,walk;
        if(a.center.y==b.center.y) {
            if(a.x>b.x) { ConnectFlatRooms(j,i); return; }
            int y=(int)a.center.y-half;
            first=new RectInt(a.xMax,y,10,FlatDoorWidth);
            second=new RectInt(b.x-10,y,10,FlatDoorWidth);
            walk=new RectInt(a.xMax,y,b.x-a.xMax,FlatDoorWidth);
        } else {
            if(a.y>b.y) { ConnectFlatRooms(j,i); return; }
            int x=(int)a.center.x-half;
            first=new RectInt(x,a.yMax,FlatDoorWidth,10);
            second=new RectInt(x,b.y-10,FlatDoorWidth,10);
            walk=new RectInt(x,a.yMax,FlatDoorWidth,b.y-a.yMax);
        }
        doors[i][plan[i].links.IndexOf(j)]=first;
        doors[j][plan[j].links.IndexOf(i)]=second;
        passages.Add(walk,(i,j));
        FillFloor(walk,true);
    }

    void BuildTemplateFloor() {
        ResetCombat(); InvalidatePaths();
        if(generated) { generated.gameObject.SetActive(false); Destroy(generated.gameObject); }
        LoadDungeonArt();
        furniture.Clear(); walls.Clear(); decking.Clear(); passages.Clear();
        pits.Clear(); bridges.Clear(); corners.Clear(); hallFloor.Clear();
        merchant=null; teleportTarget=-1;
        if(InIndustrial) PlanIndustrial();
        else PlanApartment();
        flatFront=null;
        room=entryRoom;
        floor=new bool[mapWidth,mapHeight];
        occupants=new List<Body>[plan.Count];
        doors=new RectInt[plan.Count][];
        gateOpening=new float[plan.Count][];
        for(int i=0;i<plan.Count;i++) {
            var t=flat.rooms[i];
            var b=interiors[i];
            if(!t.art) t.art=Resources.Load<Texture2D>(RoomAssets+t.key);
            occupants[i]=new List<Body>();
            gateOpening[i]=new float[plan[i].links.Count];
            doors[i]=new RectInt[plan[i].links.Count];
            decking.Add(b);
            FillFloor(b,true);
            foreach(var p in t.blocks) FillFloor(new RectInt(b.x+p.x,b.y+p.y,p.w,p.h),false);
            if(plan[i].HasChest) AddChest(i);
            if(plan[i].type==ShopId) PlaceShop(origins[i]);
            foreach(int j in plan[i].links) if(j<i) ConnectFlatRooms(i,j);
        }
        if(secretRoom>=0) FillFloor(SecretGate,false);
        var end=interiors[transitionRoom];
        exitDoor=new RectInt(end.xMax-34,(int)end.center.y-19,34,38);
        foes=occupants[room];
        if(InIndustrial) PlaceIndustrialFoes();
        else {
            SetUpPirate();
            SetUpNeighbor();
            PlaceApartmentFoes();
        }
        PrepareRewards();
        plan[room].visited=true;visitedCount=1;
        hero.x=center.x=interiors[room].center.x;
        hero.y=center.y=interiors[room].center.y;hero.t=0;
        fallRemaining=0;
        fadeRemaining=floorNumber>1?.48f:0;
        camX=origins[room].x;camY=origins[room].y-22;
        ResetRoomFog(); ResetMinimap(); AimWorld();
        for(int i=0;i<plan.Count;i++) TryLanding(i,out _);
    }
}
