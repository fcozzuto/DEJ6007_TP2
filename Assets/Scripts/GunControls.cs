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
    
    [Serializable]
    private class WeaponSetup
    {
        public string gunName;
        public GameObject model;
        public GameObject muzzle;
        public Rigidbody projectile;
    }

    [SerializeField] private WeaponSetup[] weapons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        EquipWeapon(0);
    }

    // Update is called once per frame
    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (IsBusy || keyboard == null)
            return;

        if (keyboard.digit1Key.wasPressedThisFrame)
            EquipWeapon(0);

        if (keyboard.digit2Key.wasPressedThisFrame)
            EquipWeapon(1);

        if (keyboard.digit3Key.wasPressedThisFrame)
            EquipWeapon(2);

        if (keyboard.digit4Key.wasPressedThisFrame)
            EquipWeapon(3);

        if (keyboard.digit5Key.wasPressedThisFrame)
            EquipWeapon(4);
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

    private void EquipWeapon(int index)
    {
        WeaponSetup selectedWeapon = weapons[index];

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].model.SetActive(i == index);
        }

        equipedGun =
            GunClass.GunDictionary[selectedWeapon.gunName];

        gunPoint = selectedWeapon.muzzle;
        bulletPrefab = selectedWeapon.projectile;
    }
}
