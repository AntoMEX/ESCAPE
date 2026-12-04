using UnityEngine;
using UnityEngine.SceneManagement;

public class BananaWin : MonoBehaviour
{
    [SerializeField] SceneHandler sceneHandler;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entró al trigger: " + other.name);
        if (other.CompareTag("MainCamera"))
        {
            sceneHandler.ChangeToScene("GameWonScene");
        }
    }   
}
