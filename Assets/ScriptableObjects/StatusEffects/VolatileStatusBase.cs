using UnityEngine;

// Volatile statuses are temporary and will wear off on their own.
[CreateAssetMenu(fileName = "VolatileStatusBase", menuName = "Creatures/Create new Volatile Status")]
public class VolatileStatusBase : ScriptableObject
{
    public string Name;
    public string Description;
    public virtual void OnApply(Combatant combatant, BattleContext context) { }
    public virtual void OnTurnStart(Combatant combatant, BattleContext context) { }
    public virtual void OnTurnEnd(Combatant combatant, BattleContext context) { }
}
