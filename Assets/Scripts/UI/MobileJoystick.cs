using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[System.Serializable]
public class Vector2UnityEvent : UnityEvent<Vector2> { }

public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.65f;
    [SerializeField] private Vector2UnityEvent onValueChanged;

    public Vector2 Value { get; private set; }

    public void Configure(RectTransform backgroundRect, RectTransform handleRect)
    {
        background = backgroundRect;
        handle = handleRect;
    }

    public void SetValueChangedListener(UnityAction<Vector2> listener)
    {
        if (onValueChanged == null) onValueChanged = new Vector2UnityEvent();
        onValueChanged.AddListener(listener);
    }

    private void Awake()
    {
        if (background == null) background = transform as RectTransform;
    }

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            return;

        Vector2 halfSize = background.rect.size * 0.5f;
        if (halfSize.x <= 0f || halfSize.y <= 0f) return;
        Value = Vector2.ClampMagnitude(
            new Vector2(localPoint.x / halfSize.x, localPoint.y / halfSize.y), 1f);

        if (handle != null)
            handle.anchoredPosition = new Vector2(Value.x * halfSize.x * handleRange,
                                                  Value.y * halfSize.y * handleRange);
        onValueChanged?.Invoke(Value);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Value = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        onValueChanged?.Invoke(Value);
    }
}
