using UnityEngine;
using Unity.Cinemachine; // สำคัญมาก ต้องมีบรรทัดนี้
using System.Collections;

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
            StartCoroutine(FindPlayerCoroutine());
        }
    }

    private IEnumerator FindPlayerCoroutine()
    {
        while (target == null)
        {
            target = GameObject.FindGameObjectWithTag("Player");

            // ถ้ายังหาไม่เจอ ให้รอ 1 เฟรมแล้วหาใหม่
            if (target == null)
            {
                yield return null;
            }
        }

        // เมื่อเจอตัวผู้เล่นแล้ว ให้ตั้งค่ากล้องติดตามทันที
        if (vCam != null && target != null)
        {
            vCam.Follow = target.transform;

            // สั่งให้กล้องวาร์ปไปหาผู้เล่นทันทีในครั้งแรก ป้องกันกล้องสวิงมาจากจุดอื่น
            vCam.PreviousStateIsValid = false;

            // จัดตำแหน่งกล้องเริ่มต้น
            Vector3 snapPos = target.transform.position;
            snapPos.z = vCam.transform.position.z;
            vCam.transform.position = snapPos;

            Debug.Log("กล้องจับ Player ได้แล้ว! (ID: " + target.GetInstanceID() + ")");
        }
    }

    void LateUpdate()
    {
        //(กันหลุด) เช็คย้ำว่าถ้าค่า Follow ว่างเปล่า ให้จับใส่ใหม่ทันที
        if (vCam != null && vCam.Follow == null && target != null)
        {
            vCam.Follow = target.transform;
        }
    }
}
