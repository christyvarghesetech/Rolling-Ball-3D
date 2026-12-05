
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Materials")]
    public Material inactiveMaterial;
    public Material activeMaterial;

    private bool activated = false;
    private Renderer checkpointRenderer;

    void Start()
    {
        checkpointRenderer = GetComponent<Renderer>();

        if (checkpointRenderer == null)
            checkpointRenderer = GetComponentInChildren<Renderer>();

        ResetCheckpoint();

        Debug.Log("Checkpoint ready: " + gameObject.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated)
            return;

        if (!other.CompareTag("Player"))
            return;

        BallController ball =
            other.GetComponent<BallController>();

        if (ball == null)
        {
            Debug.LogError("BallController not found!");
            return;
        }

        // Save checkpoint position
        ball.SetCheckpoint(transform.position);

        // Activate checkpoint
        activated = true;

        // Change colour
        if (checkpointRenderer != null && activeMaterial != null)
        {
            checkpointRenderer.material = activeMaterial;
        }

        // Play checkpoint sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCheckpointSound();
        }

        Debug.Log("CHECKPOINT ACTIVATED!");
    }

    // Reset checkpoint to inactive state
    public void ResetCheckpoint()
    {
        activated = false;

        if (checkpointRenderer != null && inactiveMaterial != null)
        {
            checkpointRenderer.material = inactiveMaterial;
        }

        Debug.Log("Checkpoint reset: " + gameObject.name);
    }
}
