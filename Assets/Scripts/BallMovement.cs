using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private static Vector3 initBallPosition = new Vector3(0f, 1.1f, 0f);
    private static GameObject ball;
    private static bool movement = true;
    private static bool intialShot = false;
    private static Rigidbody rb;
    private static float curve = 0f;
    private static Vector3 shot = new Vector3(0f, 0f, 0f);

    private static bool shotInProgress = false;
    private static float shotTimer = 0f;
    private const float MaxShotDuration = 4f;

    private struct ReplayFrame {
        public float time;
        public Vector3 ballPos;
        public Quaternion ballRot;
        public Vector3 goaliePos;
        public Quaternion goalieRot;
        public Vector3 takerPos;
        public Quaternion takerRot;
    }

    private static List<ReplayFrame> recordedFrames = new List<ReplayFrame>();
    private static bool isRecording = false;
    private static float recordStartTime;
    private static Transform goalieTransform;
    private static CharacterController goalieController;
    private static Transform takerTransform;

    void Awake() {
        ball = GameObject.Find("Ball");
        rb = ball.GetComponent<Rigidbody>();

        GameObject goalieObj = GameObject.Find("Goalie");
        if (goalieObj != null) {
            goalieTransform = goalieObj.transform;
            goalieController = goalieObj.GetComponent<CharacterController>();
        }

        GameObject takerObj = GameObject.Find("PenaltyTaker");
        if (takerObj != null) {
            takerTransform = takerObj.transform;
        }
    }

    void Update() {
        if (!shotInProgress) return;

        shotTimer -= Time.deltaTime;
        if (!(shotTimer > 0f)) {
            TriggerMiss();
        }
    }

    void FixedUpdate() {
        if (movement) {
            if (intialShot) {
                rb.AddForce(shot, ForceMode.Force);
                intialShot = false;
            }
            rb.AddForce(new Vector3(curve, 0f, 0f), ForceMode.Force);
        }

        if (isRecording) {
            RecordFrame();
        }
    }

    private static void RecordFrame() {
        recordedFrames.Add(new ReplayFrame {
            time = Time.time - recordStartTime,
            ballPos = ball.transform.position,
            ballRot = ball.transform.rotation,
            goaliePos = goalieTransform != null ? goalieTransform.position : Vector3.zero,
            goalieRot = goalieTransform != null ? goalieTransform.rotation : Quaternion.identity,
            takerPos = takerTransform != null ? takerTransform.position : Vector3.zero,
            takerRot = takerTransform != null ? takerTransform.rotation : Quaternion.identity
        });
    }

    void OnCollisionEnter(Collision other) {
        curve = 0f;
    }

    void OnTriggerEnter(Collider other) {
        if (!shotInProgress) return;

        if (other.gameObject.name == "missHitbox") {
            TriggerMiss();
        } else if (other.gameObject.name == "Goalie") {
            rb.AddForce(new Vector3(0f, 0f, -1000f), ForceMode.Force);
            TriggerMiss();
        }
    }

    public static void TriggerGoal() {
        if (!shotInProgress) return;

        if (isRecording) {
            RecordFrame();
        }
        shotInProgress = false;
        isRecording = false;
        GameController.GoalDetected();
    }

    private static void TriggerMiss() {
        if (isRecording) {
            RecordFrame();
        }
        shotInProgress = false;
        isRecording = false;
        GameController.GoalMissed();
    }

    public static void ResetBall() {
        shotInProgress = false;
        isRecording = false;
        rb.isKinematic = false;
        ball.transform.position = initBallPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    public static void SetBallMovement(bool set, Vector3 shotType, float ballCurve) {
        curve = ballCurve;
        shot = shotType;
        movement = set;
        if (set) {
            intialShot = true;
            shotInProgress = true;
            shotTimer = MaxShotDuration;
            recordedFrames.Clear();
            recordStartTime = Time.time;
            isRecording = true;
            RecordFrame();
        }
    }

    public static IEnumerator PlayShotReplay(float playbackSpeed = 0.1f) {
        if (isRecording) {
            RecordFrame();
        }
        isRecording = false;
        shotInProgress = false;

        if (!(recordedFrames.Count > 1)) {
            yield break;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        bool hadController = goalieController != null && goalieController.enabled;
        if (hadController) goalieController.enabled = false;
        float totalDuration = recordedFrames[recordedFrames.Count - 1].time;
        float replayElapsed = 0f;
        int frameIndex = 0;

        while (totalDuration > replayElapsed) {
            replayElapsed += Time.deltaTime * playbackSpeed;

            while (recordedFrames.Count - 2 > frameIndex && replayElapsed > recordedFrames[frameIndex + 1].time) {
                frameIndex++;
            }

            ReplayFrame a = recordedFrames[frameIndex];
            ReplayFrame b = recordedFrames[frameIndex + 1];
            float segmentLength = b.time - a.time;
            float t = segmentLength > 0f ? Mathf.Clamp01((replayElapsed - a.time) / segmentLength) : 0f;
            ball.transform.position = Vector3.Lerp(a.ballPos, b.ballPos, t);
            ball.transform.rotation = Quaternion.Slerp(a.ballRot, b.ballRot, t);

            if (goalieTransform != null) {
                goalieTransform.position = Vector3.Lerp(a.goaliePos, b.goaliePos, t);
                goalieTransform.rotation = Quaternion.Slerp(a.goalieRot, b.goalieRot, t);
            }
            if (takerTransform != null) {
                takerTransform.position = Vector3.Lerp(a.takerPos, b.takerPos, t);
                takerTransform.rotation = Quaternion.Slerp(a.takerRot, b.takerRot, t);
            }

            yield return null;
        }

        if (hadController) goalieController.enabled = true;
        rb.isKinematic = false;
    }
}