using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (FadeManager.Instance != null)
        {
            StartCoroutine(FadeManager.Instance.FadeIn());
        }
        else
        {
            Debug.LogError("LevelLoader: FadeManager instance not found!");
        }
    }
    public void LoadlNextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
    }

    public void LoadSpecificLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }
}
