using UnityEngine;
using TMPro;

public class Scoreboard : MonoBehaviour
{
    public TMP_Text roundText;
    public TMP_Text scoreText;

    void Update()
    {
        if(GameController.GetMode() == "Game") {
            if(GameController.Round > 5) {
                roundText.text = "SUDDEN DEATH";
            } else {
                roundText.text = "Round " + (GameController.Round + 1) + " of 5";
            }
            scoreText.text = "Team A: " + GameController.Team0Goals + "  -  Team B: " + GameController.Team1Goals;
        } else if(GameController.GetMode() == "Shooting") {
            roundText.text = "Shooting Practice";
            scoreText.text = "Goals Scored: " + GameController.Team0Goals;
        } else if(GameController.GetMode() == "Goalie") {
            roundText.text = "Goalie Practice";
            scoreText.text = "Goals Allowed: " + GameController.Team1Goals;
        }
        
    }


}