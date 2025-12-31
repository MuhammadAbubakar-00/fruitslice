    using UnityEngine;
namespace Hanzzz.MeshSlicerFree
{
public class BladeSlicer : MonoBehaviour
{
   
    bool IsCutting = false;
    Rigidbody rb;
    Camera cam;
    [SerializeField] LayerMask sliceMask; 
    [SerializeField] string sliceableTag = "Fruit";
    [SerializeField] float worldDepth = 5f;   

    void Start()
    {
        //meshSlicerTest = GetComponent<MeshSlicerTest>();
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
    }   
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartCutting();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            EndCutting();
        }
        if (IsCutting)
        {
            UpdateCutting();
        }
    }
    void StartCutting()
    {
        
       
        IsCutting = true;
    }
    void EndCutting()
    {
        IsCutting = false;
    }
    void UpdateCutting()
    {
       
        var pos = Input.mousePosition;
        pos.z = worldDepth;
        rb.position = cam.ScreenToWorldPoint(pos);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsCutting) return;
        if (((1 << other.gameObject.layer) & sliceMask) == 0) return;
        if (!string.IsNullOrEmpty(sliceableTag) && !other.CompareTag(sliceableTag)) return;

        var slicerTest = other.GetComponentInParent<MeshSlicerTest>();
        if (slicerTest != null)
        {
            slicerTest.Slice();
        }
    }
}
}