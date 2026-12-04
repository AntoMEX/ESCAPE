using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

public class PauseScript : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject playerMovement;

    [SerializeField] private InputActionReference pausa;
    private void Start()
    {
        pauseMenu.SetActive(false);
        playerMovement.SetActive(true);
        Time.timeScale = 1f;
    }
    private void OnEnable()
    {
        pausa.action.performed += TogglePauseGame;
        pausa.action.Enable();
    }

    private void OnDisable()
    {
        pausa.action.performed -= TogglePauseGame;
        pausa.action.Disable();
    }
    public void TogglePauseGame(InputAction.CallbackContext context)
    {
        if(pauseMenu.activeSelf)
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1f;
            playerMovement.SetActive(true);
            return;
        }
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        playerMovement.SetActive(false);
    }
    public void SetPause(bool pause)
    {
        pauseMenu.SetActive(pause);
        Time.timeScale = pause ? 0f : 1f;
        playerMovement.SetActive(!pause);        
    }
}
