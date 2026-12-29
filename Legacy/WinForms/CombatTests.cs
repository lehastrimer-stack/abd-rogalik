using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

partial class Basement {
    void Advance(int ticks) {
        for(int j=0;j<ticks;j++) TickGame(1.0/120);
    }
    Body Dummy(int distance) {
        ResetCombat(); shots.Clear(); cloud=null; bass=burst=0; boost=0;
        Array.Clear(cd,0,4);
        hero.x=180; hero.y=135; hero.hp=65; hero.t=0;
        mouse.x=hero.x+distance; mouse.y=hero.y;
        foes.Clear();
        var e=new Body(mouse.x,mouse.y,1){max=1000,hp=1000,t=30};
        foes.Add(e);
        return e;
    }
    bool TestUpgrades(bool plus) {
        var e=Dummy(40);
        var second=new Body(252,135,1){hp=1000,t=30};
        foes.Add(second);
        switch(pick) {
            case 0:
                if(WidthWave!=(plus?36:24)) return false;
                Attack(2); Advance(100);
                return e.hp==910 && second.hp==(plus?910:1000);
            case 1:
                second.x=275; Attack(1); Advance(20);
                if((second.hp<1000)!=plus || (e.stun>.3)!=plus) return false;
                Attack(2); return effects.Any(f=>f.kind==Effect.Update && f.r==(plus?82:57));
            case 2:
                second.x=275; Attack(1); Advance(20);
                if((second.hp<1000)!=plus) return false;
                Attack(2); return jump.r==(plus?99:69);
            case 3:
                shots.Add(new Bullet(new Body(207,135),Shot.Enemy,0,10,0));
                Attack(1); Advance(3);
                return WidthWave==(plus?36:24) && shots.Any(s=>s.kind==Shot.Enemy)!=plus;
            case 4:
                Attack(1);
                if(shots.Any(s=>s.damage!=(plus?21:15))) return false;
                Attack(2);
                if(!effects.Any(f=>f.kind==Effect.Bottle && f.r==(plus?82:58))) return false;
                Dummy(40); foes.Add(second); Attack(3); Advance(50);
                return hero.hp==(plus?73:69);
            case 5:
                Attack(1);
                if(Math.Abs(shots[0].t*shots[0].speed-(plus?380:280))>.01) return false;
                e=Dummy(40); Attack(3); Advance(120);
                if(Math.Abs(1000-e.hp-(plus?24:12))>.01) return false;
                e=Dummy(40); Attack(2); Attack(1); Advance(30);
                return Math.Abs(1000-e.hp-56)<.01;
        }
        return false;
    }
    bool TestKit(Bitmap frame) {
        StartRun();
        Attack(2); Attack(3);
        if(cd[2]!=0 || cd[3]!=0 || shots.Count!=0 || effects.Count!=0) return false;
        xp=Need; CheckLevel();
        if(!choices.Any(n=>n<2) || choices.Any(n=>n==4 || n==5)) return false;
        Choose(Array.FindIndex(choices,n=>n<2));
        if(owned.Count!=1 || mode!=Mode.Play) return false;
        for(int upgraded=0;upgraded<=1;upgraded++) {
            owned.Clear();
            for(int j=0;j<(upgraded==1?6:2);j++) {
                choices=new[]{j,6,7}; Change(Mode.Level); Choose(0);
                if(!Has(j) || Card(j).Split('|').Length!=2) return false;
            }
            bool plus=upgraded==1;
            if(!TestUpgrades(plus)) {Console.WriteLine("Upgrade "+upgraded);return false;}
            for(int i=0;i<4;i++) {
                var e=Dummy(i==0?32:i==1 && pick==5?120:50);
                Attack(i);
                if(cd[i]<=0) return false;
                int count=shots.Count;
                Attack(i);
                if(count!=shots.Count) return false;
                if(pick==0 && i==1 && bass!=(plus?9:8)) return false;
                if(pick==0 && i==2 && burst!=5) return false;
                if(pick==4 && i==1 && count!=(plus?7:5)) return false;
                if(pick==3 && i==2 && count!=(plus?3:1)) return false;
                Advance(12);
                DrawToBitmap(frame,ClientRectangle);
                Advance(72);
                bool hit=e.hp<e.max;
                switch(pick*4+i) {
                    case 3: if(!hit || e.slow<=0 || cloud.r!=(plus?70:46)) return false; break;
                    case 6: if(!hit || e.stun<=0) return false; break;
                    case 7: if(hero.hp!=(plus?100:85)) return false; break;
                    case 9: if(e.x<300 || 1000-e.hp!=(plus?68:46)) return false; break;
                    case 10: if(!hit || hero.x<228 || jump!=null) return false; break;
                    case 11: if(!hit || (e.slow>0)!=plus) return false; break;
                    case 15: if(!hit || (e.stun>2)!=plus) return false; break;
                    case 19: if(!hit || hero.hp!=69 || e.stun<=0) return false; break;
                    case 21: if(e.Dist(hero)>30 || e.stun<=0 || (e.stun>1)!=plus) return false; break;
                    case 22: if((boost>7)!=plus || boost<6) return false; break;
                    case 23: if(!hit || e.poison<=0) return false; break;
                    default: if(!hit) {Console.WriteLine("Miss "+i);return false;} break;
                }
            }
        }
        var target=Dummy(50);
        hero.hp=24; hero.t=0; cd[1]=5; Hurt(2); Advance(1);
        if(spent.Contains(room)!=(pick!=4)) return false;
        if(pick==0 && cd[1]!=0 || pick==1 && target.poison==0 || pick==2 && target.stun==0 ||
            pick==3 && shots.All(s=>s.kind!=Shot.Car) || pick==5 && slot<=0) return false;
        DrawToBitmap(frame,ClientRectangle);
        Advance(132);
        if(pick==5 && hero.hp==22 && target.Dist(hero)<100) return false;
        if(pick==3 && target.hp!=976) return false;
        if(pick!=4) {
            ResetCombat(); shots.Clear(); hero.hp=22; Passive();
            if(effects.Count>0 || shots.Count>0 || slot>0) return false;
        }
        return true;
    }
    bool TestRoll(Bitmap frame) {
        pick=0; StartRun();
        Dummy(160);
        keys.Add(Keys.D);
        OnMouseDown(new MouseEventArgs(MouseButtons.Right,1,25,338,0));
        if(!Dodging || rollAngle!=0) return false;
        keys.Clear();
        var bullet=new Bullet(new Body(215,135),Shot.Enemy,Math.PI,12,195);
        shots.Add(bullet);
        Attack(0);Attack(1);
        if(cd[0]!=0 || cd[1]!=0) return false;
        Advance(16);
        if(hero.hp!=65 || !shots.Contains(bullet) || bullet.x>=hero.x) return false;
        double before=roll;
        Change(Mode.Pause); Advance(30);
        if(roll!=before) return false;
        Change(Mode.Play);
        Advance(22);
        if(Dodging || roll<=0) return false;
        shots.Add(new Bullet(hero,Shot.Enemy,0,12,0)); Advance(1);
        if(hero.hp!=53) return false;
        Advance(16); Roll();
        if(Math.Abs(hero.x-256)>.01 || roll>0) return false;
        Advance(40); mouse.x=hero.x-90; mouse.y=hero.y;
        Roll(); Advance(54);
        if(Math.Abs(hero.x-180)>.01) return false;
        Advance(40); hero.x=431;
        keys.Add(Keys.D); Roll(); Advance(54); keys.Clear();
        if(hero.x>=458 || hero.x<456 || room!=0 || Blocked(hero.x,hero.y,hero.r)) return false;
        pointerX=double.NaN;
        for(int i=0;i<names.Length;i++) {
            pick=i; Dummy(160);
            keys.Add(Keys.D); Roll(); keys.Clear();
            for(int j=0;j<8;j++) {
                DrawToBitmap(frame,ClientRectangle);
                Advance(7);
            }
            if(Math.Abs(hero.x-256)>.01) return false;
        }
        return actions.Width==3840 && actions.Height==2720 && merchant.Width==384 && merchant.Height==56;
    }
    bool TestRun() {
        using(var frame=new Bitmap(W,H)) {
            if(!TestYard(frame)) return false;
            pick=0;
            for(int j=0;j<5;j++) {
                StartRun();route[0]=j;BuildBath();
                for(int k=0;k<5;k++) {
                    if(occupants[k].Any(e=>Blocked(e.x,e.y,e.r))) {Console.WriteLine("Spawn "+route[k]);return false;}
                    foreach(var prop in furniture[route[k]]) if(!Blocked(origins[k].X+prop.X+4,origins[k].Y+prop.Y+4,1)) return false;
                }
                if(!Blocked(468,135,6)) return false;
                keys.Add(Keys.Tab);
                double timer=foes[0].t; Advance(15);
                if(foes[0].t!=timer) return false;
                DrawToBitmap(frame,ClientRectangle); keys.Clear();
                foes.Clear();
                var retained=occupants[1][0]; retained.hp=19;
                pointerX=121;pointerY=179;
                if(!Traverse(0,1) || mouse.x!=CameraX+121 || mouse.y!=CameraY+145) return false;
                keys.Add(Keys.A);Advance(126);keys.Clear();
                if(room!=0 || foes.Count!=0 || !Traverse(0,1) || foes[0]!=retained || retained.hp!=19) return false;
                pointerX=double.NaN;
                foreach(var group in occupants) group.Clear();
                if(!Traverse(1,0)) return false;
                for(int k=0;k<4;k++) if(!Traverse(k,k+1)) return false;
                for(int k=4;k>0;k--) if(!Traverse(k,k-1)) return false;
            }
            if(!TestBoss(frame)) return false;
            for(pick=0;pick<names.Length;pick++) {
                if(!TestKit(frame)) {Console.WriteLine("Kit "+pick); return false;}
                if(!TestRoute(frame)) {Console.WriteLine("Route "+pick+" / "+room+" hp "+hero.hp+" enemies "+foes.Count);return false;}
            }
            return TestRoll(frame);
        }
    }
    bool TestBoss(Bitmap frame) {
        StartRun();
        hero.x=1328;hero.y=135;TrackRoom(1);
        var boss=foes[0];
        for(int phase=0;phase<2;phase++) {
            if(phase==1) {
                boss.hp=boss.max/3;
                EnemyTick(boss,.01,false);
                if(!boss.enraged || boss.recoil<=0) return false;
            }
            for(int j=0;j<4;j++) {
                boss.t=.851;boss.dash=0;boss.damage=0;boss.pattern=j;
                shots.Clear();vents.Clear();
                EnemyTick(boss,.01,false);
                DrawToBitmap(frame,ClientRectangle);
                if(j==1 && vents.Count!=(phase==0?3:5)) return false;
                boss.t=.001;EnemyTick(boss,.01,false);
                if(j==0 && shots.Count!=(phase==0?12:36) || j==2 && boss.dash<=0 || j==3 && boss.damage==0) return false;
            }
        }
        return true;
    }
    bool Traverse(int from,int to) {
        hero.x=origins[from].X+240;hero.y=origins[from].Y+135;
        int dx=Math.Sign(origins[to].X-origins[from].X),dy=Math.Sign(origins[to].Y-origins[from].Y);
        keys.Add(dx>0?Keys.D:dx<0?Keys.A:dy>0?Keys.S:Keys.W);
        for(int t=0;t<500 && room==from;t++) {
            double x=hero.x,y=hero.y;
            TickGame(1.0/120);
            if(Math.Abs(x-hero.x)+Math.Abs(y-hero.y)>2) return false;
        }
        keys.Clear();
        if(room!=to) Console.WriteLine("Blocked "+from+" to "+to+" at "+hero.x+" "+hero.y);
        return room==to;
    }
    bool TestRoute(Bitmap frame) {
        StartRun();
        for(int i=0;i<5;i++) {
            if(room!=i || mode!=Mode.Play) return false;
            DrawToBitmap(frame,ClientRectangle);
            if(i==2) {
                hero.x=center.x; hero.y=center.y; Interact();
                int money=coins;
                Choose(2); Choose(2);
                if(mode!=Mode.Shop || coins!=money-5 || hero.max<135) return false;
                Change(Mode.Play);
            }
            for(int t=0;t<7200 && (foes.Count>0 || mode==Mode.Level);t++) {
                if(mode==Mode.Level) {
                    if(choices.Distinct().Count()!=3) return false;
                    double time=cd[1]; TickGame(.1);
                    if(cd[1]!=time) return false;
                    int unlock=Array.FindIndex(choices,id=>id<2);
                    Choose(Math.Max(0,unlock)); continue;
                }
                if(mode!=Mode.Play) return false;
                var target=foes.OrderBy(e=>hero.Dist(e)).First();
                mouse.x=target.x; mouse.y=target.y;
                keys.Clear();
                bool melee=pick==1 || pick==2 || pick==5;
                if(hero.Dist(target)>(melee?30:45) || !ClearLine(hero,target,4)) {
                    double direction=Chase(hero,target);
                    if(Math.Abs(Math.Cos(direction))>.32) keys.Add(Math.Cos(direction)>0?Keys.D:Keys.A);
                    if(Math.Abs(Math.Sin(direction))>.32) keys.Add(Math.Sin(direction)>0?Keys.S:Keys.W);
                }
                firing=true;
                if(!melee || pick==5 || hero.Dist(target)<68) Attack(1);
                Attack(2); Attack(3);
                TickGame(1.0/120);
            }
            keys.Clear(); firing=false; Advance(120);
            if(i<4) {if(!Traverse(i,i+1)) return false;}
            else {hero.x=1555; hero.y=135; TickGame(1.0/120);}
        }
        if(mode!=Mode.Win || level<4 || !items.Contains(2)) return false;
        StartRun();
        if(level!=1 || coins!=0 || items.Count!=0 || owned.Count!=0) return false;
        for(int i=0;i<6;i++) owned.Add(i);
        xp=Need; CheckLevel();
        return choices.All(id=>id>=6);
    }
}

