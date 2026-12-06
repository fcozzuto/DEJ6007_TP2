using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    [SerializeField] private GunControls weaponController;

    public void FireWeapon()
    {
        weaponController.FireFromAnimation();
    }
}