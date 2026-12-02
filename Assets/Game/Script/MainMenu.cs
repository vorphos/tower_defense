using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    // Le nom de la scène du jeu. Elle doit être dans File > Build Profiles > Scene List !
    [SerializeField] private string gameSceneName = "SceneTest";
    [Header("Panneaux")]
    [SerializeField] private GameObject mainPanel;       // les trois boutons
    [SerializeField] private GameObject settingsPanel; // le panneau des réglages
    [SerializeField] private GameObject levelPanel;
    [SerializeField] private GameObject LevelSelectPanel;
    [SerializeField] private string sceneName;
    private void Start()
    {
        // On peut arriver ici depuis une partie en pause : on relance le temps
        Time.timeScale = 1f;
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }
    
    public void PlayLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName); // à vous : charger la scène dont le nom est reçu
    }
    // Bouton "Jouer"
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    // Bouton "Réglages" : on cache les boutons et on montre le panneau
    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }
    public void OpenSceneName()
    {
        LevelSelectPanel.SetActive(false);
        levelPanel.SetActive(true);
    }
    // Bouton "Quitter"
    public void Quit()
    {
        // Application.Quit ferme le jeu... mais ne fait rien dans l'éditeur.
        // #if UNITY_EDITOR : ces lignes ne sont compilées que dans l'éditeur, pas dans le jeu final.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
