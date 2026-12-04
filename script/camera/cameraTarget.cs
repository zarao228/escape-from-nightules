using UnityEngine;

public class cameraTarget : MonoBehaviour
{ 
    [SerializeField] float mousSens = 200f;
    [SerializeField] Transform cameraTrans;
   
    float xRotate = 0f;
    float yRotate = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Update()
    {     
       LookAraund();
    }

   void LookAraund()
   {
     float mousY = Input.GetAxis("Mouse Y") * mousSens * Time.deltaTime;
     float mousX = Input.GetAxis("Mouse X") * mousSens * Time.deltaTime;
     xRotate -= mousY;
     xRotate = Mathf.Clamp(xRotate, -80f, 80f);
     yRotate += mousX;

     cameraTrans.rotation = Quaternion.Euler(xRotate, yRotate, 0f);
   }
}




