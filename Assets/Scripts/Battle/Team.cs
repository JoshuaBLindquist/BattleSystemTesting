using System.Collections.Generic;

public class Team
{
    public List<Creature> creatures;
    public Combatant[] activeCombatants;
    public bool HasRun;
    public TeamController controller;

    public void InitializeTeam(int battleStyle) {
        activeCombatants = new Combatant[battleStyle];
        HasRun = false;
    }

    public void AssignCombatant(Combatant combatant, int slot) {
        activeCombatants[slot] = combatant;
    }

    public BattleAction GetActionFor(Combatant combatant, BattleContext context) {
        if (!combatant.isAlive) {
            return new BattleAction(ActionType.Pass, combatant, context); //Passing the turn
        }

        return controller.ChooseAction(combatant, context);
    }

    // Need to replace this with the logic for actually choosing one rather than having it happen automatically
    public Combatant GetReplacement(int slot) {
        foreach (Creature creature in creatures) {
            if ((creature.curHP > 0) && (!IsCreatureActive(creature))) {
                return new Combatant {
                    creature = creature,
                    team = this,
                    slot = slot
                };
            }
        }
        return null;
    }

    private bool IsCreatureActive(Creature creature) {
        foreach (Combatant combatant in activeCombatants) {
            if (combatant.creature == creature) {
                return true;
            }
        }
        return false;
    }

    public void Switch(Combatant switchOut, Combatant switchIn) {
        activeCombatants[switchOut.slot] = switchIn;
    }

    public bool HasLivingCreatures() {
        foreach (Creature creature in creatures) {
            if (creature.curHP > 0) {
                return true;
            }
        }
        return false;
    }

    //private Combatant ChooseTarget(Combatant user, BattleContext context) {
    //    foreach (Combatant curCombatant in context.combatants) {
    //        if ((curCombatant.team != user.team) && curCombatant.isAlive) {
    //            return curCombatant;
    //        }
    //    }
    //    return null;
    //}
}
