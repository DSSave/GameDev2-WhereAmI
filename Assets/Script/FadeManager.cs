using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;

    public Image fadeImage;
    public float fadeDuration = 1.5f;// ระยะเวลาในการ fade
    public float afterFadeOutDelay = 1.0f;// หน่วงหลัง fade out

    [Header("Horror Mode")]
    public bool horrorMode = true;
    [Range(0f, 1f)] public float flickerIntensity = 0.3f;

    Coroutine fadeRoutine;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (fadeImage != null && fadeImage.canvas != null)
        {
            DontDestroyOnLoad(fadeImage.canvas.gameObject);
        }

        if (fadeImage)
        {
            Color c = fadeImage.color;
            fadeImage.color = new Color(c.r, c.g, c.b, 0f);
        }
    }

    public IEnumerator FadeOut()
    {
        if (!fadeImage)
        {
            Debug.LogError("[FadeManager] fadeImage = null");
            yield break;
        }

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(Fade(0f, 1f));
        yield return fadeRoutine;
    }

    public IEnumerator FadeIn()
    {
        if (!fadeImage)
        {
            Debug.LogError("[FadeManager] fadeImage = null");
            yield break;
        }

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(Fade(1f, 0f));
        yield return fadeRoutine;
    }

    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        Color c = fadeImage.color;

        fadeImage.color = new Color(c.r, c.g, c.b, from);

        yield return null; // ให้ UI update 1 frame

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float progress = t / fadeDuration;
            float currentAlpha = Mathf.SmoothStep(from, to, progress);

            if (horrorMode)
            {
                float noise = Random.Range(-flickerIntensity, flickerIntensity);

                float dampener = 1.0f - Mathf.Abs(0.5f - progress) - 2f;
                noise *= dampener;

                currentAlpha += noise;
            }

            fadeImage.color = new Color(c.r, c.g, c.b, Mathf.Clamp01(currentAlpha));
            yield return null;
        }

        fadeImage.color = new Color(c.r, c.g, c.b, to);
    }
}