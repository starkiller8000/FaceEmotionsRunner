using UnityEngine;
using TMPro;

public class TimerManager : MonoBehaviour
{
    public float timeLimit = 10f;
    private float timeRemaining;
    public bool isChallengeActive = true;
    public HealthManager healthManager;
    public TextMeshProUGUI timeText;
    public BackgroundWallSpawner backgroundWallSpawner;

    void Start()
    {
        timeRemaining = timeLimit;
        UpdateTimeDisplay();
    }

    void Update()
    {
        Debug.Log("Time remaining: " + timeRemaining);
        if (isChallengeActive && !backgroundWallSpawner.isWallMoving) {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining >= 0) {
                UpdateTimeDisplay();
            }


            if (timeRemaining <= 0f) {
                TimeIsUp();
            }
        }
    }

    void TimeIsUp() {
        if (healthManager.hearts <= 0) {
            isChallengeActive = false; // Stop the timer
        } else {
            Debug.Log("Time's up!");
            healthManager.DecreaseHealth(); // Decrease health if time is up
            ResetTimer();
        }
    }

    public void ResetTimer()
    {
        timeRemaining = timeLimit;
    }

    public void ResetTimerForChallenge() {
        timeRemaining = timeLimit;
        isChallengeActive = true;
    }

    void UpdateTimeDisplay() {
        int seconds = Mathf.FloorToInt(timeRemaining % 60);  // Get the remaining seconds
        timeText.text = "Time Left: " + seconds.ToString();  // Display the remaining time
    }
}
