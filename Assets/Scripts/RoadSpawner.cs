using System.Collections.Generic;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    [SerializeField] private GameObject roadChunkPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float chunkLength = 20f;
    [SerializeField] private int chunksAhead = 6;
    [SerializeField] private float recycleDistanceBehind = 25f;
    [SerializeField] private float roadY = -0.1f;

    private readonly Queue<GameObject> chunkPool = new Queue<GameObject>();
    private float nextSpawnZ;

    private void Start()
    {
        if (roadChunkPrefab == null || playerTransform == null)
        {
            Debug.LogError("RoadSpawner: Assign both roadChunkPrefab and playerTransform in the Inspector.");
            enabled = false;
            return;
        }

        for (int i = 0; i < chunksAhead; i++)
        {
            Vector3 spawnPos = new Vector3(0f, roadY, i * chunkLength);
            GameObject chunk = Instantiate(roadChunkPrefab, spawnPos, Quaternion.identity, transform);
            chunkPool.Enqueue(chunk);
        }

        nextSpawnZ = chunksAhead * chunkLength;
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (chunkPool.Count == 0 || playerTransform == null)
        {
            return;
        }

        GameObject oldestChunk = chunkPool.Peek();
        if (playerTransform.position.z - oldestChunk.transform.position.z > recycleDistanceBehind)
        {
            chunkPool.Dequeue();
            oldestChunk.transform.position = new Vector3(0f, roadY, nextSpawnZ);
            nextSpawnZ += chunkLength;
            chunkPool.Enqueue(oldestChunk);
        }
    }
}
