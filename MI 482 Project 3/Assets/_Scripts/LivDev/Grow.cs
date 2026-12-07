using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PlantPlot : MonoBehaviour
{
    [SerializeField] XRSocketInteractor socket;
    [SerializeField] GameObject[] stagePrefabs; // -> Prefab list
    [SerializeField] float totalGrowTime = 30f;

    GameObject currentVisual;
    float timer;
    int stage = -1;
    bool growing;

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnPlanted);
        socket.selectExited.AddListener(OnRemoved);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnPlanted);
        socket.selectExited.RemoveListener(OnRemoved);
    }

    void OnPlanted(SelectEnterEventArgs args)
    {
        timer = 0f;
        stage = -1;
        growing = true;
        SetStage(0);
    }

    void OnRemoved(SelectExitEventArgs args)
    {
        growing = false;
        if (currentVisual) Destroy(currentVisual);
    }

    void Update()
    {
        if (!growing) return;
        timer += Time.deltaTime;

        int newStage = Mathf.Min(
            (int)(timer / totalGrowTime * stagePrefabs.Length),
            stagePrefabs.Length - 1);

        if (newStage != stage) SetStage(newStage);
        if (timer >= totalGrowTime) growing = false; // -> When fully grown
    }

    void SetStage(int index)
    {
        stage = index;
        if (currentVisual) Destroy(currentVisual);
        currentVisual = Instantiate(stagePrefabs[index], transform);
    }
    
}