using UnityEngine;
using Unity.Cinemachine; // สำคัญมาก ต้องมีบรรทัดนี้

public class CameraFindPlayer : MonoBehaviour
{
    private CinemachineCamera vCam; // ตัวแปรเก็บ Component กล้อง (เวอร์ชัน 3)
    private GameObject target;

    void Start()
    {
        // 1. ค้นหา Component กล้อง ทั้งในตัวมันเอง และในลูกๆ (แก้ปัญหาแปะผิดที่)
        vCam = GetComponentInChildren<CinemachineCamera>();

        // ถ้ายังไม่เจอ ลองหาจากทั้ง Scene (ไม้ตายสุดท้าย)
        if (vCam == null)
        {
            vCam = FindFirstObjectByType<CinemachineCamera>();
        }

        if (vCam == null)
        {
            Debug.LogError("หา CinemachineCamera ไม่เจอเลย! เช็คว่าลง Package ถูกต้องไหม?");
        }
        else
        {
            Debug.Log("เจอตัวกล้องแล้ว: " + vCam.name);
        }
    }

    void LateUpdate()
    {
        // ถ้าไม่มีกล้อง ก็ทำงานไม่ได้
        if (vCam == null) return;

        // 2. ถ้ายังไม่มีเป้าหมาย (Player) ให้ค้นหา
        if (target == null)
        {
            // ค้นหา Player จาก Tag (ต้องสะกดถูกเป๊ะๆ)
            target = GameObject.FindGameObjectWithTag("Player");

            if (target != null)
            {
                // 3. สั่งให้กล้องจับ Player
                vCam.Follow = target.transform;
                vCam.PreviousStateIsValid = false;

                Vector3 snapPos = target.transform.position;
                snapPos.z = vCam.transform.position.z; // รักษาระยะลึกของกล้องไว้
                vCam.transform.position = snapPos;

                Debug.Log("กล้องจับ Player ได้แล้ว! (ID: " + target.GetInstanceID() + ")");
            }
        }

        // 4. (กันหลุด) เช็คย้ำว่าถ้าค่า Follow ว่างเปล่า ให้จับใส่ใหม่ทันที
        if (vCam.Follow == null && target != null)
        {
            vCam.Follow = target.transform;
        }
    }
}
