using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

//Used Liv's trash code but reworked it so it doesn't delete the crops, but simply add to the quota counter.

public class DepositZone : MonoBehaviour
{
    //Got the idea from my previous Centipede project so I can change the quota counter from here.
    //public QuotaManager quotaManager { get; set; }

    //private int collection;

    private void OnTriggerEnter(Collider plant)
    {
        XRGrabInteractable grab = plant.GetComponent<XRGrabInteractable>();
        if (grab == null)
            return;

        var rb = plant.GetComponent<Rigidbody>();
        GameObject target = rb != null ? rb.gameObject : plant.gameObject;

        /*if (!target.CompareTag("healthy"))
        {
            return;
        }*/

        if (target.CompareTag("trashable"))
        {
            return;
        }

        if (grab != null && grab.isSelected)
        {
            return;
        }

        if (target.CompareTag("Pumpkin"))
        {
            //collection -= 1;
            QuotaManager.Instance.collected += 3;

            Destroy(target);
        }
        else if (target.CompareTag("Corn"))
        {
            //collection += 2;
            QuotaManager.Instance.collected += 2;

            Destroy(target);
        }
        else if (target.CompareTag("Garlic"))
        {
            //collection += 3;
            QuotaManager.Instance.collected++;

            Destroy(target);
        }

        //My dummy couldn't realize why the collection wasn't resetting with the quota. CoPilot said just this. I don't know why I thought collections was part of the collected instance.
        //collection++;
        //QuotaManager.Instance.collected++;

        Destroy(target);
    }
}
