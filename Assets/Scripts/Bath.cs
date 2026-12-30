using System;
using UnityEngine;
using System.Collections.Generic;

public partial class Abdrogalik {
    readonly List<RectInt> decking=new List<RectInt>(), walls=new List<RectInt>();
    Texture2D boards,logs,beam,post,cornerAtlas,bench,barrel,tub,stove;
    readonly List<Prop> furniture=new List<Prop>();
    readonly List<Body> actors=new List<Body>();
    readonly List<(RectInt area,Rect uv,bool extend)> corners=new List<(RectInt,Rect,bool)>();

    Texture2D doorOpen,doorLocked,sideOpen,sideLocked,passageEast,passageSouth;
    Texture2D doorLeaves,sideLeaves,waystone;
    float[][] gateOpening;
    Texture2D exitEast,exitNorth,exitSouth;
    bool DoorsLocked(int index) => index==room && (foes.Count>0 || plan[index].waveTimer>0);

    void StepDoors(float dt) {
        for(int i=0;i<doors.Length;i++) for(int k=0;k<doors[i].Length;k++) {
            int other=plan[i].links[k];
            if(plan[i].hidden || plan[other].hidden || !plan[i].visited && !plan[other].visited) continue;
            var c=doors[i][k].center;
            bool near=Math.Abs(hero.x-c.x)<55 && Math.Abs(hero.y-c.y)<55;
            bool cleared=plan[i].visited && (i!=entryRoom || plan[other].visited);
            bool open=!DoorsLocked(i) && (near || !UsesTemplates && cleared);
            if(near && dt<1 && !Teleporting) {
                if(open && gateOpening[i][k]==0) SoundAt(Fx.Door,.42f,c.x,c.y);
                if(!open && gateOpening[i][k]==1) SoundAt(Fx.Shut,.35f,c.x,c.y);
            }
            gateOpening[i][k]=Mathf.MoveTowards(gateOpening[i][k],open?1:0,dt/(open ? .2f : .16f));
        }
    }

    RectInt[][] doorFrames;
    RectInt exitFrame;

    // The trigger straddles the threshold. Match the art to the adjoining wall instead.
    RectInt DoorFrame(RectInt gate,int trim=5) {
        bool side=gate.width<gate.height;
        foreach(var wall in walls) {
            if(side) {
                if(wall.x>=gate.xMax || wall.xMax<=gate.x ||
                   (wall.yMax!=gate.y && wall.y!=gate.yMax)) continue;
                return new RectInt(wall.x,gate.y-trim,wall.width,gate.height+2*trim);
            }
            if(wall.y>=gate.yMax || wall.yMax<=gate.y ||
               (wall.xMax!=gate.x && wall.x!=gate.xMax)) continue;
            int height=wall.height==4?32:wall.height;
            return new RectInt(gate.x-trim,wall.yMax-height,gate.width+2*trim,height);
        }
        return gate;
    }

    // Slide two halves behind the posts. Crop the UVs so the planks stay rigid.
    void DrawLeaves(bool side,RectInt frame,float opening) {
        var art=side?sideLeaves:doorLeaves;
        int half=(side?art.height:art.width)/2;
        int length=half-Mathf.RoundToInt(half*Mathf.SmoothStep(0,1,opening));
        if(length==0) return;
        float s=scale;
        int x=frame.x-CameraX+(side?1:8),y=frame.y-CameraY+34+(side?10:0);
        int thickness=side?frame.width-2:frame.height*3/4;
        float part=length/(float)(half*2);
        for(int n=0;n<2;n++) {
            int shift=n*(half*2-length);
            Rect dst=side?new Rect(x*s,(y+shift)*s,thickness*s,length*s)
                         :new Rect((x+shift)*s,y*s,length*s,thickness*s);
            Rect uv=side?new Rect(0,n==0 ? .5f : .5f-part,1,part)
                        :new Rect(n==0 ? .5f-part : .5f,0,part,1);
            Graphics.DrawTexture(dst,art,uv,0,0,0,0);
        }
    }

