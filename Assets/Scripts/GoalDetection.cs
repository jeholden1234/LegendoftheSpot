using UnityEngine;

public class GoalDetection : MonoBehaviour
{
    [SerializeField] private Collider ball;

    private void OnTriggerEnter(Collider other) {
        if (other == ball || other.gameObject.name == "Ball") {
            BallMovement.TriggerGoal();
        }
    }
}