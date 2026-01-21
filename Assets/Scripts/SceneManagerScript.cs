using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    public AudioClip clickSound;
    public float soundDelay = 0.2f; // Small delay before scene change

    public void PlayBtnClicked()
    {
        // Play the sound
        AudioSource.PlayClipAtPoint(clickSound, Camera.main.transform.position);

        // Wait a brief moment before loading the scene
        Invoke("LoadGameScene", soundDelay);
    }

    private void LoadGameScene()
    {
        SceneManager.LoadScene("GamePlayScene");
    }
}