    void BuildCorners() {
        corners.Clear();
        foreach(var side in walls) {
            if(side.width>=side.height) continue;
            int x=side.x+side.width/2;
            foreach(var end in walls) {
                if(end.width<=end.height || Math.Min(Math.Abs(x-end.x),Math.Abs(x-end.xMax))>8) continue;
                bool top=Math.Abs(side.y-end.yMax)<=4;
                if(!top && Math.Abs(side.yMax-end.y)>4) continue;
                bool raised=end.height==4;
                int y=raised?end.yMax-32:end.y;
                var area=new RectInt(side.x,y,side.width,8);
                var uv=new Rect(x<end.center.x?0:.5f,top ? .5f : 0,.5f,.5f);
                corners.Add((area,uv,top && raised));
            }
        }
    }
    bool InRoom(RectInt a,int i) {
        var bounds=RoomBounds(i);
        return a.center.x>=bounds.x && a.center.x<bounds.xMax &&
               a.center.y>=bounds.y-32 && a.center.y<bounds.yMax;
    }
    readonly List<int> visibleRooms=new List<int>();
    Texture2D healthHearts;

    // The three 24px cells are full, bruised and empty, in that order.
    int HeartFrame(int slot) => hero.hp>=slot+1?0:hero.hp>slot?1:2;

    static Rect HeartArea(int i,float s) {
        const int columns=14;
        return new Rect((6+i%columns*26)*s,(5+i/columns*26)*s,24*s,24*s);
    }

    void DrawHearts(float s) {
        for(int i=0;i<hero.max;i++)
            PixelCanvas.DrawTextureWithTexCoords(HeartArea(i,s),healthHearts,new Rect(HeartFrame(i)/3f,0,1f/3,1));
    }

