using UnityEngine;
using UnityEngine.Rendering.Universal; // จำเป็นต้องใช้เพื่อเรียก Light2D ใน URP

[RequireComponent(typeof(Light2D))]
public class LightFlicker : MonoBehaviour
{
    private Light2D flameLight;

    [Header("Flicker Settings")]
    public float minIntensity = 0.8f;   // ความสว่างน้อยสุดตอนไฟหรี่
    public float maxIntensity = 1.5f;   // ความสว่างมากสุดตอนไฟลุกวูบ
    public float flickerSpeed = 5.0f;   // ความเร็วในการกระพริบ

    public float minOuterRadius = 3.5f; // รัศมีแสงแคบสุด
    public float maxOuterRadius = 4.2f; // รัศมีแสงกว้างสุด

    private float randomOffset;

    void Start()
    {
        flameLight = GetComponent<Light2D>();
        // สุ่มจุดเริ่มต้นของ Noise เพื่อไม่ให้ไฟหลายดวงกระพริบพร้อมกัน (ถ้ามีหลายดวง)
        randomOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        // ใช้ PerlinNoise สร้างคลื่นที่ต่อเนื่องและนุ่มนวล
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed + randomOffset, 0f);

        // นำค่า Noise (0 ถึง 1) มาคำนวณสัดส่วนความสว่างและรัศมี
        flameLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        flameLight.pointLightOuterRadius = Mathf.Lerp(minOuterRadius, maxOuterRadius, noise);
    }
}