using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Google AI Overview helped with making the enumerator functional so the whole routine works for the game.

public class NewDayNight : MonoBehaviour
{
    public Light sunLight;
    public Light moonLight;

    public float dayTimer;
    public float nightTimer;

    void Start()
    {
        StartCoroutine(BlinkyLight());
    }

    //Enumberator code from this discussion:https://discussions.unity.com/t/turn-on-and-off-lights-with-timer/834494
    //Minor changes made to be more align with the game itself
    IEnumerator BlinkyLight()
    {
        while (true)
        {
            sunLight.enabled = true;
            moonLight.enabled = false;
            yield return new WaitForSeconds(dayTimer);

            sunLight.enabled = false;
            moonLight.enabled = true;
            yield return new WaitForSeconds(nightTimer);
        }
    }
}
