using UnityEngine;

public class GameOverControllerScript : MonoBehaviour
{
    [SerializeField] private float fallThreshold = -5f;
    private LogicScript logic;
    private PipeSpawnScript spawn;

    void Start()
    {
        // Get references safely
        logic = GameObject.FindGameObjectWithTag("Logic")?.GetComponent<LogicScript>();
        spawn = GameObject.FindGameObjectWithTag("Spawner")?.GetComponent<PipeSpawnScript>();
    }

    void Update()
    {
        // Check if bird has fallen below threshold
        if (transform.position.y < fallThreshold)
        {
            // First check if we have a valid logic reference
            if (logic == null)
            {
                Debug.LogWarning("LogicScript reference missing!");
                return;
            }

            // Check if spawning has ended (only if spawn reference exists)
            bool spawningHasEnded = (spawn != null) && spawn.spawningEnded;

            if (!spawningHasEnded)
            {
                // Normal game over case
                logic.GameOver();
            }
            else if (spawn != null && spawn.levelCompleteWindow != null)
            {
                // Level completed case
                spawn.levelCompleteWindow.SetActive(true);
            }
        }
    }
}