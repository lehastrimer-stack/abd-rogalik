using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


partial class Basement : Form {
    class Body {
        public double x,y,r,hp,max,t,angle,speed,poison,stun,slow,flash;
        public bool enraged; public int type,damage,pattern; public double dash,markX,markY,recoil;
        public HashSet<Body> hits;
        public Body(double x,double y,int type=0) {
            this.x=x; this.y=y; this.type=type;
            r=type==2?15:6;
            max=hp=type==2?720:type==1?48:type==3?62:type==4?55:36;
        }
        public double Dist(Body b) { return Math.Sqrt((x-b.x)*(x-b.x)+(y-b.y)*(y-b.y)); }
        public double Aim(Body b) { return Math.Atan2(b.y-y,b.x-x); }
        public void Move(double a,double d) {
            x+=Math.Cos(a)*d;
            y+=Math.Sin(a)*d;
        }
    }
    readonly Random rng;
    readonly string[] rooms={"Предбанник","Топочная","Моечная","Комната отдыха","Купель","Лавка Манакова","Парная · Банник"};
    readonly int[][] layouts={
        new[]{215,70,3,310,200,4,410,110,0,230,225,0},
        new[]{245,135,3,400,62,4,400,208,1},
        new[]{230,50,4,230,220,3,300,135,0,430,135,1},
        new[]{190,135,0,270,135,3,350,135,4,430,135,1},
        new[]{200,80,0,250,200,3,330,70,4,440,180,0},
        new int[0],new[]{370,135,2}
    };
    readonly string[] artifacts={"Искра|Урон базовой атаки +6","Росток|Лечение на 18 после зачистки","Панцирь|Здоровье и максимум +35"};
    readonly List<Body>[] occupants=new List<Body>[5];
    List<Body> foes;
    readonly List<Bullet> shots=new List<Bullet>();
    readonly HashSet<Keys> keys=new HashSet<Keys>();
    readonly HashSet<int> owned=new HashSet<int>(), items=new HashSet<int>();
    readonly Body mouse=new Body(320,135), center=new Body(240,135);
    readonly double[] cd=new double[4];
    Body hero,cloud;
    List<int> route;
    int room,level,xp,coins,damage,burst,bass;
    double delay,speed,nextShot,nextWave;
    bool firing;
    enum Mode { Pick, Yard, Play, Pause, Shop, Level, Dead, Win }
    Mode mode;
    int[] choices;
    int Need { get {return 3+level;} }
    double overlayStart;
    void Change(Mode state) {
        if(state==Mode.Level || state==Mode.Shop) overlayStart=clock.Elapsed.TotalSeconds;
        mode=state; firing=false; keys.Clear();
    }
    void StartRun() {
        Text="Баня  /  "+names[pick];
        hero=new Body(46,135){hp=100,max=100};
        speed=94; damage=12; delay=cooldown[pick,0]; boost=0; spent.Clear(); level=1; xp=coins=0;
        owned.Clear(); items.Clear(); Array.Clear(cd,0,4);
        route=Enumerable.Range(0,5).OrderBy(i=>rng.Next()).Take(3).ToList();
        Array.Clear(occupants,0,occupants.Length);
        route.Insert(2,5); route.Add(6);
        room=0;
        BuildBath(); Change(Mode.Play);
    }
    readonly Rectangle[][] walls={
        new[]{new Rectangle(0,0,149,91),new Rectangle(335,184,145,86)},
        new[]{new Rectangle(0,0,197,82),new Rectangle(0,185,197,85)},
        new[]{new Rectangle(0,0,140,80),new Rectangle(352,0,128,64),new Rectangle(352,209,128,61)},
        new[]{new Rectangle(0,0,155,83),new Rectangle(326,0,154,83),new Rectangle(322,184,158,86)},
        new[]{new Rectangle(0,176,183,94),new Rectangle(370,0,110,99)},
        new[]{new Rectangle(0,0,160,91),new Rectangle(0,175,160,95),new Rectangle(336,0,144,74)},
        new[]{new Rectangle(0,0,110,76),new Rectangle(370,0,110,76),new Rectangle(0,194,110,76),new Rectangle(370,194,110,76)}
    };
    void MoveBody(Body b,double angle,double step) {
        double x=b.x,y=b.y;
        b.Move(angle,step);
        if(Blocked(b.x,y,b.r)) b.x=x;
        if(Blocked(b.x,b.y,b.r)) b.y=y;
        if(b!=hero) {
            var o=origins[room];
            if(b.x<o.X+12 || b.x>o.X+468) b.x=x;
            if(b.y<o.Y+16 || b.y>o.Y+254) b.y=y;
        }
    }
    bool ClearLine(Body a,Body b,double r) {
        int count=(int)(a.Dist(b)/4);
        for(int i=1;i<=count;i++) {
            double f=i/(double)count;
            if(Blocked(a.x+(b.x-a.x)*f,a.y+(b.y-a.y)*f,r)) return false;
        }
        return true;
    }
    void CheckLevel() {
        if(xp<Need) { Change(Mode.Play); return; }
        xp-=Need; level++;
        choices=Enumerable.Range(0,6+stats.Length).Where(i=>!owned.Contains(i) &&
            (i!=4 || owned.Contains(0)) && (i!=5 || owned.Contains(1)))
            .OrderBy(i=>rng.Next()).Take(3).ToArray();
        if(choices.All(i=>i>1) && (!Has(0) || !Has(1)))
            choices[0]=Has(0)?1:Has(1)?0:rng.Next(2);
        Change(Mode.Level);
    }
    void Boost(int n) { hero.hp+=n; hero.max+=n; }
    void Choose(int n) {
        if(n<0 || n>=3) return;
        if(mode==Mode.Shop) {
            if(coins<5 || !items.Add(n)) return;
            coins-=5;
            if(n==0) damage+=6;
            if(n==2) Boost(35);
        } else if(mode==Mode.Level) {
            int id=choices[n];
            if(id<6) owned.Add(id);
            if(id==6) damage+=5;
            if(id==7) delay/=1.25;
            if(id==8) speed+=12;
            if(id==9) Boost(20);
            CheckLevel();
        }
    }
    void Interact() {
        if(foes.Count>0) return;
        if(route[room]==5 && hero.Dist(center)<44) Change(Mode.Shop);
    }
    class Bullet : Body {
        public Shot kind; public string word;
        public Bullet(Body from,Shot k,double a,int dmg,double velocity):base(from.x,from.y) {
            kind=k; angle=a; damage=dmg; speed=velocity; t=4;
            if(k!=Shot.Enemy) hits=new HashSet<Body>();
        }
    }
    void Hurt(int n) {
        if(hero.t>0 || jump!=null || Dodging) return;
        ShowFx(Effect.Hit,hero,.25,23,hero.Aim(mouse)+Math.PI);
        hero.hp=Math.Max(0,hero.hp-n); hero.t=.72;
    }
    int Down(Keys k) {return keys.Contains(k)?1:0;}
    void TickGame(double dt) {
        if(mode==Mode.Yard || mode==Mode.Pick) { YardTick(dt); return; }
        if(mode!=Mode.Play || keys.Contains(Keys.Tab)) return;
        if(slot>0) {
            slot-=dt;
            if(slot<=0) {
                if(rng.Next(2)==0) Heal(24);
                else Blast(hero,500,0,120);
            }
            return;
        }
        if(freeze>0) {freeze-=dt;return;}
        pose-=dt; boost-=dt;
        UpdateFx(dt); VentTick(dt);
        int dx=Down(Keys.D)-Down(Keys.A),dy=Down(Keys.S)-Down(Keys.W);
        rollDelay=Math.Max(0,rollDelay-dt);
        if(roll>0) {
            double before=roll;
            roll=Math.Max(0,roll-dt);
            // Integrate the decelerating roll so the distance stays identical at different frame rates.
            MoveBody(hero,rollAngle,76*(before*before-roll*roll)/(RollDuration*RollDuration));
        } else if(jump==null && (dx!=0 || dy!=0)) {
            double px=hero.x,py=hero.y;
            MoveBody(hero,Math.Atan2(dy,dx),dt*speed);
            strideTime+=Math.Sqrt((hero.x-px)*(hero.x-px)+(hero.y-py)*(hero.y-py))/94;
        }
        TrackRoom(dt); if(mode!=Mode.Play) return;
        seconds+=dt; hero.t-=dt;
        for(int i=0;i<4;i++) cd[i]=Math.Max(0,cd[i]-dt);
        if(firing) Attack(0);
        if(bass>0 && (nextWave-=dt)<=0) {
            Fire(Shot.Wave,12,235,0,190);
            bass--; nextWave=.16;
        }
        if(burst>0 && (nextShot-=dt)<=0) {
            Fire(Shot.Rifle,18,340);
            burst--; nextShot=.09;
        }
        if(cloud!=null && (cloud.t-=dt)<=0) cloud=null;
        foreach(var e in foes) {
            e.recoil-=dt; e.slow-=dt; e.flash-=dt; e.stun-=dt;
            if(cloud!=null && e.Dist(cloud)<=cloud.r && ClearLine(cloud,e,0)) {
                if(pick==5) e.poison=4;
                else {e.slow=.1; e.hp-=20*dt;}
            }
            if(e.poison>0) {
                e.poison-=dt;
                e.hp-=(pick==5 && Has(5)?24:12)*dt*(boost>0?1.4:1);
            }
            if(e.hp<=0 || e.stun>0) continue;
            bool slow=e.slow>0;
            EnemyTick(e,dt,slow);
        }
        shots.RemoveAll(s=>Expired(s,dt));
        if(hero.hp<=0) { Change(Mode.Dead); return; }
        if(foes.Count>0) Passive();
        foreach(var e in foes) if(e.hp<=0) {
            ShowFx(Effect.Kill,e,e.type==2?.96:.34,e.type==2?94:e.r+18);
            if(e.type==2) {
                ShowFx(Effect.Smash,e,.74,121);
                for(int j=0;j<12;j++) ShowFx(Effect.Hit,new Body(e.x+Cos(j*2.4,32),e.y+Sin(j*2.4,32)),.23+j*.05,26,j);
            }
        }
        int kills=foes.RemoveAll(e=>e.hp<=0);
        if(kills==0) return;
        coins+=kills; xp+=kills;
        if(foes.Count==0) {
            vents.Clear(); shots.RemoveAll(s=>s.kind==Shot.Enemy);
            xp+=2;
            if(items.Contains(1)) hero.hp=Math.Min(hero.max,hero.hp+18);
        }
        if(xp>=Need) CheckLevel();
    }

