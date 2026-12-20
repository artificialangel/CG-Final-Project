using UnityEngine;

public class EffectsManager : MonoBehaviour
{
    public static EffectsManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private ParticleSystem collectParticles;
    [SerializeField] private ParticleSystem landParticles;
    [SerializeField] private ParticleSystem hitParticles;

    [Header("Burst Counts")]
    [SerializeField] private int collectCount = 14;
    [SerializeField] private int landCount = 10;
    [SerializeField] private int hitCount = 18;

    [Header("Offsets")]
    [SerializeField] private float feetOffsetY = -1f;

    private bool wasGrounded;
    private bool wasPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (playerController != null)
        {
            wasGrounded = playerController.IsGrounded();
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            wasPlaying = false;
            return;
        }

        if (playerController == null)
        {
            return;
        }

        bool isGrounded = playerController.IsGrounded();
        if (!wasPlaying)
        {
            wasPlaying = true;
            wasGrounded = isGrounded;
            return;
        }

        if (!wasGrounded && isGrounded)
        {
            Vector3 feetPos = playerController.transform.position + Vector3.up * feetOffsetY;
            PlayLand(feetPos);
        }

        wasGrounded = isGrounded;
    }

    public void PlayCollect(Vector3 position)
    {
        EmitBurst(collectParticles, position, collectCount);
    }

    public void PlayLand(Vector3 position)
    {
        EmitBurst(landParticles, position, landCount);
    }

    public void PlayHit(Vector3 position)
    {
        EmitBurst(hitParticles, position, hitCount);
    }

    private void EmitBurst(ParticleSystem system, Vector3 position, int count)
    {
        if (system == null)
        {
            return;
        }

        system.transform.position = position;
        system.Emit(count);
    }
}
