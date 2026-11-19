using UnityEngine;
using System.Threading;

public class GoalDetection : MonoBehaviour
{
    [SerializeField] private Collider ball;
    private static bool scored = false;

    public static void Shot() {
        Thread.Sleep(5000);
        if(!scored) {
            GameController.GoalMissed();
        }
    }

    private void OnTriggerEnter(Collider other) {
        if(other == ball) {
            scored = true;
            GameController.GoalDetected();
        } 
    }
}
