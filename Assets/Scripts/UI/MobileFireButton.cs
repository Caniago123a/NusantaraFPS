using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Hold-to-fire touch control. Fires immediately on press, then repeats at
/// the weapon's configured fire rate until the pointer is released or cancelled.
/// </summary>
public class MobileFireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private PlayerWeapon weapon;
    private int activePointerId = int.MinValue;
    private bool isPressed;

    public void Configure(PlayerWeapon target) => weapon = target;

    public void Fire()
    {
        if (weapon != null)
            weapon.Fire();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isPressed)
            return;

        isPressed = true;
        activePointerId = eventData.pointerId;
        Fire();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        StopFiring();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
            StopFiring();
    }

    private void Update()
    {
        if (isPressed)
            Fire();
    }

    private void OnDisable()
    {
        StopFiring();
    }

    private void StopFiring()
    {
        isPressed = false;
        activePointerId = int.MinValue;
    }
}
