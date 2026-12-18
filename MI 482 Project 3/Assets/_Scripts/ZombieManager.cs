using UnityEngine;
using UnityEngine.AI;

public class ZombieManager : MonoBehaviour
{
    [SerializeField] private  int badPlantCount;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private float radius = 20f;

    private float _timer;

    void Start()
    {
        _timer = spawnInterval;
    }

    void Update()
    {
        //badPlantCount = BadPlantCounter.Count;
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            SpawnWave();
            _timer = spawnInterval;   // reset for the next wave
        }
    }

    void SpawnWave()
    {
        for (int i = 0; i < badPlantCount; i++)
        {
            ZombieSpawn();
        }
    }

    void ZombieSpawn()
    {
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * radius;

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, radius, NavMesh.AllAreas))
        {
            Instantiate(zombiePrefab, hit.position, Quaternion.identity);
        }
    }
}