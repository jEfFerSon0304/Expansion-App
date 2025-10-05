using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelEnterCount;
    public GameObject panelEnterNames;
    public GameObject panelPlayerList;
    public GameObject panelResult;

    [Header("Enter Player Count")]
    public TMP_Dropdown playerCountDropdown;
    public Button confirmCountButton;

    [Header("Enter Player Names")]
    public TMP_InputField playerNameInput;
    public Button nextPlayerButton;
    public TextMeshProUGUI enterNameText;

    [Header("Player List / Reel")]
    public RectTransform content; 
    public Button spinButton;
    public float spinSpeed = 1500f;       // initial spin speed
    public float spinDuration = 5f;       // full speed spin time
    public float slowDownDuration = 10f; // smooth slowdown

    [Header("Result")]
    public TextMeshProUGUI selectedPlayerText;
    public Button tapButton;


    private List<string> playerNames = new List<string>();
    private int totalPlayers;
    private int currentPlayerIndex = 0;
    private bool spinning = false;
    private float playerHeight = 150f; // must match UI Text height

    private VerticalLayoutGroup layoutGroup;
    private ContentSizeFitter fitter;

    public MinigameManager minigameManager;

    public UIFadeEffectScript enterCountFader;

    public GameObject eventCartWheelPanel;


    void Start()
    {

        // Optional: Hide all other panels
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }

        // Show cart wheel panel
        if (eventCartWheelPanel != null)
            eventCartWheelPanel.SetActive(true);

        // Cache Layout components
        layoutGroup = content.GetComponent<VerticalLayoutGroup>();
        fitter = content.GetComponent<ContentSizeFitter>();

        // Initial panel setup
        panelEnterCount.SetActive(false); // optional, will activate on fade
        enterCountFader.FadeIn();
        panelEnterNames.SetActive(false);
        panelPlayerList.SetActive(false);
        panelResult.SetActive(false);

        confirmCountButton.onClick.AddListener(OnConfirmCount);
        nextPlayerButton.onClick.AddListener(OnNextPlayer);
        spinButton.onClick.AddListener(StartSpin);
        tapButton.onClick.AddListener(OnTapToContinue);
    }

    #region Enter Player Count
    void OnConfirmCount()
    {
        totalPlayers = playerCountDropdown.value + 2; // dropdown index 0 = 2 players
        panelEnterCount.SetActive(false);
        panelEnterNames.SetActive(true);
        currentPlayerIndex = 0;
        enterNameText.text = $"Enter Player {currentPlayerIndex + 1} Name";
    }
    #endregion

    #region Enter Player Names
    void OnNextPlayer()
    {
        string name = playerNameInput.text.Trim();
        if (string.IsNullOrEmpty(name)) return;

        playerNames.Add(name);
        playerNameInput.text = "";
        currentPlayerIndex++;

        if (currentPlayerIndex < totalPlayers)
        {
            enterNameText.text = $"Enter Player {currentPlayerIndex + 1} Name";
        }
        else
        {
            panelEnterNames.SetActive(false);
            panelPlayerList.SetActive(true);
            PopulatePlayerList();
        }
    }

    void PopulatePlayerList()
    {
        foreach (Transform child in content) Destroy(child.gameObject);

        // Disable Layout components
        if (layoutGroup != null) layoutGroup.enabled = false;
        if (fitter != null) fitter.enabled = false;

        int total = playerNames.Count;

        // Create original names
        for (int i = 0; i < total; i++)
        {
            CreatePlayerText(playerNames[i], i);
        }

        // Duplicate names below for smooth infinite spin
        for (int i = 0; i < total; i++)
        {
            CreatePlayerText(playerNames[i], i + total);
        }
    }

    void CreatePlayerText(string name, int index)
    {
        GameObject go = new GameObject("PlayerName", typeof(TextMeshProUGUI));
        go.transform.SetParent(content, false);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = name;
        tmp.fontSize = 60;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Overflow;

        RectTransform rt = go.GetComponent<RectTransform>();

        // Make each text element fixed size
        rt.sizeDelta = new Vector2(700, playerHeight);

        // Anchor to top-center of parent
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);

        // Position downward by index
        rt.anchoredPosition = new Vector2(0, -playerHeight * index);
    }


    #endregion

    #region Spin Reel
    void StartSpin()
    {
        if (!spinning)
            StartCoroutine(SpinReel());
    }

    IEnumerator SpinReel()
    {
        spinning = true;
        float elapsed = 0f;
        float currentSpeed = spinSpeed;

        // Phase 1: full-speed spin
        while (elapsed < spinDuration)
        {
            ScrollChildren(currentSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Phase 2: smooth slowdown
        float t = 0f;
        while (t < slowDownDuration)
        {
            t += Time.deltaTime;
            float speed = Mathf.Lerp(currentSpeed, 0f, t / slowDownDuration);
            ScrollChildren(speed * Time.deltaTime);
            yield return null;
        }

        // Snap to nearest player
        SnapToPlayer();
        spinning = false;
    }

    void ScrollChildren(float move)
    {
        foreach (RectTransform child in content)
        {
            child.anchoredPosition += new Vector2(0, -move);

            // Loop child to bottom if it moves above top
            if (child.anchoredPosition.y < -playerHeight)
            {
                float maxY = GetMaxY();
                child.anchoredPosition = new Vector2(0, maxY + playerHeight);
            }
        }
    }

    float GetMaxY()
    {
        float max = float.MinValue;
        foreach (RectTransform child in content)
            if (child.anchoredPosition.y > max) max = child.anchoredPosition.y;
        return max;
    }

    void SnapToPlayer()
    {
        RectTransform closest = null;
        float minDist = float.MaxValue;

        foreach (RectTransform child in content)
        {
            float dist = Mathf.Abs(child.anchoredPosition.y);
            if (dist < minDist)
            {
                minDist = dist;
                closest = child;
            }
        }

        if (closest != null)
        {
            float delta = closest.anchoredPosition.y;
            content.anchoredPosition -= new Vector2(0, delta);
            selectedPlayerText.text = closest.GetComponent<TextMeshProUGUI>().text;

            panelPlayerList.SetActive(true);
            panelResult.SetActive(true);
        }
    }
    #endregion

    public void OnTapToContinue()
    {
        panelPlayerList.SetActive(false);
        panelResult.SetActive(false);
        
        // Tell MinigameManager to start a random minigame
        minigameManager.StartRandomMinigame();
    }
}
