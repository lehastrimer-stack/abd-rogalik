using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class Abdrogalik {
    Texture2D[] hallBoards;
    readonly Dictionary<RectInt,Texture2D> hallFloor=new();

    // Nine slices leave the corner caps and the top lip at their native
    // pixel size, even on a very long or very shallow opening.
    void DrawDrop(RectInt area,float s) {
        const int cap=6;
        int x=area.x-CameraX,y=area.y-CameraY+34;
        if(x>=ViewWidth || y>=ViewHeight || x+area.width<=0 || y+area.height<=0) return;
        for(int i=0;i<3;i++) for(int j=0;j<3;j++) {
            int w=i==1?area.width-2*cap:cap,h=j==1?area.height-2*cap:cap;
            int dx=i==0?0:i==1?cap:area.width-cap,dy=j==0?0:j==1?cap:area.height-cap;
            int u=i==0?0:i==1?cap:chasm.width-cap,v=j==0?chasm.height-cap:j==1?cap:0;
            var uv=new Rect(u/(float)chasm.width,v/(float)chasm.height,
                (i==1?chasm.width-2*cap:cap)/(float)chasm.width,(j==1?chasm.height-2*cap:cap)/(float)chasm.height);
            PixelCanvas.DrawTextureWithTexCoords(new Rect((x+dx)*s,(y+dy)*s,w*s,h*s),chasm,uv);
        }
    }

    // Rooms 0..7 retain the original crossing and seven old combat halls.
    // The new silhouettes leave a continuous northern lane and a free approach
    // to each possible exit. Internal channels vary independently of the walls.
    const int FirstNewHall=8,PitPlans=9;
    static readonly int[,] HallDepths={
        {260,260,260}, {260,180,180}, {180,180,260}, {260,180,260},
        {180,260,180}, {180,222,260}, {260,222,180}, {214,250,214}
    };
    static int HallCount=>HallDepths.GetLength(0)*PitPlans;
    readonly Queue<int> hallDeck=new();
    void DealHalls() {
        var order=new System.Random(plan[0].shape+317);
        var used=new HashSet<int>();
        for(int i=2;i<plan.Count;i++) {
            if(!Shaped(i)) continue;
            if(hallDeck.Count==0) {
                // Exhaust all layouts across successive trips through the lift.
                // A new draw never duplicates the tail of a previous deck on this floor.
                var batch=Enumerable.Range(1,FirstNewHall-1+HallCount)
                    .OrderBy(v=>used.Contains(v)).ThenBy(v=>order.Next());
                foreach(int v in batch) hallDeck.Enqueue(v);
                if(used.Count==FirstNewHall-1+HallCount) used.Clear();
            }
            int pick=hallDeck.Dequeue();
            used.Add(pick);
            plan[i].pattern=pick;
        }
    }

    void CutHall(Vector2Int o,int design,int[] bottom) {
        void Pit(int x,int y,int w,int h)=>pits.Add(new RectInt(o.x+x,o.y+y,w,h));
        void Walk(int x,int y,int w,int h)=>bridges.Add(new RectInt(o.x+x,o.y+y,w,h));
        int left=bottom[0]-44,mid=bottom[1]-44,right=bottom[2]-44;
        switch(design) {
            case 0: // Two long moats, one raised platform in the middle.
                Pit(76,64,46,left-64);Pit(358,64,46,right-64);
                break;
            case 1: // Offset ford, with the tall island on the east.
                int ford=(mid+58)/2-15;
                Pit(168,58,136,ford-58);Walk(168,ford,136,30);
                Pit(168,ford+30,136,mid-ford-30);
                Pit(357,76,45,right-76);
                break;
            case 2: // A long transverse trench with two footbridges.
                Pit(54,73,71,54);Walk(125,73,32,54);
                Pit(157,73,166,54);Walk(323,73,32,54);Pit(355,73,71,54);
                break;
            case 3: // Split islands, with a north-south shortcut.
                Pit(57,62,69,26);Pit(57,left-22,69,22);
                Pit(354,62,69,26);Pit(354,right-22,69,22);
                Pit(201,85,78,mid-85);
                break;
            case 4: // Stair-step slalom between three corners.
                Pit(62,left-45,72,45);Pit(202,60,76,46);Pit(346,right-45,72,45);
                break;
            case 5: // Long central island with east and west bridges.
                int low=Math.Min(mid,Math.Min(left,right));
                Pit(76,60,80,low-60);Walk(156,60,36,low-60);
                Pit(192,60,96,26);Pit(192,low-26,96,26);
                Walk(288,60,36,low-60);Pit(324,60,80,low-60);
                break;
            case 6: // Narrow canal running across the hall, with a central pier.
                Pit(68,62,151,35);Walk(219,62,42,35);Pit(261,62,151,35);
                Pit(168,124,144,Math.Max(20,mid-124));
                break;
            case 7: // Two trenches with a sheltered central lane.
                Pit(98,66,100,62);Pit(282,66,100,62);
                break;
            case 8: // A box of four short channels, split by a crosswalk.
                Pit(87,58,133,26);Pit(260,58,133,26);
                Pit(87,115,133,23);Pit(260,115,133,23);
                Walk(220,58,40,26);Walk(220,115,40,23);
                break;
        }
    }
}
