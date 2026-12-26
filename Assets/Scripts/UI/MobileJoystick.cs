using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to a joystick background UI Image. Assign the handle RectTransform.
/// Hook OnValueChanged to PlayerMobileController.SetMoveInput.
/// </summary>
public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.65f;

    public Vector2 Value { get; private set; }
    public System.Action<Vector2> OnValueChanged;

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
        Value = new Vector2(localPoint.x / halfSize.x, localPoint.y / halfSize.y);
        Value = Vector2.ClampMagnitude(Value, 1f);

        if (handle != null)
            handle.anchoredPosition = new Vector2(Value.x * halfSize.x * handleRange,
                                                  Value.y * halfSize.y * handleRange);
        OnValueChanged?.Invoke(Value);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Value = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        OnValueChanged?.Invoke(Value);
    }
}
