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

    private void OnEnable()
    {
        inputActions.Player.Jump.performed += OnJumpPerformed;
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Jump.performed -= OnJumpPerformed;
        inputActions.Player.Disable();
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if(shooting) {
            BallMovement.SetBallMovement(true);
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
        BallMovement.SetBallMovement(false);
    }

    private static void RandomShot() {
        shooting = false;
        BallMovement.SetBallMovement(true);
    }
}
