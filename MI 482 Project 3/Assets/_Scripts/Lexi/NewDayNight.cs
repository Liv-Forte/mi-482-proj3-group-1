using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Google AI Overview helped with making the enumerator functional so the whole routine works for the game.

public class NewDayNight : MonoBehaviour
{
    public Light sunLight;
    public Light moonLight;

    public float dayTimer;
    public float nightTimer;

    public Material dayBox;
    public Material nightBox;

    public Color dayFog;
    public Color nightFog;

    public AK.Wwise.RTPC timeRTPC;
    public float changePerSecond = 10;
    private float currentRTPCval = 0;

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
            RenderSettings.fogColor = dayFog;
            RenderSettings.skybox = dayBox;
            StartCoroutine(SoundOverTime(true));
            yield return new WaitForSeconds(dayTimer);

            sunLight.enabled = false;
            moonLight.enabled = true;
            RenderSettings.fogColor = nightFog;
            RenderSettings.skybox = nightBox;
            StartCoroutine(SoundOverTime(false));
            yield return new WaitForSeconds(nightTimer);
        }
    }

    IEnumerator SoundOverTime(bool setting)
    {
        while (true)
        {
            if (setting)
                currentRTPCval -= changePerSecond * Time.fixedDeltaTime;
            else
                currentRTPCval += Time.fixedDeltaTime * changePerSecond;

            if (currentRTPCval > 100 && !setting)
            {
                currentRTPCval = 100;
                yield break;
            }

            if (currentRTPCval < 0 && setting)
            {
                currentRTPCval = 0;
                yield break;
            }

            Debug.Log(currentRTPCval);
            timeRTPC.SetGlobalValue(currentRTPCval);

            yield return new WaitForFixedUpdate();
        }
    }
}
