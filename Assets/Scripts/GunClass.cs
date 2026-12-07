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

    public GunClass()
    {
        this.GunName = "";
        this.BulletAmount = 0;
        this.BulletTimer = 0;
        this.GunRange = 0;
        this.BulletAngle = 0;
    }

    public GunClass(string gunName, int bulletAmount, float bulletTimer, float gunRange, float bulletAngle)
    {
        this.GunName = gunName;
        this.BulletAmount = bulletAmount;
        this.BulletTimer = bulletTimer;
        this.GunRange = gunRange;
        this.BulletAngle = bulletAngle * Mathf.Deg2Rad;
    }

    public static Dictionary<string, GunClass> GunDictionary = new Dictionary<string, GunClass>()
    {
        //                          NAME    Amount    Timer    Range   Angle
        {"Banana", new GunClass(    "Banana",   1,      0,      20,     30) },
        {"Tennis", new GunClass(    "Tennis",   3,      0.2f,   20,     5) },
        {"Gumball", new GunClass(   "Gumball",  10,     0.1f,   30,     5) },
        {"Laser", new GunClass(     "Laser",    1,      0,      100,    1) },
        {"Acid", new GunClass(      "Acid",     5,      0,      8,      40) }
    };
}
