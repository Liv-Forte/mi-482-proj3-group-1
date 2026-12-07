using UnityEngine;

public class ZombieHit : MonoBehaviour
{
    private RagdollController ragdollController;

    void Start()
    {
        ragdollController = GetComponentInParent(typeof(RagdollController)) as RagdollController;
        if (ragdollController == null)
        {
            Debug.LogError("No RagdollController found on " + gameObject.name);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Harvester")
        {
            ragdollController.ragdollEnabled = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
