using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

static class LocationView {
    [MenuItem("abdrogalik/Показать двор")]
    static void Village() => Focus("Village","Деревня",new Vector3(240,0,-239),340);

    [MenuItem("abdrogalik/Показать баню")]
    static void Dungeon() => Focus("Bath","Баня",new Vector3(784,0,-427),950);

    static void Focus(string scene,string name,Vector3 center,float size) {
        if(EditorApplication.isPlaying) return;
        string path="Assets/Scenes/"+scene+".unity";
        if(EditorSceneManager.GetActiveScene().path!=path) {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(path);
        }
        var root=GameObject.Find("/"+name);
        Selection.activeGameObject=root;
        var view=EditorWindow.GetWindow<SceneView>();
        view.in2DMode=false;
        view.drawGizmos=true;
        view.LookAt(root.transform.position+center,Quaternion.Euler(45,0,0),size,true,true);
    }
}
