using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShadowManager : MonoBehaviour
{
    public GameObject shadowManager;
    private ShadowRecorder shadowRecord;
    public GameObject shadowPrefab;
    public GameObject shadowSpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shadowRecord = shadowManager.GetComponent<ShadowRecorder>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            shadowRecord.lockRecords = true;
            GameObject shadow = Instantiate(shadowPrefab,shadowSpawn.transform.position , shadowSpawn.transform.rotation);
            StartCoroutine(playbackPositions(shadow));

        }
    }
    public IEnumerator playbackPositions(GameObject shadow)
    {
        int i = 0;
        float initialTime = shadowRecord.timestampMvt[0];
        foreach (var time in shadowRecord.timestampMvt)
        {
            float waitTime = time - initialTime;
            initialTime = time;
            shadow.transform.position = shadowRecord.playerPositions[i];
            i++;
            yield return new WaitForSeconds(waitTime);
        }
        
    }
}
