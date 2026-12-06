using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerReset : MonoBehaviour
{
    [Header("Fall Reset Settings")]
    [SerializeField] private float fallThresholdY = -10f;

    [Header("Hold R to Respawn Settings")]
    [Tooltip("ระยะเวลาที่ต้องกด R ค้างไว้ (วินาที)")]
    [SerializeField] private float holdDuration = 1.0f;

    [Header("UI Events")]
    public UnityEvent<float> OnHoldRProgressChanged;
    public UnityEvent OnHoldRComplete;
    public UnityEvent OnHoldRCancelled;

    private Vector3 currentSpawnPosition;
    private Rigidbody rb;
    private float rHoldTimer = 0f;
    private bool isHoldingR = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpawnPosition = transform.position;
    }

    private void Update()
    {
        if (transform.position.y < fallThresholdY)
        {
            ResetToSpawn();
            CancelHoldR();
        }

        HandleHoldRToRespawn();
    }

    private void HandleHoldRToRespawn()
    {
        if (Keyboard.current == null) return;

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            if (rHoldTimer > 0f) CancelHoldR();
            return;
        }

        if (Keyboard.current.rKey.isPressed)
        {
            rHoldTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(rHoldTimer / holdDuration);

            OnHoldRProgressChanged?.Invoke(progress);

            if (rHoldTimer >= holdDuration && !isHoldingR)
            {
                isHoldingR = true;
                ResetToSpawn();
                OnHoldRComplete?.Invoke();
                Debug.Log("[PlayerReset] Player held 'R' to respawn at checkpoint.");
            }
        }
        else
        {
            if (rHoldTimer > 0f)
            {
                CancelHoldR();
            }
        }
    }

    private void CancelHoldR()
    {
        rHoldTimer = 0f;
        isHoldingR = false;
        OnHoldRCancelled?.Invoke();
    }

    public void SetSpawnPosition(Vector3 newSpawn)
    {
        currentSpawnPosition = newSpawn;
        Debug.Log("Checkpoint Updated to: " + newSpawn);
    }

    public void ResetToSpawn()
    {
        transform.position = currentSpawnPosition;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rHoldTimer = 0f;
    }
}