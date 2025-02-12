using UnityEngine;

public class BackgroundWallSpawner : MonoBehaviour
{
    public GameObject wallPrefab;        // Wall prefab to spawn
    public GameObject bouncingSphere;
    public GameObject[] iconPrefabs;
    public GameObject victoryLinePrefab;
    public float speed = 10f;            // Speed at which the wall moves
    public float stopDistance = 2000f;     // Distance the wall should travel
    public Transform repeatBackground;  // Reference to the moving background prefab

    private bool isFirstTime = true;
    public bool isWallMoving = true;    // Flag to control wall movement
    public bool passed = false; // Check if the challenger is passed
    private Vector3 spawnPosition;
    private BackgroundScroll backgroundscroll;
    public GameObject currentWall;     // The currently spawned wall
    private Vector3 wallStartPosition;   // The initial position where the wall spawns
    private BouncingSphere bouncingSphereScript;
    private GameObject currentIcon;
    private GameObject currentVictoryLine;
    private float timeToStop;
    private float timeElapsed;
    private int currentIconIndex = 0;

    public HealthManager healthManager;
    public TimerManager timerManager;
    public GameManager gameManager;  

    void Start()
    {
        backgroundscroll = repeatBackground.GetComponent<BackgroundScroll>();
        bouncingSphereScript = bouncingSphere.GetComponent<BouncingSphere>();
        SpawnWall();
    }

    void Update()
    {
        if (!timerManager.isChallengeActive) {
            bouncingSphereScript.StopBouncing();
        }
        if (gameManager.losePanel.activeSelf || gameManager.winPanel.activeSelf) {
            return;
        }
        // Move the wall along with the background if it's still moving
        if (currentWall != null && isWallMoving)
        {
            MoveWall();
            timeElapsed += Time.deltaTime;
        } else {
            if (passed) {
                timerManager.ResetTimerForChallenge();
                if (currentWall == null) {
                    SpawnWall();
                }
            }
            if (bouncingSphere != null && !isWallMoving)
            {
                bouncingSphereScript.StartBouncing(); // Start bouncing when wall stops
            }

            else if (bouncingSphere != null)
            {
                bouncingSphereScript.StopBouncing();  // Stop bouncing when wall resumes
            }
        }
        CheckWallStopCondition();
    }

    void SpawnWall()
    {
        isWallMoving = true;
        passed = false;
        if (isFirstTime) {
            spawnPosition = repeatBackground.position + repeatBackground.right * 5f + repeatBackground.forward * 16f;
            isFirstTime = false;
        }

        timeToStop = 1.1f;
        timeElapsed = 0f;
        // Optionally, rotate the wall 90 degrees (or as needed)
        Quaternion wallRotation = Quaternion.Euler(0, 90, 0);  // Adjust if needed

        // Instantiate the wall at the calculated position with the specified rotation
        currentWall = Instantiate(wallPrefab, spawnPosition, wallRotation);

        SpawnIcon();

        Debug.Log("Wall spawned at: " + spawnPosition);

    }

    void SpawnIcon() {
        if (currentIconIndex < iconPrefabs.Length) {
            int randomIndex = Random.Range(0, iconPrefabs.Length);
            Vector3 iconPosition = spawnPosition + repeatBackground.up * 7f;
            Quaternion iconRotation = Quaternion.Euler(0, 0, 0);
            currentIcon = Instantiate(iconPrefabs[randomIndex], iconPosition, iconRotation);
            currentIconIndex++;
        }
        else {
            Debug.Log("No more icons to spawn!");
            gameManager.Win();
            Destroy(currentWall);
        }
    }

    void MoveWall()
    {
        // Move the wall relative to its own local forward direction
        currentWall.transform.Translate(Vector3.left * Time.deltaTime * speed);
        currentIcon.transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }

    void CheckWallStopCondition()
    {
        if (timeElapsed >= timeToStop && !passed)
        {
            StopWall();
            Debug.Log("Stop");
        } else {
            ResumeWallMovement();
        }
    }

    void StopWall()
    {
        // Stop the wall from moving
        isWallMoving = false;
        backgroundscroll.StopScrolling();
        // Optionally, you could start some challenge or spawn more obstacles here
        Debug.Log("Wall has stopped moving.");

        // For example, we could resume after a challenge duration (or immediately depending on your needs)

        if (passed) {
            ResumeWallMovement();
        }
    }

    void ResumeWallMovement()
    {
        // Resume wall movement after challenge duration
        isWallMoving = true;
        backgroundscroll.ResumeScrolling();
        // You could add logic here to make the wall move past the camera and despawn it after some time
        if (passed) {
            Destroy(currentWall, 3f); // Optionally destroy after 5 seconds
            Destroy(currentIcon, 3f);
        }
        Debug.Log("Wall resumed moving.");
        bouncingSphereScript.StopBouncing();
    }

    public void TestFunction() {
        passed = true;
    }
}
