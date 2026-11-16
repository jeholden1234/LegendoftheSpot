using UnityEngine;

public class GameController : MonoBehaviour
{
    private static GameObject ball;
    private static int team0Goals;
    private static int team1Goals;
    private static int round;
    private static int turn;
    private static Vector3 initBallPosition = new Vector3(0f, 1.1f, 0f);

    void Start()
    {
        ball = GameObject.Find("ball");
        team0Goals = 0;
        team1Goals = 0;
        round = 0;
        loadExistingGame();
    }
    
    // TODO: check local file for json information about existing game
    private void loadExistingGame() {

    }

    // TODO: save the game when the player closes the game (or autosave/save game button?)
    private void saveGame() {

    }

    private static void switchTurn() {
        ball.transform.position = initBallPosition;
        if(turn == 0) {
            turn = 1;
        } else if(turn == 1) {
            turn = 0;
            round++;
        }
    }

    private static void addGoal(int team) {
        if(team == 0) {
            team0Goals++;
        } else if(team == 1) {
            team1Goals++;
        }
    }

    public static void goalDetected() {
        addGoal(turn);
        switchTurn();
    }
}
