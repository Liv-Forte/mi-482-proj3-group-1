// https://gamedev.stackexchange.com/questions/208658/unity-vr-using-openxr-how-to-spawn-object-when-you-grab-a-static-object

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class InfiniteSeedSpawn : MonoBehaviour
{
    [SerializeField] GameObject seedPrefab; // -> Seed prefab

    XRGrabInteractable grab;
    Rigidbody rb;
    Vector3 startPos;
    Quaternion startRot;
    bool hasSpawned;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.rotation;

        rb.isKinematic = true;
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabSeed);
        grab.selectExited.AddListener(OnReleased);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabSeed);
        grab.selectExited.RemoveListener(OnReleased);
    }

    // -> Spawns new seed when seed is grabbed
    void OnGrabSeed(SelectEnterEventArgs args)
    {
        if (hasSpawned) return; // -> Prevents spawning multiple
        if (args.interactorObject is XRSocketInteractor) return;
        hasSpawned = true;

        if (!seedPrefab)
        {
            Debug.LogWarning("InfiniteSeedSpawn: Seed Prefab isn't assigned on " + name);
            return;
        }

        // -> Instantiates new seed in place of old one
        GameObject copy = Instantiate(seedPrefab, startPos, startRot);

        var spawner = copy.GetComponent<InfiniteSeedSpawn>();
        if (!spawner) spawner = copy.AddComponent<InfiniteSeedSpawn>();
        spawner.seedPrefab = seedPrefab;
    }

    void OnReleased(SelectExitEventArgs args)
    {
        rb.isKinematic = false;
        rb.useGravity = true;
    }
}