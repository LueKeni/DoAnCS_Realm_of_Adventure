using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;
    public Image fadeImage;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ lại giữa các scene
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Bắt đầu scene với hiệu ứng Fade In
        SetAlpha(1f); // Màu đen hoàn toàn
        StartCoroutine(FadeInRoutine());
    }

    public void FadeOut(System.Action onComplete)
    {
        StartCoroutine(FadeOutRoutine(onComplete));
    }

    IEnumerator FadeOutRoutine(System.Action onComplete)
    {
        float duration = 1f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / duration);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(1f); // Màu đen hoàn toàn
        onComplete?.Invoke();
    }

    IEnumerator FadeInRoutine()
    {
        float duration = 1f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(1f - (t / duration));
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0f); // Trong suốt hoàn toàn
    }

    private void SetAlpha(float a)
    {
        if (fadeImage != null)
        {
            var color = fadeImage.color;
            color.a = a;
            fadeImage.color = color;
        }
    }
}
