using UnityEngine;

public partial class Abdrogalik {
    int windowWidth=960,windowHeight=676;
    const string FrameRateKey="Menu.FrameRate";
    const string Glyphs="АВГДЕЗИЙКЛМНОПРСТУХЫЬЯЭ0126:/ЖЧ";
    static readonly string[] mainItems={"НОВАЯ ИГРА","ПРОДОЛЖИТЬ","НАСТРОЙКИ","ВЫХОД"};
    static bool returningToYard;
    enum MenuPage { Main, Settings, Bindings, Bestiary, Restart, Yard, Title, Quit }
    MenuPage menuPage;
    int menuIndex;
    Vector2 lastPointer;
    Texture2D field,title,letters;
    Material breeze;

    void OnDestroy() {
        if(breeze) Destroy(breeze);
        if(yardNight) Destroy(yardNight);
        if(roomFog) Destroy(roomFog);
        if(hitMaterial) Destroy(hitMaterial);
        if(visibilityMap) Destroy(visibilityMap);
        if(lightField) Destroy(lightField);
        if(minimap) Destroy(minimap);
        foreach(var art in weaponArt) if(art) Destroy(art);
        if(padMaterial) Destroy(padMaterial);
    }

    bool MenuVisible => mode==Mode.Menu || mode==Mode.Pause;
    int ItemCount => menuPage==MenuPage.Main?(mode==Mode.Pause?PauseItems.Length:4):menuPage==MenuPage.Settings?6:2;
    bool Available(int i) => menuPage!=MenuPage.Main || i!=1 || HasRun;

    string ItemText(int i) {
        if(mode==Mode.Pause && menuPage!=MenuPage.Settings) {
            if(menuPage==MenuPage.Main) return PauseItems[i];
            return i==0?"ПОДТВЕРДИТЬ":"НАЗАД";
        }
        if(menuPage==MenuPage.Main) return mainItems[i];
        if(menuPage==MenuPage.Restart) return i==0?"НАЧАТЬ ЗАНОВО":"НАЗАД";
        if(i==0) return Screen.fullScreen?"ПОЛНЫЙ ЭКРАН":"ОКНО";
        if(i==1) return Application.targetFrameRate==60?"60 КАДРОВ/С":"120 КАДРОВ/С";
        if(i==2) return soundOn?"ЗВУК ВКЛ":"ЗВУК ВЫКЛ";
        if(i==3) return "УПРАВЛЕНИЕ";
        if(i==4) return shakeEnabled?"ТРЯСКА ВКЛ":"ТРЯСКА ВЫКЛ";
        return "НАЗАД";
    }

    void ShowMainPage(int index) {
        menuPage=MenuPage.Main;
        menuIndex=index;
        lastPointer=Input.mousePosition;
    }

    void ResumeGame() {
        Change(village?Mode.Yard:Mode.Play);
    }

    void ActivateItem(int index) {
        if(!Available(index)) { Sound(Fx.Reject); return; }
        if(menuPage==MenuPage.Settings && index==2) { ToggleSound(); return; }
        bool back=menuPage!=MenuPage.Main && index==ItemCount-1;
        Sound(back?Fx.Back:Fx.Accept);
        if(menuPage==MenuPage.Settings) {
            if(index==0) {
                if(Screen.fullScreen) Screen.SetResolution(windowWidth,windowHeight,FullScreenMode.Windowed);
                else {
                    windowWidth=Screen.width;windowHeight=Screen.height;
                    Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
                }
            }
            else if(index==1) {
                Application.targetFrameRate=Application.targetFrameRate==60?120:60;
                PlayerPrefs.SetInt(FrameRateKey,Application.targetFrameRate);
                PlayerPrefs.Save();
            } else if(index==3) {
                menuPage=MenuPage.Bindings;
                settingsFocus=0;waitingForKey=-1;buildPointer=BuildPointer;
            } else if(index==4) {
                shakeEnabled=!shakeEnabled;shakeLeft=0;kickX=kickY=0;
                if(!sandboxRun) { PlayerPrefs.SetInt(ShakeKey,shakeEnabled?1:0); PlayerPrefs.Save(); }
            } else ShowMainPage(mode==Mode.Pause?pauseChoice:2);
            return;
        }
        if(mode==Mode.Pause) { ActivatePause(index); return; }
        if(menuPage==MenuPage.Restart && index==1) { ShowMainPage(0); return; }
        switch(index) {
            case 0:
                if(HasRun && menuPage==MenuPage.Main) {
                    menuPage=MenuPage.Restart;
                    menuIndex=1;
                } else if(village) {
                    if(HasRun) ForgetRun();
                    hero=null;
                    OpenYard();
                } else LoadLocation("Village");
                break;
            case 1: ContinueRun(); break;
            case 2: menuPage=MenuPage.Settings; menuIndex=0; break;
            case 3: Application.Quit(); break;
        }
    }

    void MoveSelection(int direction) {
        do {
            menuIndex=(menuIndex+direction+ItemCount)%ItemCount;
        } while(!Available(menuIndex));
        Sound(Fx.Focus,.62f);
    }

    Rect ItemRect(int i) {
        if(mode==Mode.Pause || menuPage==MenuPage.Settings) return PauseRect(i);
        float height=Screen.height*.08f;
        return new Rect(Screen.width*.60f,Screen.height*.655f+i*height,Screen.width*.35f,height);
    }

