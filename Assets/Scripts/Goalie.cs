using UnityEngine;

public class Goalie : MonoBehaviour
{
    private static Vector3 startPos = new Vector3(0f, 1.6f, 11f);
    private static GameObject goalkeeper;
    private static bool saving = false;
    private CharacterController controller;

    void Start() {
        goalkeeper = GameObject.Find("Goalie");
        controller = GetComponent<CharacterController>();
        CallGoalie(0);
    }
    
    void FixedUpdate() {
        if(saving) {
            float moveX = Input.GetAxis("Horizontal");
            Vector3 move = new Vector3(moveX, 0, 0);
            controller.Move(move * 1f * Time.deltaTime);
        }
    }

    public static void CallGoalie(int turn) {
        goalkeeper.transform.position = startPos;
        if(turn == 0) {
            RandomSave();
        } else if(turn == 1) {
            PlayerSave();
        }
    }

    private static void RandomSave() {
        saving = false;
        goalkeeper.transform.position = new Vector3(Random.Range(-3f, 3f), 1.6f, 11f);
    }

    private static void PlayerSave() {
        saving = true;
    }
}
