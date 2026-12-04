using UnityEngine;

public class hotKeyTuto : MonoBehaviour
{
    [SerializeField] GameObject tuto;

    void Start()
    {
        tuto.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            tuto.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            tuto.SetActive(false);
        }
    }
}
