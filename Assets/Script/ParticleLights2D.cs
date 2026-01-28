using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal; // จำเป็นสำหรับ Light 2D

public class ParticleLights2D : MonoBehaviour
{
    [Header("Settings")]
    public ParticleSystem ps;           // ลาก Particle System มาใส่
    public GameObject lightPrefab;      // ลาก Prefab ไฟ (ที่มี Light 2D) มาใส่
    public int maxLights = 20;          // จำกัดจำนวนไฟ (อย่าเยอะมากเดี๋ยวเครื่องกระตุก)

    [Header("Light Adjustments")]
    public float intensityMultiplier = 1f; // ปรับความสว่างเพิ่ม/ลด

    private ParticleSystem.Particle[] particles;
    private List<GameObject> lightPool = new List<GameObject>();
    private List<Light2D> light2DPool = new List<Light2D>();

    void Start()
    {
        // 1. สร้างบ่อพักแสง (Object Pooling) เพื่อประหยัดทรัพยากร
        // สร้างไฟเตรียมรอไว้เลยตามจำนวน maxLights
        for (int i = 0; i < maxLights; i++)
        {
            GameObject obj = Instantiate(lightPrefab, transform);
            obj.SetActive(false); // ปิดไว้ก่อน

            lightPool.Add(obj);
            light2DPool.Add(obj.GetComponent<Light2D>()); // เก็บ component light ไว้จะได้ไม่ต้อง get ใหม่ตลอด
        }

        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    void LateUpdate()
    {
        // 2. ดึงข้อมูล Particle ทั้งหมดที่กำลังลอยอยู่
        int count = ps.GetParticles(particles);

        // 3. วนลูปจับคู่ แสง -> Particle
        for (int i = 0; i < maxLights; i++)
        {
            if (i < count) // ถ้ามี Particle ตัวที่ i อยู่
            {
                // เปิดไฟ
                lightPool[i].SetActive(true);

                // ย้ายตำแหน่งไฟไปที่ตำแหน่ง Particle (แปลง Local เป็น World Space)
                // หมายเหตุ: ถ้า Particle System ของคุณตั้ง Simulation Space เป็น World ให้ใช้บรรทัดล่าง
                // lightPool[i].transform.position = particles[i].position; 

                // ถ้า Simulation Space เป็น Local (ค่าเริ่มต้น) ให้ใช้แบบนี้:
                lightPool[i].transform.position = ps.transform.TransformPoint(particles[i].position);

                // (Optional) เอาสีจาก Particle มาใส่ไฟ (เพื่อให้ไฟวูบวาบตาม Particle)
                if (light2DPool[i] != null)
                {
                    Color particleColor = particles[i].GetCurrentColor(ps);
                    light2DPool[i].color = particleColor;
                    light2DPool[i].intensity = particleColor.a * intensityMultiplier; // ความสว่างตามความจาง
                }
            }
            else
            {
                // ถ้าไม่มี Particle ตัวนี้ (เช่น Particle ตายไปแล้ว) ให้ปิดไฟ
                lightPool[i].SetActive(false);
            }
        }
    }
}