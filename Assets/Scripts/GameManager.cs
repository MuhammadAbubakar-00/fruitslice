using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.SceneManagement;
using System;
using Unity.Mathematics;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Blade blade;
   
    [SerializeField] private Text scoreText;
    [SerializeField] private Text lifeText;
    [SerializeField] private Text levelText;
    [SerializeField] private Image fadeImage;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private GameObject winGameScreen;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gamePlayScreen;
    [SerializeField] private Text goalText;

   [Header("Place Indicator")]
 [SerializeField] private GameObject spawnerPrefab;
 public GameObject placeIndicator;



    [Header("AR Settings")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    
    public Camera arCamera;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private Spawner currentSpawner;
    private bool hasPlacedSpawner = false;
    private bool isPlacingSpawner = false;

    public int score { get; private set; } = 0;
    public int winScore = 50;
    public int life { get; private set; } = 3;
    private int levelNo = 1; 
    [SerializeField] private ParticleSystem winParticals;
    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
        }
        isPlacingSpawner = true;
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
       isPlacingSpawner = true;
       placeIndicator = GetComponent<PlaceIndicator>().gameObject;
       NewGame();
    }

    public void NewGame()
    {
        Time.timeScale = 1f;

        ClearScene();
        
        

        // Reset spawner placement state
        hasPlacedSpawner = false;
       
        currentSpawner = null;

        blade.enabled = true;

        score = 0;
        scoreText.text = score.ToString();
        lifeText.text = "5";
        life = 5;

        goalText.text = "Goal = " + (score + "/" + winScore).ToString();

       

        gameOverPanel.SetActive(false);
        winGameScreen.SetActive(false);
      
      
       // Destroy(goalScreen,3f);
        Destroy(currentSpawner.gameObject);
        currentSpawner = null;
    }

    private void Update()
    {
        goalText.text = (score + "/" + winScore).ToString();
        if (score >= winScore)
        {
            WinGame();
        }
        // Handle spawner placement - wait for user click
        if (isPlacingSpawner && !hasPlacedSpawner)
        {
            bool inputDetected = false;
           

#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetMouseButtonDown(0))
            {
                inputDetected = true;
                
            
            }
#else
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                inputDetected = true;
               
                
            }
#endif

            if (inputDetected && raycastManager != null)
            {
                // Raycast to AR plane at clicked position
               var inputPosition = new Vector2(Screen.width / 2, Screen.height / 2);
        if (raycastManager.Raycast(inputPosition, hits, TrackableType.PlaneWithinPolygon))
                {
                    Pose hitPose = hits[0].pose;
                    placeIndicator.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
                   
                   // hitPose.rotation = inputPosition.rotation;

                    // Instantiate spawner prefab at clicked location (only once)
                    
                    
                    hasPlacedSpawner = true;
                    isPlacingSpawner = false;

                    // Hide plane visuals if plane manager exists
                    if (planeManager != null)
                    {
                        foreach (var plane in planeManager.trackables)
                        {
                            plane.gameObject.SetActive(false);
                        }
                        planeManager.enabled = false;
                    }
                }
                
            }
        }
    }

    public void PlaceSpawner()
    {
        GameObject spawnerObj = Instantiate(spawnerPrefab,placeIndicator.transform.position, quaternion.identity);
        currentSpawner = spawnerObj.GetComponent<Spawner>();
        
        
    }

    private void ClearScene()
    {
        Fruit[] fruits = FindObjectsOfType<Fruit>();
        gameOverText.SetActive(false);

        foreach (Fruit fruit in fruits) {
            Destroy(fruit.gameObject);
        }

        Bomb[] bombs = FindObjectsOfType<Bomb>();

        foreach (Bomb bomb in bombs) {
            Destroy(bomb.gameObject);
        }

        // Destroy existing spawner if it exists
        if (currentSpawner != null)
        {
            Destroy(currentSpawner.gameObject);
            currentSpawner = null;
        }
       
    }

    public void IncreaseScore(int points)
    {
        score += points;
        scoreText.text = score.ToString();

        float hiscore = PlayerPrefs.GetFloat("hiscore", 0);

        if (score > hiscore)
        {
            hiscore = score;
            PlayerPrefs.SetFloat("hiscore", hiscore);
        }
    }

    public void Explode()
    {
        blade.enabled = false;
        
        if (currentSpawner != null)
        {
            currentSpawner.enabled = false;
        }

        StartCoroutine(ExplodeSequence());
    }

    private IEnumerator ExplodeSequence()
    {
        float elapsed = 0f;
        float duration = 0.5f;

        // Fade to white
        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = Color.Lerp(Color.clear, Color.black, t);
           gameOverText.SetActive(true);
            Time.timeScale = 1f - t;
            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        yield return new WaitForSecondsRealtime(1f);

        NewGame();

        elapsed = 0f;

        // Fade back in
        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = Color.Lerp(Color.black, Color.clear, t);
            gameOverText.SetActive(false);
            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }
    }

    public void DecreaseLife()
    {
        life--;
        lifeText.text = life.ToString();

        if (life <= 0)
        {
            Time.timeScale = 0f;
            gameOverPanel.SetActive(true);
        }
    }
    public void WinGame()
    {
        
            winGameScreen.SetActive(true);
            
            winParticals.Play();
              ClearScene();
            

    }
    public void NextLevel()
    {
        
        SpawnerValues();
        score = 0;
        scoreText.text = score.ToString();
        winScore += 10;
        life--;
        //life = 3;
        lifeText.text = life.ToString();
        goalText.text = "Goal = " + (score + "/" + winScore).ToString();
        if (life <= 3)
        {
            life = 3;
            lifeText.text = life.ToString();            
        }
        levelNo++;
        levelText.text = "LEVEL " + levelNo.ToString();
        winGameScreen.SetActive(false);
        ClearScene();
         
        

    }
    private void SpawnerValues()
    {
        if(levelNo >= 2)
        {
            if (currentSpawner != null)
            {
                
                currentSpawner.minSpawnDelay -= 0.4f;
                currentSpawner.maxSpawnDelay -= 0.4f;
                currentSpawner.bombChance += 0.05f;
            }
        }
              
    }
    public void restartgame()
    {
       Explode();
    }

    public void Playgame()
    {
        mainMenu.SetActive(false);
        gamePlayScreen.SetActive(true);
        NewGame();
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void MainMenu()
    {
        mainMenu.SetActive(true);
        gamePlayScreen.SetActive(false);
        ClearScene();
    }






}
