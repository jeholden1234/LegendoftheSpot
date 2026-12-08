using UnityEngine;
using UnityEngine.InputSystem;

public class Goalie : MonoBehaviour
{
    private static Vector3 startPos = new Vector3(0f, 1.6f, 11f);
    private static bool saving = false;
    private Vector3 moveDirection;
    private static GameObject goalkeeper;
    private static float speed = 5f;
    private static float timer;
    private static bool dive;
    private CharacterController controller;
    private InputSystem_Actions inputActions;
    private Transform ball;
    private static Vector3 diveTarget;
    private static bool diving = false;
    private static bool chasingBall = false;
    private static Rigidbody ballRb;
    private float diveSpeed = 2f;
    private float trackSpeed = 5f;
    private float minX = -3.5f;
    private float maxX = 3.5f;

    private void Awake() {
        controller = GetComponent<CharacterController>();
        inputActions = new InputSystem_Actions();
        ball = GameObject.Find("Ball").transform;
        goalkeeper = GameObject.Find("Goalie");
    }

    void Start() {
        ball = GameObject.Find("Ball").transform;
        goalkeeper = GameObject.Find("Goalie");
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
        } else if(timer > 0.5f){
            if (!diving && !chasingBall) {
                if (ballRb != null && ballRb.linearVelocity.magnitude > 0.5f)
                {
                    diving = true;
                }
            }
            
            if (diving) {
                float newX = Mathf.MoveTowards(
                    transform.position.x,
                    diveTarget.x,
                    diveSpeed * Time.deltaTime
                );
                transform.position = new Vector3(newX, transform.position.y, transform.position.z);
                if (Mathf.Abs(transform.position.x - diveTarget.x) < 0.1f)
                {
                    diving = false;
                    chasingBall = true;
                }
                return;
            }

            if (chasingBall) {
                float directionX = Mathf.Sign(ballRb.transform.position.x - transform.position.x);
                float newX = transform.position.x + directionX * trackSpeed * Time.deltaTime;
                newX = Mathf.Clamp(newX, minX, maxX);
                transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            }
        } else {
            timer += Time.deltaTime;
        }
    }

    public static void CallGoalie(int turn) {
        goalkeeper.transform.position = startPos;
        if(turn == 0) {
            RandomSave();
        } else if(turn == 1) {
            PlayerSave();
            dive = true;
        }
    }

    private static void RandomSave() {
        timer = 0f;
        saving = false;
        float x = Random.Range(-3.5f, 3.5f);
        diveTarget = new Vector3(x, 1.6f, 11f);
        goalkeeper.transform.position = startPos;
        diving = false;
        chasingBall = false;
        ballRb = GameObject.Find("Ball").GetComponent<Rigidbody>();
    }

    private static void PlayerSave() {
        saving = true;
    }
}
