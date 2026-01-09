using UnityEngine;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private TypeChart typeChart;
    [SerializeField] private int battleStyle = 1; // 1 = single, 2 = double, etc

    private BattleSystem battleSystem;

    public void StartBattle(List<Creature> playerCreatures, List<Creature> enemyCreatures) {
        PlayerController playerController = new PlayerController();
        AIController aiController = new AIController();

        Team playerTeam = new Team {
            creatures = playerCreatures,
            controller = playerController
        };

        Team enemyTeam = new Team {
            creatures = enemyCreatures,
            controller = aiController
        };

        battleSystem = new BattleSystem(new List<Team> { playerTeam, enemyTeam }, typeChart, battleStyle);
    }
}
