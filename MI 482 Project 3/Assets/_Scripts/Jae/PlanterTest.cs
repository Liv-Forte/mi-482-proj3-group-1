using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlanterTest : MonoBehaviour
{
    private SeedData data = null;
    public bool growOnStart = false;
    public bool growing = false;

    public float progress = 0;
    public int stage = 0;
    private GameObject crop;
    private bool watered = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Water" && !watered && data != null && !growOnStart)
        {
            watered = true;
            StartGrowth();
        }

        if (data != null)
            return;

        if (other.gameObject.GetComponentInParent<CropTest>() == null)
            return;

        data = other.gameObject.GetComponentInParent<CropTest>().GetData();
        crop = Instantiate(data.growthStages[0], transform);
        Destroy(other.transform.parent.gameObject);
        if (growOnStart)
            StartGrowth();
    }

    void StartGrowth()
    {
        growing = true;
    }

    void Update()
    {
        if (!growing)
            return;

        progress += Time.deltaTime;
        if (progress >= data.growTime)
        {
            growing = false;
        }

        if (Mathf.FloorToInt(progress / (data.growTime / (data.growthStages.Count - 1))) >= stage)
        {
            Destroy(crop);
            crop = Instantiate(data.growthStages[stage], transform);
            stage++;
        }
    }

    public void Harvest(Transform pos)
    {
        if (data == null)
            return;

        Instantiate(data.harvestCrop, pos.transform.position, Quaternion.identity);
        data = null;
        growing = false;
        watered = false;
        progress = 0;
        stage = 0;
        Destroy(crop);
    }
}
