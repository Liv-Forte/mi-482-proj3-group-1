//References:
//https://discussions.unity.com/t/how-to-make-object-disappear-when-placed-in-another-object/120417/2

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class DeletePlant : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        var rb = other.attachedRigidbody;
        GameObject target = rb != null ? rb.gameObject : other.gameObject;

        // -> Only deletes trashable objects
        if (!target.CompareTag("trashable"))
        {
            return;
        }

        // -> Makes it so that it doesn't get deleted in player's hand
        var grab = target.GetComponent<XRGrabInteractable>();
        
        if (grab != null && grab.isSelected)
        {
            return;
        }

        Destroy(target);
    }

}
