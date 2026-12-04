using UnityEngine;

public class faceCameraYaw : MonoBehaviour
{
   [SerializeField] Transform cameraTrans;
   [SerializeField] float turnSpeed = 12f;

    void Awake()
    {
        if(cameraTrans == null && Camera.main != null)
        {
            cameraTrans = Camera.main.transform;
        }
    }
    void Update()
    {
        if(cameraTrans == null) return;

        Vector3 lookDir = cameraTrans.forward;
        lookDir.y = 0f;

        if(lookDir.sqrMagnitude < 0.0001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(lookDir.normalized,Vector3.up);

        if(turnSpeed <= 0f)
        {
            transform.rotation = targetRotation;
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,turnSpeed * Time.deltaTime);
        }
    }

}
