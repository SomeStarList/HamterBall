using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveForce = 15f;
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private Transform cameraTransform;

    [Header("Visual Model (Optional)")]
    [SerializeField] private Transform modelTransform;

    [Header("Physics Damping")]
    [SerializeField] private float brakeDamping = 2f;
    [SerializeField] private float defaultDamping = 0.5f;

    private Rigidbody rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = defaultDamping;
        rb.angularDamping = defaultDamping;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        MoveBall();
    }

    private void MoveBall()
    {
        if (cameraTransform == null) return;

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = (camForward * moveInput.y + camRight * moveInput.x).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            rb.linearDamping = defaultDamping;

            if (rb.linearVelocity.magnitude < maxSpeed)
            {
                rb.AddForce(moveDirection * moveForce, ForceMode.Force);
            }
        }
        else
        {
            rb.linearDamping = brakeDamping;
        }
    }
}