    void DrawBath(Rect screen) {
        if(!boards) {
            boards=Resources.Load<Texture2D>("BathFloor");
            logs=Resources.Load<Texture2D>("BathLogs");
            beam=Resources.Load<Texture2D>("BathBeam");
            post=Resources.Load<Texture2D>("BathPost");
            doorOpen=Resources.Load<Texture2D>("BathDoorOpen");
            doorLocked=Resources.Load<Texture2D>("BathDoorLocked");
            sideOpen=Resources.Load<Texture2D>("BathSideOpen");
            sideLocked=Resources.Load<Texture2D>("BathSideLocked");
            passageEast=Resources.Load<Texture2D>("BathPassageEast");
            passageSouth=Resources.Load<Texture2D>("BathPassageSouth");
            exitEast=Resources.Load<Texture2D>("BathExit");
            exitNorth=Resources.Load<Texture2D>("BathExitNorth");
            exitSouth=Resources.Load<Texture2D>("BathExitSouth");
        }
        // The scene has no camera to clear the back buffer.
        GL.Clear(true,true,Color.black);
        ResizeWorld(screen.width,screen.height);
        visibleRooms.Clear();
        var view=new RectInt(CameraX,CameraY-34,ViewWidth,ViewHeight);
        for(int i=0;i<plan.Count;i++) {
            var o=RoomBounds(i);
            if(!plan[i].hidden && view.Overlaps(new RectInt(o.x-16,o.y-56,o.width+32,o.height+72)) &&
               (plan[i].visited || plan[i].links.Exists(j=>plan[j].visited)))
                visibleRooms.Add(i);
        }
        bool Inside(RectInt a,bool exploredOnly=false) {
            if(passages.TryGetValue(a,out var link)) return !plan[link.a].hidden && !plan[link.b].hidden && (plan[link.a].visited || plan[link.b].visited);
            foreach(int i in visibleRooms) if((!exploredOnly || plan[i].visited) && InRoom(a,i)) return true;
            return false;
        }
        float s=scale;
        PixelCanvas.BeginGroup(new Rect((screen.width-ViewWidth*s)*.5f,(screen.height-ViewHeight*s)*.5f,ViewWidth*s,ViewHeight*s));
        PixelCanvas.Fill(new Rect(0,0,ViewWidth*s,ViewHeight*s),new Color(.055f,.065f,.07f));
        void Tile(Texture2D tile,RectInt area,bool flooring=false) {
            int left=area.x-CameraX, top=area.y-CameraY+34;
            if(left>=ViewWidth || top>=ViewHeight || left+area.width<=0 || top+area.height<=0) return;
            float u=tile==post || tile==passageSouth?0:(float)area.x/tile.width;
            float v=flooring || tile==boards || tile==post?-(float)area.yMax/tile.height:0;
            PixelCanvas.DrawTextureWithTexCoords(new Rect(left*s,top*s,area.width*s,area.height*s),tile,
                new Rect(u,v,tile==post?1:(float)area.width/tile.width,tile==beam?1:(float)area.height/tile.height));
        }
        if(UsesTemplates) DrawTemplateFloor(s);
        else DrawBathRooms();
        void DrawBathRooms() {
            foreach(var area in decking) if(Inside(area))
                Tile(hallFloor.TryGetValue(area,out var skin)?skin:boards,area,true);
            foreach(var bridge in bridges)
                if(Inside(bridge)) Tile(bridge.width>bridge.height?passageEast:passageSouth,bridge);
            foreach(var pit in pits) if(Inside(pit)) DrawDrop(pit,s);
            foreach(int i in visibleRooms)
                if(!plan[i].visited) continue;
                else if(plan[i].type==ShopId) Sprite(shopRug,origins[i].x+162,origins[i].y+211,156,108);
                else if(plan[i].HasChest) Sprite(rug,origins[i].x+181,origins[i].y+202,118,144);
                else if(plan[i].type==BossId) DrawStage(i);
                else if(randomizeRooms && i==transitionRoom)
                    Sprite(liftRunner,origins[i].x+66,origins[i].y+167,312,64);
            foreach(var wall in walls) {
                if(!Inside(wall)) continue;
                if(wall.width<wall.height) {
                    Tile(post,wall);
                    continue;
                }
                // Only raise the back wall. A tall front wall would hide the player.
                if(wall.height==4) {
                    Tile(logs,new RectInt(wall.x,wall.yMax-24,wall.width,24));
                    Tile(beam,new RectInt(wall.x,wall.yMax-32,wall.width,8));
                } else Tile(beam,wall);
            }
            foreach(var c in corners) {
                var a=c.area;
                if(!Inside(a)) continue;
                if(c.extend)
                    Tile(post,new RectInt(a.x,a.yMax,a.width,24));
                int left=a.x-CameraX,top=a.y-CameraY+34;
                if(left<ViewWidth && top<ViewHeight && left+a.width>0 && top+a.height>0)
                    PixelCanvas.DrawTextureWithTexCoords(new Rect(left*s,top*s,a.width*s,a.height*s),cornerAtlas,c.uv);
            }
            for(int i=0;i<doors.Length;i++) {
                if(plan[i].hidden) continue;
                bool locked=DoorsLocked(i);
                for(int k=0;k<doors[i].Length;k++) {
                    if(!plan[i].visited && !plan[plan[i].links[k]].visited) continue;
                    var frame=doorFrames[i][k];
                    if(!view.Overlaps(frame)) continue;
                    bool side=frame.width<frame.height;
                    if(plan[plan[i].links[k]].hidden) {
                        if(frame.height==32) {
                            Tile(logs,new RectInt(frame.x,frame.y+8,frame.width,24));
                            Tile(beam,new RectInt(frame.x,frame.y,frame.width,8));
                        } else Tile(side?post:beam,frame);
                        SecretSeam(frame,s);
                        continue;
                    }
                    float opening=gateOpening[i][k];
                    bool bolted=locked && opening<=0;
                    var art=side?(bolted?sideLocked:sideOpen):(bolted?doorLocked:doorOpen);
                    Tile(boards,doors[i][k]);
                    Sprite(art,frame.x,frame.yMax,frame.width,frame.height);
                    if(!bolted && opening<1) DrawLeaves(side,frame,opening);
                }
            }
            var exit=exitDoor.center;
            if(!randomizeRooms && plan[transitionRoom].visited) {
                var f=exitFrame;
                if(exitDoor.width<exitDoor.height) {
                    // Crop the outer trim to keep the arrow legible on a narrow post.
                    PixelCanvas.DrawTextureWithTexCoords(new Rect((f.x-CameraX)*s,(f.y-CameraY+34)*s,f.width*s,f.height*s),
                        exitEast,new Rect(.25f,0,.5f,1));
                } else {
                    bool north=exit.y<origins[transitionRoom].y+135;
                    Sprite(north?exitNorth:exitSouth,f.x,f.yMax,f.width,f.height);
                }
            }
        }
        void Sprite(Texture2D art,int left,int bottom,int width,int height) {
            int u=left-CameraX,v=bottom-height-CameraY+34;
            if(u<ViewWidth && v<ViewHeight && u+width>0 && v+height>0)
                PixelCanvas.DrawTexture(new Rect(u*s,v*s,width*s,height*s),art);
        }
        void DrawHero() {
            float feetX=(float)Math.Round(hero.x-CameraX)*s;
            float feetY=(float)Math.Round(hero.y-CameraY+34)*s;
            float shadow=Mathf.Round(8-4*fallRemaining/FallDuration)*2*s;
            Graphics.DrawTexture(new Rect(feetX-shadow/2,feetY-2*s,shadow,4*s),artem,
                new Rect((9*44+13)/1408f,4/1000f,17/1408f,4/1000f),0,0,0,0);
            float lift=roll>0?(float)Math.Round(11*Math.Sin(Math.PI*roll/RollDuration)):FallHeight;
            bool behind=ShowGun && Math.Sin(SightAngle)<-.25;
            if(behind) DrawHeldGun(feetX,feetY,s);
            DrawActor(feetX,feetY-lift*s,s);
            if(ShowGun && !behind) DrawHeldGun(feetX,feetY,s);
        }
        Array.Clear(radiance,0,radiance.Length);
        if(InIndustrial) LightIndustrial();
        else if(InApartment) LightApartment();
        foreach(int i in visibleRooms)
            if(plan[i].visited && plan[i].type==BossId) DrawAmps(i);
            else if(!UsesTemplates && randomizeRooms && i==transitionRoom && plan[i].visited) DrawLift(i);
        DrawDebris(false);
        foreach(int i in visibleRooms) {
            if(plan[i].visited && !InApartment && (!InIndustrial || Cleared(i))) DrawWaystone(i,s);
        }
        DrawSnackFloor();
        DrawApartmentHazards();
        DrawIndustrialHazards();
        DrawWaveMarkers(s);
        DrawFields();
        DrawCasts();
        DrawSteam();
        DrawStrikes(false);
        actors.Clear();
        if(fallRemaining<=0 && !HeroInTransit) actors.Add(hero);
        actors.AddRange(foes);
        // Keep the hero visible when crossing the tall boss or rolling through its pool.
        static double Depth(Body actor)=>actor.type==OilBoss?actor.y-100:actor.y;
        actors.Sort((a,b)=>Depth(a).CompareTo(Depth(b)));
        foreach(var prop in furniture) {
            var area=prop.area;
            var art=prop.art;
            if(!Inside(area,true)) continue;
            if(art==lantern || art==stove) FireLight(area,art==lantern);
            int rise=art==manakov || art==cabinet || art==counter?art.height-area.height:art==lantern?0:art==chest || art==chestOpen?16:art==bench?9:art==tub?13:art==stove?18:art==rolling?0:art==cover?16:10;
            if(art==rolling) Frame(rolling,area.center.x,area.yMax,(int)(prop.travel*18)%4,0,24,24,24);
            else Sprite(prop.variant?prop.variant:art,area.x,area.yMax,area.width,area.height+rise);
            if(art==counter) DrawStands(s);
        }
        if(InApartment) DrawPirate(s);
        DrawGroundLoot(s);
        foreach(var actor in actors) {
            if(actor==hero) DrawHero();
            else {
                DrawFoe(actor);
                DrawStatus(actor);
                if(actor.flash>0) Glow(actor.x,actor.y-(actor.type==Speaker?28:10),actor.type==Speaker?39:19,
                    new Color32(250,220,171,255),(float)(actor.flash*10));
            }
        }
        if(UsesTemplates) DrawTemplateForeground(s);
        DrawFloorCoins(s);
        if(poisonLeft>0) Frame(FlatFoeArt,hero.x,hero.y-35,7,FlatEffectRow,64,64,32);
        DrawShortCircuit();
        DrawGunfire();
        DrawShots();
        DrawDebris(true);
        DrawStrikes(true);
        DrawRoomFog(s);
        if(fallRemaining>0) DrawHero();
        if(Teleporting) { PixelCanvas.EndGroup();return; }
        DrawLootOverlay(s);
        if(mode==Mode.Play && plan[room].type==ShopId) DrawPrice(s);
        PixelCanvas.EndGroup();
        PixelCanvas.BeginGroup(new Rect(offset.x-HudX*s,offset.y-HudY*s,HudWidth*s,HudHeight*s));
        if((mode==Mode.Play && !keys.Contains(KeyCode.Tab)) || mode==Mode.Dead || mode==Mode.Win)
            DrawHearts(s);
        if(InIndustrial && mode==Mode.Win) {
            DevFill(new Rect((HudWidth/2-85)*s,32*s,170*s,23*s),devInk);
            PixelText(new Rect((HudWidth/2-85)*s,32*s,170*s,23*s),"ПРОМЗОНА ЗАЧИЩЕНА",10*s,devGold);
        }
        if(mode==Mode.Play && fallRemaining<=0) {
            DrawMinimap(s);
            if(!keys.Contains(KeyCode.Tab)) {
                DrawWeaponHud(s);
                DrawSpeakerHud(s);
                if(InApartment) DrawNeighborHud(s);
                DrawOilHud(s);
                DrawReticle(s);
            }
        }
        PixelCanvas.EndGroup();
        if(mode==Mode.Build || mode==Mode.Shop || mode==Mode.Level || mode==Mode.Trade) {
            DevFill(screen,new Color32(9,12,12,208));
            PixelCanvas.BeginGroup(new Rect(offset.x,offset.y,480*s,338*s));
            if(mode==Mode.Trade) DrawTrade(s);
            else if(mode==Mode.Build) DrawBuild(s); else DrawCards(s);
            PixelCanvas.EndGroup();
        }
    }
    Vector2Int[] origins;
    RectInt[][] doors;
    RectInt exitDoor;
    bool NearExit => room==transitionRoom && occupants[bossRoom].Count==0 &&
        Math.Abs(hero.x-exitDoor.center.x)<36 && Math.Abs(hero.y-exitDoor.center.y)<24;
    bool[,] floor;
    Body merchant;
    int visitedCount;
    const int ChestOffset=38;
    static Vector2Int Position(Transform t,Vector3 origin=default) {
        var p=t.position-origin;
        return new Vector2Int(Mathf.RoundToInt(p.x),Mathf.RoundToInt(-p.z/root2));
    }
    static RectInt Footprint(LevelPart part,Vector3 origin=default) {
        var box=part.GetComponent<BoxCollider>().bounds;
        var min=box.min-origin;
        var max=box.max-origin;
        int x=Mathf.RoundToInt(min.x),y=Mathf.RoundToInt(-max.z/root2);
        return new RectInt(x,y,Mathf.RoundToInt(max.x)-x,Mathf.RoundToInt(-min.z/root2)-y);
    }
    double camX,camY,pointerX=double.NaN,pointerY;
    int CameraX {get{return (int)Math.Round(camX)-ExtraX+kickX;}}
    int CameraY {get{return (int)Math.Round(camY)-ExtraY+kickY;}}
    void AimWorld() {
        if(double.IsNaN(pointerX)) return;
        mouse.x=pointerX+CameraX+ExtraX-kickX;
        mouse.y=pointerY-34+CameraY+ExtraY-kickY;
    }
    void TrackRoom(double dt,bool snapCamera=false) {
        revealTime+=(float)dt;
        for(int i=0;i<origins.Length;i++) {
            var o=origins[i];
            if(!interiors[i].Contains(new Vector2Int((int)hero.x,(int)hero.y))) continue;
            if(Shaped(i) && !decking.Exists(rect=>rect.Contains(new Vector2Int((int)hero.x,(int)hero.y+15)))) continue;
            if(room!=i) {
                // A teleport or a nearby doorway can beat the last flying coins.
                if(!DoorsLocked(room)) {
                    coins+=plan[room].drops.Count;
                    plan[room].drops.Clear();
                }
                ClearProjectiles();
                if(!plan[i].visited) {
                    if(occupants[i].Count>0) {
                        Array.Fill(gateOpening[i],1f);
                        Sound(Fx.Latch,.67f);
                    }
                    revealOrigin=new Vector2((float)hero.x,(float)hero.y);
                    revealTime=0;
                    MapRoom(i);
                    visitedCount++;
                    if(Has(Armor) && occupants[i].Count>0) shield=Math.Max(shield,1);
                }
                plan[i].visited=true;
                room=i; foes=occupants[i]; center.x=o.x+240; center.y=o.y+135;
                if(UsesTemplates) {
                    ClearApartmentThreshold(i);
                    if(InApartment && i==bossRoom) RingDoorbell();
                    else doorbell.Stop();
                    if(InIndustrial && i==bossRoom && DoorsLocked(i)) Sound(Fx.SubBass,.59f,null,.67f);
                }
                RememberFoes();
                InvalidatePaths();
            }
            break;
        }
        ChargeWaystones((float)dt);
        double blend=snapCamera?1:1-Math.Exp(-dt*10);
        // Use screen coordinates so the camera never chases its own offset.
        var lead=Vector2.zero;
        if(!snapCamera && !double.IsNaN(pointerX) && !Teleporting) {
            var delta=new Vector2((float)pointerX-240,(float)pointerY-169);
            lead=Vector2.ClampMagnitude(delta*.09f,18);
        }
        double left=room==entryRoom?origins[room].x:-14;
        double targetX=Math.Max(left,Math.Min(mapWidth-466,hero.x-240));
        targetX+=lead.x;
        double targetY=(room==entryRoom?origins[room].y:Math.Max(-14,Math.Min(mapHeight-256,hero.y-135)))+lead.y;
        if(!UsesTemplates && randomizeRooms && (room==transitionRoom || plan[room].type==ShopId)) {
            // Keep both shelves or the entire lift in frame. Release the camera
            // progressively as the player walks back into a corridor.
            double InHall(double offset,double radius)=>offset-Math.Clamp(offset,-radius,radius);
            targetX=origins[room].x+InHall(hero.x-center.x,139)+lead.x*.33;
            targetY=origins[room].y+InHall(hero.y-center.y,89)+lead.y*.33;
        }
        if(UsesTemplates && (room==flat.balcony || plan[room].type==ShopId || InIndustrial && room==bossRoom && DoorsLocked(room))) {
            targetX=origins[room].x;
            targetY=origins[room].y-21;
        } else if(UsesTemplates) {
            targetX=hero.x-240+lead.x*.5;
            targetY=hero.y-157+lead.y*.5;
        } else if(InArena && DoorsLocked(room)) AimStage(ref targetX,ref targetY);
        else if(room==bossRoom && DoorsLocked(room)) {
            // Both horizontal walls stay in frame, even when the dogs run behind the player.
            targetX=origins[room].x;
            targetY=origins[room].y;
        }
        camX+=(targetX-camX)*blend;
        camY+=(targetY-camY)*blend;
        AimWorld();
    }
    bool Blocked(double x,double y,double r,bool airborne=false,bool projectile=false) {
        if(!airborne && OverPit(x,y,r)) return true;
        int l=(int)(x-r),u=(int)(y-r),b=(int)(y+r),v=(int)(x+r);
        if(l<0 || u<0 || v>=mapWidth || b>=mapHeight) return true;
        bool Solid(int px,int py) {
            if(floor[px,py]) return false;
            if(projectile) foreach(var p in furniture)
                if(p.art==table && p.area.Contains(new Vector2Int(px,py))) return false;
            return true;
        }
        if(Solid(l,u) || Solid(l,b) || Solid(v,u) || Solid(v,b)) return true;
        // A 34px enemy can straddle a 16px bench with all four corners free.
        // Sample the interior too for bodies and teleport landing footprints.
        if(r>=8 && !projectile) {
            for(int px=l;px<=v;px+=12) {
                for(int py=u;py<=b;py+=12) if(!floor[px,py]) return true;
                if(!floor[px,b]) return true;
            }
            for(int py=u;py<=b;py+=12) if(!floor[v,py]) return true;
        }
        if(DoorsLocked(room)) foreach(var gate in doors[room])
            if(v>=gate.xMin && l<gate.xMax && b>=gate.yMin && u<gate.yMax) return true;
        return false;
    }
    void FillFloor(RectInt area,bool value) {
        for(int x=Math.Max(0,area.xMin);x<Math.Min(mapWidth,area.xMax);x++)
            for(int y=Math.Max(0,area.yMin);y<Math.Min(mapHeight,area.yMax);y++) floor[x,y]=value;
    }
    void LoadDungeonArt() {
        if(cornerAtlas) return;
        manakov=Resources.Load<Texture2D>("BathManakovCards");
        counter=Resources.Load<Texture2D>("BathCounter");
        cabinet=Resources.Load<Texture2D>("BathCabinet");
        stock=Resources.Load<Texture2D>("ShopIcons");
        healthHearts=Resources.Load<Texture2D>("HealthHearts");
        shopRug=Resources.Load<Texture2D>("BathShopRug");
        chest=Resources.Load<Texture2D>("BathChest");
        chestOpen=Resources.Load<Texture2D>("BathChestOpen");
        lantern=Resources.Load<Texture2D>("BathLantern");
        doorLeaves=Resources.Load<Texture2D>("BathDoorLeaves");
        sideLeaves=Resources.Load<Texture2D>("BathSideLeaves");
        waystone=Resources.Load<Texture2D>("BathWaystone");
        fragments=Resources.Load<Texture2D>("BathFragments");
        scorch=Resources.Load<Texture2D>("BathScorch");
        rug=Resources.Load<Texture2D>("BathRug");
        speakerArt=Resources.Load<Texture2D>("BasilSpeaker");
        bassCarpet=Resources.Load<Texture2D>("BassCarpet");
        bassCourt=Resources.Load<Texture2D>("BassCourt");
        liftRunner=Resources.Load<Texture2D>("BathRunner");
        liftCab=Resources.Load<Texture2D>("BathLift");
        bassAmp=Resources.Load<Texture2D>("BassAmp");
        snackSet=Resources.Load<Texture2D>("SnackSet");
        snackShots=Resources.Load<Texture2D>("SnackShots");
        shotArt=Resources.Load<Texture2D>("ArsenalShots");
        chasm=Resources.Load<Texture2D>("BathDrop");
        hallBoards=new Texture2D[ShopId];
        for(int t=1;t<ShopId;t++) hallBoards[t]=Resources.Load<Texture2D>("BathPlanks"+t);
        table=Resources.Load<Texture2D>("BathTable");
        cover=Resources.Load<Texture2D>("BathCover");
        rolling=Resources.Load<Texture2D>("BathRolling");
        cornerAtlas=Resources.Load<Texture2D>("BathCorners");
        bench=Resources.Load<Texture2D>("BathBench");
        barrel=Resources.Load<Texture2D>("BathBarrel");
        tub=Resources.Load<Texture2D>("BathTub");
        stove=Resources.Load<Texture2D>("BathStove");
    }

