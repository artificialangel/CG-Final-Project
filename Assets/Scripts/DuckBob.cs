using UnityEngine;

public class DuckBob : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.08f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private PlayerController playerController;

    private Vector3 baseLocalPosition;
    private float bobTime;

    private void Awake()
    {
        baseLocalPosition = transform.localPosition;
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (playerController != null && !playerController.IsGrounded())
        {
            transform.localPosition = baseLocalPosition;
            return;
        }

        bobTime += Time.deltaTime * speed;
        float offsetY = Mathf.Sin(bobTime) * amplitude;
        transform.localPosition = new Vector3(
            baseLocalPosition.x,
            baseLocalPosition.y + offsetY,
            baseLocalPosition.z
        );
    }
}
