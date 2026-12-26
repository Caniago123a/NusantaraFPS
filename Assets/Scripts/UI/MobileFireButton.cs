using UnityEngine;

public class MobileFireButton : MonoBehaviour
{
    [SerializeField] private PlayerWeapon weapon;
    public void Fire() { if (weapon != null) weapon.Fire(); }
}
