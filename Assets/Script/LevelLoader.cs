using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public Animator transition;
    public float transitionTime = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (FadeManager.Instance != null)
        {
            Debug.Log("LevelLoader: เจอ FadeManager แล้ว กำลังสั่ง FadeIn...");
            StartCoroutine(FadeManager.Instance.FadeIn());
        }
        else
        {
            Debug.LogError("LevelLoader: ไม่เจอ FadeManager! (มันอาจจะถูกทำลาย หรือยังไม่เกิด)");
        }
    }
    public void LoadlNextLevel()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 1));
    }

    public IEnumerator LoadLevel(int levelIndex)
    {
        if (transition != null)
        {
            transition.SetTrigger("Start");
            yield return new WaitForSeconds(transitionTime);
        }

        SceneManager.LoadScene(levelIndex);
    }
}
