using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class dialog : MonoBehaviour
{
    [SerializeField] GameObject Dialog1;
    [SerializeField] GameObject dialog2;

    bool hasInteract = false;
    
    void Start()
    {
       Dialog1.SetActive(false);
       dialog2.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && hasInteract)
        {
           Dialog1.SetActive(false);
           dialog2.SetActive(true);
        }
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            hasInteract = true;
            Dialog1.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
           Dialog1.SetActive(false);
           dialog2.SetActive(false);
        }
    }


}
