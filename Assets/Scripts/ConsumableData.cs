using UnityEngine;

public enum ConsumableType
{
    Hammer,
    ToiletSeat,
    Healing,
    SpeedBoost
}

// Inspector-editable settings shared by a consumable pickup and its effect.
[CreateAssetMenu(menuName = "TP2/Consumable")]
public class ConsumableData : ScriptableObject
{
    public ConsumableType type;
    public Sprite icon;
    
    [Header("Audio")]
    public AudioClip useSound;

    [Range(0f, 1f)] public float useVolume = 0.8f;

    [Header("Hammer")]
    [Min(0f)] public float hammerDamage = 25f;
    [Min(0f)] public float hammerRadius = 3f;

    [Header("Toilet Seat")]
    [Min(0.1f)] public float freezeDuration = 5f;

    [Header("Healing")]
    [Min(0f)] public float healingAmount = 25f;

    [Header("Speed")]
    [Min(1f)] public float speedMultiplier = 1.5f;
    [Min(0.1f)] public float speedDuration = 5f;
}