using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonAnimator : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.05f;
    public float pressScale = 0.95f;
    public float speed = 12f;

    Vector3 startScale;
    Vector3 targetScale;

    void Start()
    {
        startScale = transform.localScale;
        targetScale = startScale;
    }

    void Update()
    {
        transform.localScale =
            Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = startScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = startScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = startScale * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = startScale * hoverScale;
    }
}
