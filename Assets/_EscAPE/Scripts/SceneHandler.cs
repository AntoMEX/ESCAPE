using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneHandler : MonoBehaviour
{
    public void ChangeToScene(string name) {
        SceneManager.LoadScene(name);
    }
    public void ExitGame() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
    public void ReloadScene() { 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
