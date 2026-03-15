using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GuidingLightControl : MonoBehaviour
{
    public Transform playerTransform;

    [Header("Level Settings (ด่านที่ไม่อยากให้มีแสง)")]
    [Tooltip("พิมพ์ชื่อ Scene ที่ต้องการซ่อนแสงนำทาง")]
    public string[] hiddenLevels;

    [Header("Position Settings")]
    public Vector3 offset = new Vector3(2f, 1f, 0f); // ระยะห่างจากผู้เล่น (X ควรเป็นค่าบวก)
    public float smoothTime = 0.3f; // เวลาหน่วงในการเคลื่อนที่ (ยิ่งมากยิ่ง "ไหล" ช้า)

    [Header("Turn Effect (ความสมจริง)")]
    public float rotationSpeed = 3f; // ความเร็วในการสลับฝั่ง
    public float turnArcHeight = 1.5f; // ความสูงที่จะยกตัวขึ้นตอนสลับฝั่ง (ทำให้ดูเหมือนบินข้ามหัว)

    [Header("Floating Effect (การลอยตัว)")]
    public float hoverSpeed = 2f; 
    public float hoverAmount = 0.15f; 

    private float currentDirection = 1f; 
    private Vector3 currentVelocity; 

    void Start()
    {
        CheckIfHiddenInThisLevel();

        if (gameObject.activeSelf && playerTransform == null)
        {
            StartCoroutine(FindPlayerCoroutine());
        }
    }

    private void CheckIfHiddenInThisLevel()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;

        foreach (string levelName in hiddenLevels)
        {
            if (currentSceneName == levelName)
            {
                // ถ้าชื่อตรงกัน ให้ปิดการทำงานของ Object แสงนี้ไปเลย
                gameObject.SetActive(false);
                Debug.Log("GuidingLight ถูกซ่อนในด่าน: " + currentSceneName);
                return;
            }
        }
    }

    private IEnumerator FindPlayerCoroutine()
    {
        GameObject player = null;

        // วนลูปหาจนกว่าจะเจอ Object ที่มี Tag ว่า "Player"
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                yield return null; // รอ 1 เฟรมถ้ายังหาไม่เจอ
            }
        }

        // เมื่อเจอแล้ว ให้เก็บค่า Transform และเซ็ตตำแหน่งเริ่มต้น
        playerTransform = player.transform;
        currentDirection = Mathf.Sign(playerTransform.localScale.x);
        transform.position = CalculateTargetPosition(currentDirection);
    }

    void LateUpdate()
    {
        // ถ้ายังหา Player ไม่เจอ ให้รอไปก่อน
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
