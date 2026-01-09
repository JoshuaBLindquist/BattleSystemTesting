using UnityEngine;

// This script represents the active creatures in the battle
public class Combatant
{
    // Identity
    public Creature creature;
    public Team team;
    public BattleContext context;

    // Positioning 
    public BattleSide side;
    public int slot;

    //UI
    public HealthBarSystem healthBar;

   private int cachedSpeed;

    public bool isAlive => creature.curHP > 0;
    public int speed {
        get {
            if (cachedSpeed == 0) {
                cachedSpeed = creature.GetEffectiveStat(Stat.Speed, context);
            }
            return cachedSpeed;
        }
    }

    public void PrepareForTurn() {
        cachedSpeed = 0;
    }

    public void OnEnterBattle() {
        healthBar = new HealthBarSystem();
        healthBar.SetMaxHealth(creature.maxHP);
        healthBar.SetHealth(creature.curHP);
        healthBar.SetHealthBarPosition(slot);
        creature.status?.OnAfterMove(this, context);
    }

    public void OnExitBattle() {
        // Placeholder for things that activate when a combatant leaves the battlefield
    }

    public void TakeDamage(int damage) {
        creature.curHP -= damage;
        creature.curHP = Mathf.Max(0, creature.curHP);
        healthBar.SetHealth(creature.curHP);
    }

    public void Heal(int amount) {
        creature.curHP = Mathf.Min(creature.curHP + amount, creature.stats.MaxHP);
        healthBar.SetHealth(creature.curHP);
    }

    public bool CanBeTargetedBy(Combatant user) {
        return isAlive; // This logic is too basic and will likely need to be reworked
    }
}
