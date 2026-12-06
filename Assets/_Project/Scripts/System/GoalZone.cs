using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GoalZone : MonoBehaviour
{
    private bool isReached = false;

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isReached) return;

        PlayerReset playerReset = other.GetComponentInParent<PlayerReset>();
        if (playerReset != null)
        {
            if (CheckpointManager.Instance != null && !CheckpointManager.Instance.IsAllCheckpointsCompleted())
            {
                Debug.LogWarning("[GoalZone] Cannot finish stage yet! You must activate all checkpoints first.");
                return;
            }

            isReached = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.HandleWin();
            }
        }
    }
}