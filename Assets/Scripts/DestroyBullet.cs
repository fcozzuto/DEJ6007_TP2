using UnityEngine;

public class DestroyBullet : MonoBehaviour
{
    public float destroyBulletTimer;
    public GameObject bulletEffect;

    // Triggers the older banana impact effect when the colliding object has the expected name.
    public void OnCollisionEnter(Collision collision)
    {
        if (this.gameObject.name == "BananaBullet")
        {
            explodeBanana();
        }
    }

    // Enables the assigned impact effect and removes the projectile after its delay.
    public void explodeBanana()
    {
        //bananaExplosion = this.transform.GetChild(0).gameObject;
        bulletEffect.SetActive(true);
        Destroy(this.gameObject, destroyBulletTimer);
    }
}
