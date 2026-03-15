using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public static int currentLevelTier = 1;

    [Header("Level Tiers (Scene Names)")]
    public List<string> tier1Levels = new List<string> { "Level1-1", "Level1-2" };
    public List<string> tier2Levels = new List<string> { "Level2-1", "Level2-2" };
    public List<string> tier3Levels = new List<string> { "Level3-1", "Level3-2" };
    public List<string> tier4Levels = new List<string> { "Level4-1", "Level4-2" };
    public List<string> tier5Levels = new List<string> { "Level5-1", "Level5-2" };
    public List<string> tier6Levels = new List<string> { "Level6-1", "Level6-2" };
    public List<string> tier7Level = new List<string> { "Level7" };

    #region For Debug
    private void Update()
    {
        // กดปุ่ม F1 บนคีย์บอร์ด: สุ่มด่านใหม่ใน Tier ปัจจุบัน
        if (Input.GetKeyDown(KeyCode.F1))
        {
            Debug.Log("Test: สุ่มด่านใหม่ใน Tier " + currentLevelTier);
            ReRollCurrentLevel();
        }

        // กดปุ่ม F2 บนคีย์บอร์ด: ข้ามไปด่านต่อไปทันที
        if (Input.GetKeyDown(KeyCode.F2))
        {
            Debug.Log("Test: ข้ามไปด่านถัดไป");
            SkipToNextLevel();
        }
    }

    public void ReRollCurrentLevel()
    {
        LoadRandomLevelFromTier(currentLevelTier);
    }

    // ฟังก์ชันข้ามด่าน (สามารถเอาไปผูกกับปุ่ม UI บนจอได้)
    public void SkipToNextLevel()
    {
        LevelCleared();
    }
    #endregion

    void Awake()
    {
        // เช็คว่ามีตัวละครนี้อยู่แล้วหรือยัง
        if (Instance == null)
        {
            Instance = this; // ถ้ายังไม่มี ให้ตัวนี้เป็นตัวหลัก
            DontDestroyOnLoad(gameObject); // สั่งห้ามทำลายเมื่อเปลี่ยน Scene
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
        else
        {
            Destroy(gameObject); // ถ้ามีอยู่แล้ว ให้ทำลายตัวที่เพิ่งเกิดใหม่ทิ้งซะ (กันซ้ำ)
        }
    }

    private void Start()
    {
        // เช็คว่าตอนนี้เรากำลังอยู่ในหน้า StartScene หรือไม่
        // ถ้าใช่ ให้ทำการสุ่มด่าน 1 ทันที
        if (SceneManager.GetActiveScene().name == "StartScene")
        {
            StartGame();
        }
    }

    // เรียกใช้ฟังก์ชันนี้เมื่อผู้เล่นผ่านด่าน
    public void LoadNextRandomLevel()
    {
        currentLevelTier++;
        List<string> levelPool = GetLevelPool(currentLevelTier);

        if (levelPool != null && levelPool.Count > 0)
        {
            string randomScene = levelPool[Random.Range(0, levelPool.Count)];
            SceneManager.LoadScene(randomScene);
        }
        else
        {
            Debug.Log("Game Cleared or Tier not found!");
        }
    }
    public void StartGame()
    {
        currentLevelTier = 1;
        LoadRandomLevelFromTier(currentLevelTier);
    }

    // ฟังก์ชันนี้จะถูกเรียกเมื่อผู้เล่นเดินเข้าประตูหรือจุดจบด่าน
    public void LevelCleared()
    {
        currentLevelTier++; // เพิ่มระดับ Tier

        if (currentLevelTier <= 7)
        {
            LoadRandomLevelFromTier(currentLevelTier);
        }
        else
        {
            Debug.Log("ไม่มีด่านต่อไปแล้ว (จบด่าน 7)");
        }
    }

    // ฟังก์ชันสำหรับตอนที่ผู้เล่นเลือก "I am not ready" หรือ "Hope dies here"
    public void ResetToLevel1()
    {
        currentLevelTier = 1;
        LoadRandomLevelFromTier(currentLevelTier);
    }

    // ฟังก์ชันหลักที่ใช้สุ่มโหลด Scene
    private void LoadRandomLevelFromTier(int tier)
    {
        List<string> levelPool = GetLevelPool(tier);

        if (levelPool != null && levelPool.Count > 0)
        {
            // สุ่มหา Index จากจำนวนฉากที่มีใน Tier นั้น
            int randomIndex = Random.Range(0, levelPool.Count);
            string sceneToLoad = levelPool[randomIndex];

            Debug.Log("กำลังโหลดด่าน: " + sceneToLoad + " (Tier: " + tier + ")");
            StartCoroutine(LoadLevelWithFade(sceneToLoad));
        }
        else
        {
            Debug.LogError("ไม่พบรายชื่อ Scene ใน Tier " + tier);
        }
    }

    private IEnumerator LoadLevelWithFade(string sceneName)
    {
        // 1. ค้นหา Animator ของตัว Fade ใน Scene ปัจจุบัน (จากสคริปต์เดิมของคุณ)
        Animator fadeAnimator = null;
        LevelLoader loaderScript = FindObjectOfType<LevelLoader>();

        if (loaderScript != null)
        {
            fadeAnimator = loaderScript.GetComponentInChildren<Animator>();
        }

        // 2. ถ้าหาเจอ ให้เล่นแอนิเมชันของคุณ
        if (fadeAnimator != null)
        {
            fadeAnimator.SetTrigger("Start"); // *** ถ้า Trigger ของคุณชื่ออื่น ให้แก้คำว่า "Start" นะครับ ***
            yield return new WaitForSeconds(1f); // รอให้จอมืด 1 วินาที

            SceneManager.LoadScene(sceneName);
        }
        // 3. ระบบสำรองฉุกเฉิน: ถ้าด่านไหนลืมใส่ LevelLoader จะสร้างจอดำ Fade ให้เอง
        else
        {
            GameObject fadeObj = new GameObject("EmergencyFadeCanvas");
            Canvas canvas = fadeObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999; // ให้อยู่บนสุด

            UnityEngine.UI.Image img = fadeObj.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0, 0, 0, 0); // สีดำแบบโปร่งใส
            DontDestroyOnLoad(fadeObj);

            // ค่อยๆ มืดลง (Fade Out)
            float timer = 0;
            while (timer < 1f)
            {
                timer += Time.deltaTime;
                img.color = new Color(0, 0, 0, timer / 1f);
                yield return null;
            }

            // โหลดด่านใหม่
            SceneManager.LoadScene(sceneName);

            // ค่อยๆ สว่างขึ้น (Fade In) หลังจากโหลดด่านเสร็จ
            timer = 0;
            while (timer < 1f)
            {
                timer += Time.deltaTime;
                img.color = new Color(0, 0, 0, 1f - (timer / 1f));
                yield return null;
            }

            // ทำลายทิ้ง
            Destroy(fadeObj);
        }
    }

    private List<string> GetLevelPool(int tier)
    {
        switch (tier)
        {
            case 1: return tier1Levels;
            case 2: return tier2Levels;
            case 3: return tier3Levels;
            case 4: return tier4Levels;
            case 5: return tier5Levels;
            case 6: return tier6Levels;
            case 7: return tier7Level;
            default: return null;
        }
    }
}
