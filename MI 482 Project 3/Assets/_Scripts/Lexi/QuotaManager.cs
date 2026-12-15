using TMPro;
using UnityEngine;

public class QuotaManager : MonoBehaviour
{
    public NewDayNight fullDayAmount;
    [Header("Quota Manager")]
    [SerializeField]
    private int initialQuota = 10;
    public int collected = 0;
    [SerializeField]
    private float quotaIncreaseMultiplier = 1.25f;

    [Header("Quota UI")]
    [SerializeField]
    private TextMeshPro quotaCollectedText;

    private float fullDay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        fullDay = fullDayAmount.dayTimer + fullDayAmount.nightTimer;

        if (quotaCollectedText != null)
        {
            quotaCollectedText.text = collected.ToString("#");
        }
    }
}
