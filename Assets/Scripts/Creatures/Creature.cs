using System;
using System.Collections.Generic;
using UnityEngine;

public class Creature
{
    // Creature Identity
    public CreatureBase baseData;
    public int level;

    // HP Tracking
    public int curHP;
    public int maxHP;

    // Stat Management
    public Stats stats;
    public Dictionary<Stat, int> statStages;

    // Status
    public StatusEffectBase status;
    public List<VolatileStatusBase> volatileStatuses;

    // Moves
    public List<Move> moves;

    // Battle Positioning
    // public BattleSide side;
    public int position;

    public bool IsFainted => curHP <= 0;

    public Creature(CreatureBase baseData, int level) {
        this.baseData = baseData;
        this.level = level;

        stats = new Stats(baseData, level);
        maxHP = stats.Get(Stat.HP);
        curHP = maxHP;

        statStages = new Dictionary<Stat, int>();
        foreach (Stat stat in Enum.GetValues(typeof(Stat))) {
            statStages[stat] = 0;
        }

        volatileStatuses = new List<VolatileStatusBase>();

        moves = new List<Move>();
    }

    public int GetEffectiveStat(Stat stat, BattleContext context) {
        int value = stats.Get(stat);
        int stage = statStages[stat];

        return ApplyStageMultiplier(value, stage);
    }

    private int ApplyStageMultiplier(int value, int stage) {
        float[] multipliers = {
            0.25f, 0.285f, 0.33f, 0.4f, 0.5f, 0.66f, 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f
        };

        return Mathf.FloorToInt(value * multipliers[stage + 6]);
    }


}
