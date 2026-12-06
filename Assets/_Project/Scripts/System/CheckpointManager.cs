using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Header("Checkpoint Order List")]
    [Tooltip("ลากเสา Checkpoint มาใส่ตามลำดับ 0, 1, 2, 3...")]
    [SerializeField] private List<Checkpoint> checkpoints = new List<Checkpoint>();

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