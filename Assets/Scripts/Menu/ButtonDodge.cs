
using UnityEngine;

public class ButtonDodge : MonoBehaviour
{
    [SerializeField] float dodgeRadius = 120f;
    [SerializeField] float dodgeDistance = 25f;
    [SerializeField] float moveSpeed = 8f;

    RectTransform rect;
    RectTransform parentRect;
    Canvas canvas;
    Vector2 startPosition;
    Vector2 currentOffset;
    Vector2 lastDirection = Vector2.up;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        parentRect = rect.parent as RectTransform;
        canvas = GetComponentInParent<Canvas>();
        startPosition = rect.anchoredPosition;
    }

    void Update()
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                Input.mousePosition,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                out Vector2 mousePosition))
            return;

        Vector2 buttonPosition = startPosition + currentOffset;
        Vector2 direction = buttonPosition - mousePosition;
        float distance = direction.magnitude;

        Vector2 targetOffset = Vector2.zero;

        if (distance < dodgeRadius)
        {
            if (distance > 0.01f)
                lastDirection = direction.normalized;

            float strength = 1f - distance / dodgeRadius;
            targetOffset = lastDirection * dodgeDistance * strength;
        }

        currentOffset = Vector2.Lerp(
            currentOffset,
            targetOffset,
            moveSpeed * Time.deltaTime
        );

        rect.anchoredPosition = startPosition + currentOffset;
    }
}
