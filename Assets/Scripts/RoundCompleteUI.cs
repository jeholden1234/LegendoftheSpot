
using UnityEngine;

public class RoundCompleteUI : MonoBehaviour
{
    public static RoundCompleteUI Instance { get; private set; }

    [SerializeField] private GameObject roundCompletePanel;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowRoundComplete(int nextRound)
    {
        roundCompletePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ContinueGame()
    {
        roundCompletePanel.SetActive(false);
        Time.timeScale = 1f;

        GameController.ContinueNextRound();
    }
}
