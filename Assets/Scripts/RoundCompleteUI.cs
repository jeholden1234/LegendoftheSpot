
using UnityEngine;
using TMPro;

public class RoundCompleteUI : MonoBehaviour {

    public static RoundCompleteUI Instance { 
        get; private set; 
    }

    [SerializeField] private GameObject roundCompletePanel;
    [SerializeField] private TMP_Text roundCompleteText;


    private void Awake() {
        Instance = this;
    }

    public void ShowRoundComplete(int nextGame) {
        switch (nextGame) {
            case 1:
                roundCompleteText.text = "You lost! Better luck next time...";
                break;
            case 2:
                roundCompleteText.text = "ADVANCED TO THE ROUND OF 16!";
                break;
            case 3:
                roundCompleteText.text = "ADVANCED TO THE QUARTERFINALS!";
                break;
            case 4:
                roundCompleteText.text = "ADVANCED TO THE SEMIFINALS!";
                break;
            case 5:
                roundCompleteText.text = "ADVANCED TO THE FINALS!";
                break;
            case 6:
                roundCompleteText.text = "TOURNAMENT CHAMPION!";
                break;
        }

        roundCompletePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ContinueGame() {
        roundCompletePanel.SetActive(false);
        Time.timeScale = 1f;

        GameController.ContinueNextRound();
    }
}
