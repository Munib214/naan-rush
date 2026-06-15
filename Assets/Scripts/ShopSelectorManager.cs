using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ShopSelectorManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button bakeryShopButton;
    public Button tandoorShopButton;
    public Button backButton;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioSource sfxSource;

    void Start()
    {
        if (bakeryShopButton != null)
            bakeryShopButton.onClick.AddListener(() => { PlaySound(); SceneManager.LoadScene("BakeryShop"); });
        if (tandoorShopButton != null)
            tandoorShopButton.onClick.AddListener(() => { PlaySound(); SceneManager.LoadScene("TandoorShop"); });
        if (backButton != null)
            backButton.onClick.AddListener(() => { PlaySound(); SceneManager.LoadScene("MainMenu"); });
    }

    void PlaySound()
    {
        if (clickSound == null) return;
        if (sfxSource != null) sfxSource.PlayOneShot(clickSound);
        else AudioSource.PlayClipAtPoint(clickSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero);
    }
}