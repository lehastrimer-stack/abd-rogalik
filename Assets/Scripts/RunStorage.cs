using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Xml;
using UnityEngine;

public partial class Abdrogalik {
    const int SaveVersion=1, MaxSaveBytes=8*1024*1024;
    const float SaveInterval=30;
    string savePath;
    int layoutSeed;
    float nextSave;
    RunState menuSave;
    static RunState continueInBath;
    static string saveNotice;
    bool HasRun=>hero!=null || menuSave!=null;

    // Fixed contract and known types only. Preserve references so hit lists, heals,
    // attached projectiles and enemies still point to the same objects after loading.
    static readonly DataContractSerializer RunCodec=new(typeof(RunState),new DataContractSerializerSettings {
        PreserveObjectReferences=true, MaxItemsInObjectGraph=500000,
        KnownTypes=new[]{typeof(Bullet),typeof(PendingHit),typeof(Round),typeof(Field),typeof(Vent),typeof(Missile)}
    });

    void InitSaves() {
        var args=Environment.GetCommandLineArgs();
        if(Application.isBatchMode && args.Contains("--test-save")) {
            savePath=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","SaveTests","run.sav"));
        } else {
            if(sandboxRun || args.Any(a=>a.StartsWith("--preview-") ||
               a.StartsWith("--test") || a is "--concert" or "--sample" or "--apartment-tour")) return;
            string slot=args.Contains("--industrial")?"run-industrial": "run";
            savePath=Path.Combine(Application.persistentDataPath,slot+(Application.isEditor?"-editor.sav":".sav"));
        }
        if(village) RefreshSave();
    }

    static RunState ReadSave(string path) {
        if(!File.Exists(path)) return null;
        try {
            long length=new FileInfo(path).Length;
            if(length<40 || length>MaxSaveBytes) throw new InvalidDataException("Invalid size");
            byte[] data=File.ReadAllBytes(path);
            int count=data.Length-32;
            using var sha=SHA256.Create();
            if(BitConverter.ToInt32(data,0)!=SaveVersion ||
               !sha.ComputeHash(data,0,count).SequenceEqual(data.Skip(count)))
                throw new InvalidDataException("Invalid version or damaged file");
            var limits=new XmlDictionaryReaderQuotas {
                MaxDepth=128,MaxArrayLength=100000,MaxStringContentLength=65536
            };
            using var reader=XmlDictionaryReader.CreateBinaryReader(data,4,count-4,limits);
            var s=(RunState)RunCodec.ReadObject(reader);
            if(s?.hero==null || s.hero.hp<=0 || (!s.yard && (s.rooms==null || s.random==null)))
                throw new InvalidDataException("Incomplete save");
            return s;
        } catch(Exception e) {
            Debug.LogWarning($"Cannot read {Path.GetFileName(path)}: {e.Message}");
            return null;
        }
    }

    bool recoveredBackup;
    void RefreshSave() {
        if(savePath==null) return;
        menuSave=ReadSave(savePath);
        if(menuSave==null) {
            menuSave=ReadSave(savePath+".bak");
            if(menuSave!=null) menuSave.fromBackup=true;
            if(menuSave!=null) saveNotice="Загружена резервная копия";
            else if(File.Exists(savePath) || File.Exists(savePath+".bak"))
                saveNotice="Сохранение повреждено или несовместимо";
        }
    }

    void ForgetRun() {
        menuSave=null;
        saveNotice=null;
        recoveredBackup=false;
        if(savePath==null) return;
        try {
            if(File.Exists(savePath+".bak")) File.Delete(savePath+".bak");
            if(File.Exists(savePath)) File.Delete(savePath);
        } catch(Exception e) { Debug.LogWarning("Cannot remove completed run: "+e.Message); }
    }

    void SaveRun() {
        if(savePath==null || loading || hero==null || hero.hp<=0 ||
           mode is Mode.Menu or Mode.Pick or Mode.Dead or Mode.Win) return;
        nextSave=Time.realtimeSinceStartup+SaveInterval;
        try {
            using var data=new MemoryStream();
            data.Write(BitConverter.GetBytes(SaveVersion),0,4);
            using(var writer=XmlDictionaryWriter.CreateBinaryWriter(data,null,null,false))
                RunCodec.WriteObject(writer,CaptureRun());
            if(data.Length+32>MaxSaveBytes) throw new InvalidDataException("Run too large");
            using var sha=SHA256.Create();
            byte[] digest=sha.ComputeHash(data.GetBuffer(),0,(int)data.Length);
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            string temp=savePath+".tmp";
            using(var file=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None)) {
                file.Write(data.GetBuffer(),0,(int)data.Length);
                file.Write(digest,0,digest.Length);
                file.Flush(true);
            }
            if(File.Exists(savePath)) File.Replace(temp,savePath,recoveredBackup?null:savePath+".bak");
            else File.Move(temp,savePath);
            recoveredBackup=false;
            saveNotice=null;
        } catch(Exception e) {
            saveNotice="Не удалось сохранить забег";
            Debug.LogError("Cannot save run: "+e);
        }
    }

    void ContinueRun() {
        if(menuSave==null) { ResumeGame();return; }
        var state=menuSave;
        menuSave=null;
        if(state.yard) RestoreRun(state);
        else {
            continueInBath=state;
            LoadLocation("Bath");
        }
    }

    bool RestoreOnArrival() {
        if(continueInBath==null) return false;
        var state=continueInBath;
        continueInBath=null;
        try { RestoreRun(state); }
        catch(Exception e) {
            Debug.LogWarning("Cannot resume floor: "+e);
            saveNotice="Не удалось восстановить этаж";
            // A partially generated room must never replace a good save.
            savePath=null;
            LoadLocation("Village");
            returningToYard=false;
        }
        return true;
    }

    void AutoSave() {
        if(savePath!=null && (mode==Mode.Play || mode==Mode.Yard) && Time.realtimeSinceStartup>=nextSave)
            SaveRun();
    }
    void OnApplicationQuit() => SaveRun();
    void OnApplicationPause(bool paused) { if(paused) SaveRun(); }

    void DrawSaveNotice() {
        if(saveNotice==null || !MenuVisible) return;
        float s=Mathf.Max(1,Mathf.Floor(Mathf.Min(Screen.width/270f,Screen.height/220f)));
        var area=new Rect(Screen.width*.5f-116*s,Screen.height-16*s,232*s,14*s);
        PixelCanvas.Fill(area,new Color32(27,16,12,240));
        PixelText(area,saveNotice,8*s,devGold);
    }
}
