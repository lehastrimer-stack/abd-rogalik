using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    const int IndustrialId=12;
    FlatCatalog industrialCatalog;

    // The first pass of the deck guarantees every workshop and every enemy
    // family even on the shortest floor. The two paths meet at the oil tank.
    void PlanIndustrial() {
        int min=Math.Max(12,minRooms);
        GeneratePlan(rng.Next(min,Math.Max(min,maxRooms)+1));
        secretRoom=-1;
        if(randomizeRooms) AttachSecret();
        int shop=plan.FindIndex(n=>n.type==ShopId);
        flat=new TemplateLayout {
            rooms=new FlatTemplate[plan.Count],
            shortcuts=new[]{entryRoom,shop,plan.FindIndex(n=>n.type==TreasureId),bossRoom,transitionRoom}
        };
        industrialCatalog??=JsonUtility.FromJson<FlatCatalog>(Resources.Load<TextAsset>("Industrial/Plan").text);
        var catalog=industrialCatalog.templates;
        var deck=catalog.Where(t=>t.kind!="special").GroupBy(t=>t.kind)
            .Select(g=>g.OrderBy(_=>rng.Next()).ToArray()).ToArray();
        var workshops=new Queue<FlatTemplate>();
        int chestIndex=0;
        for(int i=0;i<plan.Count;i++) {
            var key=plan[i].type switch {
                EntryId=>"Gate", ShopId=>"Dispatch", BossId=>"Reservoir", TransitionId=>"Freight",
                TreasureId=>chestIndex++==0?"Spares":"Tools", SecretId=>"Cache", _=>null
            };
            if(key!=null) {
                flat.rooms[i]=catalog.Single(t=>t.key==key);
                continue;
            }
            if(workshops.Count==0)
                for(int j=0;j<deck[0].Length;j++)
                    foreach(var pack in deck.OrderBy(_=>rng.Next())) workshops.Enqueue(pack[j]);
            flat.rooms[i]=workshops.Dequeue();
        }
        ArrangeTemplateRooms(IndustrialId);
    }

    void PlaceIndustrialFoes() {
        var c=interiors[bossRoom].center;
        occupants[bossRoom].Add(new Body(c.x,c.y,OilBoss){oil=new OilFight()});
        for(int i=0;i<plan.Count;i++) {
            var template=flat.rooms[i];
            if(template.kind=="special") continue;
            int seed=plan[i].shape;
            var pair=template.kind switch {
                "Rack"=>(PlaneDrone,FpvDrone),
                "Pumps"=>(Valve,HexNut),
                "Foundry"=>(Shutter,Bolts),
                "Press"=>(Screw,HexNut),
                "Tanks"=>(Bolts,FpvDrone),
                _=>throw new InvalidOperationException("Unknown workshop: "+template.key)
            };
            var mid=Vector2Int.RoundToInt(interiors[i].center);
            int dx=(seed&1)==0?69:-69,dy=(seed&2)==0?34:-34;
            void Place(int type,int x,int y) {
                var e=new Body(0,0,type){t=1.02+occupants[i].Count*.48};
                var spot=RoomSpot(i,mid+new Vector2Int(x,y),(int)e.r+3,0);
                if(!spot.HasValue) throw new InvalidOperationException("No spawn in "+template.key);
                e.x=spot.Value.x;e.y=spot.Value.y;
                occupants[i].Add(e);
            }
            Place(pair.Item1,dx,dy);
            Place(pair.Item2,-dx,-dy);
            if(i!=0 && seed%4==0) Place((seed&4)==0?Screw:FpvDrone,dx,-dy);
        }
    }

    void LightIndustrial() {
        foreach(int i in visibleRooms) {
            if(!plan[i].visited) continue;
            var b=interiors[i];
            foreach(var lamp in flat.rooms[i].lights) {
                int x=b.x+lamp.x,y=b.y+lamp.y;
                if(lamp.radius==0) {
                    // Bursts of steam drift from the pipe joints.
                    for(int n=0;n<8;n++) {
                        float t=Mathf.Repeat(fireClock*.54f+n*.113f+x*.12f,1);
                        WorldPixel(x+t*13+3*Math.Sin(8*t+fireClock),y-t*25,1+(int)(t*6),
                            new Color(.74f,.85f,.88f,.32f*(1-t)));
                    }
                    continue;
                }
                float pulse=.9f+.1f*Mathf.Sin(fireClock*3+x);
                var color=lamp.day?new Color32(38,93,110,0):new Color32(146,60,15,0);
                Glow(x,y,lamp.radius,color,pulse*.68f);
                Glow(x,y,15,color,pulse*.69f);
                if(lamp.day && lamp.y<0) LightShaft(x,y,.16f,86,.32f,.38f);
            }
        }
        if(room!=transitionRoom) return;
        var p=exitDoor.center;
        Glow(p.x,p.y-10,46,devMint,NearExit?.72f:.29f);
        for(int k=0;k<3;k++) {
            Color ink=(int)(fireClock*4)%3==k?Color.white:devMint;
            for(int j=-4;j<=4;j++) WorldPixel(p.x-55+10*k-Math.Abs(j),p.y+j,2,ink);
        }
    }
}
