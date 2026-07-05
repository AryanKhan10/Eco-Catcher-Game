using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement; // CRITICAL: Allows us to restart and change scenes!

public class PlayerMovement : MonoBehaviour
{
    public float speed = 13f;
    public float screenBound = 8f; 
    
    public int score = 0; 
    public int lives = 3; 

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI finalScoreText; // Slot for the Final Score text on the Game Over screen
    
    // --- NEW UI VARIABLE ---
    public GameObject gameOverPanel;   // Slot for the Game Over screen

    public AudioClip catchSound;       
    private AudioSource audioSource;   

    void Start()
    {
        // CRITICAL: Ensure the game speed resets to normal every time we start a new level
        Time.timeScale = 1f;

        audioSource = GetComponent<AudioSource>();
        UpdateUI(); 

        // Hide the Game Over panel when the game starts
        if (gameOverPanel != null) 
        {
            gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * moveInput * speed * Time.deltaTime);

        float clampedX = Mathf.Clamp(transform.position.x, -screenBound, screenBound);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Trash"))
        {
            score += 1;
            UpdateUI(); 
            
            // Check if we need to increase game difficulty
            CheckGameSpeed();
            
            if (audioSource != null && catchSound != null)
            {
                audioSource.PlayOneShot(catchSound);
            }

            Destroy(other.gameObject);
        }
    }

    // --- NEW DIFFICULTY FUNCTION ---
    void CheckGameSpeed()
    {
        if (score == 10)
        {
            Time.timeScale = 1.25f; // Game becomes 25% faster
            Debug.Log("Speed Up! Level 2");
        }
        else if (score == 20)
        {
            Time.timeScale = 1.5f; // Game becomes 50% faster
            Debug.Log("Speed Up! Level 3");
        }
    }

    public void LoseLife()
    {
        lives -= 1;
        UpdateUI();

        if (lives <= 0)
        {
            Debug.Log("GAME OVER!");
            Time.timeScale = 0f; 

            // --- SHOW GAME OVER SCREEN ---
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            
            // --- SHOW FINAL SCORE ---
            if (finalScoreText != null)
            {
                finalScoreText.text = "Final Score: " + score;
            }
        }
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (livesText != null) livesText.text = "Lives: " + lives;
    }

    // --- NEW BUTTON FUNCTIONS ---
    public void RestartGame()
    {
        Time.timeScale = 1f; // Unfreeze the game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload current scene
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Unfreeze the game
        SceneManager.LoadScene("MainMenu"); // Load the menu scene
    }
}