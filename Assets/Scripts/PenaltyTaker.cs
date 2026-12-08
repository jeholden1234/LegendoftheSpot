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
    private static float timer = 0f;


    private static void PlayRandomKickSound()
    {
        if (instance != null && instance.kickSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, instance.kickSounds.Length);
            instance.kickAudioSource.PlayOneShot(instance.kickSounds[randomIndex]);
        }
    }


    void Awake() {
        instance = this; // Registers this PenaltyTaker so RandomShot can play audio

        inputActions = new InputSystem_Actions();
        indicator = GameObject.Find("ShotIndicator");
        startTime = Time.time;
        indicator.SetActive(false);
    }

    void FixedUpdate() {
        if(shooting) {
            float sine = Mathf.Sin((Time.time - startTime) * 2f);
            currentAngle = sine * maxAngle;
            indicator.transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
        }
        if(timer > 2f && timer < 3f) {
            RandomShot();
            timer = 3f;
        } else {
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
        if(!shooting) {
            return;
        }
        if(shooting) {
            // TODO: types of shots for player to choose from
            BallMovement.SetBallMovement(true, new Vector3(currentAngle * 10, Random.Range(10f, 150f), Random.Range(250f, 1500f)), Random.Range(-3f, 3f));
            PlayRandomKickSound();
            indicator.SetActive(false);
            shooting = false;
        }
    }

    public static void CallPenaltyTaker(int turn) {
        BallMovement.ResetBall();
        if(turn == 0) {
            PlayerShot();
        } else if(turn == 1) {
            timer = 0f;
        }
    }

    private static void PlayerShot() {
        indicator.SetActive(true);
        shooting = true;
        BallMovement.SetBallMovement(false, new Vector3(0f, 0f, 0f), 0f);
    }

    private static void RandomShot() {
        shooting = false;
        BallMovement.SetBallMovement(true, new Vector3(Random.Range(-250f, 250f), Random.Range(10f, 150f), Random.Range(250f, 1500f)), Random.Range(-3f, 3f));
        PlayRandomKickSound();
    }
}
