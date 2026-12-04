using UnityEngine;

public class lastMission : MonoBehaviour
{
    [SerializeField] GameObject won;

    void Start()
    {
        won.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            inventory inventory = other.GetComponent<inventory>();
            if(inventory.currentDaimond == 1)
            {
               won.SetActive(true);
               Time.timeScale = 0f;
               Cursor.lockState = CursorLockMode.None;
               Cursor.visible = true;
            }
        }
    }
}
