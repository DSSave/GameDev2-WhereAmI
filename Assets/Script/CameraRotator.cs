using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CameraRotator : MonoBehaviour
{
    [Header("Camera References")]
    [Tooltip("ลากกล้อง Cinemachine ในฉากมาใส่ช่องนี้")]
    [SerializeField] private CinemachineCamera cam;

    [Header("Spin Settings")]
    [Tooltip("องศาที่ต้องการหมุน (180 = กลับหัวค้างไว้, 360 = หมุนครบ 1 รอบกลับมาท่าเดิม)")]
    [SerializeField] private float targetAngle = 180f;

    [Tooltip("เวลาที่ใช้ในการหมุนจนเสร็จ (วินาที)")]
    [SerializeField] private float duration = 3f;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // เช็คว่าคนที่มาชนคือ Player และยังไม่เคยหมุนกล้องมาก่อน
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            if (cam != null)
            {
                // สั่งเริ่มการทำงานของแอนิเมชันหมุนกล้อง
                StartCoroutine(SpinCameraRoutine());
            }
            else
            {
                Debug.LogWarning("ยังไม่ได้ใส่กล้อง CinemachineCamera ในสคริปต์ CameraSpinTrigger!");
            }
        }
    }

    private IEnumerator SpinCameraRoutine()
    {
        float elapsed = 0f;

        // ในเวอร์ชัน 3 เราต้องดึงค่า Lens ออกมาเป็นตัวแปรก่อน ถึงจะแก้ค่าได้
        var lens = cam.Lens;
        float startAngle = lens.Dutch;
        float endAngle = startAngle + targetAngle;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // คำนวณความคืบหน้า (0 ถึง 1) และทำให้การหมุนมีความนุ่มนวล
            float t = elapsed / duration;
            float smoothT = t * t * (3f - 2f * t);

            // อัปเดตองศากล้อง
            lens.Dutch = Mathf.Lerp(startAngle, endAngle, smoothT);
            cam.Lens = lens; // นำค่าที่แก้แล้ว ส่งกลับคืนไปที่กล้อง

            yield return null; // รอเฟรมถัดไป
        }

        // เมื่อจบการหมุน บังคับให้องศาตรงเป๊ะกับที่ตั้งค่าไว้
        lens.Dutch = endAngle;
        cam.Lens = lens;
    }
}