    readonly Timer timer=new Timer{Interval=15};
    readonly Stopwatch clock=new Stopwatch();
    const int W=960,H=676;
    readonly HashSet<Keys> held=new HashSet<Keys>();
    public Basement() : this(new Random()) {}
    Basement(Random random) {
        rng=random;
        Text="Деревня";
        ClientSize=new Size(W,H); MinimumSize=new Size(740,560);
        StartPosition=FormStartPosition.CenterScreen;
        DoubleBuffered=true; BackColor=Color.FromArgb(16,17,24);

        BuildYard(); OpenYard();
        Shown+=delegate {clock.Start(); timer.Start();};
        double previous=0;
        timer.Tick+=delegate {
            double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.1,now-previous); previous=now;
            while(dt>0) {TickGame(Math.Min(dt,1.0/120)); dt-=1.0/120;}
            Invalidate();
        };
        Deactivate+=delegate {
            held.Clear(); keys.Clear();
            if(mode==Mode.Play) Change(Mode.Pause);
        };
        PreviewKeyDown+=(s,e)=>{if(e.KeyCode==Keys.Tab) e.IsInputKey=true;};
        KeyUp+=(s,e)=>{held.Remove(e.KeyCode);keys.Remove(e.KeyCode);};
        KeyDown+=(s,e)=>{
            Keys k=e.KeyCode;
            if(!held.Add(k)) return;
            if(mode==Mode.Pick || mode==Mode.Yard) { YardKey(k); return; }
            if(k==Keys.Escape) {
                if(mode==Mode.Play) Change(Mode.Pause);
                else if(mode==Mode.Pause || mode==Mode.Shop) Change(Mode.Play);
            } else if(mode==Mode.Play) {
                keys.Add(k);
                if(keys.Contains(Keys.Tab)) return;
                if(k==Keys.E) Interact();
                if(k==Keys.Space) Attack(1);
                if(k==Keys.Q) Attack(2);
                if(k==Keys.R) Attack(3);
            } else if(k==Keys.Enter && (mode==Mode.Dead || mode==Mode.Win || mode==Mode.Pause)) OpenYard();
            else if(k>=Keys.D1 && k<=Keys.D3) Choose(k-Keys.D1);
        };
        MouseMove+=(s,e)=>AimAt(e);
        MouseLeave+=delegate {if(mode==Mode.Pick) mouse.x=-100;};
        MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Left) firing=false;};
        MouseDown+=(s,e)=>{
            if(e.Button==MouseButtons.Right && mode==Mode.Play) {AimAt(e); Roll(); return;}
            if(e.Button!=MouseButtons.Left) return;
            AimAt(e);
            if(mode==Mode.Pick) { PickAtMouse(); return; }
            if(mode==Mode.Play && keys.Contains(Keys.Tab)) return;
            if(mode==Mode.Play) {firing=true; Attack(0);}
            else Choose(CardAtPointer());
        };
    }
    float ScaleGame {get {return Math.Min(ClientSize.Width/(float)W,ClientSize.Height/(float)H);}}
    void AimAt(MouseEventArgs e) {
        pointerX=240+(e.X-ClientSize.Width*.5)/(2*ScaleGame);
        pointerY=169+(e.Y-ClientSize.Height*.5)/(2*ScaleGame);
        mouse.x=pointerX; mouse.y=pointerY-34;
        if(mode==Mode.Play) AimWorld();
    }
    protected override void OnPaint(PaintEventArgs ev) {
        Graphics g=ev.Graphics;
        float z=ScaleGame;
        g.TranslateTransform((ClientSize.Width-W*z)/2,(ClientSize.Height-H*z)/2);
        g.ScaleTransform(z,z);
        if(mode==Mode.Pick || mode==Mode.Yard) { DrawYard(g); return; }
        DrawBattle(g);
    }
    [STAThread]
    static int Main(string[] args) {
        Application.EnableVisualStyles();
        using(var game=new Basement(args.Contains("--test")?new Random(731):new Random())) {
            if(args.Contains("--test")) return game.TestRun()?0:1;
            Application.Run(game);
        }
        return 0;
    }
}
