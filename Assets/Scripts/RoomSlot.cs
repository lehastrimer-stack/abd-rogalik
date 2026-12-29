using UnityEngine;

public sealed class RoomSlot : MonoBehaviour {
    public GameObject[] variants;
    public LevelPart gate;
    public GameObject east, west, north, south;
    public int Selected => System.Array.FindIndex(variants,v=>v && v.activeSelf);
    public void Show(int index) {
        for(int i=0;i<variants.Length;i++)
            if(variants[i]) variants[i].SetActive(i==index);
    }

}
