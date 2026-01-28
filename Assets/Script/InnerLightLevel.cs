using UnityEngine;
using UnityEngine.SceneManagement;

public class InnerLightSprite : MonoBehaviour
{
    [Header("Settings")]
    public float baseSize = 3f;      // ขนาดเริ่มต้น (Level 0)
    public float sizePerLevel = 5f;  // ขนาดที่จะใหญ่ขึ้นต่อ 1 ด่าน

    void Start()
    {
        UpdateAuraSize();
    }

    void UpdateAuraSize()
    {
        // 1. ดึงเลข Level ปัจจุบัน
        int levelIndex = SceneManager.GetActiveScene().buildIndex;

        // 2. คำนวณขนาด (ยิ่ง Level เยอะ ยิ่งวงใหญ่)
        float finalSize = baseSize + (levelIndex * sizePerLevel);

        // 3. ปรับขนาด Sprite (Scale)
        transform.localScale = new Vector3(finalSize, finalSize, 5f);

        Debug.Log($"Inner Light (Aura) ขยายขนาดเป็น: {finalSize} (Level {levelIndex})");
    }
}