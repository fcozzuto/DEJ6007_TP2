using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class GrabbableObject : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxHP = 50f;
    [SerializeField, Min(0f)] private float throwDamage = 25f;
    [SerializeField, Min(0.05f)] private float contactInterval = 1f;
    [SerializeField] private float lostBelowY = -20f;
    [SerializeField] private float currentHP;

    [Header("Barrel audio")]
    [SerializeField] private AudioClip grabSound;
    [SerializeField] private AudioClip throwSound;
    [SerializeField] private AudioClip landingSound;
    [SerializeField] private AudioClip breakSound;

    [SerializeField, Range(0f, 1f)] private float grabVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float throwVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float landingVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float breakVolume = 0.8f;

    [Header("Water splash audio")]
    [SerializeField] private AudioClip waterSplashSound;
    [SerializeField, Range(0f, 1f)] private float waterSplashVolume = 0.8f;

    [Header("Break visual")]
    [SerializeField] private GameObject brokenVisualTemplate;
    [SerializeField, Min(0.1f)] private float brokenVisualLifetime = 3f;

    public event Action Broken;

    // Only intact objects that are neither carried nor in flight can be picked up.
    public bool CanBeGrabbed => !broken && !isHeld && !isThrown;
    // An intact object blocks monsters only while it is neither carried nor thrown.
    public bool IsObstacle => !broken && !isHeld && !isThrown;
    // Exposes the object's remaining health without allowing it to be changed directly.
    public float CurrentHP => currentHP;

    private Rigidbody body;
    private BoxCollider hitbox;
    private RigidbodyConstraints originalConstraints;

    private bool isHeld;
    private bool isThrown;
    private bool broken;
    private bool settled;
    private bool landingSoundPending;

    private readonly Dictionary<int, float> nextContactTimes = new Dictionary<int, float>();

    private int waterLayer;

    // Caches the rigidbody and collider, saves its constraints and fills its HP.
    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        hitbox = GetComponent<BoxCollider>();
        waterLayer = LayerMask.NameToLayer("Water");

        originalConstraints = body.constraints;
        currentHP = maxHP;
    }

    // Breaks objects that fall below the map so their spawn point can replace them.
    private void Update()
    {
        // Recover props that fall out of the map.
        if (!broken && transform.position.y < lostBelowY)
            BreakObject();
    }

    // Marks an available object as held, restores its saved constraints and plays the grab sound.
    public bool TryBeginCarry()
    {
        if (!CanBeGrabbed)
            return false;

        isHeld = true;
        settled = false;
        landingSoundPending = false;
        body.constraints = originalConstraints;

        OneShotSfx.Play(grabSound, transform.position, grabVolume, is2D: true);

        return true;
    }

    // Marks the object as dropped or thrown and prepares the matching impact behaviour.
    public void EndCarry(bool thrown)
    {
        isHeld = false;
        isThrown = thrown;
        settled = false;
        landingSoundPending = !thrown;

        body.constraints = originalConstraints;

        if (thrown)
        {
            OneShotSfx.Play(throwSound, transform.position, throwVolume, is2D: true);
        }
    }

    // Lets each living, unfrozen enemy damage the obstacle at its own timed interval.
    public void TakeContactDamage(EnemyCombat enemy)
    {
        if (!IsObstacle || enemy == null || !enemy.isActiveAndEnabled)
            return;

        float damage = enemy.ContactDamage;
        EnemyFreeze freeze = enemy.GetComponent<EnemyFreeze>();

        if (damage <= 0f || (freeze != null && freeze.IsFrozen))
            return;

        int id = enemy.GetInstanceID();

        if (nextContactTimes.TryGetValue(id, out float nextTime) &&
            Time.time < nextTime)
        {
            return;
        }

        // Each enemy has its own timer.
        // Its multiple colliders cannot multiply its damage.
        nextContactTimes[id] = Time.time + contactInterval;

        currentHP = Mathf.Max(0f, currentHP - damage);

        if (currentHP <= 0f)
            BreakObject();
    }

    // Identifies player and projectile contacts that do not break or damage the object.
    private bool IsIgnoredContact(Collider other)
    {
        return other.GetComponentInParent<PlayerMovement>() != null || other.GetComponentInParent<EnemyProjectile>() != null || other.GetComponentInParent<PlayerProjectile>() != null;
    }

    // Handles water, thrown impacts and enemy contact damage according to the object's state.
    private void HandleContact(Collider other)
    {
        if (broken)
            return;

        // Water breaks the object even while it is being carried.
        if (other.gameObject.layer == waterLayer)
        {
            OneShotSfx.Play(waterSplashSound, transform.position, waterSplashVolume);

            BreakObject();
            return;
        }

        if (isHeld || IsIgnoredContact(other))
            return;

        EnemyCombat enemy = other.GetComponentInParent<EnemyCombat>();

        if (isThrown)
        {
            // Other ordinary trigger volumes do not count as impacts.
            if (other.isTrigger && enemy == null)
                return;

            HealthManager targetHealth = enemy != null ? enemy.GetComponent<HealthManager>() : null;

            BreakObject();

            if (targetHealth != null && targetHealth.CurrentHP > 0f)
                targetHealth.InflictDamage(throwDamage);

            return;
        }

        if (enemy != null)
            TakeContactDamage(enemy);
    }

    // Checks newly entered trigger contacts, including water and enemy hurtboxes.
    private void OnTriggerEnter(Collider other)
    {
        HandleContact(other);
    }

    // Keeps checking overlapping hazards and enemies while contact continues.
    private void OnTriggerStay(Collider other)
    {
        HandleContact(other);
    }

    // Handles the first solid impact, including breaking a thrown object.
    private void OnCollisionEnter(Collision collision)
    {
        HandleSolidContact(collision);
    }

    // Keeps checking solid contacts for enemy damage and a dropped object's settling.
    private void OnCollisionStay(Collision collision)
    {
        HandleSolidContact(collision);
    }

    // Processes solid contact and locks a dropped object in place once its motion settles.
    private void HandleSolidContact(Collision collision)
    {
        HandleContact(collision.collider);

        if (broken || isHeld || isThrown || settled || IsIgnoredContact(collision.collider) || collision.collider.GetComponentInParent<EnemyCombat>() != null)
        {
            return;
        }

        // A released prop becomes a firm obstacle after landing.
        
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (body.linearVelocity.magnitude >= 0.01f && body.angularVelocity.magnitude >= 0.01f)
            {
                continue;
            }
            body.constraints = RigidbodyConstraints.FreezeAll;


            settled = true;

            if (landingSoundPending)
            {
                landingSoundPending = false;

                OneShotSfx.Play(landingSound, transform.position, landingVolume);
            }

            break;
        }
    }

    // Plays the break feedback, notifies the spawn point and removes the intact object once.
    private void BreakObject()
    {
        if (broken)
            return;

        broken = true;
        landingSoundPending = false;

        OneShotSfx.Play(breakSound, transform.position, breakVolume);

        currentHP = 0f;
        hitbox.enabled = false;

        if (brokenVisualTemplate != null)
        {
            GameObject pieces = Instantiate(brokenVisualTemplate, transform.position, transform.rotation);

            pieces.transform.localScale = Vector3.Scale(brokenVisualTemplate.transform.localScale, transform.lossyScale);

            pieces.SetActive(true);
            Destroy(pieces, brokenVisualLifetime);
        }

        Broken?.Invoke();
        Destroy(gameObject);
    }
}