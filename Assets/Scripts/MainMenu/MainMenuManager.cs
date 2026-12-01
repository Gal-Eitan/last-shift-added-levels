using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelSelectionPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Levels")]
    [SerializeField] private string[] levelScenes;

    [Header("Level Information")]
    [SerializeField] private string[] levelDescriptions;
    [SerializeField] private TMP_Text descriptionText;

    private int selectedLevel = 0;

    private void Start()
    {
        Time.timeScale = 1f;
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainPanel.SetActive(true);
        levelSelectionPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void OpenLevelSelection()
    {
        Debug.Log("Start Shift button pressed!");
        mainPanel.SetActive(false);
        levelSelectionPanel.SetActive(true);
        settingsPanel.SetActive(false);

        SelectLevel(0);
    }

    public void SelectLevel(int levelIndex)
    {
        if (levelIndex < 0 ||
            levelIndex >= levelScenes.Length)
        {
            return;
        }

        selectedLevel = levelIndex;

        if (levelIndex < levelDescriptions.Length)
        {
            descriptionText.text =
                levelDescriptions[levelIndex];
        }
        else
        {
            descriptionText.text = "";
        }
    }

    public void StartSelectedLevel()
    {
        if (selectedLevel < 0 ||
            selectedLevel >= levelScenes.Length)
        {
            return;
        }

        SceneManager.LoadScene(
            levelScenes[selectedLevel]
        );
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        levelSelectionPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}