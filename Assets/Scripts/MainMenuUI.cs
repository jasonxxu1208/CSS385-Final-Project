using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject audioPanel;
    public GameObject instructionPanel;

    [Header("Buttons")]
    public Button startButton;
    public Button continueButton;
    public Button controlButton;
    public Button audioButton;
    public Button exitButton;

    private void Start()
    {
        // Ensure correct initial UI
        mainPanel.SetActive(true);
        audioPanel.SetActive(false);
        instructionPanel.SetActive(false);

        // Disable Continue if no saved game
        if (!PlayerPrefs.HasKey("SavedGame"))
            continueButton.interactable = false;

        // Button bindings
        startButton.onClick.AddListener(StartGame);
        continueButton.onClick.AddListener(ContinueGame);
        controlButton.onClick.AddListener(ShowControls);
        audioButton.onClick.AddListener(ShowAudio);
        exitButton.onClick.AddListener(ExitGame);

        AudioManager.Instance.PlayMenuMusic();
    }

    private void StartGame()
    {
        // Fresh game override
        PlayerPrefs.DeleteKey("SavedGame");
        SceneManager.LoadScene("GameScene");
    }

    private void ContinueGame()
    {
        if (PlayerPrefs.HasKey("SavedGame"))
        {
            SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.Log("No save data found.");
        }
    }

    private void ShowControls()
    {
        audioPanel.SetActive(false);
        instructionPanel.SetActive(true);
    }

    private void ShowAudio()
    {
        instructionPanel.SetActive(false);
        audioPanel.SetActive(true);
    }

    public void ReturnToMainPanel()
    {
        audioPanel.SetActive(false);
        instructionPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
