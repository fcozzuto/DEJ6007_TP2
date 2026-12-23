using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunControls : MonoBehaviour
{
    public Rigidbody bulletPrefab;
    public GameObject gunPoint;
    public GunClass equipedGun;
    private Camera cam;
    public GameObject bulletTarget;
    public bool IsBusy { get; private set; }
    public bool IsBurstRunning { get; private set; }

    private bool shotReleased;

    private AudioSource firingAudio;
    private float nextFireSoundTime;

    [Header("Weapon switching audio")]
    [SerializeField] private AudioClip weaponSwitchSound;
    [SerializeField, Range(0f, 1f)] private float weaponSwitchVolume = 0.8f;

    [Serializable]
    private class WeaponSetup
    {
        public string gunName;
        public GameObject model;
        public GameObject muzzle;
        public Rigidbody projectile;

        public AudioClip fireSound;

        [Range(0f, 1f)] public float fireVolume = 0.5f;

        [Min(0.01f)] public float minimumSoundInterval = 0.05f;
    }

    [SerializeField] private WeaponSetup[] weapons;
    // Provides the equipped gun's name for the weapon-bar label.
    public string SelectedWeaponDisplayName => SelectedWeaponIndex >= 0 && SelectedWeaponIndex < weapons.Length ? weapons[SelectedWeaponIndex].gunName + " Gun" : "";

    private bool[] unlockedWeapons;
    private int pendingEquipIndex = -1;

    public event Action InventoryChanged;
    public event Action SelectionChanged;

    public int SelectedWeaponIndex { get; private set; } = -1;
    private bool weaponModelsVisible = true;

    [SerializeField] private float maxAimDistance = 200f;
    [SerializeField]private LayerMask aimLayers = Physics.DefaultRaycastLayers;

    // Caches firing audio and starts the inventory with only Banana unlocked.
    private void Awake()
    {
        firingAudio = GetComponent<AudioSource>();

        if (firingAudio != null)
            firingAudio.ignoreListenerPause = false;

        unlockedWeapons = new bool[weapons.Length];

        // Element 0 is Banana.
        if (unlockedWeapons.Length > 0)
        {
            unlockedWeapons[0] = true;
        }
    }

    // Finds the main camera and equips the starting weapon.
    void Start()
    {
        cam = Camera.main;
        EquipWeapon(0);
    }

    // Reads weapon-wheel and number-key selection while gameplay input is available.
    void Update()
    {
        if (Time.timeScale <= 0f || Cursor.lockState != CursorLockMode.Locked || !weaponModelsVisible)
            return;

        Mouse mouse = Mouse.current;

        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;

            if (scroll < 0f)
                CycleWeapon(1);
            else if (scroll > 0f)
                CycleWeapon(-1);
        }

        Keyboard keyboard = Keyboard.current;

        if (IsBusy || IsBurstRunning || keyboard == null)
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

    // Cycles through unlocked guns, queuing the requested selection if a shot is still running.
    private void CycleWeapon(int direction)
    {
        int count = weapons.Length;

        if (count == 0)
            return;

        // Continue from the queued slot so several scroll steps still count during a burst.
        int start = pendingEquipIndex >= 0 ? pendingEquipIndex : SelectedWeaponIndex;

        for (int step = 1; step <= count; step++)
        {
            int index = (start + direction * step + count) % count;

            if (!IsWeaponUnlocked(index))
                continue;

            // Returning to the equipped gun cancels a queued change.
            if (index == SelectedWeaponIndex)
            {
                pendingEquipIndex = -1;
                return;
            }

            if (IsBusy || IsBurstRunning)
            {
                pendingEquipIndex = index;
            }
            else
            {
                pendingEquipIndex = -1;
                EquipWeapon(index);
            }

            return;
        }
    }

    // Spawns the equipped gun's projectiles with its spread, launch velocity and burst timing.
    public IEnumerator BulletDelay()
    {
        IsBurstRunning = true;
        float nextBulletTime = Time.time;
        nextFireSoundTime = Time.time;

        for (int i = 0; i < equipedGun.BulletAmount; i++)
        {
            Vector3 aimPoint = GetAimPoint();
            Vector3 muzzlePosition = gunPoint.transform.position;

            Vector3 launchVelocity = GetLaunchVelocity(muzzlePosition, aimPoint);

            // Distribute the shots evenly across both sides of the aim direction.
            if (equipedGun.SpreadAngle > 0f && equipedGun.BulletAmount > 1)
            {
                float offset = Mathf.Lerp(-equipedGun.SpreadAngle, equipedGun.SpreadAngle, i / (float)(equipedGun.BulletAmount - 1));

                // Reverse the fan to match the rotating firing animation.
                if (equipedGun.GunName == "Gumball")
                {
                    offset = -offset;
                }

                Vector3 spreadAxis;

                if (equipedGun.GunName == "Acid")
                {
                    // Keep the fan visible relative to the shot direction,
                    // including when the central shot launches upward.
                    spreadAxis = Vector3.Cross(launchVelocity.normalized, cam.transform.right);

                    if (spreadAxis.sqrMagnitude < 0.0001f)
                    {
                        spreadAxis = cam.transform.up;
                    }

                    spreadAxis.Normalize();
                }
                else
                {
                    spreadAxis = equipedGun.UseGravity ? Vector3.up : cam.transform.up;
                }

                launchVelocity = Quaternion.AngleAxis(offset, spreadAxis) * launchVelocity;
            }

            Rigidbody bullet = Instantiate(bulletPrefab, muzzlePosition, Quaternion.LookRotation(launchVelocity));
            PlayFiringSound();

            bullet.useGravity = equipedGun.UseGravity;
            bullet.linearVelocity = launchVelocity;

            // Gravity shots get time to complete their arc; straight shots expire at their range.
            float lifetime = equipedGun.UseGravity ? 8f : equipedGun.GunRange / equipedGun.ProjectileSpeed;

            PlayerProjectile projectile = bullet.GetComponent<PlayerProjectile>();
            if (projectile != null)
                projectile.Initialize(equipedGun.BulletDamage, lifetime);


            Destroy(bullet.gameObject, lifetime);

            // This debug line marks the aim point; gravity can curve the actual flight.
            Debug.DrawLine(muzzlePosition, aimPoint, Color.yellow, 1f);

            // A running deadline prevents frame delays from accumulating between shots.
            if (i < equipedGun.BulletAmount - 1 && equipedGun.BulletTimer > 0f)
            {
                nextBulletTime += equipedGun.BulletTimer;

                while (Time.time < nextBulletTime)
                {
                    yield return null;
                }
            }
        }
        IsBurstRunning = false;
    }

    // Locks weapon selection for a new shot and resets its animation-release flag.
    public void BeginShot()
    {
        IsBusy = true;
        shotReleased = false;
    }

    // Starts the projectile burst once when the firing animation reaches its release event.
    public void FireFromAnimation()
    {
        if (!IsBusy || shotReleased)
            return;

        shotReleased = true;
        StartCoroutine(BulletDelay());
    }

    // Unlocks the weapon after firing and applies any selection queued during the shot.
    public void FinishShot()
    {
        IsBusy = false;

        if (pendingEquipIndex >= 0)
        {
            int index = pendingEquipIndex;
            pendingEquipIndex = -1;

            EquipWeapon(index);
        }
    }

    // Activates the selected unlocked gun and updates its muzzle, projectile, HUD and switch sound.
    private void EquipWeapon(int index)
    {
        if (!weaponModelsVisible || !IsWeaponUnlocked(index) || IsBusy || IsBurstRunning)
            return;

        bool playSwitchSound =
            SelectedWeaponIndex >= 0 &&
            SelectedWeaponIndex != index;

        WeaponSetup selectedWeapon = weapons[index];

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].model.SetActive(i == index);
        }

        equipedGun = GunClass.GunDictionary[selectedWeapon.gunName];

        gunPoint = selectedWeapon.muzzle;
        bulletPrefab = selectedWeapon.projectile;

        SelectedWeaponIndex = index;
        SelectionChanged?.Invoke();

        if (playSwitchSound && firingAudio != null && weaponSwitchSound != null)
        {
            firingAudio.PlayOneShot(weaponSwitchSound, weaponSwitchVolume);
        }
    }

    // Finds the crosshair target within the gun's range, or a point at that range in open space.
    private Vector3 GetAimPoint()
    {
        Ray aimRay = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        float aimDistance = Mathf.Min(equipedGun.GunRange, maxAimDistance);

        if (Physics.Raycast(
            aimRay,
            out RaycastHit hit,
            maxAimDistance,
            aimLayers,
            QueryTriggerInteraction.Ignore))
        {
            if(hit.distance <= aimDistance)
                return hit.point;
        }

        // Distant hits use the gun's range limit, just like aiming into open space.
        return aimRay.GetPoint(aimDistance);
    }

    // Calculates a straight shot or a gravity arc toward the aim point at the gun's fixed speed.
    private Vector3 GetLaunchVelocity(Vector3 origin, Vector3 target)
    {
        float speed = equipedGun.ProjectileSpeed;
        Vector3 toTarget = target - origin;

        // Avoid a zero direction if the target is extremely close.
        Vector3 aimDirection = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : cam.transform.forward;

        Vector3 aimedVelocity = aimDirection * speed;

        if (!equipedGun.UseGravity)
            return aimedVelocity;

        Vector3 horizontal = new Vector3(toTarget.x, 0f, toTarget.z);

        float distance = horizontal.magnitude;
        float gravity = -Physics.gravity.y;

        if (distance < 0.01f || gravity <= 0f)
            return aimedVelocity;

        float speedSquared = speed * speed;

        // A negative discriminant means no gravity arc can reach this point at the chosen speed.
        float discriminant = speedSquared * speedSquared - gravity * (gravity * distance * distance + 2f * toTarget.y * speedSquared);

        // Keep the configured speed and launch toward the aim point
        // when a ballistic solution is unavailable.
        if (discriminant < 0f)
            return aimedVelocity;

        float root = Mathf.Sqrt(discriminant);

        // The two solutions give a high lob and a lower, more direct arc.
        float numerator = equipedGun.HighArc ? speedSquared + root : speedSquared - root;

        float angle = Mathf.Atan2(numerator, gravity * distance);

        return
            horizontal.normalized * (speed * Mathf.Cos(angle)) + Vector3.up * (speed * Mathf.Sin(angle));
    }

    // Checks whether a valid weapon slot is available to the player.
    public bool IsWeaponUnlocked(int index)
    {
        return unlockedWeapons != null && index >= 0 && index < unlockedWeapons.Length && unlockedWeapons[index];
    }

    // Unlocks a named gun and optionally equips it now or after the current shot finishes.
    public bool UnlockWeapon(string gunName, bool equipWhenReady = false)
    {
        int index = Array.FindIndex(weapons, weapon => weapon.gunName == gunName);

        if (index < 0)
        {
            Debug.LogWarning("No weapon configured with the name: " + gunName, this);

            return false;
        }

        if (!unlockedWeapons[index])
        {
            unlockedWeapons[index] = true;
            InventoryChanged?.Invoke();
        }

        if (equipWhenReady)
        {
            if (IsBusy || IsBurstRunning)
            {
                pendingEquipIndex = index;
            }
            else
            {
                EquipWeapon(index);
            }
        }
        return true;
    }

    // Hides the gun models for held items or restores only the equipped model.
    public void SetWeaponModelsVisible(bool visible)
    {
        weaponModelsVisible = visible;

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].model.SetActive(visible && i == SelectedWeaponIndex);
        }
    }

    // Plays the selected gun's shot sound, limiting how quickly its audio can repeat.
    private void PlayFiringSound()
    {
        if (firingAudio == null || SelectedWeaponIndex < 0 || SelectedWeaponIndex >= weapons.Length)
        {
            return;
        }

        WeaponSetup settings = weapons[SelectedWeaponIndex];

        if (settings.fireSound == null || Time.time < nextFireSoundTime)
        {
            return;
        }

        firingAudio.PlayOneShot(settings.fireSound, settings.fireVolume);

        nextFireSoundTime = Time.time + Mathf.Max(0.01f, settings.minimumSoundInterval);
    }

    // Stops the burst and firing audio and clears pending shot and selection state.
    public void CancelCurrentShot()
    {
        StopAllCoroutines();

        IsBusy = false;
        IsBurstRunning = false;
        shotReleased = false;
        pendingEquipIndex = -1;

        if (firingAudio != null)
            firingAudio.Stop();
    }
}
