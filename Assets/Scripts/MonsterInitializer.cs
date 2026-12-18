using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class MonsterInitializer : MonoBehaviour
{
    public MonsterClass Monster;
    [Header("Spawn points")]
    [SerializeField] private GameObject portal1;
    [SerializeField] private GameObject portal2;
    private Vector3 spawn1;
    private Vector3 spawn2;
    public GameObject slimePrefab;
    public GameObject starfishPrefab;
    private int cristalTarget;
    public GameObject cristalH1;
    public GameObject cristalH2;
    public GameObject cristalH3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawn1 = portal1.transform.position;
        spawn2 = portal2.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        cristalTarget = Random.Range(1, 4);

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            NavMeshAgent monsterAgent;
            GameObject monster = Instantiate(slimePrefab, spawn1,portal1.transform.rotation);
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
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {

            GameObject monster = Instantiate(starfishPrefab, spawn2, portal1.transform.rotation);
        }
    }
}
