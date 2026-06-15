using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class GamePlayManager : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform customerCardRect;
    public Image customerAvatarImage;
    public TMPro.TextMeshProUGUI orderText;
    public TMPro.TextMeshProUGUI remainText;
    public TMPro.TextMeshProUGUI currencyText;
    public Button pauseButton;
    public GameObject pausePanel;
    public Button resumeButton;

    [Header("Food Buttons")]
    public Button naanButton;
    public Button chpatiButton;
    public Button taftaanButton;
    public Button pthanWaliRotiButton;

    [Header("Next Item Switcher")]
    public GameObject nextItemObject;

    [Header("Flour / Aata System")]
    public TMPro.TextMeshProUGUI remainingAataText;
    public GameObject aataKhatamPanel;
    public Button goToShopButton;

    [Header("Customer Settings")]
    public Sprite[] customerSprites;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioSource sfxSource;

    // --- Internal State ---
    private int currentCoins = 0;
    private int remainingFlourNaans = 100;
    private bool isAnimatingCard = false;
    private Vector2 cardOriginalPosition;
    private bool _flourDirty = false;   // batch PlayerPrefs save

    // Multi-item order system
    private struct OrderItem { public string itemName; public int count; }
    private List<OrderItem> orderQueue = new List<OrderItem>();
    private int currentItemIndex = 0;
    private int remainingCurrentItem = 0;
    private int totalItemsInOrder = 0;

    // Active food button scale juice
    private Button activeButton = null;
    private Vector3 activeOriginalScale;
    private Vector3 activeTargetScale;
    private float scaleSpeed = 15f;

    void Start()
    {
        currentCoins = PlayerPrefs.GetInt("Coins", 0);
        UpdateCurrencyText();
        remainingFlourNaans = PlayerPrefs.GetInt("RemainingFlour", 100);
        UpdateRemainingAataText();

        if (customerCardRect != null) cardOriginalPosition = customerCardRect.anchoredPosition;

        SetupFoodButton(naanButton, "naan");
        SetupFoodButton(chpatiButton, "chpati");
        SetupFoodButton(taftaanButton, "taftaan");
        SetupFoodButton(pthanWaliRotiButton, "pthanwaliroti");

        if (pauseButton != null) pauseButton.onClick.AddListener(OnPauseClicked);
        if (resumeButton != null) resumeButton.onClick.AddListener(() => { PlayClickSound(); if (pausePanel) pausePanel.SetActive(false); Time.timeScale = 1f; });
        if (goToShopButton != null) goToShopButton.onClick.AddListener(() => { PlayClickSound(); Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene("ShopSelector"); });
        if (pausePanel != null) pausePanel.SetActive(false);
        if (aataKhatamPanel != null) aataKhatamPanel.SetActive(remainingFlourNaans <= 0);

        // Show/hide buttons based on unlocks
        RefreshFoodButtonVisibility();

        if (remainingFlourNaans > 0) StartCoroutine(StartFirstOrder());
    }

    void SetupFoodButton(Button btn, string itemName)
    {
        if (btn == null) return;
        string capturedName = itemName;
        btn.onClick.AddListener(() => OnFoodButtonClicked(capturedName));
    }

    void RefreshFoodButtonVisibility()
    {
        bool chapatiUnlocked = PlayerPrefs.GetInt("Unlocked_ChapatiStove", 0) == 1;
        bool taftaanUnlocked = PlayerPrefs.GetInt("Unlocked_TaftaanTandoor", 0) == 1;
        bool laalRotiUnlocked = PlayerPrefs.GetInt("Unlocked_LaalRotiTandoor", 0) == 1;

        if (chpatiButton != null) chpatiButton.gameObject.SetActive(chapatiUnlocked);
        if (taftaanButton != null) taftaanButton.gameObject.SetActive(taftaanUnlocked);
        if (pthanWaliRotiButton != null) pthanWaliRotiButton.gameObject.SetActive(laalRotiUnlocked);
    }

    void Update()
    {
        if (activeButton != null)
            activeButton.transform.localScale = Vector3.Lerp(activeButton.transform.localScale, activeTargetScale, Time.deltaTime * scaleSpeed);
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && _flourDirty)
        {
            PlayerPrefs.SetInt("RemainingFlour", remainingFlourNaans);
            PlayerPrefs.Save();
            _flourDirty = false;
        }
    }

    void OnApplicationQuit()
    {
        if (_flourDirty)
        {
            PlayerPrefs.SetInt("RemainingFlour", remainingFlourNaans);
            PlayerPrefs.Save();
        }
    }

    void OnPauseClicked()
    {
        PlayClickSound();
        if (pausePanel != null)
        {
            bool isPaused = !pausePanel.activeSelf;
            pausePanel.SetActive(isPaused);
            Time.timeScale = isPaused ? 0f : 1f;
        }
    }

    void OnFoodButtonClicked(string itemName)
    {
        if (isAnimatingCard || remainingCurrentItem <= 0) return;
        if (remainingFlourNaans <= 0) { if (aataKhatamPanel) aataKhatamPanel.SetActive(true); return; }

        // Only accept correct food type
        if (orderQueue.Count == 0 || orderQueue[currentItemIndex].itemName != itemName) return;

        PlayClickSound();

        // Button scale juice
        Button clickedBtn = GetButtonForItem(itemName);
        if (clickedBtn != null)
        {
            activeButton = clickedBtn;
            activeOriginalScale = clickedBtn.transform.localScale;
            activeTargetScale = activeOriginalScale;
            clickedBtn.transform.localScale = activeOriginalScale * 0.85f;
        }

        remainingFlourNaans--;
        _flourDirty = true;   // save batched — not on every tap
        UpdateRemainingAataText();

        remainingCurrentItem--;
        UpdateRemainText();

        if (remainingCurrentItem <= 0)
        {
            // This item done — next item in queue?
            currentItemIndex++;
            if (currentItemIndex < orderQueue.Count)
            {
                // Animate text out and show next item
                StartCoroutine(ShowNextItemInOrder());
            }
            else
            {
                // Full order complete!
                StartCoroutine(CompleteOrderSequence());
            }
        }
        else if (remainingFlourNaans <= 0)
        {
            if (aataKhatamPanel) aataKhatamPanel.SetActive(true);
        }
    }

    Button GetButtonForItem(string itemName)
    {
        switch (itemName)
        {
            case "naan": return naanButton;
            case "chpati": return chpatiButton;
            case "taftaan": return taftaanButton;
            case "pthanwaliroti": return pthanWaliRotiButton;
        }
        return null;
    }

    IEnumerator StartFirstOrder()
    {
        GenerateNewOrder();
        yield return StartCoroutine(SlideInCard());
    }

    void GenerateNewOrder()
    {
        orderQueue.Clear();
        currentItemIndex = 0;

        bool chapatiUnlocked = PlayerPrefs.GetInt("Unlocked_ChapatiStove", 0) == 1;
        bool taftaanUnlocked = PlayerPrefs.GetInt("Unlocked_TaftaanTandoor", 0) == 1;
        bool laalRotiUnlocked = PlayerPrefs.GetInt("Unlocked_LaalRotiTandoor", 0) == 1;

        // Build pool of available items
        var available = new List<string>();
        available.Add("naan");
        if (chapatiUnlocked) available.Add("chpati");
        if (taftaanUnlocked) available.Add("taftaan");
        if (laalRotiUnlocked) available.Add("pthanwaliroti");

        // 1-3 different items per order
        int numItems = available.Count == 1 ? 1 : Random.Range(1, Mathf.Min(available.Count + 1, 4));
        // Shuffle and pick
        for (int i = available.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            string tmp = available[i]; available[i] = available[j]; available[j] = tmp;
        }
        for (int i = 0; i < numItems; i++)
        {
            int qty = Random.Range(2, 7);
            orderQueue.Add(new OrderItem { itemName = available[i], count = qty });
        }

        totalItemsInOrder = orderQueue.Count;
        SetCurrentItemFromQueue();
        ShowOrderText(false);
    }

    void SetCurrentItemFromQueue()
    {
        if (currentItemIndex >= orderQueue.Count) return;
        remainingCurrentItem = orderQueue[currentItemIndex].count;
    }

    string GetUrduName(string itemName)
    {
        switch (itemName)
        {
            case "naan": return "Naan";
            case "chpati": return "Chpati";
            case "taftaan": return "Taftaan";
            case "pthanwaliroti": return "Pthan Wali Roti";
        }
        return itemName;
    }

    void ShowOrderText(bool isSubsequent)
    {
        if (orderText == null) return;
        var item = orderQueue[currentItemIndex];
        string urduName = GetUrduName(item.itemName);

        string[] templates;
        if (!isSubsequent)
        {
            templates = new string[]
            {
                "Bhai {0} {1} lga do",
                "Lala {0} {1} de ftaft",
                "{0} {1} ready kr",
                "Bhai ftaft {0} {1} de"
            };
        }
        else
        {
            templates = new string[]
            {
                "Ab {0} {1} bhi lga do!",
                "{0} {1} bhi chahiye!",
                "Aur {0} {1} de do bhai!"
            };
        }

        string tpl = templates[Random.Range(0, templates.Length)];
        orderText.text = string.Format(tpl, item.count, urduName);
        UpdateRemainText();
    }

    void UpdateRemainText()
    {
        if (remainText == null || orderQueue.Count == 0) return;
        var item = orderQueue[currentItemIndex];
        remainText.text = GetUrduName(item.itemName) + ": " + remainingCurrentItem + "/" + item.count;
    }

    void UpdateCurrencyText()
    {
        if (currencyText != null) currencyText.text = "Rs. " + currentCoins;
    }

    void UpdateRemainingAataText()
    {
        if (remainingAataText != null) remainingAataText.text = remainingFlourNaans.ToString();
    }

    IEnumerator ShowNextItemInOrder()
    {
        // NOTE: isAnimatingCard intentionally NOT set here — player can keep tapping
        // the next item while the text transitions; only card slide blocks input.

        // Animate order text out (fade + slide up)
        if (orderText != null)
        {
            float t = 0f;
            Vector3 startPos = orderText.transform.localPosition;
            Vector3 endPos = startPos + Vector3.up * 60f;
            CanvasGroup cg = orderText.GetComponent<CanvasGroup>();
            if (cg == null) cg = orderText.gameObject.AddComponent<CanvasGroup>();
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                float p = t / 0.3f;
                cg.alpha = 1f - p;
                orderText.transform.localPosition = Vector3.Lerp(startPos, endPos, p);
                yield return null;
            }
            cg.alpha = 0f;
            orderText.transform.localPosition = startPos;
        }

        yield return new WaitForSeconds(0.1f);

        // Set next item
        SetCurrentItemFromQueue();
        ShowOrderText(true);

        // Animate text in
        if (orderText != null)
        {
            CanvasGroup cg = orderText.GetComponent<CanvasGroup>();
            Vector3 startPos = orderText.transform.localPosition + Vector3.down * 40f;
            Vector3 endPos = orderText.transform.localPosition;
            float t = 0f;
            orderText.transform.localPosition = startPos;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                float p = t / 0.35f;
                p = 1f - (1f - p) * (1f - p);
                if (cg != null) cg.alpha = p;
                orderText.transform.localPosition = Vector3.Lerp(startPos, endPos, p);
                yield return null;
            }
            if (cg != null) cg.alpha = 1f;
            orderText.transform.localPosition = endPos;
        }
    }

    IEnumerator CompleteOrderSequence()
    {
        isAnimatingCard = true;

        // Calculate reward - each item gives 25 coins
        int totalItems = 0;
        foreach (var item in orderQueue) totalItems += item.count;
        int reward = totalItems * 25;
        currentCoins += reward;
        PlayerPrefs.SetInt("Coins", currentCoins);
        PlayerPrefs.Save();
        UpdateCurrencyText();

        // Slide out right — use canvas-relative distance so it works on all screen sizes
        float offX = GetOffscreenX();
        float duration = 0.35f;
        float elapsed = 0f;
        Vector2 startPos = customerCardRect.anchoredPosition;
        Vector2 endPos = new Vector2(offX, startPos.y);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = elapsed / duration;
            p = p * p;
            customerCardRect.anchoredPosition = Vector2.Lerp(startPos, endPos, p);
            yield return null;
        }
        customerCardRect.anchoredPosition = endPos;

        // Prepare next order and new customer WHILE card is off-screen (no flicker)
        GenerateNewOrder();
        if (customerSprites != null && customerSprites.Length > 0 && customerAvatarImage != null)
            customerAvatarImage.sprite = customerSprites[Random.Range(0, customerSprites.Length)];

        // Flush flour count to PlayerPrefs now that order is complete
        if (_flourDirty) { PlayerPrefs.SetInt("RemainingFlour", remainingFlourNaans); _flourDirty = false; }
        PlayerPrefs.Save();

        // Slide in from left
        elapsed = 0f;
        Vector2 leftStart = new Vector2(-offX, startPos.y);
        customerCardRect.anchoredPosition = leftStart;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = elapsed / duration;
            p = 1f - (1f - p) * (1f - p);
            customerCardRect.anchoredPosition = Vector2.Lerp(leftStart, startPos, p);
            yield return null;
        }
        customerCardRect.anchoredPosition = startPos;

        isAnimatingCard = false;
    }

    float GetOffscreenX()
    {
        var parentRT = customerCardRect.parent as RectTransform;
        float parentHalf = parentRT != null ? parentRT.rect.width * 0.5f : 700f;
        float cardHalf  = customerCardRect.rect.width  * 0.5f;
        return parentHalf + cardHalf + 80f;
    }

    IEnumerator SlideInCard()
    {
        isAnimatingCard = true;
        float duration = 0.45f;
        float elapsed = 0f;
        Vector2 finalPos = cardOriginalPosition;
        Vector2 startPos = new Vector2(-GetOffscreenX(), finalPos.y);
        customerCardRect.anchoredPosition = startPos;

        // Set random customer
        if (customerSprites != null && customerSprites.Length > 0 && customerAvatarImage != null)
            customerAvatarImage.sprite = customerSprites[Random.Range(0, customerSprites.Length)];

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = elapsed / duration;
            p = 1f - (1f - p) * (1f - p);
            customerCardRect.anchoredPosition = Vector2.Lerp(startPos, finalPos, p);
            yield return null;
        }
        customerCardRect.anchoredPosition = finalPos;
        isAnimatingCard = false;
    }

    void PlayClickSound()
    {
        if (clickSound == null) return;
        if (sfxSource != null) sfxSource.PlayOneShot(clickSound);
        else AudioSource.PlayClipAtPoint(clickSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero);
    }
}