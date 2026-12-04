using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.UI.Image;

public class GunControls : MonoBehaviour
{
    public Rigidbody bulletPrefab;
    public GameObject gunPoint;
    //public float bulletSpeed;
    //public float bulletTimer;
    //public int numberOfBullets;
    public GunClass equipedGun;
    private Camera cam;
    public GameObject bulletTarget;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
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
            Rigidbody bullet; float bulletVelocity;
            bullet = Instantiate(bulletPrefab, gunPoint.transform.position, gunPoint.transform.rotation) as Rigidbody;
            bulletVelocity = Mathf.Sqrt((equipedGun.GunRange * equipedGun.GunRange * -Physics.gravity.y) / (equipedGun.GunRange * MathF.Sin(2 * equipedGun.BulletAngle) - 2 * (cam.transform.position.y - gunPoint.transform.position.y) * MathF.Cos(equipedGun.BulletAngle) * MathF.Cos(equipedGun.BulletAngle)));
            Vector3 localBulletDirection = transform.TransformVector(new Vector3(0, bulletVelocity * MathF.Sin(equipedGun.BulletAngle), bulletVelocity * MathF.Cos(equipedGun.BulletAngle)));
            bullet.linearVelocity = localBulletDirection;
            
            yield return new WaitForSeconds(equipedGun.BulletTimer);
        }
        
    }
}
