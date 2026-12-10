using System.Collections;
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
    public string team0ColorHex;
}

public class GameController : MonoBehaviour
{
    private static int team0Goals;
    private static int team1Goals;
    private static int round;
    private static int turn;
    private static int game = 1;
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static int Team0Goals => team0Goals;
    public static int Team1Goals => team1Goals;
    public static int Round => round;
    public static int Turn => turn;
    public static int Game => game;

    private static string gameMode = "Game";
    public static GameObject currentNPC;
    public Button referee;
    public Button goalCoach;
    public Button shootCoach;
    private static GameObject rival;

    private static bool waitingForNextRound = false;
    private static bool matchEnded = false;
    private static bool processingOutcome = false;

    public Material goalie;
    public Material penaltyTaker;
    public Material goalMaterial;
    private static readonly Color defaultGoalColor = new Color(1f, 1f, 1f, 50f / 255f);

    private static Color team1Color;
    private static Color team0Color;
    private static bool hasPlayerColor = false;

    public static GameController Instance { get; private set; }

    void Awake() {
        Instance = this;
        SetGoalColor(defaultGoalColor);
    }

    void Start() {
        rival = GameObject.Find("Rival");

        if (gameMode == "Game") {
            game = 1;
            team0Goals = 0;
            team1Goals = 0;
            round = 0;
            turn = 0;
            loadExistingGame();

            if (!hasPlayerColor) {
                team0Color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
                hasPlayerColor = true;
            }
            team1Color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);

            ApplyTeamColors();
            Goalie.CallGoalie(turn);
            PenaltyTaker.CallPenaltyTaker(turn);
            currentNPC = referee.gameObject;
        } else {
            if (!hasPlayerColor) {
                team0Color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
                hasPlayerColor = true;
            }
            team1Color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);

