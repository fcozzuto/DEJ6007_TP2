using UnityEngine;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawn1 = portal1.transform.position;
        spawn2 = portal2.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            
            GameObject monster = Instantiate(slimePrefab, spawn1,portal1.transform.rotation);
        }
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {

            GameObject monster = Instantiate(starfishPrefab, spawn2, portal1.transform.rotation);
        }
    }
}
