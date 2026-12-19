using UnityEngine;
using UnityEngine.InputSystem;

public class HealthManager : MonoBehaviour
{

    public float max_HP;
    private float current_HP;
    public HealthDisplay HealthDisplay;
    public GunClass GunUsed;
    private string strTEST;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current_HP = max_HP;
    }

    public void InflictDamage(float damage)
    {
        current_HP = current_HP-damage;
        HealthDisplay.SetHealth(current_HP, max_HP);
        if (current_HP<=0)
        {
            HealthDisplay.Die();
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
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