    void MenuInput() {
        if(menuPage==MenuPage.Bindings) {SettingsInput();return;}
        if(menuPage==MenuPage.Bestiary) {BookInput();return;}
        if(Input.GetKeyDown(KeyCode.Escape)) {
            if(menuPage!=MenuPage.Main || hero!=null) Sound(Fx.Back);
            if(menuPage!=MenuPage.Main) ShowMainPage(mode==Mode.Pause?pauseChoice:menuPage==MenuPage.Settings?2:0);
            else if(hero!=null) ResumeGame();
            return;
        }
        if(mode==Mode.Pause && menuPage==MenuPage.Main && (int)Bound(KeyCode.B)<(int)KeyCode.Mouse0 && Input.GetKeyDown(Bound(KeyCode.B))) {
            Press(KeyCode.B);
            return;
        }
        Vector2 pointer=Input.mousePosition;
        bool click=Input.GetMouseButtonDown(0);
        if(pointer!=lastPointer || click) {
            lastPointer=pointer;
            pointer.y=Screen.height-pointer.y;
            for(int i=0;i<ItemCount;i++) {
                if(!Available(i) || !ItemRect(i).Contains(pointer)) continue;
                if(i!=menuIndex && !click) Sound(Fx.Focus,.62f);
                menuIndex=i;
                if(click) { ActivateItem(i); return; }
                break;
            }
        }
        if(Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) MoveSelection(-1);
        if(Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) MoveSelection(1);
        if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
           Input.GetKeyDown(KeyCode.Space)) ActivateItem(menuIndex);
    }

    void OnGUI() {
        if(nativePreview && liveFrame!=null && Event.current.type==EventType.Repaint) {
            try { immediateRepaint=true; CaptureFrame("Player",liveFrame);liveFrame=null; }
            catch(System.Exception e) { Debug.LogException(e);Application.Quit(1); }
            finally { immediateRepaint=false; }
            return;
        }
        if(showcase) return;
        if(previewDeveloper && Event.current.type==EventType.Repaint) CaptureDeveloperPanel();
        else DrawInterface();
    }

    void DrawInterface() {
        if(Event.current.type==EventType.Repaint) {
            DrawGame();
            DrawSaveNotice();
        }
        if(devOpen) DrawDeveloperPanel();
        else if(mode==Mode.Play && Event.current.type==EventType.Repaint) DrawDeveloperHud();
    }

    void DrawGame() {
        if(MenuVisible && menuPage==MenuPage.Bindings) { DrawBindings();return; }
        if(MenuVisible && menuPage==MenuPage.Bestiary) { DrawBook();return; }
        if(mode==Mode.Pause || mode==Mode.Menu && menuPage==MenuPage.Settings) { DrawPause(); return; }
        if(!MenuVisible) {
            var screen=new Rect(0,0,Screen.width,Screen.height);
            if(village) DrawYard(Screen.width,Screen.height);
            else DrawBath(screen);
            if(FadeAlpha>0) PixelCanvas.Fill(screen,new Color(0,0,0,FadeAlpha));
            return;
        }
        if(!field) field=Resources.Load<Texture2D>("FactoryField");
        if(!title) title=Resources.Load<Texture2D>("Title");
        if(!letters) letters=Resources.Load<Texture2D>("MenuLetters");
        if(!breeze) breeze=new Material(Resources.Load<Shader>("FactoryWind"));
        breeze.SetFloat("_Seconds",Mathf.Floor(Time.unscaledTime*18)/18);
        float zoom=Mathf.Max((float)Screen.width/field.width,(float)Screen.height/field.height);
        float w=field.width*zoom,h=field.height*zoom;
        Graphics.DrawTexture(new Rect((Screen.width-w)/2,(Screen.height-h)*.63f,w,h),field,breeze);
        int size=Mathf.Max(1,Mathf.RoundToInt(Mathf.Min(Screen.width/160f,Screen.height/90f)));
        var saved=PixelCanvas.color;
        PixelCanvas.color=new Color(1,.92f,.51f,1);
        PixelCanvas.DrawTexture(new Rect(Mathf.Round(Screen.width*.05f),Mathf.Round(Screen.height*.105f),
            title.width*size,title.height*size),title);
        int pixel=Mathf.Max(1,Mathf.FloorToInt(Mathf.Min(Screen.width/310f,Screen.height/170f)));
        for(int i=0;i<ItemCount;i++) {
            Rect rect=ItemRect(i);
            PixelCanvas.color=!Available(i)?new Color32(95,109,106,255):
                i==menuIndex?devGold:new Color32(184,200,187,255);
            string label=ItemText(i);
            int x=Mathf.RoundToInt(rect.xMax);
            int y=Mathf.RoundToInt(rect.center.y-6.5f*pixel);
            for(int j=label.Length-1;j>=0;j--) {
                if(label[j]==' ') { x-=4*pixel; continue; }
                int glyph=Glyphs.IndexOf(label[j]);
                x-=8*pixel;
                PixelCanvas.DrawTextureWithTexCoords(new Rect(x,y,8*pixel,16*pixel),letters,
                    new Rect(glyph%16/16f,glyph<16?.5f:0,1/16f,.5f));
                x-=pixel;
            }
        }
        PixelCanvas.color=saved;
    }
}
