using UnityEngine;

public class PlayerReset : MonoBehaviour
{
    [SerializeField] private float fallThresholdY = -10f;
    private Vector3 spawnPosition;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        spawnPosition = transform.position;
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
        spawnPosition = newSpawn;
    }

    public void ResetToSpawn()
    {
        transform.position = spawnPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}