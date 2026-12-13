using System.Collections.Generic;
using UnityEngine;

public class SeedData
{
    public List<GameObject> growthStages = new List<GameObject>();
    public float growTime;
    public GameObject harvestCrop;
    public GameObject badHarvestCrop;

    public SeedData(List<GameObject> stages, float time, GameObject crop)
    {
        growthStages = stages;
        growTime = time;
        harvestCrop = crop;
    }
}
