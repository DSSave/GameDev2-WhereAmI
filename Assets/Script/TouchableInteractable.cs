using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TouchableInteractable : MonoBehaviour
{
    public enum InteractType { Sign, Door }

    [Tooltip("เลือกเป้าหมายว่า Object")]
    public InteractType interactType;

    private void OnMouseDown()
    {
        InteractionSystem sys = FindFirstObjectByType<InteractionSystem>();

        if (sys != null)
        {
            // ส่งข้อมูลไปบอก InteractionSystem ว่าเราแตะอะไร
            sys.OnInteractTapped(interactType.ToString());
        }
    }
}
