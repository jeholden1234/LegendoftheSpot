using UnityEngine;
using System.Collections;

public class GoalDetection : MonoBehaviour
{
    [SerializeField] private Collider ball;
    private static bool scored = false;
    private static bool waiting = false;
    private static float timer;

    public static void Shot() {
        scored = false;
        waiting = false;
        timer = 0f;
    }
    
    void FixedUpdate() {
        if(timer > 0f && waiting && timer < 5f) {
            waiting = false;
        }
        if(!scored && timer < 5f) {
            timer += Time.deltaTime;
        }
        if(timer >= 5f && !waiting) {
            GameController.GoalMissed();
            waiting = true;
        }
    }

    private void OnTriggerEnter(Collider other) {
        if(other == ball) {
            scored = true;
            GameController.GoalDetected();
        } 
    }
}
