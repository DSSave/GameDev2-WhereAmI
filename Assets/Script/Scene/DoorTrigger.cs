using UnityEngine;
using System.Collections;

public class DoorTrigger : MonoBehaviour
{
    public LevelLoader levelLoader;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // เรียกใช้ Coroutine แทนการเขียน yield return ตรงๆ
            StartCoroutine(LoadLevelSequence());
        }
    }

    // สร้างฟังก์ชันใหม่ที่เป็น IEnumerator เพื่อรองรับ yield return
    private IEnumerator LoadLevelSequence()
    {
        Debug.Log("DoorTrigger: Fade Out...");
        if (FadeManager.Instance != null)
        {
            Debug.Log("DoorTrigger: Found FadeManager...");
            yield return FadeManager.Instance.FadeOut();
        }else
        {
            Debug.LogWarning("DoorTrigger: FadeManager not found!");
        }

        levelLoader.LoadlNextLevel();
    }
}
