using UnityEngine;

public class GrabbableSpawnPoint : MonoBehaviour
{
    [SerializeField] private GrabbableObject objectPrefab;
    [SerializeField, Min(0f)] private float respawnDelay = 5f;
    [SerializeField, Min(0.1f)] private float clearanceRadius = 1f;

    private GrabbableObject currentObject;
    private float nextSpawnTime;

    // Checks that this spawn point has an object prefab assigned.
    private void Start()
    {
        if (objectPrefab == null)
        {
            Debug.LogError("Assign an Object Prefab.", this);
            enabled = false;
        }
    }

    // Spawns a replacement when the delay has passed and the spawn area is clear.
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

    // Checks for players, monsters or other carriable objects around the spawn position.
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

    // Detaches the broken object and starts the respawn delay.
    private void OnObjectBroken()
    {
        if (currentObject != null)
            currentObject.Broken -= OnObjectBroken;

        currentObject = null;
        nextSpawnTime = Time.time + respawnDelay;
    }

    // Removes the event subscription when the spawn point is destroyed.
    private void OnDestroy()
    {
        if (currentObject != null)
            currentObject.Broken -= OnObjectBroken;
    }
}