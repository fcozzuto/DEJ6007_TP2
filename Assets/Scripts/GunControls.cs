using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunControls : MonoBehaviour
{
    public Rigidbody bulletPrefab;
    public GameObject gunPoint;
    //public float bulletSpeed;
    //public float bulletTimer;
    //public int numberOfBullets;
    public GunClass equipedGun;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        equipedGun = GunClass.GunDictionary["Banana"];
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(BulletDelay());
        }
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            equipedGun = GunClass.GunDictionary["Banana"];
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            equipedGun = GunClass.GunDictionary["Tennis"];
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            equipedGun = GunClass.GunDictionary["Gumball"];
        }
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            equipedGun = GunClass.GunDictionary["Laser"];
        }
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            equipedGun = GunClass.GunDictionary["Acid"];
        }
    }

    public IEnumerator BulletDelay()
    {
        for (int i = 0; i < equipedGun.BulletAmount; i++)
        {
            Rigidbody bullet;
            bullet = Instantiate(bulletPrefab, gunPoint.transform.position, transform.rotation) as Rigidbody;
            bullet.linearVelocity = transform.forward * equipedGun.BulletSpeed;
            
            yield return new WaitForSeconds(equipedGun.BulletTimer);
        }
        
    }
}
