using TMPro;
using UnityEngine;
using UnityEngine.Events;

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
    [SerializeField]
    private TextMeshProUGUI initialQuotaText;

    [Header("Quota Events")]
    /*[SerializeField]
    private UnityEvent OnQuotaUpdated;
    [SerializeField]
    private UnityEvent OnQuotaMet;*/
    [SerializeField]
    private UnityEvent OnQuotaFail;

    private float fullDay;
    private float dayCountdown;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        fullDay = fullDayAmount.dayTimer + fullDayAmount.nightTimer;
        dayCountdown = fullDay;
    }

    // Update is called once per frame
    void Update()
    {
        Quota();

        if (quotaCollectedText != null)
        {
            quotaCollectedText.text = collected.ToString("#");
        }

        if (initialQuotaText != null)
        {
            initialQuotaText.text = initialQuota.ToString("#");
        }
    }

    public void Quota()
    {

        int quota = initialQuota;

        if(dayCountdown > 0)
        {
            dayCountdown -= Time.deltaTime * 1;
        }
        else if (dayCountdown <= 0)
        {
            dayCountdown = 0;
            if (collected >= quota)
            {
                quota = Mathf.RoundToInt(quota * quotaIncreaseMultiplier);
                collected = 0;
            }
            else if(collected < quota)
            {
                OnQuotaFail.Invoke();
                Debug.Log("You failed");
            }
        }
    }
}
