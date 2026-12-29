using System;
using UnityEngine;

public partial class Abdrogalik {
    const string BindKey="Controls.v1",ShakeKey="Screen.Impact";
    static readonly (KeyCode key,string title)[] bindings={
        (KeyCode.W,"Вверх"),(KeyCode.S,"Вниз"),(KeyCode.A,"Влево"),(KeyCode.D,"Вправо"),
        (KeyCode.Mouse0,"Атака"),(KeyCode.Mouse1,"Перекат"),(KeyCode.F,"Перезарядка"),
        (KeyCode.Space,"Первый приём"),(KeyCode.Q,"Второй приём"),(KeyCode.R,"Карбонара"),
        (KeyCode.E,"Взаимодействие"),(KeyCode.Tab,"Карта"),(KeyCode.B,"Мои улучшения"),
        (KeyCode.U,"Выбор карты"),(KeyCode.Z,"Пред. оружие"),(KeyCode.X,"След. оружие"),
        (KeyCode.Alpha1,"Оружие 1"),(KeyCode.Alpha2,"Оружие 2"),(KeyCode.Alpha3,"Оружие 3"),
        (KeyCode.Alpha4,"Оружие 4"),(KeyCode.Alpha5,"Оружие 5"),(KeyCode.Alpha6,"Оружие 6")
    };
    static readonly KeyCode[] allInputKeys=(KeyCode[])Enum.GetValues(typeof(KeyCode));
    readonly KeyCode[] physical=new KeyCode[bindings.Length];
    int waitingForKey=-1,settingsFocus;
    bool sandboxRun;
    static bool Bindable(KeyCode k) => k>KeyCode.None && k<KeyCode.JoystickButton0 &&
        k!=KeyCode.Escape && k!=KeyCode.F1 && k!=KeyCode.Return && k!=KeyCode.KeypadEnter &&
        k!=KeyCode.LeftWindows && k!=KeyCode.RightWindows && Enum.IsDefined(typeof(KeyCode),k);
    static string KeyLabel(KeyCode k) {
        if(k>=KeyCode.Alpha0 && k<=KeyCode.Alpha9) return (k-KeyCode.Alpha0).ToString();
        if(k>=KeyCode.Mouse3 && k<=KeyCode.Mouse6) return "М"+(k-KeyCode.Mouse0+1);
        return k switch {
            KeyCode.Mouse0=>"ЛКМ",KeyCode.Mouse1=>"ПКМ",KeyCode.Mouse2=>"СКМ",KeyCode.Space=>"ПРОБЕЛ",
            KeyCode.LeftShift=>"Л. SHIFT",KeyCode.RightShift=>"П. SHIFT",KeyCode.UpArrow=>"ВВЕРХ",
            KeyCode.DownArrow=>"ВНИЗ",KeyCode.LeftArrow=>"ВЛЕВО",KeyCode.RightArrow=>"ВПРАВО",
            KeyCode.LeftControl=>"Л. CTRL",KeyCode.RightControl=>"П. CTRL",KeyCode.LeftAlt=>"Л. ALT",
            KeyCode.RightAlt=>"П. ALT",KeyCode.BackQuote=>"Ё",_=>k.ToString().ToUpperInvariant()
        };
    }
    void InitControls() {
        nativePreview=Array.IndexOf(Environment.GetCommandLineArgs(),"--preview-live")>=0;
        sandboxRun=Application.isBatchMode || nativePreview || Array.IndexOf(Environment.GetCommandLineArgs(),"--test")>=0;
        shakeEnabled=sandboxRun || PlayerPrefs.GetInt(ShakeKey,1)!=0;
        LoadBindings(sandboxRun?"":PlayerPrefs.GetString(BindKey,""));
        ReadEncounters();
    }
    void LoadBindings(string raw) {
        var list=raw.Split(',');
        for(int i=0;i<bindings.Length;i++) physical[i]=bindings[i].key;
        if(list.Length!=bindings.Length) return;
        var loaded=new KeyCode[list.Length];
        for(int i=0;i<list.Length;i++) {
            if(!int.TryParse(list[i],out int code) || !Bindable((KeyCode)code) ||
               Array.IndexOf(loaded,(KeyCode)code)>=0) return;
            loaded[i]=(KeyCode)code;
        }
        loaded.CopyTo(physical,0);
    }
    string BindingSave()=>string.Join(",",Array.ConvertAll(physical,k=>((int)k).ToString()));
    void SaveBindings() {
        if(sandboxRun) return;
        PlayerPrefs.SetString(BindKey,BindingSave());
        PlayerPrefs.Save();
    }
    KeyCode Bound(KeyCode logical) {
        for(int i=0;i<bindings.Length;i++) if(bindings[i].key==logical) return physical[i];
        return logical;
    }
    void Bind(int slot,KeyCode k) {
        if(slot<0 || slot>=physical.Length || !Bindable(k)) return;
        int other=Array.IndexOf(physical,k);
        if(other>=0) physical[other]=physical[slot];
        physical[slot]=k;
        waitingForKey=-1;
        keys.Clear();
        SaveBindings();
        Sound(Fx.Accept);
    }

