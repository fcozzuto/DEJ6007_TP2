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

    [SerializeField] private float maxAimDistance = 200f;
    [SerializeField]private LayerMask aimLayers = Physics.DefaultRaycastLayers;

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
        float nextBulletTime = Time.time;

        for (int i = 0; i < equipedGun.BulletAmount; i++)
        {
            Vector3 aimPoint = GetAimPoint();
            Vector3 muzzlePosition = gunPoint.transform.position;

            Vector3 launchVelocity = GetLaunchVelocity(muzzlePosition, aimPoint);

            // Retain the configured spread.
            if (equipedGun.SpreadAngle > 0f && equipedGun.BulletAmount > 1)
            {
                float offset = Mathf.Lerp(-equipedGun.SpreadAngle, equipedGun.SpreadAngle, i / (float)(equipedGun.BulletAmount - 1));

                if (equipedGun.GunName == "Gumball")
                {
                    offset = -offset;
                }

                // For curved shots, spread horizontally without changing the upward launch component
                Vector3 spreadAxis = equipedGun.UseGravity ? Vector3.up : cam.transform.up;

                launchVelocity = Quaternion.AngleAxis(offset, spreadAxis) * launchVelocity;
            }

            Rigidbody bullet = Instantiate( bulletPrefab, muzzlePosition, Quaternion.LookRotation(launchVelocity));

            bullet.useGravity = equipedGun.UseGravity;
            bullet.linearVelocity = launchVelocity;

            // Curved shots need time to complete their flight
            float lifetime = equipedGun.UseGravity ? 8f : equipedGun.GunRange / equipedGun.ProjectileSpeed;

            Destroy(bullet.gameObject, lifetime);

            // This marks the target, not the curved flight path
            Debug.DrawLine(muzzlePosition, aimPoint, Color.yellow, 1f);

            // Preserve your current firing timing
            if (i < equipedGun.BulletAmount - 1)
            {
                nextBulletTime += equipedGun.BulletTimer;

                if (equipedGun.BulletTimer > 0f)
                {
                    while (Time.time < nextBulletTime)
                    {
                        yield return null;
                    }
                }
                else
                {
                    yield return null;
                }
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

    private Vector3 GetAimPoint()
    {
        Ray aimRay = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            aimRay,
            out RaycastHit hit,
            maxAimDistance,
            aimLayers,
            QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        return aimRay.GetPoint(maxAimDistance);
    }

    private Vector3 GetLaunchVelocity(Vector3 origin,Vector3 target)
    {
        float speed = equipedGun.ProjectileSpeed;
        Vector3 toTarget = target - origin;

        // Straight weapons keep their current aiming behavior
        if (!equipedGun.UseGravity)
            return toTarget.normalized * speed;

        Vector3 horizontal = new Vector3(toTarget.x, 0f, toTarget.z);

        float distance = horizontal.magnitude;

        // Handle aiming almost directly up or down
        if (distance < 0.01f)
            return toTarget.normalized * speed;

        float gravity = -Physics.gravity.y;
        float speedSquared = speed * speed;

        float discriminant = speedSquared * speedSquared - gravity * (gravity * distance * distance + 2f * toTarget.y * speedSquared);

        // Default to the gun's original angle if the target is outside its range or physically unreachable
        float angle = equipedGun.BulletAngle;

        if (distance <= equipedGun.GunRange && discriminant >= 0f)
        {
            float root = Mathf.Sqrt(discriminant);

            float numerator = speedSquared + (equipedGun.HighArc ? root : -root);

            angle = Mathf.Atan(numerator / (gravity * distance));
        }

        return
            horizontal.normalized * (speed * Mathf.Cos(angle)) + Vector3.up * (speed * Mathf.Sin(angle));
    }
}
