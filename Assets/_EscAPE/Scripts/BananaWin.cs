using UnityEngine;
using UnityEngine.SceneManagement;

public class BananaWin : MonoBehaviour
{
    [SerializeField] SceneHandler sceneHandler;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            sceneHandler.ChangeToScene("GameWonScene");
        }
    }   
}
