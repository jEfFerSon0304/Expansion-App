using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CartWheel : MonoBehaviour
{
    [Header("References")]
    public EventxRoamingManager eventPanelManager;   // Manager that shows the event info panel

    [Header("Setup")]
    public RectTransform wheel;                   // The spinning wheel
    public Button spinButton;                     // Button to trigger spin
    public EventRoamingData[] eventRoamingDatas;            // Array of ScriptableObjects (one for each event)
    public int minSpins = 5;                      // Minimum full rotations
    public int maxSpins = 10;                     // Maximum full rotations
    public float spinDuration = 5f;               // Time to spin

    private bool isSpinning = false;

    void Start()
    {
        if (wheel != null)
            wheel.rotation = Quaternion.Euler(0, 0, 0);

        if (spinButton != null)
            spinButton.onClick.AddListener(StartSpin);
    }

    public void StartSpin()
    {
        if (isSpinning) return;

        if (eventRoamingDatas == null || eventRoamingDatas.Length == 0)
        {
            Debug.LogWarning("CartWheel: No events assigned!");
            return;
        }

        // Reset wheel rotation before spinning
        if (wheel != null)
            wheel.rotation = Quaternion.Euler(0, 0, 0);

        // Pick a random segment (event)
        int selectedIndex = Random.Range(0, eventRoamingDatas.Length);

        // Calculate exact final rotation
        float degreesPerSegment = 360f / eventRoamingDatas.Length;
        int fullRotations = Random.Range(minSpins, maxSpins + 1);
        float finalAngle = fullRotations * 360f + selectedIndex * degreesPerSegment + (degreesPerSegment / 2f);

        StartCoroutine(SpinToTarget(finalAngle, spinDuration, selectedIndex));
    }

    IEnumerator SpinToTarget(float finalAngle, float duration, int selectedIndex)
    {
        isSpinning = true;
        float startAngle = wheel.eulerAngles.z;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float angle = Mathf.Lerp(startAngle, finalAngle, 1f - Mathf.Pow(1f - t, 3f)); // ease-out curve
            wheel.rotation = Quaternion.Euler(0, 0, angle);
            yield return null;
        }

        wheel.rotation = Quaternion.Euler(0, 0, finalAngle);
        isSpinning = false;

        EventRoamingData selectedEvent = eventRoamingDatas[selectedIndex];
        Debug.Log($"🎯 Wheel stopped at: {selectedEvent.Name}");

        TriggerEvent(selectedEvent);
    }

    void TriggerEvent(EventRoamingData eventRoamingDatas)
    {
        if (eventPanelManager != null)
        {
            eventPanelManager.ShowEvent(eventRoamingDatas);
        }
        else
        {
            Debug.LogWarning("CartWheel: No EventPanelManager assigned!");
        }
    }
}
