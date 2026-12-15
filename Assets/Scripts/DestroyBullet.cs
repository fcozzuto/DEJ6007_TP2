using UnityEngine;
using static UnityEditor.VersionControl.Asset;

public class DestroyBullet : MonoBehaviour
{
    public float destroyBulletTimer;
    public GameObject bulletEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void OnCollisionEnter(Collision collision)
    {
        if (this.gameObject.name == "BananaBullet")
        {
            explodeBanana();
        }
    }

    public void explodeBanana()
    {
        //bananaExplosion = this.transform.GetChild(0).gameObject;
        bulletEffect.SetActive(true);
        Destroy(this.gameObject, destroyBulletTimer);
    }
}
