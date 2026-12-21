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

    [Header("Break visual")]
    [SerializeField] private GameObject brokenVisualTemplate;
    [SerializeField, Min(0.1f)] private float brokenVisualLifetime = 3f;

    public event Action Broken;

    public bool CanBeGrabbed => !broken && !isHeld && !isThrown;
    public bool IsObstacle => !broken && !isHeld && !isThrown;
    public float CurrentHP => currentHP;

    private Rigidbody body;
    private BoxCollider hitbox;
    private RigidbodyConstraints originalConstraints;

    private bool isHeld;
    private bool isThrown;
    private bool broken;
    private bool settled;

    private readonly Dictionary<int, float> nextContactTimes = new Dictionary<int, float>();

    private int waterLayer;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        hitbox = GetComponent<BoxCollider>();
        waterLayer = LayerMask.NameToLayer("Water");

        originalConstraints = body.constraints;
        currentHP = maxHP;
    }

    private void Update()
    {
        // Recover props that fall out of the map.
        if (!broken && transform.position.y < lostBelowY)
            BreakObject();
    }

    public bool TryBeginCarry()
    {
        if (!CanBeGrabbed)
            return false;

        isHeld = true;
        settled = false;
        body.constraints = originalConstraints;

        return true;
    }

    public void EndCarry(bool thrown)
    {
        isHeld = false;
        isThrown = thrown;
        settled = false;

        body.constraints = originalConstraints;
    }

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

    private bool IsIgnoredContact(Collider other)
    {
        return other.GetComponentInParent<PlayerMovement>() != null || other.GetComponentInParent<EnemyProjectile>() != null || other.GetComponentInParent<PlayerProjectile>() != null;
    }

    private void HandleContact(Collider other)
    {
        if (broken)
            return;

        // Water breaks the object even while it is being carried.
        if (other.gameObject.layer == waterLayer)
        {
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

    private void OnTriggerEnter(Collider other)
    {
        HandleContact(other);
    }

    private void OnTriggerStay(Collider other)
    {
        HandleContact(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleSolidContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        HandleSolidContact(collision);
    }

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
            if (collision.GetContact(i).normal.y <= 0.5f)
                continue;

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.constraints = RigidbodyConstraints.FreezeAll;

            settled = true;
            break;
        }
    }

    private void BreakObject()
    {
        if (broken)
            return;

        broken = true;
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