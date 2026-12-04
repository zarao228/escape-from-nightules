using UnityEngine;

public class ClampYRotation : MonoBehaviour
{
    [SerializeField] float minAgle = -100f;
    [SerializeField] float maxMingle = 100f;
    
    float StartY;
    
    void Start()
    {
        StartY = NormalizeAngle(transform.eulerAngles.y);
    }
   
    void LateUpdate()
    {
        float currentY = NormalizeAngle(transform.eulerAngles.y);
        float deltaFrontStart = Mathf.DeltaAngle(StartY,currentY);

        if(deltaFrontStart >= maxMingle || deltaFrontStart <= minAgle)
        {
            deltaFrontStart = 0f;
        }
        float finalY = StartY + deltaFrontStart;

        Vector3 euler = transform.eulerAngles;
        euler.y = finalY;
        transform.eulerAngles = euler;
    }
     float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if(angle > 180f)
        angle -= 360f;
        return angle;
    }

}
