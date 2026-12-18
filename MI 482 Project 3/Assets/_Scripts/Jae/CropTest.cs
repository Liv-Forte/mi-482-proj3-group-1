using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CropTest : MonoBehaviour
{
    public List<GameObject> growthStages = new List<GameObject>();
    public float growTime;
    public GameObject harvestCrop;
    public GameObject badHarvestCrop;
    public GameObject badFinalStage;
    
    public SeedData GetData()
    {
            return new SeedData(growthStages, growTime, harvestCrop, badHarvestCrop, badFinalStage);
    }
}
