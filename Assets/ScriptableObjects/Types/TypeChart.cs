using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TypeChart", menuName = "Creatures/TypeChart")]
public class TypeChart : ScriptableObject
{
    [System.Serializable]
    public struct TypeMatchup {
        public CreatureType attType;
        public CreatureType defType;
        public float multiplier;
    }

    public List<TypeMatchup> matchups; // I think that it may be faster for the program to make this into a 2D array

    public float GetEffectiveness(CreatureType attack, CreatureType defense) {
        foreach (var matchup in matchups) {

            if ((matchup.attType == attack) && (matchup.defType == defense)) {
                return matchup.multiplier;
            }

        }

        return 1f;
    }
}
