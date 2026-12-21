using UnityEngine;

public class GrabbableSpawnPoint : MonoBehaviour
{
    [SerializeField] private GrabbableObject objectPrefab;
    [SerializeField, Min(0f)] private float respawnDelay = 20f;
    [SerializeField, Min(0.1f)] private float clearanceRadius = 0.75f;

    private GrabbableObject currentObject;
    private float nextSpawnTime;

    private void Start()
    {
        if (objectPrefab == null)
        {
            Debug.LogError("Assign an Object Prefab.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (currentObject != null || Time.time < nextSpawnTime)
            return;

        if (SpawnIsOccupied())
        {
            nextSpawnTime = Time.time + 1f;
            return;
        }

        currentObject = Instantiate(objectPrefab, transform.position, transform.rotation, transform);

        currentObject.Broken += OnObjectBroken;
    }

    private bool SpawnIsOccupied()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, clearanceRadius, ~0, QueryTriggerInteraction.Ignore);

        foreach (Collider other in nearby)
        {
            if (other.GetComponentInParent<PlayerMovement>() != null || other.GetComponentInParent<EnemyCombat>() != null || other.GetComponentInParent<GrabbableObject>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private void OnObjectBroken()
    {
        if (currentObject != null)
            currentObject.Broken -= OnObjectBroken;

        currentObject = null;
        nextSpawnTime = Time.time + respawnDelay;
    }

    private void OnDestroy()
    {
        if (currentObject != null)
            currentObject.Broken -= OnObjectBroken;
    }
}