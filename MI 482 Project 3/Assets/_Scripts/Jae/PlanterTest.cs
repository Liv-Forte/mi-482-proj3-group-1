using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlanterTest : MonoBehaviour
{
    private SeedData data = null;
    public bool growing = false;

    public float progress = 0;
    public int stage = 0;
    private GameObject crop;

    void OnTriggerEnter(Collider other)
    {
        if (data != null)
            return;
        if (other.gameObject.GetComponentInParent<CropTest>() == null)
            return;

        data = other.gameObject.GetComponentInParent<CropTest>().GetData();
        Destroy(other.transform.parent.gameObject);
        StartGrowth();
    }

    void StartGrowth()
    {
        growing = true;
        crop = Instantiate(data.growthStages[0], transform);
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

        // Previous code: (I didn't want to delete)
        //Instantiate(data.harvestCrop, pos.transform.position, Quaternion.identity);

        // 10 percent chance of being a bad crop (set to 75 for testing)
        GameObject prefab = (data.badHarvestCrop != null && UnityEngine.Random.value < 0.75f)
            ? data.badHarvestCrop
            : data.harvestCrop;

        Instantiate(prefab, pos.transform.position, Quaternion.identity);

        growing = false;
        data = null;
        progress = 0;
        Destroy(crop);
    }
}
