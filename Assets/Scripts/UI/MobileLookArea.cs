using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to a transparent UI Image covering the right side of the screen.
/// Connect this component to PlayerMobileController using SetLookInput.
/// </summary>
public class MobileLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private PlayerMobileController player;
    [SerializeField] private float sensitivity = 0.18f;
    private Vector2 previousPosition;
    private int activePointerId = int.MinValue;

    public void OnPointerDown(PointerEventData eventData)
    {
        activePointerId = eventData.pointerId;
        previousPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId || player == null) return;
        Vector2 delta = (eventData.position - previousPosition) * sensitivity;
        previousPosition = eventData.position;
        player.SetLookInput(delta);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        activePointerId = int.MinValue;
    }
}
