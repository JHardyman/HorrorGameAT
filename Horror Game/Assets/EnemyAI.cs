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
            Vector3 candidatePoint = new Vector3(
                transform.position.x + randomOffset.x,
                transform.position.y,
                transform.position.z + randomOffset.y
            );

            if (NavMesh.SamplePosition(candidatePoint, out NavMeshHit hit, navMeshSampleDistance, NavMesh.AllAreas))
            {
                currentDestination = hit.position;
                hasDestination = true;
                agent.SetDestination(currentDestination);
                return;
            }
        }

        hasDestination = false;
    }
}