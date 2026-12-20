using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -7f);
    [SerializeField] private Vector3 topViewOffset = new Vector3(0f, 15f, -3f);
    [SerializeField] private bool followX = false;
    [SerializeField] private float smoothing = 10f;

    private bool isTopView;

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            isTopView = !isTopView;
        }
    }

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

        Vector3 activeOffset = isTopView ? topViewOffset : offset;
        float desiredX = followX ? target.position.x + activeOffset.x : activeOffset.x;
        Vector3 desiredPosition = new Vector3(
            desiredX,
            target.position.y + activeOffset.y,
            target.position.z + activeOffset.z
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
