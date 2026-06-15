using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public GameObject settingsPanel;
    public AudioSource bgmSource;
    public Slider volumeSlider;
    
    [Header("Buttons")]
    public Button closeButton;       // Red X Close button
    public Button saveButton;        // Save Changes button
    public Button openButton;        // Settings button in TopBar
    public Button privacyButton;     // Privacy Policy button
    
    [Header("Privacy Policy")]
    public GameObject privacyPanel;  // Privacy Policy overlay panel
    public Button privacyCloseButton; // Close button on privacy panel

    [Header("Play Button")]
    public Button playButton;

    [Header("Shop Button")]
    public Button shopButton;

    void Start()
    {
        // Panel ko shuru mein hide kar dein
        if (settingsPanel) settingsPanel.SetActive(false);
        if (privacyPanel) privacyPanel.SetActive(false);

        // Music Source mil gaya tou uski current volume set karein
        if (volumeSlider && bgmSource)
        {
            volumeSlider.value = bgmSource.volume;
            // Jab slider ko hilaen tou volume change ho jaye
            volumeSlider.onValueChanged.AddListener((val) => 
            {
                bgmSource.volume = val;
            });
        }

        // Close and Open Buttons logic
        if (closeButton) closeButton.onClick.AddListener(() => ClosePanel());
        if (saveButton) saveButton.onClick.AddListener(() => ClosePanel());
        if (openButton) openButton.onClick.AddListener(() => OpenPanel());
        
        if (privacyButton && privacyPanel)
        {
            privacyButton.onClick.AddListener(() => privacyPanel.SetActive(true));
        }
        
        if (privacyCloseButton && privacyPanel)
        {
            privacyCloseButton.onClick.AddListener(() => privacyPanel.SetActive(false));
        }

        if (playButton)
        {
            playButton.onClick.AddListener(() =>
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
            });
        }

        if (shopButton)
        {
            shopButton.onClick.AddListener(() =>
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("ShopSelector");
            });
        }
    }

    private void OpenPanel()
    {
        if (settingsPanel) settingsPanel.SetActive(true);
        if (privacyPanel) privacyPanel.SetActive(false);
    }

    private void ClosePanel()
    {
        if (settingsPanel) settingsPanel.SetActive(false);
    }
}
