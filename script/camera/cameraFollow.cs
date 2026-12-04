using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset;
    [SerializeField] float smoothSpeed = 5f;

    [SerializeField] bool lookAt;

    void LateUpdate()
    {
        if(target == null) return;

        Vector3 desiredPosition = target.position + offset;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position,desiredPosition,smoothSpeed);
        transform.position = smoothedPosition;
        if (lookAt)
        {
            transform.LookAt(target);
        }

    }
}
