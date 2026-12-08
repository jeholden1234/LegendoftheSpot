using UnityEngine;
using System.Collections;

public class GoalDetection : MonoBehaviour
{
    [SerializeField] private Collider ball;

    private void OnTriggerEnter(Collider other) {
        if(other == ball) {
            GameController.GoalDetected();
        }
    }
}
