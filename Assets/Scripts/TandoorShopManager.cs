using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TandoorShopManager : MonoBehaviour
{
    [Header("Top Bar")]
    public TMPro.TextMeshProUGUI currencyText;

    [Header("Navigation")]
    public Button backButton;

    [Header("Chapati Stove Card")]
    public Button buyChapatiBtn;
    public TMPro.TextMeshProUGUI chapatiStatusText;
    public TMPro.TextMeshProUGUI chapatiPriceText;

    [Header("Taftaan Tandoor Card")]
    public Button buyTaftaanBtn;
    public TMPro.TextMeshProUGUI taftaanStatusText;
    public TMPro.TextMeshProUGUI taftaanPriceText;

    [Header("LaalRoti Tandoor Card")]
    public Button buyLaalRotiBtn;
    public TMPro.TextMeshProUGUI laalRotiStatusText;
    public TMPro.TextMeshProUGUI laalRotiPriceText;

    [Header("Feedback")]
    public TMPro.TextMeshProUGUI msgText;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioSource sfxSource;

    private int currentCoins = 0;

    private const int CHAPATI_STOVE_COST   = 5000;
    private const int TAFTAAN_TANDOOR_COST = 25000;
    private const int LAALROTI_COST        = 50000;

    void Start()
    {
        currentCoins = PlayerPrefs.GetInt("Coins", 0);
        UpdateUI();

        if (backButton != null)
            backButton.onClick.AddListener(() => { PlaySound(); SceneManager.LoadScene("ShopSelector"); });

        if (buyChapatiBtn != null)
            buyChapatiBtn.onClick.AddListener(BuyChapati);
        if (buyTaftaanBtn != null)
            buyTaftaanBtn.onClick.AddListener(BuyTaftaan);
        if (buyLaalRotiBtn != null)
            buyLaalRotiBtn.onClick.AddListener(BuyLaalRoti);

        if (msgText != null) msgText.text = "";
    }

    void UpdateUI()
    {
        if (currencyText != null) currencyText.text = "Rs. " + currentCoins;

        bool chapatiUnlocked = PlayerPrefs.GetInt("Unlocked_ChapatiStove", 0) == 1;
        if (buyChapatiBtn != null) buyChapatiBtn.interactable = !chapatiUnlocked;
        if (chapatiPriceText != null) chapatiPriceText.text = "Rs. " + CHAPATI_STOVE_COST;
        if (chapatiStatusText != null) chapatiStatusText.text = chapatiUnlocked ? "UNLOCKED!" : "Buy Now";

        bool taftaanUnlocked = PlayerPrefs.GetInt("Unlocked_TaftaanTandoor", 0) == 1;
        if (buyTaftaanBtn != null) buyTaftaanBtn.interactable = !taftaanUnlocked;
        if (taftaanPriceText != null) taftaanPriceText.text = "Rs. " + TAFTAAN_TANDOOR_COST;
        if (taftaanStatusText != null) taftaanStatusText.text = taftaanUnlocked ? "UNLOCKED!" : "Buy Now";

        bool laalRotiUnlocked = PlayerPrefs.GetInt("Unlocked_LaalRotiTandoor", 0) == 1;
        if (buyLaalRotiBtn != null) buyLaalRotiBtn.interactable = !laalRotiUnlocked;
        if (laalRotiPriceText != null) laalRotiPriceText.text = "Rs. " + LAALROTI_COST;
        if (laalRotiStatusText != null) laalRotiStatusText.text = laalRotiUnlocked ? "UNLOCKED!" : "Buy Now";
    }

    void BuyChapati()
    {
        PlaySound();
        if (currentCoins >= CHAPATI_STOVE_COST)
        {
            currentCoins -= CHAPATI_STOVE_COST;
            PlayerPrefs.SetInt("Coins", currentCoins);
            PlayerPrefs.SetInt("Unlocked_ChapatiStove", 1);
            PlayerPrefs.Save();
            ShowMessage("Chpati Stove unlock ho gaya! Ab chpati bhi bana saktay hain!", new Color(0.2f, 0.8f, 0.2f));
            UpdateUI();
        }
        else ShowMessage("Paisy nahi hain!", new Color(0.9f, 0.2f, 0.2f));
    }

    void BuyTaftaan()
    {
        PlaySound();
        if (currentCoins >= TAFTAAN_TANDOOR_COST)
        {
            currentCoins -= TAFTAAN_TANDOOR_COST;
            PlayerPrefs.SetInt("Coins", currentCoins);
            PlayerPrefs.SetInt("Unlocked_TaftaanTandoor", 1);
            PlayerPrefs.Save();
            ShowMessage("Taftaan Tandoor unlock ho gaya! Ab taftaan bhi bana saktay hain!", new Color(0.2f, 0.8f, 0.2f));
            UpdateUI();
        }
        else ShowMessage("Paisy nahi hain!", new Color(0.9f, 0.2f, 0.2f));
    }

    void BuyLaalRoti()
    {
        PlaySound();
        if (currentCoins >= LAALROTI_COST)
        {
            currentCoins -= LAALROTI_COST;
            PlayerPrefs.SetInt("Coins", currentCoins);
            PlayerPrefs.SetInt("Unlocked_LaalRotiTandoor", 1);
            PlayerPrefs.Save();
            ShowMessage("Laal Roti Tandoor unlock ho gaya! Pthan wali roti bhi ab available hai!", new Color(0.2f, 0.8f, 0.2f));
            UpdateUI();
        }
        else ShowMessage("Paisy nahi hain!", new Color(0.9f, 0.2f, 0.2f));
    }

    void ShowMessage(string msg, Color c)
    {
        if (msgText != null)
        {
            msgText.text = msg;
            msgText.color = c;
            StopAllCoroutines();
            StartCoroutine(ClearMsg(3f));
        }
    }

    IEnumerator ClearMsg(float t) { yield return new WaitForSeconds(t); if (msgText) msgText.text = ""; }

    void PlaySound()
    {
        if (clickSound == null) return;
        if (sfxSource != null) sfxSource.PlayOneShot(clickSound);
        else AudioSource.PlayClipAtPoint(clickSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero);
    }
}