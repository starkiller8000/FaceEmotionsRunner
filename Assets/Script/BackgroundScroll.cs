//using UnityEngine;
//
//public class BackgroundScroll : MonoBehaviour
//{
//    public float speed = 10f;
//    public CubeMovement cubeMovement;
//    private bool isScrolling = true;
//    void Start()
//    {
//        if (cubeMovement != null && !cubeMovement.isMoving) {
//            isScrolling = false;
//        }
//    }
//
//    // Update is called once per frame
//    void Update()
//    {
//        if (isScrolling) {
//            transform.Translate(Vector3.forward * Time.deltaTime * speed);
//        }
//    }
//}
using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public float speed = 10f;   // Speed of the background scroll
    public BackgroundWallSpawner wallSpawner; // Reference to WallSpawner script
    private bool isScrolling = true; // Whether the background is scrolling or not

    void Update()
    {
        // If the wall has stopped, stop the background
        if (wallSpawner != null && !wallSpawner.isWallMoving)
        {
            isScrolling = false;
        }

        // If the background is allowed to scroll, move it
        if (isScrolling)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed);
        }
    }

    // Optional: A function to stop scrolling
    public void StopScrolling()
    {
        isScrolling = false;
    }

    // Optional: A function to resume scrolling
    public void ResumeScrolling()
    {
        isScrolling = true;
    }
}
