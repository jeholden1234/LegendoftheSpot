using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PenaltyTaker : MonoBehaviour
{
    [SerializeField] private AudioSource kickAudioSource;
    [SerializeField] private AudioClip[] kickSounds;
    private static PenaltyTaker instance;

    private static bool shooting = false;
    private InputSystem_Actions inputActions;
    private static GameObject indicator;
    private static float maxAngle = 25f;
    private static float currentAngle = 0f;
    private float startTime;
    private static float timer = 3f;
    
    private static Camera mainCam;
    private static Vector3 penaltySpotPos;
    private static Coroutine walkUpCoroutine;

    private static readonly Vector3 camStartPos = new Vector3(0f, 5f, -30f);
    private static readonly Quaternion camStartRot = Quaternion.Euler(15f, 0f, 0f);
    private const float camStartFov = 48f;

    private static readonly Vector3 camEndPos = new Vector3(0f, 3f, -20f);
    private static readonly Quaternion camEndRot = Quaternion.Euler(0f, 0f, 0f);
    private const float camEndFov = 24f; 

    private const float walkDuration = 8f;

    private static void PlayRandomKickSound()
    {
        if (instance != null && instance.kickSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, instance.kickSounds.Length);
            instance.kickAudioSource.PlayOneShot(instance.kickSounds[randomIndex]);
        }
    }
    
    void Awake() {
        instance = this;
        inputActions = new InputSystem_Actions();
        indicator = GameObject.Find("ShotIndicator");
        startTime = Time.time;
        indicator.SetActive(false);
        GameObject camObj = GameObject.Find("Main Camera");
        if (camObj != null) {
            mainCam = camObj.GetComponent<Camera>();
        }
        penaltySpotPos = transform.position;
    }

    void FixedUpdate() {
        if (shooting) {
            float sine = Mathf.Sin((Time.time - startTime) * GameController.Game);
            currentAngle = sine * maxAngle;
            indicator.transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
        }
        if (Goalie.IsWalkingUp) return;
        if (timer > 2f && timer < 3f) {
            RandomShot();
            timer = 3f;
        } else if (timer <= 2f) {
            timer += Time.deltaTime;
        }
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
        if (!shooting) {
            return;
        }
        BallMovement.SetBallMovement(true, new Vector3(currentAngle * 10, Random.Range(10f, 150f), Random.Range(250f, 1500f)), Random.Range(-3f, 3f));
        PlayRandomKickSound();
        indicator.SetActive(false);
        shooting = false;
    }

    public static void CallPenaltyTaker(int turn) {
        BallMovement.ResetBall();
        if (walkUpCoroutine != null && instance != null) {
            instance.StopCoroutine(walkUpCoroutine);
            walkUpCoroutine = null;
        }

        if (turn == 0) {
            timer = 3f;
            PlayerShot();
        } else if (turn == 1) {
            shooting = false;
            indicator.SetActive(false);
            if (instance != null) {
                instance.transform.position = penaltySpotPos;
            }
            timer = 0f;
        }
    }

    private static void PlayerShot() {
        shooting = false;
        indicator.SetActive(false);
        BallMovement.SetBallMovement(false, Vector3.zero, 0f);
        if (instance != null) {
            walkUpCoroutine = instance.StartCoroutine(WalkUpRoutine());
        }
    }

    private static IEnumerator WalkUpRoutine() {
        Vector3 takerStartPos = penaltySpotPos + new Vector3(0f, 0f, -10f);
        float elapsed = 0f;
        if (mainCam != null) {
            mainCam.transform.position = camStartPos;
            mainCam.transform.rotation = camStartRot;
            mainCam.fieldOfView = camStartFov;
        }
        instance.transform.position = takerStartPos;
        while (elapsed < walkDuration) {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / walkDuration));
            if (mainCam != null) {
                mainCam.transform.position = Vector3.Lerp(camStartPos, camEndPos, t);
                mainCam.transform.rotation = Quaternion.Slerp(camStartRot, camEndRot, t);
                mainCam.fieldOfView = Mathf.Lerp(camStartFov, camEndFov, t);
            }

            instance.transform.position = Vector3.Lerp(takerStartPos, penaltySpotPos, t);

            yield return null;
        }
        if (mainCam != null) {
            mainCam.transform.position = camEndPos;
            mainCam.transform.rotation = camEndRot;
            mainCam.fieldOfView = camEndFov;
        }
        instance.transform.position = penaltySpotPos;
        instance.startTime = Time.time;
        indicator.SetActive(true);
        shooting = true;
        walkUpCoroutine = null;
    }

    private static void RandomShot() {
        shooting = false;
        BallMovement.SetBallMovement(true, new Vector3(Random.Range(-250f, 250f), Random.Range(10f, 150f), Random.Range(250f, 1500f)), Random.Range(-3f, 3f));
        PlayRandomKickSound();
    }
}