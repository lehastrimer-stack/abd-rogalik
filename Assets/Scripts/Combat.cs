using System;
using UnityEngine;
using System.Collections.Generic;

public partial class Abdrogalik {
    readonly double[] cooldown={.39,2.4,5};
    readonly double[] abilitySpan=new double[3];
    enum HitKind { Jab, Punch, Swing, Update, Echo, Shock }
    [System.Serializable]
    sealed class PendingHit : Body {
        public readonly HitKind kind;
        public readonly double windup;
        public readonly double multiplier;
        public bool IsTargeted => kind==HitKind.Update || kind==HitKind.Echo;
        public PendingHit(HitKind kind,Body target,double time,double multiplier,double radius=0,double direction=0):base(target.x,target.y) {
            this.multiplier=multiplier;
            this.kind=kind; t=windup=time; r=radius; angle=direction;
        }
    }
    double PunchRange=>44*Reach(0);
    double SwingArc=>Has(Sweep)?Math.PI:CaneArc(1.8);
    (double radius,double arc) HitArea(PendingHit hit) {
        switch(hit.kind) {
            case HitKind.Jab: return (RangeOf(0),CaneArc(.63));
            case HitKind.Punch: return (PunchRange,CaneArc(1.15));
            case HitKind.Swing: return (SwingRange,SwingArc);
            default: return (hit.r,Math.PI);
        }
    }
    readonly List<PendingHit> pendingHits=new List<PendingHit>();
    readonly HashSet<int> spent=new HashSet<int>();
    double basicLock;
    bool jab;
    double RollDuration => mode==Mode.Yard ? .60 : .44;
    double roll,rollDelay,rollAngle;
    const double RollImmunity=.28;
    bool Dodging=>roll>RollDuration-RollImmunity;
    void Roll() {
        if((mode!=Mode.Play && mode!=Mode.Yard) || keys.Contains(KeyCode.Tab) || rollDelay>0) return;
        int dx=Down(KeyCode.D)-Down(KeyCode.A),dy=Down(KeyCode.S)-Down(KeyCode.W);
        rollAngle=dx==0 && dy==0?hero.Aim(mouse):Math.Atan2(dy,dx);
        roll=RollDuration; rollDelay=RollDelay;
        charging=false;
        Sound(Fx.Roll,.56f,null,mode==Mode.Yard?.81f:1);
        actionArt=null;
        double vertical=Math.Sin(rollAngle);
        bool sideways=Math.Abs(Math.Cos(rollAngle))>.38;
        rollDirection=vertical<-.38?(sideways?3:2):sideways && vertical<.38?1:0;
        if(mode==Mode.Yard) return;
        CheckSecret();
        jumpStart=new Vector2((float)hero.x,(float)hero.y);
        basicLock=0;
        pendingHits.RemoveAll(h=>!h.IsTargeted);
    }
    double RollStep(double dt) {
        rollDelay=Math.Max(0,rollDelay-dt);
        if(roll<=0) return 0;
        double before=roll;
        roll=Math.Max(0,roll-dt);
        // Integrate the decelerating roll so the distance stays identical at different frame rates.
        return 76*(before*before-roll*roll)/(RollDuration*RollDuration);
    }
    void PoisonArea(Body from,double radius,double duration) {
        if(from.type!=Speaker) Sound(Fx.Fumes,.29f,from);
        foreach(var e in foes)
            if(e.hp>0 && from.Dist(e)<=radius+e.r && ClearLine(from,e,0))
                e.poison=Math.Max(e.poison,duration);
    }
    void Land() {
        if(!Has(Landing)) Sound(Has(QuickRoll)?Fx.Slide:Fx.Tuck,.34f);
        if(Has(Fumes)) PoisonArea(hero,Paired(Fumes)?110:70,Paired(Fumes)?6:3);
        if(Has(Landing)) Blast(hero,Paired(Landing)?90:58,24,9,Paired(Landing)?.6:0);
    }
    void EraseShots(double radius) {
        if(shots.RemoveAll(s=>hero.Dist(s)<=radius && ClearLine(hero,s,0))>0)
            Sound(Fx.Parry,.45f);
    }
    void ResetCombat() {
        ClearProjectiles();
        pendingHits.Clear(); strikeEffects.Clear(); roll=rollDelay=basicLock=0; jab=false;
        actionArt=null;
        walkTime=idleTime=landingTime=0;
        faceLeft=faceUp=sidewaysStep=false;
    }
    void Heal(double hearts) {
        if(hero.hp<hero.max) Sound(Fx.Heal,.34f);
        hero.hp=Math.Min(hero.max,hero.hp+hearts);
    }
    void Push(Body e,double a,double dist) {
        if(e.type is FloorMine or SushiBox or OilBoss || e.type==Screw && e.fuse>0) return;
        if(e.type is Speaker or Neighbor) dist*=.2;
        if(Giant(e.type) || e.type==PinkBear) dist*=.28;
        for(double d=0;d<dist;d+=3) MoveBody(e,a,Math.Min(3,dist-d));
    }
    double HitMultiplier=>(pepperTime>0?1.5:1)*(Has(Rage) && hero.hp<=hero.max*.4?1.5:1);
    double MealHeal=>Has(5)?1.5:1;
    int PoisonDamage=>Has(Toxin)?24:12;
    void Strike(Body e,double n,double a,double push=0,double stun=0) {
        if(e.hp<=0 || e.type==Screw && e.fuse>0) return;
        ShowStrike(StrikeRow.Spark,e.x,e.y-(IsBoss(e.type)?26:10),16,a);
        double beforeHit=e.hp;
        if(e.type==Medic && e.snack?.healing==true) {
            e.cast=0;e.snack.Rest(.81);e.t=1.28;
            Sound(Fx.Glass,.21f,e,1.42f);
        }
        if(e.poison>0 && Has(Catalyst)) n*=1.5;
        if(e.marked>0) n*=1.4;
        n*=HitMultiplier;
        DealDamage(e,n);
        if(e.hp<beforeHit) ImpactFeedback(e,n,a);
        if(e.type!=Speaker || (BarFraction(e)>0 && e.speaker.refill<=0)) e.stun=Math.Max(e.stun,IsBoss(e.type)?stun*.2:stun);
        if(push>0) Push(e,a,push);
    }
    void Swing(HitKind kind) {
        if(kind==HitKind.Swing) Sound(Fx.Sweep,.54f,null,Has(Sweep)?.79f:1);
        else if(kind==HitKind.Jab) Sound(Fx.Jab,.33f);
        else Sound(Fx.Punch,.17f);
        double windup=kind==HitKind.Swing?.105:Math.Min(.075,CaneDelay*.35);
        pendingHits.Add(new PendingHit(kind,hero,windup,CaneMultiplier,direction:hero.Aim(mouse)));
        bool left=mouse.x<hero.x;
        if(kind==HitKind.Swing) PlayAction(reach,basicLock,left,5,windup);
        else if(kind==HitKind.Jab) PlayAction(artemJab,CaneDelay,left,2,windup);
        else PlayAction(artemPunch,CaneDelay,left,3,windup);
    }
    void Blast(Body p,double radius,double n,double push,double stun=0,double arc=Math.PI,double aim=0,HitKind move=HitKind.Shock) {
        ShowStrike(StrikeSprite(move,arc),p.x,p.y,radius,aim);
        if(move==HitKind.Shock) Sound(Fx.Shock,.4f,p);
        if(move==HitKind.Update || move==HitKind.Echo)
            Sound(Fx.Update,.54f,p,move==HitKind.Echo?.79f:1);
        foreach(var e in foes) {
            double a=p.Aim(e);
            if(p.Dist(e)>radius+e.r || Math.Cos(a-aim)<Math.Cos(arc) || !ClearLine(p,e,0)) continue;
            bool knockout=move==HitKind.Punch && e.stun>0 && Paired(Knuckles);
            if(e.type!=Speaker && e.hp>0) {
                Fx contact=move==HitKind.Jab?Fx.Cane:move==HitKind.Punch?Fx.Fist:Fx.Heavy;
                Sound(contact,move==HitKind.Jab?.52f:move==HitKind.Punch?.42f:.34f,e,
                    knockout || n>=45?.81f:1);
            }
            Strike(e,knockout?n*3:n,a,push,stun);
            if(move==HitKind.Jab && Has(Venom)) e.poison=Math.Max(3,e.poison);
        }
        HitProps(p,radius,move==HitKind.Swing || n>=45?3:1,arc,aim);
    }
    Body Target(double range) {
        var p=new Body(hero.x,hero.y);
        double aim=hero.Aim(mouse);
        double length=Math.Min(range,hero.Dist(mouse));
        for(double d=0;d<length;d+=3) {
            double x=p.x,y=p.y;
            p.Move(aim,Math.Min(3,length-d));
            if(Blocked(p.x,p.y,p.r)) {p.x=x;p.y=y;break;}
        }
        return p;
    }
    void Attack(int i) {
        if(mode!=Mode.Play || roll>0 || cd[i]>0 || (i>=2 && !Has(i-2))) return;
        if(i==0 && basicLock>0) return;
        if(i==3 && (mealUsed || hero.hp==hero.max && !Has(Pepper) && !Has(Crust))) return;
        if(i==0 && Armed) {
            if(weapon==Weapon.Boiler && firing) {
                if(!charging && ReloadTime<=0) { charging=true; pressure=0; }
            } else FireGun();
            return;
        }
        if(i==0) cd[0]=CaneDelay;
        else if(i==3) mealUsed=true;
        else cd[i]=abilitySpan[i]=CooldownFor((int)weapon,i);
        charging=false;
        if(i!=0) basicLock=.36;
        switch(i) {
            case 0: jab=!jab; Swing(jab?HitKind.Jab:HitKind.Punch); break;
            case 1:
                if(Armed) FireGun(true);
                else Swing(HitKind.Swing);
                break;
            case 2: CastSecondAbility(); break;
            case 3:
                Sound(Fx.Pasta,.45f);
                PlayAction(artemCarbonara,.48,faceLeft);
                Heal(MealHeal);
                if(Has(Crust)) shield=Math.Max(shield,Paired(Crust)?2:1);
                if(Has(Pepper)) pepperTime=6;
                if(Paired(Pepper)) cd[2]=0;
                break;
        }
    }
    void Passive() {
        if(hero.hp<=0 || !LowHealth || !spent.Add(room)) return;
        Sound(Fx.Fumes,.5f,null,.75f);
        foreach(var e in foes) if(hero.Dist(e)<111 && ClearLine(hero,e,0)) {
            e.poison=4; Push(e,hero.Aim(e),80);
        }
    }
    void ResolveHits(double dt) {
        for(int j=pendingHits.Count-1;j>=0;j--) {
            var hit=pendingHits[j];
            hit.t-=dt;
            if(hit.t>1e-9) continue;
            pendingHits.RemoveAt(j);
            var (radius,arc)=HitArea(hit);
            if(hit.IsTargeted) {
                SecondAbilityImpact(hit);
            } else if(hit.kind==HitKind.Swing) {
                FirstAbility(hit,radius,arc);
            } else {
                double power=BasicPower(hit.kind,hit.multiplier)*ComboPower();
                Blast(hero,radius,power,5,0,arc,hit.angle,hit.kind);
            }
        }
    }
    int ComboPower() {
        if(!Has(Combo) || ++comboCount%3!=0) return 1;
        if(Paired(Combo)) EraseShots(90);
        return 2;
    }
    bool Expired(Bullet s,double dt) {
        foreach(var c in casts)
            if(c.gun==Weapon.Alarm && c.age>=0 && s.Dist(c.at)<c.radius) { dt*=.12;break; }
        if(activeMagnets>0) dt*=MagneticDrag(s);
        if(s.type==Ghost && s.t>1.8) {
            double turn=s.Aim(hero)-s.angle;
            s.angle+=Math.Clamp(Math.Atan2(Math.Sin(turn),Math.Cos(turn)),-dt*1.35,dt*1.35);
        }
        double ox=s.x,oy=s.y;
        if(s.dog!=null) {
            s.anim+=dt;
            s.dog.Place(s);
            if(s.anim<Hound.FormTime) return false;
        } else s.Move(s.angle,s.speed*dt);
        if((s.t-=dt)<=0) return true;
        if(Blocked(s.x,s.y,2,true,true)) {
            if(s.type==Sunflower && !s.bounced) {
                bool wallX=Blocked(s.x,oy,2,true,true),wallY=Blocked(ox,s.y,2,true,true);
                s.angle=wallX==wallY?s.angle+Math.PI:wallX?Math.PI-s.angle:-s.angle;
                s.x=ox;s.y=oy;s.bounced=true;
                Sound(Fx.Ping,.26f,s,1.24f); ShowStrike(StrikeRow.Spark,s.x,s.y,16,s.angle);
                Scatter(s.x,s.y,Scrap.Crumb,4,11);
                return false;
            }
            HitProps(s,3,1);
            if(s.dog==null) Scatter(s.x,s.y,Scrap.Char,2,12);
            return true;
        }
        if(Dodging || hero.Dist(s)>hero.r+3) return false;
        Hurt(); return true;
    }
}
