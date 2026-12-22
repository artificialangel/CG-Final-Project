using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float forwardSpeed = 8f;
    [SerializeField] private float speedIncreasePerSecond = 0.25f;
    [SerializeField] private float maxForwardSpeed = 20f;
    [SerializeField] private float laneDistance = 2f;
    [SerializeField] private float laneSwitchSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 11.5f;
    [SerializeField] private float extraGravity = 20.19f;
    [SerializeField] private float groundCheckDistance = 1.15f;

    [Header("Tilt")]
    [SerializeField] private float tiltAngle = 15f;
    [SerializeField] private float tiltSpeed = 12f;

    [Header("References")]
    [SerializeField] private DucklingTrail ducklingTrail;

    private Rigidbody rb;
    private int currentLane;
    private bool jumpQueued;
    private float currentTilt;
    private float currentForwardSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        currentForwardSpeed = forwardSpeed;
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        currentForwardSpeed = Mathf.Min(
            maxForwardSpeed,
            currentForwardSpeed + speedIncreasePerSecond * Time.deltaTime
        );

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            currentLane = Mathf.Max(-1, currentLane - 1);
        }
        else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            currentLane = Mathf.Min(1, currentLane + 1);
        }

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            jumpQueued = true;
        }
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            return;
        }

        if (rb.constraints != RigidbodyConstraints.FreezeRotation)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.WakeUp();
        }

        float targetX = currentLane * laneDistance;
        float diffX = targetX - rb.position.x;
        float nextX = Mathf.MoveTowards(rb.position.x, targetX, laneSwitchSpeed * Time.fixedDeltaTime);
        float xVelocity = (nextX - rb.position.x) / Time.fixedDeltaTime;

        Vector3 velocity = rb.linearVelocity;
        velocity.x = xVelocity;
        velocity.z = currentForwardSpeed;
        rb.linearVelocity = velocity;

        if (jumpQueued)
        {
            jumpQueued = false;
            if (IsGrounded())
            {
                Vector3 v = rb.linearVelocity;
                if (v.y < 0f)
                {
                    v.y = 0f;
                    rb.linearVelocity = v;
                }
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }

        if (extraGravity > 0f)
        {
            rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);
        }

        float targetTilt = Mathf.Abs(diffX) > 0.05f ? -Mathf.Sign(diffX) * tiltAngle : 0f;
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, tiltSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(Quaternion.Euler(0f, 0f, currentTilt));
    }

    public bool IsGrounded()
    {
        return Physics.Raycast(rb.position, Vector3.down, groundCheckDistance);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (other.CompareTag("Duckling"))
        {
            Duckling duckling = other.GetComponent<Duckling>();
            if (duckling != null)
            {
                duckling.Collect(ducklingTrail);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log($"[ObstacleHit] {collision.gameObject.name}");
            if (EffectsManager.Instance != null) EffectsManager.Instance.PlayHit(collision.transform.position);
            collision.gameObject.SetActive(false);

            if (ducklingTrail != null && ducklingTrail.RemoveLast())
            {
                return;
            }

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndGame();
            }
        }
    }
}
