using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject[] fruits;
    public float spawnRate = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnFruit), 1f, spawnRate);
    }

    void SpawnFruit()
    {
        GameObject fruit = Instantiate(
            fruits[Random.Range(0, fruits.Length)],
            transform.position,
            Random.rotation
        );

        Rigidbody rb = fruit.GetComponent<Rigidbody>();
        rb.AddForce(Vector3.up * Random.Range(10, 15), ForceMode.Impulse);
    }
}
