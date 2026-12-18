using UnityEngine;
using UnityEngine.UIElements;

//UI Intro sign was primarily built with this tutorial: https://www.youtube.com/watch?v=XJRxGHENrjc
public class StartButtonComponent : MonoBehaviour
{
    public GameObject sign;

    private Button button;

    public float lifeTime = 60f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        button = root.Q<Button>("Button");

        if (button != null)
        {
            //Debug.Log("Button found");
            button.clicked += OnStartClick;
        }
        else
        {
            //Debug.Log("Button not found");
            return;
        }

        Destroy(sign, lifeTime);

        //button.clicked += DestroySign;
    }

    // Update is called once per frame
    void Update()
    {
        //From an idea of having the start sign pause everything and unpause the whole scene when clicked.
        /*if (Time.timeScale > 0f)
        {
            //DestroyObject(sign);
            Object.Destroy(sign);
        }*/
    }
    //Below code was from help of Copilot. Was trying to figure out how to see if the button was working only to discover it was because of the Panel Input Config.
    void OnStartClick()
    {
        //Debug.Log("Button Clicked");

        if (sign != null)
        {
            sign.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if(button != null)
        {
            button.clicked -= OnStartClick;
        }
    }


    void DestroySign()
    {
        Object.Destroy(sign);
    }
}
