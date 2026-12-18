using UnityEngine;
using UnityEngine.UIElements;

public class StartButtonComponent : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        Button button = root.Q<Button>("Button");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
