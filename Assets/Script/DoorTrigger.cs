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
        // ตรวจสอบ FadeManager
        if (FadeManager.Instance != null)
        {
            // รอจนกว่า FadeIn จะทำงานเสร็จ
            yield return FadeManager.Instance.FadeIn();

            // รออีก 1 เฟรม (เผื่อไว้ หรือลบออกก็ได้ถ้าไม่จำเป็น)
            yield return null;
        }

        levelLoader.LoadlNextLevel();

        if (FadeManager.Instance != null)
        {
            // รอจนกว่า FadeOut จะทำงานเสร็จ
            yield return FadeManager.Instance.FadeOut();
        }
    }
}
