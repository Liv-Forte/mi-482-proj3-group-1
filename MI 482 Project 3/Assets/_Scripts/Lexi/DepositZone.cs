using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

//Used Liv's trash code but reworked it so it doesn't delete the crops, but simply add to the quota counter.

public class DepositZone : MonoBehaviour
{
    //Got the idea from my previous Centipede project so I can change the quota counter from here.
    //public QuotaManager quotaManager { get; set; }

    private int collection;

    private void OnTriggerEnter(Collider plant)
    {
        var rb = plant.GetComponent<Rigidbody>();
        GameObject target = rb != null ? rb.gameObject : plant.gameObject;

        if (!target.CompareTag("healthy"))
        {
            return;
        }

        var grab = target.GetComponent<XRGrabInteractable>();

        if (grab != null && grab.isSelected)
        {
            return;
        }

        collection++;
        QuotaManager.Instance.collected = collection;

        Destroy(target);
    }
}
