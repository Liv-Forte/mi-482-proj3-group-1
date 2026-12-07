using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Makes a NavMeshAgent follow a target Transform.
/// Attach to any GameObject that has a NavMeshAgent component.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class NavMeshFollower : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The object this agent will follow.")]
    public Transform target;

    [Header("Follow Settings")]
    [Tooltip("How close the agent gets before stopping.")]
    public float stoppingDistance = 2f;

    [Tooltip("Seconds between path updates. Lower = more responsive, higher = cheaper.")]
    public float repathInterval = 0.2f;

    [Tooltip("Rotate to face the target while stopped within stopping distance.")]
    public bool faceTargetWhenStopped = true;

    [Tooltip("Turn speed used when facing the target while stopped.")]
    public float faceTurnSpeed = 5f;

    private NavMeshAgent agent;
    private float repathTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = stoppingDistance;
    }

    private void Update()
    {
        if (target == null)
        {
            if (agent.hasPath) agent.ResetPath();
            return;
        }

        // Only recalculate the path every repathInterval seconds
        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            repathTimer = repathInterval;
            agent.stoppingDistance = stoppingDistance;
            agent.SetDestination(target.position);
        }

        // Agent stops rotating on its own once inside stopping distance,
        // so handle facing manually.
        if (faceTargetWhenStopped && !agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            FaceTarget();
        }
    }

    private void FaceTarget()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, lookRotation, faceTurnSpeed * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stoppingDistance);
    }
}