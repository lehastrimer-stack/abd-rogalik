using UnityEngine;

// A batch player has a graphics device but no IMGUI repaint events. Send the same
// texture rectangles to the active RenderTexture when taking offscreen test frames.
static class PixelCanvas {
    public static bool offscreen;
    static Color tint=Color.white;
    public static Color color {
        get=>offscreen?tint:GUI.color;
        set { if(offscreen) tint=value; else GUI.color=value; }
    }
    public static Matrix4x4 matrix {
        get=>offscreen?GL.modelview:GUI.matrix;
        set { if(offscreen) GL.modelview=value; else GUI.matrix=value; }
    }
    public static void RotateAroundPivot(float angle,Vector2 center) {
        if(!offscreen) { GUIUtility.RotateAroundPivot(angle,center);return; }
        // Keep the group's screen offset when rotating the first icon in a panel.
        GL.modelview=GL.modelview*Matrix4x4.TRS(center,Quaternion.Euler(0,0,angle),Vector3.one)*Matrix4x4.Translate(-center);
    }
    public static void BeginGroup(Rect bounds) {
        if(!offscreen) { GUI.BeginGroup(bounds);return; }
        GL.PushMatrix();
        GL.modelview=GL.modelview*Matrix4x4.Translate(bounds.position);
    }
    public static void EndGroup() {
        if(offscreen) GL.PopMatrix(); else GUI.EndGroup();
    }
    public static void DrawTexture(Rect rect,Texture art) {
        if(offscreen) DrawTextureWithTexCoords(rect,art,new Rect(0,0,1,1));
        else GUI.DrawTexture(rect,art);
    }
    public static void DrawTextureWithTexCoords(Rect rect,Texture art,Rect uv,bool alpha=true) {
        if(offscreen) Graphics.DrawTexture(rect,art,uv,0,0,0,0,tint*.5f);
        else GUI.DrawTextureWithTexCoords(rect,art,uv,alpha);
    }
    public static void Fill(Rect rect,Color ink) {
        if(offscreen) Graphics.DrawTexture(rect,Texture2D.whiteTexture,new Rect(0,0,1,1),0,0,0,0,ink*.5f);
        else if(Event.current.type==EventType.Repaint)
            GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,ink,0,0);
    }
}
