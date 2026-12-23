using UnityEngine;
using UnityEngine.InputSystem;

public class HealthManager : MonoBehaviour
{

    public float max_HP;
    private float current_HP;
    public HealthDisplay HealthDisplay;
    public GunClass GunUsed;
    private string strTEST;
    [SerializeField] private bool receivePlayerBulletDamage = true;

    // Initializes HP to its maximum and updates the assigned health display.
    void Start()
    {
        current_HP = max_HP;

        if (HealthDisplay != null)
            HealthDisplay.SetHealth(current_HP, max_HP);
    }

    // Applies positive damage, updates the display and triggers hurt or death feedback.
    public void InflictDamage(float damage, bool playHitReaction = true)
    {
        if (damage <= 0f || current_HP <= 0f)
            return;

        current_HP = Mathf.Max(0f, current_HP - damage);

        if (HealthDisplay != null)
            HealthDisplay.SetHealth(current_HP, max_HP);

        CharacterAudio characterAudio = GetComponent<CharacterAudio>();

        if (current_HP <= 0f)
        {
            if (characterAudio != null)
                characterAudio.PlayDeath();

            if (HealthDisplay != null)
                HealthDisplay.Die();

            return;
        }

        if (characterAudio != null)
            characterAudio.PlayHurt();

        if (playHitReaction && TryGetComponent(out EnemyCombat enemy))
            enemy.PlayHitAnimation();
    }

    // Handles older named PlayerBullet objects; PlayerProjectile handles its own damage.
    private void OnTriggerEnter(Collider collision)
    {
        if (!receivePlayerBulletDamage)
            return;

        if (collision.GetComponentInParent<PlayerProjectile>() != null)
            return;

        if (collision.gameObject.tag == "PlayerBullet")
        {
            foreach (var key in GunClass.GunDictionary.Keys)
            {
                string[] subs = collision.gameObject.name.Split("Bullet");
                strTEST = subs[0] == "Basic" ? "Banana" : subs[0];

                if (key == strTEST)
                {
                    InflictDamage(GunClass.GunDictionary[key].BulletDamage);
                }
            }
        }
            
    }

    // Exposes current HP for combat, HUDs and win or defeat checks.
    public float CurrentHP => current_HP;

    // Restores HP up to the maximum and reports whether any healing was possible.
    public bool TryHeal(float amount)
    {
        if (amount <= 0f || current_HP <= 0f || current_HP >= max_HP)
            return false;

        current_HP = Mathf.Min(current_HP + amount, max_HP);

        if (HealthDisplay != null)
            HealthDisplay.SetHealth(current_HP, max_HP);

        return true;
    }

    // Refills HP and refreshes the display after respawning.
    public void RestoreFullHealth()
    {
        current_HP = max_HP;

        if (HealthDisplay != null)
            HealthDisplay.SetHealth(current_HP, max_HP);
    }
}
