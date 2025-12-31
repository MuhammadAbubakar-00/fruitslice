using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] fruitPrefabs;
    public GameObject bombPrefab;

    [Range(0f, 1f)]
    public float bombChance = 0.05f;

    public float minSpawnDelay = 0.5f;
    public float maxSpawnDelay = 1f;
    public float minPositionX = -0.15f;
    public float maxPositionX = 0.15f;
    public float minAngle = -15f;
    public float maxAngle = 15f;

    public float maxLifetime = 10f;

    private Coroutine spawnCoroutine;

    private void OnEnable()
    {
        if (spawnCoroutine == null)
        {
            spawnCoroutine = StartCoroutine(SpawnLoop());
        }
    }

    private void OnDisable()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(0.5f);

        while (enabled)
        {
            // Choose fruit or bomb
            GameObject prefab = Random.value < bombChance
                ? bombPrefab
                : fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];

            Quaternion rotation = Quaternion.Euler(
                0f,
                Random.Range(0f, 360f),
                Random.Range(minAngle, maxAngle)
            );

            // Spawn at this spawner's position
            float positionX = Random.Range(minPositionX, maxPositionX);
            GameObject fruit = Instantiate(prefab, new Vector3(positionX, transform.position.y, transform.position.z), rotation);

           Destroy(fruit, maxLifetime);

            yield return new WaitForSeconds(Random.Range(minSpawnDelay, maxSpawnDelay));
        }
    }
}   