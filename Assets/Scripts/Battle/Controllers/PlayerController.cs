using UnityEngine;

public class PlayerController : TeamController
{
    private BattleAction pendingAction;

    public override BattleAction ChooseAction(Combatant combatant, BattleContext context) {
        // Placeholder until the UI exists
        if (pendingAction != null) {
            BattleAction action = pendingAction;
            pendingAction = null;
            return action;
        }

        Move selectedMove = combatant.creature.moves[0];
        Combatant target = FindDefaultTarget(combatant, context);

        return new BattleAction(ActionType.Move, combatant, context, selectedMove, target);
    }

    private Combatant FindDefaultTarget(Combatant user, BattleContext context) {
        foreach(Combatant combatant in context.combatants) {
            if ((combatant.team != user.team) && (combatant.isAlive)) {
                return combatant;
            }
        }
        return null;
    }

    public void SelectMove(Combatant user, Move move, Combatant target, BattleContext context) {
        pendingAction = new BattleAction(ActionType.Move, user, context, move, target);
    }

    public void SelectSwitch(Combatant user, Combatant switchIn, BattleContext context) {
        pendingAction = new BattleAction(ActionType.Switch, user, context, null, switchIn);
    }

    public void SelectRun(Combatant user, BattleContext context) {
        pendingAction = new BattleAction(ActionType.Run, user, context);
    }
}
