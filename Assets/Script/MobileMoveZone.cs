using UnityEngine;
using UnityEngine.EventSystems; // จำเป็นสำหรับการรับค่าทัชสกรีน
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

// สคริปต์นี้ต้องใช้คู่กับ UI Image
[RequireComponent(typeof(Image))]
public class MobileMoveZone : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Settings")]
    [Tooltip("ใส่ -1 สำหรับปุ่มฝั่งซ้าย และ 1 สำหรับปุ่มฝั่งขวา")]
    public int direction;

    // ตัวแปร Static (ส่วนกลาง) สำหรับส่งค่าไปให้ PlayerController
    public static int currentMoveInput = 0;

    private Image zoneImage;

    void Start()
    {
        zoneImage = GetComponent<Image>();

        // รีเซ็ตค่าการเดินทุกครั้งที่เริ่มด่านใหม่
        currentMoveInput = 0;

        // เช็คว่าเป็นด่าน 1 (Level1-1 หรือ Level1-2) ไหม
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "Level1-1" || sceneName == "Level1-2")
        {
            StartCoroutine(FlashAndFadeRoutine());
        }
        else
        {
            // ด่านอื่นให้ปุ่มโปร่งใส (ล่องหน) ไปเลยตั้งแต่เริ่ม
            SetAlpha(0f);
        }
    }

    private IEnumerator FlashAndFadeRoutine()
    {
        // แนะนำผู้เล่น: กระพริบสีขาว 3 ครั้ง
        for (int i = 0; i < 3; i++)
        {
            SetAlpha(0.3f); // สว่าง (ปรับให้จางๆ ไม่บังเกม)
            yield return new WaitForSeconds(0.4f);
            SetAlpha(0.05f); // มืดลง
            yield return new WaitForSeconds(0.4f);
        }

        // ค่อยๆ จางหายไปจนล่องหน
        float t = 0.3f;
        while (t > 0f)
        {
            t -= Time.deltaTime * 0.3f;
            SetAlpha(Mathf.Clamp01(t));
            yield return null;
        }

        SetAlpha(0f); // ล่องหนสมบูรณ์ (แต่ปุ่มยังกดได้ปกติ)
    }

    private void SetAlpha(float alpha)
    {
        if (zoneImage != null)
        {
            Color c = Color.white; // ให้เป็นสีขาว
            c.a = alpha;
            zoneImage.color = c;
        }
    }

    // เมื่อนิ้วแตะหน้าจอ (หรือเมาส์คลิก)
    public void OnPointerDown(PointerEventData eventData)
    {
        currentMoveInput = direction;
    }

    // เมื่อปล่อยนิ้ว (หรือปล่อยเมาส์)
    public void OnPointerUp(PointerEventData eventData)
    {
        // ป้องกันบั๊กกรณีสลับนิ้วกดซ้ายขวาไวๆ ให้หยุดเดินเฉพาะเมื่อปล่อยนิ้วฝั่งที่กำลังเดินอยู่
        if (currentMoveInput == direction)
        {
            currentMoveInput = 0;
        }
    }
}