
using UnityEngine;

public class cameraTargetOrbit : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset;
    [SerializeField] float mouseSens = 100f;
    [SerializeField] float minPitch = -30f;
    [SerializeField] float maxPitch = 65f;

    float yaw;
    float pitch;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void LateUpdate()
    {
       if(target == null)return;

       transform.position = target.position = offset;
       
        float mouseX = Input.GetAxis("Mouse X") * mouseSens;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSens;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch,minPitch,maxPitch);

        transform.rotation = Quaternion.Euler(pitch,yaw,0f);
    }

}
