using System;
using UnityEngine;

public partial class Abdrogalik {
    Texture2D industrialArt,oilArt,oilEffects;
    Texture2D IndustrialArt=>industrialArt?industrialArt:industrialArt=Resources.Load<Texture2D>("Industrial/Foes");
    Texture2D OilArt=>oilArt?oilArt:oilArt=Resources.Load<Texture2D>("Industrial/Mazut");
    Texture2D OilEffects=>oilEffects?oilEffects:oilEffects=Resources.Load<Texture2D>("Industrial/OilEffects");
    static readonly Color32 oilLight=new(103,221,238,255),oilFire=new(255,132,48,255);

    static double TargetHeight(Body e) {
        if(e.oil==null) return FoeHeight(e.type)+SnackLift(e);
        double t=e.oil.Progress;
        return e.oil.move switch {
            OilMove.Flow=>13,OilMove.Melt=>88-75*t,OilMove.Rise or OilMove.Gather=>13+75*t,_=>88
        };
    }

    void DangerCircle(double x,double y,double radius,double progress) {
        Ring(x,y,radius,1,(int)(radius*1.6)+12,neighborRed);
        Ring(x,y,radius*Math.Clamp(progress,0,1),1,24,devGold);
        Glow(x,y,(float)radius,neighborRed,(float)(.11+.32*progress));
    }
    void DangerLine(Body e,double angle,double length,double radius=2,double offset=0) {
        double dx=Math.Cos(angle),dy=Math.Sin(angle);
        for(int d=9;d<length;d+=6) {
            double x=e.x+dx*d-dy*offset,y=e.y+dy*d+dx*offset;
            if(Blocked(x,y,radius)) break;
            WorldPixel(x,y,2,((int)(fireClock*10)-d/6)%3==0?devGold:neighborRed);
        }
    }

    void DrawIndustrialHazards() {
        foreach(var e in foes) {
            if(e.type==OilBoss && e.oil!=null) {
                var f=e.oil;
                foreach(var jet in f.jets) {
                    if(jet.left>0) {
                        double u=1-jet.left/jet.delay;
                        Frame(OilEffects,jet.x,jet.y,5+Math.Min(2,(int)(u*3)),1,64,96,48);
                        DangerCircle(jet.x,jet.y,JetRadius,u);
                    } else {
                        int col=Math.Clamp((int)(-jet.left*8/JetFade),0,7);
                        Ring(jet.x,jet.y,JetRadius,1,29,jet.left>=-JetActive?devGold:oilLight);
                        Frame(OilEffects,jet.x,jet.y,col,0,64,96,80);
                        Glow(jet.x,jet.y-19,32,oilLight,.25f);
                    }
                }
                if(f.move==OilMove.Melt) {
                    DangerLine(e,e.angle,f.travel);
                    double x=e.x+f.travel*Math.Cos(e.angle),y=e.y+f.travel*Math.Sin(e.angle);
                    Ring(x,y,17,.6,21,oilLight);
                } else if(f.move==OilMove.Slam) {
                    DangerCircle(e.x,e.y,OilSlamRadius,f.Progress);
                    int n=Angry(e)?3:2;
                    for(int i=-n;i<=n;i++) DangerLine(e,e.angle+i*.245,96);
                }
                continue;
            }
            if(!IndustrialFoe(e.type)) continue;
            if(e.type==Screw && e.fuse>0) DangerCircle(e.x,e.y,DrillRadius,1-e.fuse/DrillDelay);
            else if(e.type==FpvDrone && e.fuse>0 && e.burst==1)
                DangerCircle(e.x,e.y,FpvRadius,1-e.fuse/FpvDelay);
            else if(e.cast>0) {
                switch(e.type) {
                    case Valve:
                        for(int i=0;i<4;i++) DangerLine(e,e.angle+Math.PI*(.25+.5*i),59);
                        break;
                    case Shutter:
                        for(int i=-2;i<=2;i++) DangerLine(e,e.angle,78,2,i*11);
                        break;
                    case PlaneDrone:
                        DangerLine(e,e.angle,183,2,14);
                        DangerLine(e,e.angle,183,2,-14);
                        break;
                    case HexNut: case FpvDrone:
                        DangerLine(e,e.angle,RushSpeed(e.type)*IndustrialRush(e.type),e.r);
                        break;
                    case Bolts: DangerLine(e,e.angle,108);break;
                }
            }
        }
    }

