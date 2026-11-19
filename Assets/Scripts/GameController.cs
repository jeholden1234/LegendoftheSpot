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
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] kickClips;
    [SerializeField] private AudioClip[] netClips;
    private static AudioSource sfxSource;
    private static AudioClip[] kickPool;
    private static AudioClip[] netPool;


    private static GameObject ball;
    private static int team0Goals;
    private static int team1Goals;
    private static int round;
    private static int turn;
    private static Vector3 initBallPosition = new Vector3(0f, 1.1f, 0f);
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");




    //public variables making the variables read only and can't change them but accessible
    public static int Team0Goals => team0Goals;
    public static int Team1Goals => team1Goals;
    public static int Round => round;
    public static int Turn => turn;


    void Start()
    {
        sfxSource = audioSource != null ? audioSource : GetComponent<AudioSource>();
        kickPool = kickClips;
        netPool = netClips;

        ball = GameObject.Find("Ball");
        team0Goals = 0;
        team1Goals = 0;
        round = 0;
        LoadExistingGame();
    }


    //Saves the game when the player closes the game
    void OnApplicationQuit() {

        saveGame();
    }


    public static void restartMatch()
    {   
   
        team0Goals = 0;
        team1Goals = 0;
        round = 0;
        turn = 0;

        if (ball != null)
        {
            ball.transform.position = initBallPosition;
            ball.transform.rotation = Quaternion.identity;

            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        
        Debug.Log("Match restarted.");
    }


    // TODO: check local file for json information about existing game
    private void LoadExistingGame() {
        if (!File.Exists(SavePath)) return;
        GameSavedData data = JsonUtility.FromJson<GameSavedData>(File.ReadAllText(SavePath));
        team0Goals = data.team0Goals;
        team1Goals = data.team1Goals;
        round = data.round;
        turn = data.turn;
        Debug.Log("Loaded game from " + SavePath);
    }

    // TODO: save the game when the player closes the game (or autosave/save game button?)
    private void saveGame() {
        GameSavedData data = new GameSavedData
        {
            team0Goals = team0Goals,
            team1Goals = team1Goals,
            round = round,
            turn = turn
        };
        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        Debug.Log("Saved game to " + SavePath);
    }






    /**
     * Plays a random kick sound from the kick pool
     */
    public static void PlayKickSound()
    {
        PlayRandom(kickPool);
    }

    private static void PlayRandom(AudioClip[] clips)
    {
        if (sfxSource == null || clips == null || clips.Length == 0) return;

        int index = Random.Range(0, clips.Length);
        if (clips[index] != null)
        {
            sfxSource.PlayOneShot(clips[index]);
        }
    }



    private static void switchTurn() {
        if (ball != null) { ball.transform.position = initBallPosition; }
        if (turn == 0) {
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
        PlayRandom(netPool);
        addGoal(turn);
        switchTurn();
    }
}
