using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Toggles a ragdoll on/off from a serialized bool.
///
/// Ragdoll ON  : Animator off, every Rigidbody on this object and its children is dynamic (never kinematic).
/// Ragdoll OFF : Animator on, every Rigidbody is kinematic so the Animator drives the bones.
///
/// Flip "Ragdoll Enabled" in the Inspector during Play Mode,
/// or call SetRagdoll(true/false) / set RagdollEnabled from code.
/// </summary>
[DisallowMultipleComponent]
public class RagdollController : MonoBehaviour
{
    [Header("State")]
    [Tooltip("Toggle this to switch between animated and ragdoll.")]
    public bool ragdollEnabled = false;

    [Header("References")]
    [Tooltip("Auto-filled from this object or its parents if empty.")]
    [SerializeField] private Animator animator;

    [Tooltip("Optional: a non-bone collider (e.g. a capsule on the character root) to turn OFF while ragdolled. " +
             "Leave empty if you don't have one. Never put a bone's collider here.")]
    [SerializeField] private Collider rootCollider;

    [Tooltip("Other components to turn off while ragdolled (AI/movement scripts, etc). " +
             "A CharacterController or NavMeshAgent on this object is disabled automatically.")]
    [SerializeField] private Behaviour[] disableWhileRagdolled;

    [Header("Options")]
    [Tooltip("Keep bone colliders on while animated (useful for hit detection). Off = bone colliders only exist while ragdolled.")]
    [SerializeField] private bool keepBoneCollidersWhenAnimated = false;

    [Tooltip("When ragdoll turns on, give the bones the character's current velocity so it doesn't stop dead mid-motion.")]
    [SerializeField] private bool inheritVelocity = true;

    [Tooltip("While ragdolled, if anything else sets a bone back to kinematic, undo it and log a warning naming the bone.")]
    [SerializeField] private bool guardAgainstKinematic = true;

    private readonly List<Rigidbody> bodies = new List<Rigidbody>();
    private readonly List<Collider> boneColliders = new List<Collider>();

    private CharacterController characterController;
    private NavMeshAgent navMeshAgent;

    private bool appliedState;
    private bool initialized;
    private bool warnedKinematic;

    private Vector3 lastPosition;
    private Vector3 trackedVelocity;

    public bool RagdollEnabled
    {
        get => ragdollEnabled;
        set => SetRagdoll(value);
    }

    private void Awake()
    {
        if (animator == null) animator = GetComponentInParent<Animator>();

        characterController = GetComponent<CharacterController>();
        navMeshAgent = GetComponent<NavMeshAgent>();

        CacheBodies();
        initialized = true;

        lastPosition = transform.position;
        Apply(ragdollEnabled, force: true);
    }

    private void Update()
    {
        // Picks up Inspector toggles (and direct field changes).
        if (ragdollEnabled != appliedState)
            Apply(ragdollEnabled, force: false);
    }

    private void FixedUpdate()
    {
        trackedVelocity = (transform.position - lastPosition) / Time.fixedDeltaTime;
        lastPosition = transform.position;

        if (appliedState && guardAgainstKinematic)
        {
            foreach (Rigidbody rb in bodies)
            {
                if (!rb.isKinematic) continue;

                rb.isKinematic = false;
                rb.WakeUp();

                if (!warnedKinematic)
                {
                    warnedKinematic = true;
                    Debug.LogWarning($"[Ragdoll] '{rb.name}' was set back to kinematic by something else while ragdolled " +
                                     "(another script or an animation clip). Forced it dynamic again.", rb);
                }
            }
        }
    }

    /// <summary>Turn the ragdoll on or off from code.</summary>
    public void SetRagdoll(bool enabled)
    {
        ragdollEnabled = enabled;
        if (initialized) Apply(enabled, force: false);
    }

    [ContextMenu("Enable Ragdoll")]
    private void ContextEnable() => SetRagdoll(true);

    [ContextMenu("Disable Ragdoll")]
    private void ContextDisable() => SetRagdoll(false);

