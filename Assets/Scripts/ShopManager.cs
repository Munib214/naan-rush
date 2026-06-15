using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ShopManager : MonoBehaviour
{
    [Header("Top Bar UI")]
    public TMPro.TextMeshProUGUI currencyText;
    public TMPro.TextMeshProUGUI remainingAataText;

    [Header("Navigation Buttons")]
    public Button playButton;
    public Button backButton;

    [Header("Tabs")]
    public Button flourTabBtn;
    public Button tandoorTabBtn;
    public GameObject flourPanel;
    public GameObject tandoorPanel;

    [Header("Flour Items")]
    public Button buyFlourBtn;
    public TMPro.TextMeshProUGUI flourStatusText;

    [Header("Tandoor Items")]
    public Button buyLaalRotiBtn;
    public TMPro.TextMeshProUGUI laalRotiStatusText;
    public Button buyChapatiBtn;
    public TMPro.TextMeshProUGUI chapatiStatusText;

    [Header("Feedback")]
    public TMPro.TextMeshProUGUI msgText;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioSource sfxSource;

    private int currentCoins = 0;
    private int remainingFlour = 0;

    private const int FLOUR_BAG_COST = 1000;
    private const int LAAL_ROTI_TANDOOR_COST = 10000;
    private const int CHAPATI_STOVE_COST = 20000;

    void Start()
    {
        currentCoins = PlayerPrefs.GetInt("Coins", 0);
        remainingFlour = PlayerPrefs.GetInt("RemainingFlour", 100);

        UpdateUI();

        if (playButton != null)
        {
            playButton.onClick.AddListener(() =>
            {
                PlaySound(clickSound);
                UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
            });
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(() =>
            {
                PlaySound(clickSound);
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            });
        }

        if (flourTabBtn != null)
        {
            flourTabBtn.onClick.AddListener(() =>
            {
                PlaySound(clickSound);
                SelectTab(true);
            });
        }

        if (tandoorTabBtn != null)
        {
            tandoorTabBtn.onClick.AddListener(() =>
            {
                PlaySound(clickSound);
                SelectTab(false);
            });
        }

        if (buyFlourBtn != null)
        {
            buyFlourBtn.onClick.AddListener(() => BuyFlour());
        }

        if (buyLaalRotiBtn != null)
        {
            buyLaalRotiBtn.onClick.AddListener(() => BuyLaalRotiTandoor());
        }

        if (buyChapatiBtn != null)
        {
            buyChapatiBtn.onClick.AddListener(() => BuyChapatiStove());
        }

        SelectTab(true);

        if (msgText != null)
        {
            msgText.text = "";
        }
    }

    void UpdateUI()
    {
        if (currencyText != null)
        {
            currencyText.text = "Rs. " + currentCoins;
        }

        if (remainingAataText != null)
        {
            remainingAataText.text = ": " + remainingFlour;
        }

        if (flourStatusText != null)
        {
            flourStatusText.text = "Rs. " + FLOUR_BAG_COST;
        }

        bool isLaalRotiUnlocked = PlayerPrefs.GetInt("Unlocked_LaalRotiTandoor", 0) == 1;
        if (buyLaalRotiBtn != null)
        {
            buyLaalRotiBtn.interactable = !isLaalRotiUnlocked;
        }
        if (laalRotiStatusText != null)
        {
            laalRotiStatusText.text = isLaalRotiUnlocked ? "UNLOCKED" : "Rs. " + LAAL_ROTI_TANDOOR_COST;
        }

        bool isChapatiUnlocked = PlayerPrefs.GetInt("Unlocked_ChapatiStove", 0) == 1;
        if (buyChapatiBtn != null)
        {
            buyChapatiBtn.interactable = !isChapatiUnlocked;
        }
        if (chapatiStatusText != null)
        {
            chapatiStatusText.text = isChapatiUnlocked ? "UNLOCKED" : "Rs. " + CHAPATI_STOVE_COST;
        }
    }

    void SelectTab(bool isFlourTab)
    {
        if (flourPanel != null) flourPanel.SetActive(isFlourTab);
        if (tandoorPanel != null) tandoorPanel.SetActive(!isFlourTab);

        if (flourTabBtn != null)
        {
            flourTabBtn.transform.localScale = isFlourTab ? Vector3.one * 1.05f : Vector3.one;
            var img = flourTabBtn.GetComponent<Image>();
            if (img != null) img.color = isFlourTab ? Color.white : new Color(0.8f, 0.8f, 0.8f);
        }
        if (tandoorTabBtn != null)
        {
            tandoorTabBtn.transform.localScale = !isFlourTab ? Vector3.one * 1.05f : Vector3.one;
            var img = tandoorTabBtn.GetComponent<Image>();
            if (img != null) img.color = !isFlourTab ? Color.white : new Color(0.8f, 0.8f, 0.8f);
        }
    }

    void BuyFlour()
    {
        PlaySound(clickSound);

        if (currentCoins >= FLOUR_BAG_COST)
        {
            currentCoins -= FLOUR_BAG_COST;
            remainingFlour += 100;
            
            PlayerPrefs.SetInt("Coins", currentCoins);
            PlayerPrefs.SetInt("RemainingFlour", remainingFlour);
            PlayerPrefs.Save();

            ShowMessage("Flour purchased successfully (+100 Naans)!", new Color(0.2f, 0.8f, 0.2f));
            UpdateUI();
        }
        else
        {
            ShowMessage("Not enough coins!", new Color(0.9f, 0.2f, 0.2f));
        }
    }

    void BuyLaalRotiTandoor()
    {
        PlaySound(clickSound);

        if (currentCoins >= LAAL_ROTI_TANDOOR_COST)
        {
            currentCoins -= LAAL_ROTI_TANDOOR_COST;
            PlayerPrefs.SetInt("Coins", currentCoins);
            PlayerPrefs.SetInt("Unlocked_LaalRotiTandoor", 1);
            PlayerPrefs.Save();

            ShowMessage("Laal Roti Tandoor unlocked successfully!", new Color(0.2f, 0.8f, 0.2f));
            UpdateUI();
        }
        else
        {
            ShowMessage("Not enough coins!", new Color(0.9f, 0.2f, 0.2f));
        }
    }

    void BuyChapatiStove()
    {
        PlaySound(clickSound);

        if (currentCoins >= CHAPATI_STOVE_COST)
        {
            currentCoins -= CHAPATI_STOVE_COST;
            PlayerPrefs.SetInt("Coins", currentCoins);
            PlayerPrefs.SetInt("Unlocked_ChapatiStove", 1);
            PlayerPrefs.Save();

            ShowMessage("Chapati Stove unlocked successfully!", new Color(0.2f, 0.8f, 0.2f));
            UpdateUI();
        }
        else
        {
            ShowMessage("Not enough coins!", new Color(0.9f, 0.2f, 0.2f));
        }
    }

    void ShowMessage(string message, Color color)
    {
        if (msgText != null)
        {
            msgText.text = message;
            msgText.color = color;
            StopAllCoroutines();
            StartCoroutine(ClearMessageAfterTime(3.0f));
        }
    }

    IEnumerator ClearMessageAfterTime(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (msgText != null)
        {
            msgText.text = "";
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            if (sfxSource != null)
            {
                sfxSource.PlayOneShot(clip);
            }
            else
            {
                AudioSource.PlayClipAtPoint(clip, Camera.main != null ? Camera.main.transform.position : transform.position);
            }
        }
    }
}
