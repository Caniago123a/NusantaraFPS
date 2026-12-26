using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private PlayerMobileController player;
    [SerializeField] private float sensitivity = 0.18f;
    private Vector2 previousPosition;
    private int activePointerId = int.MinValue;

    public void Configure(PlayerMobileController target) => player = target;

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
