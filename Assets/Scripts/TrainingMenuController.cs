
using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainingMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuButtons;
    [SerializeField] private GameObject trainingPanel;

    public void OpenTraining()
    {
        mainMenuButtons.SetActive(false);
        trainingPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        trainingPanel.SetActive(false);
        mainMenuButtons.SetActive(true);
    }

    public void StartGoalkeeping()
    {
        // Your friend will connect the actual training function here.
        Debug.Log("Starting Goalkeeping Training");
    }

    public void StartShooting()
    {
        // Your friend will connect the actual training function here.
        Debug.Log("Starting Shooting Training");
    }
}