    [ContextMenu("Validate Ragdoll Setup")]
    private void ContextValidate()
    {
        if (!initialized) CacheBodies();
        Validate();
    }

    private void CacheBodies()
    {
        bodies.Clear();
        boneColliders.Clear();

        // Every Rigidbody here and below is part of the ragdoll, including one on this object
        // (e.g. if this script sits on the hips). None of them are special-cased as kinematic.
        bodies.AddRange(GetComponentsInChildren<Rigidbody>(true));

        foreach (Collider col in GetComponentsInChildren<Collider>(true))
        {
            if (col == rootCollider) continue;
            if (col is CharacterController) continue;
            if (col.isTrigger) continue;
            boneColliders.Add(col);
        }
    }

    private void Apply(bool ragdoll, bool force)
    {
        if (!force && ragdoll == appliedState) return;
        appliedState = ragdoll;
        warnedKinematic = false;

        if (ragdoll) Validate();

        // Anything that keeps positioning the character would drag the bones with it.
        if (animator != null) animator.enabled = !ragdoll;
        if (characterController != null) characterController.enabled = !ragdoll;
        if (navMeshAgent != null) navMeshAgent.enabled = !ragdoll;

        if (disableWhileRagdolled != null)
        {
            foreach (Behaviour b in disableWhileRagdolled)
                if (b != null) b.enabled = !ragdoll;
        }

        if (rootCollider != null) rootCollider.enabled = !ragdoll;

        foreach (Collider col in boneColliders)
            col.enabled = ragdoll || keepBoneCollidersWhenAnimated;

        foreach (Rigidbody rb in bodies)
        {
            if (ragdoll)
            {
                // Ragdolling: physics owns every bone. Nothing is kinematic.
                rb.isKinematic = false;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
                SetVelocity(rb, inheritVelocity ? trackedVelocity : Vector3.zero);
                rb.angularVelocity = Vector3.zero;
                StartCoroutine(destroyZombie());
                rb.WakeUp();
            }
            else
            {
                // Animated: kinematic so physics doesn't fight the Animator.
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative; // valid for kinematic bodies
                rb.isKinematic = true;
                rb.interpolation = RigidbodyInterpolation.None;
            }
        }
    }

    /// <summary>Logs anything that would stop the ragdoll from falling.</summary>
    private void Validate()
    {
        if (bodies.Count == 0)
        {
            Debug.LogWarning($"[Ragdoll] {name}: no Rigidbodies found on this object or its children. " +
                             "Put this script on the character root (or the hips) after creating the ragdoll bones.", this);
            return;
        }

        var bodySet = new HashSet<Rigidbody>(bodies);

        foreach (Rigidbody rb in bodies)
        {
            if (!rb.useGravity)
                Debug.LogWarning($"[Ragdoll] '{rb.name}' has Use Gravity OFF.", rb);

            if (rb.constraints != RigidbodyConstraints.None)
                Debug.LogWarning($"[Ragdoll] '{rb.name}' has Constraints set ({rb.constraints}), which will pin it in place.", rb);

            foreach (Joint joint in rb.GetComponents<Joint>())
            {
                if (joint.connectedBody == null)
                {
                    Debug.LogWarning($"[Ragdoll] '{rb.name}' has a {joint.GetType().Name} with NO Connected Body. " +
                                     "That anchors it to the world and holds the ragdoll in the air. " +
                                     "Remove the joint (the hips usually shouldn't have one) or connect it to the parent bone.", joint);
                }
                else if (!bodySet.Contains(joint.connectedBody))
                {
                    Debug.LogWarning($"[Ragdoll] '{rb.name}' has a joint connected to '{joint.connectedBody.name}', " +
                                     "which isn't part of this ragdoll. If that body is kinematic or static, it will pin the ragdoll.", joint);
                }
            }
        }
    }

    private IEnumerator destroyZombie()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }

    private static void SetVelocity(Rigidbody rb, Vector3 v)
    {
        if (rb.isKinematic) return;

        rb.linearVelocity = v;

    }
}