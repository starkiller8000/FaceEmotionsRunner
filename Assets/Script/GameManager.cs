using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject losePanel;
    public HealthManager healthManager;
    public TimerManager timerManager;
    void Start()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }



    public void Win() {
        Debug.Log("You win!");
        winPanel.SetActive(true); // Show the win UI panel
        timerManager.isChallengeActive = false;
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        losePanel.SetActive(true); // Show the lose UI panel
        timerManager.isChallengeActive = false; // Stop the timer

        // Optionally, you could restart the level here
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Uncomment to restart the scene
    }

    public void ResetGame() {
        healthManager.ResetHealth();
        timerManager.ResetTimerForChallenge();
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }
}
