using System.Collections;
using UnityEngine;

public class Duckling : MonoBehaviour
{
    [SerializeField] private float squashDuration = 0.15f;
    [SerializeField] private float squashAmount = 0.4f;

    private Vector3 originalScale;
    private Collider ducklingCollider;
    private bool isCollected;

    public bool IsTrailing { get; private set; }

    private void Awake()
    {
        originalScale = transform.localScale;
        ducklingCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        isCollected = false;
        IsTrailing = false;
        transform.localScale = originalScale;
        if (ducklingCollider != null)
        {
            ducklingCollider.enabled = true;
        }
    }

    public void Collect(DucklingTrail trail)
    {
        if (isCollected)
        {
            return;
        }

        isCollected = true;
        IsTrailing = true;
        if (EffectsManager.Instance != null) EffectsManager.Instance.PlayCollect(transform.position);

        if (ducklingCollider != null)
        {
            ducklingCollider.enabled = false;
        }

        if (trail != null)
        {
            trail.AddDuckling(this);
        }

        StartCoroutine(SquashAndRestore());
    }

    private IEnumerator SquashAndRestore()
    {
        Vector3 squashedScale = new Vector3(
            originalScale.x * (1f + squashAmount),
            originalScale.y * Mathf.Max(0.1f, 1f - squashAmount),
            originalScale.z * (1f + squashAmount)
        );

        float halfDuration = squashDuration * 0.5f;
        float elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = halfDuration > 0f ? Mathf.Clamp01(elapsed / halfDuration) : 1f;
            transform.localScale = Vector3.Lerp(originalScale, squashedScale, t);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = halfDuration > 0f ? Mathf.Clamp01(elapsed / halfDuration) : 1f;
            transform.localScale = Vector3.Lerp(squashedScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }
}
