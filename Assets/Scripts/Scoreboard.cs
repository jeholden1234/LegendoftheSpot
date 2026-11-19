using UnityEngine;
using TMPro;

public class Scoreboard : MonoBehaviour
{
    public TMP_Text roundText;
    public TMP_Text scoreText;

    void Update()
    {
        roundText.text = "Round " + (GameController.Round + 1) + " of 5";
        scoreText.text = "Team 0: " + GameController.Team0Goals + "  -  Team 1: " + GameController.Team1Goals;
    }


}