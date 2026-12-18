using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Makes a NavMeshAgent follow a target Transform and damage it while in range.
/// Attach to any GameObject that has a NavMeshAgent component.
/// The target needs a Health component (on itself or a parent) to take damage.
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

    [Header("Damage Settings")]
    [Tooltip("Distance at which the target takes damage. Keep this a bit larger than the stopping distance.")]
    public float attackRange = 2.5f;

    [Tooltip("Damage dealt each time the target's damage cooldown allows it.")]
    public float damageAmount = 10f;

    [Tooltip("Ignore height difference when checking attack range.")]
    public bool ignoreHeightForRange = true;

    private NavMeshAgent agent;
    private float repathTimer;

    private Transform cachedTarget;
    private Health targetHealth;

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

        CacheTargetHealth();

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

        TryDamageTarget();
    }

    /// <summary>
    /// Looks up the Health component only when the target changes.
    /// </summary>
    private void CacheTargetHealth()
    {
        if (target == cachedTarget) return;

        cachedTarget = target;
        targetHealth = target.GetComponentInParent<Health>();

        if (targetHealth == null)
            Debug.LogWarning($"{name}: target '{target.name}' has no Health component.");
    }

    private void TryDamageTarget()
    {
        if (targetHealth == null || !targetHealth.CanTakeDamage) return;
        if (!IsTargetInRange()) return;

        // Health handles the 1-second cooldown, so multiple enemies
        // can't stack damage on the player within that window.
        targetHealth.TakeDamage(damageAmount);
    }

    private bool IsTargetInRange()
    {
        Vector3 offset = target.position - transform.position;
        if (ignoreHeightForRange) offset.y = 0f;
        return offset.sqrMagnitude <= attackRange * attackRange;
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

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}