using UnityEngine;

public class BallMovement : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.Translate(0f, 0f, .01f);
        transform.Rotate(1f, 0f, 0f);
    }
}
