using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeEffect : MonoBehaviour
{
    public static FadeEffect Instance { get; private set; }

    [SerializeField] public Image fadePanel;
    [SerializeField] private float fadeDuration = 0.5f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator FadeToBlack()
    {
        float elapsedTime = 0f;
        Color startColor = fadePanel.color;
        Color targetColor = new Color(0f, 0f, 0f, 1f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadePanel.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }
    }

    public IEnumerator FadeFromBlack()
    {
        float elapsedTime = 0f;
        Color startColor = fadePanel.color;
        Color targetColor = new Color(0f, 0f, 0f, 0f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadePanel.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }
    }

    public IEnumerator Clear()
    {
        float elapsedTime = 0f;
        Color startColor = fadePanel.color;
        Color targetColor = new Color(0f, 0f, 0f, 0f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadePanel.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }
    }
} 