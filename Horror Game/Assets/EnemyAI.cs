
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolRadius = 12f;
    public float arrivalThreshold = 0.75f;
    public float navMeshSampleDistance = 2f;
    public int maxSampleAttempts = 10;

    [Header ("Patrol Bounds")]
    [SerializeField] private float minX = -11f;
    [SerializeField] private float maxX = 20.5f;
    [SerializeField] private float minZ = -1f;
    [SerializeField] private float maxZ = -30.5f;
    [SerializeField] private float gizmoHeight = 5f;

    private NavMeshAgent agent;
    private Vector3 currentDestination;
    private bool hasDestination;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        PickNewDestination();
    }

    private void Update()
    {
        if (!hasDestination)
        {
            PickNewDestination();
            return;
        }

        if (agent.pathPending)
            return;


        Vector2 currentXZ = new Vector2(transform.position.x, transform.position.z);
        Vector2 targetXZ = new Vector2(currentDestination.x, currentDestination.z);

        bool reachedByDistance = Vector2.Distance(currentXZ, targetXZ) <= arrivalThreshold;
        bool reachedByAgent = !agent.hasPath || agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, arrivalThreshold);

        if (reachedByDistance && reachedByAgent)
        {
            hasDestination = false;
            PickNewDestination();
        }
    }

    private void PickNewDestination()
    {
        for (int i = 0; i < maxSampleAttempts; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * patrolRadius;
            float clampedX = Mathf.Clamp(transform.position.x + randomOffset.x, minX, maxX);
            float clampedZ = Mathf.Clamp(transform.position.y + randomOffset.y, minZ, maxZ);

            Vector3 candidatePoint = new Vector3(clampedX, transform.position.y, clampedZ);

            if (NavMesh.SamplePosition(candidatePoint, out NavMeshHit hit, navMeshSampleDistance, NavMesh.AllAreas))
            {
                if (hit.position.x < minX || hit.position.x > maxX || hit.position.z < minZ || hit.position.z > maxZ)
                {
                    continue;
                }
                currentDestination = hit.position;
                hasDestination = true;
                agent.SetDestination(currentDestination);
                return;
            }
        }

        hasDestination = false;
    }

    private void OnDrawGizmosSelected()
    {
        float centerX = (minX + maxX) / 2f;
        float centerZ = (minZ + maxZ) / 2f;
        Vector3 center = new Vector3(centerX, transform.position.y, centerZ);

        float widthX = maxX - minX;
        float widthZ = maxZ - minZ;
        Vector3 size = new Vector3(widthX, gizmoHeight, widthZ);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, size);
    }
}