            if (gameMode == "Shooting") {
                Goalie.CallGoalie(0);
                PenaltyTaker.CallPenaltyTaker(0);
                currentNPC = shootCoach.gameObject;
            } else if (gameMode == "Goalie") {
                Goalie.CallGoalie(1);
                PenaltyTaker.CallPenaltyTaker(1);
                currentNPC = goalCoach.gameObject;
            }
        }

        HideButtons();
        currentNPC.gameObject.SetActive(true);
    }

    private void HideButtons() {
        referee.gameObject.SetActive(false);
        goalCoach.gameObject.SetActive(false);
        shootCoach.gameObject.SetActive(false);
    }

    private static void ApplyTeamColors() {
        if (turn == 0) {
            Instance.penaltyTaker.color = team0Color;
            Instance.goalie.color = team1Color;
        } else {
            Instance.penaltyTaker.color = team1Color;
            Instance.goalie.color = team0Color;
        }
    }

    private static void SetGoalColor(Color color) {
        if (Instance != null && Instance.goalMaterial != null) {
            Instance.goalMaterial.color = color;
        }
    }

    void OnApplicationQuit() {
        SetGoalColor(defaultGoalColor);
        saveGame();
    }

    private static void loadExistingGame() {
        if (!File.Exists(SavePath)) return;
        GameSavedData data = JsonUtility.FromJson<GameSavedData>(File.ReadAllText(SavePath));
        team0Goals = data.team0Goals;
        team1Goals = data.team1Goals;
        round = data.round;
        turn = data.turn;
        game = data.game;

        if (!string.IsNullOrEmpty(data.team0ColorHex) &&
            ColorUtility.TryParseHtmlString("#" + data.team0ColorHex, out Color loadedColor)) {
            team0Color = loadedColor;
            hasPlayerColor = true;
        }

        Debug.Log("Loaded game from " + SavePath);
    }

    private static void saveGame() {
        GameSavedData data = new GameSavedData {
            team0Goals = team0Goals,
            team1Goals = team1Goals,
            round = round,
            turn = turn,
            game = game,
            team0ColorHex = hasPlayerColor ? ColorUtility.ToHtmlStringRGBA(team0Color) : ""
        };
        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
    }

    private static void switchTurn() {
        if (turn == 0) {
            turn = 1;
            CheckPenaltyShootoutStatus();
            if (!matchEnded) {
                ApplyTeamColors();
                Goalie.CallGoalie(turn);
                PenaltyTaker.CallPenaltyTaker(turn);
            }
        } else if (turn == 1) {
            turn = 0;
            round++;
            CheckPenaltyShootoutStatus();
            if (!matchEnded) {
                ApplyTeamColors();
                Goalie.CallGoalie(turn);
                PenaltyTaker.CallPenaltyTaker(turn);
            }
        }
    }

    private static void addGoal(int team) {
        if (team == 0) {
            team0Goals++;
        } else if (team == 1) {
            team1Goals++;
        }
    }

    public static void GoalDetected() {
        if (waitingForNextRound || matchEnded || processingOutcome) return;
        Instance.StartCoroutine(HandleOutcomeRoutine(isGoal: true));
    }

    public static void GoalMissed() {
        if (waitingForNextRound || matchEnded || processingOutcome) return;
        Instance.StartCoroutine(HandleOutcomeRoutine(isGoal: false));
    }

    private static IEnumerator HandleOutcomeRoutine(bool isGoal) {
        processingOutcome = true;

        if (isGoal) {
            SetGoalColor(Color.green);
            if (gameMode == "Game") {
                addGoal(turn);
            } else if (gameMode == "Shooting") {
                addGoal(0);
            } else if (gameMode == "Goalie") {
                addGoal(1);
            }
        } else {
            SetGoalColor(Color.red);
        }

        float startTime = Time.time;
        yield return Instance.StartCoroutine(BallMovement.PlayShotReplay(0.1f));

        if (!isGoal) {
            float remaining = 3f - (Time.time - startTime);
            if (remaining > 0f) {
                yield return new WaitForSeconds(remaining);
            }
        }

        SetGoalColor(defaultGoalColor);
        processingOutcome = false;
        AdvanceAfterShot();
    }

    private static void AdvanceAfterShot() {
        if (gameMode == "Game") {
            switchTurn();
        } else if (gameMode == "Shooting") {
            Goalie.CallGoalie(0);
            PenaltyTaker.CallPenaltyTaker(0);
        } else if (gameMode == "Goalie") {
            Goalie.CallGoalie(1);
            PenaltyTaker.CallPenaltyTaker(1);
        }
    }

    public static void RestartMatch(bool resetPlayerColor = false) {
        if (resetPlayerColor) {
            team0Color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
            hasPlayerColor = true;
        }
        team1Color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);

        if (gameMode == "Game") {
            team0Goals = 0;
            team1Goals = 0;
            round = 0;
            turn = 0;
            waitingForNextRound = false;
            matchEnded = false;
            processingOutcome = false;
            SetGoalColor(defaultGoalColor);
            ApplyTeamColors();
            Goalie.CallGoalie(turn);
            PenaltyTaker.CallPenaltyTaker(turn);
            currentNPC.gameObject.SetActive(true);
            rival.GetComponent<NPCController>().Interact();
            saveGame();
        }
    }

    private static void CheckPenaltyShootoutStatus() {
        matchEnded = false;
        if (5 > round) {
            int team0Remaining = (turn == 1) ? (4 - round) : (5 - round);
            int team1Remaining = 5 - round;

            if (team0Goals > team1Goals + team1Remaining || team1Goals > team0Goals + team0Remaining) {
                EndMatch();
            }
        } else if (turn == 0 && team0Goals != team1Goals) {
            EndMatch();
        }
    }

    private static void EndMatch() {
        matchEnded = true;
        if (team0Goals > team1Goals) {
            game++;
            waitingForNextRound = true;
            saveGame();
            RoundCompleteUI.Instance.ShowRoundComplete(game);
        } else {
            game = 1;
            RoundCompleteUI.Instance.ShowRoundComplete(game);
            RestartMatch(resetPlayerColor: true);
        }
    }

    public static void SetMode(string mode) {
        gameMode = mode;
    }

    public static string GetMode() {
        return gameMode;
    }

    public static void ContinueNextRound() {
        waitingForNextRound = false;
        bool completedRun = false;

        if (game > 5) {
            game = 1;
            completedRun = true;
        }

        RestartMatch(resetPlayerColor: completedRun);
    }
}