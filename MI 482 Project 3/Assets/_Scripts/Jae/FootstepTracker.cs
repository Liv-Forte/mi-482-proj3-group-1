using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;

public class FootstepTracker : MonoBehaviour
{
    [Header("General Settings")]
    #region

    [Tooltip(
        "This script has two modes: one that draws from animation events and one that uses the transform.position"
    )]
    [SerializeField]
    private bool usingAnimationEvents = false;
    public bool usingAnimationEvent { get; private set; } // Set during awake so it doesn't change in runtime

    [Tooltip("The event called when footstep audio is called")]
    [SerializeField]
    private AK.Wwise.Event footstepEvent;

    [Tooltip(
        "The gameobject that audio should be posted to - will default to this object if blank"
    )]
    [SerializeField]
    private GameObject postObject;

    [Tooltip("Which layer(s) should be checked for ground collision?")]
    public LayerMask groundLayer;

    #endregion

    [Header("Ground Checker Settings")]
    #region

    [Tooltip("The transform used to raycast from, typically the bottom center of the entity")]
    public GameObject raycastPoint;

    [Tooltip("How far should the ground material checker raycast extend")]
    [SerializeField, Min(0)]
    private float raycastLength;

    #endregion

    [Header("Material Checker Settings")]
    #region

    [Tooltip("Is there a switch with multiple ground materials for this entity's footsteps?")]
    [SerializeField]
    private bool doMaterialChecks = true;
    public bool doMaterialCheck { get; private set; } // Set during awake so it doesn't change in runtime

    [Tooltip("The Ak Switch that controls footstep materials")]
    public List<switchOptions> materialList;

    #endregion

    [Header("Transform-based Settings")]
    #region

    [Tooltip("The total horizontal distance traveled at which the footstep audio will be played")]
    [SerializeField, Min(0)]
    private float footstepDistance = 1f;

    [Tooltip("The minimum horizontal distance from the last played position the entity must be")]
    [SerializeField]
    private float minMovedDistance = 0;

    [Tooltip(
        "The entity's speed multiplier, to be changed when movement speed is altered (e.g. sprinting)"
    )]
    [SerializeField]
    private float speedMultiplier = 1f;

    // The default speed multiplier initially set in inspector
    private float defaultSpeedMultiplier;

    // The gameObject's position last frame
    private Vector2 lastFramePosition;

    // The position a footstep event was last played
    private Vector2 lastPlayedPosition;

    // The total horizontal distance moved since the last played event
    private float totalMoved;

    #endregion

    [Space(10)]
    public bool drawGizmos = false;

    [System.Serializable]
    public class switchOptions
    {
        [Tooltip("This should match the tag of a ground material")]
        public string materialName;

        [Tooltip("The Ak Switch to be set")]
        public AK.Wwise.Switch materialSwitch;
    }

    protected void Awake()
    {
        doMaterialCheck = doMaterialChecks;
        usingAnimationEvent = usingAnimationEvents;
    }

    protected virtual void Start()
    {
        // Ensure variables are set correctly
        if (raycastPoint == null)
            raycastPoint = gameObject;
        if (raycastLength == 0 && doMaterialCheck)
        {
            raycastLength = 1f;
            Debug.LogWarning("No raycast lengh provided for " + gameObject.name);
        }

        if (footstepDistance == 0)
        {
            footstepDistance = 1f;
            Debug.LogWarning("No footstep distance provided for " + gameObject.name);
        }

        // Set positions to initial values
        lastPlayedPosition = lastFramePosition = new Vector2(
            transform.position.x,
            transform.position.z
        );
        lastFramePosition = lastPlayedPosition;
    }

    protected virtual void Update()
    {
        if (usingAnimationEvent)
            return;

        // Checks if a footstep event should be played based on location
        Vector2 currentPos = new Vector2(transform.position.x, transform.position.z);
        totalMoved += (currentPos - lastFramePosition).magnitude;
        if (
            totalMoved >= (footstepDistance * speedMultiplier)
            && (lastPlayedPosition - currentPos).magnitude >= (minMovedDistance * speedMultiplier)
        )
        {
            PostFootstep();
            totalMoved = 0;
            lastPlayedPosition = currentPos;
        }

        lastFramePosition = currentPos;
    }

    /// <summary>
    /// Posts a footstep event, and sets the ground material switch if applicable
    /// </summary>
    protected virtual void PostFootstep()
    {
        // Checks for and sets the ground material switch only if applicable
        if (doMaterialCheck)
        {
            RaycastHit hit;
            Physics.Raycast(
                raycastPoint.transform.position,
                Vector3.down,
                out hit,
                raycastLength,
                groundLayer
            );
            string tag = hit.collider.gameObject.tag;

            bool found = false;
            Debug.Log(tag);
            if (tag != "Untagged" && materialList.Count > 0)
            {
                for (int i = 0; i < materialList.Count; i++)
                {
                    if (materialList[i].materialName == tag)
                    {
                        materialList[i].materialSwitch.SetValue(postObject);
                        found = true;
                        break;
                    }
                }
            }
            if (!found)
                Debug.LogWarning(
                    "Invalid ground material found on " + hit.collider.gameObject.name
                );
        }

        if (footstepEvent != null)
            footstepEvent.Post(postObject);
        else
            Debug.LogWarning("No footstep events found on " + gameObject.name);
    }

    /// <summary>
    /// Checks whether the player is grounded, and if not resets the footstep tracker
    /// </summary>
    private void CheckGround()
    {
        bool grounded = Physics.Raycast(
            raycastPoint.transform.position,
            Vector3.down,
            raycastLength,
            groundLayer
        );
        if (!grounded)
            ResetFootstepTracker();
    }

    /// <summary>
    /// Calls PostFootstep(), accessible from an animation event
    /// </summary>
    public void PlayFootstepFromEvent()
    {
        PostFootstep();
    }

    /// <summary>
    /// This function is used to change an entity's Speed Multiplier
    /// The speed multiplier is used to properly space out footsteps when movement speed changes (e.g. sprinting)
    /// </summary>
    /// <param name="newSpeed">Any non-positive number resets the speed to default</param>
    public void ChangeSpeedMultiplier(float newSpeed)
    {
        if (newSpeed <= 0)
            newSpeed = defaultSpeedMultiplier;

        totalMoved *= (newSpeed / speedMultiplier);
        speedMultiplier = newSpeed;
    }

    /// <summary>
    /// Sets the position of the last played footstep to the current location
    /// Should be called after a landing event, after emerging from water, etc.
    /// </summary>
    public void ResetFootstepTracker()
    {
        totalMoved = 0;
        lastPlayedPosition = new Vector2(transform.position.x, transform.position.z);
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos)
            return;
        Vector3 startPos =
            (raycastPoint != null) ? raycastPoint.transform.position : transform.position;
        Vector3 endPos = new Vector3(startPos.x, startPos.y - raycastLength, startPos.z);

        bool grounded = Physics.Raycast(startPos, Vector3.down, raycastLength, groundLayer);

        Gizmos.color = grounded ? Color.green : Color.red;

        Gizmos.DrawLine(startPos, endPos);
    }
}
