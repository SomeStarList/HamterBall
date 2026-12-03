using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Header("Spawn Position Settings")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 1f, 2f);

    [Header("Time Bonus")]
    [SerializeField] private float bonusTime = 10f;

    private CheckpointManager manager;
    private int checkpointIndex = -1;
    private bool isActivated = false;

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    public void SetupCheckpoint(CheckpointManager checkpointManager, int index)
    {
        manager = checkpointManager;
        checkpointIndex = index;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isActivated) return;

        PlayerReset playerReset = other.GetComponentInParent<PlayerReset>();
        if (playerReset != null)
        {
            if (manager != null && !manager.TryActivateCheckpoint(checkpointIndex))
            {
                return;
            }

            isActivated = true;

            Vector3 worldSpawnPos = transform.position + transform.TransformDirection(spawnOffset);
            playerReset.SetSpawnPosition(worldSpawnPos);
        }

        if (TimerManager.Instance != null && bonusTime > 0f)
        {
            TimerManager.Instance.AddTime(bonusTime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 previewPos = transform.position + transform.TransformDirection(spawnOffset);
        Gizmos.DrawWireSphere(previewPos, 0.5f);
        Gizmos.DrawLine(transform.position, previewPos);
    }
}