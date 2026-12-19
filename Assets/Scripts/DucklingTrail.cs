using System.Collections.Generic;
using UnityEngine;

public class DucklingTrail : MonoBehaviour
{
    private struct PositionSample
    {
        public float time;
        public float x;
        public float heightAboveGround;
    }

    [Header("References")]
    [SerializeField] private Transform playerTransform;

    [Header("Trail Settings")]
    [SerializeField] private float spacing = 0.8f;
    [SerializeField] private float followDelay = 0.15f;

    [Header("Heights")]
    [SerializeField] private float playerBaseY = 1f;
    [SerializeField] private float ducklingBaseY = 0.25f;

    private readonly List<Duckling> trail = new List<Duckling>();
    private readonly List<PositionSample> history = new List<PositionSample>();

    public int Count => trail.Count;

    public void AddDuckling(Duckling duckling)
    {
        if (duckling == null)
        {
            return;
        }

        trail.Add(duckling);
        SyncCount();
    }

    public bool RemoveLast()
    {
        if (trail.Count == 0)
        {
            return false;
        }

        int lastIndex = trail.Count - 1;
        Duckling lastDuckling = trail[lastIndex];
        trail.RemoveAt(lastIndex);

        if (lastDuckling != null)
        {
            lastDuckling.gameObject.SetActive(false);
        }

        SyncCount();
        return true;
    }

    private void LateUpdate()
    {
        if (playerTransform == null)
        {
            return;
        }

        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        RecordSample();
        UpdateTrailPositions();
        PruneHistory();
    }

    private void RecordSample()
    {
        Vector3 playerPos = playerTransform.position;
        history.Add(new PositionSample
        {
            time = Time.time,
            x = playerPos.x,
            heightAboveGround = Mathf.Max(0f, playerPos.y - playerBaseY)
        });
    }

    private void UpdateTrailPositions()
    {
        if (trail.Count == 0 || history.Count == 0)
        {
            return;
        }

        float playerZ = playerTransform.position.z;
        for (int i = 0; i < trail.Count; i++)
        {
            Duckling duckling = trail[i];
            if (duckling == null)
            {
                continue;
            }

            int slot = i + 1;
            float targetTime = Time.time - slot * followDelay;
            SampleAtTime(targetTime, out float sampledX, out float sampledHeight);

            float posZ = playerZ - slot * spacing;
            float posY = ducklingBaseY + sampledHeight;
            duckling.transform.position = new Vector3(sampledX, posY, posZ);
        }
    }

    private void SampleAtTime(float targetTime, out float x, out float heightAboveGround)
    {
        if (targetTime <= history[0].time)
        {
            x = history[0].x;
            heightAboveGround = history[0].heightAboveGround;
            return;
        }

        int lastIndex = history.Count - 1;
        if (targetTime >= history[lastIndex].time)
        {
            x = history[lastIndex].x;
            heightAboveGround = history[lastIndex].heightAboveGround;
            return;
        }

        for (int i = lastIndex; i > 0; i--)
        {
            PositionSample older = history[i - 1];
            PositionSample newer = history[i];
            if (targetTime >= older.time && targetTime <= newer.time)
            {
                float span = newer.time - older.time;
                float t = span > 0f ? (targetTime - older.time) / span : 0f;
                x = Mathf.Lerp(older.x, newer.x, t);
                heightAboveGround = Mathf.Lerp(older.heightAboveGround, newer.heightAboveGround, t);
                return;
            }
        }

        x = history[lastIndex].x;
        heightAboveGround = history[lastIndex].heightAboveGround;
    }

    private void PruneHistory()
    {
        float maxDelay = (trail.Count + 1) * followDelay + 0.5f;
        float cutoffTime = Time.time - maxDelay;

        // Keep one sample at or before cutoffTime so interpolation at the oldest trail slot has a bracket.
        int removeCount = 0;
        while (removeCount < history.Count - 2 && history[removeCount + 1].time < cutoffTime)
        {
            removeCount++;
        }

        if (removeCount > 0)
        {
            history.RemoveRange(0, removeCount);
        }
    }

    private void SyncCount()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetDucklingCount(trail.Count);
        }
    }
}
