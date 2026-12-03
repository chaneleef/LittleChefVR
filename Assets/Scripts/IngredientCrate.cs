using System.Collections;
using UnityEngine;

public class IngredientCrate : MonoBehaviour
{
    public Ingredient ingredientPrefab;
    public Transform spawnPoint;
    public float respawnDelay = 2f;

    Ingredient waiting;

    void Start()
    {
        SpawnOne();
    }

    void SpawnOne()
    {
        if (ingredientPrefab == null || spawnPoint == null)
        {
            Debug.LogWarning(name + ": assign Ingredient Prefab and Spawn Point in the Inspector.");
            return;
        }

        waiting = Instantiate(ingredientPrefab, spawnPoint.position, spawnPoint.rotation);
        waiting.GetComponent<Rigidbody>().isKinematic = true;
        waiting.PickedUp += OnTaken;
    }

    void OnTaken(Ingredient taken)
    {
        taken.PickedUp -= OnTaken;
        waiting = null;
        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        SpawnOne();
    }
}
