using UnityEngine;
using System.Collections.Generic;

public class BattleContext
{
    public List<Team> teams;
    public List<Combatant> combatants;

    public TypeChart typeChart;
    public int turnNumber;
    public int maxActivePerTeam;
    public System.Random rng;

    public BattleContext(List<Team> teams, TypeChart typeChart, int maxActivePerTeam) {
        this.teams = teams;
        this.typeChart = typeChart;
        this.maxActivePerTeam = maxActivePerTeam;

        combatants = new List<Combatant>();
        rng = new System.Random();
        turnNumber = 0;
    }

    public void Initialize() {
        combatants.Clear();

        foreach (Team team in teams) {
            foreach (Combatant combatant in team.activeCombatants) {
                combatant.context = this;
                combatants.Add(combatant);
            }
        }
    }

    public bool IsBattleOver() {
        foreach (Team team in teams) {
            if ((!team.HasLivingCreatures()) || (team.HasRun)) {
                return true;
            }
        }
        return false;
    }

    //public List<Combatant> GetOpponents(Combatant user) {
    //    List<Combatant> result = new List<Combatant>();

    //    foreach (Combatant combatant in combatants) {
    //        if ((combatant.team != user.team) && (combatant.isAlive)) {
    //            result.Add(combatant);
    //        }
    //    }

    //    return result;
    //}

    //public List<Combatant> GetAllies(Combatant user) {
    //    List <Combatant> result = new List<Combatant>();

    //    foreach (Combatant combatant in combatants) {
    //        if ((combatant.team == user.team) && (combatant.isAlive) && (combatant != user)) {
    //            result.Add(combatant);
    //        }
    //    }

    //    return result;
    //}

    //public List<Combatant> GetAllActive() {
    //    return combatants.FindAll(combatant => combatant.isAlive);
    //}

    // Get, Set, and Remove field conditions
}
