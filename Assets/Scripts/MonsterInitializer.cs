using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class MonsterInitializer : MonoBehaviour
{
    public MonsterClass Monster;
    [Header("Spawn points")]
    [SerializeField] private GameObject portal1;
    [SerializeField] private GameObject portal2;
    [SerializeField] private GameObject portal3;
    [SerializeField] private GameObject portal4;
    [SerializeField] private GameObject portal5;
    [SerializeField] private GameObject portal6;
    private Vector3 spawn1;
    private Vector3 spawn2;
    public GameObject slimePrefab;
    public GameObject starfishPrefab;
    private int cristalTarget;
    public GameObject cristalH1;
    public GameObject cristalH2;
    public GameObject cristalH3;

    private List<GameObject> spawnPoints = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        spawnPoints.Add(portal1);
        spawnPoints.Add(portal2);
        spawnPoints.Add(portal3);
        spawnPoints.Add(portal4);
        spawnPoints.Add(portal5);
        spawnPoints.Add(portal6);


    }

    // Update is called once per frame
    void Update()
    {
        

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            for (int i = 0; i < 5; i++)
            {

                cristalTarget = Random.Range(1, 4);
                int randomSpawn = Random.Range(0, 6);


                GameObject monster = Instantiate(slimePrefab, spawnPoints[randomSpawn].transform.position, spawnPoints[randomSpawn].transform.rotation);

                NavMeshAgent monsterAgent;
                monsterAgent = monster.GetComponent<NavMeshAgent>();
                if (cristalTarget == 1)
                {
                    monsterAgent.SetDestination(cristalH1.transform.position);
                }
                if (cristalTarget == 2)
                {
                    monsterAgent.SetDestination(cristalH2.transform.position);
                }
                if (cristalTarget == 3)
                {
                    monsterAgent.SetDestination(cristalH3.transform.position);
                }
            }

        }
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {

            GameObject monster = Instantiate(starfishPrefab, spawn2, portal1.transform.rotation);
        }
    }
}
