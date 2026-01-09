using UnityEngine;
using System.Collections.Generic;
using System;

public class AIController : TeamController

{
    public override BattleAction ChooseAction(Combatant user, BattleContext context) {
        List<Move> moves = FindUsableMoves(user);

        if (moves.Count > 0) {
            Combatant target = ChooseTarget(user, context);
            Move chosenMove = ChooseBestMove(user, target, context, moves);
            return new BattleAction(ActionType.Move, user, context, chosenMove, target);
        }

        Combatant replacement = user.team.GetReplacement(user.slot);
        if (replacement != null) {
            return new BattleAction(ActionType.Switch, user, context, null, replacement);
        }

        return new BattleAction(ActionType.Pass, user, context);
    }

    // Need to change this to actually use the damage calculator and should have the option to also request a switch
    private Move ChooseBestMove (Combatant combatant, Combatant target, BattleContext context, List<Move> moves) {
        return combatant.creature.moves[context.rng.Next(moves.Count)];
    }

    private List<Move> FindUsableMoves(Combatant combatant) {
        List<Move> usableMoves = combatant.creature.moves.FindAll(move => (!move.disabled) && (move.curEnergy > 0));
        return usableMoves;
    }

    // Need to make this better
    private Combatant ChooseTarget(Combatant user, BattleContext context) {
        if (context.maxActivePerTeam == 1) {
            foreach (Combatant combatant in context.combatants) {
                if (combatant != user) {
                    return combatant;
                }
            }
        }

        Combatant target = null;

        foreach (Combatant combatant in context.combatants) {
            if ((combatant.team == user.team) || (!combatant.isAlive)) {
                continue;
            }

            if ((target == null) || ((combatant.creature.curHP) < (target.creature.curHP))) {
                target = combatant;
            }
        }

        return target;
    }
}
