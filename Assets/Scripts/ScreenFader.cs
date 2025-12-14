using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public Image overlay;
    public float fadeDuration = 0.35f;

    Coroutine running;

    void Awake()
    {
        if (!overlay) overlay = GetComponent<Image>();
    }

    public void FadeOut(float duration = -1f)
    {
        if (duration <= 0f) duration = fadeDuration;
        StartFade(1f, duration);
    }

    public void FadeIn(float duration = -1f)
    {
        if (duration <= 0f) duration = fadeDuration;
        StartFade(0f, duration);
    }

    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if (!overlay) yield break;

        float startAlpha = overlay.color.a;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, duration);
            float a = Mathf.Lerp(startAlpha, targetAlpha, t);
            Color c = overlay.color;
            c.a = a;
            overlay.color = c;
            yield return null;
        }

        Color final = overlay.color;
        final.a = targetAlpha;
        overlay.color = final;
    }

    void StartFade(float targetAlpha, float duration)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FadeTo(targetAlpha, duration));
    }
}
