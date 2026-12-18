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
    private const float rotTime = 30f; // Seconds before a plant becomes a bad plant
    private bool fullyGrown;
    private float rotTimer;

    [Range(0f, 1f)] public float badChance = 0.25f; // chance crop will be bad
    private bool isBad; // true if bad              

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

        isBad = UnityEngine.Random.value < badChance; // has a chance to become a bad plant
        if (isBad)
        {
            BadPlantCounter.Add();
        }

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
        if (fullyGrown && !isBad)
        {
            rotTimer += Time.deltaTime;
            if (rotTimer >= rotTime)
                Rot();

        }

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

            GameObject prefab = data.growthStages[stage];
            bool isFinalStage = stage == data.growthStages.Count - 1;
            if (isBad && isFinalStage && data.badFinalStage != null)
            {
                prefab = data.badFinalStage;
            }

            Debug.Log("Spawning stage " + stage + " of " + (data.growthStages.Count - 1) +
            " | isBad=" + isBad + " | isFinal=" + isFinalStage +
            " | badFinalStage=" + (data.badFinalStage == null ? "EMPTY" : data.badFinalStage.name) +
            " | using: " + prefab.name);

            //crop = Instantiate(data.growthStages[stage], transform);
            crop = Instantiate(prefab, transform);

            if (isFinalStage)
            {
                fullyGrown = true;
                rotTimer = 0f;
            }

            stage++;
        }
    }

    public void Harvest(Transform pos)
    {
        if (data == null)
            return;

        // Previous code I didn't want to delete:
        // Instantiate(data.harvestCrop, pos.transform.position, Quaternion.identity);

        // 90% chance that it will be a bad crop instead of a good crop
        GameObject prefab = (isBad && data.badHarvestCrop != null)
            ? data.badHarvestCrop
            : data.harvestCrop;

        Instantiate(prefab, pos.transform.position, Quaternion.identity);

        if (isBad)
        {
            BadPlantCounter.Remove();
        }  
        isBad = false;

        data = null;
        growing = false;
        watered = false;
        progress = 0;
        stage = 0;
        fullyGrown = false;
        rotTimer = 0f;
        Destroy(crop);
    }

    void OnDestroy()
    {
        if (data != null && isBad)
        {
           BadPlantCounter.Remove(); 
        } 
    }

    // Turns a good plant into a bad plant
    void Rot()
    {
        isBad = true;
        BadPlantCounter.Add();

        if (data != null && data.badFinalStage != null)
        {
            Destroy(crop);
            crop = Instantiate(data.badFinalStage, transform);

        }
    }
}
