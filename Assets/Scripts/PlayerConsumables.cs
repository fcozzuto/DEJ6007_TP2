using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerConsumables : MonoBehaviour
{
    [SerializeField] private GunControls weaponController;
    [SerializeField] private ToiletSeatThrower seatThrower;
    [SerializeField] private GameObject hammerEffectPrefab;
    [SerializeField] private float hammerImpactDelay = 0.2f;

    public ConsumableData CurrentItem { get; private set; }
    public event Action Changed;

    private PlayerMovement movement;
    private HealthManager health;
    private int blockedGunFrame = -1;

    public bool BlocksGunFire => (seatThrower != null && seatThrower.IsAiming) || blockedGunFrame == Time.frameCount;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<HealthManager>();

        if (weaponController == null)
        {
            weaponController =
                GetComponentInChildren<GunControls>(true);
        }

        if (seatThrower == null)
            seatThrower = GetComponent<ToiletSeatThrower>();
    }

    public bool TryCollect(ConsumableData item)
    {
        if (!isActiveAndEnabled || item == null || CurrentItem != null)
            return false;

        CurrentItem = item;
        Changed?.Invoke();

        return true;
    }

    private void ConsumeItem()
    {
        CurrentItem = null;
        Changed?.Invoke();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            CancelAim();
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (keyboard.fKey.wasPressedThisFrame)
        {
            if (seatThrower != null && seatThrower.IsAiming)
                CancelAim();
            else
                UseCurrentItem();

            return;
        }

        Mouse mouse = Mouse.current;

        if (seatThrower != null && seatThrower.IsAiming && CurrentItem != null && mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            if (seatThrower.Throw(CurrentItem.freezeDuration))
            {
                ConsumeItem();
                CancelAim();
            }
        }
    }

    private void UseCurrentItem()
    {
        if (CurrentItem == null)
            return;

        ConsumableData item = CurrentItem;

        switch (item.type)
        {
            case ConsumableType.Hammer:
                if (hammerEffectPrefab == null)
                    return;

                StartCoroutine(HammerSlam(item));
                ConsumeItem();
                break;

            case ConsumableType.Healing:
                if (health != null && health.TryHeal(item.healingAmount))
                    ConsumeItem();
                break;

            case ConsumableType.SpeedBoost:
                if (movement != null)
                {
                    movement.ApplySpeedBoost(item.speedMultiplier, item.speedDuration);

                    ConsumeItem();
                }
                break;

            case ConsumableType.ToiletSeat:
                if (seatThrower == null || weaponController == null)
                    return;

                if (weaponController.IsBusy || weaponController.IsBurstRunning)
                {
                    return;
                }

                if (seatThrower.BeginAim())
                {
                    weaponController.SetWeaponModelsVisible(false);
                    blockedGunFrame = Time.frameCount;
                }
                break;
        }
    }

    private IEnumerator HammerSlam(ConsumableData item)
    {
        GameObject effect = Instantiate(hammerEffectPrefab, transform);

        effect.transform.localPosition = Vector3.zero;

        yield return new WaitForSeconds(hammerImpactDelay);

        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up, item.hammerRadius, ~0, QueryTriggerInteraction.Ignore);

        HashSet<EnemyFreeze> damaged = new HashSet<EnemyFreeze>();

        foreach (Collider hit in hits)
        {
            EnemyFreeze enemy = hit.GetComponentInParent<EnemyFreeze>();

            if (enemy == null || !damaged.Add(enemy))
                continue;

            if (enemy.Health != null && enemy.Health.CurrentHP > 0f)
                enemy.Health.InflictDamage(item.hammerDamage);
        }

        Destroy(effect, 0.25f);
    }

    private void CancelAim()
    {
        blockedGunFrame = Time.frameCount;

        if (seatThrower != null)
            seatThrower.EndAim();

        if (weaponController != null)
            weaponController.SetWeaponModelsVisible(true);
    }

    private void OnDisable()
    {
        CancelAim();
    }
}