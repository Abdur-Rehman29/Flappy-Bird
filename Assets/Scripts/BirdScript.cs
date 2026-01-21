using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D my_RigidBody;
    [SerializeField] private float flapStrength = 10f;
    public AudioClip hitSound;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && LogicScript.Instance.isBirdAlive)
        {
            my_RigidBody.linearVelocity = new Vector2(my_RigidBody.linearVelocity.x, flapStrength);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (LogicScript.Instance.isBirdAlive) // Only trigger once
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
            LogicScript.Instance.GameOver();
        }
    }
}