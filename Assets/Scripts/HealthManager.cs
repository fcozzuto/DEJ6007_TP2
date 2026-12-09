using UnityEngine;
using UnityEngine.InputSystem;

public class HealthManager : MonoBehaviour
{

    public float max_HP;
    private float current_HP;
    public PlayerHUD playerHUD;
    public GunClass GunUsed;
    private string strTEST;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current_HP = max_HP;
    }

    public void DamagePlayer(float damage)
    {
        current_HP = current_HP-damage;
        playerHUD.SetHealth(current_HP, max_HP);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "PlayerBullet")
        {
            foreach (var key in GunClass.GunDictionary.Keys)
            {
                string[] subs = collision.gameObject.name.Split("Bullet");
                strTEST = subs[0];
                if (key == subs[0])
                {
                    DamagePlayer(GunClass.GunDictionary[key].BulletDamage);
                }
            }
        }
            
    }
}
