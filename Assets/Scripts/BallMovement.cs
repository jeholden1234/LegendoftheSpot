using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private static Vector3 initBallPosition = new Vector3(0f, 1.1f, 0f);
    private static GameObject ball;
    private static bool movement = true;
    private static Rigidbody rb;
    
    void Awake() {
        ball = GameObject.Find("Ball");
        rb = ball.GetComponent<Rigidbody>();
    }
    void FixedUpdate()
    {
        if(movement) {
            rb.AddForce(transform.forward * 5f, ForceMode.Force);
        }
    }

    public static void ResetBall() {
        
        ball.transform.position = initBallPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    public static void SetBallMovement(bool set) {
        movement = set;
        if(set) {
            GoalDetection.Shot();
        }
    }
}