    void BuildBath() {
        ResetCombat(); InvalidatePaths();
        origins=new Vector2Int[plan.Count];
        occupants=new List<Body>[plan.Count];
        doors=new RectInt[plan.Count][];
        gateOpening=new float[plan.Count][];
        teleportTarget=-1;
        merchant=null;
        mapWidth=mapHeight=0;
        for(int i=0;i<plan.Count;i++) {
            var slot=activeRooms[i];
            var o=origins[i]=Position(slot.transform);
            var bounds=RoomBounds(i);
            mapWidth=Math.Max(mapWidth,bounds.xMax);
            mapHeight=Math.Max(mapHeight,bounds.yMax);
            occupants[i]=new List<Body>();
            foreach(var part in slot.GetComponentsInChildren<LevelPart>()) {
                var point=Position(part.transform);
                if(part.kind==LevelPart.Kind.Enemy && !plan[i].HasChest)
                    occupants[i].Add(new Body(point.x,point.y,(int)part.enemy){t=part.enemy==LevelPart.EnemyType.Speaker?2.08:1.25});
                if(part.kind==LevelPart.Kind.Merchant) merchant=new Body(point.x,point.y);
            }
            gateOpening[i]=new float[plan[i].links.Count];
            doors[i]=plan[i].links.ConvertAll(j=>{
                var d=plan[j].cell-plan[i].cell;
                return d.x!=0?new RectInt(o.x+(d.x>0?463:7),o.y+111,10,48)
                             :new RectInt(o.x+214,o.y+(d.y>0?253:7),52,10);
            }).ToArray();
        }
        Physics.SyncTransforms();
        exitDoor=Footprint(activeRooms[transitionRoom].gate);
        floor=new bool[mapWidth,mapHeight];
        visitedCount=1;
        plan[room].visited=true;
        var pieces=dungeon.GetComponentsInChildren<LevelPart>();
        LoadDungeonArt();
        furniture.Clear();
        decking.Clear();
        walls.Clear();
        bool Replaced(LevelPart part) {
            var slot=part.GetComponentInParent<RoomSlot>();
            int id=Array.IndexOf(activeRooms,slot);
            return id>=0 && (id==entryRoom || Shaped(id) || plan[id].type==ShopId || plan[id].HasChest ||
                randomizeRooms && (id==bossRoom || id==transitionRoom));
        }
        foreach(var part in pieces) {
            if(part.kind!=LevelPart.Kind.Floor && part.kind!=LevelPart.Kind.Wall) continue;
            if(Replaced(part)) continue;
            var area=Footprint(part);
            bool ground=part.kind==LevelPart.Kind.Floor;
            if(ground) FillFloor(area,true);
            (ground?decking:walls).Add(area);
        }
        foreach(var part in pieces) {
            if(!part.IsProp && part.kind!=LevelPart.Kind.Wall) continue;
            var area=Footprint(part);
            if(Replaced(part)) continue;
            if(!part.IsProp) {FillFloor(area,false);continue;}
            var art=part.kind==LevelPart.Kind.Stove?stove:part.kind==LevelPart.Kind.Water?tub:
                part.name.StartsWith("Скамья",StringComparison.Ordinal)?bench:barrel;
            AddProp(area,art);
        }
        foes=occupants[room];
        ShapeRooms();
        if(secretRoom>=0) FillFloor(SecretGate,false);
        PrepareWaves();
        PlaceSnacks();
        PrepareRewards();
        VaryDecor();
        ResetRoomFog();
        ResetMinimap();
        furniture.Sort((a,b)=>a.area.yMax.CompareTo(b.area.yMax));
        center.x=origins[room].x+240; center.y=origins[room].y+135;
        camX=origins[room].x; camY=origins[room].y; AimWorld();
        for(int i=0;i<plan.Count;i++) {
            plan[i].pad=default;
            TryLanding(i,out _);
        }
    }
}
