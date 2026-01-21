using UnityEngine;
using System.Collections;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private float timer = 0;
    [SerializeField] private float heightOffset = 10f;
    public GameObject levelCompleteWindow;
    [SerializeField] private int maxPipeCount = 30;
    private int currentPipeCount = 0;

    // Encapsulated spawning state
    [SerializeField] private bool _spawningEnded = false;
    public bool spawningEnded => _spawningEnded; // Read-only public property

    void Start()
    {
        if (levelCompleteWindow != null)
        {
            levelCompleteWindow.SetActive(false);
        }

        if (LogicScript.Instance != null && LogicScript.Instance.isBirdAlive)
        {
            SpawnPipe();
        }
    }

    void Update()
    {
        if (LogicScript.Instance == null) return;

        if (!LogicScript.Instance.isBirdAlive || _spawningEnded)
            return;

        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;
        }
    }

    void SpawnPipe()
    {
        if (LogicScript.Instance == null || !LogicScript.Instance.isBirdAlive)
        {
            EndSpawningImmediately();
            return;
        }

        if (currentPipeCount >= maxPipeCount)
        {
            EndSpawning();
            return;
        }

        float lowerPoint = transform.position.y - heightOffset;
        float upperPoint = transform.position.y + heightOffset;

        if (pipe != null)
        {
            Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowerPoint, upperPoint), 0), transform.rotation);
            currentPipeCount++;
            timer = 0;
        }
    }

    void EndSpawning()
    {
        _spawningEnded = true;
        if (LogicScript.Instance != null && LogicScript.Instance.isBirdAlive)
        {
            StartCoroutine(LevelComplete());
        }
    }

    void EndSpawningImmediately()
    {
        _spawningEnded = true;
        StopAllCoroutines();
    }

    IEnumerator LevelComplete()
    {
        yield return new WaitForSeconds(3f);

        if (LogicScript.Instance != null && LogicScript.Instance.isBirdAlive && levelCompleteWindow != null)
        {
            levelCompleteWindow.SetActive(true);
        }
    }

    void OnDestroy()
    {
        // Clean up any potential coroutines
        StopAllCoroutines();
    }
}