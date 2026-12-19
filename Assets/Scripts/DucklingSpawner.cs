using System.Collections.Generic;
using UnityEngine;

public class DucklingSpawner : MonoBehaviour
{
    [Header("Prefabs & References")]
    [SerializeField] private GameObject ducklingPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private ObstacleSpawner obstacleSpawner;

    [Header("Spawning")]
    [SerializeField] private float laneDistance = 2f;
    [SerializeField] private float spawnInterval = 1.2f;
    [SerializeField] private float spawnDistanceAhead = 40f;
    [SerializeField] private float minObstacleGap = 3f;
    [SerializeField] private float recycleDistanceBehind = 15f;
    [SerializeField] private int poolSize = 60;
    [SerializeField] private float ducklingY = 0.25f;

    private readonly List<Duckling> ducklingPool = new List<Duckling>();
    private readonly int[] lanes = { -1, 0, 1 };
    private float spawnTimer;

    private void Start()
    {
        if (ducklingPrefab == null || playerTransform == null)
        {
            Debug.LogError("DucklingSpawner: Assign ducklingPrefab and playerTransform in the Inspector.");
            enabled = false;
            return;
        }

        for (int i = 0; i < poolSize; i++)
        {
            GameObject instance = Instantiate(ducklingPrefab, Vector3.zero, ducklingPrefab.transform.rotation, transform);
            instance.SetActive(false);
            Duckling duckling = instance.GetComponent<Duckling>();
            if (duckling != null)
            {
                ducklingPool.Add(duckling);
            }
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        RecycleBehindPlayer();

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnDuckling();
        }
    }

    public bool IsPositionBlocked(float laneX, float posZ, float minZGap)
    {
        for (int i = 0; i < ducklingPool.Count; i++)
        {
            Duckling duckling = ducklingPool[i];
            if (!duckling.gameObject.activeSelf || duckling.IsTrailing)
            {
                continue;
            }

            Vector3 pos = duckling.transform.position;
            if (Mathf.Abs(pos.x - laneX) < 0.5f && Mathf.Abs(pos.z - posZ) < minZGap)
            {
                return true;
            }
        }

        return false;
    }

    private void SpawnDuckling()
    {
        Duckling duckling = GetInactiveFromPool();
        if (duckling == null)
        {
            return;
        }

        float posZ = playerTransform.position.z + spawnDistanceAhead;
        int startIndex = Random.Range(0, lanes.Length);

        for (int i = 0; i < lanes.Length; i++)
        {
            int lane = lanes[(startIndex + i) % lanes.Length];
            float posX = lane * laneDistance;

            if (obstacleSpawner != null && obstacleSpawner.IsPositionBlocked(posX, posZ, minObstacleGap))
            {
                continue;
            }

            duckling.transform.position = new Vector3(posX, ducklingY, posZ);
            duckling.gameObject.SetActive(true);
            return;
        }
    }

    private Duckling GetInactiveFromPool()
    {
        for (int i = 0; i < ducklingPool.Count; i++)
        {
            if (!ducklingPool[i].gameObject.activeSelf)
            {
                return ducklingPool[i];
            }
        }

        return null;
    }

    private void RecycleBehindPlayer()
    {
        float cutoffZ = playerTransform.position.z - recycleDistanceBehind;
        for (int i = 0; i < ducklingPool.Count; i++)
        {
            Duckling duckling = ducklingPool[i];
            if (duckling.gameObject.activeSelf && !duckling.IsTrailing && duckling.transform.position.z < cutoffZ)
            {
                duckling.gameObject.SetActive(false);
            }
        }
    }
}
