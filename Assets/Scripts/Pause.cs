using UnityEngine;

public partial class Abdrogalik {
    const string PauseGlyphs="АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ0126/";
    const int PauseBuildIndex=1;
    static readonly string[] bathPause={"ПРОДОЛЖИТЬ","МОИ УЛУЧШЕНИЯ","НАСТРОЙКИ","БЕСТИАРИЙ","НАЧАТЬ ЗАНОВО","ВЕРНУТЬСЯ ВО ДВОР","ГЛАВНОЕ МЕНЮ","ВЫЙТИ ИЗ ИГРЫ"};
    static readonly string[] yardPause={"ПРОДОЛЖИТЬ","НАСТРОЙКИ","БЕСТИАРИЙ","НАЧАТЬ ЗАНОВО","ГЛАВНОЕ МЕНЮ","ВЫЙТИ ИЗ ИГРЫ"};
    string[] PauseItems=>village?yardPause:bathPause;
    int pauseChoice;
    Texture2D pauseFrame,pauseFont;

    void ActivatePause(int index) {
        if(menuPage==MenuPage.Main) {
            if(index==0) { ResumeGame(); return; }
            if(!village && index==PauseBuildIndex) { OpenBuild(); return; }
            pauseChoice=index;
            int settings=village?1:2;
            if(index==settings+1) {OpenBook();return;}
            menuPage=index==settings?MenuPage.Settings:index==settings+2?MenuPage.Restart:
                index==ItemCount-1?MenuPage.Quit:index==ItemCount-2?MenuPage.Title:MenuPage.Yard;
            menuIndex=menuPage==MenuPage.Settings?0:1;
            return;
        }
        if(index==1) { ShowMainPage(pauseChoice);return; }
        switch(menuPage) {
            case MenuPage.Restart:
                if(village) { ForgetRun(); hero=null; OpenYard(); }
                else StartRun(startedInApartment);
                break;
            case MenuPage.Yard: LoadLocation("Village");break;
            case MenuPage.Title:
                if(village) { SaveRun(); RefreshSave(); hero=null;Change(Mode.Menu);ShowMainPage(0); }
                else { LoadLocation("Village");returningToYard=false; }
                break;
            case MenuPage.Quit: Application.Quit();break;
        }
    }

    float PauseScale {
        get {
            float s=Mathf.Min(Screen.width/256f,Screen.height/218f);
            return s<1?s:Mathf.Floor(s);
        }
    }
    Rect PauseRect(int i) {
        float s=PauseScale;
        float spacing=ItemCount>6?9:12;
        float y=Screen.height*.5f+(-6+(i-(ItemCount-1)*.5f)*spacing+(ItemCount==2?9:0))*s;
        return new Rect(Screen.width*.5f-57*s,y-spacing*.5f*s,114*s,spacing*s);
    }
    void DrawPause() {
        if(!pauseFrame) pauseFrame=Resources.Load<Texture2D>("BathPause");
        if(!pauseFont) pauseFont=Resources.Load<Texture2D>("PauseFont");
        float s=PauseScale;
        GL.Clear(true,true,Color.black);
        Graphics.DrawTexture(new Rect((Screen.width-256*s)/2,(Screen.height-218*s)/2,256*s,218*s),pauseFrame);
        void Line(string label,float y,bool selected) {
            int length=0;
            foreach(char c in label) length+=c==' '?4:6;
            float x=Mathf.Round((Screen.width-(length-1)*s)/2);
            y=Mathf.Round(y-3.5f*s);
            byte tint=selected?(byte)128:(byte)77;
            var color=new Color32(tint,tint,tint,128);
            foreach(char c in label) {
                if(c==' ') { x+=4*s;continue; }
                int glyph=PauseGlyphs.IndexOf(c);
                var uv=new Rect(6f*glyph/pauseFont.width,0,6f/pauseFont.width,1);
                Graphics.DrawTexture(new Rect(x,y,6*s,8*s),pauseFont,uv,0,0,0,0,color,null);
                x+=6*s;
            }
            if(selected) {
                float cx=Screen.width*.5f;
                for(int j=0;j<3;j++) {
                    int d=57-j;
                    Graphics.DrawTexture(new Rect(cx-d*s,y+(1+j)*s,s,(5-j*2)*s),Texture2D.whiteTexture);
                    Graphics.DrawTexture(new Rect(cx+(d-1)*s,y+(1+j)*s,s,(5-j*2)*s),Texture2D.whiteTexture);
                }
            }
        }
        if(ItemCount==2) Line(PauseItems[pauseChoice],Screen.height*.5f-21*s,false);
        for(int i=0;i<ItemCount;i++) Line(ItemText(i),PauseRect(i).center.y,i==menuIndex);
    }
}
