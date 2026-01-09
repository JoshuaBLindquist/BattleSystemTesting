using UnityEngine;

public abstract class TeamController
{
    public abstract BattleAction ChooseAction (Combatant combatant, BattleContext context);
}
