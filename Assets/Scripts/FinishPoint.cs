
using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("PLAYER REACHED FINISH!");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.WinGame();
        }
        else
        {
            Debug.LogError("GameManager not found!");
        }
    }
}
