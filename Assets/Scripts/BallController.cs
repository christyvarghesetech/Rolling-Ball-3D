
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Movement")]
    public float acceleration = 15f;
    public float maxSpeed = 10f;
    public float stoppingForce = 5f;

    [Header("Respawn")]
    public float fallLimit = -5f;
    public float respawnHeight = 1.5f;

    private Rigidbody rb;
    private Transform cameraTransform;

    private Vector3 startingPosition;
    private Quaternion startingRotation;

    private Vector3 respawnPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (Camera.main != null)
            cameraTransform = Camera.main.transform;

        // Save original starting position
        startingPosition = transform.position;
        startingRotation = transform.rotation;

        // Initial respawn position
        respawnPosition = startingPosition;
    }

    void FixedUpdate()
    {
        // Check whether ball has fallen
        if (transform.position.y < fallLimit)
        {
            Respawn();
            return;
        }

        if (cameraTransform == null)
            return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement =
            (forward * moveZ + right * moveX).normalized;

        if (movement.magnitude > 0)
        {
            rb.AddForce(movement * acceleration);
        }
        else
        {
            Vector3 horizontalVelocity =
                new Vector3(
                    rb.linearVelocity.x,
                    0f,
                    rb.linearVelocity.z
                );

            if (horizontalVelocity.magnitude > 0.1f)
            {
                rb.AddForce(
                    -horizontalVelocity.normalized * stoppingForce
                );
            }
        }

        // Limit maximum horizontal speed
        Vector3 velocity = rb.linearVelocity;

        Vector3 horizontal =
            new Vector3(velocity.x, 0f, velocity.z);

        if (horizontal.magnitude > maxSpeed)
        {
            horizontal = horizontal.normalized * maxSpeed;
        }

        rb.linearVelocity = new Vector3(
            horizontal.x,
            velocity.y,
            horizontal.z
        );
    }

    // Save a new checkpoint
    public void SetCheckpoint(Vector3 newPosition)
    {
        respawnPosition =
            newPosition + Vector3.up * respawnHeight;

        Debug.Log("New checkpoint saved!");
    }

    // Reset checkpoint to original starting position
    public void ResetCheckpoint()
    {
        respawnPosition = startingPosition;

        Debug.Log("Saved checkpoint cleared!");
    }

    // Respawn ball
    void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = respawnPosition;
        rb.rotation = startingRotation;

        transform.position = respawnPosition;
        transform.rotation = startingRotation;

        Debug.Log("Ball respawned!");
    }
}
