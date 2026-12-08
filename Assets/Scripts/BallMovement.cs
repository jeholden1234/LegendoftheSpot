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
    
    void Awake() {
        ball = GameObject.Find("Ball");
        rb = ball.GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if(movement) {
            if(intialShot) {
                rb.AddForce(shot, ForceMode.Force);
                intialShot = false;
            }
            rb.AddForce(new Vector3(curve, 0f, 0f), ForceMode.Force);
        }
    }

    void OnCollisionEnter(Collision other) {
        curve = 0f;
    }

    void OnTriggerEnter(Collider other) {
        if(other.gameObject.name == "missHitbox") {
            GameController.GoalMissed();
        }
        if(other.gameObject.name == "Goalie") {
            rb.AddForce(new Vector3(0f, 0f, -1000f), ForceMode.Force);
            GameController.GoalMissed();
        }
    }

    public static void ResetBall() {
        
        ball.transform.position = initBallPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    public static void SetBallMovement(bool set, Vector3 shotType, float ballCurve) {
        curve = ballCurve;
        shot = shotType;
        movement = set;
        if(set) {
            intialShot = true;
            GoalDetection.Shot();
        }
    }
}
