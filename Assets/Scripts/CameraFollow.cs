
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Camera Settings")]
    public float distance = 8f;
    public float mouseSensitivity = 3f;
    public float minDistance = 3f;
    public float maxDistance = 15f;

    [Header("Vertical Rotation")]
    public float minYAngle = -10f;
    public float maxYAngle = 70f;

    private float yaw;
    private float pitch;

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player is not assigned in CameraFollow!");
            enabled = false;
            return;
        }

        Vector3 angles = transform.eulerAngles;

        yaw = angles.y;
        pitch = angles.x;

        distance = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        // Rotate camera only during gameplay
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            pitch = Mathf.Clamp(pitch, minYAngle, maxYAngle);

            // Mouse wheel zoom
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            distance -= scroll * 5f;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 offset = rotation * new Vector3(0f, 0f, -distance);

        transform.position = player.position + offset;
        transform.LookAt(player.position);
    }
}
