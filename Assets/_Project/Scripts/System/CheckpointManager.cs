using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Header("Checkpoint Order List")]
    [Tooltip("ลากเสา Checkpoint มาใส่ตามลำดับ 0, 1, 2, 3...")]
    [SerializeField] private List<Checkpoint> checkpoints = new List<Checkpoint>();

    [Header("Debug / Cheat Settings")]
    [Tooltip("เปิดใช้งานปุ่ม F4 เพื่อวาร์ปไป Checkpoint ถัดไป")]
    [SerializeField] private bool enableCheatWarp = true;

    private int currentCheckpointIndex = -1;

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
        for (int i = 0; i < checkpoints.Count; i++)
        {
            if (checkpoints[i] != null)
            {
                checkpoints[i].SetupCheckpoint(this, i);
            }
        }
    }

    private void Update()
    {
        // กด F4 เพื่อวาร์ปไป Checkpoint ถัดไป
        if (enableCheatWarp && Keyboard.current != null && Keyboard.current.f4Key.wasPressedThisFrame)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            {
                return;
            }

            WarpToNextCheckpoint();
        }
    }

    public void WarpToNextCheckpoint()
    {
        int nextIndex = currentCheckpointIndex + 1;

        if (nextIndex >= checkpoints.Count)
        {
            Debug.Log("[Cheat] ผ่านครบทุก Checkpoint แล้ว! (ไม่มี Checkpoint ถัดไป)");
            return;
        }

        Checkpoint targetCheckpoint = checkpoints[nextIndex];
        if (targetCheckpoint == null)
        {
            Debug.LogWarning($"[Cheat] Checkpoint Index {nextIndex} เป็นค่าว่าง (None)!");
            return;
        }

        PlayerReset player = FindAnyObjectByType<PlayerReset>();
        if (player == null)
        {
            Debug.LogError("[Cheat] ไม่พบ PlayerReset ในฉาก!");
            return;
        }

        Vector3 warpPos = targetCheckpoint.transform.position + Vector3.up * 0.5f;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = warpPos;
        }

        player.transform.position = warpPos;
        Physics.SyncTransforms();

        Debug.Log($"[Cheat] วาร์ปไปยัง Checkpoint [{nextIndex}] : {targetCheckpoint.name}");
    }

    public bool TryActivateCheckpoint(int checkpointIndex)
    {
        if (checkpointIndex == currentCheckpointIndex + 1)
        {
            currentCheckpointIndex = checkpointIndex;
            Debug.Log($"[CheckpointManager] Activated Checkpoint Index: {checkpointIndex}");
            return true;
        }

        Debug.LogWarning($"[CheckpointManager] Ignored Checkpoint Index: {checkpointIndex}. Current requirement index is: {currentCheckpointIndex + 1}");
        return false;
    }

    public bool IsAllCheckpointsCompleted()
    {
        if (checkpoints.Count == 0) return true;
        return currentCheckpointIndex == checkpoints.Count - 1;
    }
}