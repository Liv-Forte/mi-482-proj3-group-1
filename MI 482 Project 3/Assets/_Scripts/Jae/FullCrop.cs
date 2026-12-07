using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FullCrop : MonoBehaviour
{
    public Transform harvestPosition;

    void Start()
    {
        if (transform.parent.GetComponent<PlanterTest>() == null)
            enabled = false;
        if (harvestPosition == null)
            harvestPosition = this.transform;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter");
        if (other.gameObject.tag == "Harvester")
        {
            GetComponentInParent<PlanterTest>().Harvest(harvestPosition);
        }
    }
}
