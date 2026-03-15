using UnityEngine;

public class LightDragEffect : MonoBehaviour
{
    [Header("References")]
    [Tooltip("ลาก GameObject หลักของผู้เล่นที่มี Rigidbody2D มาใส่ตรงนี้")]
    public Rigidbody2D playerRb;

    [Header("Drag Settings")]
    [Tooltip("ความแรงของการดึงแสงไปด้านหลัง (ยิ่งเยอะ แสงยิ่งเยื้องไปไกล)")]
    public float dragMultiplier = 0.05f;

    [Tooltip("ระยะห่างสูงสุดที่แสงจะหลุดออกจากศูนย์กลางตัวผู้เล่นได้")]
    public float maxDistance = 0.5f;

    [Tooltip("ความนุ่มนวลในการเลื่อนตำแหน่ง (ยิ่งเยอะ ยิ่งตอบสนองไว)")]
    public float smoothSpeed = 5.0f;

    private Vector3 originalLocalPosition;

    void Start()
    {
        // บันทึกตำแหน่งเริ่มต้นของแสงเอาไว้ (ปกติควรเป็น 0, 0, 0 ถ้าอยู่ตรงกลางตัวผู้เล่นพอดี)
        originalLocalPosition = transform.localPosition;
    }

    void Update()
    {
        if (playerRb != null)
        {
            // 1. ดึงค่าความเร็วของผู้เล่นมา แล้วกลับทิศทางโดยการคูณด้วยติดลบ (-)
            Vector2 velocity = playerRb.velocity;
            Vector3 targetOffset = new Vector3(-velocity.x, -velocity.y, 0f) * dragMultiplier;

            // 2. จำกัดระยะทาง (Clamp) ไม่ให้แสงกระเด็นหลุดออกไปไกลเกินไปจนดูผิดธรรมชาติ
            targetOffset = Vector3.ClampMagnitude(targetOffset, maxDistance);

            // 3. กำหนดตำแหน่งเป้าหมายที่แสงควรจะเลื่อนไป
            Vector3 targetPosition = originalLocalPosition + targetOffset;

            // 4. ใช้ Lerp เพื่อเลื่อนตำแหน่งแสงไปหาเป้าหมายอย่างนุ่มนวล ไม่กระตุก
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * smoothSpeed);
        }
    }
}