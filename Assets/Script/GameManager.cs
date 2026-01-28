using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    void Awake()
    {
        // เช็คว่ามีตัวละครนี้อยู่แล้วหรือยัง
        if (Instance == null)
        {
            Instance = this; // ถ้ายังไม่มี ให้ตัวนี้เป็นตัวหลัก
            DontDestroyOnLoad(gameObject); // สั่งห้ามทำลายเมื่อเปลี่ยน Scene
        }
        else
        {
            Destroy(gameObject); // ถ้ามีอยู่แล้ว ให้ทำลายตัวที่เพิ่งเกิดใหม่ทิ้งซะ (กันซ้ำ)
        }
    }
}
