using UnityEngine;

public class MobileFireButton : MonoBehaviour
{
    [SerializeField] private PlayerWeapon weapon;
    public void Configure(PlayerWeapon target) => weapon = target;
    public void Fire() { if (weapon != null) weapon.Fire(); }
}
