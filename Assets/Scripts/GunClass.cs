using System.Collections.Generic;
using UnityEngine;

public class GunClass
{
 
    public string GunName { get; set; }
    public int BulletAmount { get; set; }
    public float BulletTimer {  get; set; }

    public float GunRange { get; set; }
    public float BulletAngle { get; set; }
    public string ShootAnimation { get; set; } = "GenericGunShot";
    public float ProjectileSpeed { get; set; } = 30f;
    public float SpreadAngle { get; set; } = 0f;
    public bool UseGravity { get; set; } = false;
    public bool HighArc { get; set; } = false;

    public float BulletDamage { get; set; }

    // Creates an empty set of gun stats with the remaining property defaults.
    public GunClass()
    {
        this.GunName = "";
        this.BulletAmount = 0;
        this.BulletTimer = 0;
        this.GunRange = 0;
        this.BulletAngle = 0;
        this.BulletDamage = 0;
    }

    // Stores the gun's basic firing stats and converts its bullet angle from degrees to radians.
    public GunClass(string gunName, int bulletAmount, float bulletTimer, float gunRange, float bulletAngle, float bulletDamage)
    {
        this.GunName = gunName;
        this.BulletAmount = bulletAmount;
        this.BulletTimer = bulletTimer;
        this.GunRange = gunRange;
        this.BulletAngle = bulletAngle * Mathf.Deg2Rad;
        this.BulletDamage = bulletDamage;
    }

    public static Dictionary<string, GunClass> GunDictionary =
    new Dictionary<string, GunClass>()
{
    {
        "Banana", new GunClass("Banana", 1, 0f, 20, 30, 10)
        {
            UseGravity = true,
            ProjectileSpeed = 15f,
            ShootAnimation = "GenericGunShot"
        }
    },
    {
        "Tennis", new GunClass("Tennis", 3, 0.2f, 20, 5, 4)
        {
            UseGravity = true,
            ShootAnimation = "TennisShot"
        }
    },
    {
        "Gumball", new GunClass("Gumball", 51, 0.005f, 30, 5, 3)
        {
            ProjectileSpeed = 10f,
            //ShootAnimation = "GumballShot"
            ShootAnimation = "RotatingShot",
            SpreadAngle = 180f
        }
    },
    {
        "Laser", new GunClass("Laser", 1, 0f, 100, 1, 5)
        {
            ProjectileSpeed = 170f,
            ShootAnimation = "LaserShot"
        }
    },
    {
        "Acid", new GunClass("Acid", 5, 0f, 8, 40, 6)
        {
            UseGravity = true,
            HighArc = true,
            SpreadAngle = 12f,
            ProjectileSpeed = 10f,
            ShootAnimation = "AcidShot"
        }
    }
};
}
