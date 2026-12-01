using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{ 
    [SerializeField] private GameManager gameManager;
    [SerializeField] private string menuSceneName = "MainMenu";
    
    [Header("Panneaux")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    
    private bool isPaused = false;
    private float previoustimeScale = 1;

    private void Start()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    
    public void Pause()
    {
        // Partie finie : le temps est déjà arrêté et l'écran de fin est affiché
        if (gameManager.IsGameOver()) return;
        isPaused = true;
        previoustimeScale = Time.timeScale;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = previoustimeScale;   // on retrouve x1 ou x2
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }
    
    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }
    // Bouton "Menu principal" (dans la pause et sur l'écran de fin)
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
