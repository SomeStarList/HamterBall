using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string firstLevelSceneName = "LevelSelect";

    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject shopPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowMainMenu();
    }

    public void OnPlayButtonClicked()
    {
        if (string.IsNullOrEmpty(firstLevelSceneName))
        {
            Debug.LogError("[MainMenuManager] ยังไม่ได้ตั้งชื่อ Scene ในช่อง First Level Scene Name");
            return;
        }

        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void OpenShop()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(true);
    }

    public void CloseShop()
    {
        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void OnExitButtonClicked()
    {
        Debug.Log("[MainMenuManager] Exiting Game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}