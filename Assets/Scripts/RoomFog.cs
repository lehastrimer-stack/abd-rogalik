using UnityEngine;

public partial class Abdrogalik {
    const int FogStep=8, FogMargin=80;
    const float RevealDuration=.55f;
    Material roomFog;
    Texture2D visibilityMap;
    Color32[] visibility;
    int fogWidth,fogHeight;
    bool fogDirty;
    float revealTime;
    Vector2 revealOrigin;

    void ResetRoomFog() {
        fogWidth=(mapWidth+2*FogMargin+FogStep-1)/FogStep;
        fogHeight=(mapHeight+2*FogMargin+FogStep-1)/FogStep;
        visibility=new Color32[fogWidth*fogHeight];
        revealTime=RevealDuration;
        MapRoom(entryRoom);
    }

    // One texel per eight world pixels. R keeps the light before entry, G the
    // explored area after entry. Only the advancing edge changes each frame.
    void Illuminate(RectInt area,Vector2 from,Vector2 to) {
        const int fade=40;
        int left=area.x-10, right=area.xMax+10;
        int top=area.y-(UsesTemplates?56:32), bottom=area.yMax+10;
        var axis=to-from;
        float lengthSquared=axis.sqrMagnitude;
        if(lengthSquared>0) axis/=lengthSquared;
        int x0=Mathf.Max(0,(left-fade+FogMargin)/FogStep);
        int y0=Mathf.Max(0,(top-fade+FogMargin)/FogStep);
        int x1=Mathf.Min(fogWidth,(right+fade+FogMargin)/FogStep+1);
        int y1=Mathf.Min(fogHeight,(bottom+fade+FogMargin)/FogStep+1);
        for(int y=y0;y<y1;y++) for(int x=x0;x<x1;x++) {
            int px=x*FogStep+FogStep/2-FogMargin,py=y*FogStep+FogStep/2-FogMargin;
            int dx=Mathf.Max(0,Mathf.Max(left-px,px-right));
            int dy=Mathf.Max(0,Mathf.Max(top-py,py-bottom));
            float light=1-Mathf.SmoothStep(0,1,Mathf.Sqrt(dx*dx+dy*dy)/fade);
            if(lengthSquared>0) {
                float t=(px-from.x)*axis.x+(py-from.y)*axis.y;
                light*=1-.69f*Mathf.SmoothStep(0,1,t);
            }
            int index=y*fogWidth+x;
            visibility[index].g=(byte)Mathf.Max(visibility[index].g,Mathf.RoundToInt(255*light));
        }
    }

    void MapRoom(int i) {
        for(int p=0;p<visibility.Length;p++) visibility[p].r=visibility[p].g;
        foreach(var floorArea in decking)
            if(InRoom(floorArea,i)) Illuminate(floorArea,default,default);
        for(int k=0;k<doors[i].Length;k++) {
            int j=plan[i].links[k];
            if(plan[j].hidden) continue;
            var a=doors[i][k];
            var b=doors[j][plan[j].links.IndexOf(i)];
            var start=Vector2Int.Min(a.min,b.min);
            var end=Vector2Int.Max(a.max,b.max);
            Illuminate(new RectInt(start,end-start),a.center,plan[j].visited?a.center:b.center);
        }
        fogDirty=true;
    }

    void DrawRoomFog(float s) {
        if(!roomFog) roomFog=new Material(Resources.Load<Shader>("RoomFog"));
        roomFog.SetFloat("_Ambient",UsesTemplates?.81f:.65f);
        BindLighting();
        if(fogDirty) {
            if(!visibilityMap || visibilityMap.width!=fogWidth || visibilityMap.height!=fogHeight) {
                if(visibilityMap) Destroy(visibilityMap);
                visibilityMap=new Texture2D(fogWidth,fogHeight,TextureFormat.RGBA32,false,true) {
                    filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
                };
            }
            visibilityMap.SetPixels32(visibility);
            visibilityMap.Apply(false);
            fogDirty=false;
        }
        roomFog.SetVector("_View",new Vector4(CameraX,CameraY-34,ViewWidth,ViewHeight));
        roomFog.SetVector("_Map",new Vector4(FogMargin,FogMargin,1f/(fogWidth*FogStep),1f/(fogHeight*FogStep)));
        roomFog.SetVector("_Reveal",new Vector4(revealOrigin.x,revealOrigin.y,Mathf.Clamp01(revealTime/RevealDuration),0));
        roomFog.SetVector("_Hero",new Vector4((float)hero.x,(float)hero.y-14,0,0));
        roomFog.SetVector("_Travel",new Vector4((float)hero.x,(float)hero.y,
            Teleporting?travelTime:-1,TravelCut));
        Graphics.DrawTexture(new Rect(0,0,ViewWidth*s,ViewHeight*s),visibilityMap,roomFog);
    }
}
