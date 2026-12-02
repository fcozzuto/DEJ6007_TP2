using System.Collections.Generic;
using UnityEngine;

public class GunClass
{
 
    public string GunName { get; set; }
    public int BulletAmount { get; set; }
    public int BulletSpeed { get; set; }
    public float BulletTimer {  get; set; }

    public GunClass()
    {
        this.GunName = "";
        this.BulletAmount = 0;
        this.BulletSpeed = 0;
        this.BulletTimer = 0;
    }

    public GunClass(string gunName, int bulletAmount, int bulletSpeed, float bulletTimer)
    {
        this.GunName = gunName;
        this.BulletAmount = bulletAmount;
        this.BulletSpeed=bulletSpeed;
        this.BulletTimer = bulletTimer;
    }

    public static Dictionary<string, GunClass> GunDictionary = new Dictionary<string, GunClass>()
    {
        //                          NAME    Amount  Speed   Timer
        {"Banana", new GunClass(    "Banana",   1,    50,    0) },
        {"Tennis", new GunClass(    "Tennis",   3,    100,    0.2f) },
        {"Gumball", new GunClass(   "Gumball",  10,    75,    0.1f) },
        {"Laser", new GunClass(     "Laser",    1,    500,    0) },
        {"Acid", new GunClass(      "Acid",     3,    50,    0) }
    };
}
