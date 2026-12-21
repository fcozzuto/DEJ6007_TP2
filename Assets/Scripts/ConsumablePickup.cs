using UnityEngine;

public class ConsumablePickup : MonoBehaviour
{
    [SerializeField] private ConsumableData item;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        TryCollect(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryCollect(other);
    }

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