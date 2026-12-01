using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuSettings : MonoBehaviour
{
    [Header("Contrôles du panneau")]
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Slider volumeSlider;
    
    [Header("Retour")]
    [SerializeField] private GameObject previousPanel;
    
    private List<Resolution> resolutions = new List<Resolution>();

    private void Start()
    {
        SetupQuality();
        SetupResolution();
        
        fullscreenToggle.SetIsOnWithoutNotify(GameSettings.IsFullScreen());
        volumeSlider.SetValueWithoutNotify(GameSettings.GetVolume());
        
        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    private void SetupQuality()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        qualityDropdown.SetValueWithoutNotify(GameSettings.GetQuality());
    }

    private void SetupResolution()
    {
        resolutions.Clear();
        List<string> options = new List<string>();
        int currentIndex = 0;
        
        foreach (Resolution res in Screen.resolutions)
        {
            string option = res.width + " x " + res.height;
            if (options.Contains(option)) continue; // déjà dans la liste avec une autre fréquence
            
            // Est-ce la résolution actuelle ? On retient sa ligne pour la sélectionner
            if (res.width == Screen.width && res.height == Screen.height)
            {
                currentIndex = options.Count;
            }
            options.Add(option);
            resolutions.Add(res);
        }
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(currentIndex);
    }
    
    private void OnQualityChanged(int index)
    {
        GameSettings.SetQuality(index);
    }
    private void OnResolutionChanged(int index)
    {
        Resolution res = resolutions[index];
        GameSettings.SetResolution(res.width, res.height);
    }
    private void OnFullscreenChanged(bool isOn)
    {
        GameSettings.SetFullScreen(isOn);
    }
    private void OnVolumeChanged(float value)
    {
        GameSettings.SetVolume(value);
    }
    public void Close()
    {
        GameSettings.save();
        gameObject.SetActive(false);
        if (previousPanel != null)
        {
            previousPanel.SetActive(true);
        }
    }
}
