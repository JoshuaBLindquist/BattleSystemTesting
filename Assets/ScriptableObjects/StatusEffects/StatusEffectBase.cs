using UnityEngine;

// Status Effects will not wear off on their own.
[CreateAssetMenu(fileName = "StatusEffectBase", menuName = "Creatures/Create new Status")]
public class StatusEffectBase : ScriptableObject
{
    public string Name;
    public string Description;

    public virtual bool OnBeforeMove(Combatant combatant, BattleContext context) {
        return true;
    }
    public virtual void OnAfterMove(Combatant combatant, BattleContext context) { }
    public virtual void OnTurnEnd(Combatant combatant, BattleContext context) { }
}
