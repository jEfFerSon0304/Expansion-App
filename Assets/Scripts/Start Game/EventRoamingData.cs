using UnityEngine;

[CreateAssetMenu(fileName = "NewEventData", menuName = "Game/Event Data")]
public class EventRoamingData : ScriptableObject
{
    [Header("Event/Roaming Info")]
    public string Name;             // e.g., "Reflex Duel"
    [TextArea(2, 5)]
    public string Description;      // e.g., "Two players compete in reflex challenge."
    public Sprite Image;            // Icon or picture for the event
}
