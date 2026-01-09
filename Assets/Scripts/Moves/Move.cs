using UnityEngine;

public class Move
{
    public MoveBase moveBase;
    public int curEnergy;
    public bool disabled;

    public Move(MoveBase moveBase) {
        this.moveBase = moveBase;
        curEnergy = moveBase.maxEnergy;
    }

    // This will need to be changed to accomodate all types of moves, not just damaging ones, Execute should be a general command that works for every move
    public void Execute(Combatant user, Combatant target, BattleContext context) {
        if ((disabled) || (curEnergy <= 0) || (target == null) || (!target.isAlive)) {
            return;
        }

        if (context.rng.Next(1, 101) > moveBase.accuracy) {
            return;
        }

        int damage = DamageCalculator.Calculate(user, target, moveBase, context);
        target.creature.curHP -= damage;
        target.creature.curHP = Mathf.Max(0, target.creature.curHP);

        curEnergy--;
    }
}
