using UnityEngine;
using System.Collections.Generic;

public class PlatformPool : MonoBehaviour
{
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private GameObject rampPrefab;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private Transform giantWheel;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private int poolSize = 20;
    [SerializeField] private float platformWidth = 1f;
    [SerializeField] private float platformHeight = 1f;
    [SerializeField] private float spawnDistance = 30f;
    [SerializeField] private float despawnDistance = 50f;
    [SerializeField] private float platformSpacing = 5f;
    [SerializeField] private float rampChance = 0.2f;
    [SerializeField] private float wallChance = 0.15f;
    
    private Queue<GameObject> platformPool = new Queue<GameObject>();
    private Queue<GameObject> rampPool = new Queue<GameObject>();
    private Queue<GameObject> wallPool = new Queue<GameObject>();
    private HashSet<GameObject> activePlatforms = new HashSet<GameObject>();
    private float lastSpawnX = 0f;
    private Vector3 lastCameraPos;
    
    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        lastCameraPos = mainCamera.transform.position;
        
        // Create platform prefab if not assigned
        if (platformPrefab == null)
        {
            platformPrefab = CreatePlatformPrefab("Platform");
        }
        
        // Create ramp prefab
        if (rampPrefab == null)
        {
            rampPrefab = CreateRampPrefab("Ramp");
        }
        
        // Create wall prefab
        if (wallPrefab == null)
        {
            wallPrefab = CreateWallPrefab("Wall");
        }
        
        // Initialize pools
        InitializePool(platformPrefab, platformPool, poolSize);
        InitializePool(rampPrefab, rampPool, poolSize / 2);
        InitializePool(wallPrefab, wallPool, poolSize / 2);
        
        // Spawn initial platforms
        for (int i = 0; i < 10; i++)
        {
            SpawnPlatform(i * platformSpacing);
        }
        
        lastSpawnX = 9 * platformSpacing;
    }
    
    private void Update()
    {
        Vector3 cameraDelta = mainCamera.transform.position - lastCameraPos;
        
        // Apply parallax to active platforms
        ApplyParallaxToActivePlatforms(cameraDelta);
        
        if (giantWheel != null)
        {
            float wheelX = giantWheel.position.x;
            
            // Spawn new platforms ahead
            if (wheelX + spawnDistance > lastSpawnX)
            {
                SpawnPlatform(lastSpawnX + platformSpacing);
                lastSpawnX += platformSpacing;
            }
            
            // Despawn far platforms
            foreach (GameObject platform in new List<GameObject>(activePlatforms))
            {
                if (platform != null && Mathf.Abs(platform.transform.position.x - wheelX) > despawnDistance)
                {
                    ReturnToPool(platform);
                    activePlatforms.Remove(platform);
                }
            }
        }
        
        lastCameraPos = mainCamera.transform.position;
    }
    
    private void ApplyParallaxToActivePlatforms(Vector3 cameraDelta)
    {
        foreach (GameObject platform in activePlatforms)
        {
            if (platform != null && platform.activeInHierarchy)
            {
                Vector3 newPos = platform.transform.position;
                newPos.x += cameraDelta.x;
                newPos.y += cameraDelta.y;
                platform.transform.position = newPos;
            }
        }
    }
    
    private void SpawnPlatform(float xPosition)
    {
        float rand = Random.value;
        
        if (rand < rampChance)
        {
            SpawnRamp(xPosition);
        }
        else if (rand < rampChance + wallChance)
        {
            SpawnWall(xPosition);
        }
        else
        {
            SpawnFloor(xPosition);
        }
    }
    
    private void SpawnFloor(float xPosition)
    {
        GameObject platform = GetFromPool(platformPool, platformPrefab);
        if (platform != null)
        {
            platform.transform.position = new Vector3(xPosition, -5f, 0f);
            platform.SetActive(true);
            activePlatforms.Add(platform);
        }
    }
    
    private void SpawnRamp(float xPosition)
    {
        GameObject ramp = GetFromPool(rampPool, rampPrefab);
        if (ramp != null)
        {
            ramp.transform.position = new Vector3(xPosition, -5f, 0f);
            ramp.transform.rotation = Quaternion.Euler(0, 0, Random.value > 0.5f ? 15f : -15f);
            ramp.SetActive(true);
            activePlatforms.Add(ramp);
        }
    }
    
    private void SpawnWall(float xPosition)
    {
        float side = Random.value > 0.5f ? -1f : 1f;
        GameObject wall = GetFromPool(wallPool, wallPrefab);
        if (wall != null)
        {
            wall.transform.position = new Vector3(xPosition + (side * 3f), -2f, 0f);
            wall.SetActive(true);
            activePlatforms.Add(wall);
        }
    }
    
    private void InitializePool(GameObject prefab, Queue<GameObject> pool, int size)
    {
        for (int i = 0; i < size; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            obj.name = prefab.name + "_" + i;
            pool.Enqueue(obj);
        }
    }
    
    private GameObject GetFromPool(Queue<GameObject> pool, GameObject prefab)
    {
        if (pool.Count > 0)
        {
            return pool.Dequeue();
        }
        else
        {
            GameObject obj = Instantiate(prefab);
            return obj;
        }
    }
    
    private void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        
        if (obj.name.Contains("Ramp"))
        {
            rampPool.Enqueue(obj);
        }
        else if (obj.name.Contains("Wall"))
        {
            wallPool.Enqueue(obj);
        }
        else
        {
            platformPool.Enqueue(obj);
        }
    }
    
    private GameObject CreatePlatformPrefab(string name)
    {
        GameObject platform = new GameObject(name);
        
        var spriteRenderer = platform.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = Resources.Load<Sprite>("Sprites/Square");
        spriteRenderer.color = new Color(0.3f, 0.7f, 0.3f, 1f);
        
        platform.transform.localScale = new Vector3(200f, 1f, 1f);
        
        var boxCollider = platform.AddComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(1f, 1f);
        
        platform.SetActive(false);
        return platform;
    }
    
    private GameObject CreateRampPrefab(string name)
    {
        GameObject ramp = new GameObject(name);
        
        var spriteRenderer = ramp.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = Resources.Load<Sprite>("Sprites/Square");
        spriteRenderer.color = new Color(0.7f, 0.5f, 0.3f, 1f);
        
        ramp.transform.localScale = new Vector3(150f, 1f, 1f);
        
        var boxCollider = ramp.AddComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(1f, 1f);
        
        ramp.SetActive(false);
        return ramp;
    }
    
    private GameObject CreateWallPrefab(string name)
    {
        GameObject wall = new GameObject(name);
        
        var spriteRenderer = wall.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = Resources.Load<Sprite>("Sprites/Square");
        spriteRenderer.color = new Color(0.7f, 0.3f, 0.3f, 1f);
        
        wall.transform.localScale = new Vector3(1f, 20f, 1f);
        
        var boxCollider = wall.AddComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(1f, 1f);
        
        wall.SetActive(false);
        return wall;
    }
}
