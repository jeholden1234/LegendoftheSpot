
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
        SceneManager.LoadScene("Stadium");
        GameController.SetMode("Goalie");
    }

    public void StartShooting()
    {
        SceneManager.LoadScene("Stadium");
        GameController.SetMode("Shooting");

    }
}

