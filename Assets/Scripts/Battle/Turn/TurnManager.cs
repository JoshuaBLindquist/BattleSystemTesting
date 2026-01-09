using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Build;
using System.ComponentModel;

public class TurnManager
{
    private int actionCounter = 0;

    public void StartTurn(BattleContext context) {
        List<BattleAction> actions = new List<BattleAction>();

        foreach (Team team in context.teams) {
            foreach(Combatant combatant in context.combatants) {
                BattleAction action = team.GetActionFor(combatant, context);

                if (action != null) {
                    actions.Add(action);
                    actionCounter++;
                }
            }
        }

        actions.Sort();

        foreach (BattleAction action in actions) {
            action.Execute(context);

            if (context.IsBattleOver()) {
                return;
            }

            HandleFaints(context);
        }

        EndTurn(context);
    }

    private void HandleFaints(BattleContext context) {
        foreach (Combatant combatant in context.combatants) {

            if (!combatant.isAlive) {
                combatant.OnExitBattle();
                Combatant replacement = combatant.team.GetReplacement(combatant.slot);

                if (replacement != null) {
                    combatant.team.Switch(combatant, replacement);
                    replacement.OnEnterBattle();
                }
            }
        }
    }

    private void EndTurn(BattleContext context) {
        foreach (Combatant combatant in context.combatants) {
            combatant.creature.status?.OnTurnEnd(combatant, context);
        }
        context.turnNumber++;
    }

    //private List<BattleAction> CollectActions(BattleContext context) {
    //    List<BattleAction> actions = new List<BattleAction>();

    //    foreach (Team team in context.teams) {
    //        foreach (Combatant combatant in team.activeCombatants) {
    //            if (!combatant.isAlive) {
    //                continue;
    //            }

    //            BattleAction action = team.GetActionFor(combatant, context);

    //            if (action != null) {
    //                actions.Add(action);
    //            }
    //        }
    //    }

    //    return actions;
    //}

    //private void ExecuteQueue(List<BattleAction> actions, BattleContext context) {
    //    foreach (BattleAction action in actions) {
    //        action.Execute(context);
    //        if (CheckRun(context)) {
    //            break;
    //        }
    //        CheckFaints(context);
    //    }
    //}

    //private bool CheckRun(BattleContext context) {
    //    foreach (Team team in context.teams) {
    //        if (team.HasRun) {
    //            return true;
    //        }
    //    }
    //    return false;
    //}

    //private void CheckFaints(BattleContext context) {
    //    foreach (Combatant combatant in context.combatants) {
    //        if (!combatant.isAlive) {
    //            HandleFaint(combatant, context);
    //        }
    //    }
    //}
}
