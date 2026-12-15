using TMPro;
using UnityEngine;

public class QuotaManager : MonoBehaviour
{
    /*
    Create a decreasing timer for the day length, when 0 it kills the player if quota is not met. If it hits 0 with quota met, it restarts the timer with the new quota increment.

    Have a seperate textmesh for the quota total for every new day. (Helps with general UI settings)

    Maybe alter the day/night timer where it adds a little more time for every new "day" the player survives.

    If group agrees, maybe have trashables subtract from the collection total.
     */
    public static QuotaManager Instance { get; private set; }

    public NewDayNight fullDayAmount;

    [Header("Quota Manager")]
    [SerializeField]
    private int initialQuota = 10;
    public int collected = 0;
    [SerializeField]
    private float quotaIncreaseMultiplier = 1.25f;

    [Header("Quota UI")]
    [SerializeField]
    private TextMeshProUGUI quotaCollectedText;

    private float fullDay;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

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
