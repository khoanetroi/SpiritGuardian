using UnityEngine;

public class LevelExit : MonoBehaviour
{
    // Drag your Student object here in the Inspector
    public StudentAI studentScript;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Only the Player can trigger the exit
        if (other.CompareTag("Player"))
        {
            // Check if the student is actually saved
            if (studentScript.isRescued)
            {
                Debug.Log("YOU WIN! Level Complete.");
                // Later, we can add: SceneManager.LoadScene("Level2");
                Time.timeScale = 0; 
            }
            else
            {
                Debug.Log("You cannot leave yet! Go save the student.");
            }
        }
    }
}