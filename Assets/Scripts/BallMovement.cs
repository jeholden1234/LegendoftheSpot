using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private static Vector3 initBallPosition = new Vector3(0f, 1.1f, 0f);
    private static GameObject ball;

    void Start() {
        ball = GameObject.Find("Ball");
    }
    
    void Update()
    {
        transform.Translate(0f, 0f, .05f);
        transform.Rotate(.01f, 0f, 0f);
    }

    public static void ResetBall() {
        ball.transform.position = initBallPosition;
    }
}
