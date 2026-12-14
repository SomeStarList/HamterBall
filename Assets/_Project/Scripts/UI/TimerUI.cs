using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Warning Color Settings")]
    [SerializeField] private float warningThreshold = 10f;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color warningColor = Color.red;

    private bool hasPlayedWarning = false;

    private void Update()
    {
        if (TimerManager.Instance != null)
        {
            UpdateTimerDisplay(TimerManager.Instance.GetCurrentTime());
        }
    }

    private void UpdateTimerDisplay(float timeRemaining)
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        int milliseconds = Mathf.FloorToInt((timeRemaining * 100f) % 100f);

        timerText.text = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);

        bool isPlaying = GameManager.Instance == null || GameManager.Instance.CurrentState == GameManager.GameState.Playing;

        if (timeRemaining <= warningThreshold && timeRemaining > 0f)
        {
            timerText.color = warningColor;

            if (isPlaying)
            {
                if (!hasPlayedWarning)
                {
                    hasPlayedWarning = true;
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayTimerWarning();
                    }
                }
            }
            else
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.StopTimerWarning();
                }
            }
        }
        else
        {
            timerText.color = normalColor;

            if (hasPlayedWarning)
            {
                hasPlayedWarning = false;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.StopTimerWarning();
                }
            }
        }
    }

    private void OnDisable()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopTimerWarning();
        }
    }
}