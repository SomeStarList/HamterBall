using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Playing, GameWin, GameOver, Paused }
    public GameState CurrentState { get; private set; } = GameState.Playing;

    [Header("UI Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private LeaderboardUI leaderboardUI;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        CurrentState = GameState.Playing;

        LockCursor();

        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.OnTimeExpired.AddListener(HandleGameOver);
        }
    }

    private void OnDestroy()
    {
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.OnTimeExpired.RemoveListener(HandleGameOver);
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (CurrentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (CurrentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;

        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.PauseTimer();
        }

        UnlockCursor();

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        Debug.Log("[GameManager] Game Paused.");
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused) return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;

        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.StartTimer();
        }

        LockCursor();

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Debug.Log("[GameManager] Game Resumed.");
    }

    public void HandleWin()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.GameWin;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWin();
        }

        float remainingTime = 0f;
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.PauseTimer();
            remainingTime = TimerManager.Instance.GetCurrentTime();
        }

        UnlockCursor();

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (leaderboardUI != null)
        {
            leaderboardUI.DisplayPlayerResult(remainingTime);
        }

        Debug.Log("[GameManager] Stage Cleared! YOU WIN!");
    }

    public void HandleGameOver()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.GameOver;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopTimerWarning();
            AudioManager.Instance.StopHoldRSound();
            AudioManager.Instance.PlayGameOver();
        }

        UnlockCursor();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Debug.Log("[GameManager] Time's up! GAME OVER!");
    }

    public void RestartStage()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu(string mainMenuSceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void LoadNextStage(string nextSceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}