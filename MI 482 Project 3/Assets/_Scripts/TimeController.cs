using System;
using UnityEngine;
using TMPro;

//Video used for this code https://www.youtube.com/watch?v=L4t2c1_Szdk

public class TimeController : MonoBehaviour
{
    [Header("Time Speed and Start")]
    [SerializeField]
    private float timeMult;

    [SerializeField]
    private float startHour;

    [Header("Hierarchy Items")]
    //[SerializeField]
    //private TextMeshProUGUI timeText;

    [SerializeField]
    private Light sunLight;

    [SerializeField]
    private Light moonLight;

    public Material skybox;

    [Header("Sunrise/Sunset")]
    [SerializeField]
    private float sunriseHour;

    [SerializeField]
    private float sunsetHour;

    [Header("Day Colors")]
    [SerializeField]
    private Color dayAmbientLight;

    [SerializeField] 
    private Color dayHorizon;

    [SerializeField] 
    private Color dayZenith;

    [Header ("Night Colors")]
    [SerializeField]
    private Color nightAmbientLight;

    [SerializeField]
    private Color nightZenith;

    [SerializeField] 
    private Color nightHorizon;

    [Header("Light Manipulators")]
    [SerializeField]
    private AnimationCurve lightChangeCurve;

    [SerializeField]
    private float maxSunLightIntensity;

    [SerializeField]
    private float maxMoonLightIntensity;

    private DateTime currentTime;

    private TimeSpan sunriseTime;
    private TimeSpan sunsetTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTime = DateTime.Now.Date + TimeSpan.FromHours(startHour);

        sunriseTime = TimeSpan.FromHours(sunriseHour);
        sunsetTime = TimeSpan.FromHours(sunsetHour);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTimeOfDay();
        RotateSun();
        UpdateLightSettings();


    }

    private void UpdateTimeOfDay()
    {
        currentTime = currentTime.AddSeconds(Time.deltaTime * timeMult);

        /*if (timeText != null)
        {
            timeText.text = currentTime.ToString("HH:mm");
        }*/
    }

    private void RotateSun()
    {
        float sunLightRotation;

        if(currentTime.TimeOfDay > sunriseTime && currentTime.TimeOfDay < sunsetTime)
        {
            TimeSpan sunriseToSunsetDuration = CalculateTimeDifference(sunriseTime, sunsetTime);
            TimeSpan timeSinceSunrise = CalculateTimeDifference(sunriseTime, currentTime.TimeOfDay);

            double percent = timeSinceSunrise.TotalMinutes / sunriseToSunsetDuration.TotalMinutes;

            sunLightRotation = Mathf.Lerp(0, 180, (float)percent);
        }
        else
        {
            TimeSpan sunsetToSunriseDuration = CalculateTimeDifference(sunsetTime, sunriseTime);
            TimeSpan timeSinceSunset = CalculateTimeDifference(sunsetTime, currentTime.TimeOfDay);

            double percent = timeSinceSunset.TotalMinutes / sunsetToSunriseDuration.TotalMinutes;

            sunLightRotation = Mathf.Lerp(180, 360, (float)percent);
        }

        sunLight.transform.rotation = Quaternion.AngleAxis(sunLightRotation, Vector3.right);
    }

    private void UpdateLightSettings()
    {
        float dotProduct = Vector3.Dot(sunLight.transform.forward, Vector3.down); //like (-1,1) or (1,-1)
        sunLight.intensity = Mathf.Lerp(0, maxSunLightIntensity, lightChangeCurve.Evaluate(dotProduct));
        moonLight.intensity = Mathf.Lerp(maxMoonLightIntensity, 0, lightChangeCurve.Evaluate(dotProduct));
        RenderSettings.ambientLight = Color.Lerp(nightAmbientLight, dayAmbientLight, lightChangeCurve.Evaluate(dotProduct));
        
        /*if (skybox != null)
        {
            //Personal note to remember: for Mathf.Lerp(x, y, z), z is expected to be either 0 or 1

            skybox.SetColor("_ZenithColor", Color.Lerp(nightZenith, dayZenith, lightChangeCurve.Evaluate(dotProduct)));
            skybox.SetColor("_HorizonColor", Color.Lerp(nightHorizon, dayHorizon,  lightChangeCurve.Evaluate(dotProduct)));
            //skybox.SetFloat("_AtmosphereThickness", Mathf.Lerp(0.5f, 1f, t));
            skybox.SetFloat("_EnableStars", Mathf.Lerp(1f, 0f, lightChangeCurve.Evaluate(dotProduct)));
        }*/
    }

    private TimeSpan CalculateTimeDifference(TimeSpan fromTime, TimeSpan toTime)
    {
        TimeSpan difference = toTime - fromTime;

        if (difference.TotalSeconds < 0)
        {
            difference = +TimeSpan.FromHours(24);
        }

        return difference;
    }
}
