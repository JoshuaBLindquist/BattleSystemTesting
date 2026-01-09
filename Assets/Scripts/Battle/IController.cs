using UnityEngine;

public interface IController
{
    BattleAction ChooseAction(Combatant combatant, BattleContext context);
}
