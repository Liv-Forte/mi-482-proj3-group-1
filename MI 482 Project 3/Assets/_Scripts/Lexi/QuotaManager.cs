using TMPro;
using UnityEngine;

public class QuotaManager : MonoBehaviour
{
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
