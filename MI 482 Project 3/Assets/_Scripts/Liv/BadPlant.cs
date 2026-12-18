using UnityEngine;

public class BadPlant : MonoBehaviour
{
    public bool isBad = false;
    public int value = 1;
    bool counted; // true if counted

    void Start()
    {
        if (isBad)
        {
            BadPlantCounter.Add();
            counted = true;
        }
    }

    void OnDestroy()
    {
        if (counted)
        {
            BadPlantCounter.Remove();
        } 
    }

}