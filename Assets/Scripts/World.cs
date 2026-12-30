using UnityEngine;

public partial class Abdrogalik {
    const float root2=1.41421356f;
    static Vector3 Ground(float x,float y) => new Vector3(x,0,-y*root2);

    [SerializeField] Transform village,dungeon,yardSpawn,runSpawn;
    [SerializeField] RoomSlot[] slots;
    [SerializeField] LevelPart[] corridors;
    [SerializeField,Tooltip("Генерировать маршрут и комнаты при каждом забеге. Отключите для запуска раскладки из сцены.")]
    bool randomizeRooms=true;

    float scale=>Mathf.Min(Screen.width/480f,Screen.height/338f);
    int HudWidth=>ViewWidth;
    int HudHeight=>ViewHeight;
    int HudX=>ExtraX;
    int HudY=>ExtraY;
    Vector2 offset => new Vector2((Screen.width-480*scale)/2,(Screen.height-338*scale)/2);

    // The world expands around the original 480 x 338 UI and aiming origin.
    int ViewWidth=480,ViewHeight=338;
    int ExtraX => (ViewWidth-480)/2;
    int ExtraY => (ViewHeight-338)/2;
    void ResizeWorld(float width,float height) {
        float zoom=Mathf.Min(width/480,height/338);
        if(zoom<=0) return;
        int w=Mathf.Max(240,Mathf.CeilToInt(width/(2*zoom)));
        int h=Mathf.Max(169,Mathf.CeilToInt(height/(2*zoom)));
        if(ViewWidth==2*w && ViewHeight==2*h) return;
        ViewWidth=2*w; ViewHeight=2*h;
        radiance=new Color32[w*h];
        if(lightField) lightField.Reinitialize(w,h);
    }

    void Awake() {
        InitControls();
        InitSound();
        InitSaves();
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=PlayerPrefs.GetInt(FrameRateKey,120);
        if(!village) {
            fadeRemaining=enteringBath?1:0;
            enteringBath=false;
            if(RestoreOnArrival()) return;
            StartRun(devDestination switch {
                IndustrialId=>Location.Industrial,ApartmentId=>Location.Apartment,_=>Location.Bath
            });
            ApplyDeveloperStart();
            return;
        }
        if(returningToYard) OpenYard();
        else {
            Change(Mode.Menu);
            if(menuSave!=null) ShowMainPage(1);
        }
        returningToYard=false;
    }
}
