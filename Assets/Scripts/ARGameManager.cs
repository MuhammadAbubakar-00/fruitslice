using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARGameManager : MonoBehaviour
{
    public ARPlaneManager planeManager;
    public Spawner spawner;
   // public GameObject playButton;

    public void StartGame()
    {
        // Hide plane visuals
        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(false);
        }

        planeManager.enabled = false;
       // playButton.gameObject.SetActive(false);

        // Start spawning
        spawner.enabled = true;
    }
}
