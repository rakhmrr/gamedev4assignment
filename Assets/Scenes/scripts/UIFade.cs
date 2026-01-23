using UnityEngine;
using System.Collections;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class UIFade : MonoBehaviour
{
    public CanvasGroup cg;
    public float duration = 0.3f;

    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(Fade(0, 1));
    }

    IEnumerator Fade(float a, float b)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(a, b, t / duration);
            yield return null;
        }
        cg.alpha = b;
    }
    public IEnumerator Slide(Vector2 from, Vector2 to)
    {
        float t = 0;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            transform.localPosition = Vector2.Lerp(from, to, t / 0.3f);
            yield return null;
        }
    }
}