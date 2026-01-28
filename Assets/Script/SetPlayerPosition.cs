using UnityEngine;

public class SetPlayerPosition : MonoBehaviour
{
    // เมื่อเริ่ม Scene นี้
    void Start()
    {
        // 1. ค้นหาตัวละครที่มี Tag ว่า "Player"
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            // 2. จับย้ายมายืนที่ตำแหน่งเดียวกับวัตถุนี้ทันที
            player.transform.position = transform.position;
            Debug.Log("Fixed Player Position to: " + transform.position);
        }
        else
        {
            Debug.LogError("หา Player ไม่เจอ! อย่าลืมติด Tag 'Player' ให้ตัวละครนะ");
        }
    }
}