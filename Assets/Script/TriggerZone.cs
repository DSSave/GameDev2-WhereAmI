using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    public enum ZoneType { HintSign, LockedDoor }
    public ZoneType type;

    [Header("Settings for Hint")]
    [TextArea] public string hintMessage = "Mareridt";

    [Header("Settings for Door")]
    public string doorQuestion = "What is the key?";
    public string doorPassword = "Mareridt";
    public int nextLevelIndex = 1;

    private InteractionSystem system;

    void Start()
    {
        system = FindObjectOfType<InteractionSystem>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && system != null)
        {
            Debug.Log("Player entered trigger zone: " + type.ToString());
            if (type == ZoneType.HintSign)
            {
                system.TriggerHintEnter(hintMessage);
            }
            else if (type == ZoneType.LockedDoor)
            {
                system.TriggerDoorEnter(nextLevelIndex, doorPassword, doorQuestion);
            }
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && system != null)
        {
            if (type == ZoneType.HintSign)
            {
                system.TriggerHintExit();
            }
            else if (type == ZoneType.LockedDoor)
            {
                system.TriggerDoorExit();
            }
        }
    }
}
