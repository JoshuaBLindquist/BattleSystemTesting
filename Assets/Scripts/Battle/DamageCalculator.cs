using UnityEngine;

public class DamageCalculator
{
    public static int Calculate(
        Combatant attacker,
        Combatant defender,
        MoveBase move,
        BattleContext context) {
        int level = attacker.creature.level;

        int attack = attacker.creature.GetEffectiveStat(move.attackClassification, context);
        int defense = defender.creature.GetEffectiveStat(move.defenseClassification, context);

        float baseDamage = (((2f * level / 5f + 2f) * move.baseDamage * attack / defense) / 50f) + 2f;

        float modifier = GetModifier(attacker, defender, move, context);

        int damage = Mathf.FloorToInt(baseDamage * modifier);
        return Mathf.Max(1, damage);
    }

    // Returns the final modifier obtained from all damage modifiers
    private static float GetModifier(Combatant attacker, Combatant defender, MoveBase move, BattleContext context) {
        float stab = attacker.creature.baseData.ContainsType(move.type) ? 1.5f : 1f;

        float typeEffectiveness = 1f;
        foreach (CreatureType defType in defender.creature.baseData.Types) {
           typeEffectiveness *= context.typeChart.GetEffectiveness(move.type, defType);
        }

        float random = Random.Range(0.85f, 1f);

        return stab * typeEffectiveness * random;
    }
}
