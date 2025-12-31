using UnityEngine;

public class Blade : MonoBehaviour
{
    public float sliceForce = 5f;
    public float minSliceVelocity = 0.01f;

    [Header("AR Settings")]
    public Camera arCamera;
    public float rayDistance = 20f;           
    public LayerMask fruitLayer;             
    public LayerMask bombLayer; 
    private Collider sliceCollider;
    private TrailRenderer sliceTrail;
    private GameManager gameManager;

    public Vector3 direction { get; private set; }
    public bool slicing { get; private set; }

    private Vector3 lastPosition;

    private void Awake()
    {
        sliceCollider = GetComponent<Collider>();
        sliceTrail = GetComponentInChildren<TrailRenderer>();
        gameManager = GameManager.Instance;
    }

    private void OnEnable()
    {
        StopSlice();
    }

    private void OnDisable()
    {
        StopSlice();
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0)) StartSlice();
        else if (Input.GetMouseButtonUp(0)) StopSlice();
        else if (slicing) ContinueSlice(Input.mousePosition);
#else
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
                StartSlice();
            else if (touch.phase == TouchPhase.Ended)
                StopSlice();
            else if (slicing && touch.phase == TouchPhase.Moved)
                ContinueSlice(touch.position);
        }
#endif
    }

    private void StartSlice()
    {
        Vector3 position = arCamera.ScreenToWorldPoint(
            new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0.5f));

        transform.position = position;
        lastPosition = position;

        slicing = true;
        sliceCollider.enabled = true;
        sliceTrail.enabled = true;
        sliceTrail.Clear();
    }

    private void StopSlice()
    {
        slicing = false;
        sliceCollider.enabled = false;
        sliceTrail.enabled = false;
    }

    private void ContinueSlice(Vector2 screenPos)
    {
        Vector3 newPosition = arCamera.ScreenToWorldPoint(
            new Vector3(screenPos.x, screenPos.y, 0.5f));

        direction = newPosition - lastPosition;
        float velocity = direction.magnitude / Time.deltaTime;

        sliceCollider.enabled = velocity > minSliceVelocity;
        transform.position = newPosition;

        Ray ray = arCamera.ScreenPointToRay(screenPos);

        // Combine both layer masks
        LayerMask combinedLayer = fruitLayer | bombLayer;

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, combinedLayer))
        {
            if (hit.collider.CompareTag("Fruit"))
            {
                Fruit fruit = hit.collider.GetComponent<Fruit>();
                fruit.Slice(direction, transform.position, sliceForce);
            }
            else if (hit.collider.CompareTag("Bomb"))
            {
                GetComponent<Collider>().enabled = false;
                gameManager.Explode();
            }
        }

        lastPosition = newPosition;
    }
}
