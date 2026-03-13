using UnityEngine;

public class GuidingLightControl : MonoBehaviour
{
    public Transform playerTransform;

    [Header("Position Settings")]
    public Vector3 offset = new Vector3(2f, 1f, 0f); // ระยะห่างจากผู้เล่น (X ควรเป็นค่าบวก)
    public float smoothTime = 0.3f; // เวลาหน่วงในการเคลื่อนที่ (ยิ่งมากยิ่ง "ไหล" ช้า)

    [Header("Turn Effect (ความสมจริง)")]
    public float rotationSpeed = 3f; // ความเร็วในการสลับฝั่ง
    public float turnArcHeight = 1.5f; // ความสูงที่จะยกตัวขึ้นตอนสลับฝั่ง (ทำให้ดูเหมือนบินข้ามหัว)

    [Header("Floating Effect (การลอยตัว)")]
    public float hoverSpeed = 2f; 
    public float hoverAmount = 0.15f; 

    private float currentDirection; 
    private Vector3 currentVelocity; 

    void Start()
    {
        if (playerTransform != null)
        {
            currentDirection = Mathf.Sign(playerTransform.localScale.x);
            transform.position = CalculateTargetPosition(currentDirection);
        }
    }

    void LateUpdate() // ใช้ LateUpdate เพื่อให้ขยับหลังจาก Player ขยับเสร็จแล้ว (ลดอาการสั่น)
    {
        if (playerTransform == null) return;

        float targetDirection = Mathf.Sign(playerTransform.localScale.x);

        currentDirection = Mathf.Lerp(currentDirection, targetDirection, rotationSpeed * Time.deltaTime);

        Vector3 targetPosition = CalculateTargetPosition(currentDirection);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
    }

    // ฟังก์ชันคำนวณตำแหน่ง
    Vector3 CalculateTargetPosition(float dir)
    {
        float targetX = offset.x * dir;

        float arcY = (1f - Mathf.Abs(dir)) * turnArcHeight;

        float floatingY = Mathf.Sin(Time.time * hoverSpeed) * hoverAmount;

        float targetY = offset.y + arcY + floatingY;

        return playerTransform.position + new Vector3(targetX, targetY, 0);
    }
}
