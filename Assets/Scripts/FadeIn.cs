using System.Collections;
using UnityEngine;

public class FadeIn : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    IEnumerator StartingScript()
    {
        yield return new WaitForSeconds(1f);
        yield return FadeTo(1f, 0.1f);
    }

    IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if (spriteRenderer == null)
            yield break;

        Color color = spriteRenderer.color;
        float startAlpha = color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / duration));
            spriteRenderer.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        spriteRenderer.color = color;
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            enabled = false;
            return;
        }

        Color color = spriteRenderer.color;
        color.a = 0f;
        spriteRenderer.color = color;
        StartCoroutine(StartingScript());
    }
}
