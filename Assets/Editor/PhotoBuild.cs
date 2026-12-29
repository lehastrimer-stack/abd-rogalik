using UnityEngine;
using UnityEditor;
using System.Linq;
public class PhotoBuild {
    public static void Run(){
        var sprites=new[]{"Props","Wall","Floor"}.SelectMany(n=>AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Entry"+n+".png")).OfType<Sprite>().ToDictionary(s=>s.name);
        var root=new GameObject("Предбанник");
        void Add(string id,string name,int x,int y,int w,int h,bool rotate=false,bool? floor=null){
            var obj=new GameObject(name);
            var t=obj.transform;
            t.SetParent(root.transform,false);
            var sr=obj.AddComponent<SpriteRenderer>();
            sr.sprite=sprites[id];
            sr.sortingOrder=t.GetSiblingIndex();
            var size=sr.sprite.bounds.size;
            t.localPosition=new Vector3(x+w*.5f-240,135-y-h*.5f,0);
            t.localScale=new Vector3((rotate?h:w)/size.x,(rotate?w:h)/size.y,1);
            if(rotate)t.localRotation=Quaternion.Euler(0,0,90);
            if(floor.HasValue){
                var col=obj.AddComponent<BoxCollider>();
                col.size=new Vector3(size.x,size.y,1);
                col.isTrigger=floor.Value;
            }
        }
        Add("Floor","Пол",129,115,220,75,false,true);
        Add("Path","Проход",349,126,220,18,false,true);
        Add("Wall","Сруб",123,66,232,49);
        Add("Beam","Нижняя стена",124,190,232,9);
        Add("Beam","Левая стена",120,66,9,132,true);
        Add("Beam","Правая верхняя стена",349,66,9,60,true);
        Add("Beam","Правая нижняя стена",349,144,9,54,true);
        foreach(int x in new[]{119,348})foreach(int y in new[]{64,188})Add("Post","Стойка",x,y,12,12);
        foreach(int y in new[]{114,144})Add("Post","Косяк",348,y,12,12);
        Add("Door","Дверь",142,64,36,52);
        Add("Bench","Лавка",186,96,44,22,false,false);
        Add("Whisks","Веники",249,77,26,30);
        Add("Lamp","Фонарь",309,76,17,32);
        Add("Logs","Дровница",129,160,29,31,false,false);
        var prefab=PrefabUtility.SaveAsPrefabAsset(root,"Assets/Rooms/Entry.prefab");
        Debug.Log("ROOTID "+AssetDatabase.GetAssetPath(prefab));
        Object.DestroyImmediate(root);
    }
}
