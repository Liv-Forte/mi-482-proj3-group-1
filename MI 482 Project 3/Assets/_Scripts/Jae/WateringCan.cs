using UnityEngine;

public class WateringCan : MonoBehaviour
{
    public Vector2 pourRotation = new Vector2(45, 150);
    public GameObject waterPrefab;
    public float waterSpawnInterval = .1f;
    public Transform instantiateTransform;

    private float lastSpawnTime;

    void Start()
    {
        lastSpawnTime = Time.time;
    }

    void Update()
    {
        float yrot = transform.eulerAngles.x % 360;
        Debug.Log(yrot);
        if (pourRotation.x <= yrot && yrot <= pourRotation.y)
        {
            if (Time.time - lastSpawnTime < waterSpawnInterval)
                return;
            lastSpawnTime = Time.time;
            Instantiate(waterPrefab, instantiateTransform.position, Quaternion.identity);
        }
    }
}