    static Rect BindingRect(int index)=>index<bindings.Length?
        new Rect(21+index/11*223,56+index%11*21,215,19):
        index==bindings.Length?new Rect(21,297,181,24):new Rect(338,297,121,24);
    void BackToSettings() {
        waitingForKey=-1;menuPage=MenuPage.Settings;menuIndex=3;
        lastPointer=Input.mousePosition;
        Sound(Fx.Back);
    }
    void SettingsInput() {
        if(waitingForKey>=0) {
            if(Input.GetKeyDown(KeyCode.Escape)) {waitingForKey=-1;Sound(Fx.Back);return;}
            if(!Input.anyKeyDown) return;
            foreach(var k in allInputKeys)
                if(k>KeyCode.None && k<KeyCode.JoystickButton0 && Input.GetKeyDown(k)) {
                    if(Bindable(k)) Bind(waitingForKey,k); else Sound(Fx.Reject);
                    return;
                }
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape)) { BackToSettings();return;}
        var p=BuildPointer;
        bool click=Input.GetMouseButtonDown(0);
        bool submit=Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
        int before=settingsFocus,n=bindings.Length;
        if(p!=buildPointer || click) {
            buildPointer=p;
            for(int i=0;i<n+2;i++) if(BindingRect(i).Contains(p)) {
                settingsFocus=i;submit|=click;break;
            }
        }
        if(Input.GetKeyDown(KeyCode.UpArrow)) settingsFocus=settingsFocus>=n?(settingsFocus==n?10:21):settingsFocus%11==0?n+settingsFocus/11:settingsFocus-1;
        if(Input.GetKeyDown(KeyCode.DownArrow)) settingsFocus=settingsFocus>=n?(settingsFocus==n?0:11):settingsFocus%11==10?n+settingsFocus/11:settingsFocus+1;
        if(Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.LeftArrow))
            settingsFocus=settingsFocus>=n?(settingsFocus==n?n+1:n):(settingsFocus+11)%n;
        if(before!=settingsFocus) Sound(Fx.Focus,.52f);
        if(!submit) return;
        if(settingsFocus==n+1) BackToSettings();
        else if(settingsFocus==n) {LoadBindings(""); SaveBindings();Sound(Fx.Back);}
        else { waitingForKey=settingsFocus;Sound(Fx.Accept); }
    }

    void PanelStart(float s,string header,string caption) {
        PixelCanvas.Fill(new Rect(0,0,Screen.width,Screen.height),new Color32(6,9,8,255));
        PixelCanvas.BeginGroup(new Rect(offset.x,offset.y,480*s,338*s));
        DevFill(new Rect(8*s,8*s,464*s,322*s),new Color32(126,104,68,255));
        DevFill(new Rect(9*s,9*s,462*s,320*s),new Color32(23,30,29,255));
        DevFill(new Rect(21*s,45*s,438*s,s),new Color32(82,89,77,255));
        PixelText(new Rect(22*s,16*s,275*s,23*s),header,14*s,devGold,false);
        PixelText(new Rect(295*s,18*s,162*s,19*s),caption,8*s,devMuted);
        for(int x=8;x<=472;x+=464) for(int y=8;y<=330;y+=322) {
            DevFill(new Rect((x-2)*s,(y-1)*s,5*s,3*s),devGold);
            DevFill(new Rect((x-1)*s,(y-2)*s,3*s,5*s),devGold);
        }
    }

    void DrawBindings() {
        float s=scale;
        PanelStart(s,"УПРАВЛЕНИЕ",waitingForKey>=0?"Новая клавиша…":"НАСТРОЙКИ");
        for(int i=0;i<bindings.Length+2;i++) {
            var a=BindingRect(i);
            Rect r=new(a.x*s,a.y*s,a.width*s,a.height*s);
            bool on=settingsFocus==i,wait=waitingForKey==i;
            var col=wait?devMint:on?devGold:new Color32(42,53,50,255);
            DevFill(r,col);
            if(i>=bindings.Length) {
                PixelText(r,i==bindings.Length?"По умолчанию":"Назад",8*s,on?devInk:Color.white);
                continue;
            }
            PixelText(new Rect(r.x+8*s,r.y,126*s,r.height),bindings[i].title,8*s,on?devInk:Color.white,false);
            var keyBox=new Rect(r.x+140*s,r.y+2*s,73*s,r.height-4*s);
            DevFill(keyBox,devInk);
            PixelText(keyBox,wait?"…":KeyLabel(physical[i]),8*s,wait?devMint:devGold);
        }
        PixelCanvas.EndGroup();
    }
}
