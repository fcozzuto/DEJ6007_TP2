using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [SerializeField] private string gunName = "Tennis";
    [SerializeField] private bool equipOnCollect;

    private bool collected;

    // Unlocks the pickup's gun for an active player, then plays feedback and removes the pickup.
    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player == null || !player.isActiveAndEnabled)
            return;

        GunControls weaponController = player.GetComponentInChildren<GunControls>();

        if (weaponController == null)
            return;

        if (!weaponController.UnlockWeapon(gunName, equipOnCollect))
            return;

        collected = true;

        if (player.TryGetComponent(out CharacterAudio characterAudio))
            characterAudio.PlayWeaponPickup();

        Destroy(gameObject);
    }
}