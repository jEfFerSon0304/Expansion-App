using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EventxRoamingManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;              // The main event info panel
    public Image eventImage;
    public TextMeshProUGUI eventType;
    public TextMeshProUGUI description;

    [Header("Buttons")]
    public Button btNextRound;
    public Button btEndGame;

    [Header("Other Panels")]
    public GameObject playerSelectionPanel;
    public GameObject celebrationPanel;

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);

        if (btNextRound != null)
            btNextRound.onClick.AddListener(OnNextRound);

        if (btEndGame != null)
            btEndGame.onClick.AddListener(OnEndGame);
    }

    public void ShowEvent(EventRoamingData eventData)
    {
        if (eventData == null)
        {
            Debug.LogWarning("⚠️ No event data provided to ShowEvent!");
            return;
        }

        if (panel == null)
        {
            Debug.LogWarning("⚠️ No panel assigned in EventxRoamingManager!");
            return;
        }

        panel.SetActive(true);
        if (eventImage) eventImage.sprite = eventData.Image;
        if (eventType) eventType.text = eventData.Name;
        if (description) description.text = eventData.Description;
    }

    void OnNextRound()
    {
        Debug.Log("➡️ Next Round button clicked.");

        if (panel != null)
            panel.SetActive(false);

        if (playerSelectionPanel != null)
        {
            playerSelectionPanel.SetActive(true);
            Debug.Log("✅ Player selection panel activated.");
        }
        else
        {
            Debug.LogWarning("⚠️ No Player Selection Panel assigned!");
        }
    }

    void OnEndGame()
    {
        Debug.Log("🏁 End Game button clicked.");

        if (panel != null)
            panel.SetActive(false);

        if (celebrationPanel != null)
        {
            celebrationPanel.SetActive(true);
            Debug.Log("🎉 Celebration panel activated.");
        }
        else
        {
            Debug.LogWarning("⚠️ No Celebration Panel assigned!");
        }
    }
}
