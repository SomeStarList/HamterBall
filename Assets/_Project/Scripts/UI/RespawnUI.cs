using UnityEngine;
using TMPro;

public class RespawnUI : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI respawnText;
    [SerializeField] private PlayerReset playerReset;

    private void Awake()
    {
        if (respawnText != null)
        {
            respawnText.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (playerReset == null)
        {
            playerReset = FindAnyObjectByType<PlayerReset>();
        }

        if (playerReset != null)
        {
            playerReset.OnHoldRProgressChanged.AddListener(UpdateRespawnProgress);
            playerReset.OnHoldRComplete.AddListener(HideUI);
            playerReset.OnHoldRCancelled.AddListener(HideUI);
        }
    }

    private void OnDisable()
    {
        if (playerReset != null)
        {
            playerReset.OnHoldRProgressChanged.RemoveListener(UpdateRespawnProgress);
            playerReset.OnHoldRComplete.RemoveListener(HideUI);
            playerReset.OnHoldRCancelled.RemoveListener(HideUI);
        }
    }

    private void UpdateRespawnProgress(float progress)
    {
        if (respawnText == null) return;

        // แสดงผล UI เมื่อเริ่มกด
        if (!respawnText.gameObject.activeSelf)
        {
            respawnText.gameObject.SetActive(true);
        }

        // เช็กเงื่อนไขแสดงจุด . ตามเปอร์เซ็นต์
        string dots = "";
        if (progress >= 0.90f)
        {
            dots = " . . .";
        }
        else if (progress >= 0.60f)
        {
            dots = " . .";
        }
        else if (progress >= 0.30f)
        {
            dots = " .";
        }

        respawnText.text = "Respawn" + dots;
    }

    private void HideUI()
    {
        if (respawnText != null)
        {
            respawnText.gameObject.SetActive(false);
        }
    }
}