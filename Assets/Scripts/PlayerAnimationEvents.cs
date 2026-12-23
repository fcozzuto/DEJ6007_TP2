using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    [SerializeField] private GunControls weaponController;

    // Passes the firing clip's animation event to the weapon controller.
    public void FireWeapon()
    {
        weaponController.FireFromAnimation();
    }
}