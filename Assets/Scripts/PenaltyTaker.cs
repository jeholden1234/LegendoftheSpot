using UnityEngine;
using UnityEngine.InputSystem;

public class PenaltyTaker : MonoBehaviour
{
    private static bool shooting = false;
    private InputSystem_Actions inputActions;

    void Awake() {
        inputActions = new InputSystem_Actions();
        inputActions.Player.Jump.performed += OnJumpPerformed;
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if(shooting) {

        }
    }

    public static void CallPenaltyTaker(int turn) {
        BallMovement.ResetBall();
        if(turn == 0) {
            PlayerShot();
        } else if(turn == 1) {
            RandomShot();
        }
    }

    private static void PlayerShot() {
        shooting = true;
        GoalDetection.Shot();
    }

    private static void RandomShot() {
        shooting = false;
        GoalDetection.Shot();
    }
}
