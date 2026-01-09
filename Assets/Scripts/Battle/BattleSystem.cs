using System.Collections.Generic;

public class BattleSystem
{
    public TurnManager turnManager;
    public BattleContext context;

    public BattleSystem(List<Team> teams, TypeChart typeChart, int battleStyle) {
        context = new BattleContext(teams, typeChart, battleStyle);

        foreach (Team team in teams) {
            team.InitializeTeam(battleStyle);
        }

        turnManager = new TurnManager();

        InitializeCombatants();
        context.Initialize();
    }

    public void StartBattle() {
        SendOutInitialCombatants();

        while (!context.IsBattleOver()) {
            turnManager.StartTurn(context);
        }
    }

    private void InitializeCombatants() {
        foreach (Team team in context.teams) {
            for (int i = 0; i < context.maxActivePerTeam; i++) {
                Creature creature = team.creatures[i];

                Combatant combatant = new Combatant {
                    creature = creature,
                    team = team,
                    context = context,
                    slot = i
                };

                team.AssignCombatant(combatant, i);
            }
        }
    }

    private void SendOutInitialCombatants() {
        foreach (Combatant combatant in context.combatants) {
            combatant.OnEnterBattle();
        }
    }
}
