using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 3f;
    public float lifetime = 6f;
    public float hitRadius = 0.3f;

    Vector3 direction;
    Transform head;
    GameManager gameManager;
    float age = 0f;

    public void Launch(Vector3 newDirection, Transform playerHead, GameManager manager)
    {
        direction = newDirection.normalized;
        head = playerHead;
        gameManager = manager;
    }

    void Update()
    {
        transform.position = transform.position + direction * speed * Time.deltaTime;

        age = age + Time.deltaTime;
        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        if (head == null)
        {
            return;
        }

        Vector3 toPlayer = transform.position - head.position;
        float sideways = new Vector2(toPlayer.x, toPlayer.z).magnitude;
        bool belowHeadTop = transform.position.y < head.position.y + 0.2f;
        bool aboveKnees = transform.position.y > head.position.y - 1.0f;

        if (sideways < hitRadius && belowHeadTop && aboveKnees)
        {
            Debug.Log("Hit by projectile! Lost a life");
            gameManager.LoseLife();
            Destroy(gameObject);
        }
    }
}
