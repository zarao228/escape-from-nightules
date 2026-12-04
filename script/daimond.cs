using UnityEngine;

public class daimond : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
           inventory inventory = other.GetComponent<inventory>();
           inventory.AddDaimond();
           Destroy(gameObject);
        }
    }
}
