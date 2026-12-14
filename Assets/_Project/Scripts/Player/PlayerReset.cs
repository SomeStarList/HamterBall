using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerReset : MonoBehaviour
{
    [Header("Reset Settings")]
    [SerializeField] private float fallThreshold = -10f;
    [SerializeField] private float holdRDuration = 1.0f;

    public UnityEvent<float> OnHoldRProgressChanged = new UnityEvent<float>();
    public UnityEvent OnHoldRComplete = new UnityEvent();
    public UnityEvent OnHoldRCancelled = new UnityEvent();

    private Vector3 currentSpawnPosition;
    private Rigidbody rb;
    private float holdRTimer = 0f;
    private bool isHoldingR = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentSpawnPosition = transform.position;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            CancelHoldR();
            return;
        }

        if (transform.position.y < fallThreshold)
        {
            CancelHoldR();
            ResetToSpawn();
            return;
        }

        if (Keyboard.current != null && Keyboard.current.rKey.isPressed)
        {
            if (!isHoldingR)
            {
                isHoldingR = true;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayHoldRSound();
                }
            }

            holdRTimer += Time.deltaTime;

            float progress = Mathf.Clamp01(holdRTimer / holdRDuration);
            OnHoldRProgressChanged?.Invoke(progress);

            if (holdRTimer >= holdRDuration)
            {
                isHoldingR = false;
                holdRTimer = 0f;
                OnHoldRComplete?.Invoke();
                ResetToSpawn();
            }
        }
        else if (isHoldingR)
        {
            CancelHoldR();
        }
    }

    private void CancelHoldR()
    {
        if (isHoldingR || holdRTimer > 0f)
        {
            isHoldingR = false;
            holdRTimer = 0f;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopHoldRSound();
            }

            OnHoldRCancelled?.Invoke();
        }
    }

    public void SetSpawnPosition(Vector3 newSpawnPos)
    {
        currentSpawnPosition = newSpawnPos;
    }

    public void ResetToSpawn()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.position = currentSpawnPosition;
            transform.position = currentSpawnPosition;
            Physics.SyncTransforms();
        }
        else
        {
            transform.position = currentSpawnPosition;
        }
    }
}