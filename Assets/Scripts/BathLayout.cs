using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Abdrogalik {
    readonly List<RectInt> bridges=new List<RectInt>(),pits=new List<RectInt>();
    RectInt[] interiors;
    Texture2D manakov,counter,cabinet,shopRug,stock;
    readonly Dictionary<RectInt,(int a,int b)> passages=new Dictionary<RectInt,(int,int)>();
    Texture2D lantern,chest,chestOpen,rug,chasm,table,cover,rolling;
    Vector2 jumpStart;
    bool Shaped(int i) => randomizeRooms && i>0 && plan[i].type<ShopId;

    void BuildEntry(Vector2Int o) {
        RectInt At(int x,int y,int w,int h) => new RectInt(o.x+x,o.y+y,w,h);
        var hall=At(100,64,280,146);
        interiors[entryRoom]=hall;
        decking.Add(hall);
        FillFloor(hall,true);
        walls.Add(At(100,60,280,4));
        walls.Add(At(100,210,280,8));
        walls.Add(At(93,64,7,146));
        walls.Add(At(380,64,7,47));
        walls.Add(At(380,159,7,51));
        doors[entryRoom][0]=At(380,111,10,48);
        AddProp(At(113,78,36,26),stove);
        AddProp(At(176,72,48,16),bench);
        AddProp(At(303,75,58,30),tub);
        AddProp(At(114,180,20,20),barrel);
        AddProp(At(143,181,48,16),bench);
        AddProp(At(266,166,42,16),table);
        AddProp(At(344,179,20,20),barrel);
        foreach(int x in new[]{161,279})
            furniture.Add(new Prop{area=At(x,32,18,32),art=lantern});
    }

    void ShapeRooms() {
        passages.Clear();bridges.Clear(); pits.Clear();hallFloor.Clear();
        interiors=new RectInt[plan.Count];
        int Style(int id) => plan[id].pattern;
        int Depth(int id,int bay) {
            int style=Style(id);
            if(style>=FirstNewHall) return HallDepths[(style-FirstNewHall)/PitPlans,bay];
            if(style==1 && bay!=0 || style==2 && bay!=2 || style==3 && bay==1)
                return 104;
            if(style==4 && bay==1) return 80;
            return 260;
        }
        for(int i=0;i<plan.Count;i++) {
            var o=origins[i];
            interiors[i]=new RectInt(o.x+25,o.y+25,431,221);
            if(i==entryRoom) {BuildEntry(o);continue;}
            if(randomizeRooms && i==bossRoom) {BuildCourt(i);continue;}
            if(randomizeRooms && i==transitionRoom) {BuildLiftHall(i);continue;}
            bool shop=plan[i].type==ShopId;
            if(shop || plan[i].HasChest) {
                var hall=new RectInt(o.x+80,o.y+42,320,188);
                interiors[i]=hall;
                decking.Add(hall);FillFloor(hall,true);
                int LinkAt(int dx,int dy) => plan[i].links.FindIndex(j=>plan[j].cell==plan[i].cell+new Vector2Int(dx,dy));
                void Border(int x,int y,int w,int h) => walls.Add(new RectInt(o.x+x,o.y+y,w,h));
                foreach(int side in new[]{-1,1}) {
                    int x=side<0?73:400,y=side<0?38:230,h=side<0?4:8;
                    int horizontal=LinkAt(side,0),vertical=LinkAt(0,side);
                    if(horizontal>=0) {
                        Border(x,42,7,69);Border(x,159,7,71);
                        doors[i][horizontal]=new RectInt(o.x+x,o.y+111,10,48);
                    } else Border(x,42,7,188);
                    if(vertical>=0) {
                        Border(80,y,134,h);Border(266,y,134,h);
                        doors[i][vertical]=new RectInt(o.x+214,o.y+y,52,10);
                    } else Border(80,y,320,h);
                    int cx=o.x+240+side*109;
                    if(shop) {
                        // Leave plain timber behind the two floating prices.
                        if(side<0) AddProp(new RectInt(o.x+82,o.y+64,47,18),cabinet);
                    } else AddProp(new RectInt(cx-18,o.y+70,36,26),stove);
                    AddProp(new RectInt(cx-26,o.y+181,52,17),bench);
                    furniture.Add(new Prop{area=new RectInt(cx-9,o.y+9,18,32),art=lantern});
                }
                if(shop) PlaceShop(o);
                else AddChest(i);
                continue;
            }

            if(!Shaped(i)) continue;
            var random=new System.Random(plan[i].shape);
            int style=Style(i);
            int[] cuts={10,random.Next(136,161),random.Next(320,345),470};
            int[] bottom={Depth(i,0),Depth(i,1),Depth(i,2)};
            int[] openings={-1,-1,-1,-1};
            // Fix the side bays before positioning a south door on either bay.
            foreach(int neighbor in plan[i].links) {
                int dx=plan[neighbor].cell.x-plan[i].cell.x;
                if(dx==0 || Shaped(neighbor)) continue;
                int side=dx<0?0:2;
                bottom[side]=Math.Max(bottom[side],168);
            }
            for(int k=0;k<plan[i].links.Count;k++) {
                int j=plan[i].links[k];
                var dir=plan[j].cell-plan[i].cell;
                int seed=plan[i].shape^plan[j].shape;
                if(dir.x!=0) {
                    int edge=dir.x<0?0:1;
                    int bay=edge*2;
                    int y=135;
                    if(Shaped(j)) {
                        int limit=Math.Min(bottom[bay],Depth(j,2-bay));
                        y=52+seed%(limit-82);
                    }
                    openings[edge]=y;
                    doors[i][k]=new RectInt(o.x+(edge==0?7:463),o.y+y-24,10,48);
                } else {
                    bool up=dir.y<0;
                    int x=Shaped(j)?new[]{68,211,269,412}[seed%4]:240;
                    openings[up?2:3]=x;
                    int bay=x<cuts[1]?0:x<cuts[2]?1:2;
                    doors[i][k]=new RectInt(o.x+x-26,o.y+(up?7:bottom[bay]-7),52,10);
                }
            }
            void Wall(int x,int y,int w,int h) {
                if(w>0 && h>0) walls.Add(new RectInt(o.x+x,o.y+y,w,h));
            }
            void Beam(int x,int end,int y,int height,int door) {
                if(door<x || door>=end) Wall(x,y,end-x,height);
                else {
                    Wall(x,y,door-26-x,height);
                    Wall(door+26,y,end-door-26,height);
                }
            }
            Beam(10,470,12,4,openings[2]);
            for(int j=0;j<3;j++) {
                var area=new RectInt(o.x+cuts[j],o.y+16,cuts[j+1]-cuts[j],bottom[j]-16);
                decking.Add(area);FillFloor(area,true);
                if(plan[i].type>0) hallFloor.Add(area,hallBoards[plan[i].type]);
                Beam(cuts[j],cuts[j+1],bottom[j],8,openings[3]);
                if(j>0) Wall(cuts[j]-(bottom[j]>bottom[j-1]?7:0),Math.Min(bottom[j],bottom[j-1]),7,Math.Abs(bottom[j]-bottom[j-1]));
            }
            for(int j=0;j<2;j++) {
                int x=j==0?3:470,y=openings[j],end=bottom[2*j];
                if(y<0) Wall(x,16,7,end-16);
                else {Wall(x,16,7,y-40);Wall(x,y+24,7,end-y-24);}
            }
            void Pit(int x,int y,int w,int h) => pits.Add(new RectInt(o.x+x,o.y+y,w,h));
            if(style>=FirstNewHall) CutHall(o,(style-FirstNewHall)%PitPlans,bottom);
            else if(style==0 || style==5 || style==6) {
                int w=style==0?96:style==5?168:132;
                int x=240-w/2,y=style==0?136:style==5?94:168;
                int start=style==0?92:54;
                Pit(x,start,w,y-start);
                Pit(x,y+26,w,226-y-26);
                bridges.Add(new RectInt(o.x+x,o.y+y,w,26));
            } else if(style==7) {
                Pit(64,91,224,86);Pit(314,91,102,86);
                bridges.Add(new RectInt(o.x+288,o.y+91,26,86));
            } else {
                int leg=style==2?396:80;
                Pit(leg-22,112,44,74);
                if(style>=3) Pit(375,148,48,42);
            }
            // Leave room for a walking character on every side of each obstacle.
            bool Fits(RectInt a) {
                if(a.x<o.x+34 || a.xMax>o.x+446 || a.y<o.y+40 || a.yMax>o.y+236) return false;
                var pad=new RectInt(a.x-23,a.y-23,a.width+46,a.height+46);
                foreach(var gap in pits) if(pad.Overlaps(gap)) return false;
                foreach(var gate in doors[i]) if(pad.Overlaps(gate)) return false;
                if(pad.Contains(new Vector2Int(o.x+240,o.y+40))) return false;
                for(int x=pad.x;x<pad.xMax;x+=3)
                    for(int y=pad.y;y<pad.yMax;y+=3)
                        if(!floor[x,y]) return false;
                return true;
            }
            if(i==1) {
                AddProp(new RectInt(o.x+random.Next(65,118),o.y+random.Next(48,80),42,16),table);
                AddProp(new RectInt(o.x+random.Next(66,128),o.y+random.Next(171,201),20,20),barrel);
            }
            var theme=plan[i].type switch {
                1=>new[]{stove,stove,barrel,cover,bench,stove,table},
                2=>new[]{tub,bench,barrel,tub,cover,bench},
                3=>new[]{table,bench,cover,table,barrel,bench},
                4=>new[]{tub,tub,cover,bench,barrel,tub},
                _=>new[]{bench,barrel,table,cover,bench,stove}
            };
            int count=random.Next(5,9);
            for(int n=0;n<count;n++) {
                var art=n<2?theme[n]:theme[random.Next(2,theme.Length)];
                int w=art==barrel?20:art==stove?32:art==tub?58:art==bench?48:42;
                int h=art==tub?30:art==stove?26:art==barrel?20:16;
                for(int attempt=0;attempt<80;attempt++) {
                    var area=new RectInt(o.x+random.Next(34,447-w),o.y+random.Next(40,237-h),w,h);
                    if(!Fits(area)) continue;
                    AddProp(area,art);break;
                }
            }
            int[] types={Blue,Hooch,Green,Bacon,Lemon,Black};
            int first=random.Next(6);
            for(int n=0;n<occupants[i].Count;n++) {
                int x,y,tries=0;
                bool Free(int px,int py) {
                    if(OverPit(px,py,10)) return false;
                    for(int dx=-10;dx<=10;dx+=10) for(int dy=-10;dy<=10;dy+=10)
                        if(!floor[px+dx,py+dy]) return false;
                    for(int z=0;z<n;z++) if(Math.Abs(occupants[i][z].x-px)<40 && Math.Abs(occupants[i][z].y-py)<40) return false;
                    return true;
                }
                do {
                    x=o.x+random.Next(42,438);y=o.y+random.Next(44,232);
                    if(++tries>500) throw new InvalidOperationException("No enemy spawn");
                } while(!Free(x,y));
                occupants[i][n]=new Body(x,y,types[(first+n)%6]){t=1.1+n*.28};
            }
        }

        BuildCorners();
        doorFrames=Array.ConvertAll(doors,row=>Array.ConvertAll(row,gate=>DoorFrame(gate)));
        exitFrame=DoorFrame(exitDoor,exitDoor.width<exitDoor.height?9:7);
        // Keep decoration independent of enemy placement and combat randomness.
        var decor=new System.Random(plan[0].shape);
        void Decorate(RectInt wall) {
            if(wall.height!=4 || wall.width<76 || decor.Next(100)>=40) return;
            var area=new RectInt(wall.x+decor.Next(20,wall.width-37),wall.yMax-32,18,32);
            furniture.Add(new Prop{area=area,art=lantern});
            if(passages.TryGetValue(wall,out var link)) passages[area]=link;
        }
        foreach(var wall in walls) {
            if(furniture.Exists(p=>p.art==lantern && p.area.Overlaps(wall))) continue;
            Decorate(wall);
        }
        for(int i=0;i<plan.Count;i++) for(int k=0;k<doors[i].Length;k++) {
            int j=plan[i].links[k];
            if(i>j) continue;
            int reverse=plan[j].links.IndexOf(i);
            var p=doors[i][k];var q=doors[j][reverse];
            bool horizontal=p.width<p.height;
            bool swap=horizontal?p.x>q.x:p.y>q.y;
            if(swap) (p,q)=(q,p);
            var bridge=horizontal?new RectInt(p.xMax,p.y,q.x-p.xMax,p.height)
                :new RectInt(p.x,p.yMax,p.width,q.y-p.yMax);
            bridges.Add(bridge);
            passages[bridge]=(i,j);
            FillFloor(bridge,true);FillFloor(p,true);FillFloor(q,true);
            void Border(RectInt wall) {
                walls.Add(wall);
                passages[wall]=(i,j);
                if(i!=entryRoom && j!=entryRoom) Decorate(wall);
            }
            if(horizontal) {
                // In the smaller rooms the trigger extends past the post.
                var frame=swap?doorFrames[j][reverse]:doorFrames[i][k];
                int start=Math.Min(p.xMax,frame.xMax);
                Border(new RectInt(start,p.y-4,q.x-start,4));
                Border(new RectInt(start,p.yMax,q.x-start,8));
            } else {
                Border(new RectInt(p.x-7,p.yMax,7,bridge.height));
                Border(new RectInt(p.xMax,p.yMax,7,bridge.height));
            }
        }
    }

    sealed class Prop {
        public int layoutIndex;
        public RectInt area;
        public Texture2D art,variant;
        public int wear;
        public double vx,vy,travel;
    }
    Texture2D[] benchArt,tubArt;
    Texture2D tileStove,copperLamp;
    void VaryDecor() {
        if(benchArt==null) {
            Texture2D Art(string name)=>Resources.Load<Texture2D>("Bath"+name);
            benchArt=new[]{bench,Art("Firewood"),Art("Linen"),Art("Herbs")};
            tubArt=new[]{tub,Art("Buckets"),Art("Birch")};
            tileStove=Art("TileStove");
            copperLamp=Art("CopperLamp");
        }
        // Pick skins after placement. Keep collisions, interactions and the run RNG intact.
        var skins=new System.Random(plan[entryRoom].shape);
        foreach(var p in furniture) {
            bool entry=InRoom(p.area,entryRoom);
            if(p.art==bench) p.variant=entry?benchArt[p.area.y<origins[entryRoom].y+135?2:1]:benchArt[skins.Next(benchArt.Length)];
            else if(p.art==tub) p.variant=entry?tubArt[2]:tubArt[skins.Next(tubArt.Length)];
            else if(p.art==stove && !entry && skins.Next(2)==0) p.variant=tileStove;
            else if(p.art==lantern && (entry || skins.Next(2)==0)) p.variant=copperLamp;
        }
    }
    void AddProp(RectInt area,Texture2D art,Texture2D variant=null) {
        furniture.Add(new Prop{area=area,art=art,variant=variant});
        FillFloor(area,false);
    }
    bool OverPit(double x,double y,double r) {
        foreach(var pit in pits)
            if(x+r>=pit.x && x-r<pit.xMax && y+r>=pit.y && y-r<pit.yMax) return true;
        return false;
    }
    void FinishJump() {
        if(!OverPit(hero.x,hero.y,hero.r)) return;
        Sound(Fx.Fall,.54f,null,.75f);
        hero.x=jumpStart.x;hero.y=jumpStart.y;
        Hurt();
    }
    bool UseFurniture() {
        Prop nearest=null;
        double best=19;
        foreach(var p in furniture) {
            if(p.art!=barrel && p.art!=rolling && p.art!=table) continue;
            var a=p.area;
            double dx=hero.x-Math.Clamp(hero.x,a.x,a.xMax),dy=hero.y-Math.Clamp(hero.y,a.y,a.yMax);
            double distance=Math.Sqrt(dx*dx+dy*dy);
            if(distance<best) {nearest=p;best=distance;}
        }
        if(nearest==null) return false;
        if(roll==0 && !actionArt) PlayAction(artemInteract,.28,nearest.area.center.x<hero.x);
        if(nearest.art==table) {
            Sound(Fx.Table,.52f);
            Sound(Fx.Clink,.31f);
            nearest.art=cover;
        }
        else {
            Sound(Fx.Barrel,.53f);
            nearest.art=rolling;
            var c=nearest.area.center;
            double a=Math.Atan2(c.y-hero.y,c.x-hero.x);
            nearest.vx=Math.Cos(a)*155;nearest.vy=Math.Sin(a)*155;
            nearest.travel=0;
        }
        return true;
    }
    void TickFurniture(double dt) {
        bool moved=false;
        foreach(var p in furniture) {
            if(p.vx==0 && p.vy==0) continue;
            var prev=p.area;
            FillFloor(prev,true);
            double t=p.travel;
            p.travel+=dt;
            int dx=(int)Math.Round(p.travel*p.vx)-(int)Math.Round(t*p.vx);
            int dy=(int)Math.Round(p.travel*p.vy)-(int)Math.Round(t*p.vy);
            var next=new RectInt(prev.x+dx,prev.y+dy,prev.width,prev.height);
            bool stop=p.travel>1.2 || OverPit(next.center.x,next.center.y,next.width/2);
            var pad=plan[room].pad;
            if(next.Overlaps(new RectInt(pad.x-20,pad.y-17,40,34))) stop=true;
            for(int x=next.x;!stop && x<next.xMax;x++)
                for(int y=next.y;y<next.yMax;y++)
                    if(Blocked(x,y,0)) {stop=true;break;}
            bool Touches(Body e) => e.x+e.r>=next.x && e.x-e.r<next.xMax && e.y+e.r>=next.y && e.y-e.r<next.yMax;
            if(Touches(hero) || !interiors[room].Contains(new Vector2Int((int)next.center.x,(int)next.center.y))) stop=true;
            foreach(var gate in doors[room]) {
                var c=gate.center;
                if(Math.Abs(c.x-next.center.x)<40 && Math.Abs(c.y-next.center.y)<40) stop=true;
            }
            foreach(var e in foes) if(Touches(e)) {
                Strike(e,24,Math.Atan2(p.vy,p.vx),8,.4);stop=true;break;
            }
            if(stop) {
                p.vx=p.vy=0;
                SoundAt(Fx.Bump,.47f,prev.center.x,prev.center.y,.75f);
            } else {
                if((int)(p.travel*3)!=(int)(t*3))
                    SoundAt(Fx.Rattle,.16f,next.center.x,next.center.y,.83f);
                p.area=next; moved=true;
            }
            FillFloor(p.area,false);
            InvalidatePaths();
        }
        if(moved) furniture.Sort((a,b)=>a.area.yMax.CompareTo(b.area.yMax));
    }
}
