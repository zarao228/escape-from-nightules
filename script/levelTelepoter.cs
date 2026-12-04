using UnityEngine;
using UnityEngine.SceneManagement;

public class levelTelepoter : MonoBehaviour
{
    [SerializeField] byte levelTeleport = 2;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
           Teleport();
        }
    }
    public void Teleport()
    {
         SceneManager.LoadScene(levelTeleport);
    }


}
