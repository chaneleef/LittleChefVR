using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    public Projectile projectilePrefab;
    public Transform head;
    public GameManager gameManager;
    public float spawnEvery = 15f;
    public float spawnDistance = 5f;
    public float spreadAngle = 60f;

    float timer = 0f;

    void Update()
    {
        if (gameManager.IsGameOver())
        {
            return;
        }

        timer = timer + Time.deltaTime;

        if (timer >= spawnEvery)
        {
            timer = 0f;
            Spawn();
        }
    }

    [ContextMenu("Test: Spawn Now")]
    public void Spawn()
    {
        float angle = head.eulerAngles.y + Random.Range(-spreadAngle, spreadAngle);
        Vector3 offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * spawnDistance;

        Vector3 spawnPosition = head.position + offset;
        spawnPosition.y = head.position.y + Random.Range(-0.3f, 0.3f);

        Projectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        projectile.Launch(head.position - spawnPosition, head, gameManager);
    }
}
