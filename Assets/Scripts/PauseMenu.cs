
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseBlurBackground;
    [SerializeField] private RawImage pauseBlurImage;

    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isPaused;

    void Start()
    {
        SetPaused(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetPaused(!isPaused);
        }
    }

    public void PauseGame() => SetPaused(true);

    public void ResumeGame() => SetPaused(false);

    public void RestartGame()
    {
        GameController.RestartMatch();
        SetPaused(false);
    }

    public void GoHome()
    {
        GameController.currentNPC.gameObject.SetActive(false);
        if(GameController.GetMode() != "Game") {
            GameController.RestartMatch();
        }
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(mainMenuSceneName);
        SceneManager.UnloadSceneAsync("Stadium");
    }

    private void SetPaused(bool pause)
    {
        if (pause)
        {
            if (isPaused) return;

            isPaused = true;
            StartCoroutine(CaptureAndPause());
        }
        else
        {
            isPaused = false;
            Time.timeScale = 1f;

            pausePanel.SetActive(false);
            pauseBlurBackground.SetActive(false);
        }
    }

    private IEnumerator CaptureAndPause()
    {
        // Wait until the current frame finishes rendering.
        yield return new WaitForEndOfFrame();

        // Capture the screen, including the scoreboard UI.
        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();

        // Display the captured image through the blur material.
        pauseBlurImage.texture = screenshot;

        // Show the blurred background and pause menu.
        pauseBlurBackground.SetActive(true);
        pausePanel.SetActive(true);

        // Freeze gameplay.
        Time.timeScale = 0f;
    }
}
