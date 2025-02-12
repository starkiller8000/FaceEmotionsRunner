using UnityEngine;

public class BouncingSphere : MonoBehaviour
{
    private Vector3 initialSpherePosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody rb;
    private bool isBouncing = false;

    void Start()
    {
        initialSpherePosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isBouncing) {
            BounceSphere();
        }
    }

    void BounceSphere() {
        // Move the sphere back and forth along the X axis (same direction as the wall)
        float bounceDistance = 2f; // Distance the sphere will move back and forth
        float bounceSpeed = 3f;    // Speed at which the sphere bounces

        // The sphere moves along the same axis as the wall, using PingPong to create a bouncing effect
        Vector3 bouncePosition = initialSpherePosition;
        bouncePosition.z = initialSpherePosition.z + Mathf.PingPong(Time.time * bounceSpeed, bounceDistance);

        transform.position = bouncePosition;
    }

    public void StartBouncing() {
        isBouncing = true;
        //rb.isKinematic = false;
    }

    public void StopBouncing() {
        isBouncing = false;
        rb.linearVelocity = Vector3.zero;  // Stop any ongoing movement
      // Disable physics interactions
    }
}
