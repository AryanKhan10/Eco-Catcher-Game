using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject trashPrefab; // The item to spawn
    public float spawnRate = 1.5f; // Time between spawns in seconds
    public float screenLimit = 8f; // How far left/right it can spawn

    private float timer = 0f;

    void Update()
    {
        // Add the time passed since the last frame
        timer += Time.deltaTime;

        // If the timer reaches our spawn rate, spawn a new object
        if (timer >= spawnRate)
        {
            // Pick a random X position
            float randomX = Random.Range(-screenLimit, screenLimit);
            Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0f);

            // Create the object (Instantiate is the Unity command for spawning)
            Instantiate(trashPrefab, spawnPosition, Quaternion.identity);

            // Reset the timer
            timer = 0f;
        }
    }
}