using System.IO;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]

public class GameSavedData {
    public int team0Goals;
    public int team1Goals;
    public int round;
    public int turn;
}

public class GameController : MonoBehaviour
{
    private static int team0Goals;
    private static int team1Goals;
    private static int round;
    private static int turn;
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    //public variables making the variables read only and can't change them but accessible
    public static int Team0Goals => team0Goals;
    public static int Team1Goals => team1Goals;
    public static int Round => round;
    public static int Turn => turn;

    void Start()
    {
        team0Goals = 0;
        team1Goals = 0;
        round = 0;
        loadExistingGame();
        Goalie.CallGoalie(turn);
        PenaltyTaker.CallPenaltyTaker(turn);
    }

    //Saves the game when the player closes the game
    void OnApplicationQuit() {

        saveGame();
    }

    private void loadExistingGame() {
        if (!File.Exists(SavePath)) return;
        GameSavedData data = JsonUtility.FromJson<GameSavedData>(File.ReadAllText(SavePath));
        team0Goals = data.team0Goals;
        team1Goals = data.team1Goals;
        round = data.round;
        turn = data.turn;
        Debug.Log("Loaded game from " + SavePath);
    }

    private void saveGame() {
        GameSavedData data = new GameSavedData
        {
            team0Goals = team0Goals,
            team1Goals = team1Goals,
            round = round,
            turn = turn
        };
        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
    }

    private static void switchTurn() {
        if(turn == 0) {
            turn = 1;
        } else if(turn == 1) {
            turn = 0;
            round++;
        }
        Goalie.CallGoalie(turn);
        PenaltyTaker.CallPenaltyTaker(turn);
        CheckPenaltyShootoutStatus();
    }

    private static void addGoal(int team) {
        if(team == 0) {
            team0Goals++;
        } else if(team == 1) {
            team1Goals++;
        }
    }

    public static void GoalDetected() {
        addGoal(turn);
        switchTurn();
    }

    public static void GoalMissed() {
        switchTurn();
    }

    public static void RestartMatch() {
        team0Goals = 0;
        team1Goals = 0;
        round = 0;
        turn = 0;
        Goalie.CallGoalie(turn);
        PenaltyTaker.CallPenaltyTaker(turn);
    }

    private static void CheckPenaltyShootoutStatus() {
        if(round < 5) {
            int team0 = 5 - round;
            int team1 = 5 - round;
            if(team0Goals > team1Goals + team1 || team1Goals > team0Goals + team0) {
                // TODO: real game ending screen
                Debug.Log("Game over...\nTeam 0 goals: " + team0Goals + "\nTeam 1 goals: " + team1Goals);
                RestartMatch();
                return;
            }
        } else {
            if(round > 5) {
                // TODO: label sudden death
                if(team0Goals != team1Goals) {
                    // TODO: real game ending screen
                    Debug.Log("Game over...\nTeam 0 goals: " + team0Goals + "\nTeam 1 goals: " + team1Goals);
                    RestartMatch();
                    return;
                }
            }
        }
    }
}
