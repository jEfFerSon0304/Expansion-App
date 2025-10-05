using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class SlotMachineReel : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelPlayerList;
    public GameObject panelResult;

    [Header("ScrollView / Reel")]
    public RectTransform content; // ScrollView Content
    public Button spinButton;
    public float spinSpeed = 1500f;       // initial spin speed
    public float spinDuration = 3f;       // full speed
    public float slowDownDuration = 1.5f; // smooth slowdown

    [Header("Result")]
    public TextMeshProUGUI selectedPlayerText;

    [Header("Player Names")]
    public List<string> playerNames = new List<string>();

    private bool spinning = false;
    private float playerHeight = 150f; // height of each name item
    public MinigameManager minigameManager;


    void Start()
    {
        spinButton.onClick.AddListener(StartSpin);
        SetupContent();
    }

    void SetupContent()
    {
        foreach (Transform child in content) Destroy(child.gameObject);

        // Create UI elements for each player
        foreach (string name in playerNames)
            CreatePlayerText(name);
    }

    void CreatePlayerText(string name)
    {
        GameObject go = new GameObject("PlayerName", typeof(TextMeshProUGUI));
        go.transform.SetParent(content, false);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = name;
        tmp.fontSize = 36;
        tmp.alignment = TextAlignmentOptions.Center;

        LayoutElement layout = go.AddComponent<LayoutElement>();
        layout.preferredHeight = playerHeight;
    }

    void StartSpin()
    {
        if (!spinning) StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        spinning = true;
        float elapsed = 0f;
        float currentSpeed = spinSpeed;

        // --- Phase 1: Full-speed spin ---
        while (elapsed < spinDuration)
        {
            ScrollChildren(currentSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // --- Phase 2: Slowdown ---
        float t = 0f;
        while (t < slowDownDuration)
        {
            t += Time.deltaTime;
            float speed = Mathf.Lerp(currentSpeed, 0f, t / slowDownDuration);
            ScrollChildren(speed * Time.deltaTime);
            yield return null;
        }

        // --- Snap to nearest player ---
        SnapToPlayer();

        spinning = false;
    }

    void ScrollChildren(float move)
    {
        foreach (RectTransform child in content)
        {
            child.anchoredPosition += new Vector2(0, -move);

            // If child moved above top, reposition to bottom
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
        // Find the child closest to center (0)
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
            // Snap content so closest child aligns at center
            float delta = closest.anchoredPosition.y;
            content.anchoredPosition -= new Vector2(0, delta);
            selectedPlayerText.text = closest.GetComponent<TextMeshProUGUI>().text;
            panelPlayerList.SetActive(true);
            panelResult.SetActive(true);
        }
    }

    public void OnTapToContinue()
    {

        // Tell MinigameManager to start a random minigame
        minigameManager.StartRandomMinigame();
    }
}
