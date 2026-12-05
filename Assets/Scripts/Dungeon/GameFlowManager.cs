using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    private enum GameState
    {
        Playing,
        Paused,
        GameOver
    }

    [Header("UI Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text highestFloorText;

    [Header("UI Button Names")]
    [SerializeField] private string resumeButtonName = "ResumeButton";
    [SerializeField] private string restartButtonName = "RestartButton";
    [SerializeField] private string mainMenuButtonName = "MainMenuButton";

    [Header("Scene Object Names")]
    [SerializeField] private string pausePanelName = "PausePanel";
    [SerializeField] private string gameOverPanelName = "GameOverPanel";
    [SerializeField] private string highestFloorTextName = "HighestFloorText";

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Dungeon")]
    [SerializeField] private GenerateDungeon dungeonGenerator;

    private GameState currentState = GameState.Playing;
    private int highestFloorReached = 1;

    public bool IsPaused => currentState == GameState.Paused;
    public bool IsGameOver => currentState == GameState.GameOver;

    private bool isLoadingScene;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        currentState = GameState.Playing;

        RefreshSceneReferences();
        HideAllPanels();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("SCENE EVENT: " + scene.name + " loaded.");

        isLoadingScene = false;
        Time.timeScale = 1f;
        currentState = GameState.Playing;
        highestFloorReached = 1;

        RefreshSceneReferences();
        HideAllPanels();
        ConnectButtons();

        if (scene.name == mainMenuSceneName)
            return;

        if (dungeonGenerator != null)
            dungeonGenerator.StartNewRun();
    }

    private void RefreshSceneReferences()
    {
        pausePanel = FindSceneObject(pausePanelName);
        gameOverPanel = FindSceneObject(gameOverPanelName);

        GameObject highestFloorObject = FindSceneObject(highestFloorTextName);

        highestFloorText = highestFloorObject != null
            ? highestFloorObject.GetComponent<TMP_Text>()
            : null;

        dungeonGenerator = FindFirstObjectByType<GenerateDungeon>();

        if (pausePanel == null)
            Debug.LogWarning("GameFlowManager: Pause Panel not found.");

        if (gameOverPanel == null)
            Debug.LogWarning("GameFlowManager: Game Over Panel not found.");

        if (highestFloorText == null)
            Debug.LogWarning("GameFlowManager: Highest Floor Text not found.");

        if (dungeonGenerator == null)
            Debug.LogWarning("GameFlowManager: Dungeon Generator not found.");
    }

    private GameObject FindSceneObject(string objectName)
    {
        if (string.IsNullOrEmpty(objectName))
            return null;

        GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in objects)
        {
            if (obj.name != objectName)
                continue;

            if (!obj.scene.IsValid() || !obj.scene.isLoaded)
                continue;

            return obj;
        }

        return null;
    }

    private void ConnectButtons()
    {
        ConnectButton(resumeButtonName, ResumeGame);
        ConnectButton(restartButtonName, RestartGame);
        ConnectButton(mainMenuButtonName, ReturnToMainMenu);

        ConnectButton("RetryButton", RestartGame);
    }

    private void ConnectButton(string objectName, UnityEngine.Events.UnityAction action)
    {
        GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in objects)
        {
            if (obj.name != objectName)
                continue;

            if (!obj.scene.IsValid() || !obj.scene.isLoaded)
                continue;

            Button button = obj.GetComponent<Button>();

            if (button == null)
                continue;

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);

            Debug.Log("GameFlowManager: Connected " + objectName + " on " + obj.transform.parent.name);
        }
    }

    private void HideAllPanels()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    public void TogglePause()
    {
        if (currentState == GameState.GameOver)
            return;

        if (currentState == GameState.Paused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Paused;
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PauseMusic();

        if (pausePanel != null)
            pausePanel.SetActive(true);
        else
            Debug.LogError("GameFlowManager: Pause Panel reference is missing.");
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused)
            return;

        currentState = GameState.Playing;
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.ResumeMusic();

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void GameOver()
    {
        if (currentState == GameState.GameOver)
            return;

        highestFloorReached = dungeonGenerator != null
            ? dungeonGenerator.CurrentFloor
            : 1;

        currentState = GameState.GameOver;
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PauseMusic();

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (highestFloorText != null)
            highestFloorText.text = "HIGHEST FLOOR REACHED: " + highestFloorReached;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        else
            Debug.LogError("GameFlowManager: Game Over Panel reference is missing.");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.StartNewRunMusic();

        int sceneIndex = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);
    }

    public void ReturnToMainMenu()
    {
        if (isLoadingScene)
        {
            Debug.LogWarning("MAIN MENU: Transition already in progress.");
            return;
        }

        isLoadingScene = true;

        Debug.Log("MAIN MENU: Starting transition.");

        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopAllAudio();

        AsyncOperation operation = SceneManager.LoadSceneAsync(mainMenuSceneName, LoadSceneMode.Single);

        if (operation == null)
        {
            Debug.LogError("MAIN MENU: Failed to create loading operation.");
            isLoadingScene = false;
            return;
        }

        operation.completed += completedOperation =>
        {
            Debug.Log("MAIN MENU: Loading operation completed.");
        };
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopAllAudio();

        Application.Quit();
    }
}
