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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current_HP = max_HP;

        if (HealthDisplay != null)
            HealthDisplay.SetHealth(current_HP, max_HP);
    }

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

    public float CurrentHP => current_HP;

    public bool TryHeal(float amount)
    {
        if (amount <= 0f || current_HP <= 0f || current_HP >= max_HP)
            return false;

        current_HP = Mathf.Min(current_HP + amount, max_HP);

        if (HealthDisplay != null)
            HealthDisplay.SetHealth(current_HP, max_HP);

        return true;
    }

    public void RestoreFullHealth()
    {
        current_HP = max_HP;

        if (HealthDisplay != null)
            HealthDisplay.SetHealth(current_HP, max_HP);
    }
}
