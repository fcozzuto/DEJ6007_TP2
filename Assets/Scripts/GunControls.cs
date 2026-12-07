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
    public bool IsBusy { get; private set; }
    public bool IsBurstRunning { get; private set; }

    private bool shotReleased;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        equipedGun = GunClass.GunDictionary["Banana"];
    }

    // Update is called once per frame
    void Update()
    {
        if (IsBusy)
            return;
        /*if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(BulletDelay());
        }*/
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
        IsBurstRunning = true;

        for (int i = 0; i < equipedGun.BulletAmount; i++)
        {
            Rigidbody bullet = Instantiate(bulletPrefab, gunPoint.transform.position, gunPoint.transform.rotation);

            float bulletVelocity = Mathf.Sqrt(equipedGun.GunRange * -Physics.gravity.y / Mathf.Sin(2f * equipedGun.BulletAngle));

            Vector3 localBulletDirection = transform.TransformVector(new Vector3(0f, bulletVelocity * MathF.Sin(equipedGun.BulletAngle), bulletVelocity * MathF.Cos(equipedGun.BulletAngle)));

            bullet.linearVelocity = localBulletDirection;

            // Wait between bullets, but not after the final bullet.
            if (i < equipedGun.BulletAmount - 1 &&
                equipedGun.BulletTimer > 0f)
            {
                yield return new WaitForSeconds(equipedGun.BulletTimer);
            }
        }

        IsBurstRunning = false;
    }

    public void BeginShot()
    {
        IsBusy = true;
        shotReleased = false;
    }

    public void FireFromAnimation()
    {
        if (!IsBusy || shotReleased)
            return;

        shotReleased = true;
        StartCoroutine(BulletDelay());
    }

    public void FinishShot()
    {
        IsBusy = false;
    }
}
