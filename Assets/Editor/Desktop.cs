using UnityEditor;
using UnityEngine;
using UnityEditor.Build.Reporting;
using System.IO;

public static class Desktop {
    static readonly string[] Scenes={"Assets/Scenes/Village.unity","Assets/Scenes/Bath.unity"};

    [MenuItem("abdrogalik/Build Windows")]
    public static void Build() {
        foreach(var scene in Scenes) if(!File.Exists(scene)) throw new FileNotFoundException(scene);
        EditorBuildSettings.scenes=System.Array.ConvertAll(Scenes,path=>new EditorBuildSettingsScene(path,true));
        PlayerSettings.productName="abdrogalik";
        PlayerSettings.companyName="Abdroglike";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=960;
        PlayerSettings.defaultScreenHeight=676;
        PlayerSettings.resizableWindow=true;
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(Scenes,"Build/Windows/abdrogalik.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Windows build failed");
        File.WriteAllText("Build/Windows/Industrial.cmd",
            "@echo off\r\ncd /d \"%~dp0\"\r\nstart \"\" \"abdrogalik.exe\" --industrial\r\n");
    }
}
