using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -7f);
    [SerializeField] private bool followX = false;
    [SerializeField] private float smoothing = 10f;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        float desiredX = followX ? target.position.x + offset.x : offset.x;
        Vector3 desiredPosition = new Vector3(
            desiredX,
            target.position.y + offset.y,
            target.position.z + offset.z
        );

        float t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, t);

        Vector3 lookTarget = new Vector3(
            followX ? target.position.x : 0f,
            target.position.y,
            target.position.z
        );
        transform.LookAt(lookTarget);
    }
}
