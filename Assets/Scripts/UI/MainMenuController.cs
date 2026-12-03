
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject characterPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject aboutPanel;
    [SerializeField] private GameObject confirmationPanel;

    private void Start()
    {
        CloseAllPanels();
    }

    public void StartNewRun()
    {
        SceneManager.LoadScene("Dungeon");
    }

    public void OpenCharacters()
    {
        CloseAllPanels();
        characterPanel.SetActive(true);
    }

    public void OpenSettings()
    {
        CloseAllPanels();
        settingsPanel.SetActive(true);
    }

    public void OpenAbout()
    {
        CloseAllPanels();
        aboutPanel.SetActive(true);
    }

    public void OpenQuitConfirmation()
    {
        CloseAllPanels();
        confirmationPanel.SetActive(true);
    }

    public void CloseAllPanels()
    {
        characterPanel.SetActive(false);
        settingsPanel.SetActive(false);
        aboutPanel.SetActive(false);
        confirmationPanel.SetActive(false);
    }

    public void ClosePanel()
    {
        CloseAllPanels();
    }

    public void ConfirmQuit()
    {
        Application.Quit();
    }
}
