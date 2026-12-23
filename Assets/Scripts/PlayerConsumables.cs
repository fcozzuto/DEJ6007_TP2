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
    [SerializeField] private HammerImpactFeedback hammerFeedbackPrefab;

    public ConsumableData CurrentItem { get; private set; }
    public event Action Changed;

    private PlayerMovement movement;
    private HealthManager health;
    private int blockedGunFrame = -1;

    private ObjectGrabber objectGrabber;

    // Reserves left click for Toilet Prison aiming and prevents a gunshot on the cancellation frame.
    public bool BlocksGunFire => (seatThrower != null && seatThrower.IsAiming) || blockedGunFrame == Time.frameCount;

    // Caches health, movement, weapon and held-item components.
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

        objectGrabber = GetComponent<ObjectGrabber>();
    }

    // Fills the single consumable slot only when the player can accept a valid item.
    public bool TryCollect(ConsumableData item)
    {
        if (!isActiveAndEnabled || item == null || CurrentItem != null)
            return false;

        CurrentItem = item;
        Changed?.Invoke();

        return true;
    }

    // Clears the used item and notifies the consumable HUD.
    private void ConsumeItem()
    {
        CurrentItem = null;
        Changed?.Invoke();
    }

    // Handles F to use or cancel an item, Esc to cancel aiming and left click to throw Toilet Prison.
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
                PlayUseSound(CurrentItem);
                ConsumeItem();
                CancelAim();
            }
        }
    }

    // Applies the held consumable or begins Toilet Prison aiming without consuming a failed use.
    private void UseCurrentItem()
    {
        if (CurrentItem == null)
            return;

        ConsumableData item = CurrentItem;

        switch (item.type)
        {
            case ConsumableType.Hammer:
                if (hammerFeedbackPrefab == null)
                    return;

                UseHammer(item);
                ConsumeItem();
                break;

            case ConsumableType.Healing:
                if (health != null && health.TryHeal(item.healingAmount))
                {
                    PlayUseSound(item);
                    ConsumeItem();
                }
                break;

            case ConsumableType.SpeedBoost:
                if (movement != null)
                {
                    movement.ApplySpeedBoost(item.speedMultiplier, item.speedDuration);

                    PlayUseSound(item);
                    ConsumeItem();
                }
                break;

            case ConsumableType.ToiletSeat:
                if (objectGrabber != null && objectGrabber.BlocksGunFire)
                    return;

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

    // Plays the shockwave and damages each living enemy in the radius once.
    private void UseHammer(ConsumableData item)
    {
        HammerImpactFeedback feedback = Instantiate(hammerFeedbackPrefab, transform.position + Vector3.up * 0.1f, Quaternion.identity);

        feedback.Play(item.hammerRadius);
        PlayUseSound(item);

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
    }

    // Ends Toilet Prison aiming, restores the gun model and blocks gunfire for this frame.
    private void CancelAim()
    {
        blockedGunFrame = Time.frameCount;

        if (seatThrower != null)
            seatThrower.EndAim();

        if (weaponController != null)
            weaponController.SetWeaponModelsVisible(true);
    }

    // Cancels held-item aiming when the consumable controls are disabled.
    private void OnDisable()
    {
        CancelAim();
    }

    // Plays the consumable's assigned use sound through the player's character audio.
    private void PlayUseSound(ConsumableData item)
    {
        if (item != null &&
            TryGetComponent(out CharacterAudio characterAudio))
        {
            characterAudio.PlayAbility(item.useSound, item.useVolume);
        }
    }
}