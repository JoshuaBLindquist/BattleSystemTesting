using UnityEngine;
using System.Collections.Generic;

public class BattleSide
{
    public int playerID;
    public Team team;
    public List<Combatant> active;
    public TurnChoice choice;
    public IController controller;
}
