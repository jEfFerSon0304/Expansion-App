using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CartWheel : MonoBehaviour
{
    [Header("Setup")]
    public RectTransform wheel;         // The spinning wheel
    public Button spinButton;           // Button to trigger spin
    public string[] eventNames;         // 12 event names in order (clockwise)
    public int minSpins = 3;            // Minimum full rotations
    public int maxSpins = 5;            // Maximum full rotations
    public float spinDuration = 3f;     // Time to spin

    private bool isSpinning = false;

    void Start()
    {
        if (wheel != null)
            wheel.rotation = Quaternion.Euler(0, 0, 0);

        spinButton.onClick.AddListener(StartSpin);
    }

    public void StartSpin()
    {
        if (isSpinning) return;
        if (eventNames == null || eventNames.Length == 0)
        {
            Debug.LogWarning("CartWheel: No event names assigned!");
            return;
        }

        // Reset wheel rotation before spinning
        if (wheel != null)
            wheel.rotation = Quaternion.Euler(0, 0, 0);

        // Pick a random segment first
        int selectedIndex = Random.Range(0, eventNames.Length);

        // Calculate exact final rotation
        float degreesPerSegment = 360f / eventNames.Length;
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
            // Smooth ease-out curve
            float angle = Mathf.Lerp(startAngle, finalAngle, 1f - Mathf.Pow(1f - t, 3f));
            wheel.rotation = Quaternion.Euler(0, 0, angle);
            yield return null;
        }

        // Snap exactly to final angle
        wheel.rotation = Quaternion.Euler(0, 0, finalAngle);
        isSpinning = false;

        string selectedEvent = eventNames[selectedIndex];
        Debug.Log($"🎯 Wheel stopped at: {selectedEvent}");
        TriggerEvent(selectedEvent);
    }

    void TriggerEvent(string eventName)
    {
        // Example event handling
        switch (eventName)
        {
            case "Reflex Duel":
                Debug.Log("Start Reflex Duel!");
                break;
            case "Lucky Chest":
                Debug.Log("Open Lucky Chest!");
                break;
            
            // Add all 12 events here
            default:
                Debug.Log($"Event '{eventName}' triggered!");
                break;
        }
    }
}
