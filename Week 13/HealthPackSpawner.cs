
using UnityEngine;

public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;

    public float spawnTime = 5f;

    public Vector2 spawnAreaMin;
    public Vector2 spawnAreaMax;

    void Start()
    {
        InvokeRepeating("SpawnHealthPack", 2f, spawnTime);
    }

   void SpawnHealthPack()
{
    if (GameObject.FindGameObjectWithTag("HealthPack") == null)
    {
        float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);

        Vector2 randomPosition = new Vector2(randomX, randomY);

        Instantiate(healthPackPrefab, randomPosition, Quaternion.identity);
    }
}
}