    void DrawIndustrialFoe(Body e) {
        if(e.type==Screw && e.fuse>0) {
            for(int i=0;i<8;i++) {
                double a=i*Math.PI/4+e.fuse*11;
                WorldPixel(e.x+8*Math.Cos(a),e.y+5*Math.Sin(a),3,devInk);
            }
            return;
        }
        int col=(int)((e.type is PlaneDrone or FpvDrone or Valve?fireClock:e.anim)*12)%8;
        if(e.cast>0) {
            double t=1-e.cast/IndustrialWindup(e.type);
            col=8+Math.Clamp((int)(4*t),0,3);
            Glow(e.x,e.y-16,24,oilFire,(float)(.22+.46*t));
        } else if(e.type==FpvDrone && e.fuse>0 && e.burst==1) {
            col=10+(int)(e.fuse*18)%2;
            Glow(e.x,e.y-13,24,neighborRed,.84f);
        }
        float turn=0;
        if(e.type==PlaneDrone) turn=(float)(e.cast>0 || e.fuse>0?e.angle:e.Aim(hero))*Mathf.Rad2Deg-90;
        if(e.type==HexNut && e.fuse>0) turn=(float)(e.anim*680);
        var old=PixelCanvas.matrix;
        if(turn!=0) {
            float lift=e.type==PlaneDrone?21:13;
            PixelCanvas.RotateAroundPivot(turn,new Vector2((float)(e.x-CameraX)*scale,(float)(e.y-CameraY+34-lift)*scale));
        }
        double drop=e.type==FpvDrone && e.fuse>0 && e.burst==1?11:0;
        Frame(IndustrialArt,e.x,e.y+drop,col,e.type-PlaneDrone,64,64,54,e);
        PixelCanvas.matrix=old;
    }

    void DrawIndustrialShot(Bullet shot) {
        if(shot.type==OilBoss) {
            Frame(OilEffects,shot.x,shot.y,4,1,64,96,48);
            Glow(shot.x,shot.y,14,oilFire,.52f);
        } else {
            var old=PixelCanvas.matrix;
            PixelCanvas.RotateAroundPivot((float)shot.angle*Mathf.Rad2Deg,
                new Vector2((float)(shot.x-CameraX)*scale,(float)(shot.y-CameraY+34)*scale));
            Frame(IndustrialArt,shot.x,shot.y,shot.type-PlaneDrone,7,64,64,32);
            PixelCanvas.matrix=old;
            Glow(shot.x,shot.y,14,shot.type==Valve?oilLight:oilFire,.57f);
        }
    }

    void DrawOilBoss(Body e) {
        var f=e.oil;
        int col=(int)(fireClock*8)%8,row=0;
        if(f!=null) {
            int frame=Math.Min(7,(int)(f.Progress*8));
            switch(f.move) {
                case OilMove.Gather: case OilMove.Rise: row=1;col=frame;break;
                case OilMove.Melt: row=1;col=7-frame;break;
                case OilMove.Flow: row=3;col=(int)(fireClock*15)%8;break;
                case OilMove.Columns: row=2;col=f.left>.68?Math.Min(5,frame*2):6+(f.left<.38?1:0);break;
                case OilMove.Slam: row=2;col=frame;break;
                case OilMove.Exposed:
                    Ring(e.x,e.y,34,.39,27,devGold);
                    Glow(e.x,e.y-38,53,oilFire,.47f);break;
            }
        }
        Frame(OilArt,e.x,e.y,col,row,128,112,94,e);
        if(row==0 || row==2) Glow(e.x-5,e.y-64,16,devGold,.13f);
    }

    void DrawOilHud(float s) {
        var boss=foes.Find(e=>e.type==OilBoss && e.hp>0);
        if(boss==null) return;
        // The labels sit alongside the gauge in the lower wall. The last row
        // of walkable floor stays visible, including the column warnings.
        int x=HudWidth/2-9,y=HudHeight-4;
        int defense=(int)Math.Round(OilArmor(boss)*100);
        int width=(int)Math.Ceiling(210*boss.hp/boss.max);
        void Bar(int dx,int dy,int w,int h,Color ink)=>DevFill(new Rect((x+dx)*s,(y+dy)*s,w*s,h*s),ink);
        Bar(-156,-13,332,14,devInk);
        Bar(-156,-13,332,1,new Color32(67,82,89,255));
        Bar(-107,-11,214,10,new Color32(44,55,61,255));
        Bar(-106,-10,212,8,new Color32(86,36,39,255));
        Bar(-105,-9,width,6,Angry(boss)?neighborRed:oilFire);
        Bar(-105,-9,width,1,devGold);
        Bar(-1,-10,2,8,devInk);
        HudText(x-155,y-11,47,"МАЗУТ",Color.white,s);
        HudText(x+106,y-11,69,defense==0?"БЕЗ БРОНИ":$"БРОНЯ {defense}%",defense==0?devGold:oilLight,s);
    }
}
