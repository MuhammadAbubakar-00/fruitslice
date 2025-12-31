using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARPlaneScanner : MonoBehaviour
{
    public ARPlaneManager planeManager;
   // public GameObject playButton;

    void Update()
    {
        if (planeManager.trackables.count > 0)
        {
           // playButton.SetActive(true);
        }
    }
}
