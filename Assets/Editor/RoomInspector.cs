using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RoomSlot))]
public sealed class RoomInspector : Editor {
    public override void OnInspectorGUI() {
        var slot=(RoomSlot)target;
        EditorGUILayout.LabelField("Вариант комнаты",EditorStyles.boldLabel);
        for(int i=0;i<slot.variants.Length;i++) {
            var variant=slot.variants[i];
            if(!variant) continue;
            using(new EditorGUI.DisabledScope(Application.isPlaying || slot.Selected==i)) {
                if(GUILayout.Button(variant.name)) {
                    foreach(var v in slot.variants) if(v) Undo.RecordObject(v,"Выбор комнаты");
                    slot.Show(i);
                    EditorUtility.SetDirty(slot);
                }
            }
        }
        DrawDefaultInspector();
    }
}
