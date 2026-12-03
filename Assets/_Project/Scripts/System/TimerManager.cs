using UnityEngine;
using UnityEngine.Events;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance { get; private set; }

    [Header("Timer Settings")]
    [Tooltip("เวลาเริ่มต้นของด่าน (วินาที)")]
    [SerializeField] private float StartTime = 60f;

    [Header("Events (Optional UI Integration)")]
    public UnityEvent<float> OnTimerUpdated;
    public UnityEvent OnTimeExpired;

    private float currentTime;
    private bool isTimerRunning = false;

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
        ResetTimer();
        StartTimer();
    }

    private void Update()
    {
        if (!isTimerRunning) return;

        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 0f)
            {
                currentTime = 0f;
                isTimerRunning = false;
                OnTimeExpired?.Invoke();
                Debug.Log("[TimerManager] Time Expired! Game Over.");
            }

            OnTimerUpdated?.Invoke(currentTime);
        }
    }

    public void StartTimer() => isTimerRunning = true;
    public void PauseTimer() => isTimerRunning = false;
    public void ResetTimer()
    {
        currentTime = StartTime;
        OnTimerUpdated?.Invoke(currentTime);
    }

    public void AddTime(float amount)
    {
        currentTime += amount;
        OnTimerUpdated?.Invoke(currentTime);
        Debug.Log($"[TimerManager] Added {amount} seconds. Current time: {currentTime}");
    }

    public float GetCurrentTime() => currentTime;

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        int milliseconds = Mathf.FloorToInt((currentTime * 100f) % 100f);
        return string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
    }
}