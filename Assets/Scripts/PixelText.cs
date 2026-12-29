using UnityEngine;

public partial class Abdrogalik {
    // Each cell is 5 pixels wide plus one blank column, with one row for descenders.
    const string InterfaceGlyphs="АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюяABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,:;!?«»/+-–—×%·№…()";
    Texture2D interfaceFont;

    static string[] WrapText(string text,int columns) {
        var lines=new System.Collections.Generic.List<string>();
        while(text.Length>columns) {
            int space=text.LastIndexOf(' ',columns);
            if(space<=0) break;
            // Balance the last two lines and keep short prepositions with the next word.
            if(text.Length<=columns*2+1) {
                int best=int.MaxValue;
                for(int i=space;i>=text.Length-columns-1;i--) {
                    if(text[i]!=' ') continue;
                    int score=Mathf.Abs(2*i+1-text.Length);
                    if(i>=2 && text[i-2]==' ') score+=6;
                    if(score<best) { best=score;space=i; }
                }
            }
            lines.Add(text.Substring(0,space));
            text=text.Substring(space+1).TrimStart();
        }
        lines.Add(text);
        return lines.ToArray();
    }

    void PixelLines(Rect area,string[] lines,float s,Color ink,int size=8) {
        float lineHeight=(size+3)*s;
        var line=new Rect(area.x,area.center.y-lineHeight*lines.Length/2,area.width,lineHeight);
        foreach(string text in lines) {
            PixelText(line,text,size*s,ink);
            line.y+=lineHeight;
        }
    }

    void PixelText(Rect area,string label,float size,Color ink,bool center=true,bool right=false) {
        if(string.IsNullOrEmpty(label)) return;
        if(!interfaceFont) interfaceFont=Resources.Load<Texture2D>("InterfaceFont");
        float target=Mathf.Min(area.height/8,Mathf.Max(1,Mathf.Round(size/8)));
        float pixel=Mathf.Min(area.width/(label.Length*6-1),target);
        if(pixel>=1) pixel=Mathf.Floor(pixel);
        float advance=6*pixel, glyph=5*pixel;
        // Fit long labels in a compact window without halving their height. Whole
        // pixel glyph widths keep the columns aligned on the point-filtered sheet.
        if(pixel==1 && target>=2 && area.width>=9*label.Length-1) {
            pixel=2;
            advance=Mathf.Min(12,Mathf.Floor((area.width+1)/label.Length));
            glyph=Mathf.Min(10,advance-1);
        }
        float width=(label.Length-1)*advance+glyph;
        float x=Mathf.Round(right?area.xMax-width:center?area.center.x-width/2:area.x);
        float y=Mathf.Round(area.center.y-3.5f*pixel);
        var saved=PixelCanvas.color;
        PixelCanvas.color=ink;
        foreach(char c in label) {
            if(c!=' ') {
                int index=InterfaceGlyphs.IndexOf(c);
                if(index<0) index=InterfaceGlyphs.IndexOf('?');
                var uv=new Rect(6f*index/interfaceFont.width,0,5f/interfaceFont.width,1);
                PixelCanvas.DrawTextureWithTexCoords(new Rect(x,y,glyph,8*pixel),interfaceFont,uv);
            }
            x+=advance;
        }
        PixelCanvas.color=saved;
    }
}
