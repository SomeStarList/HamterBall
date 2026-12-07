using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveForce = 25f;
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private Transform cameraTransform;

    [Header("Visual Transforms")]
    [Tooltip("GameObject Ball 1")]
    [SerializeField] private Transform Ball;

    [Tooltip("GameObject Hammy")]
    [SerializeField] private Transform Hammy;

    [Header("Hamster Animation")]
    [Tooltip("ลาก Animator ของ Hammy มาใส่")]
    [SerializeField] private Animator hamsterAnimator;

    [Tooltip("ชื่อ Parameter ใน Animator")]
    [SerializeField] private string animationParamName = "Input X";

    [Tooltip("ความนุ่มนวลในการเปลี่ยนท่าทาง")]
    [SerializeField] private float animDampTime = 0.1f;

    [Header("Rotation Settings")]
    [SerializeField] private float ballRollSpeed = 50f;
    [SerializeField] private float hamsterTurnSpeed = 10f;

    [Header("Physics Damping")]
    [SerializeField] private float brakeDamping = 2f;
    [SerializeField] private float defaultDamping = 0.5f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private int animParamHash;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        rb.constraints = RigidbodyConstraints.FreezeRotation;

        rb.linearDamping = defaultDamping;
        rb.angularDamping = defaultDamping;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        animParamHash = Animator.StringToHash(animationParamName);

        if (hamsterAnimator == null && Hammy != null)
        {
            hamsterAnimator = Hammy.GetComponentInChildren<Animator>();
        }
    }

    public void OnMove(InputValue value)
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            rb.linearDamping = brakeDamping;
            return;
        }

        MoveBall();
    }

    private void Update()
    {
        UpdateVisualRotationsAndAnimation();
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

            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            if (horizontalVelocity.magnitude < maxSpeed)
            {
                rb.AddForce(moveDirection * moveForce, ForceMode.Force);
            }
        }
        else
        {
            rb.linearDamping = brakeDamping;
        }
    }

    private void UpdateVisualRotationsAndAnimation()
    {
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float currentSpeed = horizontalVelocity.magnitude;

        if (hamsterAnimator != null)
        {
            float animSpeedValue = (currentSpeed < 0.05f) ? 0f : currentSpeed;
            hamsterAnimator.SetFloat(animParamHash, animSpeedValue, animDampTime, Time.deltaTime);
        }

        if (currentSpeed > 0.1f)
        {
            Vector3 moveDir = horizontalVelocity.normalized;

            if (Ball != null)
            {
                Vector3 rotationAxis = Vector3.Cross(Vector3.up, moveDir);
                Ball.Rotate(rotationAxis, currentSpeed * ballRollSpeed * Time.deltaTime, Space.World);
            }

            if (Hammy != null)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                Hammy.rotation = Quaternion.Slerp(Hammy.rotation, targetRotation, hamsterTurnSpeed * Time.deltaTime);
            }
        }
    }
}