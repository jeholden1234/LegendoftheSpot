
using UnityEngine;

public class AutoStartHeadCoach : MonoBehaviour
{
    private void Start()
    {
        // Wait briefly for the dialogue system to initialize.
        Invoke(nameof(StartGreeting), 0.1f);
    }

    private void StartGreeting()
    {
        GetComponent<NPCController>().Interact();
    }
}
