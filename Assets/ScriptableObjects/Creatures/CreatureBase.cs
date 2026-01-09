using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Creatures", menuName = "Creatures/Create new Creature")]
public class CreatureBase : ScriptableObject
{
    public string creatureSpecies;
    public string creatureDescription;
    public int creatureID;

    public CreatureType[] Types;

    public string ability;
    public string abilityDescription;

    public List<MoveBase> natMovePool;
    public List<MoveBase> uploadMovePool;

    // These are subject to change as we iron out game mechanics, using pokemon stats for now
    [System.Serializable]
    public struct BaseStats {
        public int hpBase;
        public int mAttBase;
        public int mDefBase;
        public int rAttBase;
        public int rDefBase;
        public int speedBase;
    }

    public BaseStats baseStats;

    public bool ContainsType(CreatureType type) {
        foreach (CreatureType curType in Types) {
            if (curType == type) {
                return true;
            }
        }
        return false;
    }
}
