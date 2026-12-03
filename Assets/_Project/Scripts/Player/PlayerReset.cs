using UnityEngine;

public class PlayerReset : MonoBehaviour
{
    [SerializeField] private float fallThresholdY = -10f;
    private Vector3 currentSpawnPosition;
    private Rigidbody rb;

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
        }
    }

    public void SetSpawnPosition(Vector3 newSpawn)
    {
        currentSpawnPosition = newSpawn;
        Debug.Log("Checkpoint Updated to: " + newSpawn);
    }

    public void ResetToSpawn() 
    {
        transform.position = currentSpawnPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}