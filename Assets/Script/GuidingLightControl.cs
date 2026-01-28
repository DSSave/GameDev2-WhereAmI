using UnityEngine;

public class GuidingLightControl : MonoBehaviour
{
    public Transform playerTransform;
    public Vector3 offset = new Vector3(2f, 1f, 0f);
    public float smoothSpeed = 5f;
    public float rotationSpeed = 3f; // ความเร็วในการหมุนรอบตัวละคร

    private float currentDirection; // ทิศทางปัจจุบันของแสง (เก็บค่าแบบ smooth)

    void Start()
    {
        if (playerTransform != null)
        {
            currentDirection = Mathf.Sign(playerTransform.localScale.x);
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        // 1. ทิศทางเป้าหมายของผู้เล่น
        float targetDirection = Mathf.Sign(playerTransform.localScale.x);

        // 2. ให้ทิศทางของแสงค่อยๆ ตามทิศทางเป้าหมาย (ไม่กระโดดทันที)
        currentDirection = Mathf.Lerp(currentDirection, targetDirection, rotationSpeed * Time.deltaTime);

        // 3. คำนวณตำแหน่งเป้าหมาย (ใช้ currentDirection แทน targetDirection)
        Vector3 targetPos = playerTransform.position + new Vector3(offset.x * currentDirection, offset.y, 0);

        // 4. เคลื่อนแสงไปหาจุดเป้าหมายแบบนุ่มนวล
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
}
