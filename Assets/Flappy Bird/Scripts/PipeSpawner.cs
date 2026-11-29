using System.Collections.Generic;
using UnityEngine;

public sealed class PipeSpawner : MonoBehaviour
{
    [SerializeField] private PipePair pipePrefab;
    [SerializeField] private PipePair firstPipe;
    [SerializeField] private Transform pipeContainer;
    [SerializeField, Min(.3f)] private float interval = 1.7f;
    [SerializeField] private Vector2 heightRange = new(-1.3f, 2.2f);
    [SerializeField] private float spawnX = 4.1f;
    private readonly List<PipePair> spawned = new();
    private GameManager game;
    private Camera gameCamera;
    private Vector3 firstPosition;
    private float timer;
    private bool spawning;
    public PipePair FirstPipe => firstPipe;
    public int SpawnedCount => spawned.Count;

    public void Initialize(GameManager owner)
    {
        game = owner;
        gameCamera = Camera.main;
        firstPosition = firstPipe.transform.position;
    }

    public void ResetPipes()
    {
        spawning = false;
        foreach (var pipe in spawned)
        {
            if (pipe == null) continue;
            pipe.gameObject.SetActive(false);
            Destroy(pipe.gameObject);
        }
        spawned.Clear();
        firstPipe.transform.position = firstPosition;
        firstPipe.gameObject.SetActive(true);
        firstPipe.Initialize(game);
    }

    public void StartSpawning() { timer = interval; spawning = true; }
    public void StopSpawning()
    {
        spawning = false;
        firstPipe.StopMotion();
        foreach (var pipe in spawned) if (pipe != null) pipe.StopMotion();
    }

    private void Update()
    {
        if (!spawning) return;
        timer -= Time.deltaTime;
        if (timer <= 0) { SpawnPipe(); timer += interval; }
        for (var i = spawned.Count - 1; i >= 0; i--)
        {
            if (spawned[i] != null && spawned[i].gameObject.activeSelf) continue;
            if (spawned[i] != null) Destroy(spawned[i].gameObject);
            spawned.RemoveAt(i);
        }
    }

    public PipePair SpawnPipe()
    {
        var rightEdge = gameCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x + 1.05f;
        var pipe = Instantiate(pipePrefab, new Vector3(Mathf.Max(spawnX, rightEdge), Random.Range(heightRange.x, heightRange.y), 0), Quaternion.identity, pipeContainer);
        pipe.Initialize(game);
        spawned.Add(pipe);
        return pipe;
    }
}
