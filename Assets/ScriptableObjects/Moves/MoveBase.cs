using UnityEngine;

[CreateAssetMenu(fileName = "Move", menuName = "Creatures/Create new Move")]
public class MoveBase : ScriptableObject
{
    public string moveName;
    public string moveDescription;

    public CreatureType type;

    public int baseDamage;
    public int accuracy;
    public int priority;

    // Determines if the move is a melee/ranged attack
    public Stat attackClassification;
    //Determines if the move hits the opponents melee/ranged defense (matches attackClassification in most cases)
    public Stat defenseClassification;

    public int moveEffect;
    public int effectChance;
    public TargetType targetType;

    public int maxEnergy;
}
