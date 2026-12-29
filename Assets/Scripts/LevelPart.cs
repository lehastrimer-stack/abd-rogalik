using UnityEngine;

[SelectionBase]
public sealed class LevelPart : MonoBehaviour {
    public enum Kind { Floor, Wall, Prop, Gate, Enemy, Player, Merchant, Entrance, Water=9, Stove }
    // The numeric value is stored in the room prefabs.
    public enum EnemyType { Crouton, Hooch, Speaker = 2, GreenBag, BaconBag, Lemon, BlackCan, Runner, BaconXXL, OnionXXL, CheeseXXL, Sprat, Medic, Sunflower }
    public Kind kind;
    public EnemyType enemy;
    public bool IsProp => kind==Kind.Prop || kind==Kind.Stove || kind==Kind.Water;
}
