using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Goalie : MonoBehaviour
{
    private static Goalie instance;
    private static Vector3 startPos = new Vector3(0f, 1.7f, 11f);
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
    private float trackSpeed = 2f;
    private float minX = -3.5f;
    private float maxX = 3.5f;

    public static bool IsWalkingUp { get; private set; } = false;
    private static Coroutine walkUpCoroutine;

    private static readonly Vector3 walkStartPos = new Vector3(10f, 1.7f, 9.2f);
    private static readonly Vector3 walkMidPos = new Vector3(0f, 1.7f, 9.2f);
    private static readonly Vector3 camStartPos = new Vector3(10f, 3f, -20f);
    private static readonly Vector3 camEndPos = new Vector3(0f, 2f, -20f);
    private const float camStartFov = 24;
    private const float camEndFov = 15f;
    private const float walkDuration = 4.5f;

    private void Awake() {
        instance = this;
        controller = GetComponent<CharacterController>();
        inputActions = new InputSystem_Actions();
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
        if (saving && dive) {
            speed *= 5;
            timer = 0f;
            dive = false;
        }
    }
    
    void FixedUpdate() {
        if (IsWalkingUp) return;

        if (saving) {
            if (moveDirection != Vector3.zero && controller != null && controller.enabled) {
                Vector3 move = transform.right * moveDirection.x + transform.forward * moveDirection.z;
                controller.Move(move * speed * Time.deltaTime);
            }
            if (timer < .25f) {
                timer += Time.deltaTime;
            } else if (timer < 1f) {
                speed = 1f;
                timer += Time.deltaTime;
            } else {
                speed = 5f;
            }
        } else if (timer > 0.5f) {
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
                float newX = transform.position.x + directionX * (trackSpeed * GameController.Game) * Time.deltaTime;
                newX = Mathf.Clamp(newX, minX, maxX);
                transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            }
        } else {
            timer += Time.deltaTime;
        }
    }

    public static void CallGoalie(int turn) {
        if (walkUpCoroutine != null && instance != null) {
            instance.StopCoroutine(walkUpCoroutine);
            walkUpCoroutine = null;
        }
        IsWalkingUp = false;

        if (turn == 0) {
            SetGoaliePosition(startPos);
            RandomSave();
        } else if (turn == 1) {
            saving = false;
            dive = false;
            speed = 5f;
            if (instance != null) {
                walkUpCoroutine = instance.StartCoroutine(GoalieWalkUpRoutine());
            } else {
                SetGoaliePosition(startPos);
                PlayerSave();
                dive = true;
            }
        }
    }

    private static void SetGoaliePosition(Vector3 pos) {
        if (instance != null && instance.controller != null) {
            instance.controller.enabled = false;
            goalkeeper.transform.position = pos;
            instance.controller.enabled = true;
        } else if (goalkeeper != null) {
            goalkeeper.transform.position = pos;
        }
    }

    private static IEnumerator GoalieWalkUpRoutine() {
        IsWalkingUp = true;
        Camera cam = Camera.main;
        float elapsed = 0f;

        SetGoaliePosition(walkStartPos);
        Vector3 previousPos = walkStartPos;

        if (cam != null) {
            cam.transform.position = camStartPos;
            cam.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            cam.fieldOfView = camStartFov;
        }

        while (elapsed < walkDuration) {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / walkDuration);
            Vector3 targetPos;

            if (progress < 0.50f) {
                float t = Mathf.SmoothStep(0f, 1f, progress / 0.50f);
                targetPos = Vector3.Lerp(walkStartPos, walkMidPos, t);
            } else if (progress < 0.65f) {
                float t = Mathf.SmoothStep(0f, 1f, (progress - 0.50f) / 0.15f);
                targetPos = Vector3.Lerp(walkMidPos, startPos, t);
            } else {
                float hopPhase = (progress - 0.65f) / 0.35f;
                float hopY = Mathf.Abs(Mathf.Sin(hopPhase * Mathf.PI * 2f)) * 0.35f;
                float hopX = Mathf.Sin(hopPhase * Mathf.PI * 2f) * 0.45f;
                targetPos = new Vector3(startPos.x + hopX, startPos.y + hopY, startPos.z);
            }

            if (instance.controller != null && instance.controller.enabled) {
                instance.controller.Move(targetPos - previousPos);
            } else {
                goalkeeper.transform.position = targetPos;
            }
            previousPos = targetPos;

            float camT = Mathf.SmoothStep(0f, 1f, progress);
            if (cam != null) {
                cam.transform.position = Vector3.Lerp(camStartPos, camEndPos, camT);
                cam.fieldOfView = Mathf.Lerp(camStartFov, camEndFov, camT);
            }

            yield return null;
        }

        SetGoaliePosition(startPos);
        if (cam != null) {
            cam.transform.position = camEndPos;
            cam.fieldOfView = camEndFov;
        }

        IsWalkingUp = false;
        walkUpCoroutine = null;
        PlayerSave();
        dive = true;
    }

    private static void RandomSave() {
        timer = 0f;
        saving = false;
        float x = Random.Range(-3.5f, 3.5f);
        diveTarget = new Vector3(x, 1.6f, 11f);
        SetGoaliePosition(startPos);
        diving = false;
        chasingBall = false;
        ballRb = GameObject.Find("Ball").GetComponent<Rigidbody>();
    }

    private static void PlayerSave() {
        saving = true;
    }
}