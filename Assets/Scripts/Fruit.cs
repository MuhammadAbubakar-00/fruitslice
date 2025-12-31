using UnityEngine;
using UnityEngine.UI;


public class Fruit : MonoBehaviour
{
    public GameObject whole;
    public GameObject sliced;

    private Rigidbody fruitRigidbody;
    private Collider fruitCollider;
    private ParticleSystem juiceEffect;

    public int points = 1;
    public int life = 3;

    public float spawnlife = 5f;
 

    private void Awake()
    {
        fruitRigidbody = GetComponent<Rigidbody>();
        fruitCollider = GetComponent<Collider>();
        juiceEffect = GetComponentInChildren<ParticleSystem>();

    }
   

   

    public void Slice(Vector3 direction, Vector3 position, float force)
    {
        // Increase score if GameManager exists
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IncreaseScore(points);
        }

        // Disable the whole fruit
        if (fruitCollider != null)
        {
            fruitCollider.enabled = false;
        }

        if (whole != null)
        {
            whole.SetActive(false);
        }

        // Enable the sliced fruit          
        if (sliced != null)
        {
            sliced.SetActive(true);

            // Rotate based on the slice angle
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            sliced.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            Rigidbody[] slices = sliced.GetComponentsInChildren<Rigidbody>();

            // Add a force to each slice based on the blade direction
            foreach (Rigidbody slice in slices)
            {
                if (slice != null)
                {
                    if (fruitRigidbody != null)
                    {
                        slice.velocity = fruitRigidbody.velocity;
                    }
                    slice.AddForceAtPosition(direction * force, position, ForceMode.Impulse);
                }
            }
        }

        // Play juice effect if it exists
        if (juiceEffect != null)
        {
            juiceEffect.Play();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Blade blade = other.GetComponent<Blade>();
            if (blade != null)
            {
                Slice(blade.direction, blade.transform.position, blade.sliceForce);
            }
        }
        if (other.CompareTag("Floor"))
        {
            Destroy(gameObject);

            GameManager.Instance.DecreaseLife();
        }   
    }

}
