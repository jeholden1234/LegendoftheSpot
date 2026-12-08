using System.IO;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]

public class GameSavedData {
    public int team0Goals;
    public int team1Goals;
    public int round;
    public int turn;
    public int game;
}

public class GameController : MonoBehaviour
{
    private static int team0Goals;
    private static int team1Goals;
    private static int round;
    private static int turn;
    public static int game;
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    //public variables making the variables read only and can't change them but accessible
    public static int Team0Goals => team0Goals;
    public static int Team1Goals => team1Goals;
    public static int Round => round;
    public static int Turn => turn;
    private static string gameMode = "Game";
    public static GameObject currentNPC;
    public Button referee;
    public Button goalCoach;
    public Button shootCoach;
    private static GameObject rival;
    private static bool waitingForNextRound = false;
    private static bool matchEnded = false;
    private static float timer;
    private static bool switched = false;

    void Start()
    {
        rival = GameObject.Find("Rival");
        if(gameMode == "Game") {
            team0Goals = 0;
            team1Goals = 0;
            round = 0;
            game = 1;
            loadExistingGame();
            Goalie.CallGoalie(turn);
            PenaltyTaker.CallPenaltyTaker(turn);
            currentNPC = referee.gameObject;
        } else if(gameMode == "Shooting") {
            Goalie.CallGoalie(0);
            PenaltyTaker.CallPenaltyTaker(0);
            currentNPC = shootCoach.gameObject;
        } else if(gameMode == "Goalie") {
            Goalie.CallGoalie(1);
            PenaltyTaker.CallPenaltyTaker(1);
            currentNPC = goalCoach.gameObject;
        }
        HideButtons();
        currentNPC.gameObject.SetActive(true);
    }

    private void HideButtons() {
        referee.gameObject.SetActive(false);
        goalCoach.gameObject.SetActive(false);
        shootCoach.gameObject.SetActive(false);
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
        game = data.game;
        Debug.Log("Loaded game from " + SavePath);
    }

    private void saveGame() {
        GameSavedData data = new GameSavedData
        {
            team0Goals = team0Goals,
            team1Goals = team1Goals,
            round = round,
            turn = turn,
            game = game
        };
        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
    }

    private static void switchTurn(){
        switched = true;
        if (turn == 0){
            turn = 1;
            Goalie.CallGoalie(turn);
            PenaltyTaker.CallPenaltyTaker(turn);
        } else if (turn == 1) {
            turn = 0;
            round++;
            CheckPenaltyShootoutStatus();
            // Don't show the round popup if the match has ended
            if (matchEnded) {
                return;
            }
            if (!waitingForNextRound) {
                waitingForNextRound = true;
                RoundCompleteUI.Instance.ShowRoundComplete(round + 1);
            }
        }
    }

    private static void addGoal(int team) {
        if(team == 0) {
            team0Goals++;
        } else if(team == 1) {
            team1Goals++;
        }
    }

    public static void GoalDetected() {
        if(gameMode == "Game") {
            addGoal(turn);
            switchTurn();
        } else if(gameMode == "Shooting") {
            Goalie.CallGoalie(0);
            PenaltyTaker.CallPenaltyTaker(0);
            addGoal(0);
        } else if(gameMode == "Goalie") {
            Goalie.CallGoalie(1);
            PenaltyTaker.CallPenaltyTaker(1);
            addGoal(1);
        }
    }

    public static void GoalMissed() {
        switched = false;
        timer = 0f;
    }

    public static void RestartMatch() {
        if(gameMode == "Game") {
            switched = true;
            team0Goals = 0;
            team1Goals = 0;
            round = 0;
            turn = 0;
            waitingForNextRound = false;
            Goalie.CallGoalie(turn);
            PenaltyTaker.CallPenaltyTaker(turn);
            currentNPC.gameObject.SetActive(true);
            rival.GetComponent<NPCController>().Interact();
        }
    }

    private static void CheckPenaltyShootoutStatus(){
        matchEnded = false;
        if (round < 5){
            int team0 = 5 - round;
            int team1 = 5 - round;
            if (team0Goals > team1Goals + team1 || team1Goals > team0Goals + team0) {
                // TODO: real game ending screen
                if(team0Goals > team1Goals) {
                    game++;
                    Debug.Log("You won the round onto game: " + game + "\nTeam 0 goals: " + team0Goals + "\nTeam 1 goals: " + team1Goals);
                } else {
                    Debug.Log("Game over...\nTeam 0 goals: " + team0Goals + "\nTeam 1 goals: " + team1Goals);
                    game = 0;
                }
                if(game > 5) {
                    Debug.Log("You won!!!");
                    game = 0;
                }
                matchEnded = true;
                RestartMatch();
                return;
            }
        } else {
            if (round > 5) {
                if (team0Goals != team1Goals) {
                    // TODO: real game ending screen
                    if(team0Goals > team1Goals) {
                        game++;
                        Debug.Log("You won the round onto game: " + game + "\nTeam 0 goals: " + team0Goals + "\nTeam 1 goals: " + team1Goals);
                    } else {
                        Debug.Log("Game over...\nTeam 0 goals: " + team0Goals + "\nTeam 1 goals: " + team1Goals);
                        game = 0;
                    }
                    if(game > 5) {
                        Debug.Log("You won!!!");
                        game = 0;
                    }
                    Debug.Log("Game over...\nTeam 0 goals: " + team0Goals + "\nTeam 1 goals: " + team1Goals);
                    matchEnded = true;
                    RestartMatch();
                    return;
                }
            }
        }
    }

    public static void SetMode(string mode) {
        gameMode = mode;
    } 

    public static string GetMode() {
        return gameMode;
    }

    public static void ContinueNextRound(){
        waitingForNextRound = false;
        Goalie.CallGoalie(turn);
        PenaltyTaker.CallPenaltyTaker(turn);
    }

    public void FixedUpdate() {
        if(switched) {
            timer = 4f;
        }
        if(timer < 2f) {
            timer += Time.deltaTime;
        } else {
            if(timer < 3f) {
                timer = 4f;
                if(gameMode == "Game") {
                    switchTurn();
                } else if(gameMode == "Shooting") {
                    Goalie.CallGoalie(0);
                    PenaltyTaker.CallPenaltyTaker(0);
                } else if(gameMode == "Goalie") {
                    Goalie.CallGoalie(1);
                    PenaltyTaker.CallPenaltyTaker(1);
                }
            }
        }
    }
}
