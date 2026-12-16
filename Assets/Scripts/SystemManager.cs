using UnityEngine;

public class SystemManager : MonoBehaviour
{
    [Header("Spawn parameters")]
    public float timeBetweenSpawns = 3;
    public float spawnX = 19;
    public float spawnY = 8;
    public float arriveX = 15f;
    public float spawnRandomX = 3;

    [Header("Prefabs")]
    public GameObject sgEnemyPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnSG", 3f, timeBetweenSpawns);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnSG()
    {
        float randomX = Random.Range(-spawnRandomX, spawnRandomX) + arriveX;
        float randomY = Random.Range(-spawnY, spawnY);
        Vector3 spawnPos = new Vector3(spawnX, randomY, 0);
        Vector3 arrivePos = new Vector3(randomX, randomY, 0);
        SGEnemy.Crear(arrivePos, spawnPos, Quaternion.identity, sgEnemyPrefab);
    }
}
