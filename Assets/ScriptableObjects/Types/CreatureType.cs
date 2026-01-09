using UnityEngine;

[CreateAssetMenu(fileName = "CreatureType", menuName = "Creatures/Create new Type")]
public class CreatureType : ScriptableObject
{
    public string typeName;
    public Color typeColor;
}
