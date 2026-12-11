using UnityEngine;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{

    [Header("Player Current Result Section (Bottom)")]
    [SerializeField] private TextMeshProUGUI myRankText;
    [SerializeField] private TextMeshProUGUI myNameText;
    [SerializeField] private TextMeshProUGUI myTimeText;

    [Header("Default Player Info")]
    [SerializeField] private string defaultPlayerName = "You";


    public void DisplayPlayerResult(float finalTime, string playerName = "")
    {
        string displayName = string.IsNullOrEmpty(playerName) ? defaultPlayerName : playerName;

        if (myRankText != null) myRankText.text = "-";
        if (myNameText != null) myNameText.text = displayName;
        if (myTimeText != null) myTimeText.text = FormatTime(finalTime);
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        int milliseconds = Mathf.FloorToInt((timeInSeconds * 100f) % 100f);
        return string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
    }
}