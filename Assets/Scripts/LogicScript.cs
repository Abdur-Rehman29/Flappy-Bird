using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public static LogicScript Instance; // Singleton pattern

    public AudioClip clickSound;
    public float soundDelay = 0.2f;
    public GameObject GameOverScreen;
    [SerializeField] private int Score = 0;
    public Text scoreText;
    public bool isBirdAlive = true; // Centralized alive state

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        GameOverScreen.SetActive(false);
    }

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        Score += scoreToAdd;
        scoreText.text = Score.ToString();
    }

    public void rePlayBtnClicked()
    {
        AudioSource.PlayClipAtPoint(clickSound, Camera.main.transform.position);
        Invoke("restartGame", soundDelay);
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameOver()
    {
        isBirdAlive = false;
        GameOverScreen.SetActive(true);
    }

    
}