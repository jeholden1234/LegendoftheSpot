using UnityEngine;
using UnityEngine.InputSystem;

public class Goalie : MonoBehaviour
{
    private static Vector3 startPos = new Vector3(0f, 1.6f, 11f);
    private static GameObject goalkeeper;
    private static bool saving = false;
    private Vector3 moveDirection;
    private static float speed = 5f;
    private static float timer;
    private static bool dive;
    private CharacterController controller;
    private InputSystem_Actions inputActions;

    private void Awake() {
        controller = GetComponent<CharacterController>();
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable() {
        inputActions.Player.Enable();
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += ctx => moveDirection = Vector3.zero;
        inputActions.Player.Jump.performed += OnJumpPerformed;
    }

    private void OnDisable() {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Jump.performed -= OnJumpPerformed;
        inputActions.Player.Disable();
    }

    private void OnMove(InputAction.CallbackContext context) {
        Vector2 input = context.ReadValue<Vector2>();
        moveDirection = new Vector3(input.x, 0, 0);
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if(saving && dive) {
            speed *= 5;
            timer = 0f;
            dive = false;
        }
    }
    
    void FixedUpdate() {
        if(saving) {
            if (moveDirection != Vector3.zero) {
                Vector3 move = transform.right * moveDirection.x + transform.forward * moveDirection.z;
                controller.Move(move * speed * Time.deltaTime);
            }
            if(timer < .25f) {
                timer += Time.deltaTime;
            } else if(timer < 1f) {
                speed = 1f;
                timer += Time.deltaTime;
            } else {
                speed = 5f;
            }
        }
    }

    public static void CallGoalie(int turn) {
        goalkeeper = GameObject.Find("Goalie");
        goalkeeper.transform.position = startPos;
        if(turn == 0) {
            RandomSave();
        } else if(turn == 1) {
            PlayerSave();
            dive = true;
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
