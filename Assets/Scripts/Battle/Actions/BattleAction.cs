using System;

public class BattleAction : IComparable<BattleAction>
{
    public ActionType type;
    public Combatant user;
    public Combatant target;
    public Move move;

    public int priority;
    public int speed;
    public int actionOrder;
    public int tieBreaker;

    // Attacking base
    public BattleAction(ActionType type, Combatant user, BattleContext context, Move move = null, Combatant target = null, int actionOrder = 0) {
        this.type = type;
        this.user = user;
        this.target = target;
        this.move = move;
        this.actionOrder = actionOrder;
        speed = user.speed;
        tieBreaker = context.rng.Next();

        switch (type) {
            case ActionType.Run:
                priority = 7;
                break;
            case ActionType.Switch:
                priority = 6;
                break;
            case ActionType.Item:
                priority = 5;
                break;
            case ActionType.Move:
                priority = move.moveBase.priority;
                break;
        }
    }

    public void Execute(BattleContext context) {

        if (!user.isAlive) {
            return;
        }

        if ((user.creature.status != null) && (!user.creature.status.OnBeforeMove(user, context))) {
            return;
        }

        switch (type) {
            case ActionType.Move:
                move.Execute(user, target, context);
                break;
            
            case ActionType.Switch:
                user.team.Switch(user, target);
                break;

            case ActionType.Item:
                //Add whatever the thing is in the Item class to use the item on the target
                break;

            case ActionType.Run:
                user.team.HasRun = true;
                break;

            case ActionType.Pass:
                //Figure out how to handle this
                break;
        }

        user.creature.status?.OnAfterMove(user, context);
    }

    public int CompareTo(BattleAction other) {
        if (priority != other.priority) {
            return other.priority.CompareTo(priority);
        }

        if (speed != other.speed) {
            return other.speed.CompareTo(speed);
        }

        if (tieBreaker != other.tieBreaker) {
            return tieBreaker.CompareTo(other.tieBreaker);
        }

        return actionOrder.CompareTo(other.actionOrder);
    }

}
