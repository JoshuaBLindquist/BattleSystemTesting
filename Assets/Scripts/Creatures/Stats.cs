using System.Collections.Generic;
using UnityEngine;

public class Stats
{
    private readonly Dictionary<Stat, int> values;

    public int MaxHP => values[Stat.HP];

    public Stats(CreatureBase baseData, int level) {
        values = new Dictionary<Stat, int> {
            {Stat.HP, CalculateHP(baseData.baseStats.hpBase, level)},
            {Stat.MAttack, CalculateStat(baseData.baseStats.mAttBase, level)},
            {Stat.MDefense, CalculateStat(baseData.baseStats.mDefBase, level)},
            {Stat.RAttack, CalculateStat(baseData.baseStats.rAttBase, level)},
            {Stat.RDefense, CalculateStat(baseData.baseStats.rDefBase, level)},
            {Stat.Speed, CalculateStat(baseData.baseStats.speedBase, level)},
        };
    }

    public int Get(Stat stat) {
        return values[stat];
    }

    public int CalculateStat(int stat, int level) {
        return Mathf.FloorToInt((2f * stat * level) / 100f) + 5;
    }

    public int CalculateHP(int hp, int level) {
        return Mathf.FloorToInt((2f * hp * level) / 100f) + level + 10;
    }
}
