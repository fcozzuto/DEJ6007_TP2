using System.Collections.Generic;
using UnityEngine;

public class MonsterClass
{
 
    public string MonsterName { get; set; }
    public float MonsterDetectionRange { get; set; }
    public float MonsterHP { get; set; }
    public float MonsterSpeed { get; set; }
    public int BulletAmount { get; set; }
    public float BulletTimer {  get; set; }
    public float BulletAngle { get; set; }
    public float BulletDamage { get; set; }
    public string IdleAnimation { get; set; }
    public string MoveAnimation { get; set; }
    public string ShootAnimation { get; set; }
    public string DeathAnimation { get; set; }
    public string HitAnimation { get; set; }
    public float ProjectileSpeed { get; set; } = 30f;
    public float SpreadAngle { get; set; } = 0f;
    public bool UseGravity { get; set; } = false;
    public bool HighArc { get; set; } = false;
    

    // Creates an empty set of monster stats with the remaining property defaults.
    public MonsterClass()
    {
        this.MonsterName = "";
        this.MonsterDetectionRange = 0;
        this.MonsterHP = 0;
        this.MonsterSpeed = 0;
        this.BulletAmount = 0;
        this.BulletTimer = 0;
        this.BulletAngle = 0;
        this.BulletDamage = 0;
    }

    // Stores the monster's health, movement and firing stats, converting its bullet angle to radians.
    public MonsterClass(string monsterName,float monsterDetectionRange,float monsterHP,float monsterSpeed, int bulletAmount, float bulletTimer,  float bulletAngle, float bulletDamage)
    {
        this.MonsterName = monsterName;
        this.MonsterDetectionRange = monsterDetectionRange;
        this.MonsterHP = monsterHP;
        this.MonsterSpeed = monsterSpeed;
        this.BulletAmount = bulletAmount;
        this.BulletTimer = bulletTimer;
        this.BulletAngle = bulletAngle * Mathf.Deg2Rad;
        this.BulletDamage = bulletDamage;
    }

    public static Dictionary<string, MonsterClass> MonsterDictionary = new Dictionary<string, MonsterClass>()
    {
        {
            "Squid", new MonsterClass("Squid", 10, 40, 10, 10, 0.1f, 0, 5)
            {
                UseGravity = false,
                ProjectileSpeed = 8f,
                IdleAnimation = "BlueSlime_IdleBattle",
                MoveAnimation = "BlueSlime_WalkFWD",
                ShootAnimation = "BlueSlime_Attack01",
                HitAnimation = "BlueSlime_GetHit",
                DeathAnimation = "BlueSlime_Die"
            }
        },
        {
            "Starfish", new MonsterClass("Starfish", 10, 60, 5, 12, 0f, 0, 10)
            {
                UseGravity = false,
                ProjectileSpeed = 8f,
                IdleAnimation = "StarFish_IdleBattle",
                MoveAnimation = "StarFish_MoveFWD",
                ShootAnimation = "StarFish_Attack02",
                HitAnimation = "StarFish_GetHit",
                DeathAnimation = "StarFish_Die"
            }
        }
    };
}
