using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class ShadowRecorder : MonoBehaviour
{
    public float[] timestampMvt;
    public float oldestRecordingTime;
    public Vector3[] playerPositions;
    public GameObject playerCharacter;
    public List<float> timestampShoot = new List<float>();
    public List<quaternion> rotationShoot = new List<quaternion>();
    public List<string> gunEquipped = new List<string>();
    public List<float> timestampItems = new List<float>();
    public List<string> itemUsed = new List<string>();
    public bool lockRecords;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lockRecords = false;
        timestampMvt = new float[1200];
        playerPositions = new Vector3[1200];
        StartCoroutine(FillMvt());

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!lockRecords)
        {
            if (Time.time - oldestRecordingTime > 120) //1200 fixed  records filled at each 0.1s
            {
                timestampMvt[0] = Time.time;
                UpdateMvtTimestamp(timestampMvt);
                playerPositions[0] = playerCharacter.transform.position;
                UpdatePositions(playerPositions);
                oldestRecordingTime = timestampMvt[0];
            }
        }
    }

    public IEnumerator FillMvt()
    {
        int iterator = 0;
        oldestRecordingTime = Time.time;
        while (iterator<1200)
        {
            timestampMvt[iterator] = Time.time;
            playerPositions[iterator] = playerCharacter.transform.position;
            iterator++;
            yield return new WaitForSeconds(0.1f);
        }  
    }
    public void UpdateMvtTimestamp(float[] array)
    {
        var first = array[0];
        Array.Copy(array, 1, array, 0, array.Length - 1);
        array[array.Length - 1] = first;   
    }
    public void UpdatePositions(Vector3[] array)
    {
        var first = array[0];
        Array.Copy(array, 1, array, 0, array.Length - 1);
        array[array.Length - 1] = first;
    }
}
