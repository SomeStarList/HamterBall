using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Header("Spawn Position Settings")]
    [Tooltip("จุดเกิด Checkpoint (X = ซ้าย/ขวา, Y = สูง/ต่ำ, Z = หน้า/หลัง)")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 1f, 2f);

    [Header("Flag Animation Settings")]
    [Tooltip("Transform flag")]
    [SerializeField] private Transform flagTransform;

    [Tooltip("ความสูงธงเมื่อชน Y")]
    [SerializeField] private float raiseHeight = 2.4f;

    [Tooltip("ความเร็วในการเลื่อนธงขึ้น")]
    [SerializeField] private float raiseSpeed = 3f;

    [Header("Time Bonus")]
    [SerializeField] private float bonusTime = 10f;

    private CheckpointManager manager;
    private int checkpointIndex = -1;
    private bool isActivated = false;
    private MeshRenderer meshRenderer;

    private Vector3 targetFlagPosition;
    private bool isRaisingFlag = false;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    public void SetupCheckpoint(CheckpointManager checkpointManager, int index)
    {
        manager = checkpointManager;
        checkpointIndex = index;
    }

    public Vector3 GetSpawnPosition()
    {
        return transform.position + transform.TransformDirection(spawnOffset);
    }

    private void Update()
    {
        if (isRaisingFlag && flagTransform != null)
        {
            flagTransform.localPosition = Vector3.Lerp(
                flagTransform.localPosition,
                targetFlagPosition,
                Time.deltaTime * raiseSpeed
            );

            if (Vector3.Distance(flagTransform.localPosition, targetFlagPosition) < 0.01f)
            {
                flagTransform.localPosition = targetFlagPosition;
                isRaisingFlag = false;
            }
        }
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

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCheckpoint();
            }

            Vector3 worldSpawnPos = GetSpawnPosition();
            playerReset.SetSpawnPosition(worldSpawnPos);

            if (TimerManager.Instance != null && bonusTime > 0f)
            {
                TimerManager.Instance.AddTime(bonusTime);
            }

            if (flagTransform != null)
            {
                targetFlagPosition = flagTransform.localPosition + new Vector3(0f, raiseHeight, 0f);
                isRaisingFlag = true;
            }
        }
    }
}