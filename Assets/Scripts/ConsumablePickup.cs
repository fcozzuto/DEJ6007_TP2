using UnityEngine;

public class ConsumablePickup : MonoBehaviour
{
    [SerializeField] private ConsumableData item;

    private bool collected;

    // Attempts to give the item to a player entering the pickup.
    private void OnTriggerEnter(Collider other)
    {
        TryCollect(other);
    }

    // Retries collection while the player stays nearby, in case their slot becomes free.
    private void OnTriggerStay(Collider other)
    {
        TryCollect(other);
    }

    // Adds the item only if the player has room, then plays its pickup sound and removes it.
    private void TryCollect(Collider other)
    {
        if (collected || item == null)
            return;

        PlayerConsumables player = other.GetComponentInParent<PlayerConsumables>();

        if (player == null || !player.TryCollect(item))
            return;

        collected = true;

        if (player.TryGetComponent(out CharacterAudio characterAudio))
            characterAudio.PlayConsumablePickup();

        Destroy(gameObject);
    }
}