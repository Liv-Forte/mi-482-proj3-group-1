using UnityEngine;

/// <summary>
/// Builds a hollow, tapered cup out of BoxColliders so the opening stays open
/// and it still works with a dynamic (non-kinematic) Rigidbody / XR Grab Interactable.
///
/// Usage: add to the cup root, tune the values while watching the yellow gizmo rings,
/// then right-click the component header > "Build Cup Colliders".
/// Remove (or disable) the old convex MeshCollider afterwards.
/// </summary>
public class CupColliderBuilder : MonoBehaviour
{
    [Header("Shape (local space, measured to the middle of the wall)")]
    public float bottomRadius = 0.035f;
    public float topRadius = 0.05f;
    [Tooltip("Local Y of the inside floor of the cup.")]
    public float bottomY = 0f;
    public float height = 0.08f;

    [Header("Thickness")]
    public float wallThickness = 0.006f;
    public float baseThickness = 0.006f;

    [Header("Detail")]
    [Range(6, 32)] public int segments = 12;
    [Tooltip("Extra width so neighboring boxes overlap and leave no gaps.")]
    [Range(1f, 1.5f)] public float overlap = 1.1f;

    const string RootName = "CupColliders";

    [ContextMenu("Build Cup Colliders")]
    public void Build()
    {
        Clear();

        Transform root = new GameObject(RootName).transform;
        root.SetParent(transform, false);

        float slantRun = topRadius - bottomRadius;
        float wallLength = Mathf.Sqrt(height * height + slantRun * slantRun);
        float tiltDeg = Mathf.Atan2(slantRun, height) * Mathf.Rad2Deg;
        float midRadius = (topRadius + bottomRadius) * 0.5f;
        float halfStep = Mathf.PI / segments;

        // Size by the widest point (the rim) so there are no gaps at the top.
        float wallWidth = 2f * topRadius * Mathf.Tan(halfStep) * overlap;
        float baseWidth = 2f * bottomRadius * Mathf.Tan(halfStep) * overlap;

        for (int i = 0; i < segments; i++)
        {
            float yaw = i * 360f / segments;
            Quaternion yawRot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 outward = yawRot * Vector3.forward;

            // --- Wall segment: local Z faces outward, local Y runs up the slanted wall ---
            Transform wall = new GameObject($"Wall_{i:00}").transform;
            wall.SetParent(root, false);
            wall.localPosition = outward * midRadius + Vector3.up * (bottomY + height * 0.5f);
            wall.localRotation = yawRot * Quaternion.Euler(tiltDeg, 0f, 0f);

            BoxCollider wallBox = wall.gameObject.AddComponent<BoxCollider>();
            wallBox.size = new Vector3(wallWidth, wallLength, wallThickness);

            // --- Base wedge: a thin box from the center out to the bottom radius ---
            Transform floor = new GameObject($"Base_{i:00}").transform;
            floor.SetParent(root, false);
            floor.localPosition = outward * (bottomRadius * 0.5f) + Vector3.up * (bottomY - baseThickness * 0.5f);
            floor.localRotation = yawRot;

            BoxCollider floorBox = floor.gameObject.AddComponent<BoxCollider>();
            floorBox.size = new Vector3(baseWidth, baseThickness, bottomRadius + wallThickness * 0.5f);
        }
    }

    [ContextMenu("Clear Cup Colliders")]
    public void Clear()
    {
        Transform existing = transform.Find(RootName);
        if (existing == null) return;

        if (Application.isPlaying) Destroy(existing.gameObject);
        else DestroyImmediate(existing.gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        DrawRing(bottomRadius, bottomY);
        DrawRing(topRadius, bottomY + height);
    }

    void DrawRing(float radius, float y)
    {
        const int steps = 48;
        Vector3 prev = new Vector3(radius, y, 0f);
        for (int i = 1; i <= steps; i++)
        {
            float a = i * Mathf.PI * 2f / steps;
            Vector3 next = new Vector3(Mathf.Cos(a) * radius, y, Mathf.Sin(a) * radius);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}