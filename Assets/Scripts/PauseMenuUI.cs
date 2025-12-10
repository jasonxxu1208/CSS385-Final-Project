using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class PauseMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject audioPanel;
    public GameObject instructionPanel;

    [Header("Buttons")]
    public Button continueButton;
    public Button restartButton;
    public Button saveButton;
    public Button controlButton;
    public Button audioButton;
    public Button exitButton;

    private bool isPaused = false;

    void Start()
    {
        // Hook up buttons
        continueButton.onClick.AddListener(ResumeGame);
        restartButton.onClick.AddListener(RestartGame);
        saveButton.onClick.AddListener(SaveGame);
        exitButton.onClick.AddListener(ExitToMainMenu);
        controlButton.onClick.AddListener(ShowControls);
        audioButton.onClick.AddListener(ShowAudio);

        pausePanel.SetActive(false);
        audioPanel.SetActive(false);
        instructionPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        pausePanel.SetActive(true);
        audioPanel.SetActive(false);
        instructionPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        audioPanel.SetActive(false);
        instructionPanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    public void SaveGame()
    {
        SaveSystem.SaveGame(GameObject.FindWithTag("Player").transform);
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowControls()
    {
        instructionPanel.SetActive(true);
        audioPanel.SetActive(false);
    }

    public void ShowAudio()
    {
        audioPanel.SetActive(true);
        instructionPanel.SetActive(false);
    }
}