using UnityEngine;

public class DucklingIdleJump : MonoBehaviour
{
    [SerializeField] private float jumpHeight = 0.25f;
    [SerializeField] private float jumpSpeed = 5f;
    [SerializeField] private bool randomPhase = true;
    [SerializeField] private bool onlyWhenNotTrailing = true;

    private Vector3 baseLocalPosition;
    private Duckling parentDuckling;
    private float timer;

    private void Awake()
    {
        baseLocalPosition = transform.localPosition;
        parentDuckling = GetComponentInParent<Duckling>();
    }

    private void OnEnable()
    {
        transform.localPosition = baseLocalPosition;
        timer = randomPhase ? Random.Range(0f, Mathf.PI) : 0f;
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (onlyWhenNotTrailing && parentDuckling != null && parentDuckling.IsTrailing)
        {
            transform.localPosition = baseLocalPosition;
            return;
        }

        timer += Time.deltaTime * jumpSpeed;
        float offsetY = Mathf.Abs(Mathf.Sin(timer)) * jumpHeight;
        transform.localPosition = new Vector3(
            baseLocalPosition.x,
            baseLocalPosition.y + offsetY,
            baseLocalPosition.z
        );
    }
}
