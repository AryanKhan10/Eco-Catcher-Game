using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public float fallSpeed = 5f;

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // If the trash falls past the bottom of the screen (Y is less than -6)
        if (transform.position.y < -6f)
        {
            // 1. Find the Player in the scene
            PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
            
            // 2. Tell the player to lose a life
            if (player != null)
            {
                player.LoseLife();
            }
            
            // 3. Destroy the trash so it doesn't fall forever
            Destroy(gameObject);
        }
    }
}