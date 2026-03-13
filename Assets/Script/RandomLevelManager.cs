using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[System.Serializable]
public class LevelGroup
{
    public string levelName; // ชื่อกลุ่มด่าน เช่น "Level 1", "Level 2"
    public List<string> sceneNames; // ใส่ชื่อ Scene ย่อยที่จะใช้สุ่ม เช่น "Level 1-1", "Level 1-2"
}

public class RandomLevelManager : MonoBehaviour
{
    public static RandomLevelManager Instance;

    [Header("Level Groups")]
    public List<LevelGroup> allLevels; // ใส่กลุ่มด่านและชื่อ Scene ย่อยใน Inspector

    [Header("ตั้งค่าเริ่มอัตโนมัติสำหรับการเทส")]
    public bool autoStartOnPlay = true;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // ไม่ทำลายเมื่อโหลด Scene ใหม่
        }
        else
        {
            Destroy(gameObject); // ถ้ามี Instance อยู่แล้ว ให้ทำลายตัวนี้
        }
    }

    void Start()
    {
        // ถ้าตั้งค่า autoStartOnPlay เป็น true ไว้ ให้รันฟังก์ชัน StartGame() ทันที
        if (autoStartOnPlay)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        LoadRandomSceneFromLevel(0);
    }

    public void LoadRandomSceneFromLevel(int levelIndex)
    {
        if(levelIndex < allLevels.Count)
        {
            List<string> sceneToRandom = allLevels[levelIndex].sceneNames;

            if(sceneToRandom.Count > 0)
            {
                int randomIndex = Random.Range(0, sceneToRandom.Count);
                string sceneToLoad = sceneToRandom[randomIndex];

                Debug.Log($"กำลังสุ่ม Level {levelIndex + 1} ได้ด่าน: {sceneToLoad}");

                SceneManager.LoadScene(sceneToLoad);
            }
            else Debug.LogWarning($"Level {levelIndex + 1} ยังไม่ได้ใส่ชื่อ Scene ย่อย");
        }else Debug.LogError("ไม่พบ Level ที่ระบุใน List");
    }
}
