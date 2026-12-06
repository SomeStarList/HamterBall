using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Playing, GameWin, GameOver, Paused }
    public GameState CurrentState { get; private set; } = GameState.Playing;

    [Header("UI Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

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
        CurrentState = GameState.Playing;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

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

    public void HandleWin()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.GameWin;

        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.PauseTimer();
        }

        UnlockCursor();

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        Debug.Log("[GameManager] Stage Cleared! YOU WIN!");
    }
    public void HandleGameOver()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.GameOver;
        UnlockCursor();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Debug.Log("[GameManager] Time's Up! GAME OVER!");
    }

    public void RestartStage()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextStage(string nextSceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}