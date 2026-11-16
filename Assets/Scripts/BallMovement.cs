using UnityEngine;

public class BallMovement : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.Translate(0f, 0f, .05f);
        transform.Rotate(.01f, 0f, 0f);
    }
}
