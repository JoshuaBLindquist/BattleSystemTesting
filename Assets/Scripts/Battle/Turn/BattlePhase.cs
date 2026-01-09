using UnityEngine;

public enum BattlePhase
{
    TeamPreview, // Only PvP
    MoveSelection, 
    ForcedSwitch, // Only when certain moves require it
    ResolvingTurn,
}
