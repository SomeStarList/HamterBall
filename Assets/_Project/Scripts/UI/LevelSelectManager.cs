using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelectManager : MonoBehaviour
{
    [Header("Navigation Settings")]
    [Tooltip("ชื่อ Scene หน้าหลักสำหรับปุ่ม Back")]
    [SerializeField] private string mainMenuSceneName = "Mainmenu";

    [Header("Popup Settings")]
    [SerializeField] private GameObject comingSoonPopup;
    

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (comingSoonPopup != null)
        {
            comingSoonPopup.SetActive(false);
        }
    }

    public void LoadLevel(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning($"[LevelSelectManager] Scene '{sceneName}' ยังไม่มีใน Build Settings -> เปิด Popup");
            ShowPopup();
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void ShowPopup()
    {
        if (comingSoonPopup != null)
        {
            comingSoonPopup.SetActive(true);
        }
    }

    public void ClosePopup()
    {
        if (comingSoonPopup != null)
        {
            comingSoonPopup.SetActive(false);
        }
    }

    public void BackToMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError("[LevelSelectManager] ยังไม่ได้ระบุชื่อ Scene หน้า Mainmenu!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}