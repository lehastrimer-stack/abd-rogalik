using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    const int ShopId=5, BossId=6, TreasureId=7, EntryId=8, TransitionId=9, SecretId=10;
    const int PitchX=544, PitchY=334;
    [SerializeField, Min(12)] int minRooms=14;
    [SerializeField, Min(12)] int maxRooms=22;

    [System.Serializable]
    sealed class Node {
        public Vector2Int cell;
        public Vector2Int pad;
        public float charge;
        public readonly List<Corpse> fallen=new();
        public readonly List<Fragment> debris=new List<Fragment>();
        public readonly List<Vector2> scorches=new List<Vector2>();
        public readonly List<FloorCoin> drops=new();
        public int type,shape,coinsLeft,chestTier,pattern;
        public readonly List<int> links=new List<int>(4);
        public bool visited,opened,hidden;
        public bool HasChest=>type==TreasureId || type==SecretId;
        public FloorLoot loot;
        public List<Body> wave;
        public double waveTimer;
        public Node(Vector2Int point,int id) {cell=point;type=id;}
    }
    readonly List<Node> plan=new List<Node>();
    int entryRoom,bossRoom,transitionRoom,mapWidth,mapHeight;
    RoomSlot[] activeRooms;
    Transform generated;

    void Link(int a,int b) {
        plan[a].links.Add(b);
        plan[b].links.Add(a);
    }
    int AddRoom(int parent,Vector2Int cell,int type) {
        int i=plan.Count;
        plan.Add(new Node(cell,type));
        if(parent>=0) Link(parent,i);
        return i;
    }
    int CombatType(int parent) {
        int type=rng.Next(4);
        return type>=plan[parent].type?type+1:type;
    }
    void GeneratePlan(int count,bool apartment=false) {
        plan.Clear();
        AddRoom(-1,Vector2Int.zero,rng.Next(5));
        int length=rng.Next(Math.Max(4,count/4),(count-4)/2+1);
        int width=rng.Next(2,length-1),height=length-width;
        // Walk two monotone paths. At each diagonal keep the lower path strictly
        // west of the upper one until both reach the boss.
        int upper=0,lower=0;
        for(int d=1;d<length;d++) {
            var a=plan[upper].cell;
            var b=plan[lower].cell;
            bool east=a.y==height-1 || (a.x<width && (d==1 || rng.Next(2)==0));
            a+=east?Vector2Int.right:Vector2Int.up;
            b+=b.y==height || (b.x+1<a.x && rng.Next(2)==0)?Vector2Int.right:Vector2Int.up;
            upper=AddRoom(upper,a,CombatType(upper));
            lower=AddRoom(lower,b,CombatType(lower));
        }
        bossRoom=AddRoom(upper,new Vector2Int(width,height),BossId);
        Link(lower,bossRoom);

        var sides=new[]{Vector2Int.right,Vector2Int.left,Vector2Int.up,Vector2Int.down};
        var occupied=Enumerable.Range(0,plan.Count).ToDictionary(i=>plan[i].cell);
        occupied.Add(Vector2Int.left,-1);
        occupied.Add(plan[bossRoom].cell+Vector2Int.right,-1);
        // Either orientation needs room for the washrooms above the hall.
        if(apartment) foreach(int y in new[]{-1,1})
            occupied.Add(new Vector2Int(-1,y),-1);
        int trunk=count-4;
        // Replace a straight connection with a three-edge bend on free cells.
        if(plan.Count+2<=trunk) {
            var bends=new List<(int a,int b,Vector2Int p,Vector2Int q)>();
            for(int i=1;i<bossRoom;i++) foreach(int j in plan[i].links) {
                if(j<=i || j==bossRoom) continue;
                var delta=plan[j].cell-plan[i].cell;
                foreach(int sign in new[]{-1,1}) {
                    var offset=new Vector2Int(-delta.y,delta.x)*sign;
                    var p=plan[i].cell+offset;
                    var q=plan[j].cell+offset;
                    if(!occupied.ContainsKey(p) && !occupied.ContainsKey(q)) bends.Add((i,j,p,q));
                }
            }
            if(bends.Count!=0) {
                var (a,b,p,q)=bends[rng.Next(bends.Count)];
                plan[a].links.Remove(b); plan[b].links.Remove(a);
                int u=AddRoom(a,p,CombatType(a));
                int v=AddRoom(u,q,CombatType(u));
                occupied.Add(p,u); occupied.Add(q,v);
                Link(v,b);
            }
        }
        while(plan.Count<count) {
            var frontier=new List<(int parent,Vector2Int point)>();
            for(int i=1;i<Math.Min(plan.Count,trunk);i++) {
                if(i==bossRoom) continue;
                foreach(var side in sides) {
                    var p=plan[i].cell+side;
                    if(!occupied.ContainsKey(p)) frontier.Add((i,p));
                }
            }
            var choice=frontier[rng.Next(frontier.Count)];
            int left=count-plan.Count;
            int type=left switch {
                1 or 2=>TreasureId, 3=>ShopId, 4 when apartment=>ApartmentId,
                _=>CombatType(choice.parent)
            };
            int next=AddRoom(choice.parent,choice.point,type);
            occupied.Add(choice.point,next);
            if(left<=4) continue;
            foreach(var side in sides) {
                if(occupied.TryGetValue(choice.point+side,out int near) && near>0 &&
                   near!=bossRoom && near!=choice.parent && rng.Next(3)==0) Link(near,next);
            }
        }
        if(rng.Next(2)==0) foreach(var n in plan) n.cell.y=-n.cell.y;
        AddEndpoints();
    }
    void AddEndpoints() {
        entryRoom=AddRoom(0,plan[0].cell+Vector2Int.left,EntryId);
        transitionRoom=AddRoom(bossRoom,plan[bossRoom].cell+Vector2Int.right,TransitionId);
        int minX=plan.Min(n=>n.cell.x),minY=plan.Min(n=>n.cell.y);
        foreach(var n in plan) n.cell-=new Vector2Int(minX,minY);
    }
    void PrepareLayout() {
        secretRoom=-1;
        if(generated) {
            generated.gameObject.SetActive(false);
            Destroy(generated.gameObject);
        }
        foreach(var template in slots) template.gameObject.SetActive(false);
        foreach(var link in corridors) link.gameObject.SetActive(false);
        if(!randomizeRooms) {
            plan.Clear();
            for(int i=0;i<slots.Length;i++) {
                var o=Position(slots[i].transform);
                AddRoom(i-1,new Vector2Int(o.x/PitchX,o.y/PitchY),slots[i].Selected);
            }
            bossRoom=plan.FindIndex(n=>n.type==BossId);
            AddEndpoints();
        } else {
            int min=Math.Max(12,minRooms);
            GeneratePlan(rng.Next(min,Math.Max(min,maxRooms)+1));
            AttachSecret();
        }
        generated=new GameObject("Забег").transform;
        generated.SetParent(dungeon,false);
        var offset=Ground(PitchX,0);
        if(!randomizeRooms) foreach(var link in corridors) {
            var copy=Instantiate(link,generated);
            copy.transform.position=link.transform.position+offset;
            copy.gameObject.SetActive(true);
        }
        activeRooms=new RoomSlot[plan.Count];
        for(int i=0;i<plan.Count;i++) {
            var n=plan[i];
            n.shape=rng.Next(1000000);
            bool endpoint=i==entryRoom || i==transitionRoom;
            int variant=endpoint?0:n.HasChest?3:n.type;
            var templates=slots.Where(t=>t.variants[variant]).ToArray();
            var source=endpoint || i==0?templates[0]:randomizeRooms?templates[rng.Next(templates.Length)]:slots[i];
            var slot=activeRooms[i]=Instantiate(source,generated);
            slot.name=(i+1)+" · "+rooms[n.type];
            slot.transform.position=!randomizeRooms && !endpoint?source.transform.position+offset:randomizeRooms?CellGround(n.cell):Ground(n.cell.x*PitchX,n.cell.y*PitchY);
            slot.Show(variant);
            slot.gameObject.SetActive(true);
            if(endpoint) foreach(var part in slot.GetComponentsInChildren<LevelPart>())
                if(part.IsProp || part.kind==LevelPart.Kind.Enemy) part.gameObject.SetActive(false);
            if(!randomizeRooms && !endpoint && i!=0 && i!=bossRoom) continue;
            bool HasSide(Vector2Int side)=>n.links.Any(j=>plan[j].cell==n.cell+side);
            slot.east.SetActive(!HasSide(Vector2Int.right));
            slot.west.SetActive(!HasSide(Vector2Int.left));
            slot.north.SetActive(!HasSide(Vector2Int.down));
            slot.south.SetActive(!HasSide(Vector2Int.up));
            if(randomizeRooms) continue;
            foreach(int j in n.links) {
                if(j>=i || !endpoint) continue;
                var mid=plan[j].cell+n.cell;
                bool horizontal=plan[j].cell.y==n.cell.y;
                var template=corridors.First(c=>{
                    var size=c.GetComponent<BoxCollider>().size;
                    return (size.x>size.z/root2)==horizontal;
                });
                var passage=Instantiate(template,generated);
                passage.transform.position=Ground(mid.x*PitchX/2+240,mid.y*PitchY/2+135);
                passage.gameObject.SetActive(true);
            }
        }
        if(randomizeRooms) DealHalls();
    }
}
