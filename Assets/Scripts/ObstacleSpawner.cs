using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    private enum ObstacleType
    {
        Low,
        Medium,
        Tall
    }

    [Header("Prefabs & References")]
    [SerializeField] private GameObject lowObstaclePrefab;
    [SerializeField] private GameObject mediumObstaclePrefab;
    [SerializeField] private GameObject tallObstaclePrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private DucklingSpawner ducklingSpawner;

    [Header("Spawning")]
    [SerializeField] private float laneDistance = 2f;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnDistanceAhead = 40f;
    [SerializeField] private float minRowDistance = 10f;
    [SerializeField] private float minDucklingGap = 3f;
    [SerializeField] private float recycleDistanceBehind = 15f;
    [SerializeField] private int poolSizePerType = 12;
    [SerializeField] private int mediumPoolSize = 12;

    [Header("Row Count Weights")]
    [SerializeField] private float oneObstacleRowWeight = 40f;
    [SerializeField] private float twoObstacleRowWeight = 40f;
    [SerializeField] private float threeObstacleRowWeight = 20f;

    [Header("Obstacle Type Weights")]
    [SerializeField] private float lowObstacleWeight = 40f;
    [SerializeField] private float mediumObstacleWeight = 30f;
    [SerializeField] private float tallObstacleWeight = 30f;

    [Header("Difficulty Ramp")]
    [SerializeField] private float spawnIntervalDecreasePerSecond = 0.02f;
    [SerializeField] private float minSpawnInterval = 0.6f;

    [Header("Heights")]
    [SerializeField] private float lowObstacleY = 0.25f;
    [SerializeField] private float mediumObstacleY = 1.3f;
    [SerializeField] private float tallObstacleY = 1.5f;

    private readonly List<GameObject> lowPool = new List<GameObject>();
    private readonly List<GameObject> mediumPool = new List<GameObject>();
    private readonly List<GameObject> tallPool = new List<GameObject>();
    private readonly int[] shuffledLanes = { -1, 0, 1 };
    private readonly ObstacleType[] rowTypes = new ObstacleType[3];
    private float spawnTimer;
    private float currentSpawnInterval;
    private float lastRowZ;

    private void Start()
    {
        if (lowObstaclePrefab == null || mediumObstaclePrefab == null || tallObstaclePrefab == null || playerTransform == null)
        {
            Debug.LogError("ObstacleSpawner: Assign all obstacle prefabs and playerTransform in the Inspector.");
            enabled = false;
            return;
        }

        currentSpawnInterval = spawnInterval;
        lastRowZ = playerTransform.position.z - minRowDistance;
        spawnTimer = 0f;

        InitializePool(lowObstaclePrefab, lowPool, poolSizePerType);
        InitializePool(mediumObstaclePrefab, mediumPool, mediumPoolSize);
        InitializePool(tallObstaclePrefab, tallPool, poolSizePerType);
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        currentSpawnInterval = Mathf.Max(
            minSpawnInterval,
            currentSpawnInterval - spawnIntervalDecreasePerSecond * Time.deltaTime
        );

        RecycleBehindPlayer(lowPool);
        RecycleBehindPlayer(mediumPool);
        RecycleBehindPlayer(tallPool);

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentSpawnInterval)
        {
            float spawnZ = playerTransform.position.z + spawnDistanceAhead;
            if (spawnZ - lastRowZ >= minRowDistance)
            {
                spawnTimer = 0f;
                SpawnRow(spawnZ);
            }
        }
    }

    public bool IsPositionBlocked(float laneX, float posZ, float minZGap)
    {
        return IsPoolBlocked(lowPool, laneX, posZ, minZGap)
            || IsPoolBlocked(mediumPool, laneX, posZ, minZGap)
            || IsPoolBlocked(tallPool, laneX, posZ, minZGap);
    }

    private bool IsPoolBlocked(List<GameObject> pool, float laneX, float posZ, float minZGap)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            GameObject obstacle = pool[i];
            if (!obstacle.activeSelf)
            {
                continue;
            }

            Vector3 pos = obstacle.transform.position;
            if (Mathf.Abs(pos.x - laneX) < 0.5f && Mathf.Abs(pos.z - posZ) < minZGap)
            {
                return true;
            }
        }

        return false;
    }

    private void InitializePool(GameObject prefab, List<GameObject> pool, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject instance = Instantiate(prefab, Vector3.zero, prefab.transform.rotation, transform);
            if (!instance.CompareTag("Obstacle"))
            {
                instance.tag = "Obstacle";
            }
            if (instance.GetComponent<Collider>() == null)
            {
                instance.AddComponent<BoxCollider>();
            }
            instance.SetActive(false);
            pool.Add(instance);
        }
    }

    private void SpawnRow(float spawnZ)
    {
        ShuffleLanes();
        int rowCount = PickRowCount();

        bool hasLow = false;
        for (int i = 0; i < rowCount; i++)
        {
            rowTypes[i] = PickObstacleType();
            if (rowTypes[i] == ObstacleType.Low)
            {
                hasLow = true;
            }
        }

        // Every row must leave at least one lane empty or with a jumpable low obstacle.
        if (rowCount == 3 && !hasLow)
        {
            int forcedLowIndex = Random.Range(0, 3);
            rowTypes[forcedLowIndex] = ObstacleType.Low;
        }

        bool spawnedAny = false;
        for (int i = 0; i < rowCount; i++)
        {
            int lane = shuffledLanes[i];
            float posX = lane * laneDistance;

            if (ducklingSpawner != null && ducklingSpawner.IsPositionBlocked(posX, spawnZ, minDucklingGap))
            {
                continue;
            }

            spawnedAny |= SpawnObstacle(rowTypes[i], posX, spawnZ);
        }

        if (spawnedAny)
        {
            lastRowZ = spawnZ;
        }
    }

    private int PickRowCount()
    {
        float w1 = Mathf.Max(0f, oneObstacleRowWeight);
        float w2 = Mathf.Max(0f, twoObstacleRowWeight);
        float w3 = Mathf.Max(0f, threeObstacleRowWeight);
        float total = w1 + w2 + w3;

        if (total <= 0f)
        {
            return 1;
        }

        float roll = Random.Range(0f, total);
        if (roll < w1)
        {
            return 1;
        }

        if (roll < w1 + w2)
        {
            return 2;
        }

        return 3;
    }

    private ObstacleType PickObstacleType()
    {
        float wLow = Mathf.Max(0f, lowObstacleWeight);
        float wMed = Mathf.Max(0f, mediumObstacleWeight);
        float wTall = Mathf.Max(0f, tallObstacleWeight);
        float total = wLow + wMed + wTall;

        if (total <= 0f)
        {
            return ObstacleType.Low;
        }

        float roll = Random.Range(0f, total);
        if (roll < wLow)
        {
            return ObstacleType.Low;
        }

        if (roll < wLow + wMed)
        {
            return ObstacleType.Medium;
        }

        return ObstacleType.Tall;
    }

    private bool SpawnObstacle(ObstacleType type, float posX, float spawnZ)
    {
        List<GameObject> pool;
        float posY;

        switch (type)
        {
            case ObstacleType.Low:
                pool = lowPool;
                posY = lowObstacleY;
                break;
            case ObstacleType.Medium:
                pool = mediumPool;
                posY = mediumObstacleY;
                break;
            default:
                pool = tallPool;
                posY = tallObstacleY;
                break;
        }

        GameObject obstacle = GetInactiveFromPool(pool);
        if (obstacle == null)
        {
            return false;
        }

        obstacle.transform.position = new Vector3(posX, posY, spawnZ);
        obstacle.SetActive(true);
        return true;
    }

    private void ShuffleLanes()
    {
        for (int i = shuffledLanes.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = shuffledLanes[i];
            shuffledLanes[i] = shuffledLanes[j];
            shuffledLanes[j] = temp;
        }
    }

    private GameObject GetInactiveFromPool(List<GameObject> pool)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeSelf)
            {
                return pool[i];
            }
        }

        return null;
    }

    private void RecycleBehindPlayer(List<GameObject> pool)
    {
        float cutoffZ = playerTransform.position.z - recycleDistanceBehind;
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i].activeSelf && pool[i].transform.position.z < cutoffZ)
            {
                pool[i].SetActive(false);
            }
        }
    }
}
