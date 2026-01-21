using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float deadZone = -45f;

    void Update()
    {
        if (LogicScript.Instance.isBirdAlive)
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
            if (transform.position.x < deadZone)
            {
                Destroy(gameObject);
            }
        }
    }
}